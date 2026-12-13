using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameChampionPlayerInfo
{
	[CompilerGenerated]
	private string _0024fbA;

	[CompilerGenerated]
	private string _0024FbA;

	[CompilerGenerated]
	private int _0024gbA;

	public int Level = 1;

	public long HeadIcon;

	public int Score;

	[CompilerGenerated]
	private BotGameBattleDisplayInfo _0024GbA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024fbA;
		}
		[CompilerGenerated]
		set
		{
			_0024fbA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024FbA;
		}
		[CompilerGenerated]
		set
		{
			_0024FbA = value;
		}
	}

	public int EquipTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024gbA;
		}
		[CompilerGenerated]
		set
		{
			_0024gbA = value;
		}
	}

	public BotGameBattleDisplayInfo BattleDisplayInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024GbA;
		}
		[CompilerGenerated]
		set
		{
			_0024GbA = value;
		}
	}
}
