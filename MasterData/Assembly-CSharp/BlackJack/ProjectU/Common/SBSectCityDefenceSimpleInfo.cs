using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectCityDefenceSimpleInfo
{
	[CompilerGenerated]
	private int _0024jqA;

	[CompilerGenerated]
	private int _0024JqA;

	[CompilerGenerated]
	private int _0024kqA;

	public List<SBSectDefenceCharSimpleInfo> CharSimpleInfos = new List<SBSectDefenceCharSimpleInfo>();

	public List<SBSectDefenceOrganSimpleInfo> OrganSimpleInfos = new List<SBSectDefenceOrganSimpleInfo>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024jqA;
		}
		[CompilerGenerated]
		set
		{
			_0024jqA = value;
		}
	}

	public int Strategy
	{
		[CompilerGenerated]
		get
		{
			return _0024JqA;
		}
		[CompilerGenerated]
		set
		{
			_0024JqA = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024kqA;
		}
		[CompilerGenerated]
		set
		{
			_0024kqA = value;
		}
	}
}
