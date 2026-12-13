using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TianDiZhanJiDataContainerBase : ITianDiZhanJiDataContainerBase
{
	private TianDiZhanJiDataSectionBase _0024SSb;

	public virtual void _0024OfD(TianDiZhanJiDataSectionBase _1)
	{
		_0024SSb = _1;
	}

	public TianDiZhanJiEntryInfo _0024QJE(int _1)
	{
		return _0024SSb._0024Bwc(_1);
	}

	public TianDiZhanJiChallengeLevelInfo _0024rJE(int _1)
	{
		return _0024SSb._0024dwc(_1);
	}

	public void _0024RJE(TianDiZhanJiChallengeLevelInfo _1)
	{
		TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = _0024SSb._0024dwc(_1.Id);
		if (tianDiZhanJiChallengeLevelInfo == null)
		{
			_0024SSb._0024Dwc(_1);
			_0024SSb._0024uGd();
			return;
		}
		tianDiZhanJiChallengeLevelInfo.Score = _1.Score;
		tianDiZhanJiChallengeLevelInfo.AffixIds.Clear();
		tianDiZhanJiChallengeLevelInfo.AffixIds.AddRange(_1.AffixIds);
		tianDiZhanJiChallengeLevelInfo.BattleSceneLevel = _1.BattleSceneLevel;
		tianDiZhanJiChallengeLevelInfo.DetailScoreInfo = _1.DetailScoreInfo;
		_0024SSb._0024uGd();
	}

	public void _0024sJE(IEnumerable<int> _1)
	{
		_0024SSb._0024ewc(_1);
		_0024SSb._0024uGd();
	}

	public IEnumerable<int> _0024SJE()
	{
		return _0024SSb._0024Ewc();
	}

	public void _0024tJE(TianDiZhanJiEntryInfo _1)
	{
		TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo = _0024QJE(_1.Id);
		if (tianDiZhanJiEntryInfo == null)
		{
			_0024SSb._0024cwc(_1);
			_0024SSb._0024uGd();
		}
		else
		{
			tianDiZhanJiEntryInfo.HistoryMaxScore = _1.HistoryMaxScore;
			_0024SSb._0024uGd();
		}
	}

	public HashSet<int> _0024TJE()
	{
		return _0024SSb._0024fwc();
	}

	public void _0024uJE(int _1)
	{
		if (_0024SSb._0024Fwc(_1))
		{
			_0024SSb._0024uGd();
		}
	}
}
