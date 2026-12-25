using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerCharActionInfo
{
	[CompilerGenerated]
	private int _0024VY;

	[CompilerGenerated]
	private int _0024wY;

	[CompilerGenerated]
	private int _0024WY;

	public List<int> SelectActiveSkills = new List<int>();

	public List<int> SelectPassiveSkills = new List<int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024VY;
		}
		[CompilerGenerated]
		set
		{
			_0024VY = value;
		}
	}

	public int ActionPositionIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024wY;
		}
		[CompilerGenerated]
		set
		{
			_0024wY = value;
		}
	}

	public int ActionValue
	{
		[CompilerGenerated]
		get
		{
			return _0024WY;
		}
		[CompilerGenerated]
		set
		{
			_0024WY = value;
		}
	}

	public override string ToString()
	{
		return "CharId:" + CharId + " ActionPositionIndex:" + ActionPositionIndex + " ActionValue:" + ActionValue + "\n ActiveSkills:+" + SelectActiveSkills.ToString('|') + " PassiveSkills:" + SelectPassiveSkills;
	}
}
