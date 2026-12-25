using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TeamInviteListUITask : UITask
{
	private class InviteCache
	{
		public ETeamInviteType type;

		public float timeLeft;

		public List<UserSummary> list = new List<UserSummary>();

		public void ResetTime()
		{
			timeLeft = 1f;
		}
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TeamInviteListUILayer",
			m_layerResPath = ConstDefine.m_teamInviteListUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TeamInviteListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TeamInviteListUIController"),
			m_ctrlName = "TeamInviteListUIController"
		}
	};

	private TeamInviteListUIController m_mainCtrl;

	private List<InviteCache> m_cacheList = new List<InviteCache>();

	private List<TeamFriendContext> m_contextList = new List<TeamFriendContext>();

	private ETeamInviteType m_curInviteType;

	private List<string> m_invitedList = new List<string>();

	private bool m_needReset;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TeamInviteListUITask StartTask(bool p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TeamInviteListUITask).Name);
		uIIntentCustom.SetParam("needReset", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is TeamInviteListUITask result))
		{
			Debug.LogError("start TeamInviteListUITask error! ");
			return null;
		}
		return result;
	}

	public TeamInviteListUITask(string p1)
		: base(p1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_needReset = p1.GetStructParam<bool>("needReset");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TeamInviteListUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseEnd = OnCloseEnd;
			m_mainCtrl.actionOnInviteBtnClicked = OnInviteBtnClicked;
			m_mainCtrl.actionOnTabItemChanged = OnTabItemChanged;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseEnd = null;
			m_mainCtrl.actionOnInviteBtnClicked = null;
			m_mainCtrl.actionOnTabItemChanged = null;
		}
		UnregisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	private void RegisterListener()
	{
		(PlayerContextBase.GetInstance() as ProjectUPlayerContext).EventOnTeamInvitationRefusedNtf += OnTeamInvitationRefused;
	}

	private void UnregisterListener()
	{
		(PlayerContextBase.GetInstance() as ProjectUPlayerContext).EventOnTeamInvitationRefusedNtf -= OnTeamInvitationRefused;
	}

	protected override void UpdateView()
	{
		if (m_needReset)
		{
			m_needReset = false;
			m_invitedList.Clear();
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_cacheList.Clear();
			m_contextList.Clear();
			m_invitedList.Clear();
			m_mainCtrl.PlayShowAnim();
			m_mainCtrl.UpdateView();
		}
		else
		{
			m_mainCtrl.UpdateView(m_contextList, m_invitedList);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		foreach (InviteCache cache in m_cacheList)
		{
			if (cache.timeLeft >= 0f)
			{
				cache.timeLeft -= Time.deltaTime;
			}
		}
	}

	private void OnCloseEnd()
	{
		Pause();
	}

	private void OnInviteBtnClicked(TeamInviteListItemUIController p1)
	{
		List<string> list = new List<string>();
		list.Add(p1.context.playerId);
		new TeamInviteNetTask(list).Start(() =>
		{
			string playerId = p1.context.playerId;
			if (!m_invitedList.Contains(playerId))
			{
				m_invitedList.Add(playerId);
			}
			p1.SetIncitedState(p1: true);
		});
	}

	private void OnTabItemChanged(ETeamInviteType p1)
	{
		m_curInviteType = p1;
		InviteCache cache = GetInviteCache(p1);
		if (cache.timeLeft < 0f)
		{
			switch (p1)
			{
			case ETeamInviteType.Friend:
			{
				GetFriendSocialRelationNetTask netTask2 = new GetFriendSocialRelationNetTask(FriendSocialRelationFlag.Friend);
				netTask2.EventOnStop += (Task task) =>
				{
					if (netTask2.Result == 0)
					{
						List<UserSummary> collection = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024bXd();
						cache.list.Clear();
						cache.ResetTime();
						cache.list.AddRange(collection);
						CollectFrinedList(cache.list);
						StartUpdatePipeLine();
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(netTask2.Result);
					}
				};
				netTask2.Start();
				break;
			}
			case ETeamInviteType.Guild:
			{
				GuildGetGuildInfoNetTask netTask = new GuildGetGuildInfoNetTask(GuildDataSectionId.MembersDS);
				netTask.EventOnStop += (Task task) =>
				{
					if (netTask.Result == 0)
					{
						IGuild guild = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024oyd();
						cache.list.Clear();
						cache.ResetTime();
						if (guild != null)
						{
							foreach (GuildMemberInfo item in guild._0024WcC())
							{
								cache.list.Add(item.Summary);
							}
						}
						CollectFrinedList(cache.list);
						StartUpdatePipeLine();
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
					}
				};
				netTask.Start();
				break;
			}
			}
		}
		else
		{
			CollectFrinedList(cache.list);
			StartUpdatePipeLine();
		}
	}

	private void OnTeamInvitationRefused(int p1, string p2)
	{
		m_invitedList.Remove(p2);
		m_mainCtrl.UpdateView(m_contextList, m_invitedList);
	}

	private void CollectFrinedList(List<UserSummary> p1)
	{
		m_contextList.Clear();
		if (p1 == null)
		{
			return;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			UserSummary userSummary = p1.get_Item(i);
			if (!(userSummary.UserId == GameStaticVar.gamePlayer._0024qkD()))
			{
				TeamFriendContext item = new TeamFriendContext
				{
					playerId = userSummary.UserId,
					inviteType = ETeamInviteType.Friend,
					playerName = userSummary.Name,
					level = userSummary.Level,
					headIconId = userSummary.HeadIcon,
					isOnLine = userSummary.Online,
					logoutTime = userSummary.LogoutTime,
					seasonId = userSummary._0024zIb(),
					rank = userSummary.PeakArenaPlayOffRank,
					isHeadFrameSet = userSummary._0024ZIb(PeakArenaFlag.HeadIcon)
				};
				m_contextList.Add(item);
			}
		}
		m_contextList.Sort(OnContextSort);
	}

	private InviteCache GetInviteCache(ETeamInviteType p1)
	{
		foreach (InviteCache cache in m_cacheList)
		{
			if (cache.type == p1)
			{
				return cache;
			}
		}
		InviteCache inviteCache = new InviteCache();
		inviteCache.type = p1;
		inviteCache.timeLeft = -1f;
		m_cacheList.Add(inviteCache);
		return inviteCache;
	}

	private int OnContextSort(TeamFriendContext p1, TeamFriendContext p2)
	{
		int num = p2.isOnLine.CompareTo(p1.isOnLine);
		if (num == 0)
		{
			num = p1.playerId.CompareTo(p2.playerId);
		}
		return num;
	}
}
