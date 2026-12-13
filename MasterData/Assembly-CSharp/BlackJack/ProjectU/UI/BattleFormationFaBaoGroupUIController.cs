using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleFormationFaBaoGroupUIController : UIControllerBase
{
	public ButtonEx m_fabaoEnergyBtn;

	public BattleFaBaoAttachEnergyEffectUI m_attachEnergyEffectUI;

	public CommonUIStateController m_mainUIState;

	public ButtonEx m_switchModeBtn;

	public ButtonEx m_zhuliButton;

	public Transform m_fabaoChallengeFabaoItem;

	public BattleFormationFaBaoGroupItemUIController m_fabaoChallengeFabaoItemUI;

	private readonly Dictionary<int, BattleFormationFaBaoGroupItemUIController> m_items = new Dictionary<int, BattleFormationFaBaoGroupItemUIController>();

	[AutoBind("./HorizontalGroup/MagicTreasureButton1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_faBaoSkillItem1;

	[AutoBind("./HorizontalGroup/MagicTreasureButton2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_faBaoSkillItem2;

	[AutoBind("./HorizontalGroup/MagicTreasureButton3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_faBaoSkillItem3;

	[AutoBind("./RefreshButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_refreshButton;

	[AutoBind("./FaBaoDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_fabaoDesDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_items.Clear();
		m_items.set_Item(1, GameObjectUtility.AddControllerToGameObject<BattleFormationFaBaoGroupItemUIController>(m_faBaoSkillItem1));
		m_items.set_Item(2, GameObjectUtility.AddControllerToGameObject<BattleFormationFaBaoGroupItemUIController>(m_faBaoSkillItem2));
		m_items.set_Item(3, GameObjectUtility.AddControllerToGameObject<BattleFormationFaBaoGroupItemUIController>(m_faBaoSkillItem3));
		TryInitFaBaoAttachEnergyUI();
	}

	public void UpdateInfo()
	{
		int num = GameStaticVar.gamePlayer._0024cRd();
		foreach (ConfigDataFaBaoCarryInfo carrySlot in ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(num).CarrySlots)
		{
			int slotId = carrySlot.SlotId;
			if (m_items.TryGetValue(slotId, out var value))
			{
				bool flag = GameStaticVar.gamePlayer._0024NnD(slotId);
				int num2 = -1;
				if (flag)
				{
					num2 = GameStaticVar.gamePlayer._0024onD(slotId);
				}
				value.UpdateInfo(flag, num2, slotId);
			}
		}
	}

	public void InitForFriendAidAndFaBaoUI()
	{
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_switchModeBtn = transform.Find("TurnButton").GetComponent<ButtonEx>();
		m_switchModeBtn.OnClick.AddListener(SwitchModeBtnClick);
		m_zhuliButton = transform.Find("ZhuLiButton").GetComponent<ButtonEx>();
		if (BotGameAssistUIUtil.IsFuncOpen())
		{
			m_mainUIState.SetToUIStateExtra("BotAid");
		}
		else
		{
			m_mainUIState.SetToUIStateExtra("MagicTreasure");
		}
	}

	public void InitForFaBaoChallengeUI()
	{
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_mainUIState.SetToUIStateExtra("MagicTreasureSingle");
		m_fabaoChallengeFabaoItem = transform.Find("SingleGroup/MagicTreasureButton1");
		m_fabaoChallengeFabaoItemUI = GameObjectUtility.AddControllerToGameObject<BattleFormationFaBaoGroupItemUIController>(m_fabaoChallengeFabaoItem.gameObject);
		m_fabaoChallengeFabaoItemUI.UpdateInfoForFaBaoChallenge(BattleHelper._0024TUb());
	}

	private void SwitchModeBtnClick()
	{
		if (BattleStaticVar.BattleAssistMode == BattleAssistMode.Fabao)
		{
			bool flag = BotGameAssistUIUtil.IsFuncOpen();
			BattleStaticVar.SetBattleAssistMode((!flag) ? BattleAssistMode.Friend : BattleAssistMode.BotGame);
			string text = (flag ? "BotAid" : "ZhuLi");
			m_mainUIState.SetToUIStateExtra(text);
		}
		else
		{
			BattleStaticVar.SetBattleAssistMode(BattleAssistMode.Fabao);
			UpdateInfo();
			m_mainUIState.SetToUIStateExtra("MagicTreasure");
		}
	}

	private void TryInitFaBaoAttachEnergyUI()
	{
		try
		{
			Transform transform = base.transform.Find("FaBaoEnergy");
			if (!GameStaticVar.gamePlayer._0024PnD(BattleStaticVar.battleSceneId, out var _))
			{
				transform.SetActiveSafely(_1: false);
				return;
			}
			if (!transform)
			{
				Debug.LogError("法宝充能节点不存在");
				return;
			}
			Transform transform2 = base.transform.Find("DescriptionPanelDummy");
			if (!transform2)
			{
				Debug.LogError("法宝充能效果dummy节点不存在");
				return;
			}
			m_fabaoEnergyBtn = transform.transform.Find("ExplainButton").GetComponent<ButtonEx>();
			m_fabaoEnergyBtn.OnClick.AddListener(OnFaBaoEnergyBtnClick);
			m_attachEnergyEffectUI = BattleFaBaoAttachEnergyEffectUI.Create(transform2);
			m_attachEnergyEffectUI.m_closeSelfUI.AddSelfUIFromRoot(m_fabaoEnergyBtn.gameObject);
			m_attachEnergyEffectUI.SetActiveSafely(_1: false);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void OnFaBaoEnergyBtnClick()
	{
		Debug.Log("OnFaBaoEnergyBtnClick");
		if (!m_attachEnergyEffectUI.m_closeSelfUI.m_isOpen)
		{
			m_attachEnergyEffectUI.ShowOrHideUI(_1: true);
			GameStaticVar.gamePlayer._0024PnD(BattleStaticVar.battleSceneId, out var );
			m_attachEnergyEffectUI.RefreshUI();
		}
	}
}
