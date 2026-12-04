using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class BattleKeyInfoSingletonComponent : BaseComponent
{
	public uint PkgNumber;

	public List<BattleKeyInfoBase> CurServerFrameBattleKeyNotifyInfos = new List<BattleKeyInfoBase>();

	public override void OnReset()
	{
		PkgNumber = 0u;
		CommonObjectPool.Instance().RecycleContainerAllToPool(CurServerFrameBattleKeyNotifyInfos);
		CurServerFrameBattleKeyNotifyInfos.Clear();
	}
}
