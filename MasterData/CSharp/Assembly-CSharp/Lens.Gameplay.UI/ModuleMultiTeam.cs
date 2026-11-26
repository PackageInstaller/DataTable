using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleMultiTeam : UIModule
{
	private List<ModuleTeamMember> m_MultiHeroMemberList = new List<ModuleTeamMember>(3);

	private List<string> m_HMemberNameList = new List<string> { "ModuleMultiTeamMember_01", "ModuleMultiTeamMember_02", "ModuleMultiTeamMember_03" };

	public override void Created()
	{
		InitStaticModule();
		for (int i = 0; i < m_MultiHeroMemberList.Count; i++)
		{
			m_MultiHeroMemberList.get_Item(i).InitPos(i);
		}
	}

	public override void Destroy()
	{
		ClearStaticModule();
		base.Destroy();
	}

	public void RefreshSinglePlayer(int teamPos, MultTeamNumData data)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data2))
		{
			data2.RefreshEmptyState(isEmpty: false);
			data2.RefreshTeamState(data);
		}
	}

	public int GetMainControlHeroID(int teamPos)
	{
		if (!TryGetTeamModuleByPos(teamPos, out var data))
		{
			return 0;
		}
		return data.GetControlHeroID();
	}

	public void RefreshSingleUIState(int teamPos, bool isReady, EMultiTeamPlayerState data, bool isLeader)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data2))
		{
			data2.RefreshTeamMemberState(isLeader | isReady, data);
		}
	}

	public void RefreshSingleEmptyPlayer(int teamPos)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data))
		{
			data.RefreshEmptyState(isEmpty: true);
		}
	}

	public bool FindEmptyPlayer(out ModuleTeamMember emptyPlayer)
	{
		emptyPlayer = null;
		foreach (ModuleTeamMember multiHeroMember in m_MultiHeroMemberList)
		{
			if (multiHeroMember.GetMultTeamNumData() == null || multiHeroMember.GetMultTeamNumData().PlayerId == 0)
			{
				emptyPlayer = multiHeroMember;
				return true;
			}
		}
		return false;
	}

	public void RefreshInviteFriend(int pos, bool isInvite)
	{
	}

	public void AddClickCallback(UnityAction<int> listener)
	{
		foreach (ModuleTeamMember multiHeroMember in m_MultiHeroMemberList)
		{
			multiHeroMember.AddClickCallback(listener);
		}
	}

	public void AddInviteCallback(UnityAction<int> listener)
	{
		foreach (ModuleTeamMember multiHeroMember in m_MultiHeroMemberList)
		{
			multiHeroMember.AddInviteCallback(listener);
		}
	}

	public void PlaySlotAnimation(int teamPos, string animName)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data))
		{
			data.PlaySlotAnimation(animName);
		}
	}

	public int GetPlayDetailInfoPos(int playerId)
	{
		int result = 0;
		foreach (ModuleTeamMember multiHeroMember in m_MultiHeroMemberList)
		{
			if (multiHeroMember.GetTeamPos(playerId) != 0)
			{
				result = multiHeroMember.GetTeamPos(playerId);
				break;
			}
		}
		return result;
	}

	private bool TryGetTeamModuleByPos(int pos, out ModuleTeamMember data)
	{
		data = null;
		if (m_MultiHeroMemberList == null || m_MultiHeroMemberList.Count <= pos)
		{
			MJLog.LogError("多人组队", "UI获取m_MultiHeroMemberList 位置错误{0}", pos);
			return false;
		}
		data = m_MultiHeroMemberList.get_Item(pos);
		return true;
	}

	private void InitStaticModule()
	{
		m_MultiHeroMemberList.Clear();
		foreach (string hMemberName in m_HMemberNameList)
		{
			ModuleTeamMember moduleTeamMember = UIEntityRegistry.CreateAndAddEntity<ModuleTeamMember, GameObject>(bind.GetComponent<RectTransform>(hMemberName)?.gameObject, this);
			if (moduleTeamMember != null)
			{
				m_MultiHeroMemberList.Add(moduleTeamMember);
			}
			else
			{
				MJLog.LogError("UI，初始化 {0} UI bind失败，UI总节点名字 {1}", hMemberName, gameObject?.name);
			}
		}
	}

	private void ClearStaticModule()
	{
		if (m_MultiHeroMemberList == null)
		{
			return;
		}
		foreach (ModuleTeamMember multiHeroMember in m_MultiHeroMemberList)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(multiHeroMember);
			multiHeroMember?.Destroy();
		}
		m_MultiHeroMemberList.Clear();
	}
}
