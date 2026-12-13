using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CondBufFormationFetterFilter : CondBufFilterBase, ICondBufFilter
{
	private bool _0024QV;

	private ConfigDataCondBufInfo _0024rV;

	public CondBufFormationFetterFilter(IBattleCompOwner _1, List<int> _1)
		: base(_1, _1)
	{
	}

	public List<int> _0024Ibd(BattleActorChar _1)
	{
		BattleTeamBase battleTeamBase = _1._0024KbC();
		if (battleTeamBase == null || battleTeamBase._0024kHA() != BattleTeamType.TeamA)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!_0024QV)
		{
			_0024fzA(_1);
		}
		if (_0024rV == null || _0024rV.Param1 != (int)_1._0024gbC())
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _0024rV.BuffList;
	}

	private void _0024fzA(BattleActorChar _1)
	{
		List<int> list = m_owner._0024PyC()._0024qSC(_1._0024yfC());
		foreach (int item in _0024ezA())
		{
			ConfigDataCondBufInfo configDataCondBufInfo = ConfigDataLoader.Instance.GetConfigDataCondBufInfo(item);
			if (configDataCondBufInfo.BuffList.Count == 0)
			{
				continue;
			}
			int num = 0;
			foreach (int item2 in list)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item2);
				if (configDataCharacterInfo != null && configDataCharacterInfo.ActorSign == (ActorSign)configDataCondBufInfo.Param1)
				{
					num++;
				}
			}
			if (num >= configDataCondBufInfo.Param2)
			{
				if (_0024rV == null)
				{
					_0024rV = configDataCondBufInfo;
				}
				else if (configDataCondBufInfo.Param2 >= _0024rV.Param2 && (configDataCondBufInfo.Param2 > _0024rV.Param2 || configDataCondBufInfo.ID > _0024rV.ID))
				{
					_0024rV = configDataCondBufInfo;
				}
			}
		}
		_0024QV = true;
	}
}
