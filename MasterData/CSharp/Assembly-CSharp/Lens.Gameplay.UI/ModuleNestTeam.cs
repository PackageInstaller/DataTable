using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleNestTeam : UIModule
{
	private bool bIsLoading;

	private List<ModuleTeamMember> m_MultiHeroMemberList = new List<ModuleTeamMember>(3);

	private List<ModuleNestMember> m_MultiNestMemberList = new List<ModuleNestMember>(3);

	private List<string> m_HMemberNameList = new List<string> { "ModuleMultiTeamMember_01", "ModuleMultiTeamMember_02", "ModuleMultiTeamMember_03" };

	private List<string> m_HNestMemberNameList = new List<string> { "ModuleNestTeamMember_01", "ModuleNestTeamMember_02", "ModuleNestTeamMember_03" };

	private RectTransform m_ModuleNestTeamMember_01;

	private RectTransform m_ModuleNestTeamMember_02;

	private RectTransform m_ModuleNestTeamMember_03;

	public override void Created()
	{
		InitStaticUI();
		InitStaticModule();
		for (int i = 0; i < m_MultiNestMemberList.Count; i++)
		{
			m_MultiNestMemberList.get_Item(i).InitPos(i);
		}
	}

	public override void Destroy()
	{
		ClearStaticModule();
	}

	public void RefreshSinglePlayer(int teamPos, NestTeamData data, bool isInit, bool isShow, NestTeamScene scene)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data2))
		{
			data2.RefreshTeamState(data, isInit, isShow, scene);
		}
	}

	public void RefreshSingleUIState(int teamPos, bool isReady, EMultiTeamPlayerState data, bool isLeader)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data2))
		{
			data2.RefreshTeamMemberState(isLeader, isReady, data);
		}
	}

	public void RefreshSingleEmptyPlayer(int teamPos, bool isInit, bool isShow)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data))
		{
			data.RefreshTeamState(null, isInit, isShow);
		}
	}

	public bool FindEmptyPlayer(out ModuleNestMember emptyPlayer)
	{
		emptyPlayer = null;
		foreach (ModuleNestMember multiNestMember in m_MultiNestMemberList)
		{
			if (multiNestMember.GetMultTeamNumData() == null || multiNestMember.GetMultTeamNumData().PlayerId == 0)
			{
				emptyPlayer = multiNestMember;
				return true;
			}
		}
		return false;
	}

	public void SetPosRTImage(int teamPos, RenderTexture rt)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data))
		{
			data.SetRTImage(rt);
		}
	}

	public void RefreshInviteFriend(int pos, bool isInvite)
	{
		if (m_MultiNestMemberList.Count > pos)
		{
			m_MultiNestMemberList.get_Item(pos).SetInviteMemberVisibility(isInvite);
			m_MultiNestMemberList.get_Item(pos).LockInviteBtn(isInvite);
		}
	}

	public void AddClickCallback(UnityAction<int> listener)
	{
		foreach (ModuleNestMember multiNestMember in m_MultiNestMemberList)
		{
			multiNestMember.AddClickCallback(listener);
		}
	}

	public void AddInviteCallback(UnityAction<int> listener)
	{
		foreach (ModuleNestMember multiNestMember in m_MultiNestMemberList)
		{
			multiNestMember.AddInviteCallback(listener);
		}
	}

	public void PlaySlotAnimation(int teamPos, string animName)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data))
		{
			data.PlaySlotAnimation(animName, 0);
		}
	}

	public bool CheckSlotAnimatorState(int teamPos, string state)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data))
		{
			return data.CheckAnimatorState(state);
		}
		return false;
	}

	public void RefreshPosMainHero(int teamPos, int MainHero)
	{
		if (TryGetTeamModuleByPos(teamPos, out var data))
		{
			data.RefreshMainHero(MainHero, MainHero);
		}
	}

	public int GetPlayDetailInfoPos(int playerId)
	{
		int result = 0;
		foreach (ModuleNestMember multiNestMember in m_MultiNestMemberList)
		{
			if (multiNestMember.GetTeamPos(playerId) != 0)
			{
				result = multiNestMember.GetTeamPos(playerId);
				break;
			}
		}
		return result;
	}

	public Vector2 GetDetailInfoPosByMemberPos(int index)
	{
		Vector2 result = Vector2.zero;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			switch (index)
			{
			case 0:
				result = new Vector2(m_ModuleNestTeamMember_01.anchoredPosition.x - m_ModuleNestTeamMember_01.rect.width * 1.2f, -69f);
				break;
			case 1:
				result = new Vector2(m_ModuleNestTeamMember_02.anchoredPosition.x - m_ModuleNestTeamMember_02.rect.width * 1.2f, -69f);
				break;
			case 2:
				result = new Vector2(m_ModuleNestTeamMember_03.anchoredPosition.x - m_ModuleNestTeamMember_03.rect.width * 1.2f, -69f);
				break;
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				result = new Vector2(m_ModuleNestTeamMember_01.anchoredPosition.x - m_ModuleNestTeamMember_01.rect.width * 1.6f, -78f);
				break;
			case 1:
				result = new Vector2(m_ModuleNestTeamMember_02.anchoredPosition.x - m_ModuleNestTeamMember_02.rect.width * 1.6f, -78f);
				break;
			case 2:
				result = new Vector2(m_ModuleNestTeamMember_03.anchoredPosition.x - m_ModuleNestTeamMember_03.rect.width * 1.6f, -78f);
				break;
			}
		}
		return result;
	}

	public void SetIsLoading(bool value)
	{
		bIsLoading = value;
		if (m_MultiNestMemberList == null)
		{
			return;
		}
		foreach (ModuleNestMember multiNestMember in m_MultiNestMemberList)
		{
			multiNestMember.SetIsLoading(bIsLoading);
		}
	}

	private bool TryGetTeamModuleByPos(int pos, out ModuleNestMember data)
	{
		data = null;
		if (m_MultiNestMemberList == null || m_MultiNestMemberList.Count <= pos)
		{
			MJLog.LogError("多人组队", "UI获取m_MultiHeroMemberList 位置错误{0}", pos);
			return false;
		}
		data = m_MultiNestMemberList.get_Item(pos);
		return true;
	}

	private void InitStaticModule()
	{
		m_MultiNestMemberList.Clear();
		foreach (string hNestMemberName in m_HNestMemberNameList)
		{
			ModuleNestMember moduleNestMember = UIEntityRegistry.CreateAndAddEntity<ModuleNestMember, GameObject>(bind.GetComponent<RectTransform>(hNestMemberName)?.gameObject, this);
			if (moduleNestMember != null)
			{
				m_MultiNestMemberList.Add(moduleNestMember);
				moduleNestMember.SetIsLoading(bIsLoading);
			}
			else
			{
				MJLog.LogError("UI，初始化 {0} UI bind失败，UI总节点名字 {1}", hNestMemberName, gameObject?.name);
			}
		}
	}

	private void InitStaticUI()
	{
		m_ModuleNestTeamMember_01 = bind.GetComponent<RectTransform>(m_HNestMemberNameList.get_Item(0));
		m_ModuleNestTeamMember_02 = bind.GetComponent<RectTransform>(m_HNestMemberNameList.get_Item(1));
		m_ModuleNestTeamMember_03 = bind.GetComponent<RectTransform>(m_HNestMemberNameList.get_Item(2));
	}

	private void ClearStaticModule()
	{
		if (m_MultiNestMemberList == null)
		{
			return;
		}
		foreach (ModuleNestMember multiNestMember in m_MultiNestMemberList)
		{
			multiNestMember?.Destroy();
		}
		m_MultiNestMemberList.Clear();
	}
}
