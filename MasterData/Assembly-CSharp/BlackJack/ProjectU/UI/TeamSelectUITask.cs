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

	public static TeamSelectUITask StartTask(UIIntent _1, UnchartedGroupInfo _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TeamSelectUITask).Name);
		uIIntentReturnable.SetParam("groupInfo", _1);
		uIIntentReturnable.SetParam("actionOnOpenEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is TeamSelectUITask result))
		{
			Debug.LogError("start TeamSelectUITask error! ");
			return null;
		}
		return result;
	}

	public TeamSelectUITask(string _1)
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
		m_selectedGroupInfo = _1.GetClassParam<UnchartedGroupInfo>("groupInfo");
		m_actionOnOpenEnd = _1.GetClassParam<Action>("actionOnOpenEnd");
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
		Singleton<EventManager>.Instance._0024MNb(EventID.TeamSelect_AutoMatchCanceled, OnAutoMatchCanceled);
	}

	private void UnregisterListener()
	{
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerAutoMatchTeamSuccessNtf -= OnPlayerAutoMatchTeamSuccess;
		}
		Singleton<EventManager>.Instance._0024pNb(EventID.TeamSelect_AutoMatchCanceled, OnAutoMatchCanceled);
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

	private void OnPlayerAutoMatchTeamSuccess(ISectionTeam _1)
	{
		UnchartedUIUtility.CloseAutoMatchCancelMessageBox();
		TeamReadyUITask.StartTask(m_currIntent, _1);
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
						ReturnPrevUITask((Action<bool>)delegate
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

	private void OnTeamJoinBtnClicked(TeamSelectTeamContext _1)
	{
		TeamJoinNetTask netTask = new TeamJoinNetTask(_1.id, _1.groupItemInfo.funcType, _1.groupItemInfo.id);
		netTask.Start(() =>
		{
			if (netTask.Result == 0 || netTask.Result == 6002)
			{
				ISectionTeam sectionTeam = GameStaticVar.gamePlayer._0024zXd();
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

	private void OnAutoBtnClicked(TeamSelectAutoButtonUIController.EState _1, UnchartedGroupInfo _1, UnchartedGroupItemInfo _1)
	{
		switch (_1)
		{
		case TeamSelectAutoButtonUIController.EState.Normal:
		{
			if (_1 == null || _1 == null)
			{
				break;
			}
			m_mainCtrl.SetAutoBtnState(TeamSelectAutoButtonUIController.EState.Disable);
			TeamAutoMatchNetTask netTask = new TeamAutoMatchNetTask(_1.funcType, _1.id);
			netTask.Start(() =>
			{
				if (netTask.Result == 0)
				{
					UnchartedUIUtility.isAutoMatching = true;
					m_mainCtrl.SetAutoBtnState(TeamSelectAutoButtonUIController.EState.Cancel);
					m_mainCtrl.SetSearchState(_1: true);
				}
				else
				{
					m_mainCtrl.SetAutoBtnState(TeamSelectAutoButtonUIController.EState.Normal);
					m_mainCtrl.SetSearchState(_1: false);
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
		m_mainCtrl.SetSearchState(_1: false);
	}

	private void OnSelectedItemChanged(UnchartedGroupInfo _1, UnchartedGroupItemInfo _1)
	{
		m_selectedGroupInfo = _1;
		m_selectedGroupItemInfo = _1;
		UpdateSelectedList();
	}

	private void UpdateSelectedList()
	{
		TeamCache cache = GetTeamCache(m_selectedGroupInfo, m_selectedGroupItemInfo);
		if (cache.timeLeft < 0f)
		{
			int num = ((m_selectedGroupInfo != null) ? m_selectedGroupInfo.id : 0);
			int num2 = ((m_selectedGroupItemInfo != null) ? m_selectedGroupItemInfo.id : 0);
			GameFunctionType gameFunctionType = ((m_selectedGroupInfo != null) ? m_selectedGroupInfo.funcType : GameFunctionType.GameFunctionType_None);
			TeamViewNetTask netTask = new TeamViewNetTask(gameFunctionType, num, num2);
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

	private TeamCache GetTeamCache(UnchartedGroupInfo _1, UnchartedGroupItemInfo _1)
	{
		foreach (TeamCache teamCache2 in m_teamCacheList)
		{
			if (teamCache2.groupInfo == _1 && teamCache2.groupItemInfo == _1)
			{
				return teamCache2;
			}
		}
		TeamCache teamCache = new TeamCache();
		teamCache.groupInfo = _1;
		teamCache.groupItemInfo = _1;
		teamCache.timeLeft = -1f;
		m_teamCacheList.Add(teamCache);
		return teamCache;
	}

	private void OnModifyEnd(TeamModifyContext _1)
	{
		TeamSetting teamSetting = new TeamSetting();
		teamSetting.JoinMinLevel = _1.minLevel;
		teamSetting.JoinMaxLevel = _1.maxLevel;
		teamSetting.Authority = _1.teamAuthority;
		TeamCreateNetTask netTask = new TeamCreateNetTask(_1.groupInfo.funcType, _1.groupItemInfo.id, teamSetting);
		netTask.Start(() =>
		{
			if (netTask.Result == 0 || netTask.Result == 6002)
			{
				ISectionTeam sectionTeam = GameStaticVar.gamePlayer._0024zXd();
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

	private void CollectTeamList(List<ISectionTeam> _1)
	{
		m_contextList.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			ISectionTeam sectionTeam = _1.get_Item(i);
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
				IEnumerator<ISectionTeamMember> enumerator = sectionTeam._0024Zdd().GetEnumerator();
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
