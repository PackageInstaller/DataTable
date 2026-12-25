using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectCityDefenceInfo
{
	[CompilerGenerated]
	private int _0024yqA;

	[CompilerGenerated]
	private int _0024YqA;

	[CompilerGenerated]
	private int _0024zqA;

	[CompilerGenerated]
	private int _0024ZqA;

	public List<SBSectDefenceCharInfo> CharInfos = new List<SBSectDefenceCharInfo>();

	public List<SBSectDefenceOrganInfo> OrganInfos = new List<SBSectDefenceOrganInfo>();

	public List<int> AttackAssistsByOrganSurgery = new List<int>();

	public List<int> DefenceAssistsByOrganSurgery = new List<int>();

	[CompilerGenerated]
	private int _0024aQA;

	[CompilerGenerated]
	private bool _0024AQA;

	[CompilerGenerated]
	private bool _0024bQA;

	[CompilerGenerated]
	private bool _0024BQA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024yqA;
		}
		[CompilerGenerated]
		set
		{
			_0024yqA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024YqA;
		}
		[CompilerGenerated]
		set
		{
			_0024YqA = value;
		}
	}

	public int Strategy
	{
		[CompilerGenerated]
		get
		{
			return _0024zqA;
		}
		[CompilerGenerated]
		set
		{
			_0024zqA = value;
		}
	}

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZqA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZqA = value;
		}
	}

	public int TotalPower
	{
		[CompilerGenerated]
		get
		{
			return _0024aQA;
		}
		[CompilerGenerated]
		set
		{
			_0024aQA = value;
		}
	}

	public bool Unlocked
	{
		[CompilerGenerated]
		get
		{
			return _0024AQA;
		}
		[CompilerGenerated]
		set
		{
			_0024AQA = value;
		}
	}

	public bool Deployed
	{
		[CompilerGenerated]
		get
		{
			return _0024bQA;
		}
		[CompilerGenerated]
		set
		{
			_0024bQA = value;
		}
	}

	public bool Captured
	{
		[CompilerGenerated]
		get
		{
			return _0024BQA;
		}
		[CompilerGenerated]
		set
		{
			_0024BQA = value;
		}
	}

	public SBSectCityDefenceInfo _0024xLb()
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
			SBSectDefenceCharInfo item = charInfo._0024vLb();
			sBSectCityDefenceInfo.CharInfos.Add(item);
		}
		foreach (SBSectDefenceOrganInfo organInfo in OrganInfos)
		{
			SBSectDefenceOrganInfo item2 = organInfo._0024VLb();
			sBSectCityDefenceInfo.OrganInfos.Add(item2);
		}
		sBSectCityDefenceInfo.AttackAssistsByOrganSurgery.AddRange(AttackAssistsByOrganSurgery);
		sBSectCityDefenceInfo.DefenceAssistsByOrganSurgery.AddRange(DefenceAssistsByOrganSurgery);
		return sBSectCityDefenceInfo;
	}

	public void _0024XLb(int p1)
	{
		foreach (SBSectDefenceCharInfo charInfo in CharInfos)
		{
			charInfo.InstanceInfo.m_level = p1;
		}
	}

	public SBSectDefenceInfo4Export _0024yLb()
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
