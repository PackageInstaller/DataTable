using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public class XiYouRoundResultUITask : UITask
{
	private bool m_success;

	private XiyouGameInfo m_gameInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "XiYouRoundResultUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouLevelUpUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "XiYouRoundResultRecorderUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouChooseRecordPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRoundResultUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRoundResultUICtrl"),
			m_ctrlName = "XiYouRoundResultUICtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRoundResultRecorderUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouChallengeRecorderUIController"),
			m_ctrlName = "XiYouChallengeRecorderUIController"
		}
	};

	private XiYouRoundResultUICtrl m_mainCtrl;

	private XiYouChallengeRecorderUIController m_recordCtrl;

	private List<XiyouGameRecordInfo> m_recordInfos;

	private const string m_successParam = "p0";

	private const string m_actonOnCloseParam = "p1";

	private const string m_gameInfoParam = "p3";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnClose;

	[ConsoleMethod("openXiYouRoundResult", "打开西游本轮结算界面", new string[] { })]
	public static XiYouRoundResultUITask StartTask(bool _1, Action _1 = null, XiyouGameInfo _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(XiYouRoundResultUITask).Name);
		uIIntentCustom.SetParam("p0", _1);
		uIIntentCustom.SetParam("p1", _1);
		uIIntentCustom.SetParam("p3", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as XiYouRoundResultUITask;
	}

	public XiYouRoundResultUITask(string _1)
		: base(typeof(XiYouRoundResultUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XiYouRoundResultUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_saveButton", OnCardGroupSaveClick);
			m_mainCtrl.SetButtonClickListener("m_checkButton", OnCheckClick);
			m_mainCtrl.ActionOnFileClick = OnFileClick;
			m_mainCtrl.ActionOnSkillClick = OnSkillClick;
		}
		m_recordCtrl = m_uiCtrlArray[1] as XiYouChallengeRecorderUIController;
		if (m_recordCtrl != null)
		{
			m_recordCtrl.ActionOnCloseBtnClick = OnRecordBackClick;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray.Length >= 2 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnFileClick = null;
			m_mainCtrl.ActionOnSkillClick = null;
		}
		if (m_recordCtrl != null)
		{
			m_recordCtrl.ActionOnCloseBtnClick = null;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_recordInfos.IsNullOrEmpty();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true, m_success));
			m_recordCtrl.SetActiveSafely(_1: false);
			if (m_success && !flag)
			{
				m_recordCtrl.ShowInfos(m_recordInfos, _1: true);
			}
		}
		m_mainCtrl.UpdateView(m_success, flag, m_gameInfo);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_recordInfos = GameStaticVar.gamePlayer._0024LZD().ToList();
		m_success = _1.GetStructParam<bool>("p0");
		EventOnClose = _1.GetClassParam<Action>("p1");
		m_gameInfo = _1.GetClassParam<XiyouGameInfo>("p3");
		if (m_gameInfo == null)
		{
			m_gameInfo = GameStaticVar.gamePlayer._0024TUD();
		}
		_1.RemoveParam("p0");
		_1.RemoveParam("p1");
		_1.RemoveParam("p3");
		XiYouRogueUIUtil.PlayEventVoice((!m_success) ? 1 : 2);
	}

	private void Close()
	{
		if (m_recordCtrl.gameObject != null && m_recordCtrl.gameObject.activeSelf)
		{
			m_recordCtrl.ShowUI(false);
		}
		if (m_success)
		{
			XiYouRogueFinishGameNetTask xiYouRogueFinishGameNetTask = new XiYouRogueFinishGameNetTask();
			xiYouRogueFinishGameNetTask.EventOnStop += (Task task) =>
			{
				if (task is XiYouRogueFinishGameNetTask xiYouRogueFinishGameNetTask2)
				{
					if (xiYouRogueFinishGameNetTask2.IsNetworkError)
					{
						Debug.LogError("XiYouRogueFinishGameNetTask.IsNetworkError");
					}
					else if (xiYouRogueFinishGameNetTask2.Result == 0)
					{
						CloseAni();
					}
				}
			};
			xiYouRogueFinishGameNetTask.Start();
		}
		else
		{
			CloseAni();
		}
	}

	private void CloseAni()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(false, false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				if (EventOnClose != null)
				{
					Action action = EventOnClose;
					EventOnClose = null;
					action();
				}
				Stop();
			}
		});
	}

	private void OnCheckClick(UIControllerBase _1)
	{
		XiYouRogueGroupInfoUITask.StartUITask(null, m_gameInfo);
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		Close();
	}

	private void OnSkillClick()
	{
		if (m_gameInfo != null)
		{
			SouShenCardSpellTipUITask.StartRefinerUITask(m_gameInfo.CardGroupInfo._0024nLb(), _1: false);
		}
	}

	private void OnFileClick()
	{
		if (m_success)
		{
			m_mainCtrl.RefreshUIState(_1: true);
			m_recordCtrl.SetActiveSafely(_1: true);
			m_recordCtrl.ShowUI(true);
		}
	}

	private void OnRecordBackClick()
	{
		m_recordCtrl.ShowUI(false);
		m_mainCtrl.RefreshUIState(_1: false);
	}

	private void OnCardGroupSaveClick(UIControllerBase _1)
	{
		if (!m_success)
		{
			return;
		}
		int selectedRecordId = m_recordCtrl.SelectedRecordId;
		if (!GameStaticVar.gamePlayer._0024KZD(selectedRecordId, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		XiYouGameRecordSaveNetTask xiYouGameRecordSaveNetTask = new XiYouGameRecordSaveNetTask(selectedRecordId);
		xiYouGameRecordSaveNetTask.EventOnStop += (Task task) =>
		{
			if (task is XiYouGameRecordSaveNetTask { Result: 0 })
			{
				Close();
			}
		};
		xiYouGameRecordSaveNetTask.Start();
	}
}
