using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CondBufFormationFetterFilter : CondBufFilterBase, ICondBufFilter
{
	private bool _0024TV;

	private ConfigDataCondBufInfo _0024uV;

	public CondBufFormationFetterFilter(IBattleCompOwner _1, List<int> _1)
		: base(_1, _1)
	{
	}

	public List<int> _0024KFd(BattleActorChar _1)
	{
		BattleTeamBase battleTeamBase = _1._0024GFC();
		if (battleTeamBase == null || battleTeamBase._0024hHA() != BattleTeamType.TeamA)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!_0024TV)
		{
			_0024GzA(_1);
		}
		if (_0024uV == null || _0024uV.Param1 != (int)_1._0024cFC())
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _0024uV.BuffList;
	}

	private void _0024GzA(BattleActorChar _1)
	{
		List<int> list = m_owner._0024RCd()._0024SxC(_1._0024UJC());
		foreach (int item in _0024FzA())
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
				if (_0024uV == null)
				{
					_0024uV = configDataCondBufInfo;
				}
				else if (configDataCondBufInfo.Param2 >= _0024uV.Param2 && (configDataCondBufInfo.Param2 > _0024uV.Param2 || configDataCondBufInfo.ID > _0024uV.ID))
				{
					_0024uV = configDataCondBufInfo;
				}
			}
		}
		_0024TV = true;
	}
}
