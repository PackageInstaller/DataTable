#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelRecruitTeam : ModelBase
{
	private List<int> _canFilterModeList;

	private List<string> canFilterModeNameList;

	private RecruitTeamDataIdComparer NormalComparer;

	private const int RequestMaxCount = 10;

	private const int RefreshInterval = 4;

	private long nextRefreshRecommendTeamColdDate;

	private long nextRefreshOpenTeamColdDate;

	private long nextFastJoinColdData;

	private uint nextRefreshTime;

	private uint playerRefreshCD;

	private Dictionary<ulong, RecruitTeamData> allRecruitList = new Dictionary<ulong, RecruitTeamData>();

	protected override void Ctor()
	{
		_canFilterModeList = new List<int>();
		foreach (GameModeLobby data in PbConfigManager.GetTables().TbGameModeLobby.DataList)
		{
			if (data.TeamListShow)
			{
				_canFilterModeList.Add(data.Id);
			}
		}
		NormalComparer = new RecruitTeamDataIdComparer();
		BindServerMessage(typeof(SC_GetPublishTeam), SC_GetPublishTeam);
		BindServerMessage(typeof(SC_UpdateViewPublishTeam), SC_UpdateViewPublishTeam);
		BindServerMessage(typeof(SC_DelViewPublishTeam), SC_DelViewPublishTeam);
		BindServerMessage(typeof(SC_PublishTeam), SC_PublishTeam);
		BindServerMessage(typeof(SC_PullOffTeam), SC_PullOffTeam);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_GetPublishTeam), SC_GetPublishTeam);
		UnbindServerMessage(typeof(SC_UpdateViewPublishTeam), SC_UpdateViewPublishTeam);
		UnbindServerMessage(typeof(SC_DelViewPublishTeam), SC_DelViewPublishTeam);
		UnbindServerMessage(typeof(SC_PublishTeam), SC_PublishTeam);
		UnbindServerMessage(typeof(SC_PullOffTeam), SC_PullOffTeam);
	}

	protected override void OnReset()
	{
	}

	public bool CheckIsOpenRecruit()
	{
		return ModelFacade4Lobby.GetModel<ModelRoom>().IsInTeamRecruit();
	}

	public RecruitTeamDataIdComparer GetFilterInstance()
	{
		return NormalComparer;
	}

	public long GetNextRefreshColdDate()
	{
		return nextRefreshOpenTeamColdDate;
	}

	public long GetNextFastJoinColdData()
	{
		return nextFastJoinColdData;
	}

	public List<int> GetCanFilterModeList()
	{
		return _canFilterModeList;
	}

	public RecruitTeamData? GetShowRecruitData(ulong id)
	{
		if (!allRecruitList.TryGetValue(id, out var value))
		{
			CSnapLogInstance.Error($"[ModelRecruitTeam] id:{id} is no exist!");
		}
		return value;
	}

	public RecruitTeamData? GetShowRecommendData(ulong id)
	{
		if (!allRecruitList.TryGetValue(id, out var value))
		{
			CSnapLogInstance.Error($"[ModelRecruitTeam] id:{id} is no exist!");
		}
		return value;
	}

	public void DefaultFilter()
	{
		NormalComparer.DefaultFilter();
	}

	public void ClearFilter()
	{
		NormalComparer.ClearFilter();
	}

	public void GetMemberSortInDescending(bool select)
	{
		if (select)
		{
			NormalComparer.MemberSortInDescendingOrder();
		}
	}

	public void GetMemberSortInAscending(bool select)
	{
		if (select)
		{
			NormalComparer.MemberSortInAscendingOrder();
		}
	}

	public List<ulong> GetShowRecruitTeamIdList()
	{
		List<ulong> list = allRecruitList.Keys.ToList();
		list.Sort(NormalComparer);
		return list;
	}

	public void RefreshRecommendRecruitTeam(Action function = null)
	{
		long serverTimeStamp = Util.GetServerTimeStamp();
		if (nextRefreshRecommendTeamColdDate <= serverTimeStamp)
		{
			nextRefreshRecommendTeamColdDate = serverTimeStamp + 4;
		}
	}

	public void RefreshRecruitTeam(Action function = null)
	{
		long serverTimeStamp = Util.GetServerTimeStamp();
		if (nextRefreshOpenTeamColdDate <= serverTimeStamp)
		{
			nextRefreshOpenTeamColdDate = serverTimeStamp + 4;
			CS_GetPublishTeam();
		}
	}

	public void FastJoinRecruitTeam(Action function = null)
	{
		long serverTimeStamp = Util.GetServerTimeStamp();
		if (nextFastJoinColdData <= serverTimeStamp)
		{
			nextFastJoinColdData = serverTimeStamp + 4;
		}
	}

	public void ChangeSearchRecruitTeamType(int searchType, bool flag)
	{
		if (NormalComparer.AddModeFilter(searchType, flag))
		{
			Signals.Get<RecruitTeamFilterItemChanged>().Dispatch();
			CS_GetPublishTeam();
		}
	}

	public void CS_ExitViewPublishTeam()
	{
		CS_ExitViewPublishTeam cS_ExitViewPublishTeam = GenericPool<ProtoCsmsg.CS_ExitViewPublishTeam>.Get();
		NetManager.Instance.Send(cS_ExitViewPublishTeam);
		GenericPool<ProtoCsmsg.CS_ExitViewPublishTeam>.Release(cS_ExitViewPublishTeam, collectionCheck: false);
	}

	public void CS_EnterTeamRecruitment(ulong teamId)
	{
		CS_EnterTeamRecruitment cS_EnterTeamRecruitment = GenericPool<ProtoCsmsg.CS_EnterTeamRecruitment>.Get();
		cS_EnterTeamRecruitment.TeamId = teamId;
		NetManager.Instance.Send(cS_EnterTeamRecruitment);
		GenericPool<ProtoCsmsg.CS_EnterTeamRecruitment>.Release(cS_EnterTeamRecruitment, collectionCheck: false);
	}

	public void CS_PublishTeam()
	{
		if (ModelFacade4Lobby.GetModel<ModelRoom>().IsInBattleTeam())
		{
			CS_PublishTeam cS_PublishTeam = GenericPool<ProtoCsmsg.CS_PublishTeam>.Get();
			NetManager.Instance.Send(cS_PublishTeam);
			GenericPool<ProtoCsmsg.CS_PublishTeam>.Release(cS_PublishTeam, collectionCheck: false);
		}
		else
		{
			ModelFacade4Lobby.GetModel<ModelRoom>().AutoCreateTeam(needPublish: true);
		}
	}

	public void CS_PullOffTeam()
	{
		CS_PullOffTeam cS_PullOffTeam = GenericPool<ProtoCsmsg.CS_PullOffTeam>.Get();
		NetManager.Instance.Send(cS_PullOffTeam);
		GenericPool<ProtoCsmsg.CS_PullOffTeam>.Release(cS_PullOffTeam, collectionCheck: false);
	}

	public void CS_GetPublishTeam()
	{
		CS_GetPublishTeam cS_GetPublishTeam = GenericPool<ProtoCsmsg.CS_GetPublishTeam>.Get();
		cS_GetPublishTeam.Count = 10;
		cS_GetPublishTeam.LobbyModeList.Clear();
		foreach (int item in NormalComparer.CurrentMode)
		{
			cS_GetPublishTeam.LobbyModeList.Add(item);
		}
		cS_GetPublishTeam.SortWay = (int)NormalComparer.MemberSort;
		NetManager.Instance.Send(cS_GetPublishTeam);
		GenericPool<ProtoCsmsg.CS_GetPublishTeam>.Release(cS_GetPublishTeam, collectionCheck: false);
	}

	private void SC_GetPublishTeam(IMessage obj)
	{
		if (!(obj is SC_GetPublishTeam sC_GetPublishTeam))
		{
			CSnapLogInstance.Error("SC_GetPublishTeam Error : msg == null");
			return;
		}
		allRecruitList.Clear();
		if (sC_GetPublishTeam.TeamList != null)
		{
			foreach (GameBattleTeamView team in sC_GetPublishTeam.TeamList)
			{
				allRecruitList.Add(team.TeamId, new RecruitTeamData
				{
					TeamId = team.TeamId,
					RoomType = team.LobbyModeId,
					PlayerList = team.TeamMembers.ToList(),
					LimitType = team.JoinCond.ToDictionary((KeyValuePair<int, int> x) => x.Key, (KeyValuePair<int, int> y) => y.Value),
					Dan = team.Dan
				});
			}
		}
		Signals.Get<UpdateRecruitTeamListSignal>().Dispatch();
	}

	private void SC_UpdateViewPublishTeam(IMessage obj)
	{
		if (!(obj is SC_UpdateViewPublishTeam sC_UpdateViewPublishTeam))
		{
			CSnapLogInstance.Error("SC_UpdateViewPublishTeam Error : msg == null");
		}
		else
		{
			if (sC_UpdateViewPublishTeam.TeamList.Count <= 0)
			{
				return;
			}
			foreach (GameBattleTeamView team in sC_UpdateViewPublishTeam.TeamList)
			{
				if (!allRecruitList.TryGetValue(team.TeamId, out var value))
				{
					continue;
				}
				value.PlayerList.Clear();
				foreach (UserMatchBattleViewInfo teamMember in team.TeamMembers)
				{
					if (teamMember.Owner)
					{
						value.PlayerList.Insert(0, teamMember);
					}
					else
					{
						value.PlayerList.Add(teamMember);
					}
				}
				value.TeamId = team.TeamId;
				value.RoomType = team.LobbyModeId;
				value.Dan = team.Dan;
				value.LimitType = team.JoinCond.ToDictionary((KeyValuePair<int, int> x) => x.Key, (KeyValuePair<int, int> y) => y.Value);
			}
			Signals.Get<UpdateRecruitTeamListSignal>().Dispatch();
		}
	}

	private void SC_DelViewPublishTeam(IMessage obj)
	{
		if (!(obj is SC_DelViewPublishTeam sC_DelViewPublishTeam))
		{
			CSnapLogInstance.Error("SC_DelViewPublishTeam Error : msg == null");
			return;
		}
		foreach (KeyValuePair<ulong, int> item in sC_DelViewPublishTeam.TeamId2Code)
		{
			if (allRecruitList.TryGetValue(item.Key, out var value))
			{
				value.InvalidReason = item.Value;
			}
		}
		Signals.Get<UpdateRecruitTeamListSignal>().Dispatch();
	}

	private void SC_PublishTeam(IMessage obj)
	{
		if (!(obj is SC_PublishTeam sC_PublishTeam))
		{
			CSnapLogInstance.Error("SC_PublishTeam Error : msg == null");
		}
		else if (sC_PublishTeam.ErrorCode == 0)
		{
			ModelFacade4Lobby.GetModel<ModelRoom>().SetRecruitStatus(flag: true);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_PublishTeam.ErrorCode);
		}
	}

	private void SC_PullOffTeam(IMessage obj)
	{
		if (!(obj is SC_PullOffTeam sC_PullOffTeam))
		{
			CSnapLogInstance.Error("SC_PullOffTeam Error : msg == null");
		}
		else if (sC_PullOffTeam.ErrorCode == 0)
		{
			ModelFacade4Lobby.GetModel<ModelRoom>().SetRecruitStatus(flag: false);
			Signals.Get<RecruitTeamStatusChangeSignal>().Dispatch();
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_PullOffTeam.ErrorCode);
		}
	}

	public void RefreshRecruitBtnImpl(UIButton btnRecruit, UIButton btnStopRecruit, UIButton btnDisableRecruit, UITextMeshPro txtStopRecruit, UITextMeshPro txtDisableRecruit)
	{
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		bool flag = model.IsInBattleTeam();
		bool flag2 = model.IsTeamOwner(ModelFacade4All.GetModel<ModelPlayer>().UserData.userId);
		bool flag3 = model.IsInRoom();
		bool flag4 = CheckIsOpenRecruit();
		bool flag5 = (!flag | flag2) && !flag3;
		UIUtils.SetActive(btnRecruit.gameObject, !flag4 & flag5);
		UIUtils.SetActive(btnStopRecruit.gameObject, flag4 & flag5);
		UIUtils.SetActive(btnDisableRecruit.gameObject, !flag5);
		if (flag4)
		{
			int num = 0;
			int num2 = 0;
			if (flag)
			{
				num = model.GetTeamUserCount();
				num2 = model.GetTeamMaxCount();
			}
			else if (flag3)
			{
				num = model.GetCurRoomData().curUserNum;
				num2 = model.GetCurRoomData().maxUserNum;
			}
			LocalizationManager.Instance.TryGetLanguage(110014uL, out var value);
			txtStopRecruit.SetText(string.Format(value, num, num2));
			txtDisableRecruit.SetText(string.Format(value, num, num2));
		}
		else
		{
			txtDisableRecruit.SetText(110006uL);
		}
	}
}
