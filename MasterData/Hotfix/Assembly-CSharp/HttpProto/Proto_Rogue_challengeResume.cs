using System;

namespace HttpProto;

[Serializable]
public class Proto_Rogue_challengeResume : Proto_Base
{
	public ProtoData_Rogue_challengeResume DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/rogue/resume" + SessionVarify.Get(), in_strArgs);
	}
}
