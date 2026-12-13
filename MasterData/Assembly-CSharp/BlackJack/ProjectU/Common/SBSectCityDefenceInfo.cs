using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectCityDefenceInfo
{
	[CompilerGenerated]
	private int _0024fqA;

	[CompilerGenerated]
	private int _0024FqA;

	[CompilerGenerated]
	private int _0024gqA;

	[CompilerGenerated]
	private int _0024GqA;

	public List<SBSectDefenceCharInfo> CharInfos = new List<SBSectDefenceCharInfo>();

	public List<SBSectDefenceOrganInfo> OrganInfos = new List<SBSectDefenceOrganInfo>();

	public List<int> AttackAssistsByOrganSurgery = new List<int>();

	public List<int> DefenceAssistsByOrganSurgery = new List<int>();

	[CompilerGenerated]
	private int _0024hqA;

	[CompilerGenerated]
	private bool _0024HqA;

	[CompilerGenerated]
	private bool _0024iqA;

	[CompilerGenerated]
	private bool _0024IqA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024fqA;
		}
		[CompilerGenerated]
		set
		{
			_0024fqA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024FqA;
		}
		[CompilerGenerated]
		set
		{
			_0024FqA = value;
		}
	}

	public int Strategy
	{
		[CompilerGenerated]
		get
		{
			return _0024gqA;
		}
		[CompilerGenerated]
		set
		{
			_0024gqA = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024GqA;
		}
		[CompilerGenerated]
		set
		{
			_0024GqA = value;
		}
	}

	public int TotalPower
	{
		[CompilerGenerated]
		get
		{
			return _0024hqA;
		}
		[CompilerGenerated]
		set
		{
			_0024hqA = value;
		}
	}

	public bool Unlocked
	{
		[CompilerGenerated]
		get
		{
			return _0024HqA;
		}
		[CompilerGenerated]
		set
		{
			_0024HqA = value;
		}
	}

	public bool Deployed
	{
		[CompilerGenerated]
		get
		{
			return _0024iqA;
		}
		[CompilerGenerated]
		set
		{
			_0024iqA = value;
		}
	}

	public bool Captured
	{
		[CompilerGenerated]
		get
		{
			return _0024IqA;
		}
		[CompilerGenerated]
		set
		{
			_0024IqA = value;
		}
	}

	public SBSectCityDefenceInfo _0024rlb()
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
			SBSectDefenceCharInfo item = charInfo._0024plb();
			sBSectCityDefenceInfo.CharInfos.Add(item);
		}
		foreach (SBSectDefenceOrganInfo organInfo in OrganInfos)
		{
			SBSectDefenceOrganInfo item2 = organInfo._0024Plb();
			sBSectCityDefenceInfo.OrganInfos.Add(item2);
		}
		sBSectCityDefenceInfo.AttackAssistsByOrganSurgery.AddRange(AttackAssistsByOrganSurgery);
		sBSectCityDefenceInfo.DefenceAssistsByOrganSurgery.AddRange(DefenceAssistsByOrganSurgery);
		return sBSectCityDefenceInfo;
	}

	public void _0024Rlb(int _1)
	{
		foreach (SBSectDefenceCharInfo charInfo in CharInfos)
		{
			charInfo.InstanceInfo.m_level = _1;
		}
	}

	public SBSectDefenceInfo4Export _0024slb()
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
