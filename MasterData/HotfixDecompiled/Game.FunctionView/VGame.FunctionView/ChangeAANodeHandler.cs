namespace VGame.FunctionView
{
	public class ChangeAANodeHandler : AExecTriggerNodeHandler<ChangeAANode>
	{
		public override void OnGraphStoped(ChangeAANode flowNode)
		{
			int num = 0;
			CustomSetting customSetting = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					PerformanceType performanceType = (PerformanceType)6;
					customSetting = PerformanceManager.GetCustomSetting((string)(performanceType.ToString()));
					if ((UnityEngine.Object)(customSetting) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				}
				case 1:
					((CustomSetting)(customSetting)).ApplyCustomSettingLevel((PerformanceLevel)((int)((CustomSetting)(customSetting)).level));
					return;
				}
				num = 1;
			}
		}

		protected override void Exec(Flow flow, ChangeAANode flowNode)
		{
			flowNode.hasEnter = (byte)(1) != 0;
			FlowOutput output = flowNode.output;
			TraceRt.ViewEnter((198612425));
			((FlowOutput)(output)).Call((flow));
			TraceRt.ViewExit();
		}
	}
}
