using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_ActivityEntrance : UIBase
{
	public NewCommonLoopScrollList loopScrollList;

	public DEffect_Toggle toggle_bottom;

	private Ctrl_ActivityEntrance _ctrl;

	private List<CommonActivityData> _listAct = new List<CommonActivityData>();

	public string TexturePath = "ActivityEntrance";

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_ActivityStatusChanged>(RefreshList);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Activity_RewardGet>(RefreshList);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		loopScrollList.useAnim = true;
		loopScrollList.refreshFunc = RenderFunc;
		CB_ClickSelectBtn1();
		loopScrollList.useAnim = false;
	}

	public void CB_ClickSelectBtn1()
	{
		toggle_bottom.SwitchTo(0, () =>
		{
			RefreshData(0);
			RefreshList();
		});
	}

	public void CB_ClickSelectBtn2()
	{
		toggle_bottom.SwitchTo(1, () =>
		{
			RefreshData(1);
			RefreshList();
		});
	}

	public void RefreshList()
	{
		GLMisc.SetActive(loopScrollList.uiComponent.gameObject, in_enable: false);
		loopScrollList.RefreshList(_listAct.Count);
		loopScrollList.GetComponent<UIScrollView>().disableDragIfFits = false;
	}

	private void RefreshData(int recharge)
	{
		_listAct.Clear();
		List<CommonActivityData> activatedDataList = _ctrl.GetActivatedDataList();
		for (int i = 0; i < activatedDataList.Count; i++)
		{
			if (activatedDataList.get_Item(i) == null || activatedDataList.get_Item(i).csvData == null)
			{
				continue;
			}
			GameData_ActivityEx data = Singleton<DataHub>.Get().GetData<GameData_ActivityEx>(activatedDataList.get_Item(i).csvData.ID);
			if (data != null)
			{
				long num = (string.IsNullOrEmpty(data.hide_date) ? 0 : ((long)(Misc.TimeStringDataTime(data.hide_date) - Misc.LocalDateTime197011()).TotalSeconds));
				if ((activatedDataList.get_Item(i).IsOpen || (activatedDataList.get_Item(i).IsExpired && Misc.GetServerTime_tsSec() < num)) && !string.IsNullOrEmpty(activatedDataList.get_Item(i).csvData.route_activitybanner) && activatedDataList.get_Item(i).csvData.showType == 0 && activatedDataList.get_Item(i).csvData.recharge == recharge)
				{
					_listAct.Add(activatedDataList.get_Item(i));
				}
			}
		}
	}

	private void RenderFunc(int dataIndex, Transform transform)
	{
		CommonActivityData data = _listAct.get_Item(dataIndex);
		transform.gameObject.name = "ActivityEntrance_" + data.csvData.ID;
		UITexture uITexture = GLMisc.GetUITexture(transform, "Content/Texture");
		Texture texture = GLMisc.LoadUITexture(data.csvData.route_activitybanner, TexturePath);
		GLMisc.SetUITexture(uITexture, texture);
		if (data.IsTimeCtrlClose)
		{
			if (data.IsExpired)
			{
				GLMisc.SetText(transform, "Content/notTime/des", Localization.Get("UI_Activity_End"));
			}
			else
			{
				GLMisc.SetText(transform, "Content/notTime/des", data.StartDate + " - " + data.EndDate);
			}
		}
		else
		{
			GLMisc.SetText(transform, "Content/notTime/des", Localization.Get("UI_ActivityEntranceNotTime"));
		}
		Transform child = GLMisc.GetChild(transform, "Content/des", !string.IsNullOrEmpty(data.csvData.des_pos));
		if (child.gameObject.activeSelf)
		{
			string[] array = data.csvData.des_pos.Split(",");
			child.localPosition = new Vector3(float.Parse(array[0]), float.Parse(array[1]), 0f);
			GLMisc.SetText(transform, "Content/des/des", data.csvData.des);
		}
		bool showNew = Singleton<RedManager>.Get().CheckHasNewAcitityNewRed(data.csvData.ID);
		GLMisc.SetNewRedPoint(transform.GetChild(0), showNew);
		if (showNew)
		{
			Singleton<RedManager>.Get().RemoveActivityNewRed(data.csvData.ID);
		}
		GLMisc.AddButtonListener(transform, () =>
		{
			if (showNew)
			{
				GLMisc.SetNewRedPoint(transform.GetChild(0), active: false);
			}
			HelperGotoUI.Go(data.csvData.gotoUI);
		});
		if (!showNew)
		{
			bool flag = Singleton<RedManager>.Get().HaveActivityRed((EnumActivitySubType)data.csvData.subType);
			bool flag2 = Singleton<RedManager>.Get().HaveActivityRed(data.csvData.ID);
			GLMisc.SetRedPoint(transform.GetChild(0), flag | flag2);
		}
		else
		{
			GLMisc.SetRedPoint(transform.GetChild(0), active: false);
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActivityStatusChanged>(RefreshList);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Activity_RewardGet>(RefreshList);
		_ctrl = null;
		_listAct = null;
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_ActivityEntranceTitle", PrefabName);
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		PlayAnim("UI_ActivityEntrance_Bg_Loop", 1);
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
