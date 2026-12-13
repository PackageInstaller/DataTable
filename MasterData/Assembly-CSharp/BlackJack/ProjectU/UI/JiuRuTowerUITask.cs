using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerUITask(string _1) : UITask(_1)
{
	protected enum JiuRuTowerActionType
	{
		None,
		LayerUnlock,
		ShowBattleDesc,
		ShowRoundFight
	}

	protected enum PipeLineStateMaskType
	{
		ChangeTower,
		FromLastBattle,
		TestLayerUnlock
	}

	private JiuruTowerType m_curTowerType = JiuruTowerType.JiuruTowerType_Main;

	private int m_curLevel;

	private int m_fromBattleLevelId;

	private int m_fromBattleSubLevelId;

	private bool m_battleWin;

	private HashSet<int> m_keyLevelIdSet = new HashSet<int>();

	private int m_curFormationLevel;

	private JiuRuTowerActionType m_actionType;

	private List<JiuruTowerType> m_towerTypeList = new List<JiuruTowerType>();

	private List<ConfigDataJiuruTowerLevelInfo> m_curTowerLevelInfoList = new List<ConfigDataJiuruTowerLevelInfo>();

	private Dictionary<int, int> m_buffUnlockDic = new Dictionary<int, int>();

	private JiuRuTowerUIController m_mainCtrl;

	private const string ParamKey_IsWin = "IsWin";

	private const string ParamKey_FromLastBattle = "FromLastBattle";

	private const string ParamKey_FromBattleLevelId = "FromBattleLevelId";

	private const string ParamKey_FromBattleSubLevelId = "FromBattleSubLevelId";

	private const string ParamKey_TowerType = "TowerType";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuTowerUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuTaUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuTowerUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuTowerUIController"),
			m_ctrlName = "JiuRuTowerUIController"
		}
	};

	public static string TaskName = "JiuRuTowerUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static JiuRuTowerUITask StartUITask(UIIntent _1, JiuruTowerType _1, bool _1 = false, bool _1 = false, int _1 = 0, int _1 = 0)
	{
		if (!JiuRuTowerUtil.IsJiuRuTowerOpen())
		{
			Debug.LogError("JiuRuTowerUITask.StartUITask JiuRuTowerUITask is not running");
			return null;
		}
		if (JiuRuTowerUtil.GetTowerInfoByTowerType(_1) == null || !JiuRuTowerUtil.CanEnterTower(_1))
		{
			_1 = JiuruTowerType.JiuruTowerType_Main;
		}
		if (JiuRuTowerUtil.IsTowerNewOpen())
		{
			List<ConfigDataJiuruTowerLevelInfo> towerLevelInfoByTowerType = JiuRuTowerUtil.GetTowerLevelInfoByTowerType(_1);
			if (towerLevelInfoByTowerType.Count <= 0)
			{
				Debug.LogError($"JiuRuTowerUITask not Valid Type {_1.ToString()}");
				return null;
			}
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = towerLevelInfoByTowerType.get_Item(0);
			if (configDataJiuruTowerLevelInfo.SubLevelList == null || configDataJiuruTowerLevelInfo.SubLevelList.Count <= 0)
			{
				JiuRuTowerUtil.SendBattleStartNetTask(_1, configDataJiuruTowerLevelInfo.ID, 0, configDataJiuruTowerLevelInfo.BattleSceneId);
				return null;
			}
			Debug.LogError("JiuRuTowerUITask First Main Tower Level Has SubLevel");
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("IsWin", _1);
		uIIntentReturnable.SetParam("FromLastBattle", _1);
		uIIntentReturnable.SetParam("FromBattleLevelId", _1);
		uIIntentReturnable.SetParam("FromBattleSubLevelId", _1);
		uIIntentReturnable.SetParam("TowerType", _1);
		JiuRuTowerUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as JiuRuTowerUITask;
		if (obj == null)
		{
			Debug.LogError("JiuRuTowerUITask.StartUITask start fail");
		}
		return obj;
	}

	public static void ShowLayerUnlockAniForTest()
	{
		if (UIManager.Instance.FindUITaskWithName(TaskName) is JiuRuTowerUITask { State: TaskState.Running } jiuRuTowerUITask)
		{
			jiuRuTowerUITask.EnablePipelineStateMask(PipeLineStateMaskType.TestLayerUnlock);
			jiuRuTowerUITask.StartUpdatePipeLine();
		}
	}

	public static void TestLayerMove(int _1 = 0)
	{
		if (UIManager.Instance.FindUITaskWithName(TaskName) is JiuRuTowerUITask { State: TaskState.Running, m_mainCtrl: var mainCtrl } jiuRuTowerUITask)
		{
			mainCtrl.ShowLayerMoveAni((_1 == 0) ? jiuRuTowerUITask.m_curLevel : _1);
		}
	}

	public static void UpdatePipeline()
	{
		if (UIManager.Instance.FindUITaskWithName(TaskName) is JiuRuTowerUITask { State: TaskState.Running } jiuRuTowerUITask && !jiuRuTowerUITask.IsAnyPipeLineRuning())
		{
			jiuRuTowerUITask.StartUpdatePipeLine();
		}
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", null);
			m_mainCtrl.SetButtonClickListener("m_towerUpResetButton", null);
			m_mainCtrl.SetButtonClickListener("m_towerDownResetButton", null);
			m_mainCtrl.SetButtonClickListener("m_mainButton", null);
			m_mainCtrl.EventOnSelectButtonClick -= OnSelectTowerButtonClick;
			m_mainCtrl.EventOnRewardPreviewButtonClick -= OnRewardPreviewButtonClick;
			m_mainCtrl.EventOnBattleButtonClick -= OnLevelDescButtonClick;
			m_mainCtrl.EventOnAddChallengeButtonClick -= OnAddChallengeTimeButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuTowerUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.InitTowerSelectButton(m_towerTypeList);
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", OnSweepButtonClick);
			m_mainCtrl.SetButtonClickListener("m_towerUpResetButton", OnResetTowerButtonClick);
			m_mainCtrl.SetButtonClickListener("m_towerDownResetButton", OnResetTowerButtonClick);
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
			m_mainCtrl.EventOnSelectButtonClick += OnSelectTowerButtonClick;
			m_mainCtrl.EventOnRewardPreviewButtonClick += OnRewardPreviewButtonClick;
			m_mainCtrl.EventOnBattleButtonClick += OnLevelDescButtonClick;
			m_mainCtrl.EventOnAddChallengeButtonClick += OnAddChallengeTimeButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeTower))
		{
			m_towerTypeList.Clear();
			foreach (ConfigDataJiuruTowerInfo value in ConfigDataLoader.Instance.GetAllConfigDataJiuruTowerInfo().Values)
			{
				m_towerTypeList.Add(value.TowerType);
			}
			m_towerTypeList.Sort((JiuruTowerType jiuruTowerType, JiuruTowerType jiuruTowerType2) =>
			{
				if (jiuruTowerType == JiuruTowerType.JiuruTowerType_Main)
				{
					return 1;
				}
				return (jiuruTowerType2 == JiuruTowerType.JiuruTowerType_Main) ? (-1) : (jiuruTowerType - jiuruTowerType2);
			});
			m_curTowerLevelInfoList = JiuRuTowerUtil.GetTowerLevelInfoByTowerType(m_curTowerType);
			m_keyLevelIdSet.Clear();
			int num = 0;
			JiuruTowerUnlockType jiuruTowerUnlockType = JiuruTowerUnlockType.JiuruTowerUnlockType_None;
			foreach (ConfigDataJiuruTowerLevelInfo curTowerLevelInfo in m_curTowerLevelInfoList)
			{
				if (curTowerLevelInfo.UnlockType != jiuruTowerUnlockType || curTowerLevelInfo.UnlockParam != num)
				{
					m_keyLevelIdSet.Add(curTowerLevelInfo.ID);
					jiuruTowerUnlockType = curTowerLevelInfo.UnlockType;
					num = curTowerLevelInfo.UnlockParam;
				}
			}
			m_buffUnlockDic.Clear();
			foreach (ConfigDataJiuruTowerLevelInfo curTowerLevelInfo2 in m_curTowerLevelInfoList)
			{
				foreach (int condBuf in curTowerLevelInfo2.CondBufList)
				{
					if (!m_buffUnlockDic.ContainsKey(condBuf))
					{
						m_buffUnlockDic.set_Item(condBuf, curTowerLevelInfo2.Level - 1);
					}
				}
			}
		}
		int num2 = m_playerContext.GamePlayer._0024OvD(m_curTowerType);
		m_curLevel = ((num2 >= m_curTowerLevelInfoList.get_Item(m_curTowerLevelInfoList.Count - 1).Level) ? num2 : (num2 + 1));
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = m_curTowerLevelInfoList.Find((ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo3) => configDataJiuruTowerLevelInfo3.Level == m_curLevel);
		m_curFormationLevel = 0;
		foreach (int condBuf2 in configDataJiuruTowerLevelInfo.CondBufList)
		{
			ConfigDataCondBufInfo configDataCondBufInfo = ConfigDataLoader.Instance.GetConfigDataCondBufInfo(condBuf2);
			if (m_curFormationLevel < configDataCondBufInfo.Param3)
			{
				m_curFormationLevel = configDataCondBufInfo.Param3;
			}
		}
		m_actionType = JiuRuTowerActionType.None;
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.FromLastBattle))
		{
			return;
		}
		if (m_battleWin)
		{
			m_actionType = JiuRuTowerActionType.LayerUnlock;
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo2 = m_curTowerLevelInfoList.Find((ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo3) => m_curLevel == configDataJiuruTowerLevelInfo3.Level);
			if (configDataJiuruTowerLevelInfo2 != null && configDataJiuruTowerLevelInfo2.SubLevelList != null && configDataJiuruTowerLevelInfo2.SubLevelList.Count > 0)
			{
				foreach (int subLevel in configDataJiuruTowerLevelInfo2.SubLevelList)
				{
					Dictionary<int, JiuruTowerFormationInfo> dictionary = m_playerContext.GamePlayer._0024PvD();
					if (dictionary.ContainsKey(subLevel) && dictionary.get_Item(subLevel).Formations.Count > 0)
					{
						m_actionType = JiuRuTowerActionType.ShowRoundFight;
					}
				}
				return;
			}
			if (num2 >= m_curTowerLevelInfoList.get_Item(m_curTowerLevelInfoList.Count - 1).Level)
			{
				m_actionType = JiuRuTowerActionType.None;
			}
		}
		else if (configDataJiuruTowerLevelInfo.ID == m_fromBattleLevelId && (configDataJiuruTowerLevelInfo.SubLevelList.Count <= 0 || configDataJiuruTowerLevelInfo.SubLevelList.Contains(m_fromBattleSubLevelId)))
		{
			m_actionType = JiuRuTowerActionType.ShowBattleDesc;
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024NNb<int, ItemType>(EventID.Bag_ItemUseSuccess, UpdateTopPanel);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024qNb<int, ItemType>(EventID.Bag_ItemUseSuccess, UpdateTopPanel);
		base.UnregisterPlayerContextEvents();
	}

	private void UpdateTopPanel(int _1, ItemType _1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateTopPanel();
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateTopPanel();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeTower))
		{
			int num = 0;
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				num = m_fromBattleLevelId;
			}
			m_mainCtrl.InitPanelState();
			m_mainCtrl.SetKeyLevelInfo(m_keyLevelIdSet);
			m_mainCtrl.UpdateMiddleTower(m_curLevel, m_curTowerLevelInfoList, m_actionType == JiuRuTowerActionType.LayerUnlock, num);
			m_mainCtrl.UpdateBuffPanel(m_curTowerType, m_curFormationLevel, m_buffUnlockDic);
			m_mainCtrl.UpdateTowerSelectButton(m_curTowerType);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, (UIProcess uIProcess, bool flag) =>
			{
				if (flag)
				{
					switch (m_actionType)
					{
					case JiuRuTowerActionType.LayerUnlock:
						TryShowLayerUnlock();
						break;
					case JiuRuTowerActionType.ShowBattleDesc:
						TryShowBattleDesc();
						break;
					case JiuRuTowerActionType.ShowRoundFight:
						if (JiuRuTowerUtil.IsTowerClear(m_curTowerType))
						{
							JiuRuTowerRoundFightUITask.ShowKeyRewardAni(m_curTowerLevelInfoList.Find((ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo) => configDataJiuruTowerLevelInfo.Level == m_curLevel).ID, m_fromBattleSubLevelId, null);
						}
						else
						{
							JiuRuTowerRoundFightUITask.StartUITaskFromBattle(m_fromBattleLevelId, m_fromBattleSubLevelId);
						}
						break;
					}
				}
			});
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TestLayerUnlock))
		{
			m_mainCtrl.UpdateMiddleTower(m_curLevel, m_curTowerLevelInfoList, _1: true, 0);
			m_mainCtrl.EventOnLayerMoveEnd += m_mainCtrl.ShowCurLayerUnlock;
			m_mainCtrl.ShowLayerMoveAni();
		}
	}

	protected override void OnTick()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.OnTick();
		}
		if (!m_currPipeLineCtx.m_isRuning && !JiuRuTowerUtil.CanEnterTower(m_curTowerType))
		{
			OnSelectTowerButtonClick(JiuruTowerType.JiuruTowerType_Main);
		}
		base.OnTick();
	}

	private void OnAddChallengeTimeButtonClick(bool _1)
	{
		Debug.Log("JiuRuTowerUITask.OnAddChallengeTimeButtonClick");
		JiuRuTowerAddChallengeTimeUITask.StartUITask(_1, () =>
		{
			StartUpdatePipeLine();
		});
	}

	private void OnResetTowerButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.ShowLayerMoveAni(m_curLevel);
	}

	private void OnQuickCb(UIControllerBase _1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnSelectTowerButtonClick(JiuruTowerType _1)
	{
		Debug.Log("JiuRuTowerUITask.OnSelectButtonClick");
		string text = AudioUtil.GetDefaultButtonClickSoundName();
		if (!JiuRuTowerUtil.CanEnterTower(_1))
		{
			AudioPlayUtility.PlayUISound(text);
		}
		else
		{
			switch (_1)
			{
			case JiuruTowerType.JiuruTowerType_Main:
				text = "";
				break;
			case JiuruTowerType.JiuruTowerType_Fire:
				text = "UI_JiuRuTa_Button1_Normal";
				break;
			case JiuruTowerType.JiuruTowerType_Ice:
				text = "UI_JiuRuTa_Button2_Normal";
				break;
			case JiuruTowerType.JiuruTowerType_Electricity:
				text = "UI_JiuRuTa_Button3_Normal";
				break;
			case JiuruTowerType.JiuruTowerType_Light:
				text = "UI_JiuRuTa_Button4_Normal";
				break;
			case JiuruTowerType.JiuruTowerType_Shadow:
				text = "UI_JiuRuTa_Button5_Normal";
				break;
			}
			AudioPlayUtility.PlayUISound(text);
		}
		if (_1 == m_curTowerType || !m_mainCtrl.CanChangeTowerType())
		{
			return;
		}
		if (!JiuRuTowerUtil.CheckTowerTypeUnlock(_1))
		{
			TipWindowUITask.ShowTipWindow(JiuRuTowerUtil.GetTowerLockTip(_1));
			AudioPlayUtility.PlayUISound(AudioUtil.GetDefaultButtonClickSoundName());
			return;
		}
		if (!JiuRuTowerUtil.CheckTowerOpen(_1))
		{
			TipWindowUITask.ShowTipWindow(JiuRuTowerUtil.GetTowerCloseTipString(_1));
			AudioPlayUtility.PlayUISound(AudioUtil.GetDefaultButtonClickSoundName());
			return;
		}
		m_curTowerType = _1;
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeTower);
		m_mainCtrl.UpdateTowerSelectButton(m_curTowerType);
		PlayUIProcess(m_mainCtrl.GetChangeTowerUIProcess(_1: true), _1: true, delegate
		{
			StartUpdatePipeLine();
			PlayUIProcess(m_mainCtrl.GetChangeTowerUIProcess(_1: false));
		});
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuTowerUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuTowerUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_JiuruTower);
	}

	private void OnRewardPreviewButtonClick(int _1)
	{
		Debug.Log("JiuRuTowerUITask.OnRewardPreviewButtonClick");
		List<ItemInfo> levelReward = JiuRuTowerUtil.GetLevelReward(_1);
		List<ItemInfo> levelRandomReward = JiuRuTowerUtil.GetLevelRandomReward(_1);
		RewardPreviewPanelUITask.StartUITask(levelReward, levelRandomReward, m_mainCtrl.GetRewardPreviewPanelRoot(_1));
	}

	private void OnLevelDescButtonClick(int _1)
	{
		Debug.Log("JiuRuTowerUITask.OnLevelDescButtonClick");
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		if (configDataJiuruTowerLevelInfo != null)
		{
			if (configDataJiuruTowerLevelInfo.Level > m_curLevel || !m_playerContext.GamePlayer._0024ovD(configDataJiuruTowerLevelInfo.ID))
			{
				OnRewardPreviewButtonClick(configDataJiuruTowerLevelInfo.ID);
			}
			else if (configDataJiuruTowerLevelInfo.SubLevelList.Count <= 0)
			{
				JiuRuTowerNormalLevelDesUITask.StartUITask(m_curTowerType, _1);
			}
			else
			{
				JiuRuTowerRoundFightUITask.StartUITask(_1);
			}
		}
	}

	private void OnSweepButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuTowerUITask.OnSweepButtonClick");
		int clearLevel = m_playerContext.GamePlayer._0024OvD(m_curTowerType);
		JiuRuTowerSweepUITask.StartUITask(null, m_curTowerLevelInfoList.Find((ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo) => configDataJiuruTowerLevelInfo.Level == clearLevel)?.ID ?? 0, m_curTowerType);
	}

	private void OnJiuRuTowerSweepAck(int _1, JiuruTowerSweepInterfaceInfo _1)
	{
		if (_1 == 0 && State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_curTowerType = uIIntentCustom.GetStructParam<JiuruTowerType>("TowerType");
			if (uIIntentCustom.GetStructParam<bool>("FromLastBattle"))
			{
				EnablePipelineStateMask(PipeLineStateMaskType.FromLastBattle);
				m_battleWin = uIIntentCustom.GetStructParam<bool>("IsWin");
				m_fromBattleSubLevelId = uIIntentCustom.GetStructParam<int>("FromBattleSubLevelId");
			}
			m_fromBattleLevelId = uIIntentCustom.GetStructParam<int>("FromBattleLevelId");
			uIIntentCustom.SetParam("FromLastBattle", false);
			uIIntentCustom.SetParam("IsWin", false);
			uIIntentCustom.SetParam("FromBattleLevelId", 0);
			uIIntentCustom.SetParam("FromBattleSubLevelId", 0);
		}
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnJiuruTowerSweepAck += OnJiuRuTowerSweepAck;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnJiuruTowerSweepAck -= OnJiuRuTowerSweepAck;
	}

	private void TryShowLayerUnlock()
	{
		if (m_actionType != JiuRuTowerActionType.LayerUnlock)
		{
			return;
		}
		int lastClearLevel = m_playerContext.GamePlayer._0024OvD(m_curTowerType);
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = m_curTowerLevelInfoList.Find((ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo2) => configDataJiuruTowerLevelInfo2.Level == lastClearLevel);
		if (configDataJiuruTowerLevelInfo != null && configDataJiuruTowerLevelInfo.SubLevelList != null && configDataJiuruTowerLevelInfo.SubLevelList.Count > 0)
		{
			JiuRuTowerRoundFightUITask.ShowKeyRewardAni(configDataJiuruTowerLevelInfo.ID, m_fromBattleSubLevelId, () =>
			{
				m_mainCtrl.EventOnLayerMoveEnd += m_mainCtrl.ShowCurLayerUnlock;
				m_mainCtrl.ShowLayerMoveAni();
			});
		}
		else
		{
			m_mainCtrl.EventOnLayerMoveEnd += m_mainCtrl.ShowCurLayerUnlock;
			m_mainCtrl.ShowLayerMoveAni();
		}
	}

	private void TryShowBattleDesc()
	{
		if (m_actionType == JiuRuTowerActionType.ShowBattleDesc)
		{
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = m_curTowerLevelInfoList.Find((ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo2) => configDataJiuruTowerLevelInfo2.Level == m_curLevel);
			if (configDataJiuruTowerLevelInfo.SubLevelList.Count <= 0)
			{
				JiuRuTowerNormalLevelDesUITask.StartUITask(m_curTowerType, configDataJiuruTowerLevelInfo.ID);
			}
			else
			{
				JiuRuTowerRoundFightUITask.StartUITaskFromBattle(configDataJiuruTowerLevelInfo.ID, m_fromBattleSubLevelId);
			}
		}
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JiuRuTa");
	}
}
