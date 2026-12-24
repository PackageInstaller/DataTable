namespace VGame.Battle.Model
{
	public class MotionAccumulateComponent : Entity, IAwake, IReset, IBattleLogicComponent
	{
		public List<MotionCommand> Commands = new List<MotionCommand>(8);

		public TSVector PositionTransitionStart;

		public TSVector PositionTransitionTarget;

		public int PositionTransitionFrames;

		public int PositionTransitionElapsed;

		public bool RootMotionHasY
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				MotionAccumulateComponent motionAccumulateComponent = default;
				while (true)
				{
					MotionAccumulateComponent motionAccumulateComponent2;
					int num3;
					switch (num)
					{
					default:
						motionAccumulateComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							motionAccumulateComponent = motionAccumulateComponent2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 0:
						motionAccumulateComponent2 = motionAccumulateComponent;
						num3 = TraceRt.WI((num2), (468110406));
						goto IL_004a;
					case 2:
						{
							motionAccumulateComponent.<RootMotionHasY>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						motionAccumulateComponent = motionAccumulateComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public CLIP_RootMotion CurrentRootMotion
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				CLIP_RootMotion cLIP_RootMotion = default;
				MotionAccumulateComponent motionAccumulateComponent = default;
				while (true)
				{
					MotionAccumulateComponent motionAccumulateComponent2;
					CLIP_RootMotion cLIP_RootMotion2;
					switch (num)
					{
					default:
						motionAccumulateComponent2 = this;
						cLIP_RootMotion2 = value;
						if (TraceRt.On)
						{
							cLIP_RootMotion = cLIP_RootMotion2;
							motionAccumulateComponent = motionAccumulateComponent2;
							num = 1;
							break;
						}
						goto IL_005a;
					case 1:
						motionAccumulateComponent2 = motionAccumulateComponent;
						cLIP_RootMotion2 = cLIP_RootMotion;
						TraceRt.WO((cLIP_RootMotion2), (ExprUtility.Xor((-233848920), (-444040825))));
						goto IL_005a;
					case 2:
						{
							motionAccumulateComponent.<CurrentRootMotion>k__BackingField = cLIP_RootMotion;
							return;
						}
						IL_005a:
						cLIP_RootMotion = cLIP_RootMotion2;
						motionAccumulateComponent = motionAccumulateComponent2;
						num = 2;
						break;
					}
				}
			}
		}
	}
}
