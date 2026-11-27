using T3.Core.DataTypes;
using T3.Core.Operator;
using T3.Core.Operator.Attributes;
using T3.Core.Operator.Slots;
using System.Runtime.InteropServices;

namespace pixtur.DemosByStill.ashgrow{
    [Guid("c9fd7362-dd14-428b-b8d2-11b0dd0fe6f9")]
    internal sealed class Demo_Ashgrow : Instance<Demo_Ashgrow>
    {
        [Output(Guid = "ab049cff-2eed-4a57-b618-cb1260877f13")]
        public readonly Slot<Texture2D> ColorBuffer = new Slot<Texture2D>();


    }
}

