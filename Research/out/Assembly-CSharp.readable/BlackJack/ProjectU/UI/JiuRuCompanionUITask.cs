using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionUITask(string p1) : UITask(typeof(JiuRuCompanionUITask).Name)
{
	private static string ParamKey_CompLevelId = "CompLevelId";

	private static string ParamKey_EnterLevel = "EnterLevel";

	private JiuRuCompanionUIController m_mainCtrl;

	private int m_activityId;

	private int m_level;

	private int m_grade;

	private int m_compLevelId;

	private List<JiuruCompanionEnterType> m_typeList = new List<JiuruCompanionEnterType>
	{
		JiuruCompanionEnterType.JiuruCompanionEnterType_Fire,
		JiuruCompanionEnterType.JiuruCompanionEnterType_Ice,
		JiuruCompanionEnterType.JiuruCompanionEnterType_Electricity,
		JiuruCompanionEnterType.JiuruCompanionEnterType_Light,
		JiuruCompanionEnterType.JiuruCompanionEnterType_Shadow,
		JiuruCompanionEnterType.JiuruCompanionEnterType_Dusk
	};

	private List<int> m_levelList = new List<int>();

	private List<int> m_gradeList = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuCompanionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiuRuZhiJing_ABS/JiuRuZhiJingUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuCompanionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuCompanionUIController"),
			m_ctrlName = "JiuRuCompanionUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static JiuRuCompanionUITask StartUITask(UIIntent p1, int p2 = 0, int p3 = 0, Action<bool> p4 = null)
	{
		if (!JiuRuCompanionUtils.IsOpen(p1: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(JiuRuCompanionUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_CompLevelId, p3);
		uIIntentReturnable.SetParam(ParamKey_EnterLevel, p2);
		JiuRuCompanionUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4) as JiuRuCompanionUITask;
		if (obj == null)
		{
			Debug.LogError("start JiuRuCompanionUITask failed.");
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(OperationalActivityType.OperationalActivityType_JiuruCompanion);
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_resetButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", null);
			m_mainCtrl.EventOnLevelTabItemClick -= OnLevelTabItemClick;
			m_mainCtrl.EventOnLevelItemClick -= OnLevelItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuCompanionUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_resetButton", OnResetButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorBtnClick);
			m_mainCtrl.EventOnLevelTabItemClick += OnLevelTabItemClick;
			m_mainCtrl.EventOnLevelItemClick += OnLevelItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_gradeList.Clear();
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_JiuruCompanion);
			m_activityId = iLBOperationalActivityBase._0024eke();
			foreach (ConfigDataJiuruCompanionGradeInfo value in ConfigDataLoader.Instance.GetAllConfigDataJiuruCompanionGradeInfo().Values)
			{
				if (value.ActivityId == m_activityId)
				{
					m_gradeList.Add(value.ID);
				}
			}
			m_levelList.Clear();
			foreach (ConfigDataJiuruCompanionDifficultyInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataJiuruCompanionDifficultyInfo().Values)
			{
				if (!m_levelList.Contains(value2.Level))
				{
					m_levelList.Add(value2.Level);
				}
			}
			m_levelList.Sort();
			if (!m_levelList.Contains(m_level))
			{
				m_level = GameStaticVar.gamePlayer._0024qYd();
			}
			if (!m_levelList.Contains(m_level))
			{
				m_level = 0;
				int num = GameStaticVar.gamePlayer._0024wjD();
				foreach (int level in m_levelList)
				{
					if (num >= level && m_level < level)
					{
						m_level = level;
					}
				}
			}
		}
		int num2 = -1;
		foreach (JiuruCompanionEnterInfo value3 in GameStaticVar.gamePlayer._0024rYd().Values)
		{
			if (num2 < value3.Grade)
			{
				num2 = value3.Grade;
			}
		}
		int num3 = m_gradeList.IndexOf(num2);
		if (num3 < 0)
		{
			m_grade = m_gradeList.get_Item(0);
		}
		else if (num3 == m_gradeList.Count - 1)
		{
			m_grade = num2 + 1;
		}
		else
		{
			m_grade = m_gradeList.get_Item(num3 + 1);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_grade, m_gradeList, m_typeList, m_levelList, m_activityId);
		}
		m_mainCtrl.UpdatePanel(m_level, m_grade);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				if (p2)
				{
					OnPlayGradeUpEffect();
				}
			});
		}
		else
		{
			OnPlayGradeUpEffect();
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuCompanionUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask(Pause);
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuCompanionUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_JiuruCompanion);
	}

	private void OnResetButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuCompanionUITask.OnResetButtonClick");
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(m_activityId);
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024jke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		MessageBox.Show(StringTableId.StringTableId_JiuRuCompanionResetTip, () =>
		{
			SendResetNetTask(() =>
			{
				StartUpdatePipeLine();
			});
		}, null);
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuCompanionUITask.OnEquipSeparatorBtnClick");
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(m_activityId);
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024jke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		EquipSeparatorMainUITask.StartUITask(OperationalActivityType.OperationalActivityType_JiuruCompanion, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnLevelTabItemClick(int p1)
	{
		Debug.Log("JiuRuCompanionUITask.OnLevelTabItemClick");
		if (p1 != m_level)
		{
			m_level = p1;
			StartUpdatePipeLine();
		}
	}

	private void OnLevelItemClick(int p1)
	{
		Debug.Log("JiuRuCompanionUITask.OnLevelItemClick");
		if (GameStaticVar.gamePlayer._0024rYd().ContainsKey(p1))
		{
			return;
		}
		ConfigDataJiuruCompanionLevelInfo targetLevelInfo = null;
		ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo = null;
		foreach (ConfigDataJiuruCompanionLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataJiuruCompanionLevelInfo().Values)
		{
			if (value.EnterType == (JiuruCompanionEnterType)p1)
			{
				ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo2 = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionDifficultyInfo(value.DifficultyId);
				if (configDataJiuruCompanionDifficultyInfo2.Level == m_level && configDataJiuruCompanionDifficultyInfo2.GradeId == m_grade)
				{
					targetLevelInfo = value;
					configDataJiuruCompanionDifficultyInfo = configDataJiuruCompanionDifficultyInfo2;
					break;
				}
			}
		}
		if (targetLevelInfo == null || configDataJiuruCompanionDifficultyInfo == null)
		{
			return;
		}
		Action actionOnOpenLevelDesc = () =>
		{
			if (targetLevelInfo != null)
			{
				JiuRuCompanionLevelDescUITask.StartUITask(m_currIntent, targetLevelInfo.ID);
			}
		};
		int num = GameStaticVar.gamePlayer._0024qYd();
		Dictionary<int, JiuruCompanionEnterInfo> dictionary = GameStaticVar.gamePlayer._0024rYd();
		if ((dictionary.Count == 0 && configDataJiuruCompanionDifficultyInfo.Level != m_levelList.Last()) || (dictionary.Count > 0 && configDataJiuruCompanionDifficultyInfo.Level < num))
		{
			MessageBox.Show(StringTableId.StringTableId_JiuRuCompanionChangeLevelTip1, () =>
			{
				actionOnOpenLevelDesc();
			}, null);
			return;
		}
		bool flag = false;
		foreach (JiuruCompanionEnterInfo value2 in dictionary.Values)
		{
			if (value2.DifficultyLevel < configDataJiuruCompanionDifficultyInfo.Level)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			MessageBox.Show(StringTableId.StringTableId_JiuRuCompanionChangeLevelTip2, () =>
			{
				SendResetNetTask(() =>
				{
					StartUpdatePipeLine();
				});
			}, null);
		}
		else
		{
			actionOnOpenLevelDesc();
		}
	}

	private void OnLevelSweep(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			return;
		}
		m_compLevelId = p2;
		if (p3 != null && p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3, p2: false, () =>
			{
				StartUpdatePipeLine();
			});
		}
		else
		{
			StartUpdatePipeLine();
		}
	}

	private void OnPlayGradeUpEffect()
	{
		if (ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(m_compLevelId) != null)
		{
			JiuRuCompanionLevelUpUITask.StartUITask(m_currIntent, m_grade, () =>
			{
				UIProcess levelCompUIProcess = m_mainCtrl.GetLevelCompUIProcess();
				if (levelCompUIProcess != null)
				{
					PlayUIProcess(levelCompUIProcess);
				}
			});
		}
		m_compLevelId = 0;
	}

	private void SendResetNetTask(Action p1)
	{
		JiuRuCompanionResetNetTask jiuRuCompanionResetNetTask = new JiuRuCompanionResetNetTask();
		jiuRuCompanionResetNetTask.EventOnStop += (Task task) =>
		{
			if (task is JiuRuCompanionResetNetTask jiuRuCompanionResetNetTask2)
			{
				if (jiuRuCompanionResetNetTask2.IsNetworkError)
				{
					Debug.LogError("JiuRuCompanionResetNetTask.IsNetworkError");
				}
				else if (jiuRuCompanionResetNetTask2.Result == 0 && p1 != null)
				{
					p1();
				}
			}
		};
		jiuRuCompanionResetNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_compLevelId = uIIntentCustom.GetStructParam<int>(ParamKey_CompLevelId);
			m_level = uIIntentCustom.GetStructParam<int>(ParamKey_EnterLevel);
			uIIntentCustom.SetParam(ParamKey_CompLevelId, 0);
			uIIntentCustom.SetParam(ParamKey_EnterLevel, 0);
		}
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnJiuruCompanionSweepAck += OnLevelSweep;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnJiuruCompanionSweepAck -= OnLevelSweep;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Uncertain_2");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
