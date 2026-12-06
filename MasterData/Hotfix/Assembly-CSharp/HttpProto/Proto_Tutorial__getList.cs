using System;

namespace HttpProto;

[Serializable]
public class Proto_Tutorial__getList : Proto_Base
{
	public ProtoData_Tutorial__getList[] TUTORIAL_LIST;

	public ProtoData_Tutorial__getList[] _TUTORIAL_LIST => TUTORIAL_LIST ?? new ProtoData_Tutorial__getList[0];

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/gettutorial" + SessionVarify.Get(), in_strArgs);
	}
}
