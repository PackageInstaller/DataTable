using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class AbysslChallengeDataSectionBase : DataSection
{
	private readonly List<IAbysslChallengeLevelBase> _0024XSb = new List<IAbysslChallengeLevelBase>();

	public int m_sweepAvailableCount;

	[CompilerGenerated]
	private AbyssChallengeRoundInfo _0024ySb;

	[CompilerGenerated]
	private int _0024YSb;

	public Dictionary<int, int> m_boss2RankP1 = new Dictionary<int, int>();

	public AbyssChallengeRoundInfo CurRoundInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ySb;
		}
		[CompilerGenerated]
		set
		{
			_0024ySb = value;
		}
	}

	public int NewHardSweepStage
	{
		[CompilerGenerated]
		get
		{
			return _0024YSb;
		}
		[CompilerGenerated]
		set
		{
			_0024YSb = value;
		}
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_AbysslChallenge;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024XSb.Clear();
		CurRoundInfo = null;
	}

	protected virtual bool _0024ULE(AbysslChallengeLevelBase _1)
	{
		if (_0024XSb.Contains(_1))
		{
			return false;
		}
		_1._0024AVc(() =>
		{
			_0024uGd();
		});
		_0024XSb.Add(_1);
		return true;
	}

	public IEnumerable<T> _0024ouc<T>() where T : IAbysslChallengeLevelBase
	{
		foreach (IAbysslChallengeLevelBase item in _0024XSb)
		{
			yield return (T)item;
		}
	}

	public T _0024Ouc<T>(int _1) where T : IAbysslChallengeLevelBase
	{
		return (T)_0024XSb.Find((IAbysslChallengeLevelBase abysslChallengeLevelBase) => abysslChallengeLevelBase._0024YLE() == _1);
	}
}
