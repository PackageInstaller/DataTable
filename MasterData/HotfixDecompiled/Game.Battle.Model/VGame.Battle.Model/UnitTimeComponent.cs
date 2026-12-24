namespace VGame.Battle.Model
{
	public class UnitTimeComponent : Entity, IAwake, IUpdate, IFixedUpdate, IReset, IBattleLogicComponent
	{
		public FP FixedTime
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				FP fP = default;
				UnitTimeComponent unitTimeComponent = default;
				while (true)
				{
					UnitTimeComponent unitTimeComponent2;
					FP fP2;
					switch (num)
					{
					default:
						unitTimeComponent2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							unitTimeComponent = unitTimeComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						unitTimeComponent2 = unitTimeComponent;
						fP2 = __TraceHelpers.W_FP((fP), (476046461));
						goto IL_0050;
					case 2:
						{
							unitTimeComponent.<FixedTime>k__BackingField = fP;
							return;
						}
						IL_0050:
						fP = fP2;
						unitTimeComponent = unitTimeComponent2;
						num = 2;
						break;
					}
				}
			}
		}
	}
}
