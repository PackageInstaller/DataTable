namespace Model;

public class QuestionnaireData
{
	public ulong mailId;

	public string link;

	public bool hasRed;

	public int carouselId;

	public QuestionnaireData(MailData mailData, bool hasRed)
	{
		mailId = mailData.mailId;
		link = mailData.GetMailContent();
		this.hasRed = hasRed;
		carouselId = mailData.carouselId;
	}
}
