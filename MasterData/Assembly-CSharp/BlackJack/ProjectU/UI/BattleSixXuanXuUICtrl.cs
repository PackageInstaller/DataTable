using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleSixXuanXuUICtrl : UIControllerBase
{
	public const string ResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/LiuDaoXuanXuUIPrefab.prefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_topGroup;

	[AutoBind("./Root/BottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bottomGroup;

	[AutoBind("./Root/DescPanel", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_descPanel;

	[AutoBind("./Root/DescPanel/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./Root/DescPanel/ExaDesc", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_mutationDescGroup;

	[AutoBind("./Root/DescPanel/ExaDesc/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_mutationTitleText;

	[AutoBind("./Root/DescPanel/ExaDesc/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_mutationDescText;

	private BattleTalismanUICtrl m_talismanUICtrl;

	private BattleTalismanActorUICtrl m_talismanActorUICtrl;

	private CloseSelfUIWhenClickOut m_closeSelfUI;

	private bool m_isTopState;

	private bool m_isFormationSwitching;

	private bool m_isCombatUIOpen;

	public bool IsFormationSwitching => m_isFormationSwitching;

	private bool HasTalisman => !BattleStaticVar.mainBattle._0024OZC().IsNullOrEmpty();

	public bool IsCombatUIOpen
	{
		set
		{
			m_isCombatUIOpen = value;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_talismanUICtrl = GameObjectUtility.AddControllerToGameObject<BattleTalismanUICtrl>(m_topGroup);
		m_talismanActorUICtrl = GameObjectUtility.AddControllerToGameObject<BattleTalismanActorUICtrl>(m_bottomGroup);
		m_talismanActorUICtrl.EventOnActorClick += OnActorClick;
		int p = GameStaticVar.gamePlayer._0024KKd(2);
		m_talismanUICtrl.UpdateView(p);
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p);
		m_descText.SetTextSafely((configDataSixXuanXuEntryInfo != null) ? ConfigDataUtils._0024Shb(configDataSixXuanXuEntryInfo.EffectDescStrKey) : string.Empty);
		UpdateMutationDesc(ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(GameStaticVar.gamePlayer._0024KKd(0)));
		m_closeSelfUI = m_descPanel.AddComponent<CloseSelfUIWhenClickOut>();
		m_closeSelfUI.AddSelfUIFromRoot(m_descPanel);
		m_closeSelfUI.EventOnCloseUI += OnDescClose;
		Singleton<EventManager>.Instance._0024wob(EventID.WithDrawTurnEnd, OnWithDrawEnd);
		Singleton<EventManager>.Instance._0024wob(EventID.BattleManager_OnReplayingEnd, OnReplayEnd);
		Singleton<EventManager>.Instance._0024wob(EventID.Formation_OnFormationSetupEnd, OnFormationSetupEnd);
		Singleton<EventManager>.Instance._0024wob(EventID.BattleMessage_BattleTurnStarting, OnBattleTurnStarting);
		Singleton<EventManager>.Instance._0024yob<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, OnCampActionStarting);
		Singleton<EventManager>.Instance._0024Wob<EBattleStateType>(EventID.BattleStateTypeChange, OnBattleStateTypeChange);
	}

	public override void Clear()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.WithDrawTurnEnd, OnWithDrawEnd);
		Singleton<EventManager>.Instance._0024Yob(EventID.BattleManager_OnReplayingEnd, OnReplayEnd);
		Singleton<EventManager>.Instance._0024Yob(EventID.Formation_OnFormationSetupEnd, OnFormationSetupEnd);
		Singleton<EventManager>.Instance._0024Yob(EventID.BattleMessage_BattleTurnStarting, OnBattleTurnStarting);
		Singleton<EventManager>.Instance._0024AOb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, OnCampActionStarting);
		Singleton<EventManager>.Instance._0024zob<EBattleStateType>(EventID.BattleStateTypeChange, OnBattleStateTypeChange);
		if (m_talismanActorUICtrl != null)
		{
			m_talismanActorUICtrl.EventOnActorClick -= OnActorClick;
			m_talismanActorUICtrl.Clear();
		}
		if (m_closeSelfUI != null)
		{
			if (m_closeSelfUI.m_isOpen)
			{
				m_closeSelfUI.Close();
			}
			m_closeSelfUI.EventOnCloseUI -= OnDescClose;
		}
		if (m_talismanUICtrl != null)
		{
			m_talismanUICtrl.Clear();
		}
		base.Clear();
	}

	public void ShowOrHide(bool p1, bool p2 = false)
	{
		if (m_isCombatUIOpen && !p1)
		{
			return;
		}
		int num;
		if (p1)
		{
			num = ((!Singleton<BattleWithdrawManager>.Instance.isWithdrawing) ? 1 : 0);
			if (num != 0)
			{
				goto IL_0048;
			}
		}
		else
		{
			num = 0;
		}
		if (m_closeSelfUI != null && m_closeSelfUI.m_isOpen)
		{
			m_closeSelfUI.Close();
		}
		goto IL_0048;
		IL_0048:
		string p3;
		if (num != 0)
		{
			p3 = (HasTalisman ? "Show" : "ShowBottom");
		}
		else
		{
			p3 = (m_isTopState ? "CloseTop" : "Close");
		}
		m_talismanUICtrl?.ShowNoticeBaseValue(p1: false, null, p3: false);
		if (num != 0)
		{
			m_isTopState = false;
		}
		m_mainStateCtrl.SetToUIStateExtra(p3, p2, p3: false);
		if (!HasTalisman)
		{
			m_topGroup.SetActiveSafely(p2: false);
		}
	}

	public void ShowOrHideTop(bool p1)
	{
		if (!HasTalisman)
		{
			m_topGroup.SetActiveSafely(p2: false);
			return;
		}
		bool flag = p1 && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing;
		if (m_closeSelfUI != null && m_closeSelfUI.m_isOpen)
		{
			m_closeSelfUI.Close();
		}
		m_isTopState = true;
		m_mainStateCtrl.SetToUIStateExtra(flag ? "ShowTop" : "CloseTop", p2: false, p3: false);
	}

	public void HideTop()
	{
		if (!HasTalisman)
		{
			m_topGroup.SetActiveSafely(p2: false);
			return;
		}
		if (m_closeSelfUI != null && m_closeSelfUI.m_isOpen)
		{
			m_closeSelfUI.Close();
		}
		m_isTopState = false;
		m_mainStateCtrl.SetToUIStateExtra("HideTop", p2: false, p3: false);
	}

	public void ShowBottom()
	{
		if (m_closeSelfUI != null && m_closeSelfUI.m_isOpen)
		{
			m_closeSelfUI.Close();
		}
		m_isTopState = false;
		m_mainStateCtrl.SetToUIStateExtra("ShowBottom", p2: false, p3: false);
	}

	public void ShowOrHideRate(bool p1, BattleActorChar p2, bool p3 = false)
	{
		m_talismanUICtrl?.ShowNoticeBaseValue(p1, p2, p3);
		ShowOrHideTop(p1);
	}

	public void ShowTalismanNotice(SixXuanXuTalismanRateInfo p1, Action<bool> p2)
	{
		if (m_talismanUICtrl == null)
		{
			p2?.Invoke(obj: true);
		}
		else
		{
			m_talismanUICtrl.ShowNotice(p1, p2);
		}
	}

	public void UpdateTalismanTaskCount(int p1, int p2, bool p3, bool p4, Action<bool> p5)
	{
		if (m_talismanUICtrl == null)
		{
			p5?.Invoke(obj: true);
		}
		else
		{
			m_talismanUICtrl.UpdateTaskCount(p1, p2, p3, p4, p5);
		}
	}

	private void OnActorClick(RectTransform p1)
	{
		if (!(p1 == null))
		{
			Vector3 position = m_descPanel.transform.position;
			position.x = p1.position.x;
			m_descPanel.transform.position = position;
			m_closeSelfUI.OpenUI();
		}
	}

	private void OnDescClose()
	{
		m_descPanel.SetActiveSafely(p2: false);
	}

	private void UpdateMutationDesc(ConfigDataSixXuanXuLevelInfo p1)
	{
		m_mutationDescGroup.SetActiveSafely(p1 != null && p1.MutationId > 0);
		if (p1 != null && p1.MutationId > 0)
		{
			m_mutationTitleText.SetTextSafely(StringTableId.StringTableId_SixXuanXuTip0.GetString());
			m_mutationDescText.SetTextSafely(ConfigDataLoader.Instance.GetConfigDataSixXuanXuMutationInfo(p1.MutationId)?.Desc);
		}
	}

	private void OnBattleStateTypeChange(EBattleStateType p1)
	{
		switch (p1)
		{
		case EBattleStateType.Prepare:
		{
			m_isFormationSwitching = false;
			int p3 = GameStaticVar.gamePlayer._0024KKd(2);
			m_talismanUICtrl?.UpdateView(p3);
			ShowOrHideTop(p1: true);
			break;
		}
		case EBattleStateType.MainBattleScene:
			if (!m_isFormationSwitching)
			{
				int p2 = GameStaticVar.gamePlayer._0024KKd(2);
				m_talismanUICtrl?.UpdateView(p2);
				ShowOrHide(p1: true);
			}
			break;
		}
	}

	private void OnFormationSetupEnd()
	{
		m_isFormationSwitching = true;
		ShowOrHide(p1: false, p2: true);
	}

	private void OnBattleTurnStarting()
	{
		if (m_isFormationSwitching)
		{
			m_isFormationSwitching = false;
		}
	}

	private void OnCampActionStarting(BattleCamp p1, bool p2, bool p3, Action p4)
	{
		if (p3)
		{
			int p5 = GameStaticVar.gamePlayer._0024KKd(2);
			m_talismanUICtrl?.UpdateView(p5);
		}
	}

	private void OnReplayEnd()
	{
		int p = GameStaticVar.gamePlayer._0024KKd(2);
		m_talismanUICtrl?.UpdateView(p);
		m_talismanActorUICtrl?.RefreshAfterReplay();
		ShowOrHide(p1: true);
	}

	private void OnWithDrawEnd()
	{
		if (!Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			int p = GameStaticVar.gamePlayer._0024KKd(2);
			m_talismanUICtrl?.UpdateView(p);
			m_talismanActorUICtrl?.RefreshAfterWithdraw();
		}
	}
}
