using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_Shop_DailyGift : Proto_Base
{
	private delegate void delegateCreateForm(int id);

	public Protodata_Shop_DailyGift DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/shop/buy/daily/gift" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_Shop_DailyGift()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int id)
	{
		_form = new WWWForm();
		AddValue("id", id.ToString());
	}
}
