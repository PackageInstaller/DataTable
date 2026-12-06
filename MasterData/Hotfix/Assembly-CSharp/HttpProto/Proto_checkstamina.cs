using System;

namespace HttpProto;

[Serializable]
public class Proto_checkstamina : Proto_Base
{
	public ProtoData_checkstamina_DATA DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/player/checkstamina" + SessionVarify.Get(), in_strArgs);
	}
}
