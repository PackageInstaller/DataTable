using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PassLevelRecordCharInfo
{
	[CompilerGenerated]
	private int _0024CLA;

	[CompilerGenerated]
	private Rarity _0024dLA;

	[CompilerGenerated]
	private int _0024DLA;

	[CompilerGenerated]
	private int _0024eLA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024CLA;
		}
		[CompilerGenerated]
		set
		{
			_0024CLA = value;
		}
	}

	public Rarity Rarity
	{
		[CompilerGenerated]
		get
		{
			return _0024dLA;
		}
		[CompilerGenerated]
		set
		{
			_0024dLA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024DLA;
		}
		[CompilerGenerated]
		set
		{
			_0024DLA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024eLA;
		}
		[CompilerGenerated]
		set
		{
			_0024eLA = value;
		}
	}

	public PassLevelRecordCharInfo()
	{
		Rarity = Rarity.Rarity_None;
	}
}
