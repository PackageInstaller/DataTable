namespace VGame.Battle.Model
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public class SystemDomainCrossComponentAttribute : SystemDomainComponentAttribute
	{
		public IReadOnlyList<cfg.SysCommon.ESystemDomainType> Domains { get; }

		public SystemDomainCrossComponentAttribute(params cfg.SysCommon.ESystemDomainType[] domains)
		{
			Domains = domains;
		}
	}
}
