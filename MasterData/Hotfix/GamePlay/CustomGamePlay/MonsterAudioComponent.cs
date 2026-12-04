using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class MonsterAudioComponent : BaseComponent
{
	public List<FMonsterPendingAudioWrapper> PendingAudioList = new List<FMonsterPendingAudioWrapper>();

	public override void OnReset()
	{
		PendingAudioList.Clear();
	}
}
