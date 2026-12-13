using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.MLActivity;

public class MLMovePathNode : MonoBehaviour
{
	[Tooltip("停留动作")]
	public string StayAnimation = "Combat_Idle";

	[Tooltip("随机穿插动作")]
	public string RandAnimation = "Combat_Announce";

	[Tooltip("交互动作")]
	public string UnLockAnimation = "Camp_Sit01";

	public MLCharacterSlotSetting MLCharSlotSetting;

	public Dictionary<ActivitySceneActionType, ConfigDataActivitySceneAction> mNodeActionState = new Dictionary<ActivitySceneActionType, ConfigDataActivitySceneAction>();

	[HideInInspector]
	public ConfigDataUnrealSeaInfo Cfg;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void Start()
	{
		if (MLCharSlotSetting != null)
		{
			MLCharSlotSetting.Node = this;
		}
	}

	public void CollapseActionState(ConfigDataActivitySceneAction _1)
	{
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawWireCube(transform.position, new Vector3(0.2f, 0.2f, 0.2f));
	}

	public bool IsUnlock(ref int _1)
	{
		return PlayerContext.GamePlayer._0024PzD(MLCharSlotSetting.mTask.mSetting.ActivityID, Cfg.ID, out _1);
	}

	public bool IsComplete()
	{
		return PlayerContext.GamePlayer._0024OzD(Cfg.ID);
	}

	public bool IsPerfectComplete()
	{
		if (Cfg.DialogSectionId > 0)
		{
			return IsComplete();
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(Cfg.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo != null)
		{
			if (!PlayerContext.GamePlayer._0024ozD(configDataUnrealSeaBattleSectionInfo.StartLevel))
			{
				return false;
			}
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
			if (configDataUnrealSeaLevelInfo != null)
			{
				if (!PlayerContext.GamePlayer._0024ozD(configDataUnrealSeaLevelInfo.Next))
				{
					return false;
				}
				IEnumerable<int> source = PlayerContext.GamePlayer._0024rzD(configDataUnrealSeaLevelInfo.Next);
				int num = 0;
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
				if (configDataUnrealSeaLevelInfo2 != null)
				{
					ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo2.BattleSceneId);
					if (configDataBattleSceneInfo != null)
					{
						num = configDataBattleSceneInfo.BattleAchievementIds.Count;
					}
				}
				return source.Count() >= num;
			}
			return true;
		}
		return false;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(transform.position, 0.2f);
	}
}
