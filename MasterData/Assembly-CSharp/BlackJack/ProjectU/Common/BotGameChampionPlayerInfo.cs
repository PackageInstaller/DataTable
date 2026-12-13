using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BotGameChampionPlayerInfo
{
	[CompilerGenerated]
	private string _0024ibA;

	[CompilerGenerated]
	private string _0024IbA;

	[CompilerGenerated]
	private int _0024jbA;

	public int Level = 1;

	public long HeadIcon;

	public int Score;

	[CompilerGenerated]
	private BotGameBattleDisplayInfo _0024JbA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024ibA;
		}
		[CompilerGenerated]
		set
		{
			_0024ibA = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024IbA;
		}
		[CompilerGenerated]
		set
		{
			_0024IbA = value;
		}
	}

	public int EquipTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024jbA;
		}
		[CompilerGenerated]
		set
		{
			_0024jbA = value;
		}
	}

	public BotGameBattleDisplayInfo BattleDisplayInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024JbA;
		}
		[CompilerGenerated]
		set
		{
			_0024JbA = value;
		}
	}
}
