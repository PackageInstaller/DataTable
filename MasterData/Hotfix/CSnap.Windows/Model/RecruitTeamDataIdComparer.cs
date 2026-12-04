using System.Collections.Generic;
using CSnap.Client;
using ProtoObject;

namespace Model;

public class RecruitTeamDataIdComparer : IComparer<ulong>
{
	public enum RecruitTeamMemberSort
	{
		None,
		Ascending,
		Descending
	}

	private ModelRecruitTeam modelRecruitTeam;

	public List<int> CurrentMode = new List<int>();

	public RecruitTeamMemberSort MemberSort;

	private IComparer<ulong> _comparerImplementation;

	public bool AddModeFilter(int mode, bool flag)
	{
		if (flag && !CurrentMode.Contains(mode))
		{
			CurrentMode.Add(mode);
			return true;
		}
		if (!flag && CurrentMode.Contains(mode))
		{
			CurrentMode.Remove(mode);
			return true;
		}
		return false;
	}

	public void MemberSortInDescendingOrder()
	{
		MemberSort = RecruitTeamMemberSort.Descending;
	}

	public void MemberSortInAscendingOrder()
	{
		MemberSort = RecruitTeamMemberSort.Ascending;
	}

	public void DefaultFilter()
	{
		CurrentMode.Clear();
		MemberSort = RecruitTeamMemberSort.Descending;
	}

	public void ClearFilter()
	{
		CurrentMode.Clear();
		MemberSort = RecruitTeamMemberSort.Descending;
	}

	public int Compare(ulong idA, ulong idB)
	{
		modelRecruitTeam = ModelFacade4Lobby.GetModel<ModelRecruitTeam>();
		RecruitTeamData? showRecruitData = modelRecruitTeam.GetShowRecruitData(idA);
		RecruitTeamData? showRecruitData2 = modelRecruitTeam.GetShowRecruitData(idB);
		if (!showRecruitData.HasValue && !showRecruitData2.HasValue)
		{
			return 0;
		}
		if (!showRecruitData.HasValue)
		{
			return 1;
		}
		if (!showRecruitData2.HasValue)
		{
			return -1;
		}
		int num = CompareMode(showRecruitData.Value.RoomType, showRecruitData2.Value.RoomType);
		if (num != 0)
		{
			return num;
		}
		return CompareTeamCapacity(showRecruitData.Value, showRecruitData2.Value);
	}

	private int CompareMode(int modeA, int modeB)
	{
		int selectGameMode = ModelFacade4All.GetModel<ModelConfig>().selectGameMode;
		return (modeB == selectGameMode).CompareTo(modeA == selectGameMode);
	}

	private int CompareTeamCapacity(RecruitTeamData dataA, RecruitTeamData dataB)
	{
		PbConfigManager.GetTables().TbGameModeLobby.Get(dataA.RoomType);
		PbConfigManager.GetTables().TbGameModeLobby.Get(dataB.RoomType);
		float num = 0f;
		foreach (UserMatchBattleViewInfo player in dataA.PlayerList)
		{
			if (player.UserBaseSimpleShow != null)
			{
				num++;
			}
		}
		float countA = num / (float)dataA.PlayerList.Count;
		num = 0f;
		foreach (UserMatchBattleViewInfo player2 in dataB.PlayerList)
		{
			if (player2.UserBaseSimpleShow != null && player2.UserBaseSimpleShow.UserId != 0)
			{
				num++;
			}
		}
		float countB = num / (float)dataB.PlayerList.Count;
		return ComparePlayerCount(countA, countB);
	}

	private int ComparePlayerCount(float countA, float countB)
	{
		return MemberSort switch
		{
			RecruitTeamMemberSort.Descending => countB.CompareTo(countA), 
			RecruitTeamMemberSort.Ascending => countA.CompareTo(countB), 
			_ => 0, 
		};
	}
}
