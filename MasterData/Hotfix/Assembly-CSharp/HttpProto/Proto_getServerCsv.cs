using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_getServerCsv : Proto_Base
{
	private delegate void delegateCreateForm(int Shop, int ShopMall, int ShopDailyGift, int ShopType, int SystemOpen, int LevelEffect, int GachaItem, int GachaDetail, int GachaStage, int Activity, int ShopPay, int ActivitySign);

	public Proto_getServerCsvData DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/config/user/get" + SessionVarify.Get(), in_strArgs);
	}

	public Proto_getServerCsv()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(int Shop, int ShopMall, int ShopDailyGift, int ShopType, int SystemOpen, int LevelEffect, int GachaItem, int GachaDetail, int GachaStage, int Activity, int ShopPay, int ActivitySign)
	{
		_form = new WWWForm();
		AddValue("data", "{\"Shop\":" + Shop + ",\"ShopMall\":" + ShopMall + ",\"ShopDailyGift\":" + ShopDailyGift + ",\"ShopType\":" + ShopType + ",\"ShopPay\":" + ShopPay + ",\"SystemOpen\":" + SystemOpen + ",\"LevelEffect\":" + LevelEffect + ",\"GachaItem\":" + GachaItem + ",\"GachaDetail\":" + GachaDetail + ",\"GachaStage\":" + GachaStage + ",\"Activity\":" + Activity + ",\"ActivitySignIn\":" + ActivitySign + "}");
	}
}
