using System.Collections.Generic;
using UnityEngine;

public static class DrawCardHelper
{
	public static void GetDrawCardDataFromNetInfo(Dictionary<string, object> cardDic, WMCallBackBool callBackBool, bool isTen = false, bool isNewPlayerPool = false, WMCallBackVoid RefreshGetNewPlayerPool = null)
	{
		ResFinalData resFinalData = new ResFinalData();
		if (cardDic.ContainsKey("cardArr"))
		{
			List<object> list = cardDic.get_Item("cardArr") as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				resFinalData.CardIdList.Add(int.Parse(list.get_Item(i).ToString()));
			}
		}
		if (cardDic.ContainsKey("newCard"))
		{
			List<object> list2 = cardDic.get_Item("newCard") as List<object>;
			for (int j = 0; j < list2.Count; j++)
			{
				if (!resFinalData.NewCardIdList.Contains(int.Parse(list2.get_Item(j).ToString())))
				{
					resFinalData.NewCardIdList.Add(int.Parse(list2.get_Item(j).ToString()));
				}
			}
		}
		ResFinalData medalData = new ResFinalData();
		if (cardDic.ContainsKey("resItem"))
		{
			List<object> list3 = cardDic.get_Item("resItem") as List<object>;
			medalData.ResList = new List<object>();
			for (int k = 0; k < list3.Count; k++)
			{
				Dictionary<string, object> dictionary = list3.get_Item(k) as Dictionary<string, object>;
				if (int.Parse(dictionary.get_Item("r_type").ToString()) != 1 && int.Parse(dictionary.get_Item("r_num").ToString()) != 0)
				{
					medalData.ResList.Add(dictionary);
				}
			}
		}
		CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, resFinalData, (bool isDrawAgain) =>
		{
			CommonResSceneCtrl.inst.ShowAll(medalData, (bool flag) =>
			{
				callBackBool?.Invoke(isDrawAgain);
			}, isDrawCard: false);
		}, isDrawCard: true, needShowBlurBg: false, isNewPlayerPool, (Dictionary<string, object> dic) =>
		{
			if (dic.ContainsKey("resItem"))
			{
				List<object> list4 = dic.get_Item("resItem") as List<object>;
				medalData.ResList = new List<object>();
				for (int l = 0; l < list4.Count; l++)
				{
					Dictionary<string, object> dictionary2 = list4.get_Item(l) as Dictionary<string, object>;
					if (int.Parse(dictionary2.get_Item("r_type").ToString()) != 1 && int.Parse(dictionary2.get_Item("r_num").ToString()) != 0)
					{
						medalData.ResList.Add(dictionary2);
					}
				}
			}
			RefreshGetNewPlayerPool?.Invoke();
		});
	}

	public static int GetDefaultScene()
	{
		List<int> list = new List<int>();
		string[] array = LogicCache.GetDicByKey(0, LogicCache.DicDrawCardConfig).get_Item("draw_card_scene_order").Split(';');
		string[] array2 = array;
		foreach (string s in array2)
		{
			list.Add(int.Parse(s));
		}
		if (!LocalPlayer.inst.model.had_new_player_draw)
		{
			list.Remove(1);
		}
		if (list.Contains(1))
		{
			return 1;
		}
		Dictionary<int, long>.KeyCollection keys = LocalPlayer.inst.model.drawCardStartTimeDic.Keys;
		foreach (int item in keys)
		{
			if (!MainSceneNoticeUICtrl.CheckDrawCardPool(item))
			{
				list.Remove(item);
			}
		}
		if (list.Count == 0)
		{
			Debug.LogError("检查没有可以进入的卡池,默认进入普通池");
			return 2;
		}
		return list.get_Item(0);
	}
}
