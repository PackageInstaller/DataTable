using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAchievementSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__lastAchievementAwardPoint;

	[ProtoMember(1, Name = "groups")]
	public List<AchievementGroup> groups { get; } = new List<AchievementGroup>();

	[ProtoMember(2, Name = "achievements")]
	public List<Achievement> achievements { get; } = new List<Achievement>();

	[ProtoMember(3, Name = "last_achievement_award_point")]
	public uint lastAchievementAwardPoint
	{
		get
		{
			return __pbn__lastAchievementAwardPoint.GetValueOrDefault();
		}
		set
		{
			__pbn__lastAchievementAwardPoint = value;
		}
	}

	[ProtoMember(4, Name = "achievement_medals")]
	public List<AchievementMedal> achievementMedals { get; } = new List<AchievementMedal>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLastAchievementAwardPoint(uint lastAchievementAwardPoint)
	{
		if (!ProtoPoolBase.CheckDefault(lastAchievementAwardPoint))
		{
			this.lastAchievementAwardPoint = lastAchievementAwardPoint;
		}
	}

	public bool ShouldSerializeLastAchievementAwardPoint()
	{
		return __pbn__lastAchievementAwardPoint.HasValue;
	}

	public void ResetLastAchievementAwardPoint()
	{
		__pbn__lastAchievementAwardPoint = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (AchievementGroup group in groups)
		{
			if (group != null)
			{
				ProtoFactory.Recycle(group);
			}
		}
		groups.Clear();
		foreach (Achievement achievement in achievements)
		{
			if (achievement != null)
			{
				ProtoFactory.Recycle(achievement);
			}
		}
		achievements.Clear();
		ResetLastAchievementAwardPoint();
		foreach (AchievementMedal achievementMedal in achievementMedals)
		{
			if (achievementMedal != null)
			{
				ProtoFactory.Recycle(achievementMedal);
			}
		}
		achievementMedals.Clear();
	}
}
