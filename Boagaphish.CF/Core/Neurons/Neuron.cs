using System;
using Boagaphish.CF.Numeric;

namespace Boagaphish.CF.Core.Neurons
{
    /// <summary>
    /// Base neuron class.
    /// </summary>
    /// <remarks>This is a base neuron class, which encapsulates such
    /// common properties, like neuron's input, output and weights.</remarks>
    public abstract class Neuron
    {
        /// <summary>
        /// Neuron's inputs count
        /// </summary>
        protected int inputsCount = 0;
        /// <summary>
        /// Nouron's wieghts
        /// </summary>
        protected double[] Weights = null;
        /// <summary>
        /// Neuron's output value
        /// </summary>
        protected double output = 0;
        /// <summary>
        /// Random number generator
        /// </summary>
        /// <remarks>The generator is used for neuron's weights randomization</remarks>
        protected static Random Rand = new Random((int)DateTime.Now.Ticks);
        /// <summary>
        /// Random generator range
        /// </summary>
        /// <remarks>Sets the range of random generator. Affects initial values of neuron's weight.
        /// Default value is [0, 1].</remarks>
        protected static DoubleRange randRange = new DoubleRange(0.0, 1.0);
        /// <summary>
        /// Random number generator
        /// </summary>
        /// <value>The rand generator.</value>
        /// <remarks>The property allows to initialize random generator with a custom seed. The generator is
        /// used for neuron's weights randomization.</remarks>
        public static Random RandGenerator
        {
            get { return Rand; }
            set
            {
                if (value != null)
                {
                    Rand = value;
                }
            }
        }
        /// <summary>
        /// Random generator range
        /// </summary>
        /// <value>The generator range.</value>
        public static DoubleRange RandRange
        {
            get { return randRange; }
            set
            {
                if (value != null)
                {
                    randRange = value;
                }
            }
        }
        /// <summary>
        /// Neuron's inputs count
        /// </summary>
        /// <value>The inputs count.</value>
        public int InputsCount
        {
            get { return inputsCount; }
        }
        /// <summary>
        /// Neuron's output value
        /// </summary>
        /// <value>The output.</value>
        /// <remarks>The calculation way of neuron's output value is determined by its inherited class.</remarks>
        public double Output
        {
            get { return output; }
        }
        /// <summary>
        /// Neuron's weights accessor
        /// </summary>
        /// <value></value>
        /// <remarks>Allows to access neuron's weights.</remarks>
        public double this[int index]
        {
            get { return Weights[index]; }
            set { Weights[index] = value; }
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Neuron"/> class
        /// </summary>
        /// <param name="inputs">Neuron's inputs count</param>
        /// <remarks>The new neuron will be randomized (see <see cref="Randomize"/> method)
        /// after it is created.</remarks>
        protected Neuron(int inputs)
        {
            // Allocate weights.
            inputsCount = Math.Max(1, inputs);
            Weights = new double[inputsCount];
            // Randomize the neuron's weights.
            Randomize();
        }
        /// <summary>
        /// Randomize the neuron.
        /// </summary>
        /// <remarks>Initialize neuron's weights with random values within the range specified by <see cref="RandRange"/>.</remarks>
        public virtual void Randomize()
        {
            double d = randRange.Length;
            // Randomize weights.
            for (int i = 0; i < inputsCount; i++)
                Weights[i] = Rand.NextDouble() * d + randRange.Min;
        }
        /// <summary>
        /// Computes the output value of neuron.
        /// </summary>
        /// <param name="input">Input vector.</param>
        /// <returns>Returns neuron's output value.</returns>
        /// <remarks>The actual neuron's output value is determined by inherited class. The output value is also stored in <see cref="Output"/> property.</remarks>
        public abstract double Compute(double[] input);
    }
}
