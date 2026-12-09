using System;
using Boagaphish.CF.Core.Neurons;

namespace Boagaphish.CF.Core.Layers
{
    /// <summary>
    /// This is a base neural layer class, which represents a collection of neurons.
    /// </summary>
    public abstract class Layer
    {
        protected Layer(int neuronsCount, int inputsCount)
        {
            this.inputsCount = Math.Max(1, inputsCount);
            this.neuronsCount = Math.Max(1, neuronsCount);
            // create collection of neurons
            Neurons = new Neuron[this.neuronsCount];
            // allocate output array
            output = new double[this.neuronsCount];
        }
        /// <summary>
        /// Layer's inputs count
        /// </summary>
        protected int inputsCount = 0;
        /// <summary>
        /// Layer's neurons count
        /// </summary>
        protected int neuronsCount = 0;
        /// <summary>
        /// Layer's neurons
        /// </summary>
        protected Neuron[] Neurons;
        /// <summary>
        /// Layer's output vector
        /// </summary>
        protected double[] output;
        /// <summary>
        /// Layer's inputs count
        /// </summary>
        /// <value>The inputs count.</value>
        public int InputsCount
        {
            get { return inputsCount; }
        }
        /// <summary>
        /// Layer's neurons count
        /// </summary>
        /// <value>The neurons count.</value>
        public int NeuronsCount
        {
            get { return neuronsCount; }
        }
        /// <summary>
        /// Layer's output vector
        /// </summary>
        /// <value>The output.</value>
        /// <remarks>The calculation way of layer's output vector is determined by
        /// inherited class.</remarks>
        public double[] Output
        {
            get { return output; }
        }
        /// <summary>
        /// Layer's neurons accessor
        /// </summary>
        /// <value></value>
        /// <remarks>Allows to access layer's neurons.</remarks>
        public Neuron this[int index]
        {
            get { return Neurons[index]; }
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Layer"/> class
        /// </summary>
        /// <param name="neuronsCount">Layer's neurons count</param>
        /// <param name="inputsCount">Layer's inputs count</param>
        /// <remarks>Protected contructor, which initializes <see cref="inputsCount"/>,
        /// <see cref="neuronsCount"/>, <see cref="Neurons"/> and <see cref="output"/>
        /// members.</remarks>
        
        /// <summary>
        /// Compute output vector of the layer
        /// </summary>
        /// <param name="input">Input vector</param>
        /// <returns>Returns layer's output vector</returns>
        /// <remarks>The actual layer's output vector is determined by inherited class and it
        /// consists of output values of layer's neurons. The output vector is also stored in
        /// <see cref="Output"/> property.</remarks>
        public virtual double[] Compute(double[] input)
        {
            // Compute each neuron.
            for (var i = 0; i < neuronsCount; i++)
                output[i] = Neurons[i].Compute(input);

            return output;
        }
        /// <summary>
        /// Randomize neurons of the layer
        /// </summary>
        /// <remarks>Randomizes layer's neurons by calling <see cref="Neuron.Randomize"/> method
        /// of each neuron.</remarks>
        public virtual void Randomize()
        {
            foreach (var neuron in Neurons)
                neuron.Randomize();
        }
    }
}
