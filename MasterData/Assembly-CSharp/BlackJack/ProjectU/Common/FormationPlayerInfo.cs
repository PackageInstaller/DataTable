using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FormationPlayerInfo
{
	[CompilerGenerated]
	private string _0024Hz;

	[CompilerGenerated]
	private string _0024iz;

	public int Level = 1;

	public long HeadIcon;

	public int EquipTitleId;

	public long BattleShowIcon;

	public List<int> AchieveTagIds = new List<int>();

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024Hz;
		}
		[CompilerGenerated]
		set
		{
			_0024Hz = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024iz;
		}
		[CompilerGenerated]
		set
		{
			_0024iz = value;
		}
	}
}
