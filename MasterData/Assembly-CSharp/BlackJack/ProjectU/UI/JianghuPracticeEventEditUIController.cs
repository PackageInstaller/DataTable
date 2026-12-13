using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventEditUIController : UIControllerBase
{
	private JianghuPanelTitleCtrl m_panelTitleCtrl;

	private JianghuPracticeEditLeftPanelCtrl m_leftPanelCtrl;

	private JianghuPracticeEditRightPanelCtrl m_rightPanelCtrl;

	private JianghuPracticeEditStarButtonCtrl m_starButtonCtrl;

	private JianghuPracticeDataModel m_model;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./RightPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rightPanelGroup;

	[AutoBind("./StarPowerButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_starPowerButton;

	[AutoBind("./LeftPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftPanelGroup;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	[AutoBind("./StarPowerButton/PropPanel/BlackBGButton1", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_blackBGButton;

	[AutoBind("./PanelTitleDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_panelTitleDummy;

	public event Action EventOnReturn;

	public event Action<List<JianghuEventParamInfo>> EventOnSaveEditedResult;

	public event Action EventOnStarButtonClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JiangHuPanelTitleUIPrefab.prefab"), m_panelTitleDummy.transform);
		gameObject.transform.localPosition = Vector2.zero;
		gameObject.transform.localScale = Vector3.one;
		m_panelTitleCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPanelTitleCtrl>(gameObject);
		m_leftPanelCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEditLeftPanelCtrl>(m_leftPanelGroup);
		m_rightPanelCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEditRightPanelCtrl>(m_rightPanelGroup.gameObject);
		m_starButtonCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEditStarButtonCtrl>(m_starPowerButton.gameObject);
		m_rightPanelCtrl.EventOnSaveAllEditing += OnSaveAllEditing;
		m_rightPanelCtrl.EventOnSaveOneEventEdit += OnSaveEditOneEvent;
		m_backButton.onClick.AddListener(() =>
		{
			if (EventOnReturn != null)
			{
				EventOnReturn();
			}
		});
		m_blackBGButton.onClick.AddListener(() =>
		{
			m_starButtonCtrl.ResetPanelState();
		});
	}

	private void OnSaveEditOneEvent(int _1, List<int> _1, List<int> _1)
	{
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(_1);
		bool flag = m_model.CanEventComplete(_1, _1, out var _2);
		m_model.CanEventComplete(_1, _1, out _2);
		if (m_model.CanEventComplete(_1, _1, out _2))
		{
			if (!m_model.CanEventComplete(_1, _1, out _2))
			{
				JiangHuEventRsltPopUpUITask.StartUITask(_1: false, configDataCliqueChallengeEventInfo.CliqueEventType);
			}
		}
		else if (m_model.CanEventComplete(_1, _1, out _2))
		{
			JiangHuEventRsltPopUpUITask.StartUITask(_1: true, configDataCliqueChallengeEventInfo.CliqueEventType);
		}
		m_rightPanelCtrl.RefreshSingleEvent(_1, _1, flag);
	}

	private void OnSaveAllEditing(List<JianghuEventParamInfo> _1)
	{
		if (EventOnSaveEditedResult != null)
		{
			EventOnSaveEditedResult(_1);
		}
	}

	public UIProcess CreateUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public int GetCurSelectedEventId()
	{
		return m_rightPanelCtrl.GetCurSelectedEventId();
	}

	public void UpdateView(JianghuPracticeDataModel _1, CliqueChallengeCliqueType _1)
	{
		m_model = _1;
		m_leftPanelCtrl.UpdateDefaultView(_1);
		m_rightPanelCtrl.RefreshView(_1.ProvideAllCopiedEventsByCliqueType(_1), _1, _1);
		m_starButtonCtrl.InitView(_1, _1);
		m_panelTitleCtrl.SetState(_1);
	}

	public void UnRegisterEvent()
	{
		m_leftPanelCtrl.UnRegisterListener();
	}
}
