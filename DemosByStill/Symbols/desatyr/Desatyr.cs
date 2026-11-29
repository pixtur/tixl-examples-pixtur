using T3.Core.DataTypes;
using T3.Core.Operator;
using T3.Core.Operator.Attributes;
using T3.Core.Operator.Slots;
using System.Runtime.InteropServices;

namespace Examples.DemosByStill.desatyr{
    [Guid("a60138eb-2a78-40a9-899a-e7593723a945")]
    internal sealed class Desatyr :Instance<Desatyr>    {

        [Output(Guid = "a3ab49d7-075a-427c-9fa4-67ede0912c22")]
        public readonly Slot<T3.Core.DataTypes.Texture2D> Result = new Slot<T3.Core.DataTypes.Texture2D>();

        [Output(Guid = "c8672f58-896e-4e45-a888-79cb546ff90b")]
        public readonly Slot<float> Output3 = new Slot<float>();


    }
}

