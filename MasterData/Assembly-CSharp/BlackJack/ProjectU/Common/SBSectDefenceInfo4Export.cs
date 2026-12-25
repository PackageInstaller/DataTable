using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceInfo4Export
{
	[CompilerGenerated]
	private int _0024ZQA;

	[CompilerGenerated]
	private int _0024arA;

	[CompilerGenerated]
	private int _0024ArA;

	[CompilerGenerated]
	private int _0024brA;

	public List<SBSectDenfenseCharInfo4Export> CharExportInfos = new List<SBSectDenfenseCharInfo4Export>();

	public List<SBSectDenfenseOrganInfo4Export> OrganExportInfos = new List<SBSectDenfenseOrganInfo4Export>();

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZQA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZQA = value;
		}
	}

	public int CityId
	{
		[CompilerGenerated]
		get
		{
			return _0024arA;
		}
		[CompilerGenerated]
		set
		{
			_0024arA = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024ArA;
		}
		[CompilerGenerated]
		set
		{
			_0024ArA = value;
		}
	}

	public int StrategyId
	{
		[CompilerGenerated]
		get
		{
			return _0024brA;
		}
		[CompilerGenerated]
		set
		{
			_0024brA = value;
		}
	}
}
