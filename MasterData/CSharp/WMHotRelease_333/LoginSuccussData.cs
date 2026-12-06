public class LoginSuccussData
{
	public string uid;

	public string uid3rd;

	public int areaId;

	public string token;

	public string maintainTips;

	public string ip;

	public int port;

	public int checkInterval;

	public int checkTimeout;

	public int timeZoneOffset;

	public string product_id_first;

	public string groupId = "0";

	public int loginDayth;

	public LoginSuccussData(string uid, string uid3rd, int areaId, string token, string maintainTips, string ip, int port, int checkInterval, int checkTimeout, int timeZoneOffset, string product_id_first, string groupId, int loginDayth)
	{
		this.uid = uid;
		this.uid3rd = uid3rd;
		this.areaId = areaId;
		this.token = token;
		this.maintainTips = maintainTips;
		this.ip = ip;
		this.port = port;
		this.checkInterval = checkInterval;
		this.checkTimeout = checkTimeout;
		this.timeZoneOffset = timeZoneOffset;
		this.product_id_first = product_id_first;
		this.groupId = groupId;
		this.loginDayth = loginDayth;
	}
}
