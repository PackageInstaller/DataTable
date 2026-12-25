using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterFetterInfo
{
	[CompilerGenerated]
	private int _0024IdA;

	[CompilerGenerated]
	private int _0024jdA;

	[CompilerGenerated]
	private int _0024JdA;

	public int FetterGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024IdA;
		}
		[CompilerGenerated]
		set
		{
			_0024IdA = value;
		}
	}

	public int StarIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024jdA;
		}
		[CompilerGenerated]
		set
		{
			_0024jdA = value;
		}
	}

	public int StargazingIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024JdA;
		}
		[CompilerGenerated]
		set
		{
			_0024JdA = value;
		}
	}

	public CharacterFetterInfo()
	{
		StarIndex = -1;
		StargazingIndex = -1;
	}

	public CharacterFetterInfo _0024YGb()
	{
		return new CharacterFetterInfo
		{
			FetterGroupId = FetterGroupId,
			StarIndex = StarIndex,
			StargazingIndex = StargazingIndex
		};
	}
}
