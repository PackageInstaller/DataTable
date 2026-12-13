using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterFetterInfo
{
	[CompilerGenerated]
	private int _0024QCA;

	[CompilerGenerated]
	private int _0024rCA;

	[CompilerGenerated]
	private int _0024RCA;

	public int FetterGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024QCA;
		}
		[CompilerGenerated]
		set
		{
			_0024QCA = value;
		}
	}

	public int StarIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024rCA;
		}
		[CompilerGenerated]
		set
		{
			_0024rCA = value;
		}
	}

	public int StargazingIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024RCA;
		}
		[CompilerGenerated]
		set
		{
			_0024RCA = value;
		}
	}

	public CharacterFetterInfo()
	{
		StarIndex = -1;
		StargazingIndex = -1;
	}

	public CharacterFetterInfo _0024Sgb()
	{
		return new CharacterFetterInfo
		{
			FetterGroupId = FetterGroupId,
			StarIndex = StarIndex,
			StargazingIndex = StargazingIndex
		};
	}
}
