using System.Collections.Generic;
using App.GameLogic.Controller;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_GachaHistory : UIBase
{
	public UIComponent_GachaHistory[] gachaHistories = new UIComponent_GachaHistory[10];

	public Transform trans_itemList;

	public UILabel label_page;

	public UILabel label_gachaName;

	private int maxPage = 1;

	private int currPage;

	private Ctrl_Gacha _ctrlGacha;

	private Dictionary<int, List<GachaHistory>> gachaHistoryDic = new Dictionary<int, List<GachaHistory>>();

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_InitHistoryData>(CallBack_InitHistory);
		_ctrlGacha = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Gacha>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_InitHistoryData>(CallBack_InitHistory);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrlGacha.GetGachaHistory();
	}

	public void CallBack_InitHistory(GameData_GachaDetail detail, List<GachaHistory> list)
	{
		if (detail != null)
		{
			GLMisc.SetText(label_gachaName, detail.name);
		}
		if (list == null)
		{
			return;
		}
		gachaHistoryDic.Clear();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (i != 0 && i % 10 == 0)
			{
				num++;
			}
			if (!gachaHistoryDic.ContainsKey(num))
			{
				gachaHistoryDic.Add(num, new List<GachaHistory>());
			}
			gachaHistoryDic.get_Item(num).Add(list.get_Item(i));
		}
		if (list.Count >= 0)
		{
			maxPage = Mathf.CeilToInt((float)list.Count / 10f);
			SetPageNum();
		}
		RefreshHistoryList();
	}

	public void CallBack_ClickLeft()
	{
		if (currPage > 0)
		{
			currPage--;
			RefreshHistoryList();
			SetPageNum();
		}
	}

	public void CallBack_ClickRight()
	{
		if (currPage < maxPage - 1)
		{
			currPage++;
			RefreshHistoryList();
			SetPageNum();
		}
	}

	public void RefreshHistoryList()
	{
		GLMisc.HideAllChild(trans_itemList);
		if (!gachaHistoryDic.ContainsKey(currPage))
		{
			return;
		}
		List<GachaHistory> list = gachaHistoryDic.get_Item(currPage);
		for (int i = 0; i < list.Count; i++)
		{
			GachaHistory historyInfo = list.get_Item(i);
			if (i < gachaHistories.Length)
			{
				GLMisc.SetActive(gachaHistories[i], in_enable: true);
				gachaHistories[i].SetHistoryInfo(historyInfo);
			}
		}
	}

	private void SetPageNum()
	{
		if (maxPage == 0)
		{
			GLMisc.SetText(label_page, "0/0");
		}
		else
		{
			GLMisc.SetText(label_page, currPage + 1 + "/" + maxPage);
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
