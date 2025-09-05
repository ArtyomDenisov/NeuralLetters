using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;using System.Drawing;
using System.IO;
using System.Linq;


namespace NeuralLetters
{
    public partial class Form1 : Form
    {
        Pen pen = new Pen(Color.Black, 40f);
        private Point startPoint;
        private NeuralNetwork network;

        public Form1()
        {
            InitializeComponent();
            drawPicture.Image = new Bitmap(drawPicture.Width, drawPicture.Height);
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
        }

        private void InitializeNetwork() //Создание нейронной сети
        {
            int hiddenLayersCount = Convert.ToInt32(hiddenLayersComboBox.SelectedItem);
            int[] hiddenLayers = hiddenLayersCount == 0 ? new int[] { } :
                                 hiddenLayersCount == 1 ? new int[] { 32 } :
                                 new int[] { 32, 16 }; 
            double learningRate = Convert.ToDouble(learningRateComboBox.SelectedItem);
            string activationFunction = Convert.ToString(activationFunctionComboBox.SelectedItem);
            network = new NeuralNetwork(8 * 8, hiddenLayers, 5, activationFunction, learningRate);
        }

        private void drawPicture_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point endPoint = new Point(e.X, e.Y);
                Bitmap image = (Bitmap)drawPicture.Image;
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    graphics.DrawLine(pen, startPoint, endPoint);
                }
                drawPicture.Image = image;
                startPoint = endPoint;
            }
        }
        private void drawPicture_MouseDown(object sender, MouseEventArgs e)
        {
            startPoint = new Point(e.X, e.Y);
        }

        private double[] ProcessImageToArray(Bitmap image)
        {
            int threshold = 200; 
            double[] pixelArray = new double[8 * 8];
            Bitmap resized = new Bitmap(image, new Size(8, 8));

            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    Color pixel = resized.GetPixel(x, y);
                    int brightness = (pixel.R + pixel.G + pixel.B) / 3;

                    if (pixel.A < 255)
                        brightness = 255;

                    pixelArray[y * 8 + x] = brightness < threshold ? 1.0 : 0.0;
                }
            }
            return pixelArray;
        }

        private double[] ConvertToArray(Bitmap image)
        {
            Bitmap resizedImage = new Bitmap(image, new Size(8, 8));
            double[] pixelArray = new double[8 * 8];

            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    Color pixel = resizedImage.GetPixel(x, y);
                    pixelArray[y * 8 + x] = (pixel.A == 255) ? 1 : 0;
                }
            }
            return pixelArray;
        }

        private void PredictButton_Click(object sender, EventArgs e) // Определение буквы
        {
            ProcessImage();
            if (inputPicture.Image == null) return;
            double[] input = ConvertToArray((Bitmap)drawPicture.Image);
            double[] output = network.Predict(input);
            int predictedClass = Array.IndexOf(output, output.Max());
            string[] letters = { "А", "Б", "В", "Г", "Д" };
            string predictedLetter = letters[predictedClass];
            double confidence = output.Max();
            MessageBox.Show($"Predicted letter: {predictedLetter} (Confidence: {confidence:F2})");
        }

        private void TrainButton_Click(object sender, EventArgs e) 
        {
            InitializeNetwork();
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                TrainNetwork(fbd.SelectedPath);
                MessageBox.Show("Training completed.");
            }
        }

        private void TrainNetwork(string datasetPath) //Обучение нейронной сети
        {
            var files = Directory.GetFiles(datasetPath, "*.jpg");
            List<double[]> inputs = new List<double[]>();
            List<double[]> outputs = new List<double[]>();

            foreach (var file in files)
            {
                Bitmap image = new Bitmap(file);
                double[] pixels = ProcessImageToArray(image);
                inputs.Add(pixels);

                double[] output = new double[5];
                output[Array.IndexOf(files, file) % 5] = 1;
                outputs.Add(output);
            }

            double[][] inputArray = inputs.ToArray();
            double[][] outputArray = outputs.ToArray();

            for (int epoch = 0; epoch < 1000; epoch++) // 1000 эпох
            {
                network.Train(inputArray, outputArray);
            }
        }

        private void CleanButton_Click(object sender, EventArgs e) //Очистка изображений
        {
            drawPicture.Image = new Bitmap(drawPicture.Width, drawPicture.Height);
            inputPicture.Image = new Bitmap(inputPicture.Width, inputPicture.Height);
        }

        private void ProcessImage()
        {
            if (drawPicture.Image == null) return;

            Bitmap original = (Bitmap)drawPicture.Image;
            Rectangle cropRect = GetBoundingBox(original);
            if (cropRect.IsEmpty) return;

            using (Bitmap cropped = original.Clone(cropRect, original.PixelFormat))
            using (Bitmap resized = new Bitmap(cropped, new Size(8, 8)))
            {
                inputPicture.Image = new Bitmap(resized);
            }
        }

        private Rectangle GetBoundingBox(Bitmap image)
        {
            int minX = image.Width, minY = image.Height, maxX = 0, maxY = 0;
            bool foundPixel = false;

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    if (image.GetPixel(x, y).A != 0)
                    {
                        foundPixel = true;
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
            }
            return foundPixel ? new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1) : Rectangle.Empty;
        }         
    }

    public class NeuralNetwork
    {
        private int inputSize; //Входные входных сигналов
        private int[] hiddenLayers; //Скрытые слои
        private int outputSize; //Вектор выходных сигналов
        private double learningRate; //Норма обучения
        private string activationFunction; //Функция активации
        private double[][] weights; //Весы
        private double[][] biases; //Смещение

        public NeuralNetwork(int inputSize, int[] hiddenLayers, int outputSize, string activationFunction, double learningRate)
        {
            this.inputSize = inputSize;
            this.hiddenLayers = hiddenLayers;
            this.outputSize = outputSize;
            this.activationFunction = activationFunction;
            this.learningRate = learningRate;
            InitializeWeights();
        }

        private void InitializeWeights()
        {
            Random rand = new Random();
            int layerCount = hiddenLayers.Length + 1;
            weights = new double[layerCount][];
            biases = new double[layerCount][];

            for (int i = 0; i < layerCount; i++)
            {
                int layerSize = (i == 0) ? inputSize : hiddenLayers[i - 1];
                int nextLayerSize = (i == layerCount - 1) ? outputSize : hiddenLayers[i];
                weights[i] = new double[layerSize * nextLayerSize];
                biases[i] = new double[nextLayerSize];

                for (int j = 0; j < weights[i].Length; j++)
                    weights[i][j] = rand.NextDouble() * 2 - 1;
                for (int j = 0; j < biases[i].Length; j++)
                    biases[i][j] = rand.NextDouble() * 2 - 1;
            }
        }

        private double Activate(double x)
        {
            return activationFunction switch
            {
                "сигмоидальная" => 1.0 / (1.0 + Math.Exp(-x)),
                "гиперболический тангенс" => Math.Tanh(x),
                "арктангенс" => Math.Atan(x),
                _ => 1.0 / (1.0 + Math.Exp(-x))
            };
        }

        public double[] Predict(double[] input)
        {
            double[] layerInput = input;
            for (int i = 0; i < weights.Length; i++)
            {
                int nextLayerSize = biases[i].Length;
                double[] newInput = new double[nextLayerSize];
                for (int j = 0; j < nextLayerSize; j++)
                {
                    double sum = biases[i][j];
                    for (int k = 0; k < layerInput.Length; k++)
                        sum += layerInput[k] * weights[i][j * layerInput.Length + k];
                    newInput[j] = Activate(sum);
                }
                layerInput = newInput;
            }
            return layerInput;
        }

        public void Train(double[][] inputs, double[][] expectedOutputs)
        {
            for (int i = 0; i < inputs.Length; i++) // Цикл по всем обучающим примерам
            {
                double[] output = Predict(inputs[i]); // Прямой проход
                double[][] layerOutputs = new double[weights.Length + 1][];
                layerOutputs[0] = inputs[i];

                // Прямое распространение (сохранение значений каждого слоя)
                for (int layer = 0; layer < weights.Length; layer++)
                {
                    int nextLayerSize = biases[layer].Length;
                    double[] newInput = new double[nextLayerSize];
                    for (int j = 0; j < nextLayerSize; j++)
                    {
                        double sum = biases[layer][j];
                        for (int k = 0; k < layerOutputs[layer].Length; k++)
                            sum += layerOutputs[layer][k] * weights[layer][j * layerOutputs[layer].Length + k];
                        newInput[j] = Activate(sum);
                    }
                    layerOutputs[layer + 1] = newInput;
                }

                // Обратное распространение ошибки
                double[][] layerErrors = new double[weights.Length + 1][];
                layerErrors[^1] = new double[outputSize];

                for (int j = 0; j < outputSize; j++)
                    layerErrors[^1][j] = expectedOutputs[i][j] - output[j];

                for (int layer = weights.Length - 1; layer >= 0; layer--)
                {
                    int neuronsInLayer = biases[layer].Length;
                    layerErrors[layer] = new double[layerOutputs[layer].Length];

                    double[] delta = new double[neuronsInLayer];
                    for (int j = 0; j < neuronsInLayer; j++)
                    {
                        double derivative = 0.0;
                        if (activationFunction == "сигмоидальная")
                            derivative = layerOutputs[layer + 1][j] * (1 - layerOutputs[layer + 1][j]);
                        else if (activationFunction == "гиперболический тангенс")
                            derivative = 1 - Math.Pow(layerOutputs[layer + 1][j], 2);
                        else if (activationFunction == "арктангенс")
                            derivative = 1 / (1 + Math.Pow(layerOutputs[layer + 1][j], 2));

                        delta[j] = layerErrors[layer + 1][j] * derivative;

                        for (int k = 0; k < layerOutputs[layer].Length; k++)
                        {
                            weights[layer][j * layerOutputs[layer].Length + k] += learningRate * delta[j] * layerOutputs[layer][k];
                            layerErrors[layer][k] += delta[j] * weights[layer][j * layerOutputs[layer].Length + k];
                        }
                        biases[layer][j] += learningRate * delta[j];
                    }
                }
            }
        }
    }
}
