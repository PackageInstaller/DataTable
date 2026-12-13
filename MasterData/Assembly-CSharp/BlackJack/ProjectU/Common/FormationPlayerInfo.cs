using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FormationPlayerInfo
{
	[CompilerGenerated]
	private string _0024Kz;

	[CompilerGenerated]
	private string _0024lz;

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
			return _0024Kz;
		}
		[CompilerGenerated]
		set
		{
			_0024Kz = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return _0024lz;
		}
		[CompilerGenerated]
		set
		{
			_0024lz = value;
		}
	}
}
