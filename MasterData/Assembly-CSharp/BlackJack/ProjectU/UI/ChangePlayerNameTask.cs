using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicBase.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class ChangePlayerNameTask(string _1) : UITask(typeof(ChangePlayerNameTask).Name)
{
	private ChangePlayerNameUICtrl m_mainCtrl;

	private const int MAX_NAME_COUNT = 8;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ChangePlayerNameLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CreatePlayerPrefab_ABS/CreatePlayerUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ChangePlayerNameLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ChangePlayerNameUICtrl"),
			m_ctrlName = "ChangePlayerNameUICtrl"
		}
	};

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ChangePlayerNameTask StartTask(Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ChangePlayerNameTask).Name);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is ChangePlayerNameTask result))
		{
			Debug.LogError("start ChangePlayerNameTask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		UnityEngine.Random.InitState((int)(DateTime.Now.Ticks - new DateTime(1970, 1, 1).Ticks));
		m_actionOnEnd = (_1 as UIIntentCustom).GetClassParam<Action>("actionOnEnd");
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.ShowUI();
		}
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as ChangePlayerNameUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_randomNameButton", OnRandomNameCb);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonCb);
		}
		RegisterListener();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnregisterListener();
	}

	private void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024qNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: true));
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnRandomNameCb(UIControllerBase _1)
	{
		Singleton<SDKProxy>.Instance.Event(61);
		RandNameHelper randNameHelper = new RandNameHelper();
		AudioPlayUtility.PlaySoundIndependently("Play_ui_Generic_chouqian_click");
		(_1 as ChangePlayerNameUICtrl).m_inputName.text = randNameHelper._0024sf();
	}

	private void OnConfirmButtonCb(UIControllerBase _1)
	{
		if (IsUIInputEnable)
		{
			string text = CommonUtility.FilterEmoji((_1 as ChangePlayerNameUICtrl).m_inputName.text);
			text = CommonUtility.FilterUnvalidChar(text);
			if (string.IsNullOrEmpty(text))
			{
				CommonUtility.ShowErrorCodeStringInfo(-9);
			}
			else if (text.Length > 8)
			{
				CommonUtility.ShowErrorCodeStringInfo(-4);
			}
			else if (Singleton<SensitiveWordManager>.Instance._0024ldb("", text))
			{
				CommonUtility.ShowErrorCodeStringInfo(-7);
			}
			else
			{
				StartCreateCharacterReq(text);
			}
		}
	}

	public void StartCreateCharacterReq(string _1)
	{
		ChangePlayerNameNetTask changePlayerNameNetTask = new ChangePlayerNameNetTask(_1, _1: true);
		changePlayerNameNetTask.EventOnStop += (Task task) =>
		{
			if (task is ChangePlayerNameNetTask changePlayerNameNetTask2)
			{
				if (changePlayerNameNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(changePlayerNameNetTask2.Result);
					if ((GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024tiD() == changePlayerNameNetTask2.m_playerNewName)
					{
						Stop();
						NotifyEnd();
					}
				}
				else
				{
					Singleton<SDKProxy>.Instance.Event(62);
					Stop();
					NotifyEnd();
				}
			}
		};
		changePlayerNameNetTask.Start();
	}

	private void NotifyEnd()
	{
		if (m_actionOnEnd != null)
		{
			Action actionOnEnd = m_actionOnEnd;
			m_actionOnEnd = null;
			actionOnEnd();
		}
	}
}
