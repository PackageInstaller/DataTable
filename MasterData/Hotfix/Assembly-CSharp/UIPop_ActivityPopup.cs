using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_ActivityPopup : UIBase
{
	private static readonly string PREFAB_PATH = "Prefab/UI/ActivityPopup/";

	public Transform trans_panelTypes;

	public UILabel label_time;

	public GameObject uiObj_todayNotTip;

	public UI2DSprite sprite_tip;

	private List<GameData_ActivityPopup> _showPopups = new List<GameData_ActivityPopup>();

	private List<GameObject> _listPopup = new List<GameObject>();

	private GameData_ActivityPopup _activityPopup;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityPopup_ShowPanel>(ShowPanel);
		_listPopup.Clear();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityPopup_ShowPanel>(ShowPanel);
	}

	private void ShowPanel(List<GameData_ActivityPopup> popups)
	{
		_showPopups = popups;
		if (_showPopups == null || _showPopups.Count == 0)
		{
			closeMe();
			return;
		}
		PushPanel();
		RefreshTodayNoCall();
	}

	private void PushPanel()
	{
		_activityPopup = _showPopups.get_Item(0);
		for (int i = 0; i < _listPopup.Count; i++)
		{
			GLMisc.SetActive(_listPopup.get_Item(i), in_enable: false);
		}
		RefreshPanel();
		Singleton<PopupManager>.Get().AddShowedPopup(_activityPopup.ID);
		_showPopups.RemoveAt(0);
	}

	private void RefreshPanel()
	{
		if (_activityPopup == null)
		{
			return;
		}
		GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>($"{PREFAB_PATH}Type{_activityPopup.subType}");
		if (gameObject != null)
		{
			Vector3 one = Vector3.one;
			Vector3 localPosition = gameObject.transform.localPosition;
			Quaternion localRotation = gameObject.transform.localRotation;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, trans_panelTypes);
			if (gameObject2 != null)
			{
				gameObject2.transform.localScale = one;
				gameObject2.transform.localRotation = localRotation;
				gameObject2.transform.localPosition = localPosition;
				Misc.SetLayer(gameObject2.gameObject, trans_panelTypes.gameObject.layer);
				GLMisc.SetActive(gameObject2, in_enable: true);
				Transform transform = gameObject2.transform.Find("btnGoto");
				if (transform != null)
				{
					UIEventListener uIEventListener = UIEventListener.Get(transform.gameObject);
					uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(CB_ClickGotoBtn));
				}
				Transform transform2 = gameObject2.transform.Find("DetailBtn1");
				if (transform2 != null)
				{
					UIEventListener uIEventListener2 = UIEventListener.Get(transform2.gameObject);
					uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(CB_ClickGoto2Btn));
				}
				_listPopup.Add(gameObject2);
			}
		}
		GLMisc.SetText(label_time, _activityPopup.display_date);
		GLMisc.SetActive(uiObj_todayNotTip, _activityPopup.no_display == 0);
	}

	private void RefreshTodayNoCall()
	{
		if (GLMisc.CheckTodayNotTip(PopupManager.POPUP_TODAY_NOT_TIP))
		{
			GLMisc.SetColor(sprite_tip, "FF8560");
		}
		else
		{
			GLMisc.SetColor(sprite_tip, "000000");
		}
	}

	public void CB_ClickTodayNoCall()
	{
		if (GLMisc.CheckTodayNotTip(PopupManager.POPUP_TODAY_NOT_TIP))
		{
			GLMisc.ResetTodayNotTip(PopupManager.POPUP_TODAY_NOT_TIP);
		}
		else
		{
			GLMisc.SetTodayNotTip(PopupManager.POPUP_TODAY_NOT_TIP);
		}
		RefreshTodayNoCall();
	}

	public void CB_ClickGotoBtn(GameObject go)
	{
		if (_activityPopup != null && !_activityPopup.gotoUI.IsNullOrEmpty())
		{
			HelperGotoUI.Go(_activityPopup.gotoUI);
		}
	}

	public void CB_ClickGoto2Btn(GameObject go)
	{
		if (_activityPopup != null && !_activityPopup.gotoButton.IsNullOrEmpty())
		{
			HelperGotoUI.Go(_activityPopup.gotoButton);
		}
	}

	public void CB_ClosePanel()
	{
		if (_showPopups.Count > 0)
		{
			PushPanel();
		}
		else
		{
			closeMe();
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
