namespace VGame.Battle.API
{
	public abstract class SwitchableSystemDomainHandler<TRoot> : SwitchableSystemDomainHandler where TRoot : Entity, IAwake
	{
		public TRoot Owner { get; set; }
	}
}
