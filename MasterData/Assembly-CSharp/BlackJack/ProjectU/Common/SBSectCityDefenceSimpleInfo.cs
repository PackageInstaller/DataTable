using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectCityDefenceSimpleInfo
{
	[CompilerGenerated]
	private int _0024YpA;

	[CompilerGenerated]
	private int _0024zpA;

	[CompilerGenerated]
	private int _0024ZpA;

	public List<SBSectDefenceCharSimpleInfo> CharSimpleInfos = new List<SBSectDefenceCharSimpleInfo>();

	public List<SBSectDefenceOrganSimpleInfo> OrganSimpleInfos = new List<SBSectDefenceOrganSimpleInfo>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024YpA;
		}
		[CompilerGenerated]
		set
		{
			_0024YpA = value;
		}
	}

	public int Strategy
	{
		[CompilerGenerated]
		get
		{
			return _0024zpA;
		}
		[CompilerGenerated]
		set
		{
			_0024zpA = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZpA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZpA = value;
		}
	}
}
