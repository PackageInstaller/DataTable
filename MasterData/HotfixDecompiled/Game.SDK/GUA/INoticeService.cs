namespace GUA
{
	public interface INoticeService
	{
		event OnResultHandler<GUANoticeRet> NoticeResultEvents;

		string LoadNoticeData(string noticeGroup, string language, string region, string partition, string extraJson = "");
	}
}
