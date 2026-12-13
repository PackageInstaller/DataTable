using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectCityDefenceInfo
{
	[CompilerGenerated]
	private int _0024UpA;

	[CompilerGenerated]
	private int _0024vpA;

	[CompilerGenerated]
	private int _0024VpA;

	[CompilerGenerated]
	private int _0024wpA;

	public List<SBSectDefenceCharInfo> CharInfos = new List<SBSectDefenceCharInfo>();

	public List<SBSectDefenceOrganInfo> OrganInfos = new List<SBSectDefenceOrganInfo>();

	public List<int> AttackAssistsByOrganSurgery = new List<int>();

	public List<int> DefenceAssistsByOrganSurgery = new List<int>();

	[CompilerGenerated]
	private int _0024WpA;

	[CompilerGenerated]
	private bool _0024xpA;

	[CompilerGenerated]
	private bool _0024XpA;

	[CompilerGenerated]
	private bool _0024ypA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024UpA;
		}
		[CompilerGenerated]
		set
		{
			_0024UpA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024vpA;
		}
		[CompilerGenerated]
		set
		{
			_0024vpA = value;
		}
	}

	public int Strategy
	{
		[CompilerGenerated]
		get
		{
			return _0024VpA;
		}
		[CompilerGenerated]
		set
		{
			_0024VpA = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024wpA;
		}
		[CompilerGenerated]
		set
		{
			_0024wpA = value;
		}
	}

	public int TotalPower
	{
		[CompilerGenerated]
		get
		{
			return _0024WpA;
		}
		[CompilerGenerated]
		set
		{
			_0024WpA = value;
		}
	}

	public bool Unlocked
	{
		[CompilerGenerated]
		get
		{
			return _0024xpA;
		}
		[CompilerGenerated]
		set
		{
			_0024xpA = value;
		}
	}

	public bool Deployed
	{
		[CompilerGenerated]
		get
		{
			return _0024XpA;
		}
		[CompilerGenerated]
		set
		{
			_0024XpA = value;
		}
	}

	public bool Captured
	{
		[CompilerGenerated]
		get
		{
			return _0024ypA;
		}
		[CompilerGenerated]
		set
		{
			_0024ypA = value;
		}
	}

	public SBSectCityDefenceInfo _0024Nlb()
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = new SBSectCityDefenceInfo();
		sBSectCityDefenceInfo.Id = Id;
		sBSectCityDefenceInfo.Level = Level;
		sBSectCityDefenceInfo.Strategy = Strategy;
		sBSectCityDefenceInfo.BattleAssistId = BattleAssistId;
		sBSectCityDefenceInfo.Unlocked = Unlocked;
		sBSectCityDefenceInfo.Deployed = Deployed;
		sBSectCityDefenceInfo.Captured = Captured;
		foreach (SBSectDefenceCharInfo charInfo in CharInfos)
		{
			SBSectDefenceCharInfo item = charInfo._0024Llb();
			sBSectCityDefenceInfo.CharInfos.Add(item);
		}
		foreach (SBSectDefenceOrganInfo organInfo in OrganInfos)
		{
			SBSectDefenceOrganInfo item2 = organInfo._0024mlb();
			sBSectCityDefenceInfo.OrganInfos.Add(item2);
		}
		sBSectCityDefenceInfo.AttackAssistsByOrganSurgery.AddRange(AttackAssistsByOrganSurgery);
		sBSectCityDefenceInfo.DefenceAssistsByOrganSurgery.AddRange(DefenceAssistsByOrganSurgery);
		return sBSectCityDefenceInfo;
	}

	public void _0024olb(int _1)
	{
		foreach (SBSectDefenceCharInfo charInfo in CharInfos)
		{
			charInfo.InstanceInfo.m_level = _1;
		}
	}

	public SBSectDefenceInfo4Export _0024Olb()
	{
		SBSectDefenceInfo4Export sBSectDefenceInfo4Export = new SBSectDefenceInfo4Export
		{
			CityId = Id,
			StrategyId = Strategy,
			BattleAssistId = BattleAssistId
		};
		foreach (SBSectDefenceCharInfo charInfo in CharInfos)
		{
			sBSectDefenceInfo4Export.CharExportInfos.Add(new SBSectDenfenseCharInfo4Export
			{
				CharId = charInfo.InstanceInfo.m_charId,
				Level = charInfo.InstanceInfo.m_level,
				Star = charInfo.InstanceInfo.m_star,
				ActionValue = charInfo.ActionValue,
				Position = charInfo.Position,
				TacticId = charInfo.AiTacticId
			});
		}
		foreach (SBSectDefenceOrganInfo organInfo in OrganInfos)
		{
			sBSectDefenceInfo4Export.OrganExportInfos.Add(new SBSectDenfenseOrganInfo4Export
			{
				Id = organInfo.Id,
				Level = organInfo.Level,
				Position = organInfo.Position
			});
		}
		return sBSectDefenceInfo4Export;
	}
}
