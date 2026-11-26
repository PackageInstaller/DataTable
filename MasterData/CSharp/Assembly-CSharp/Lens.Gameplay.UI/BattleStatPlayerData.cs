using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class BattleStatPlayerData : IClass
{
	public ulong playerId;

	public string playerName;

	public bool isMvp;

	public int playerIndex;

	public List<BattleStatHeroData> Heroes = new List<BattleStatHeroData>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		playerId = 0uL;
		playerName = null;
		isMvp = false;
		playerIndex = 0;
		for (int i = 0; i < Heroes.Count; i++)
		{
			ClassManager.Free(Heroes.get_Item(i));
		}
		Heroes.Clear();
	}
}
