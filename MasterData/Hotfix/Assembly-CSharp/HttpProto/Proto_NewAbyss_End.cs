using System;
using System.Collections.Generic;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_NewAbyss_End : Proto_Base
{
	private delegate void delegateCreateForm(int stageId, int score, List<int> charaList, List<int> starList);

	public ProtoData_NewAbyss_EndResult DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/newAbyss/end" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_NewAbyss_End()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int stageId, int score, List<int> charaList, List<int> starList)
	{
		_form = new WWWForm();
		AddValue("stageId", stageId);
		AddValue("score", score);
		AddValue("charaList", Parser.GetJsonStringOfList(charaList));
		AddValue("starList", Parser.GetJsonStringOfList(starList));
	}
}
