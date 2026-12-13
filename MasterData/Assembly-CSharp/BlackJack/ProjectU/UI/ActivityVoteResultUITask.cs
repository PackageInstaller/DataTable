using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ActivityVoteResultUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ActivityVoteResultUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab01_ABS/VotingResultTipUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ActivityVoteResultUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ActivityVoteResultUICtrl"),
			m_ctrlName = "ActivityVoteResultUICtrl"
		}
	};

	private ActivityVoteResultUICtrl m_mainCtrl;

	private int m_voteId;

	private List<KeyValuePair<int, int>> m_voteInfo;

	private DateTime m_curGetDateTime = DateTime.MinValue;

	private const string m_idKey = "0";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ActivityVoteResultUITask StartTask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("ActivityVoteResultUITask");
		uIIntentCustom.SetParam("0", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as ActivityVoteResultUITask;
	}

	public ActivityVoteResultUITask(string _1)
		: base("ActivityVoteResultUITask")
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
		m_mainCtrl = m_uiCtrlArray[0] as ActivityVoteResultUICtrl;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseClick);
		m_mainCtrl.SetButtonClickListener("m_closeBgButton", OnCloseClick);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if ((GameStaticVar.gamePlayer._0024NTd() - m_curGetDateTime).TotalMinutes > 5.0)
		{
			new ActivityVoteResultNetTask(m_voteId).Send(GetVoteResultEnd);
			m_mainCtrl.SetActiveSafely(_1: false);
		}
		else
		{
			UpdateViewImp(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		}
	}

	private void GetVoteResultEnd(ActivityVoteResultNetTask _1)
	{
		DateTime curGetDateTime = GameStaticVar.gamePlayer._0024NTd();
		m_voteInfo = _1.VoteInfo;
		m_curGetDateTime = curGetDateTime;
		m_mainCtrl.SetActiveSafely(_1: true);
		UpdateViewImp(_1: true);
	}

	private void UpdateViewImp(bool _1)
	{
		if (_1)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_voteId, m_voteInfo);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_voteId = _1.GetStructParam<int>("0");
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
