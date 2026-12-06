using System.Collections.Generic;

public class CommonResSceneCtrl
{
	private static CommonResSceneCtrl _inst;

	public static CommonResSceneCtrl inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new CommonResSceneCtrl();
			}
			return _inst;
		}
	}

	public void ShowAll(ResFinalData data, WMCallBackBool closeCallBack, bool isDrawCard, string resShowSceneTitle = null, bool canOnClicked = true)
	{
		data.ResList = CheckResReview(data.ResList);
		CommonResScene.ResClassify(data);
		CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, data, closeCallBack, isDrawCard, needShowBlurBg: true, isNewPlayerPool: false, null, resShowSceneTitle, canOnClicked);
	}

	public void ShowItems(string data, WMCallBackBool closeCallBack, bool isDrawCard, bool canOnClicked = true)
	{
		ShowItemsWithParent(data, closeCallBack, isDrawCard, canOnClicked);
	}

	public void ShowRechargeDeliveryRes(string data, WMCallBackBool closeCallBack, string resShowSceneTitle = null)
	{
		string[] array = data.Split(';');
		ResFinalData resFinalData = new ResFinalData();
		resFinalData.ResList = new List<object>();
		for (int i = 0; i < array.Length; i++)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string[] array2 = array[i].Split('-');
			string value = array2[0];
			string value2 = array2[1];
			string value3 = array2[2];
			dictionary.Add("r_type", value);
			dictionary.Add("r_id", value2);
			dictionary.Add("r_num", value3);
			resFinalData.ResList.Add(dictionary);
		}
		ShowRechargeDeliveryRes(resFinalData, closeCallBack, resShowSceneTitle);
	}

	public void ShowRechargeDeliveryRes(ResFinalData resData, WMCallBackBool closeCallBack, string resShowSceneTitle = null)
	{
		resData.ResList = CheckResReview(resData.ResList);
		CommonResScene.ResClassify(resData);
		ShowCardThenSkinThenOtherRes(resData, closeCallBack, resShowSceneTitle);
	}

	private void ShowCardThenSkinThenOtherRes(ResFinalData resData, WMCallBackBool closeCallBack, string resShowSceneTitle = null)
	{
		if (resData.CardIdList.Count > 0)
		{
			ResFinalData resFinalData = new ResFinalData();
			resFinalData.CardIdList = resData.CardIdList;
			resFinalData.NewCardIdList = resData.NewCardIdList;
			CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, resFinalData, (bool isDrawAgain) =>
			{
				ShowCardSkinThenOtherRes(resData, closeCallBack, resShowSceneTitle);
			}, isDrawCard: false);
		}
		else
		{
			ShowCardSkinThenOtherRes(resData, closeCallBack, resShowSceneTitle);
		}
	}

	private void ShowCardSkinThenOtherRes(ResFinalData resData, WMCallBackBool closeCallBack, string resShowSceneTitle = null)
	{
		if (resData.SkinList.Count > 0)
		{
			ResFinalData resFinalData = new ResFinalData();
			resFinalData.SkinList = resData.SkinList;
			CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, resFinalData, (bool isDrawAgain) =>
			{
				ShowResExceptCardAndCardSkin(resData, closeCallBack, resShowSceneTitle);
			}, isDrawCard: false);
		}
		else
		{
			ShowResExceptCardAndCardSkin(resData, closeCallBack, resShowSceneTitle);
		}
	}

	private void ShowResExceptCardAndCardSkin(ResFinalData resData, WMCallBackBool closeCallBack, string resShowSceneTitle = null)
	{
		ResFinalData resFinalData = new ResFinalData();
		foreach (object res in resData.ResList)
		{
			Dictionary<string, object> dictionary = res as Dictionary<string, object>;
			int num = int.Parse(dictionary.get_Item("r_type").ToString());
			int num2 = int.Parse(dictionary.get_Item("r_id").ToString());
			if (num != 1 && (num != 6 || LogicCache.DicCardCommanderConfig.ContainsKey(int.Parse(LogicCache.DicSkinAloneIdConfig.get_Item(num2.ToString()).get_Item("cardId")))))
			{
				resFinalData.ResList.Add(res);
			}
		}
		if (resFinalData.ResList.Count == 0)
		{
			closeCallBack?.Invoke(value: false);
		}
		else
		{
			CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, resFinalData, closeCallBack, isDrawCard: false, needShowBlurBg: true, isNewPlayerPool: false, null, resShowSceneTitle);
		}
	}

	public void ShowItemsWithParent(string data, WMCallBackBool closeCallBack, bool isDrawCard, bool canOnClicked = true)
	{
		string[] array = data.Split(';');
		ResFinalData resFinalData = new ResFinalData();
		resFinalData.ResList = new List<object>();
		for (int i = 0; i < array.Length; i++)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string[] array2 = array[i].Split('-');
			string value = array2[0];
			string value2 = array2[1];
			string value3 = array2[2];
			dictionary.Add("r_type", value);
			dictionary.Add("r_id", value2);
			dictionary.Add("r_num", value3);
			resFinalData.ResList.Add(dictionary);
		}
		ShowAll(resFinalData, closeCallBack, isDrawCard, null, canOnClicked);
	}

	public List<object> CheckResReview(List<object> resList)
	{
		List<object> list = new List<object>();
		for (int i = 0; i < resList.Count; i++)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Dictionary<string, object> dictionary2 = resList.get_Item(i) as Dictionary<string, object>;
			string value = dictionary2.get_Item("r_type").ToString();
			string value2 = dictionary2.get_Item("r_id").ToString();
			int num = int.Parse(dictionary2.get_Item("r_num").ToString());
			for (int j = 0; j < list.Count; j++)
			{
				Dictionary<string, object> dictionary3 = list.get_Item(j) as Dictionary<string, object>;
				if (dictionary3.ContainsValue(value2))
				{
					dictionary3.set_Item("r_num", (object)(num + int.Parse(dictionary3.get_Item("r_num").ToString())));
					break;
				}
				if (j == list.Count - 1)
				{
					dictionary.set_Item("r_type", (object)value);
					dictionary.set_Item("r_id", (object)value2);
					dictionary.set_Item("r_num", (object)0);
					list.Add(dictionary);
				}
			}
			if (list.Count == 0)
			{
				list.Add(dictionary2);
			}
		}
		return list;
	}
}
