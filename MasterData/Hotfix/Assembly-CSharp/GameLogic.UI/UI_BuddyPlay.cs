using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_BuddyPlay : UIBase
{
	private static readonly string PREFAB_PATH = "Prefab/UI/BuddyPlay/";

	public UILabel uiLabel_time;

	public Transform uiTrans_addTo;

	public UIGrid uiGrid_reward;

	public GameObject[] arrObj_star = new GameObject[5];

	public UI2DSprite uiSprite_element;

	public UILabel uiLabel_name;

	public GameObject uiObj_unreach;

	public GameObject uiObj_reach;

	public GameObject uiObj_got;

	private Ctrl_BuddyPlay _ctrl;

	private long _deadline;

	private List<UIComponent_item> _listComponent = new List<UIComponent_item>();

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_BuddyPlay_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_BuddyPlay_RefreshRewards>(CallBack_RefreshRewards);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BuddyPlay>();
		_deadline = 0L;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_BuddyPlay", PrefabName);
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		RefreshCountDown();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_BuddyPlay_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_BuddyPlay_RefreshRewards>(CallBack_RefreshRewards);
	}

	public void CB_Play()
	{
		_ctrl.RP_PlayBuddy();
	}

	public void CB_GetRewards()
	{
		_ctrl.RP_GetRewards();
	}

	public void CB_Check()
	{
		_ctrl.RP_CheckInfo();
	}

	private void CallBack_RefreshData(CompBuddyPlay buddyPlay, Buddy current)
	{
		if (!buddyPlay.Valid())
		{
			return;
		}
		GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>($"{PREFAB_PATH}{buddyPlay.Data.buddyId}");
		if (gameObject != null)
		{
			Vector3 one = Vector3.one;
			Vector3 localPosition = gameObject.transform.localPosition;
			Quaternion localRotation = gameObject.transform.localRotation;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, uiTrans_addTo);
			if (gameObject2 != null)
			{
				gameObject2.transform.localScale = one;
				gameObject2.transform.localRotation = localRotation;
				gameObject2.transform.localPosition = localPosition;
				Misc.SetLayer(gameObject2.gameObject, uiTrans_addTo.gameObject.layer);
			}
		}
		_deadline = buddyPlay.Activity.EndTimestamp;
		RefreshBuddyInfo(current);
		ClearComponent();
		List<VecInt2> listCommonItem = GLMisc.ParseMultiVec2FromStr_noCache(buddyPlay.Data.rewards);
		UpdateUI(listCommonItem);
		uiGrid_reward.Reposition();
		RefreshCountDown();
	}

	private void CallBack_RefreshRewards(int state)
	{
		GLMisc.SetActive(uiObj_unreach, state == 0);
		GLMisc.SetActive(uiObj_reach, state == 1);
		GLMisc.SetActive(uiObj_got, state == 2);
	}

	private void RefreshBuddyInfo(Buddy current)
	{
		if (current != null)
		{
			for (int i = 0; i < arrObj_star.Length; i++)
			{
				GLMisc.SetActive(arrObj_star[i], i < current.Stars);
			}
			uiLabel_name.text = current.BindChar.Name;
			uiSprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().BuddyPlay.GetSprite("element" + current.ElementType);
			int type = GLMisc.ParseStringToInt(current.ElementType);
			uiSprite_element.color = CommonColor.GetElementColor(type);
		}
	}

	private void RefreshCountDown()
	{
		if (_deadline <= 0)
		{
			return;
		}
		long num = _deadline - Misc.GetServerTime_tsSec();
		if (num > 0)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(num);
			if (timeSpan.TotalHours > 24.0)
			{
				uiLabel_time.text = string.Format(Localization.Get("UI_MaiQi_CountDown"), timeSpan.Days, timeSpan.Hours);
			}
			else
			{
				uiLabel_time.text = string.Format(Localization.Get("UI_MaiQi_CountDown2"), timeSpan.Hours, timeSpan.Minutes);
			}
		}
		else
		{
			uiLabel_time.text = "--";
		}
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.SetActive(_listComponent.get_Item(i), in_enable: false);
			UnityEngine.Object.Destroy(_listComponent.get_Item(i).gameObject);
		}
		_listComponent.Clear();
	}

	private void UpdateUI(List<VecInt2> listCommonItem)
	{
		if (listCommonItem == null)
		{
			return;
		}
		for (int i = 0; i < listCommonItem.Count; i++)
		{
			if (listCommonItem.get_Item(i).x != 0)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(listCommonItem.get_Item(i).x);
				if (data != null)
				{
					CreateComponent(data, listCommonItem.get_Item(i).y);
				}
			}
		}
	}

	private void CreateComponent(GameData_Item itemData, int count)
	{
		if (itemData == null)
		{
			return;
		}
		UIComponent_item uIComponent = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, uiGrid_reward.transform);
		if (!(uIComponent == null))
		{
			uIComponent.RefreshData(itemData, (GameObject obj) =>
			{
				CommonUI.ShowCommonItemTips(itemData);
			});
			uIComponent.RefreshCount(count);
			_listComponent.Add(uIComponent);
		}
	}
}
