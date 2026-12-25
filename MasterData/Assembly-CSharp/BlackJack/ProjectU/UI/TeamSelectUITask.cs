using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TeamSelectUITask : UITask
{
	private class TeamCache
	{
		public UnchartedGroupInfo groupInfo;

		public UnchartedGroupItemInfo groupItemInfo;

		public float timeLeft;

		public List<ISectionTeam> teamList = new List<ISectionTeam>();

		public void ResetTime()
		{
			timeLeft = 1f;
		}
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TeamSelectUILayer",
			m_layerResPath = ConstDefine.m_teamUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TeamSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TeamSelectUIController"),
			m_ctrlName = "TeamSelectUIController"
		}
	};

	private TeamSelectUIController m_mainCtrl;

	private Action m_actionOnOpenEnd;

	private List<TeamSelectTeamContext> m_contextList = new List<TeamSelectTeamContext>();

	private List<TeamCache> m_teamCacheList = new List<TeamCache>();

	private UnchartedGroupInfo m_selectedGroupInfo;

	private UnchartedGroupItemInfo m_selectedGroupItemInfo;

	private int m_msgBoxId;

	private bool m_canReturn;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TeamSelectUITask StartTask(UIIntent p1, UnchartedGroupInfo p2 = null, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(TeamSelectUITask).Name);
		uIIntentReturnable.SetParam("groupInfo", p2);
		uIIntentReturnable.SetParam("actionOnOpenEnd", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is TeamSelectUITask result))
		{
			Debug.LogError("start TeamSelectUITask error! ");
			return null;
		}
		return result;
	}

	public TeamSelectUITask(string p1)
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
		m_selectedGroupInfo = p1.GetClassParam<UnchartedGroupInfo>("groupInfo");
		m_actionOnOpenEnd = p1.GetClassParam<Action>("actionOnOpenEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TeamSelectUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnReturnBtnClicked = OnReturnBtnClicked;
			m_mainCtrl.actionOnCreateTeamBtnClicked = OnCreateTeamBtnClicked;
			m_mainCtrl.actionOnTeamJoinBtnClicked = OnTeamJoinBtnClicked;
			m_mainCtrl.actionOnRefreshListBtnClicked = OnRefreshListBtnClicked;
			m_mainCtrl.actionOnAutoBtnClicked = OnAutoBtnClicked;
			m_mainCtrl.actionOnSelectedItemChanged = OnSelectedItemChanged;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnReturnBtnClicked = null;
			m_mainCtrl.actionOnCreateTeamBtnClicked = null;
			m_mainCtrl.actionOnTeamJoinBtnClicked = null;
			m_mainCtrl.actionOnRefreshListBtnClicked = null;
			m_mainCtrl.actionOnAutoBtnClicked = null;
			m_mainCtrl.actionOnSelectedItemChanged = null;
		}
		UnregisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void RegisterListener()
	{
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerAutoMatchTeamSuccessNtf += OnPlayerAutoMatchTeamSuccess;
		}
		Singleton<EventManager>.Instance._0024wob(EventID.TeamSelect_AutoMatchCanceled, OnAutoMatchCanceled);
	}

	private void UnregisterListener()
	{
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerAutoMatchTeamSuccessNtf -= OnPlayerAutoMatchTeamSuccess;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.TeamSelect_AutoMatchCanceled, OnAutoMatchCanceled);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.SetAutoBtnState(TeamSelectAutoButtonUIController.EState.Normal);
			UnchartedUIUtility.isAutoMatching = false;
			m_mainCtrl.PlayShowAnim();
			m_mainCtrl.UpdateView(m_selectedGroupInfo);
			m_canReturn = true;
			if (m_actionOnOpenEnd != null)
			{
				m_actionOnOpenEnd();
				m_actionOnOpenEnd = null;
			}
		}
		else
		{
			m_mainCtrl.UpdateView(m_contextList);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		foreach (TeamCache teamCache in m_teamCacheList)
		{
			if (teamCache.timeLeft >= 0f)
			{
				teamCache.timeLeft -= Time.deltaTime;
			}
		}
	}

	private void OnPlayerAutoMatchTeamSuccess(ISectionTeam p1)
	{
		UnchartedUIUtility.CloseAutoMatchCancelMessageBox();
		TeamReadyUITask.StartTask(m_currIntent, p1);
	}

	private void OnReturnBtnClicked()
	{
		if (!m_canReturn)
		{
			return;
		}
		m_canReturn = false;
		UnchartedUIUtility.CheckAutoMatchAndCancel(() =>
		{
			m_mainCtrl.PlayCloseAnim(() =>
			{
				UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
				Type typeFromHandle = typeof(OldRegionTeamUITask);
				if (uIIntentReturnable != null && uIIntentReturnable.PrevTaskIntent != null && UIUtility.FindUITaskWithType(typeFromHandle) == null && uIIntentReturnable.PrevTaskIntent.TargetTaskName == typeFromHandle.Name)
				{
					CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
					{
						ReturnPrevUITask((bool p1) =>
						{
							Pause();
							CommonUITask.Instance.HideFadeOutLoadingFadeIn();
						});
					});
				}
				else
				{
					Pause();
					ReturnPrevUITask();
				}
			});
		}, () =>
		{
			m_canReturn = true;
		});
	}

	private void OnCreateTeamBtnClicked()
	{
		UnchartedUIUtility.CheckAutoMatchAndCancel(() =>
		{
			TeamModifyUITask.StartTask(m_selectedGroupInfo, m_selectedGroupItemInfo, OnModifyEnd);
		});
	}

	private void OnTeamJoinBtnClicked(TeamSelectTeamContext p1)
	{
		TeamJoinNetTask netTask = new TeamJoinNetTask(p1.id, p1.groupItemInfo.funcType, p1.groupItemInfo.id);
		netTask.Start(() =>
		{
			if (netTask.Result == 0 || netTask.Result == 6002)
			{
				ISectionTeam sectionTeam = GameStaticVar.gamePlayer._0024lDD();
				if (sectionTeam != null)
				{
					TeamReadyUITask.StartTask(m_currIntent, sectionTeam);
				}
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask.Result);
			}
		});
	}

	private void OnRefreshListBtnClicked()
	{
		UpdateSelectedList();
	}

	private void OnAutoBtnClicked(TeamSelectAutoButtonUIController.EState p1, UnchartedGroupInfo p2, UnchartedGroupItemInfo p3)
	{
		switch (p1)
		{
		case TeamSelectAutoButtonUIController.EState.Normal:
		{
			if (p2 == null || p3 == null)
			{
				break;
			}
			m_mainCtrl.SetAutoBtnState(TeamSelectAutoButtonUIController.EState.Disable);
			TeamAutoMatchNetTask netTask = new TeamAutoMatchNetTask(p3.funcType, p3.id);
			netTask.Start(() =>
			{
				if (netTask.Result == 0)
				{
					UnchartedUIUtility.isAutoMatching = true;
					m_mainCtrl.SetAutoBtnState(TeamSelectAutoButtonUIController.EState.Cancel);
					m_mainCtrl.SetSearchState(p1: true);
				}
				else
				{
					m_mainCtrl.SetAutoBtnState(TeamSelectAutoButtonUIController.EState.Normal);
					m_mainCtrl.SetSearchState(p1: false);
					CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask.Result);
				}
			});
			break;
		}
		case TeamSelectAutoButtonUIController.EState.Cancel:
			new TeamAutoMatchCancelNetTask().Start(OnAutoMatchCanceled);
			break;
		}
	}

	private void OnAutoMatchCanceled()
	{
		UnchartedUIUtility.isAutoMatching = false;
		m_mainCtrl.SetAutoBtnState(TeamSelectAutoButtonUIController.EState.Normal);
		m_mainCtrl.SetSearchState(p1: false);
	}

	private void OnSelectedItemChanged(UnchartedGroupInfo p1, UnchartedGroupItemInfo p2)
	{
		m_selectedGroupInfo = p1;
		m_selectedGroupItemInfo = p2;
		UpdateSelectedList();
	}

	private void UpdateSelectedList()
	{
		TeamCache cache = GetTeamCache(m_selectedGroupInfo, m_selectedGroupItemInfo);
		if (cache.timeLeft < 0f)
		{
			int p = ((m_selectedGroupInfo != null) ? m_selectedGroupInfo.id : 0);
			int p2 = ((m_selectedGroupItemInfo != null) ? m_selectedGroupItemInfo.id : 0);
			GameFunctionType p3 = ((m_selectedGroupInfo != null) ? m_selectedGroupInfo.funcType : GameFunctionType.GameFunctionType_None);
			TeamViewNetTask netTask = new TeamViewNetTask(p3, p, p2);
			netTask.Start(() =>
			{
				cache.teamList.Clear();
				cache.teamList.AddRange(netTask.teamList);
				CollectTeamList(netTask.teamList);
				cache.ResetTime();
				StartUpdatePipeLine();
			});
		}
		else
		{
			CollectTeamList(cache.teamList);
			StartUpdatePipeLine();
		}
	}

	private TeamCache GetTeamCache(UnchartedGroupInfo p1, UnchartedGroupItemInfo p2)
	{
		foreach (TeamCache teamCache2 in m_teamCacheList)
		{
			if (teamCache2.groupInfo == p1 && teamCache2.groupItemInfo == p2)
			{
				return teamCache2;
			}
		}
		TeamCache teamCache = new TeamCache();
		teamCache.groupInfo = p1;
		teamCache.groupItemInfo = p2;
		teamCache.timeLeft = -1f;
		m_teamCacheList.Add(teamCache);
		return teamCache;
	}

	private void OnModifyEnd(TeamModifyContext p1)
	{
		TeamSetting teamSetting = new TeamSetting();
		teamSetting.JoinMinLevel = p1.minLevel;
		teamSetting.JoinMaxLevel = p1.maxLevel;
		teamSetting.Authority = p1.teamAuthority;
		TeamCreateNetTask netTask = new TeamCreateNetTask(p1.groupInfo.funcType, p1.groupItemInfo.id, teamSetting);
		netTask.Start(() =>
		{
			if (netTask.Result == 0 || netTask.Result == 6002)
			{
				ISectionTeam sectionTeam = GameStaticVar.gamePlayer._0024lDD();
				if (sectionTeam != null)
				{
					TeamReadyUITask.StartTask(m_currIntent, sectionTeam);
				}
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask.Result);
			}
		});
	}

	private void CollectTeamList(List<ISectionTeam> p1)
	{
		m_contextList.Clear();
		for (int i = 0; i < p1.Count; i++)
		{
			ISectionTeam sectionTeam = p1.get_Item(i);
			UnchartedGroupItemInfo groupItem = Singleton<UnchartedManager>.Instance.GetGroupItem(sectionTeam.FunctionType, sectionTeam.SectionId);
			if (groupItem != null)
			{
				TeamSelectTeamContext item = new TeamSelectTeamContext
				{
					id = sectionTeam.InstanceId,
					groupItemInfo = groupItem,
					minLevel = sectionTeam.Setting.JoinMinLevel,
					maxLevel = sectionTeam.Setting.JoinMaxLevel,
					players = new TeamPlayerContext[3]
				};
				for (int j = 0; j < 3; j++)
				{
					item.players[j].isEmpty = true;
				}
				IEnumerator<ISectionTeamMember> enumerator = sectionTeam._0024Djd().GetEnumerator();
				while (enumerator.MoveNext())
				{
					ISectionTeamMember current = enumerator.Current;
					TeamPlayerContext teamPlayerContext = default;
					teamPlayerContext.Adapt(sectionTeam, current);
					item.players[current.Position] = teamPlayerContext;
				}
				enumerator.Dispose();
				m_contextList.Add(item);
			}
		}
	}
}
