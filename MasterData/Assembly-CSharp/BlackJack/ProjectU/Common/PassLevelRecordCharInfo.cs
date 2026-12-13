using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PassLevelRecordCharInfo
{
	[CompilerGenerated]
	private int _0024sKA;

	[CompilerGenerated]
	private Rarity _0024SKA;

	[CompilerGenerated]
	private int _0024tKA;

	[CompilerGenerated]
	private int _0024TKA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024sKA;
		}
		[CompilerGenerated]
		set
		{
			_0024sKA = value;
		}
	}

	public Rarity Rarity
	{
		[CompilerGenerated]
		get
		{
			return _0024SKA;
		}
		[CompilerGenerated]
		set
		{
			_0024SKA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024tKA;
		}
		[CompilerGenerated]
		set
		{
			_0024tKA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024TKA;
		}
		[CompilerGenerated]
		set
		{
			_0024TKA = value;
		}
	}

	public PassLevelRecordCharInfo()
	{
		Rarity = Rarity.Rarity_None;
	}
}
