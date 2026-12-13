using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceInfo4Export
{
	[CompilerGenerated]
	private int _0024wPA;

	[CompilerGenerated]
	private int _0024WPA;

	[CompilerGenerated]
	private int _0024xPA;

	[CompilerGenerated]
	private int _0024XPA;

	public List<SBSectDenfenseCharInfo4Export> CharExportInfos = new List<SBSectDenfenseCharInfo4Export>();

	public List<SBSectDenfenseOrganInfo4Export> OrganExportInfos = new List<SBSectDenfenseOrganInfo4Export>();

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024wPA;
		}
		[CompilerGenerated]
		set
		{
			_0024wPA = value;
		}
	}

	public int CityId
	{
		[CompilerGenerated]
		get
		{
			return _0024WPA;
		}
		[CompilerGenerated]
		set
		{
			_0024WPA = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024xPA;
		}
		[CompilerGenerated]
		set
		{
			_0024xPA = value;
		}
	}

	public int StrategyId
	{
		[CompilerGenerated]
		get
		{
			return _0024XPA;
		}
		[CompilerGenerated]
		set
		{
			_0024XPA = value;
		}
	}
}
