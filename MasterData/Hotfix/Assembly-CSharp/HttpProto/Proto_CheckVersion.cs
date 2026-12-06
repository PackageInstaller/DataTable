using System;

namespace HttpProto;

[Serializable]
public class Proto_CheckVersion : Proto_Base
{
	public string status;

	public string notice;

	public int notice_show_type;

	public long notice_updated_at;

	public string agreement;

	public long agreement_updated_at;

	public string res_version;

	public string res_addr;

	public string res_gamever;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/version/check/{0}", in_strArgs);
	}
}
