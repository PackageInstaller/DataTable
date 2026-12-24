namespace VGame.Model.Mail
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.Mail)]
	public class MailComponent : Entity, IAwake, IReset
	{
		public int CurrentMailType;

		public List<MailData> PendingMergeMails = new List<MailData>();

		public List<MailData> MailList { get; set; } = new List<MailData>();
	}
}
