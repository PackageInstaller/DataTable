namespace VGame.Model.MyIdol
{
	[ComponentOf(typeof(MyIdolComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Persistent)]
	public class MyIdolNetworkComponent : Entity, IAwake, IReset
	{
	}
}
