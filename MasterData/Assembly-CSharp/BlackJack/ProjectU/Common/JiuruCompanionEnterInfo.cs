using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class JiuruCompanionEnterInfo : IComparable<JiuruCompanionEnterInfo>
{
	[CompilerGenerated]
	private int _0024TJA;

	[CompilerGenerated]
	private int _0024uJA;

	[CompilerGenerated]
	private int _0024UJA;

	public int EnterType
	{
		[CompilerGenerated]
		get
		{
			return _0024TJA;
		}
		[CompilerGenerated]
		set
		{
			_0024TJA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024uJA;
		}
		[CompilerGenerated]
		set
		{
			_0024uJA = value;
		}
	}

	public int DifficultyLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024UJA;
		}
		[CompilerGenerated]
		set
		{
			_0024UJA = value;
		}
	}

	public int CompareTo(JiuruCompanionEnterInfo p1)
	{
		if (EnterType != p1.EnterType)
		{
			return EnterType - p1.EnterType;
		}
		if (DifficultyLevel != p1.DifficultyLevel)
		{
			return DifficultyLevel - p1.DifficultyLevel;
		}
		return Grade - p1.Grade;
	}

	[SpecialName]
	public static bool _0024oJb(JiuruCompanionEnterInfo p1, JiuruCompanionEnterInfo p2)
	{
		return p1.CompareTo(p2) < 0;
	}

	[SpecialName]
	public static bool _0024OJb(JiuruCompanionEnterInfo p1, JiuruCompanionEnterInfo p2)
	{
		return p1.CompareTo(p2) > 0;
	}
}
