using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruCompanionEnterInfo : IComparable<JiuruCompanionEnterInfo>
{
	[CompilerGenerated]
	private int _0024BJA;

	[CompilerGenerated]
	private int _0024cJA;

	[CompilerGenerated]
	private int _0024CJA;

	public int EnterType
	{
		[CompilerGenerated]
		get
		{
			return _0024BJA;
		}
		[CompilerGenerated]
		set
		{
			_0024BJA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024cJA;
		}
		[CompilerGenerated]
		set
		{
			_0024cJA = value;
		}
	}

	public int DifficultyLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024CJA;
		}
		[CompilerGenerated]
		set
		{
			_0024CJA = value;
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
	public static bool _0024ijb(JiuruCompanionEnterInfo _1, JiuruCompanionEnterInfo _1)
	{
		return _1.CompareTo(_1) < 0;
	}

	[SpecialName]
	public static bool _0024Ijb(JiuruCompanionEnterInfo _1, JiuruCompanionEnterInfo _1)
	{
		return _1.CompareTo(_1) > 0;
	}
}
