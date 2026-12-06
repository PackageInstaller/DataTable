using System;
using System.Collections.Generic;
using GameLogic.Helper;

namespace HttpProto;

[Serializable]
public class Proto_Equip__SuitDecompose : Proto_Base
{
	private delegate void delegateCreateForm(List<VecLongInt> in_list);

	public ProtoData_Equip__SuitDecompose DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newequip/suit/decompose" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Equip__SuitDecompose()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(List<VecLongInt> in_list)
	{
		AddValue("itemList", Parser.GetJsonStringOfDecomposeList(in_list));
	}
}
