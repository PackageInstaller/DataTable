namespace VGame.Battle.Model.UniScript.TL
{
	public class TimelineComponent : Entity, IAwake, IUpdate, ILateUpdate, IFixedUpdate, IReset, IBattleLogicComponent
	{
		public List<System.Action> exitActions;

		public Timeline ActiveTimeline
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				Timeline timeline = default;
				TimelineComponent timelineComponent = default;
				while (true)
				{
					TimelineComponent timelineComponent2;
					Timeline timeline2;
					switch (num)
					{
					default:
						timelineComponent2 = this;
						timeline2 = value;
						if (TraceRt.On)
						{
							timeline = timeline2;
							timelineComponent = timelineComponent2;
							num = 0;
							break;
						}
						goto IL_0051;
					case 0:
						timelineComponent2 = timelineComponent;
						timeline2 = timeline;
						TraceRt.WO((timeline2), (271452472));
						goto IL_0051;
					case 2:
						{
							timelineComponent.<ActiveTimeline>k__BackingField = timeline;
							return;
						}
						IL_0051:
						timeline = timeline2;
						timelineComponent = timelineComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public string OverrideEffectJsonPath
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TimelineComponent timelineComponent = default;
				object obj = default;
				while (true)
				{
					TimelineComponent timelineComponent2;
					object obj2;
					switch (num)
					{
					case 1:
						timelineComponent2 = timelineComponent;
						obj2 = obj;
						TraceRt.WO((obj2), (136914063));
						goto IL_0051;
					default:
						timelineComponent2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							timelineComponent = timelineComponent2;
							num = 1;
							break;
						}
						goto IL_0051;
					case 2:
						{
							timelineComponent.<OverrideEffectJsonPath>k__BackingField = (string)obj;
							return;
						}
						IL_0051:
						obj = obj2;
						timelineComponent = timelineComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool bInTick
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				TimelineComponent timelineComponent = default;
				int num2 = default;
				while (true)
				{
					TimelineComponent timelineComponent2;
					int num3;
					switch (num)
					{
					case 1:
						timelineComponent2 = timelineComponent;
						num3 = TraceRt.WI((num2), (ExprUtility.Multiply((-433897401), (-914922532))));
						goto IL_0059;
					default:
						timelineComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							timelineComponent = timelineComponent2;
							num = 1;
							break;
						}
						goto IL_0059;
					case 2:
						{
							timelineComponent.<bInTick>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						timelineComponent = timelineComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public FP SumDeltaTime
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				FP fP = default;
				TimelineComponent timelineComponent = default;
				while (true)
				{
					TimelineComponent timelineComponent2;
					FP fP2;
					switch (num)
					{
					default:
						timelineComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							timelineComponent = timelineComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						timelineComponent2 = timelineComponent;
						fP2 = __TraceHelpers.W_FP((fP), (386456370));
						goto IL_0050;
					case 0:
						{
							timelineComponent.<SumDeltaTime>k__BackingField = fP;
							return;
						}
						IL_0050:
						fP = fP2;
						timelineComponent = timelineComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public TimelineComponent()
		{
			SumDeltaTime = (FP)(0);
			exitActions = new List<System.Action>();
			base..ctor();
		}
	}
}
