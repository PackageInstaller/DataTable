#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class BattleScoreItemController : MonoBehaviour
{
	public List<GameObject> ScoreGameObjectList;

	public void InitCurrentGameScore()
	{
		int num = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<GameStateComponent>().NumVictoryRounds;
		foreach (GameObject scoreGameObject in ScoreGameObjectList)
		{
			UIUtils.SetActive(scoreGameObject, num > 0);
			num--;
		}
	}

	public void SetCurrentGameScore(int teamGroupId)
	{
		GameStateComponent singletonComponent = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<GameStateComponent>();
		if (teamGroupId <= 0 || teamGroupId > singletonComponent.VictoryRoundsCountList.Count)
		{
			Log.Error($"[BattleScoreItemController] 队伍id异常，设置回合得分失败！！ teamGroupId:{teamGroupId}");
		}
		else
		{
			SetScore(singletonComponent.VictoryRoundsCountList.get_Item(teamGroupId - 1));
		}
	}

	public void HideAllScore()
	{
		foreach (GameObject scoreGameObject in ScoreGameObjectList)
		{
			UIUtils.SetActive(scoreGameObject, flag: false);
		}
	}

	public void SetScore(int value)
	{
		if (ScoreGameObjectList.Count < value)
		{
			Log.Error("[BattleScoreItemController] 比分数据大于缓存胜利局数，请在预制中新增节点！！");
			return;
		}
		int num = 0;
		foreach (GameObject scoreGameObject in ScoreGameObjectList)
		{
			num++;
			UIUtils.SetActive(scoreGameObject.transform.Find("#img_Sel").gameObject, num <= value);
		}
	}
}
