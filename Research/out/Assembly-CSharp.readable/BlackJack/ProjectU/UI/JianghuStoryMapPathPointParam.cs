using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuStoryMapPathPointParam : MonoBehaviour
{
	public enum MoveType
	{
		Move,
		Teleport
	}

	public int NormalEventId;

	public int NormalBattleId;

	public int ChallengeBattleId;

	public MoveType NextPointMoveType;

	private void Awake()
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(NormalEventId);
		if (configDataCliqueChallengeLevelInfo != null && configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent)
		{
			Debug.LogErrorFormat("JianghuStoryMapUITask CliqueChallengeLevelInfo LevelType Error ID:{0} is not NormalEvent", NormalEventId);
		}
		configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(NormalBattleId);
		if (configDataCliqueChallengeLevelInfo != null && configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_NormalBattle)
		{
			Debug.LogErrorFormat("JianghuStoryMapUITask CliqueChallengeLevelInfo LevelType Error ID:{0} is not NormalBattle", NormalEventId);
		}
		configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(ChallengeBattleId);
		if (configDataCliqueChallengeLevelInfo != null && configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle)
		{
			Debug.LogErrorFormat("JianghuStoryMapUITask CliqueChallengeLevelInfo LevelType Error ID:{0} is not ChallengeBattle", NormalEventId);
		}
	}
}
