using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AbilityCompData : IResetable
{
	public List<IAbilityCore> AbilityBases = new List<IAbilityCore>(10);

	public Dictionary<int, IAbilityCore> AbilityDic = new Dictionary<int, IAbilityCore>(10);

	public void Reset()
	{
		foreach (int key in AbilityDic.Keys)
		{
			IAbilityCore obj = AbilityDic[key];
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		AbilityDic.Clear();
		AbilityBases.Clear();
	}
}
