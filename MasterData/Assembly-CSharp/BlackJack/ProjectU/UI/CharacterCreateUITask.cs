using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicBase.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterCreateUITask(string _1) : UITask(typeof(CharacterCreateUITask).Name)
{
	private CharacterCreateUIController m_mainCtrl;

	private const int MAX_NAME_COUNT = 8;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterCreateUILayer",
			m_layerResPath = ConstDefine.m_characterCreateUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterCreateUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterCreateUIController"),
			m_ctrlName = "CharacterCreateUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterCreateUITask StartTask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CharacterCreateUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is CharacterCreateUITask result))
		{
			Debug.LogError("start CharacterCreateUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		UnityEngine.Random.InitState((int)(DateTime.Now.Ticks - new DateTime(1970, 1, 1).Ticks));
		return base.OnStart(_1, _1);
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
		m_mainCtrl = m_uiCtrlArray[0] as CharacterCreateUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_randomNameButton", OnRandomNameCb);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmButtonCb);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: true));
		}
	}

	private void OnRandomNameCb(UIControllerBase _1)
	{
		AudioPlayUtility.PlaySoundIndependently("Play_ui_Generic_chouqian_click");
		CharacterCreateUIController obj = _1 as CharacterCreateUIController;
		RandNameHelper randNameHelper = new RandNameHelper();
		obj.m_inputName.text = randNameHelper._0024sf();
	}

	private void OnConfirmButtonCb(UIControllerBase _1)
	{
		if (!IsUIInputEnable)
		{
			return;
		}
		CharacterCreateUIController characterCreateUIController = _1 as CharacterCreateUIController;
		string text = characterCreateUIController.m_inputName.text;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (text.Length > 8)
		{
			CommonUtility.ShowErrorCodeStringInfo(-4);
			return;
		}
		text = CommonUtility.FilterEmoji(text);
		if (Singleton<SensitiveWordManager>.Instance._0024ldb("", text))
		{
			CommonUtility.ShowErrorCodeStringInfo(-7);
		}
		else
		{
			StartCreateCharacterReq(characterCreateUIController.m_inputName.text);
		}
	}

	public void StartCreateCharacterReq(string _1)
	{
		Debug.Log("Press Create Character !!!");
		EnableUIInput(_1: false);
		CreateCharacterReqNetTask createCharacterReqNetTask = new CreateCharacterReqNetTask(_1);
		createCharacterReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is CreateCharacterReqNetTask createCharacterReqNetTask2)
			{
				if (createCharacterReqNetTask2.Result == 0)
				{
					StartPlayerInfoInitReq();
				}
				else
				{
					if (createCharacterReqNetTask2.Result != -99)
					{
						Debug.LogError("---显示创建失败---" + createCharacterReqNetTask2.Result);
					}
					EnableUIInput(_1: true);
					CommonUtility.ShowErrorCodeStringInfo(createCharacterReqNetTask2.Result);
				}
			}
		};
		createCharacterReqNetTask.Start();
	}

	private void StartPlayerInfoInitReq()
	{
		PlayerInfoInitReqNetTask playerInfoInitReqNetTask = new PlayerInfoInitReqNetTask();
		playerInfoInitReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is PlayerInfoInitReqNetTask { ReqResultState: PlayerInfoInitReqNetTask.ResultState.InitEnd })
			{
				if (Singleton<SDKProxy>.Instance.IsInit)
				{
					LoginUIServerInfo.ServerInfo currentPlayerServerInfo = LoginUITask.GetCurrentPlayerServerInfo();
					if (currentPlayerServerInfo != null)
					{
						Singleton<SDKProxy>.Instance.StartGame(Singleton<SDKProxy>.Instance.GetStartGameOrCreateRoleJsonString(currentPlayerServerInfo, 0));
					}
				}
				EnterOpening();
			}
			else
			{
				EnableUIInput(_1: true);
			}
		};
		playerInfoInitReqNetTask.Start();
	}

	private void EnterOpening()
	{
		CommonUITask.StartTask();
		Singleton<GuideManager>.CreateInstance();
		Singleton<RedPointSystem>.CreateInstance();
		Singleton<RedPointListener>.CreateInstance();
		GuideUITask.StartTask(null);
		Stop();
		PlayerPrefs.SetInt($"NeedPlayOpening_{(PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024ojD()}", 1);
		PlayerPrefs.Save();
		Singleton<OpenSceneCreator>.Instance.EnterOpenScene(20100100);
	}
}
