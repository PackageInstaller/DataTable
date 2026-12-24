namespace VGame.Battle.Model
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public class SystemDomainSubComponentAttribute : SystemDomainComponentAttribute
	{
		public ESystemDomainComponentLifetime Lifetime { get; }

		public SystemDomainSubComponentAttribute(ESystemDomainComponentLifetime lifetime = ESystemDomainComponentLifetime.Scoped)
		{
			Lifetime = lifetime;
		}
	}
}
