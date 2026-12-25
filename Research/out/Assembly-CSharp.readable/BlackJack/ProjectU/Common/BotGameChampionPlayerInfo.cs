using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameChampionPlayerInfo
{
	[CompilerGenerated]
	private string _0024aBA;

	[CompilerGenerated]
	private string _0024ABA;

	[CompilerGenerated]
	private int _0024bBA;

	public int Level = 1;

	public long HeadIcon;

	public int Score;

	[CompilerGenerated]
	private BotGameBattleDisplayInfo _0024BBA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024aBA;
		}
		[CompilerGenerated]
		set
		{
			_0024aBA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024ABA;
		}
		[CompilerGenerated]
		set
		{
			_0024ABA = value;
		}
	}

	public int EquipTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024bBA;
		}
		[CompilerGenerated]
		set
		{
			_0024bBA = value;
		}
	}

	public BotGameBattleDisplayInfo BattleDisplayInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024BBA;
		}
		[CompilerGenerated]
		set
		{
			_0024BBA = value;
		}
	}
}
