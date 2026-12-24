namespace VGame.Model.Mail
{
	[ComponentOf(typeof(MailComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Persistent)]
	public class MailNetworkComponent : Entity, IAwake, IReset
	{
	}
}
