using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SecretsDailyCopyFinishedInterfaceInfo
{
	public SecretsCopyType CopyType;

	public int SectionId;

	public bool IsSweep;

	public bool IsWin;

	public List<int> GainBoxes = new List<int>();

	public List<int> GainAchievements = new List<int>();

	public List<BagItem> CompletedRewards = new List<BagItem>();

	public List<BagItem> DailyRewards = new List<BagItem>();

	public List<BagItem> NoviceSpeedRewards = new List<BagItem>();

	public int Gold;

	public ArrestWarrantInterfaceInfo ArrestWarrantInfo;
}
