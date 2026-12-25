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

public sealed class UnRealSeaDlgUICtrl : UIControllerBase
{
	public UnRealSeaUIController rootCtrl;

	public ConfigDataUnrealSeaInfo m_Cfg;

	public ConfigDataUnrealSeaDialogSectionInfo m_DlgCfg;

	[AutoBind("./GetInButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnStart;

	[AutoBind("./GetInButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRedMark;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void Show(ConfigDataUnrealSeaInfo p1)
	{
		gameObject.SetActiveSafely(p2: true);
		m_Cfg = p1;
		m_DlgCfg = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(m_Cfg.DialogSectionId);
		m_txtDesc.text = ConfigDataUtils._0024Shb(p1.ScenarioStrKey);
		m_goRedMark.SetActiveSafely(!PlayerContext.GamePlayer._0024Qae(m_Cfg.ID));
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(p2: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnStart.onClick.AddListener(OnStart);
	}

	public void OnStart()
	{
		if (m_DlgCfg != null)
		{
			DialogUITask.StartDialogUITask(m_DlgCfg.DialogId, DialogCallType.Normal, OnDlgEnd);
		}
	}

	public void OnDlgEnd(int p1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(rootCtrl.m_belongtask.m_Cfg.ActivityID, m_DlgCfg.ID);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnGetRwdAck;
		unRealSeaDialogueFinishNetTask.Start();
	}

	public void OnGetRwdAck(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = null;
		if (rootCtrl.m_belongtask.m_Cfg.EndID == m_Cfg.ID && rootCtrl.m_belongtask.m_Cfg.VideoEnd > 0)
		{
			configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(rootCtrl.m_belongtask.m_Cfg.VideoEnd);
		}
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (p3.Count > 0)
				{
					ShowRewardUITask.StartUITask(p3);
				}
			});
		}
		else if (p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3);
		}
		rootCtrl.Refresh();
	}

	public void OnDlgEnd()
	{
	}
}
