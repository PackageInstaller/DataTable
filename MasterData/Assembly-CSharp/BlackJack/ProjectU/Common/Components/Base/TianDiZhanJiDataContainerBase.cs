using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TianDiZhanJiDataContainerBase : ITianDiZhanJiDataContainerBase
{
	private TianDiZhanJiDataSectionBase _0024wPb;

	public virtual void _0024raD(TianDiZhanJiDataSectionBase _1)
	{
		_0024wPb = _1;
	}

	public TianDiZhanJiEntryInfo _0024idE(int _1)
	{
		return _0024wPb._0024GRc(_1);
	}

	public TianDiZhanJiChallengeLevelInfo _0024IdE(int _1)
	{
		return _0024wPb._0024iRc(_1);
	}

	public void _0024jdE(TianDiZhanJiChallengeLevelInfo _1)
	{
		TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = _0024wPb._0024iRc(_1.Id);
		if (tianDiZhanJiChallengeLevelInfo == null)
		{
			_0024wPb._0024IRc(_1);
			_0024wPb._0024scd();
			return;
		}
		tianDiZhanJiChallengeLevelInfo.Score = _1.Score;
		tianDiZhanJiChallengeLevelInfo.AffixIds.Clear();
		tianDiZhanJiChallengeLevelInfo.AffixIds.AddRange(_1.AffixIds);
		tianDiZhanJiChallengeLevelInfo.BattleSceneLevel = _1.BattleSceneLevel;
		tianDiZhanJiChallengeLevelInfo.DetailScoreInfo = _1.DetailScoreInfo;
		_0024wPb._0024scd();
	}

	public void _0024JdE(IEnumerable<int> _1)
	{
		_0024wPb._0024jRc(_1);
		_0024wPb._0024scd();
	}

	public IEnumerable<int> _0024kdE()
	{
		return _0024wPb._0024JRc();
	}

	public void _0024KdE(TianDiZhanJiEntryInfo _1)
	{
		TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo = _0024idE(_1.Id);
		if (tianDiZhanJiEntryInfo == null)
		{
			_0024wPb._0024hRc(_1);
			_0024wPb._0024scd();
		}
		else
		{
			tianDiZhanJiEntryInfo.HistoryMaxScore = _1.HistoryMaxScore;
			_0024wPb._0024scd();
		}
	}

	public HashSet<int> _0024ldE()
	{
		return _0024wPb._0024kRc();
	}

	public void _0024LdE(int _1)
	{
		if (_0024wPb._0024KRc(_1))
		{
			_0024wPb._0024scd();
		}
	}
}
