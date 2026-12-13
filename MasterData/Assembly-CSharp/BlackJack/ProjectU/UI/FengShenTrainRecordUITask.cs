using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainRecordUITask(string _1) : UITask(typeof(FengShenTrainRecordUITask).Name)
{
	public enum RecordType
	{
		Event,
		Command,
		End
	}

	private static string ParamKey_ActionOnEnd = "ActionOnEnd";

	private static string ParamKey_IsSkipPreform = "IsSkipPreform";

	private FengShenTrainRecordUIController m_mainCtrl;

	private FengShenTrainRecordEventTipUIController m_eventTipCtrl;

	private FengShenTrainingInfo m_initialTrainingInfo;

	private List<Dictionary<FengShenTrainingPropertyType, int>> m_propertyChangeInfoList = new List<Dictionary<FengShenTrainingPropertyType, int>>();

	private List<KeyValuePair<RecordType, int>> m_recordList = new List<KeyValuePair<RecordType, int>>();

	private float m_eventPlayTick;

	private bool m_isPlaying;

	private int m_playingIndex;

	private bool m_isSkipPrefrom;

	private Action m_actionOnEnd;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FengShenTrainRecordUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenTrainningRecordPanel.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FengShenTrainRecordEventTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenEventPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenTrainRecordUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenTrainRecordUIController"),
			m_ctrlName = "FengShenTrainRecordUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenTrainRecordEventTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenTrainRecordEventTipUIController"),
			m_ctrlName = "FengShenTrainRecordEventTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool CanSkipRecord()
	{
		if (GameStaticVar.gamePlayer._0024fRd() == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024fRd().Round >= 3;
	}

	public static FengShenTrainRecordUITask StartUITask(UIIntent _1, bool _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FengShenTrainRecordUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActionOnEnd, _1);
		uIIntentReturnable.SetParam(ParamKey_IsSkipPreform, _1);
		FengShenTrainRecordUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as FengShenTrainRecordUITask;
		if (obj == null)
		{
			Debug.LogError("start FengShenTrainRecordUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_skipButton", null);
		}
		if (m_eventTipCtrl != null)
		{
			m_eventTipCtrl.SetButtonClickListener("m_backButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
		m_initialTrainingInfo = null;
		m_actionOnEnd = null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FengShenTrainRecordUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_skipButton", OnSkipButtonClick);
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_eventTipCtrl = m_uiCtrlArray[1] as FengShenTrainRecordEventTipUIController;
		}
		if (m_eventTipCtrl != null)
		{
			m_eventTipCtrl.SetButtonClickListener("m_backButton", OnEventTipCloseButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_isPlaying = false;
		FengShenTrainingInfo trainingInfo = FengShenEventUtil.GetTrainingInfo();
		m_initialTrainingInfo = trainingInfo._0024BHb();
		m_initialTrainingInfo.Properties = CopyDic(trainingInfo.PropertiesDailyBase);
		m_propertyChangeInfoList.Clear();
		m_propertyChangeInfoList.Add(CopyDic(m_initialTrainingInfo.Properties));
		m_initialTrainingInfo.ExecInstructionInfos.Clear();
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in trainingInfo.ExecInstructionInfos)
		{
			m_initialTrainingInfo.ExecInstructionInfos.Add(new FengShenTrainingExecInstructionInfo
			{
				Id = execInstructionInfo.Id,
				Index = execInstructionInfo.Index,
				IsTrainingEvent = execInstructionInfo.IsTrainingEvent
			});
		}
		m_recordList.Clear();
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo2 in m_initialTrainingInfo.ExecInstructionInfos)
		{
			if (execInstructionInfo2.IsTrainingEvent)
			{
				m_recordList.Add(new KeyValuePair<RecordType, int>(RecordType.Event, execInstructionInfo2.Id));
			}
			else
			{
				m_recordList.Add(new KeyValuePair<RecordType, int>(RecordType.Command, execInstructionInfo2.Id));
			}
			GameStaticVar.gamePlayer._0024MRd(m_initialTrainingInfo, execInstructionInfo2);
			m_propertyChangeInfoList.Add(CopyDic(m_initialTrainingInfo.Properties));
		}
		m_recordList.Add(new KeyValuePair<RecordType, int>(RecordType.End, 0));
	}

	protected override void UpdateView()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_mainCtrl.InitPanel(m_propertyChangeInfoList.get_Item(0), GameStaticVar.gamePlayer._0024fRd());
		if (m_isSkipPrefrom)
		{
			m_mainCtrl.CompRecord(FengShenEventUtil.GetTrainingInfo(), m_propertyChangeInfoList, 1f);
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				if (!m_isSkipPrefrom)
				{
					m_playingIndex = 0;
					m_eventPlayTick = -1f;
					m_isPlaying = true;
				}
				else
				{
					m_playingIndex = m_recordList.Count;
					m_isPlaying = false;
				}
			}
		});
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("FengShenTrainRecordUITask.OnBackButtonClick");
		if (m_isPlaying || m_playingIndex < m_recordList.Count)
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
		if (m_actionOnEnd != null)
		{
			Action actionOnEnd = m_actionOnEnd;
			m_actionOnEnd = null;
			actionOnEnd();
		}
	}

	private void OnSkipButtonClick(UIControllerBase _1)
	{
		Debug.Log("FengShenTrainRecordUITask.OnSkipButtonClick");
		if (CanSkipRecord())
		{
			m_mainCtrl.StopAllCoroutines();
			m_isPlaying = false;
			m_playingIndex = int.MaxValue;
			m_mainCtrl.CompRecord(FengShenEventUtil.GetTrainingInfo(), m_propertyChangeInfoList, 0.5f);
		}
	}

	private void OnEventTipCloseButtonClick(UIControllerBase _1)
	{
		if (m_eventTipCtrl.IsShowing())
		{
			m_eventTipCtrl.ShowOrClosePanel(true, true);
			return;
		}
		m_eventTipCtrl.ShowOrClosePanel(false, false);
		m_isPlaying = true;
	}

	private void PlayNextRecord(int _1, KeyValuePair<RecordType, int> _1)
	{
		switch (_1.Key)
		{
		case RecordType.Command:
		{
			ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo2 = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1.Value);
			m_eventPlayTick = (float)configDataFengShenTrainingInstructionInfo2.RecordTime * 1f / 1000f;
			m_mainCtrl.PlaySingleCommand(_1.Value, m_propertyChangeInfoList.get_Item(_1), m_propertyChangeInfoList.get_Item(_1 + 1));
			break;
		}
		case RecordType.Event:
		{
			ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1.Value);
			m_eventPlayTick = (float)configDataFengShenTrainingInstructionInfo.RecordTime * 1f / 1000f;
			SceneLayerBase sceneLayerBase = (m_layerArray.IsIndexValid(1) ? m_layerArray[1] : null);
			if (sceneLayerBase != null)
			{
				m_isPlaying = false;
				if (sceneLayerBase.State == SceneLayerBase.LayerState.Unused)
				{
					SceneManager.Instance.PushLayer(sceneLayerBase);
				}
				m_eventTipCtrl.UpdatePanel(_1.Value);
				m_eventTipCtrl.ShowOrClosePanel(true, false);
			}
			m_eventPlayTick = (float)configDataFengShenTrainingInstructionInfo.RecordTime * 1f / 1000f;
			m_mainCtrl.PlaySingleCommand(_1.Value, m_propertyChangeInfoList.get_Item(_1), m_propertyChangeInfoList.get_Item(_1 + 1));
			m_mainCtrl.CreateEventTip(_1.Value);
			break;
		}
		case RecordType.End:
			m_mainCtrl.PlayEnd();
			m_eventPlayTick = 1f;
			break;
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!m_isPlaying)
		{
			return;
		}
		m_eventPlayTick -= Time.deltaTime;
		if (m_eventPlayTick < 0f)
		{
			if (m_playingIndex < m_recordList.Count)
			{
				PlayNextRecord(m_playingIndex, m_recordList.get_Item(m_playingIndex));
				m_playingIndex++;
			}
			else
			{
				m_mainCtrl.SetEndState();
				m_isPlaying = false;
			}
		}
	}

	private Dictionary<FengShenTrainingPropertyType, int> CopyDic(Dictionary<FengShenTrainingPropertyType, int> _1)
	{
		Dictionary<FengShenTrainingPropertyType, int> dictionary = new Dictionary<FengShenTrainingPropertyType, int>();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in _1)
		{
			dictionary.set_Item(item.Key, item.Value);
		}
		return dictionary;
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_isSkipPrefrom = uIIntentCustom.GetStructParam<bool>(ParamKey_IsSkipPreform);
			m_actionOnEnd = uIIntentCustom.GetClassParam<Action>(ParamKey_ActionOnEnd);
			uIIntentCustom.SetParam(ParamKey_ActionOnEnd, null);
			uIIntentCustom.SetParam(ParamKey_IsSkipPreform, false);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
