using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleSetDefFormationActorInfo
{
	[CompilerGenerated]
	private int _0024rIA;

	[CompilerGenerated]
	private int _0024RIA;

	[CompilerGenerated]
	private int _0024sIA;

	public List<int> SelectActiveSkills = new List<int>();

	public List<int> SelectPassiveSkills = new List<int>();

	public int CharacterId
	{
		[CompilerGenerated]
		get
		{
			return _0024rIA;
		}
		[CompilerGenerated]
		set
		{
			_0024rIA = value;
		}
	}

	public int ActionPositionIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024RIA;
		}
		[CompilerGenerated]
		set
		{
			_0024RIA = value;
		}
	}

	public int ActionValue
	{
		[CompilerGenerated]
		get
		{
			return _0024sIA;
		}
		[CompilerGenerated]
		set
		{
			_0024sIA = value;
		}
	}
}
