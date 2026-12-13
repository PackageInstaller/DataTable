using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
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

	public static TeamInviteListUITask StartTask(bool _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TeamInviteListUITask).Name);
		uIIntentCustom.SetParam("needReset", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is TeamInviteListUITask result))
		{
			Debug.LogError("start TeamInviteListUITask error! ");
			return null;
		}
		return result;
	}

	public TeamInviteListUITask(string _1)
		: base(_1)
	{
		RegisterListener();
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

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_needReset = _1.GetStructParam<bool>("needReset");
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

	private void OnInviteBtnClicked(TeamInviteListItemUIController _1)
	{
		List<string> list = new List<string>();
		list.Add(_1.context.playerId);
		new TeamInviteNetTask(list).Start(() =>
		{
			string playerId = _1.context.playerId;
			if (!m_invitedList.Contains(playerId))
			{
				m_invitedList.Add(playerId);
			}
			_1.SetIncitedState(_1: true);
		});
	}

	private void OnTabItemChanged(ETeamInviteType _1)
	{
		m_curInviteType = _1;
		InviteCache cache = GetInviteCache(_1);
		if (cache.timeLeft < 0f)
		{
			switch (_1)
			{
			case ETeamInviteType.Friend:
			{
				GetFriendSocialRelationNetTask netTask2 = new GetFriendSocialRelationNetTask(FriendSocialRelationFlag.Friend);
				netTask2.EventOnStop += delegate
				{
					if (netTask2.Result == 0)
					{
						List<UserSummary> collection = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024zwd();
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
				netTask.EventOnStop += delegate
				{
					if (netTask.Result == 0)
					{
						IGuild guild = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024mxd();
						cache.list.Clear();
						cache.ResetTime();
						if (guild != null)
						{
							foreach (GuildMemberInfo item in guild._0024BBC())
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

	private void OnTeamInvitationRefused(int _1, string _1)
	{
		m_invitedList.Remove(_1);
		m_mainCtrl.UpdateView(m_contextList, m_invitedList);
	}

	private void CollectFrinedList(List<UserSummary> _1)
	{
		m_contextList.Clear();
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			UserSummary userSummary = _1.get_Item(i);
			if (!(userSummary.UserId == GameStaticVar.gamePlayer._0024ojD()))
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
					seasonId = userSummary._0024tib(),
					rank = userSummary.PeakArenaPlayOffRank,
					isHeadFrameSet = userSummary._0024Tib(PeakArenaFlag.HeadIcon)
				};
				m_contextList.Add(item);
			}
		}
		m_contextList.Sort(OnContextSort);
	}

	private InviteCache GetInviteCache(ETeamInviteType _1)
	{
		foreach (InviteCache cache in m_cacheList)
		{
			if (cache.type == _1)
			{
				return cache;
			}
		}
		InviteCache inviteCache = new InviteCache();
		inviteCache.type = _1;
		inviteCache.timeLeft = -1f;
		m_cacheList.Add(inviteCache);
		return inviteCache;
	}

	private int OnContextSort(TeamFriendContext _1, TeamFriendContext _1)
	{
		int num = _1.isOnLine.CompareTo(_1.isOnLine);
		if (num == 0)
		{
			num = _1.playerId.CompareTo(_1.playerId);
		}
		return num;
	}
}
