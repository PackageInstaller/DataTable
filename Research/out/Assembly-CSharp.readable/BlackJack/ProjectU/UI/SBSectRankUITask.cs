using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectRankUITask(string p1) : UITask(typeof(SBSectRankUITask).Name)
{
	private List<SBSectRankListUserSummaryInfo> m_rankList;

	private int m_curRank;

	private float m_lastUpdateTime;

	private SBSectRankUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SVBRankPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectRankUIController"),
			m_ctrlName = "SBSectRankUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(SBSectRankUITask).Name);
		UIManager.Instance.StartUITaskWithPrepare(p3, (bool flag) =>
		{
			if (!flag && p2 != null)
			{
				p2(obj: false);
			}
		}, p3: true, p2);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SBSectRankUIController;
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackButtonClick);
			m_mainCtrl.EventOnPlayerItemClick = OnEventOnPlayerItemClickCb;
		}
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		SBSectRankListReqTask sBSectRankListReqTask = new SBSectRankListReqTask();
		sBSectRankListReqTask.EventOnStop += (Task task) =>
		{
			SBSectRankListReqTask sBSectRankListReqTask2 = task as SBSectRankListReqTask;
			if (sBSectRankListReqTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(sBSectRankListReqTask2.Result);
			}
			if (sBSectRankListReqTask2.Result == 0)
			{
				m_curRank = sBSectRankListReqTask2.CurRank;
				m_rankList = sBSectRankListReqTask2.Users;
			}
			if (p2 != null)
			{
				p2(sBSectRankListReqTask2.Result == 0);
			}
		};
		sBSectRankListReqTask.Start();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.UpdatePanelInfo(flag, m_curRank, m_rankList);
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected void OnEventOnPlayerItemClickCb(int p1)
	{
		UserSummary userSummary = ((m_rankList.Count > p1) ? m_rankList.get_Item(p1).UserSummary : null);
		if (userSummary == null)
		{
			Debug.LogWarning($"PlayerClick userSummary Error index={p1}");
		}
		else
		{
			OnEventOnShowPlayerSummary(userSummary);
		}
	}

	protected void OnEventOnShowPlayerSummary(UserSummary p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && p1 != null && !(p1.UserId == projectUPlayerContext.GamePlayer._0024qkD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(p1, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask p1)
	{
		if (p1 != null)
		{
			p1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			p1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask p1, UserSummary p2)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, p2.UserId);
	}

	private List<RankingListPlayerInfo> TestUIListData()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		string p = RankingListHelper._0024Elb(RankingListType.RankingListType_AllChar);
		return ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024NaD(p) : null)?.PlayerList;
	}
}
