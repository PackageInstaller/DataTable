using Azur.Gameplay.Modules.AzurSystem;

namespace Lens.Gameplay.UI;

public class AnnouncementMetaData
{
	private string title;

	private string content;

	private string language;

	public AnnouncementMetaData(AnnouncementRespondMetaData _announcementRespondMetaData)
	{
		title = _announcementRespondMetaData.title;
		content = _announcementRespondMetaData.content;
		language = _announcementRespondMetaData.language;
	}

	public string GetTitle()
	{
		return title;
	}

	public string GetContent()
	{
		return content;
	}

	public string GetLanguage()
	{
		return language;
	}
}
