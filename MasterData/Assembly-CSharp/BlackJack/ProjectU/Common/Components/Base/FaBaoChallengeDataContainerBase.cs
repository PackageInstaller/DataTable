using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FaBaoChallengeDataContainerBase : IFaBaoChallengeDataContainerBase
{
	private FaBaoChallengeDataSectionBase _0024fpb;

	public virtual void _0024KZd(FaBaoChallengeDataSectionBase _1)
	{
		_0024fpb = _1;
	}

	public List<FaBaoChallengeDifficultyInfo> _0024yre()
	{
		return _0024fpb.DifficultyInfos;
	}

	public FaBaoChallengeDifficultyInfo _0024Yre(int _1)
	{
		if (_0024fpb.DifficultyInfos == null || _0024fpb.DifficultyInfos.Count == 0)
		{
			return null;
		}
		return _0024fpb.DifficultyInfos.Find((FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo) => faBaoChallengeDifficultyInfo.LevelDifficulty == _1);
	}

	public void _0024zre(FaBaoChallengeDifficultyInfo _1)
	{
		_0024fpb.DifficultyInfos.Add(_1);
		_0024fpb._0024scd();
	}

	public void _0024Zre()
	{
		_0024fpb.DifficultyInfos.Clear();
		_0024fpb._0024scd();
	}

	public int _0024aRe(int _1)
	{
		return _0024Yre(_1)?.HighestNumber ?? 0;
	}

	public void _0024ARe(int _1, int _1)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024Yre(_1);
		if (faBaoChallengeDifficultyInfo != null)
		{
			faBaoChallengeDifficultyInfo.HighestNumber = _1;
			_0024fpb._0024scd();
		}
	}

	public int _0024bRe(int _1)
	{
		return _0024Yre(_1)?.FaBaoLevel ?? 0;
	}

	public void _0024BRe(int _1, int _1)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024Yre(_1);
		if (faBaoChallengeDifficultyInfo != null)
		{
			faBaoChallengeDifficultyInfo.FaBaoLevel = _1;
			_0024fpb._0024scd();
		}
	}
}
