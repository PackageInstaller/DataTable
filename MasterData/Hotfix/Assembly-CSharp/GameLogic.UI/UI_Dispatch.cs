using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Dispatch : UIBase
{
	private static readonly string DISPATCH_MAP_PATH = "Dispatch/Area";

	private static readonly int AREA_COUNT = 4;

	public GameObject[] arrObj_areaLock = new GameObject[AREA_COUNT];

	public UILabel[] arrLabel_areaNameSelect = new UILabel[AREA_COUNT];

	public UILabel[] arrLabel_areaNameUnselect = new UILabel[AREA_COUNT];

	public Transform[] arrTrans_areaRed = new Transform[AREA_COUNT];

	public GameObject[] arrObj_areaBg = new GameObject[AREA_COUNT];

	public DEffect_Toggle deToggle_area;

	public UICtrl_dispatchEntry uiCtrl_entryList;

	public UITexture uiTexture_map;

	public GameObject uiObj_arrowLeft;

	public GameObject uiObj_arrowRight;

	public GameObject uiObj_ap;

	public UILabel uiLabel_ap;

	public UILabel uiLabel_apTimeText;

	public UILabel uiLabel_apTime;

	public GameObject uiObj_team;

	public UIWidget uiWidget_teamTip;

	public UIWidget uiWidget_teamBg;

	public UILabel uiLabel_teamCountTip;

	public UILabel uiLabel_teamCount;

	private bool _isShowPop;

	private Camera _camera;

	private Ctrl_Dispatch _ctrl;

	private List<UIComponent_dispatch> _listEntry = new List<UIComponent_dispatch>();

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_RefreshMap>(CallBack_RefreshMap);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_RefreshEntry>(CallBack_RefreshEntry);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_RefreshArea>(CallBack_RefreshArea);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_RefreshAp>(CallBack_RefreshAp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_RefreshApTime>(CallBack_RefreshApTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_RefreshTeamCount>(CallBack_RefreshTeamCount);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_RefreshAreaRedPoint>(CallBack_RefreshRedPoint);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchBegin>(CallBack_ClosePopup);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Dispatch>();
		_camera = MonoSingleton<GUIRoot>.Get().UICamera;
		uiWidget_teamTip.alpha = (_isShowPop ? 1 : 0);
		GLMisc.SetActive(uiObj_ap, in_enable: false);
		GLMisc.SetActive(uiObj_team, in_enable: false);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Dispatch_Title", PrefabName);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_RefreshMap>(CallBack_RefreshMap);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_RefreshEntry>(CallBack_RefreshEntry);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_RefreshArea>(CallBack_RefreshArea);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_RefreshAp>(CallBack_RefreshAp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_RefreshApTime>(CallBack_RefreshApTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_RefreshTeamCount>(CallBack_RefreshTeamCount);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_RefreshAreaRedPoint>(CallBack_RefreshRedPoint);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchBegin>(CallBack_ClosePopup);
		_listEntry.Clear();
		_listEntry = null;
		_camera = null;
	}

	public void CB_SwitchArea1()
	{
		_ctrl.RP_RefreshArea(1, (int area) =>
		{
			deToggle_area.SwitchTo(area - 1);
		});
	}

	public void CB_SwitchArea2()
	{
		_ctrl.RP_RefreshArea(2, (int area) =>
		{
			deToggle_area.SwitchTo(area - 1);
		});
	}

	public void CB_SwitchArea3()
	{
		_ctrl.RP_RefreshArea(3, (int area) =>
		{
			deToggle_area.SwitchTo(area - 1);
		});
	}

	public void CB_SwitchArea4()
	{
		_ctrl.RP_RefreshArea(4, (int area) =>
		{
			deToggle_area.SwitchTo(area - 1);
		});
	}

	public void CB_SwitchLeft()
	{
		_ctrl.RP_SwitchLeft((int area) =>
		{
			deToggle_area.SwitchTo(area - 1);
		});
	}

	public void CB_SwitchRight()
	{
		_ctrl.RP_SwitchRight((int area) =>
		{
			deToggle_area.SwitchTo(area - 1);
		});
	}

	public void CB_CheckTip()
	{
		_isShowPop = !_isShowPop;
		uiWidget_teamTip.alpha = (_isShowPop ? 1 : 0);
	}

	private void CallBack_RefreshEntry(List<CompDispatch> listEntry)
	{
		uiCtrl_entryList.RefreshData(listEntry, (CompDispatch data) =>
		{
			_ctrl.RP_SetEntry(data);
		});
	}

	private void CallBack_RefreshMap(GameData_DispatchArea area)
	{
		if (area != null)
		{
			uiTexture_map.mainTexture = GLMisc.LoadUITexture(area.icon, DISPATCH_MAP_PATH);
			GLMisc.SetActive(uiObj_arrowLeft, area.ID > 1);
			GLMisc.SetActive(uiObj_arrowRight, area.ID < AREA_COUNT);
			PlayAnim(area.ID);
		}
	}

	private void CallBack_RefreshArea(List<GameData_DispatchArea> areas, List<bool> states)
	{
		for (int i = 0; i < AREA_COUNT; i++)
		{
			if (i < areas.Count && i < states.Count)
			{
				GLMisc.SetActive(arrObj_areaLock[i], !states.get_Item(i));
				arrLabel_areaNameSelect[i].text = areas.get_Item(i).name;
				arrLabel_areaNameUnselect[i].text = areas.get_Item(i).name;
			}
			else
			{
				GLMisc.SetActive(arrObj_areaLock[i], in_enable: true);
			}
		}
	}

	private void CallBack_RefreshAp(int current, int max)
	{
		uiLabel_ap.text = string.Format(Localization.Get("UI_Dispatch_ApPoint"), current, max);
		GLMisc.SetActive(uiObj_ap, in_enable: true);
	}

	private void CallBack_RefreshApTime(int minutes)
	{
		if (minutes > 0)
		{
			GLMisc.SetActive(uiLabel_apTime.gameObject, in_enable: true);
			GLMisc.SetActive(uiLabel_apTimeText.gameObject, in_enable: true);
			TimeSpan span = TimeSpan.FromMinutes(minutes);
			uiLabel_apTime.text = GLMisc.FormatTime(span);
		}
		else
		{
			GLMisc.SetActive(uiLabel_apTime.gameObject, in_enable: false);
			GLMisc.SetActive(uiLabel_apTimeText.gameObject, in_enable: false);
		}
	}

	private void CallBack_RefreshTeamCount(int current, int max)
	{
		uiLabel_teamCount.text = current + "/" + max;
		uiLabel_teamCountTip.text = current + "/" + max;
		GLMisc.SetActive(uiObj_team, in_enable: true);
	}

	private void CallBack_RefreshRedPoint(int areaId, bool showRed)
	{
		if (areaId > 0 && areaId <= arrTrans_areaRed.Length)
		{
			GLMisc.SetRedPoint(arrTrans_areaRed[areaId - 1], showRed);
		}
	}

	private void CallBack_ClosePopup(Touch touch)
	{
		if (!(_camera == null) && _isShowPop)
		{
			Vector3 position = uiWidget_teamBg.gameObject.transform.position;
			position = _camera.WorldToScreenPoint(position);
			Vector3 zero = Vector3.zero;
			zero.x = touch.position.x;
			zero.y = touch.position.y;
			if (!(touch.position.x >= position.x - (float)uiWidget_teamBg.width) || !(touch.position.x <= position.x) || !(touch.position.y >= position.y) || !(touch.position.y <= position.y + (float)uiWidget_teamBg.height))
			{
				uiWidget_teamTip.alpha = 0f;
				_isShowPop = false;
			}
		}
	}

	private void PlayAnim(int areaId)
	{
		for (int i = 0; i < arrObj_areaBg.Length; i++)
		{
			if (i + 1 == areaId)
			{
				GameObject gameObject = arrObj_areaBg[i];
				GLMisc.SetActive(gameObject, in_enable: true);
				GLMisc.HideAllChild(gameObject.transform);
				for (int j = 0; j < gameObject.transform.childCount; j++)
				{
					Transform child = GLMisc.GetChild(gameObject.transform, (j + 1).ToString());
					if (j == 4)
					{
						GLMisc.SetActive(child, in_enable: true);
						continue;
					}
					DelayInvoke(0.1f + (float)j * 0.1f, () =>
					{
						GLMisc.SetActive(child, in_enable: true);
					});
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_areaBg[i], in_enable: false);
			}
		}
	}
}
