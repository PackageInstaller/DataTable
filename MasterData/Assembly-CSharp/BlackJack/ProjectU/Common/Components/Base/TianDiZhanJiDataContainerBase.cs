using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TianDiZhanJiDataContainerBase : ITianDiZhanJiDataContainerBase
{
	private TianDiZhanJiDataSectionBase _0024ptb;

	public virtual void _0024QgD(TianDiZhanJiDataSectionBase p1)
	{
		_0024ptb = p1;
	}

	public TianDiZhanJiEntryInfo _0024hlE(int p1)
	{
		return _0024ptb._0024WWc(p1);
	}

	public TianDiZhanJiChallengeLevelInfo _0024HlE(int p1)
	{
		return _0024ptb._0024yWc(p1);
	}

	public void _0024ilE(TianDiZhanJiChallengeLevelInfo p1)
	{
		TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = _0024ptb._0024yWc(p1.Id);
		if (tianDiZhanJiChallengeLevelInfo == null)
		{
			_0024ptb._0024YWc(p1);
			_0024ptb._0024wHd();
			return;
		}
		tianDiZhanJiChallengeLevelInfo.Score = p1.Score;
		tianDiZhanJiChallengeLevelInfo.AffixIds.Clear();
		tianDiZhanJiChallengeLevelInfo.AffixIds.AddRange(p1.AffixIds);
		tianDiZhanJiChallengeLevelInfo.BattleSceneLevel = p1.BattleSceneLevel;
		tianDiZhanJiChallengeLevelInfo.DetailScoreInfo = p1.DetailScoreInfo;
		_0024ptb._0024wHd();
	}

	public void _0024IlE(IEnumerable<int> p1)
	{
		_0024ptb._0024zWc(p1);
		_0024ptb._0024wHd();
	}

	public IEnumerable<int> _0024jlE()
	{
		return _0024ptb._0024ZWc();
	}

	public void _0024JlE(TianDiZhanJiEntryInfo p1)
	{
		TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo = _0024hlE(p1.Id);
		if (tianDiZhanJiEntryInfo == null)
		{
			_0024ptb._0024xWc(p1);
			_0024ptb._0024wHd();
		}
		else
		{
			tianDiZhanJiEntryInfo.HistoryMaxScore = p1.HistoryMaxScore;
			_0024ptb._0024wHd();
		}
	}

	public HashSet<int> _0024klE()
	{
		return _0024ptb._0024axc();
	}

	public void _0024KlE(int p1)
	{
		if (_0024ptb._0024Axc(p1))
		{
			_0024ptb._0024wHd();
		}
	}
}
