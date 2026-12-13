using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruCompanionEnterInfo : IComparable<JiuruCompanionEnterInfo>
{
	[CompilerGenerated]
	private int _0024YjA;

	[CompilerGenerated]
	private int _0024zjA;

	[CompilerGenerated]
	private int _0024ZjA;

	public int EnterType
	{
		[CompilerGenerated]
		get
		{
			return _0024YjA;
		}
		[CompilerGenerated]
		set
		{
			_0024YjA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024zjA;
		}
		[CompilerGenerated]
		set
		{
			_0024zjA = value;
		}
	}

	public int DifficultyLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ZjA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZjA = value;
		}
	}

	public int CompareTo(JiuruCompanionEnterInfo _1)
	{
		if (EnterType != _1.EnterType)
		{
			return EnterType - _1.EnterType;
		}
		if (DifficultyLevel != _1.DifficultyLevel)
		{
			return DifficultyLevel - _1.DifficultyLevel;
		}
		return Grade - _1.Grade;
	}

	[SpecialName]
	public static bool _0024Fjb(JiuruCompanionEnterInfo _1, JiuruCompanionEnterInfo _1)
	{
		return _1.CompareTo(_1) < 0;
	}

	[SpecialName]
	public static bool _0024gjb(JiuruCompanionEnterInfo _1, JiuruCompanionEnterInfo _1)
	{
		return _1.CompareTo(_1) > 0;
	}
}
