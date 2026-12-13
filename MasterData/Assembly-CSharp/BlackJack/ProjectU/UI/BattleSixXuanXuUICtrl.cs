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

	private bool HasTalisman => !BattleStaticVar.mainBattle._0024NYC().IsNullOrEmpty();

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
		int num = GameStaticVar.gamePlayer._0024IJd(2);
		m_talismanUICtrl.UpdateView(num);
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(num);
		m_descText.SetTextSafely((configDataSixXuanXuEntryInfo != null) ? ConfigDataUtils._0024MGb(configDataSixXuanXuEntryInfo.EffectDescStrKey) : string.Empty);
		UpdateMutationDesc(ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(GameStaticVar.gamePlayer._0024IJd(0)));
		m_closeSelfUI = m_descPanel.AddComponent<CloseSelfUIWhenClickOut>();
		m_closeSelfUI.AddSelfUIFromRoot(m_descPanel);
		m_closeSelfUI.EventOnCloseUI += OnDescClose;
		Singleton<EventManager>.Instance._0024qNb(EventID.WithDrawTurnEnd, OnWithDrawEnd);
		Singleton<EventManager>.Instance._0024qNb(EventID.BattleManager_OnReplayingEnd, OnReplayEnd);
		Singleton<EventManager>.Instance._0024qNb(EventID.Formation_OnFormationSetupEnd, OnFormationSetupEnd);
		Singleton<EventManager>.Instance._0024qNb(EventID.BattleMessage_BattleTurnStarting, OnBattleTurnStarting);
		Singleton<EventManager>.Instance._0024sNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, OnCampActionStarting);
		Singleton<EventManager>.Instance._0024QNb<EBattleStateType>(EventID.BattleStateTypeChange, OnBattleStateTypeChange);
	}

	public override void Clear()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.WithDrawTurnEnd, OnWithDrawEnd);
		Singleton<EventManager>.Instance._0024SNb(EventID.BattleManager_OnReplayingEnd, OnReplayEnd);
		Singleton<EventManager>.Instance._0024SNb(EventID.Formation_OnFormationSetupEnd, OnFormationSetupEnd);
		Singleton<EventManager>.Instance._0024SNb(EventID.BattleMessage_BattleTurnStarting, OnBattleTurnStarting);
		Singleton<EventManager>.Instance._0024UNb<BattleCamp, bool, bool, Action>(EventID.BattleMessage_CampActionStarting, OnCampActionStarting);
		Singleton<EventManager>.Instance._0024tNb<EBattleStateType>(EventID.BattleStateTypeChange, OnBattleStateTypeChange);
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

	public void ShowOrHide(bool _1, bool _1 = false)
	{
		if (m_isCombatUIOpen && !_1)
		{
			return;
		}
		int num;
		if (_1)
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
		string text;
		if (num != 0)
		{
			text = (HasTalisman ? "Show" : "ShowBottom");
		}
		else
		{
			text = (m_isTopState ? "CloseTop" : "Close");
		}
		m_talismanUICtrl?.ShowNoticeBaseValue(_1: false, null, _1: false);
		if (num != 0)
		{
			m_isTopState = false;
		}
		m_mainStateCtrl.SetToUIStateExtra(text, _1, false);
		if (!HasTalisman)
		{
			m_topGroup.SetActiveSafely(_1: false);
		}
	}

	public void ShowOrHideTop(bool _1)
	{
		if (!HasTalisman)
		{
			m_topGroup.SetActiveSafely(_1: false);
			return;
		}
		bool flag = _1 && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing;
		if (m_closeSelfUI != null && m_closeSelfUI.m_isOpen)
		{
			m_closeSelfUI.Close();
		}
		m_isTopState = true;
		m_mainStateCtrl.SetToUIStateExtra(flag ? "ShowTop" : "CloseTop", false, false);
	}

	public void HideTop()
	{
		if (!HasTalisman)
		{
			m_topGroup.SetActiveSafely(_1: false);
			return;
		}
		if (m_closeSelfUI != null && m_closeSelfUI.m_isOpen)
		{
			m_closeSelfUI.Close();
		}
		m_isTopState = false;
		m_mainStateCtrl.SetToUIStateExtra("HideTop", false, false);
	}

	public void ShowBottom()
	{
		if (m_closeSelfUI != null && m_closeSelfUI.m_isOpen)
		{
			m_closeSelfUI.Close();
		}
		m_isTopState = false;
		m_mainStateCtrl.SetToUIStateExtra("ShowBottom", false, false);
	}

	public void ShowOrHideRate(bool _1, BattleActorChar _1, bool _1 = false)
	{
		m_talismanUICtrl?.ShowNoticeBaseValue(_1, _1, _1);
		ShowOrHideTop(_1);
	}

	public void ShowTalismanNotice(SixXuanXuTalismanRateInfo _1, Action<bool> _1)
	{
		if (m_talismanUICtrl == null)
		{
			_1?.Invoke(obj: true);
		}
		else
		{
			m_talismanUICtrl.ShowNotice(_1, _1);
		}
	}

	public void UpdateTalismanTaskCount(int _1, int _1, bool _1, bool _1, Action<bool> _1)
	{
		if (m_talismanUICtrl == null)
		{
			_1?.Invoke(obj: true);
		}
		else
		{
			m_talismanUICtrl.UpdateTaskCount(_1, _1, _1, _1, _1);
		}
	}

	private void OnActorClick(RectTransform _1)
	{
		if (!(_1 == null))
		{
			Vector3 position = m_descPanel.transform.position;
			position.x = _1.position.x;
			m_descPanel.transform.position = position;
			m_closeSelfUI.OpenUI();
		}
	}

	private void OnDescClose()
	{
		m_descPanel.SetActiveSafely(_1: false);
	}

	private void UpdateMutationDesc(ConfigDataSixXuanXuLevelInfo _1)
	{
		m_mutationDescGroup.SetActiveSafely(_1 != null && _1.MutationId > 0);
		if (_1 != null && _1.MutationId > 0)
		{
			m_mutationTitleText.SetTextSafely(StringTableId.StringTableId_SixXuanXuTip0.GetString());
			m_mutationDescText.SetTextSafely(ConfigDataLoader.Instance.GetConfigDataSixXuanXuMutationInfo(_1.MutationId)?.Desc);
		}
	}

	private void OnBattleStateTypeChange(EBattleStateType _1)
	{
		switch (_1)
		{
		case EBattleStateType.Prepare:
		{
			m_isFormationSwitching = false;
			int num2 = GameStaticVar.gamePlayer._0024IJd(2);
			m_talismanUICtrl?.UpdateView(num2);
			ShowOrHideTop(_1: true);
			break;
		}
		case EBattleStateType.MainBattleScene:
			if (!m_isFormationSwitching)
			{
				int num = GameStaticVar.gamePlayer._0024IJd(2);
				m_talismanUICtrl?.UpdateView(num);
				ShowOrHide(true, false);
			}
			break;
		}
	}

	private void OnFormationSetupEnd()
	{
		m_isFormationSwitching = true;
		ShowOrHide(false, true);
	}

	private void OnBattleTurnStarting()
	{
		if (m_isFormationSwitching)
		{
			m_isFormationSwitching = false;
		}
	}

	private void OnCampActionStarting(BattleCamp _1, bool _1, bool _1, Action _1)
	{
		if (_1)
		{
			int num = GameStaticVar.gamePlayer._0024IJd(2);
			m_talismanUICtrl?.UpdateView(num);
		}
	}

	private void OnReplayEnd()
	{
		int num = GameStaticVar.gamePlayer._0024IJd(2);
		m_talismanUICtrl?.UpdateView(num);
		m_talismanActorUICtrl?.RefreshAfterReplay();
		ShowOrHide(true, false);
	}

	private void OnWithDrawEnd()
	{
		if (!Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			int num = GameStaticVar.gamePlayer._0024IJd(2);
			m_talismanUICtrl?.UpdateView(num);
			m_talismanActorUICtrl?.RefreshAfterWithdraw();
		}
	}
}
