using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerRoundFightUITask(string _1) : UITask(_1)
{
	protected enum PipeLineStateMaskType
	{
		KeyRewardAni,
		ShowBattleDesc,
		ShowUnlockAni
	}

	private int m_curLevelId;

	private int m_fromBattleSubLevelId;

	private JiuruTowerType m_curTowerType;

	private bool m_waitGetReward;

	private Dictionary<int, bool> m_subLevelUnlockState = new Dictionary<int, bool>();

	private JiuRuTowerRoundFightUIController m_mainCtrl;

	private const string ParamKey_LevelId = "LevelId";

	private const string ParamKey_ShowKeyReward = "ShowKeyReward";

	private const string ParamKey_ActionOnReturn = "ActionOnReturn";

	private const string ParamKey_FromBattle = "ShowBattleDesc";

	private const string ParamKey_FromSubLevelId = "FromSubLevelId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuTowerRoundFightUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuTaRoundsFightUIprefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuTowerRoundFightUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuTowerRoundFightUIController"),
			m_ctrlName = "JiuRuTowerRoundFightUIController"
		}
	};

	public static string TaskName = "JiuRuTowerRoundFightUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnShowRewardAniEnd;

	public static void ShowKeyRewardAni(int _1, int _1, Action _1)
	{
		if (UIManager.Instance.FindUITaskWithName(TaskName) is JiuRuTowerRoundFightUITask { State: TaskState.Running } jiuRuTowerRoundFightUITask)
		{
			jiuRuTowerRoundFightUITask.UpdateForShowKeyRewardAni();
		}
		else
		{
			JiuRuTowerRoundFightUITask jiuRuTowerRoundFightUITask2 = StartUITaskFromBattle(_1, _1, _1: true, _1);
		}
	}

	public static JiuRuTowerRoundFightUITask StartUITask(int _1, UIIntentReturnable _1 = null)
	{
		if (!CheckRoundFightVisible(_1))
		{
			return null;
		}
		if (_1 == null)
		{
			_1 = new UIIntentReturnable(null, TaskName);
		}
		_1.SetParam("LevelId", _1);
		JiuRuTowerRoundFightUITask obj = UIManager.Instance.StartUITask(_1) as JiuRuTowerRoundFightUITask;
		if (obj == null)
		{
			Debug.LogError("JiuRuTowerRoundFightUITask.StartUITask start fail");
		}
		return obj;
	}

	public static JiuRuTowerRoundFightUITask StartUITaskFromBattle(int _1, int _1, bool _1 = false, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, TaskName);
		uIIntentReturnable.SetParam("LevelId", _1);
		uIIntentReturnable.SetParam("ShowBattleDesc", true);
		uIIntentReturnable.SetParam("FromSubLevelId", _1);
		uIIntentReturnable.SetParam("ShowKeyReward", _1);
		uIIntentReturnable.SetParam("ActionOnReturn", _1);
		return StartUITask(_1, uIIntentReturnable);
	}

	private static bool CheckRoundFightVisible(int _1)
	{
		if (!JiuRuTowerUtil.IsJiuRuTowerOpen())
		{
			Debug.LogError("JiuRuTowerRoundFightUITask.StartUITaskAndShowBattleDesc JiuRuTowerUITask is not running");
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1).SubLevelList.Count <= 0)
		{
			Debug.LogError("JiuRuTowerRoundFightUITask.StartUITaskAndShowBattleDesc 当前关卡不是节点关卡");
			return false;
		}
		return true;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_rewardPreviewButton", null);
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.EventOnDescButtonClick -= OnSubLevelDescButtonClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuTowerRoundFightUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_rewardPreviewButton", OnRewardPreviewButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.EventOnDescButtonClick += OnSubLevelDescButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_waitGetReward = false;
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
		m_curTowerType = configDataJiuruTowerLevelInfo.TowerType;
		m_subLevelUnlockState.Clear();
		bool flag = configDataJiuruTowerLevelInfo.Level <= m_playerContext.GamePlayer._0024gAe(m_curTowerType);
		foreach (int subLevel in configDataJiuruTowerLevelInfo.SubLevelList)
		{
			Dictionary<int, JiuruTowerFormationInfo> dictionary = m_playerContext.GamePlayer._0024hAe();
			if (!dictionary.ContainsKey(subLevel))
			{
				m_subLevelUnlockState.set_Item(subLevel, false);
			}
			else
			{
				m_subLevelUnlockState.set_Item(subLevel, dictionary.get_Item(subLevel).Formations.Count > 0);
			}
			if (flag)
			{
				m_subLevelUnlockState.set_Item(subLevel, true);
			}
		}
	}

	protected override void UpdateView()
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitLevelGroup(m_subLevelUnlockState.Keys.Count);
		}
		m_mainCtrl.UpdatePanel(m_curLevelId, configDataJiuruTowerLevelInfo.SubLevelList, m_subLevelUnlockState, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowUnlockAni), m_fromBattleSubLevelId, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.KeyRewardAni));
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, (UIProcess uIProcess, bool flag) =>
			{
				if (flag)
				{
					if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowUnlockAni))
					{
						m_mainCtrl.PlayerMoonAni(m_fromBattleSubLevelId);
					}
					if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.KeyRewardAni))
					{
						ShowKeyRewardAni();
					}
					if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowBattleDesc))
					{
						ShowBattleDescFromBattle();
					}
				}
			});
		}
		else
		{
			ShowKeyRewardAni();
			ShowBattleDescFromBattle();
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuTowerRoundFightUITask.OnBackButtonClick");
		if (!PreButtonClick())
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
			{
				Pause();
			});
		}
	}

	private void OnRewardPreviewButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuTowerRoundFightUITask.OnRewardPreviewButtonClick");
		if (!PreButtonClick())
		{
			RewardPreviewPanelUITask.StartUITask(JiuRuTowerUtil.GetLevelReward(m_curLevelId), JiuRuTowerUtil.GetLevelRandomReward(m_curLevelId), m_mainCtrl.GetRewardPreviewPanelRoot());
		}
	}

	private void OnSubLevelDescButtonClick(int _1)
	{
		Debug.Log("JiuRuTowerRoundFightUITask.OnSubLevelDescButtonClick");
		if (!PreButtonClick())
		{
			JiuRuTowerSubLevelUITask.StartUITask(m_curTowerType, m_curLevelId, _1);
		}
	}

	protected virtual void InitPipeLineCtx(UIIntent _1)
	{
		if (!(_1 is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		m_curLevelId = uIIntentCustom.GetStructParam<int>("LevelId");
		if (uIIntentCustom.GetStructParam<bool>("ShowKeyReward"))
		{
			EnablePipelineStateMask(PipeLineStateMaskType.KeyRewardAni);
		}
		if (uIIntentCustom.GetStructParam<bool>("ShowBattleDesc"))
		{
			m_fromBattleSubLevelId = uIIntentCustom.GetStructParam<int>("FromSubLevelId");
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
			Dictionary<int, JiuruTowerFormationInfo> dictionary = m_playerContext.GamePlayer._0024hAe();
			if ((dictionary.ContainsKey(m_fromBattleSubLevelId) && dictionary.get_Item(m_fromBattleSubLevelId).Formations.Count > 0) || configDataJiuruTowerLevelInfo.Level <= m_playerContext.GamePlayer._0024gAe(configDataJiuruTowerLevelInfo.TowerType))
			{
				EnablePipelineStateMask(PipeLineStateMaskType.ShowUnlockAni);
			}
			else
			{
				EnablePipelineStateMask(PipeLineStateMaskType.ShowBattleDesc);
			}
		}
		uIIntentCustom.SetParam("ShowKeyReward", false);
		uIIntentCustom.SetParam("ShowBattleDesc", false);
		uIIntentCustom.SetParam("FromSubLevelId", 0);
		EventOnShowRewardAniEnd = uIIntentCustom.GetClassParam<Action>("ActionOnReturn");
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}

	private void ShowKeyRewardAni()
	{
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.KeyRewardAni))
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.GetRewardShowUIPrecess(), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				m_waitGetReward = true;
			}
		});
	}

	private void ShowBattleDescFromBattle()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowBattleDesc) && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.KeyRewardAni))
		{
			OnSubLevelDescButtonClick(m_fromBattleSubLevelId);
			m_fromBattleSubLevelId = 0;
		}
	}

	private bool PreButtonClick()
	{
		if (!m_waitGetReward)
		{
			return false;
		}
		Debug.Log("JiuRuTowerRoundFightUITask.PreButtonClick");
		m_waitGetReward = false;
		List<BagItem> list = new List<BagItem>();
		foreach (ItemInfo item in JiuRuTowerUtil.GetLevelReward(m_curLevelId))
		{
			list.Add(new BagItem(item.ItemType, item.ItemId, item.Count));
		}
		ShowRewardUITask.StartUITask(list, _1: false, () =>
		{
			OnBackButtonClick(null);
			if (EventOnShowRewardAniEnd != null)
			{
				EventOnShowRewardAniEnd();
				EventOnShowRewardAniEnd = null;
			}
		});
		return true;
	}

	private void UpdateForShowKeyRewardAni()
	{
		EnablePipelineStateMask(PipeLineStateMaskType.KeyRewardAni);
		StartUpdatePipeLine();
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnJiuruTowerResetSubLevelFormationAck += OnJiuruTowerResetSubLevelFormationAck;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnJiuruTowerResetSubLevelFormationAck -= OnJiuruTowerResetSubLevelFormationAck;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JiuRuTa");
	}

	private void OnJiuruTowerResetSubLevelFormationAck(int _1, int _1)
	{
		if (_1 == 0)
		{
			StartUpdatePipeLine();
		}
	}
}
