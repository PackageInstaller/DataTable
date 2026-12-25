using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PassLevelRecordCharInfo
{
	[CompilerGenerated]
	private int _0024VLA;

	[CompilerGenerated]
	private Rarity _0024wLA;

	[CompilerGenerated]
	private int _0024WLA;

	[CompilerGenerated]
	private int _0024xLA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024VLA;
		}
		[CompilerGenerated]
		set
		{
			_0024VLA = value;
		}
	}

	public Rarity Rarity
	{
		[CompilerGenerated]
		get
		{
			return _0024wLA;
		}
		[CompilerGenerated]
		set
		{
			_0024wLA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024WLA;
		}
		[CompilerGenerated]
		set
		{
			_0024WLA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024xLA;
		}
		[CompilerGenerated]
		set
		{
			_0024xLA = value;
		}
	}

	public PassLevelRecordCharInfo()
	{
		Rarity = Rarity.Rarity_None;
	}
}
