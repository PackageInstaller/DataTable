using System;

namespace IQIGame.Onigao.GamePlay;

public static class FormationConst
{
	public const int EnsureRegularWhenActiveForm = 20020;

	public const int EnsureRegularWhenOperateHero = 20021;

	[Obsolete]
	public const int CantSetEmptyAsCaptain = 20022;

	[Obsolete]
	public const int CantSetBenchAsCaptain = 20023;

	public static int MaxCount => TableCenter.global.FormMaxCount;

	public static int RegularMemberCount => TableCenter.global.FormRegularHeroCount;

	public static int BenchMemberCount => TableCenter.global.FormBenchHeroCount;

	public static int BenchStartPos => TableCenter.global.FormBenchHeroStartPos;

	public static int MaxLengthOfName => TableCenter.global.FormNameMaxLen;

	public static int MaxMemberCount => RegularMemberCount + BenchMemberCount;
}
