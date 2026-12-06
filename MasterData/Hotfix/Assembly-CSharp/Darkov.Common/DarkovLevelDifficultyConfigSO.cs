using UnityEngine;

namespace Darkov.Common;

[CreateAssetMenu(fileName = "DarkovLevelDifficultyConfig", menuName = "Darkov/Level Difficulty Config")]
public class DarkovLevelDifficultyConfigSO : DarkovLevelConfigSO
{
	[Min(0f)]
	public uint stageId;

	[Range(0f, 9f)]
	public uint difficulty;

	[Tooltip("由哪个难度克隆而来；-1 表示不是克隆配置。")]
	public int clonedFromDifficulty = -1;

	public override uint levelId => stageId;
}
