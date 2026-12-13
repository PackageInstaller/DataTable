using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class FaBaoChallengeDataContainerBase : IFaBaoChallengeDataContainerBase
{
	private FaBaoChallengeDataSectionBase _0024Bsb;

	public virtual void _0024iED(FaBaoChallengeDataSectionBase _1)
	{
		_0024Bsb = _1;
	}

	public List<FaBaoChallengeDifficultyInfo> _0024sXe()
	{
		return _0024Bsb.DifficultyInfos;
	}

	public FaBaoChallengeDifficultyInfo _0024SXe(int _1)
	{
		if (_0024Bsb.DifficultyInfos == null || _0024Bsb.DifficultyInfos.Count == 0)
		{
			return null;
		}
		return _0024Bsb.DifficultyInfos.Find((FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo) => faBaoChallengeDifficultyInfo.LevelDifficulty == _1);
	}

	public void _0024tXe(FaBaoChallengeDifficultyInfo _1)
	{
		_0024Bsb.DifficultyInfos.Add(_1);
		_0024Bsb._0024uGd();
	}

	public void _0024TXe()
	{
		_0024Bsb.DifficultyInfos.Clear();
		_0024Bsb._0024uGd();
	}

	public int _0024uXe(int _1)
	{
		return _0024SXe(_1)?.HighestNumber ?? 0;
	}

	public void _0024UXe(int _1, int _1)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024SXe(_1);
		if (faBaoChallengeDifficultyInfo != null)
		{
			faBaoChallengeDifficultyInfo.HighestNumber = _1;
			_0024Bsb._0024uGd();
		}
	}

	public int _0024vXe(int _1)
	{
		return _0024SXe(_1)?.FaBaoLevel ?? 0;
	}

	public void _0024VXe(int _1, int _1)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024SXe(_1);
		if (faBaoChallengeDifficultyInfo != null)
		{
			faBaoChallengeDifficultyInfo.FaBaoLevel = _1;
			_0024Bsb._0024uGd();
		}
	}
}
