using System.Collections.Generic;

namespace CSnap.Client;

public class BattleAudioWrapper
{
	public int conflictFlag = -1;

	public List<BattleAudioData> nextAudioLst = new List<BattleAudioData>();
}
