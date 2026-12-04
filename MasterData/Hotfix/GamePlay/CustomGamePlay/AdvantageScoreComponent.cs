using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AdvantageScoreComponent : BaseComponent
{
	public Dictionary<uint, AdvantageScoreData> Scores = new Dictionary<uint, AdvantageScoreData>();

	public HashSet<uint> VisionList = new HashSet<uint>();

	public VersionList<int> RayQueryNums = new VersionList<int>(20);

	public bool TryGetScore(uint id, out AdvantageScoreData score)
	{
		if (Scores.TryGetValue(id, out score))
		{
			return true;
		}
		score = default;
		return false;
	}

	public void SetAdvantageScore(World world, uint target, float score)
	{
		Scores[target] = new AdvantageScoreData
		{
			entityId = target,
			score = score,
			frame = world.CommandFrame
		};
	}

	public void AddToVisions(uint id)
	{
		VisionList.Add(id);
	}

	public override void OnReset()
	{
		RayQueryNums.Clear();
		Scores.Clear();
		VisionList.Clear();
	}
}
