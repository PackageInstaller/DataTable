namespace VGame.UniScript.Impl
{
	public static class GS_PlayTimelineSystem
	{
		public unsafe static void OnTriggerHandler(this GS_PlayTimeline self, EventClip clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_008a;
			IL_008a:
			num = 0;
			goto IL_0008;
			IL_0008:
			string text = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GS_PlayTimeline)(self)).GetTriggerFlowOutputName((IActionClip)(clip), out *(string*)((UIntPtr)(&text)));
					flowOutput = ((FlowNode)(self)).GetOutputPort((string)(text)) as FlowOutput;
					if (flowOutput != null)
					{
						goto IL_0095;
					}
					return;
				case 1:
					((FlowOutput)(flowOutput)).Call((default));
					return;
				}
				break;
				IL_0095:
				num = 1;
			}
			TraceRt.E0((ExprUtility.Add((-66293267), (219515725))));
			goto IL_008a;
		}

		public unsafe static bool CheckTriggerLinked(this GS_PlayTimeline self, EventClip clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				string text = default;
				((GS_PlayTimeline)(self)).GetTriggerFlowOutputName((IActionClip)(clip), out *(string*)((UIntPtr)(&text)));
				return ((Port)(((FlowNode)(self)).GetOutputPort((string)(text)))).isConnected;
			}
			}
			TraceRt.E0((0x371F91BB ^ 977780611));
			goto IL_0040;
		}
	}
}
