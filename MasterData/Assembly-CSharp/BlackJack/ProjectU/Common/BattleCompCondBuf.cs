using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompCondBuf : BattleCompBase, IBattleCompCondBuf, IBattleCompBase
{
	private ICondBufFilter _0024QV;

	public BattleCompCondBuf(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_owner._0024pCd()._0024dDC();
		_0024QV = CondBufFilterHelper._0024fzA(m_owner, configDataBattleSceneInfo.CondBufFilter, configDataBattleSceneInfo.CondBufList);
		return true;
	}

	public List<IBufProvider> _0024kFd(BattleActorChar _1)
	{
		if (_0024QV == null)
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		if (_1._0024kIC())
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		List<int> list = _0024QV._0024KFd(_1);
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
