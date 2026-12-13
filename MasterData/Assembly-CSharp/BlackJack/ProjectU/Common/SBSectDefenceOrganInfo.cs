using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceOrganInfo
{
	[CompilerGenerated]
	private int _0024cqA;

	[CompilerGenerated]
	private int _0024CqA;

	[CompilerGenerated]
	private Grid2D _0024dqA;

	public List<int> Bufs = new List<int>();

	[CompilerGenerated]
	private int _0024DqA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024cqA;
		}
		[CompilerGenerated]
		set
		{
			_0024cqA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024CqA;
		}
		[CompilerGenerated]
		set
		{
			_0024CqA = value;
		}
	}

	public Grid2D Position
	{
		[CompilerGenerated]
		get
		{
			return _0024dqA;
		}
		[CompilerGenerated]
		set
		{
			_0024dqA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024DqA;
		}
		[CompilerGenerated]
		set
		{
			_0024DqA = value;
		}
	}

	public SBSectDefenceOrganInfo _0024Plb()
	{
		SBSectDefenceOrganInfo sBSectDefenceOrganInfo = new SBSectDefenceOrganInfo();
		sBSectDefenceOrganInfo.Id = Id;
		sBSectDefenceOrganInfo.Level = Level;
		sBSectDefenceOrganInfo.Position = Position;
		sBSectDefenceOrganInfo.ActorId = ActorId;
		sBSectDefenceOrganInfo.Bufs.AddRange(Bufs);
		return sBSectDefenceOrganInfo;
	}

	public ConfigDataSelfBuildSectOrganInfo _0024qlb()
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(Id);
	}

	public static bool _0024Qlb(SBSectDefenceOrganInfo _1, SBSectDefenceOrganInfo _1)
	{
		if (_1.Id == _1.Id && _1.Level == _1.Level && Grid2D._0024bfb(_1.Position, _1.Position))
		{
			return BattleHepler._0024peb(_1.Bufs, _1.Bufs);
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
			return _0024Qlb(this, sBSectDefenceOrganInfo);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
