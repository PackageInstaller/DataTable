using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerCharActionInfo
{
	[CompilerGenerated]
	private int _0024cY;

	[CompilerGenerated]
	private int _0024CY;

	[CompilerGenerated]
	private int _0024dY;

	public List<int> SelectActiveSkills = new List<int>();

	public List<int> SelectPassiveSkills = new List<int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024cY;
		}
		[CompilerGenerated]
		set
		{
			_0024cY = value;
		}
	}

	public int ActionPositionIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024CY;
		}
		[CompilerGenerated]
		set
		{
			_0024CY = value;
		}
	}

	public int ActionValue
	{
		[CompilerGenerated]
		get
		{
			return _0024dY;
		}
		[CompilerGenerated]
		set
		{
			_0024dY = value;
		}
	}

	public override string ToString()
	{
		return "CharId:" + CharId + " ActionPositionIndex:" + ActionPositionIndex + " ActionValue:" + ActionValue + "\n ActiveSkills:+" + SelectActiveSkills.ToString('|') + " PassiveSkills:" + SelectPassiveSkills;
	}
}
