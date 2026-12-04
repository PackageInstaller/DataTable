using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class SendBattleKeyInfoNotifyReliable : BaseReliableMsg
{
	public uint PkgNumber;

	public List<BattleKeyInfoBase> BattleKeyInfoBases = new List<BattleKeyInfoBase>();

	public override void OnReset()
	{
		PkgNumber = 0u;
		if (BattleKeyInfoBases != null)
		{
			CommonObjectPool.Instance().RecycleContainerAllToPool(BattleKeyInfoBases);
			BattleKeyInfoBases.Clear();
		}
	}
}
