using System;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable.ChallengeGroupTool;

[Serializable]
public class TarChildData
{
	public string tag;

	public string targetWordsKey;

	public int maxNum;

	public int startNum;

	public EItemGroup itemGroup;

	public PlayableIndicatorData indicatorData;
}
