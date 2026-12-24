namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	[OutsideBattleWorld]
	public class SystemDomainComponent : Entity, IAwake
	{
		public Dictionary<int, ISwitchableSystemDomainHandler> SwitchableHandlers;

		public List<cfg.SysCommon.ESystemDomainType> EnteredDomains;

		public bool IsSwitching
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				SystemDomainComponent systemDomainComponent = default;
				int num2 = default;
				while (true)
				{
					SystemDomainComponent systemDomainComponent2;
					int num3;
					switch (num)
					{
					case 2:
						systemDomainComponent2 = systemDomainComponent;
						num3 = TraceRt.WI((num2), (188885319));
						goto IL_004a;
					default:
						systemDomainComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							systemDomainComponent = systemDomainComponent2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 0:
						{
							systemDomainComponent.<IsSwitching>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						systemDomainComponent = systemDomainComponent2;
						num = 0;
						break;
					}
				}
			}
		}
	}
}
