using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompCondBuf : BattleCompBase, IBattleCompCondBuf, IBattleCompBase
{
	private ICondBufFilter _0024NV;

	public BattleCompCondBuf(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_owner._0024nyC()._0024hzc();
		_0024NV = CondBufFilterHelper._0024DzA(m_owner, configDataBattleSceneInfo.CondBufFilter, configDataBattleSceneInfo.CondBufList);
		return true;
	}

	public List<IBufProvider> _0024ibd(BattleActorChar _1)
	{
		if (_0024NV == null)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		if (_1._0024OeC())
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		List<int> list = _0024NV._0024Ibd(_1);
		if (list == null || list.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		List<IBufProvider> list2 = new List<IBufProvider>();
		foreach (int item in list)
		{
			list2.Add(new CondBufProvider(item));
		}
		return list2;
	}
}
