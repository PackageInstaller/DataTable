using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterFetterInfo
{
	[CompilerGenerated]
	private int _0024NCA;

	[CompilerGenerated]
	private int _0024oCA;

	[CompilerGenerated]
	private int _0024OCA;

	public int FetterGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024NCA;
		}
		[CompilerGenerated]
		set
		{
			_0024NCA = value;
		}
	}

	public int StarIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024oCA;
		}
		[CompilerGenerated]
		set
		{
			_0024oCA = value;
		}
	}

	public int StargazingIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024OCA;
		}
		[CompilerGenerated]
		set
		{
			_0024OCA = value;
		}
	}

	public CharacterFetterInfo()
	{
		StarIndex = -1;
		StargazingIndex = -1;
	}

	public CharacterFetterInfo _0024qgb()
	{
		return new CharacterFetterInfo
		{
			FetterGroupId = FetterGroupId,
			StarIndex = StarIndex,
			StargazingIndex = StargazingIndex
		};
	}
}
