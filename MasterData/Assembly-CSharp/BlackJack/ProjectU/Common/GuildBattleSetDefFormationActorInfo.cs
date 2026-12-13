using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleSetDefFormationActorInfo
{
	[CompilerGenerated]
	private int _0024ziA;

	[CompilerGenerated]
	private int _0024ZiA;

	[CompilerGenerated]
	private int _0024aIA;

	public List<int> SelectActiveSkills = new List<int>();

	public List<int> SelectPassiveSkills = new List<int>();

	public int CharacterId
	{
		[CompilerGenerated]
		get
		{
			return _0024ziA;
		}
		[CompilerGenerated]
		set
		{
			_0024ziA = value;
		}
	}

	public int ActionPositionIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024ZiA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZiA = value;
		}
	}

	public int ActionValue
	{
		[CompilerGenerated]
		get
		{
			return _0024aIA;
		}
		[CompilerGenerated]
		set
		{
			_0024aIA = value;
		}
	}
}
