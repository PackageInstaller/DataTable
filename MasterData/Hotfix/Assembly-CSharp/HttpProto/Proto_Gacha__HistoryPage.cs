using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Gacha__HistoryPage : Proto_Base
{
	private delegate void delegateCreateForm(int pageNum, int pageSize, int type);

	public ProtoData_Gacha__historyData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/gacha/history/page" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Gacha__HistoryPage()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int pageNum, int pageSize, int type)
	{
		_form = new WWWForm();
		AddValue("pageNum", pageNum.ToString());
		AddValue("pageSize", pageSize.ToString());
		AddValue("type", type.ToString());
	}
}
