namespace Game.Base.UniScript.FlowCanvas
{
	public class FlowInput : Port
	{
		public FlowHandler pointer
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				FlowHandler flowHandler = default;
				FlowInput flowInput = default;
				while (true)
				{
					FlowInput flowInput2;
					FlowHandler flowHandler2;
					switch (num)
					{
					default:
						flowInput2 = this;
						flowHandler2 = value;
						if (TraceRt.On)
						{
							flowHandler = flowHandler2;
							flowInput = flowInput2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 1:
						flowInput2 = flowInput;
						flowHandler2 = flowHandler;
						TraceRt.WO((flowHandler2), (429994530));
						goto IL_004b;
					case 0:
						{
							flowInput.<pointer>k__BackingField = flowHandler;
							return;
						}
						IL_004b:
						flowHandler = flowHandler2;
						flowInput = flowInput2;
						num = 0;
						break;
					}
				}
			}
		}

		public override Type type => typeof(Flow);

		public FlowInput(FlowNode parent, string name, string ID, FlowHandler pointer)
			: base(parent, name, ID)
		{
			((FlowInput)(this)).pointer = (FlowHandler)(pointer);
		}
	}
}
