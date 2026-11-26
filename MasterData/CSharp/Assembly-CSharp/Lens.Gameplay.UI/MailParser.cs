namespace Lens.Gameplay.UI;

public class MailParser : IServerParser
{
	private MailStore _mailStore => StoreManager.GetStore<MailStore>();

	public void Dispose()
	{
	}
}
