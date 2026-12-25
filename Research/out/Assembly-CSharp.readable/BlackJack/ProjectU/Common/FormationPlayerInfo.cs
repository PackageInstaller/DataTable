using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FormationPlayerInfo
{
	[CompilerGenerated]
	private string _0024cZ;

	[CompilerGenerated]
	private string _0024CZ;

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
			return _0024cZ;
		}
		[CompilerGenerated]
		set
		{
			_0024cZ = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024CZ;
		}
		[CompilerGenerated]
		set
		{
			_0024CZ = value;
		}
	}
}
