using System;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.ScreenGuide;

namespace Azur.Gameplay.Dungeon;

public class DungeonTargetSetData : IDungeonComponentData, IClass
{
	public int index;

	public EChallengeType groupType;

	public string condition;

	public string languageKey;

	public long startTime;

	public long limitTime;

	public int entityId;

	public EGuideIconType guideIconType;

	public Action<int, bool> callback;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		index = 0;
		groupType = EChallengeType.None;
		condition = string.Empty;
		languageKey = string.Empty;
		startTime = 0L;
		limitTime = 0L;
		entityId = 0;
		guideIconType = EGuideIconType.Normal_Sub;
		callback = null;
	}
}
