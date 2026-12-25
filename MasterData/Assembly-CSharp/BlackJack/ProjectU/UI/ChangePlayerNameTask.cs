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

public sealed class ChangePlayerNameTask(string p1) : UITask(typeof(ChangePlayerNameTask).Name)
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

	public static ChangePlayerNameTask StartTask(Action p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ChangePlayerNameTask).Name);
		uIIntentCustom.SetParam("actionOnEnd", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is ChangePlayerNameTask result))
		{
			Debug.LogError("start ChangePlayerNameTask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		UnityEngine.Random.InitState((int)(DateTime.Now.Ticks - new DateTime(1970, 1, 1).Ticks));
		m_actionOnEnd = (p1 as UIIntentCustom).GetClassParam<Action>("actionOnEnd");
		return base.OnStart(p1, p2);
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
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: true));
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnRandomNameCb(UIControllerBase p1)
	{
		Singleton<SDKProxy>.Instance.Event(61);
		RandNameHelper randNameHelper = new RandNameHelper();
		AudioPlayUtility.PlaySoundIndependently("Play_ui_Generic_chouqian_click");
		(p1 as ChangePlayerNameUICtrl).m_inputName.text = randNameHelper._0024sf();
	}

	private void OnConfirmButtonCb(UIControllerBase p1)
	{
		if (IsUIInputEnable)
		{
			string p2 = CommonUtility.FilterEmoji((p1 as ChangePlayerNameUICtrl).m_inputName.text);
			p2 = CommonUtility.FilterUnvalidChar(p2);
			if (string.IsNullOrEmpty(p2))
			{
				CommonUtility.ShowErrorCodeStringInfo(-9);
			}
			else if (p2.Length > 8)
			{
				CommonUtility.ShowErrorCodeStringInfo(-4);
			}
			else if (Singleton<SensitiveWordManager>.Instance._0024QDb("", p2))
			{
				CommonUtility.ShowErrorCodeStringInfo(-7);
			}
			else
			{
				StartCreateCharacterReq(p2);
			}
		}
	}

	public void StartCreateCharacterReq(string p1)
	{
		ChangePlayerNameNetTask changePlayerNameNetTask = new ChangePlayerNameNetTask(p1, p2: true);
		changePlayerNameNetTask.EventOnStop += (Task task) =>
		{
			if (task is ChangePlayerNameNetTask changePlayerNameNetTask2)
			{
				if (changePlayerNameNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(changePlayerNameNetTask2.Result);
					if ((GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024vjD() == changePlayerNameNetTask2.m_playerNewName)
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
