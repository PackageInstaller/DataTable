using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class AbbysRootNode
{
	private Dictionary<AbyssModeType, AbbysModeNode> _modeNodes = new Dictionary<AbyssModeType, AbbysModeNode>();

	public void AddOrUpdateModeNode(AbyssModeType modeType, AbbysModeNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node", "模式节点不能为null");
		}
		if (_modeNodes.ContainsKey(modeType))
		{
			_modeNodes.set_Item(modeType, node);
		}
		else
		{
			_modeNodes.Add(modeType, node);
		}
	}

	public AbbysModeNode GetModeNode(AbyssModeType modeType)
	{
		_modeNodes.TryGetValue(modeType, out var value);
		return value;
	}

	public bool DeleteModeNode(AbyssModeType modeType)
	{
		return _modeNodes.Remove(modeType);
	}

	public void AddOrUpdateSlotNode(AbyssModeType modeType, int level, int teamId, int slotId, ulong heroGuid, ulong petGuid)
	{
		AbbysModeNode abbysModeNode = GetModeNode(modeType) ?? new AbbysModeNode(modeType, this);
		AddOrUpdateModeNode(modeType, abbysModeNode);
		AbbysLevelNode abbysLevelNode = abbysModeNode.GetLevelNode(level) ?? new AbbysLevelNode(level, abbysModeNode);
		abbysModeNode.AddOrUpdateLevelNode(level, abbysLevelNode);
		AbbysTeamNode abbysTeamNode = abbysLevelNode.GetTeamNode(teamId) ?? new AbbysTeamNode(teamId, abbysLevelNode);
		abbysLevelNode.AddOrUpdateTeamNode(teamId, abbysTeamNode);
		AbbysSlotNode node = abbysTeamNode.GetSlotNode(slotId) ?? new AbbysSlotNode(heroGuid, petGuid, slotId, abbysTeamNode);
		abbysTeamNode.AddOrUpdateSlotNode(heroGuid, petGuid, slotId, node);
		abbysLevelNode.ClearSlotGuidExceptSlot(teamId, slotId, heroGuid, petGuid);
	}

	public AbbysSlotNode GetSlotNodeByGuid(AbyssModeType modeType, int level, int teamId, ulong guid)
	{
		return GetModeNode(modeType)?.GetLevelNode(level)?.GetTeamNode(teamId)?.GetSlotNodeByGuid(guid);
	}

	public AbbysSlotNode GetSlotNode(AbyssModeType modeType, int level, int teamId, int slotId)
	{
		return GetModeNode(modeType)?.GetLevelNode(level)?.GetTeamNode(teamId)?.GetSlotNode(slotId);
	}

	public ulong GetSlotNodeLocalHeroGuid(AbyssModeType modeType, int level, int teamId, int slotId)
	{
		return GameUtil.GetLocalUlongVal(StringTool.Format("{0}{1}{2}{3}_hero", slotId, teamId, level, modeType), 0uL);
	}

	public ulong GetSlotNodeLocalPetGuid(AbyssModeType modeType, int level, int teamId, int slotId)
	{
		return GameUtil.GetLocalUlongVal(StringTool.Format("{0}{1}{2}{3}_pet", slotId, teamId, level, modeType), 0uL);
	}

	public int GetTeamNodeLocalBuffId(AbyssModeType modeType, int level, int teamId)
	{
		return GameUtil.GetLocalIntVal(StringTool.Format("{0}{1}{2}_buff", teamId, level, modeType));
	}

	public ulong ResolveSlotHeroGuid(AbyssModeType modeType, int level, int teamId, int slotId, TeamSlotData serverSlotData, bool preferRuntimeNode = true)
	{
		if (preferRuntimeNode)
		{
			AbbysSlotNode slotNode = GetSlotNode(modeType, level, teamId, slotId);
			if (slotNode != null)
			{
				return slotNode.HeroSlot.Guid;
			}
		}
		string text = StringTool.Format("{0}{1}{2}{3}_hero", slotId, teamId, level, modeType);
		if (HasLocalValue(text))
		{
			return GameUtil.GetLocalUlongVal(text, 0uL);
		}
		return serverSlotData?.heroGuid ?? 0;
	}

	public ulong ResolveSlotPetGuid(AbyssModeType modeType, int level, int teamId, int slotId, TeamSlotData serverSlotData, bool preferRuntimeNode = true)
	{
		if (preferRuntimeNode)
		{
			AbbysSlotNode slotNode = GetSlotNode(modeType, level, teamId, slotId);
			if (slotNode != null)
			{
				return slotNode.PetSlot.Guid;
			}
		}
		string text = StringTool.Format("{0}{1}{2}{3}_pet", slotId, teamId, level, modeType);
		if (HasLocalValue(text))
		{
			ulong localUlongVal = GameUtil.GetLocalUlongVal(text, 0uL);
			if (StoreManager.GetStore<PetStore>().GetPet(localUlongVal) != null)
			{
				return localUlongVal;
			}
			return 0uL;
		}
		return serverSlotData?.petGuid ?? 0;
	}

	public int ResolveTeamBuffId(AbyssModeType modeType, int level, int teamId, AbbysChallengeData serverChallengeData, bool preferRuntimeNode = true)
	{
		if (preferRuntimeNode)
		{
			AbbysTeamNode teamNode = GetTeamNode(modeType, level, teamId);
			if (teamNode != null && teamNode.BuffId > 0)
			{
				return teamNode.BuffId;
			}
		}
		string text = StringTool.Format("{0}{1}{2}_buff", teamId, level, modeType);
		if (HasLocalValue(text))
		{
			return GameUtil.GetLocalIntVal(text);
		}
		return (int)(serverChallengeData?.buffId ?? 0);
	}

	private bool HasLocalValue(string key)
	{
		return PlayerPrefsUtility.HasKey(StringTool.Format("{0}_{1}", AzurWorld.playerMgr.myPlayerId, key));
	}

	public void DeleteSlotNodeByGuid(AbyssModeType modeType, int level, int teamId, ulong guid)
	{
		GetModeNode(modeType)?.GetLevelNode(level)?.GetTeamNode(teamId)?.DeleteSlotNodeByGuid(guid);
	}

	public List<AbbysTeamNode> GetAllTeamNodeByLevel(AbyssModeType modeType, int level)
	{
		return GetModeNode(modeType)?.GetLevelNode(level)?.GetAllTeamNode();
	}

	public List<AbbysSlotNode> GetAllSlotNodeByLevel(AbyssModeType modeType, int level)
	{
		List<AbbysSlotNode> list = null;
		List<AbbysTeamNode> allTeamNodeByLevel = GetAllTeamNodeByLevel(modeType, level);
		if (allTeamNodeByLevel != null)
		{
			list = new List<AbbysSlotNode>();
			foreach (AbbysTeamNode item in allTeamNodeByLevel)
			{
				foreach (AbbysSlotNode item2 in item.GetAllSlotNode())
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public AbbysTeamNode GetTeamNode(AbyssModeType modeType, int level, int team)
	{
		return GetModeNode(modeType)?.GetLevelNode(level)?.GetTeamNode(team);
	}

	public AbbysTeamNode GetTeamNodeByGUID(AbyssModeType modeType, int level, ulong guid)
	{
		return GetModeNode(modeType)?.GetTeamNodeByGUID(level, guid);
	}

	public void RemoveRotationModeAllTeamData()
	{
		GetModeNode(AbyssModeType.AbyssModeRotation)?.RemoveAllTeamData();
	}
}
