using Boagaphish.CF.ActivationFunctions;
using Boagaphish.CF.Core.Layers;
using Boagaphish.CF.Core.Neurons;

namespace Boagaphish.CF.Core.Networks
{
    /// <summary>
    /// Activation network is a base for multi-layer neural network with activation functions. It consists of <see cref="ActivationLayer">activation layers</see>.
    /// </summary>
    public class ActivationNetwork : Network
    {
        /// <summary>
        /// Network's layers accessor
        /// </summary>
        /// <value></value>
        /// <remarks>Allows to access network's layer.</remarks>
        public new ActivationLayer this[int index]
        {
            get { return ((ActivationLayer)Layers[index]); }
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ActivationNetwork"/> class
        /// </summary>
        /// <param name="function">Activation function of neurons of the network</param>
        /// <param name="inputsCount">Network's inputs count</param>
        /// <param name="neuronsCount">Array, which specifies the amount of neurons in
        /// each layer of the neural network</param>
        /// <remarks>The new network will be randomized (see <see cref="ActivationNeuron.Randomize"/>
        /// method) after it is created.</remarks>
        /// <example>The following sample illustrates the usage of <c>ActivationNetwork</c> class:
        /// <code>
        /// // create activation network
        /// ActivationNetwork network = new ActivationNetwork(
        /// new SigmoidFunction( ), // sigmoid activation function
        /// 3,                      // 3 inputs
        /// 4, 1 );                 // 2 layers:
        /// // 4 neurons in the first layer
        /// // 1 neuron in the second layer
        /// </code>
        /// </example>
        public ActivationNetwork(IActivationFunction function, int inputsCount, params int[] neuronsCount)
            : base(inputsCount, neuronsCount.Length)
        {
            // Create each layer.
            for (var i = 0; i < layersCount; i++)
            {
                Layers[i] = new ActivationLayer(
                    // The count of neurons in the layer.
                    neuronsCount[i],
                    // The count of inputs of the layer.
                    (i == 0) ? inputsCount : neuronsCount[i - 1],
                    // The activation function of the layer.
                    function);
            }
        }
    }
}
