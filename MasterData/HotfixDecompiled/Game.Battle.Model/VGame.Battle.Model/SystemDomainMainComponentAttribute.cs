namespace VGame.Battle.Model
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public class SystemDomainMainComponentAttribute : SystemDomainComponentAttribute
	{
		public cfg.SysCommon.ESystemDomainType Domain { get; }

		public SystemDomainMainComponentAttribute(cfg.SysCommon.ESystemDomainType domain)
		{
			Domain = domain;
		}
	}
}
