using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class AbysslChallengeDataSectionBase : DataSection
{
	private readonly List<IAbysslChallengeLevelBase> _0024utb = new List<IAbysslChallengeLevelBase>();

	public int m_sweepAvailableCount;

	[CompilerGenerated]
	private AbyssChallengeRoundInfo _0024Utb;

	[CompilerGenerated]
	private int _0024vtb;

	public Dictionary<int, int> m_boss2RankP1 = new Dictionary<int, int>();

	public AbyssChallengeRoundInfo CurRoundInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Utb;
		}
		[CompilerGenerated]
		set
		{
			_0024Utb = value;
		}
	}

	public int NewHardSweepStage
	{
		[CompilerGenerated]
		get
		{
			return _0024vtb;
		}
		[CompilerGenerated]
		set
		{
			_0024vtb = value;
		}
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_AbysslChallenge;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024utb.Clear();
		CurRoundInfo = null;
	}

	protected virtual bool _0024mnE(AbysslChallengeLevelBase p1)
	{
		if (_0024utb.Contains(p1))
		{
			return false;
		}
		p1._0024Vwc(() =>
		{
			_0024wHd();
		});
		_0024utb.Add(p1);
		return true;
	}

	public IEnumerable<T> _0024jvc<T>() where T : IAbysslChallengeLevelBase
	{
		foreach (IAbysslChallengeLevelBase item in _0024utb)
		{
			yield return (T)item;
		}
	}

	public T _0024Jvc<T>(int p1) where T : IAbysslChallengeLevelBase
	{
		return (T)_0024utb.Find((IAbysslChallengeLevelBase abysslChallengeLevelBase) => abysslChallengeLevelBase._0024qnE() == p1);
	}
}
