using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public class ChallengeItemDungeonUpdateData : IChallengeItemUpdateData
{
	public EChallengeStatus challengeState;

	public string Content;

	public List<int> worldMapIdList;

	public int spawnerId;

	public int Id { get; set; }

	public void OnReset()
	{
		Id = 0;
		challengeState = EChallengeStatus.None;
		Content = string.Empty;
		worldMapIdList?.Clear();
		spawnerId = 0;
	}
}
