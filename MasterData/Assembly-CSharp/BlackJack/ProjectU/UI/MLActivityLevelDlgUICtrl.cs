using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MLActivityLevelDlgUICtrl : UIControllerBase
{
	public ConfigDataUnrealSeaSetting m_Setting;

	public ConfigDataUnrealSeaInfo m_Cfg;

	public ConfigDataUnrealSeaDialogSectionInfo m_DlgCfg;

	public MultiplexLinearActivityUICtrl m_MainCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Detail/InfoGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./Detail/InfoGroup/GetInButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnEnter;

	[AutoBind("./Detail/InfoGroup/GetInButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRedMark;

	[AutoBind("./Detail/InfoGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtContent;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnEnter.onClick.AddListener(OnStart);
		m_btnBack.onClick.AddListener(OnClose);
	}

	public void OnStart()
	{
		if (m_DlgCfg != null)
		{
			DialogUITask.StartDialogUITask(m_DlgCfg.DialogId, DialogCallType.Normal, OnDlgEnd);
		}
	}

	public void OnClose()
	{
		Hide();
	}

	public void OnDlgEnd(int _1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(m_Setting.ActivityID, m_DlgCfg.ID);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnGetRwdAck;
		unRealSeaDialogueFinishNetTask.Start();
	}

	public void OnGetRwdAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
		}
		else if (_1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1, _1: false, OnDlgActionFinish);
		}
		else
		{
			OnDlgActionFinish();
		}
	}

	public void OnDlgActionFinish()
	{
		m_MainCtrl.mUITask.MapTask.Refresh();
		m_MainCtrl.mUITask.MapTask.OnCurNodeFinish(m_Cfg);
		Hide();
	}

	public void Show(ConfigDataUnrealSeaInfo _1, ConfigDataUnrealSeaSetting _1)
	{
		m_uiState.SetToUIStateExtra("Show");
		m_Cfg = _1;
		m_Setting = _1;
		m_DlgCfg = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(m_Cfg.DialogSectionId);
		m_txtTitle.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		m_txtContent.text = ConfigDataUtils._0024kGb(_1.ScenarioStrKey);
		m_goRedMark.SetActiveSafely(!PlayerContext.GamePlayer._0024xTD(m_Cfg.ID));
	}

	public void Hide()
	{
		m_uiState.SetToUIStateExtra("Close");
	}
}
