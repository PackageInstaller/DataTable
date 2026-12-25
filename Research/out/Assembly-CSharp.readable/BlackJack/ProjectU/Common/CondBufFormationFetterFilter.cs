using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CondBufFormationFetterFilter : CondBufFilterBase, ICondBufFilter
{
	private bool _0024kw;

	private ConfigDataCondBufInfo _0024Kw;

	public CondBufFormationFetterFilter(IBattleCompOwner p1, List<int> p2)
		: base(p1, p2)
	{
	}

	public List<int> _0024MGd(BattleActorChar p1)
	{
		BattleTeamBase battleTeamBase = p1._0024cGC();
		if (battleTeamBase == null || battleTeamBase._0024VHA() != BattleTeamType.TeamA)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!_0024kw)
		{
			_0024lZA(p1);
		}
		if (_0024Kw == null || _0024Kw.Param1 != (int)p1._0024XgC())
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _0024Kw.BuffList;
	}

	private void _0024lZA(BattleActorChar p1)
	{
		List<int> list = m_owner._0024TDd()._0024tyC(p1._0024sKC());
		foreach (int item in _0024kZA())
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
				if (_0024Kw == null)
				{
					_0024Kw = configDataCondBufInfo;
				}
				else if (configDataCondBufInfo.Param2 >= _0024Kw.Param2 && (configDataCondBufInfo.Param2 > _0024Kw.Param2 || configDataCondBufInfo.ID > _0024Kw.ID))
				{
					_0024Kw = configDataCondBufInfo;
				}
			}
		}
		_0024kw = true;
	}
}
