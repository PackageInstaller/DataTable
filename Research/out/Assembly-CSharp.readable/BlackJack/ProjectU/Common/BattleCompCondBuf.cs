using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompCondBuf : BattleCompBase, IBattleCompCondBuf, IBattleCompBase
{
	private ICondBufFilter _0024hw;

	public BattleCompCondBuf(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_owner._0024rDd()._0024yeC();
		_0024hw = CondBufFilterHelper._0024JZA(m_owner, configDataBattleSceneInfo.CondBufFilter, configDataBattleSceneInfo.CondBufList);
		return true;
	}

	public List<IBufProvider> _0024mGd(BattleActorChar p1)
	{
		if (_0024hw == null)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		if (p1._0024gJC())
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		List<int> list = _0024hw._0024MGd(p1);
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
