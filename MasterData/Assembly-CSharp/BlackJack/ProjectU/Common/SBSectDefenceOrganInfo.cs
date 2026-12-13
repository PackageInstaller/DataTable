using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceOrganInfo
{
	[CompilerGenerated]
	private int _0024RpA;

	[CompilerGenerated]
	private int _0024spA;

	[CompilerGenerated]
	private Grid2D _0024SpA;

	public List<int> Bufs = new List<int>();

	[CompilerGenerated]
	private int _0024tpA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024RpA;
		}
		[CompilerGenerated]
		set
		{
			_0024RpA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024spA;
		}
		[CompilerGenerated]
		set
		{
			_0024spA = value;
		}
	}

	public Grid2D Position
	{
		[CompilerGenerated]
		get
		{
			return _0024SpA;
		}
		[CompilerGenerated]
		set
		{
			_0024SpA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024tpA;
		}
		[CompilerGenerated]
		set
		{
			_0024tpA = value;
		}
	}

	public SBSectDefenceOrganInfo _0024mlb()
	{
		SBSectDefenceOrganInfo sBSectDefenceOrganInfo = new SBSectDefenceOrganInfo();
		sBSectDefenceOrganInfo.Id = Id;
		sBSectDefenceOrganInfo.Level = Level;
		sBSectDefenceOrganInfo.Position = Position;
		sBSectDefenceOrganInfo.ActorId = ActorId;
		sBSectDefenceOrganInfo.Bufs.AddRange(Bufs);
		return sBSectDefenceOrganInfo;
	}

	public ConfigDataSelfBuildSectOrganInfo _0024Mlb()
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(Id);
	}

	public static bool _0024nlb(SBSectDefenceOrganInfo _1, SBSectDefenceOrganInfo _1)
	{
		if (_1.Id == _1.Id && _1.Level == _1.Level && Grid2D._0024ZEb(_1.Position, _1.Position))
		{
			return BattleHepler._0024Neb(_1.Bufs, _1.Bufs);
		}
		return false;
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is SBSectDefenceOrganInfo sBSectDefenceOrganInfo))
		{
			return false;
		}
		if (ActorId == sBSectDefenceOrganInfo.ActorId)
		{
			return _0024nlb(this, sBSectDefenceOrganInfo);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
