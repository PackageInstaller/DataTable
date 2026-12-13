using System;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class HomeTravelNoteAchievementInfo
{
	public int AchievementId { get; set; }

	public DateTime CompleteTime { get; set; }

	public int CharacterId { get; set; }

	public bool IsComplete { get; set; }

	public bool IsReceiveReward { get; set; }
}
