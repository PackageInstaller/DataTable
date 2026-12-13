using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class AbysslChallengeDataSectionBase : DataSection
{
	private readonly List<IAbysslChallengeLevelBase> _0024bqb = new List<IAbysslChallengeLevelBase>();

	public int m_sweepAvailableCount;

	[CompilerGenerated]
	private AbyssChallengeRoundInfo _0024Bqb;

	[CompilerGenerated]
	private int _0024cqb;

	public Dictionary<int, int> m_boss2RankP1 = new Dictionary<int, int>();

	public AbyssChallengeRoundInfo CurRoundInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Bqb;
		}
		[CompilerGenerated]
		set
		{
			_0024Bqb = value;
		}
	}

	public int NewHardSweepStage
	{
		[CompilerGenerated]
		get
		{
			return _0024cqb;
		}
		[CompilerGenerated]
		set
		{
			_0024cqb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_AbysslChallenge;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024bqb.Clear();
		CurRoundInfo = null;
	}

	protected virtual bool _0024eEE(AbysslChallengeLevelBase _1)
	{
		if (_0024bqb.Contains(_1))
		{
			return false;
		}
		_1._0024Frc(() =>
		{
			_0024scd();
		});
		_0024bqb.Add(_1);
		return true;
	}

	public IEnumerable<T> _0024tPc<T>() where T : IAbysslChallengeLevelBase
	{
		foreach (IAbysslChallengeLevelBase item in _0024bqb)
		{
			yield return (T)item;
		}
	}

	public T _0024TPc<T>(int _1) where T : IAbysslChallengeLevelBase
	{
		return (T)_0024bqb.Find((IAbysslChallengeLevelBase abysslChallengeLevelBase) => abysslChallengeLevelBase._0024iEE() == _1);
	}
}
