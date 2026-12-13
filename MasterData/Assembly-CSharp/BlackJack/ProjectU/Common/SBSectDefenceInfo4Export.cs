using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceInfo4Export
{
	[CompilerGenerated]
	private int _0024GQA;

	[CompilerGenerated]
	private int _0024hQA;

	[CompilerGenerated]
	private int _0024HQA;

	[CompilerGenerated]
	private int _0024iQA;

	public List<SBSectDenfenseCharInfo4Export> CharExportInfos = new List<SBSectDenfenseCharInfo4Export>();

	public List<SBSectDenfenseOrganInfo4Export> OrganExportInfos = new List<SBSectDenfenseOrganInfo4Export>();

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024GQA;
		}
		[CompilerGenerated]
		set
		{
			_0024GQA = value;
		}
	}

	public int CityId
	{
		[CompilerGenerated]
		get
		{
			return _0024hQA;
		}
		[CompilerGenerated]
		set
		{
			_0024hQA = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024HQA;
		}
		[CompilerGenerated]
		set
		{
			_0024HQA = value;
		}
	}

	public int StrategyId
	{
		[CompilerGenerated]
		get
		{
			return _0024iQA;
		}
		[CompilerGenerated]
		set
		{
			_0024iQA = value;
		}
	}
}
