using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectDefenceOrganInfo
{
	[CompilerGenerated]
	private int _0024vqA;

	[CompilerGenerated]
	private int _0024VqA;

	[CompilerGenerated]
	private Grid2D _0024wqA;

	public List<int> Bufs = new List<int>();

	[CompilerGenerated]
	private int _0024WqA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024vqA;
		}
		[CompilerGenerated]
		set
		{
			_0024vqA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024VqA;
		}
		[CompilerGenerated]
		set
		{
			_0024VqA = value;
		}
	}

	public Grid2D Position
	{
		[CompilerGenerated]
		get
		{
			return _0024wqA;
		}
		[CompilerGenerated]
		set
		{
			_0024wqA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024WqA;
		}
		[CompilerGenerated]
		set
		{
			_0024WqA = value;
		}
	}

	public SBSectDefenceOrganInfo _0024VLb()
	{
		SBSectDefenceOrganInfo sBSectDefenceOrganInfo = new SBSectDefenceOrganInfo();
		sBSectDefenceOrganInfo.Id = Id;
		sBSectDefenceOrganInfo.Level = Level;
		sBSectDefenceOrganInfo.Position = Position;
		sBSectDefenceOrganInfo.ActorId = ActorId;
		sBSectDefenceOrganInfo.Bufs.AddRange(Bufs);
		return sBSectDefenceOrganInfo;
	}

	public ConfigDataSelfBuildSectOrganInfo _0024wLb()
	{
		return ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(Id);
	}

	public static bool _0024WLb(SBSectDefenceOrganInfo p1, SBSectDefenceOrganInfo p2)
	{
		if (p1.Id == p2.Id && p1.Level == p2.Level && Grid2D._0024hFb(p1.Position, p2.Position))
		{
			return BattleHepler._0024vEb(p1.Bufs, p2.Bufs);
		}
		return false;
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is SBSectDefenceOrganInfo sBSectDefenceOrganInfo))
		{
			return false;
		}
		if (ActorId == sBSectDefenceOrganInfo.ActorId)
		{
			return _0024WLb(this, sBSectDefenceOrganInfo);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
