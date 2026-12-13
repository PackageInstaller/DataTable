using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleSetDefFormationActorInfo
{
	[CompilerGenerated]
	private int _0024wiA;

	[CompilerGenerated]
	private int _0024WiA;

	[CompilerGenerated]
	private int _0024xiA;

	public List<int> SelectActiveSkills = new List<int>();

	public List<int> SelectPassiveSkills = new List<int>();

	public int CharacterId
	{
		[CompilerGenerated]
		get
		{
			return _0024wiA;
		}
		[CompilerGenerated]
		set
		{
			_0024wiA = value;
		}
	}

	public int ActionPositionIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024WiA;
		}
		[CompilerGenerated]
		set
		{
			_0024WiA = value;
		}
	}

	public int ActionValue
	{
		[CompilerGenerated]
		get
		{
			return _0024xiA;
		}
		[CompilerGenerated]
		set
		{
			_0024xiA = value;
		}
	}
}
