using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_SuitUpgrade : UIBase
{
	public static readonly string SUIT_STAGE_SELECT = "SuitStageSelect";

	public static readonly int SUIT_UPGRADE_SELECT_MAX = 20;

	private const string SuitUpgradeTitle = "心彩强化";

	private const string SuitEchoTitle = "虹蚀回响";

	private const string EchoLeaveConfirmTitle = "UI_Common_Notice";

	private const string EchoLeaveConfirmContent = "UI_SuitUpgrade_EchoLeave";

	public UICtrl_SuitUpgrade uiCtrl_upgrade;

	public UICtrl_SuitUpgradeEcho uiCtrl_echo;

	public DEffect_Toggle togglePage;

	public GameObject pageEcho;

	private Ctrl_SuitUpgrade _ctrl_upgrade;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
		CB_BottomBack();
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_UpdateBaseInfo>(CallBack_RefreshSuitInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_RefreshStageSelect>(CallBack_RefreshStageSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_UpdateSelectData>(CallBack_RefreshSelectData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_UpdateExp>(CallBack_RefreshExp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_UpdateMainAttr>(CallBack_RefreshMainAttr);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_UpdateExtraAttr>(CallBack_RefreshExtraAttr);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_UpdateGroupEffect>(CallBack_RefreshGroupEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_UpdateUpgradeSelect>(CallBack_RefreshSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_UpdateConsum>(CallBack_RefreshConsum);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_RefreshLock>(CallBack_RefreshLock);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SuitUpgrade_RefreshDiscard>(CallBack_RefreshDiscard);
		_ctrl_upgrade = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_SuitUpgrade>();
		_ctrl_upgrade.ResetModel();
		int initIndex = GLMisc.GetPlayerPrefsValue("SuitOneKeyFilter").ToInt();
		uiCtrl_upgrade.InitFilter(new List<string>
		{
			Localization.Get("Prefab_AutoExportText516"),
			Localization.Get("Prefab_AutoExportText517"),
			Localization.Get("Prefab_AutoExportText518")
		}, (int index) =>
		{
			_ctrl_upgrade.RP_SetOneKeyFilter(index);
			_ctrl_upgrade.RP_QuickSelect();
		}, (int index) =>
		{
			GLMisc.SetPlayerPrefsValue("SuitOneKeyFilter", index.ToString());
		}, initIndex);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		RefreshOverlayTitle(showUpgrade: true);
	}

	public override void RequestData()
	{
		base.RequestData();
		SetEchoTabVisible(visible: false);
		_ctrl_upgrade.RP_RequestData();
		ShowUpgradePage(immediate: true);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_UpdateBaseInfo>(CallBack_RefreshSuitInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_RefreshStageSelect>(CallBack_RefreshStageSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_UpdateSelectData>(CallBack_RefreshSelectData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_UpdateExp>(CallBack_RefreshExp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_UpdateMainAttr>(CallBack_RefreshMainAttr);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_UpdateExtraAttr>(CallBack_RefreshExtraAttr);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_UpdateGroupEffect>(CallBack_RefreshGroupEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_UpdateUpgradeSelect>(CallBack_RefreshSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_UpdateConsum>(CallBack_RefreshConsum);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_RefreshLock>(CallBack_RefreshLock);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SuitUpgrade_RefreshDiscard>(CallBack_RefreshDiscard);
		Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(1);
	}

	public void CB_ShowUpgradePage()
	{
		TryLeaveEchoPage(() =>
		{
			ShowUpgradePage(immediate: false);
		});
	}

	public void CB_ShowEchoPage()
	{
		if (!CanShowEchoPage())
		{
			ShowUpgradePage(immediate: false);
			return;
		}
		togglePage.SwitchTo(1, () =>
		{
			ApplyPageState(showUpgrade: false);
		});
	}

	public void CB_Upgrade()
	{
		_ctrl_upgrade.RP_Upgrade();
	}

	public void CB_Merge()
	{
	}

	public void CB_EchoWash()
	{
		uiCtrl_echo?.CB_Wash();
	}

	public void CB_EchoSave()
	{
		uiCtrl_echo?.CB_Save();
	}

	public void CB_EchoPreviewItem()
	{
		uiCtrl_echo?.CB_PreviewItem();
	}

	public void CB_EchoConsumeItem()
	{
		uiCtrl_echo?.CB_ConsumeItem();
	}

	public void CB_EchoLockItem()
	{
		uiCtrl_echo?.CB_LockItem();
	}

	public void CB_EchoEntryCostItem()
	{
		uiCtrl_echo?.CB_EntryCostItem();
	}

	public override void CB_BottomBack()
	{
		TryLeaveEchoPage(base.CB_BottomBack);
	}

	public override void CB_BottomHome()
	{
		TryLeaveEchoPage(base.CB_BottomHome);
	}

	public void CB_CancelSelectOne(long itemId)
	{
		_ctrl_upgrade.RP_CancelSelectOne(itemId);
	}

	public void CB_CancelSelect()
	{
		_ctrl_upgrade.RP_CancelSelect();
	}

	public void CB_SetFilter()
	{
		_ctrl_upgrade.RP_SetFilter();
	}

	public void CB_StageSelect()
	{
		_ctrl_upgrade.RP_OpenStageSelect();
	}

	public void CB_ShowTip()
	{
	}

	public void CB_Lock()
	{
		_ctrl_upgrade.RP_Lock();
	}

	public void CB_Discard()
	{
		_ctrl_upgrade.RP_Discard();
	}

	private void CallBack_RefreshSuitInfo(CompSuitData comp)
	{
		uiCtrl_upgrade.RefreshSuit(comp);
		uiCtrl_echo?.RefreshSuit(comp);
		RefreshEchoTabState(comp);
	}

	private void CallBack_RefreshStageSelect(bool stageSelect)
	{
		uiCtrl_upgrade.RefreshSelectMode(stageSelect);
	}

	private void CallBack_RefreshExp(int current, float fill, int add, int max, int currentLevel, int newLevel, int maxLevel)
	{
		uiCtrl_upgrade.RefreshExp(current, fill, add, max, currentLevel, newLevel, maxLevel);
	}

	private void CallBack_RefreshMainAttr(VecInt2 attrOri, VecInt2 attrAft)
	{
		uiCtrl_upgrade.RefreshMain(attrOri);
		uiCtrl_upgrade.RefreshMainAdd(attrAft - attrOri);
	}

	private void CallBack_RefreshExtraAttr(List<VecInt2> listAttr, ProtoData_SuitEntry[] echoEntry, int rare)
	{
		List<VecInt2> suitEchoAttribute = Singleton<EquipManager>.Get().GetSuitEchoAttribute(echoEntry);
		uiCtrl_upgrade.RefreshExtra(listAttr, suitEchoAttribute, echoEntry);
	}

	private void CallBack_RefreshGroupEffect(CompSuitGroupData comGroup)
	{
		uiCtrl_upgrade.RefreshGroupEffect(comGroup);
	}

	private void CallBack_RefreshSelectData(CompSuitData suitData, bool full)
	{
	}

	private void CallBack_RefreshConsum(int count, VectItemInt consum)
	{
		uiCtrl_upgrade.RefreshConsum(count, consum);
	}

	private void CallBack_RefreshSelect(List<IDynamicData> selects, bool resetPanel)
	{
		uiCtrl_upgrade.RefreshSelect(selects, resetPanel);
	}

	private void CallBack_RefreshLock(bool locked)
	{
		uiCtrl_upgrade.RefreshLock(locked);
	}

	private void CallBack_RefreshDiscard(bool discard)
	{
		uiCtrl_upgrade.RefreshDiscard(discard);
	}

	private void ShowUpgradePage(bool immediate)
	{
		if (togglePage == null)
		{
			ApplyPageState(showUpgrade: true);
			return;
		}
		togglePage.SwitchTo(0, () =>
		{
			ApplyPageState(showUpgrade: true);
		}, immediate);
	}

	private void RefreshEchoTabState(CompSuitData comp)
	{
		bool flag = comp.Valid() && comp.Rarity >= 4;
		SetEchoTabVisible(flag);
		if (!flag)
		{
			ShowUpgradePage(immediate: true);
		}
	}

	private bool CanShowEchoPage()
	{
		if (togglePage != null && togglePage.swithes != null && togglePage.swithes.Length > 1 && togglePage.swithes[1] != null)
		{
			return togglePage.swithes[1].gameObject.activeSelf;
		}
		return false;
	}

	private void SetEchoTabVisible(bool visible)
	{
		if (!(togglePage == null) && togglePage.swithes != null && togglePage.swithes.Length > 1 && !(togglePage.swithes[1] == null))
		{
			GLMisc.SetActive(togglePage.swithes[1], visible);
		}
	}

	private void ApplyPageState(bool showUpgrade)
	{
		bool in_enable = !showUpgrade && pageEcho != null;
		GLMisc.SetActive(uiCtrl_upgrade, showUpgrade || pageEcho == null);
		GLMisc.SetActive(pageEcho, in_enable);
		RefreshOverlayTitle(showUpgrade || pageEcho == null);
	}

	private void RefreshOverlayTitle(bool showUpgrade)
	{
		string key = (showUpgrade ? "心彩强化" : "虹蚀回响");
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(key, PrefabName);
	}

	private bool IsEchoPageShowing()
	{
		if (pageEcho != null)
		{
			return pageEcho.activeSelf;
		}
		return false;
	}

	private void TryLeaveEchoPage(Action continueAction)
	{
		if (!IsEchoPageShowing() || uiCtrl_echo == null)
		{
			continueAction?.Invoke();
		}
		else
		{
			if (uiCtrl_echo.IsRequesting())
			{
				return;
			}
			if (!uiCtrl_echo.HasPendingSave())
			{
				continueAction?.Invoke();
				return;
			}
			CommonUI.ShowCommonTips(Localization.Get("UI_SuitUpgrade_EchoLeave"), Localization.Get("UI_Common_Notice"), () =>
			{
				uiCtrl_echo.CB_Save();
			}, () =>
			{
				uiCtrl_echo.DiscardPreview();
				continueAction?.Invoke();
			});
		}
	}
}
