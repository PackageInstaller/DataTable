namespace VGame.Battle.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[OutsideBattleWorld]
	public class CrossDomainStagingComponent : Entity, IAwake
	{
		public cfg.SysCommon.ESystemDomainType DomainType;
	}
}
