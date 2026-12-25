using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuUnrealSeaNodeViewData
{
	private readonly List<int> m_levelIdList = new List<int>();

	public TaiWuUnrealSeaViewData Owner { get; private set; }

	public ConfigDataTaiWuUnrealSeaNodeClientInfo NodeConfig { get; private set; }

	public int ID
	{
		get
		{
			if (NodeConfig == null)
			{
				return 0;
			}
			return NodeConfig.ID;
		}
	}

	public int MapId
	{
		get
		{
			if (NodeConfig == null)
			{
				return 0;
			}
			return NodeConfig.MapId;
		}
	}

	public int UnrealSeaInfoId
	{
		get
		{
			if (NodeConfig == null)
			{
				return 0;
			}
			return NodeConfig.UnrealSeaInfoId;
		}
	}

	public int GridX
	{
		get
		{
			if (NodeConfig == null)
			{
				return -1;
			}
			return NodeConfig.GridX;
		}
	}

	public int GridY
	{
		get
		{
			if (NodeConfig == null)
			{
				return -1;
			}
			return NodeConfig.GridY;
		}
	}

	public int SettingId
	{
		get
		{
			if (Owner == null)
			{
				return 0;
			}
			return Owner.SettingId;
		}
	}

	public int ActivityId
	{
		get
		{
			if (Owner == null)
			{
				return 0;
			}
			return Owner.ActivityId;
		}
	}

	public ConfigDataUnrealSeaInfo UnrealSeaInfo => ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(UnrealSeaInfoId);

	public ConfigDataUnrealSeaBattleSectionInfo BattleSectionInfo
	{
		get
		{
			ConfigDataUnrealSeaInfo unrealSeaInfo = UnrealSeaInfo;
			if (unrealSeaInfo == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(unrealSeaInfo.BattleSectionId);
		}
	}

	public ConfigDataUnrealSeaDialogSectionInfo DialogSectionInfo
	{
		get
		{
			ConfigDataUnrealSeaInfo unrealSeaInfo = UnrealSeaInfo;
			if (unrealSeaInfo == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(unrealSeaInfo.DialogSectionId);
		}
	}

	public TaiWuUnrealSeaNodeType NodeType
	{
		get
		{
			ConfigDataUnrealSeaInfo unrealSeaInfo = UnrealSeaInfo;
			if (unrealSeaInfo == null)
			{
				return TaiWuUnrealSeaNodeType.None;
			}
			if (unrealSeaInfo.BattleSectionId > 0)
			{
				return TaiWuUnrealSeaNodeType.Battle;
			}
			if (unrealSeaInfo.DialogSectionId > 0)
			{
				return TaiWuUnrealSeaNodeType.Dialog;
			}
			return TaiWuUnrealSeaNodeType.None;
		}
	}

	public bool IsBattle => NodeType == TaiWuUnrealSeaNodeType.Battle;

	public bool IsDialog => NodeType == TaiWuUnrealSeaNodeType.Dialog;

	public bool HasGrid
	{
		get
		{
			if (GridX >= 0)
			{
				return GridY >= 0;
			}
			return false;
		}
	}

	public bool IsOpen
	{
		get
		{
			int p;
			if (GameStaticVar.gamePlayer != null)
			{
				return GameStaticVar.gamePlayer._0024Rae(ActivityId, UnrealSeaInfoId, out p);
			}
			return false;
		}
	}

	public bool IsComplete
	{
		get
		{
			if (GameStaticVar.gamePlayer != null)
			{
				return GameStaticVar.gamePlayer._0024Qae(UnrealSeaInfoId);
			}
			return false;
		}
	}

	public bool IsVisible
	{
		get
		{
			if (!IsOpen)
			{
				return false;
			}
			if (IsDialog)
			{
				return !IsComplete;
			}
			return true;
		}
	}

	public string DisplayName
	{
		get
		{
			if (IsDialog)
			{
				ConfigDataUnrealSeaDialogSectionInfo dialogSectionInfo = DialogSectionInfo;
				if (dialogSectionInfo != null)
				{
					return dialogSectionInfo.Name;
				}
			}
			ConfigDataUnrealSeaLevelInfo showLevelInfo = GetShowLevelInfo();
			if (showLevelInfo != null)
			{
				return showLevelInfo.Desc;
			}
			ConfigDataUnrealSeaInfo unrealSeaInfo = UnrealSeaInfo;
			if (unrealSeaInfo == null)
			{
				return string.Empty;
			}
			return unrealSeaInfo.Name;
		}
	}

	public string Desc
	{
		get
		{
			ConfigDataUnrealSeaLevelInfo showLevelInfo = GetShowLevelInfo();
			if (showLevelInfo != null && !string.IsNullOrEmpty(showLevelInfo.Desc))
			{
				return showLevelInfo.Desc;
			}
			ConfigDataUnrealSeaInfo unrealSeaInfo = UnrealSeaInfo;
			if (unrealSeaInfo == null)
			{
				return string.Empty;
			}
			return unrealSeaInfo.Scenario;
		}
	}

	public List<int> LevelIdList
	{
		get
		{
			if (m_levelIdList.Count != 0)
			{
				return m_levelIdList;
			}
			ConfigDataUnrealSeaBattleSectionInfo battleSectionInfo = BattleSectionInfo;
			if (battleSectionInfo == null)
			{
				return m_levelIdList;
			}
			if (battleSectionInfo.TianDiJourneyCompleteLevelIds.Count > 0)
			{
				for (int i = 0; i < battleSectionInfo.TianDiJourneyCompleteLevelIds.Count; i++)
				{
					m_levelIdList.Add(battleSectionInfo.TianDiJourneyCompleteLevelIds.get_Item(i));
				}
				return m_levelIdList;
			}
			int num = battleSectionInfo.StartLevel;
			while (num > 0)
			{
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(num);
				if (configDataUnrealSeaLevelInfo == null)
				{
					break;
				}
				m_levelIdList.Add(num);
				num = ((configDataUnrealSeaLevelInfo.Next > configDataUnrealSeaLevelInfo.ID) ? configDataUnrealSeaLevelInfo.Next : 0);
			}
			return m_levelIdList;
		}
	}

	public Vector2Int Grid => new Vector2Int(GridX, GridY);

	public TaiWuUnrealSeaNodeViewData(TaiWuUnrealSeaViewData p1, ConfigDataTaiWuUnrealSeaNodeClientInfo p2)
	{
		Owner = p1;
		NodeConfig = p2;
	}

	public int GetDialogId()
	{
		return DialogSectionInfo?.DialogId ?? 0;
	}

	public int GetShowLevelId()
	{
		List<int> levelIdList = LevelIdList;
		for (int i = 0; i < levelIdList.Count; i++)
		{
			if (GameStaticVar.gamePlayer == null || !GameStaticVar.gamePlayer._0024qae(levelIdList.get_Item(i)))
			{
				return levelIdList.get_Item(i);
			}
		}
		if (levelIdList.Count <= 0)
		{
			return 0;
		}
		return levelIdList.get_Item(0);
	}

	public ConfigDataUnrealSeaLevelInfo GetShowLevelInfo()
	{
		int showLevelId = GetShowLevelId();
		if (showLevelId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(showLevelId);
	}

	public bool IsCompleteFirstLevel()
	{
		List<int> levelIdList = LevelIdList;
		if (levelIdList.Count == 0 || GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024qae(levelIdList.get_Item(0));
	}

	public bool TryBuildMovePassGrids(Vector2Int p1, List<Vector2Int> p2)
	{
		if (p2 == null)
		{
			return false;
		}
		p2.Clear();
		if (NodeConfig == null || NodeConfig.Gridlist == null || NodeConfig.Gridlist.Count == 0)
		{
			return true;
		}
		if (NodeConfig.Gridlist.Count % 2 != 0)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] Move pass grid config invalid, nodeClientId:" + ID + ", gridListCount:" + NodeConfig.Gridlist.Count);
			return false;
		}
		for (int i = 0; i < NodeConfig.Gridlist.Count; i += 2)
		{
			Vector2Int vector2Int = new Vector2Int(NodeConfig.Gridlist.get_Item(i), NodeConfig.Gridlist.get_Item(i + 1));
			if (!(vector2Int == p1))
			{
				p2.Add(vector2Int);
			}
		}
		return true;
	}
}
