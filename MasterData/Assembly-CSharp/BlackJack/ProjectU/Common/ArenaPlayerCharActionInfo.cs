using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class ArenaPlayerCharActionInfo
{
	[CompilerGenerated]
	private int _0024fY;

	[CompilerGenerated]
	private int _0024FY;

	[CompilerGenerated]
	private int _0024gY;

	public List<int> SelectActiveSkills = new List<int>();

	public List<int> SelectPassiveSkills = new List<int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024fY;
		}
		[CompilerGenerated]
		set
		{
			_0024fY = value;
		}
	}

	public int ActionPositionIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024FY;
		}
		[CompilerGenerated]
		set
		{
			_0024FY = value;
		}
	}

	public int ActionValue
	{
		[CompilerGenerated]
		get
		{
			return _0024gY;
		}
		[CompilerGenerated]
		set
		{
			_0024gY = value;
		}
	}

	public override string ToString()
	{
		return "CharId:" + CharId + " ActionPositionIndex:" + ActionPositionIndex + " ActionValue:" + ActionValue + "\n ActiveSkills:+" + SelectActiveSkills.ToString('|') + " PassiveSkills:" + SelectPassiveSkills;
	}
}
