namespace VGame.Battle.Model
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public class SystemDomainHandlerAttribute : BaseAttribute
	{
		public cfg.SysCommon.ESystemDomainCategory Category { get; }

		public cfg.SysCommon.ESystemDomainType Domain { get; }

		public SystemDomainHandlerAttribute(cfg.SysCommon.ESystemDomainCategory category, cfg.SysCommon.ESystemDomainType domain)
		{
			Category = category;
			Domain = domain;
		}
	}
}
