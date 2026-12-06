using System;

namespace HttpProto;

[Serializable]
public class Proto_characterInfo : Proto_Base
{
	public ProtoData_characterInfo_DATA DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/chara/get/list" + SessionVarify.Get(), in_strArgs);
	}
}
