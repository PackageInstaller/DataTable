using System;

namespace HttpProto;

[Serializable]
public class Proto_Avg_GetSkillPool : Proto_Base
{
	public int[] DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/avg/get/skills" + SessionVarify.Get(), in_strArgs);
	}
}
