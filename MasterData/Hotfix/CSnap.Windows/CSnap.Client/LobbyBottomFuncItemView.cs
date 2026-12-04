using System;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class LobbyBottomFuncItemView : UIListTemplateBase
{
	[SerializeField]
	public Button button;

	[SerializeField]
	public Image image_icon;

	[SerializeField]
	public UITextMeshPro text_cn;

	[SerializeField]
	public RedDotItem redDotItem;

	[SerializeField]
	public GameObject go_redDotNew;

	[SerializeField]
	public GameObject go_redDotReward;

	[SerializeField]
	public GameObject go_endTime;

	[SerializeField]
	public GameObject img_endTime;

	[SerializeField]
	public GameObject img_endTime_reward;

	[SerializeField]
	public UITextMeshPro txt_endTime;

	[SerializeField]
	public GameObject goSplitLine;

	private int funId;

	private long endTime;

	public void Refresh(FunctionOpen tbFuncOpen, UnityAction onButtonClick)
	{
		if (tbFuncOpen == null)
		{
			return;
		}
		if (button != null)
		{
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(onButtonClick);
		}
		if (image_icon != null)
		{
			UIUtils.SetImageAsync(tbFuncOpen.Icon, image_icon);
		}
		if (text_cn != null)
		{
			text_cn.SetText((ulong)tbFuncOpen.FunctionName);
		}
		string redDotNameByFuncId = RedDotNames.GetRedDotNameByFuncId(tbFuncOpen.Id);
		if (redDotItem != null)
		{
			redDotItem.SetCustomRefreshFunc(OnRedDotRefresh);
			redDotItem.BindRedDot(redDotNameByFuncId);
		}
		bool flag = false;
		if (redDotNameByFuncId == "MAIN_ACTIVITY" && go_endTime != null)
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			ModelActivity model = ModelFacade4Lobby.GetModel<ModelActivity>();
			model.GetActList(ref list);
			endTime = 0L;
			foreach (int item in list)
			{
				long actEndTime = model.GetActEndTime(item);
				if (actEndTime > 0 && endTime == 0L && actEndTime < endTime)
				{
					endTime = actEndTime;
				}
			}
			if (endTime > 0 && _lateUpdateId == 0)
			{
				flag = true;
			}
		}
		if (flag)
		{
			AddLateUpdate(15);
		}
		else
		{
			RemoveLateUpdate();
		}
	}

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		long num = endTime - serverTimeStampMs;
		bool flag = num < 43200000;
		UIUtils.SetActive(go_endTime, flag);
		if (flag)
		{
			txt_endTime.text = UIUtils.TimeSpan2StringNoUnit(TimeSpan.FromMilliseconds(num));
		}
	}

	private int OnRedDotRefresh(int arg)
	{
		if (redDotItem.GetKey() == "MAIN_ACTIVITY")
		{
			if ((arg & 1) > 0)
			{
				arg = 0;
				UIUtils.SetActive(go_redDotNew, flag: true);
			}
			else
			{
				UIUtils.SetActive(go_redDotNew, flag: false);
			}
			if ((arg & 4) > 0)
			{
				arg = 0;
				UIUtils.SetActive(go_redDotReward, flag: true);
			}
			else
			{
				UIUtils.SetActive(go_redDotReward, flag: false);
			}
			return arg;
		}
		if (redDotItem.GetKey() == "MAIN_SHOP")
		{
			bool flag = false;
			if (ModelFacade4Lobby.GetModel<ModelShop>().IsShopPageFree(0))
			{
				flag = true;
				arg = 0;
			}
			UIUtils.SetActive(go_redDotNew, flag: false);
			UIUtils.SetActive(go_redDotReward, flag);
		}
		else if (!(redDotItem.GetKey() == "MAIN_EMAIL"))
		{
			UIUtils.SetActive(go_redDotNew, flag: false);
			UIUtils.SetActive(go_redDotReward, flag: false);
		}
		return arg;
	}
}
