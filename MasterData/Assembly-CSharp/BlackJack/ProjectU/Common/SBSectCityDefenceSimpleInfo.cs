using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectCityDefenceSimpleInfo
{
	[CompilerGenerated]
	private int _0024cQA;

	[CompilerGenerated]
	private int _0024CQA;

	[CompilerGenerated]
	private int _0024dQA;

	public List<SBSectDefenceCharSimpleInfo> CharSimpleInfos = new List<SBSectDefenceCharSimpleInfo>();

	public List<SBSectDefenceOrganSimpleInfo> OrganSimpleInfos = new List<SBSectDefenceOrganSimpleInfo>();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024cQA;
		}
		[CompilerGenerated]
		set
		{
			_0024cQA = value;
		}
	}

	public int Strategy
	{
		[CompilerGenerated]
		get
		{
			return _0024CQA;
		}
		[CompilerGenerated]
		set
		{
			_0024CQA = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024dQA;
		}
		[CompilerGenerated]
		set
		{
			_0024dQA = value;
		}
	}
}
