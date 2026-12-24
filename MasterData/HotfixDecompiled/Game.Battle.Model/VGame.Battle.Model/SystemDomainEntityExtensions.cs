namespace VGame.Battle.Model
{
	public static class SystemDomainEntityExtensions
	{
		public static SystemDomainComponent SystemDomainComp(this Entity entity)
		{
			return ((Entity)(((Entity)(entity)).RootScene)).GetComponent<SystemDomainComponent>();
		}

		public static ResidentDomainComponent ResidentDomainComp(this Entity entity)
		{
			return ((Entity)(((Entity)(entity)).SystemDomainComp())).GetComponent<ResidentDomainComponent>();
		}

		public static CrossDomainComponent CrossDomainComp(this Entity entity)
		{
			return ((Entity)(((Entity)(entity)).SystemDomainComp())).GetComponent<CrossDomainComponent>();
		}

		public static CrossDomainStagingComponent CrossDomainStagingComp(this Entity entity)
		{
			return ((Entity)(((Entity)(entity)).SystemDomainComp())).GetComponent<CrossDomainStagingComponent>();
		}
	}
}
