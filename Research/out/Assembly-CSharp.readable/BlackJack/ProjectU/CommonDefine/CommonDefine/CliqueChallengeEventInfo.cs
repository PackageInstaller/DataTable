using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeEventInfo
{
	public List<int> CharIds = new List<int>();

	public CliqueChallengeCliqueType CliqueType { get; set; }

	public int LevelId { get; set; }

	public bool IsComplete { get; set; }
}
