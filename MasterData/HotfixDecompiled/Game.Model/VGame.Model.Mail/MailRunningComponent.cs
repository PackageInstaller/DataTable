namespace VGame.Model.Mail
{
	[ComponentOf(typeof(MailComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class MailRunningComponent : Entity, IAwake
	{
	}
}
