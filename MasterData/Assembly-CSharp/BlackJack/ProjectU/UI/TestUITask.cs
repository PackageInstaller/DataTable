using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TestUITask(string _1) : UITask(_1)
{
	private int m_attackCardId;

	private int m_defendCardId;

	private int m_soushenBattleID;

	private TestUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TestUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/TestUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TestUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TestUIController"),
			m_ctrlName = "TestUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(Action<bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TestUITask).Name);
		UIManager.Instance.StartUITask(uIIntentCustom, _1: false, _1: false, null, _1);
	}

	public static void StopUITask()
	{
		UIManager.Instance.StopUITask(typeof(TestUITask).Name);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as TestUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", CloseButtonOnClick);
			m_mainCtrl.SetButtonClickListener("m_testPVPButton", BattlePVPButtonOnClick);
			m_mainCtrl.SetButtonClickListener("m_peakPVPButton", OnPeakPVPClick);
			m_mainCtrl.SetButtonClickListener("m_souShenButton", OnSouShenPVPClick);
			m_mainCtrl.SetButtonClickListener("m_souShenGMButton", OnSouShenGMClick);
			m_mainCtrl.SetButtonClickListener("m_attackEquipSeparatorButton", OnAttackEquipSeparatorClick);
			m_mainCtrl.SetButtonClickListener("m_defendEquipSeparatorButton", OnDefendEquipSeparatorClick);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateInfo();
	}

	private void CloseButtonOnClick(UIControllerBase _1)
	{
		Stop();
	}

	private void BattlePVPButtonOnClick(UIControllerBase _1)
	{
		if (!int.TryParse(m_mainCtrl.GetInputFieldValue(), out var sceneId))
		{
			return;
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(sceneId) != null)
		{
			MessageBox.Show($"是否进入场景:{sceneId}", () =>
			{
				StopUITask();
				m_playerContext.GamePlayer._0024JJd(BattleType.BattleType_GMTest);
				Singleton<BattleManager>.Instance.StartBattle(sceneId, _1: true);
			}, null);
		}
		else
		{
			TipWindowUITask.ShowTipWindow($"找不到场景:{sceneId}");
		}
	}

	public void OnPeakPVPClick(UIControllerBase _1)
	{
		StopUITask();
		PeakArenaUITask.StartUITask(m_currIntent);
	}

	public void OnSouShenPVPClick(UIControllerBase _1)
	{
		StopUITask();
		new SouShenPvpStartMatchNetTask(0, 161000035, 1).Send((SouShenPvpStartMatchNetTask souShenPvpStartMatchNetTask) =>
		{
			if (souShenPvpStartMatchNetTask.Result == 0)
			{
				TimeSpan timeSpan = TimeSpan.FromMilliseconds(souShenPvpStartMatchNetTask.ExpectWaitingTime);
				TipWindowUITask.ShowTipWindow($"WaitTime = {timeSpan.Minutes:d2}:{timeSpan.Seconds:d2}");
			}
			else
			{
				TipWindowUITask.ShowTipWindow(souShenPvpStartMatchNetTask.Result, TipWindowUITask.TipType.Normal);
			}
		});
	}

	private void OnAttackEquipSeparatorClick(UIControllerBase _1)
	{
		new EquipSeparatorEnterReqNetTask(EquipSeparatorType.EquipSeparatorType_PVPTestAttack).Send(null);
		EquipSeparatorMainUITask.StartUITask(EquipSeparatorType.EquipSeparatorType_PVPTestAttack, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnDefendEquipSeparatorClick(UIControllerBase _1)
	{
		new EquipSeparatorEnterReqNetTask(EquipSeparatorType.EquipSeparatorType_PVPTestDefend).Send(null);
		EquipSeparatorMainUITask.StartUITask(EquipSeparatorType.EquipSeparatorType_PVPTestDefend, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	public void OnSouShenGMClick(UIControllerBase _1)
	{
		m_soushenBattleID = m_mainCtrl.GetSouShenSceneId();
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_soushenBattleID) == null)
		{
			TipWindowUITask.ShowTipWindow($"找不到场景:{m_soushenBattleID}");
			return;
		}
		Pause();
		SouShenCardGroupSelectUITask.StartUITask(null, ENSouShenCardGroupSelectSourceType.Battle, (int attackCardId) =>
		{
			EnableUIInput(false, false);
			m_attackCardId = attackCardId;
			Singleton<TimerManager>.Instance.Start(1f, SouShenGMSelectDefendCardGroup);
		});
	}

	private void SouShenGMSelectDefendCardGroup()
	{
		EnableUIInput(true, true);
		SouShenCardGroupSelectUITask.StartUITask(null, ENSouShenCardGroupSelectSourceType.Battle, (int defendCardId) =>
		{
			m_defendCardId = defendCardId;
			SouShenGMEnterBattle();
		});
	}

	private void SouShenGMEnterBattle()
	{
		if (m_attackCardId == 0 || m_defendCardId == 0)
		{
			MessageBox.Show("未选择进攻卡组或者防守卡组");
			return;
		}
		MessageBox.Show($"是否进入场景:{m_soushenBattleID}", () =>
		{
			StopUITask();
			IGamePlayer gamePlayer = m_playerContext.GamePlayer;
			gamePlayer._0024BBD(m_attackCardId);
			gamePlayer._0024JJd(BattleType.BattleType_SouShenMonsterRefiner, m_soushenBattleID, 0, 0, 3, m_defendCardId, 0);
			Singleton<BattleManager>.Instance.StartBattle(m_soushenBattleID, _1: true);
		}, null);
	}
}
