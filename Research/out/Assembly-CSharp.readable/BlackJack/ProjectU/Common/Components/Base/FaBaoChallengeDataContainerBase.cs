using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FaBaoChallengeDataContainerBase : IFaBaoChallengeDataContainerBase
{
	private FaBaoChallengeDataSectionBase _0024ysb;

	public virtual void _0024kFD(FaBaoChallengeDataSectionBase p1)
	{
		_0024ysb = p1;
	}

	public List<FaBaoChallengeDifficultyInfo> _0024hze()
	{
		return _0024ysb.DifficultyInfos;
	}

	public FaBaoChallengeDifficultyInfo _0024Hze(int p1)
	{
		if (_0024ysb.DifficultyInfos == null || _0024ysb.DifficultyInfos.Count == 0)
		{
			return null;
		}
		return _0024ysb.DifficultyInfos.Find((FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo) => faBaoChallengeDifficultyInfo.LevelDifficulty == p1);
	}

	public void _0024ize(FaBaoChallengeDifficultyInfo p1)
	{
		_0024ysb.DifficultyInfos.Add(p1);
		_0024ysb._0024wHd();
	}

	public void _0024Ize()
	{
		_0024ysb.DifficultyInfos.Clear();
		_0024ysb._0024wHd();
	}

	public int _0024jze(int p1)
	{
		return _0024Hze(p1)?.HighestNumber ?? 0;
	}

	public void _0024Jze(int p1, int p2)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024Hze(p1);
		if (faBaoChallengeDifficultyInfo != null)
		{
			faBaoChallengeDifficultyInfo.HighestNumber = p2;
			_0024ysb._0024wHd();
		}
	}

	public int _0024kze(int p1)
	{
		return _0024Hze(p1)?.FaBaoLevel ?? 0;
	}

	public void _0024Kze(int p1, int p2)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024Hze(p1);
		if (faBaoChallengeDifficultyInfo != null)
		{
			faBaoChallengeDifficultyInfo.FaBaoLevel = p2;
			_0024ysb._0024wHd();
		}
	}
}
