namespace VGame.Battle.Model
{
	public interface ISystemDomainHandler : IResCollector
	{
		cfg.SysCommon.ESystemDomainCategory DomainCategory { get; }

		cfg.SysCommon.ESystemDomainType DomainType { get; }

		SystemDomainComponent DomainComp { get; }
	}
}
