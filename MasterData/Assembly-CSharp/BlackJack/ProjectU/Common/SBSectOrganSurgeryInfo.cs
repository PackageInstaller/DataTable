using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectOrganSurgeryInfo
{
	[CompilerGenerated]
	private int _0024TrA;

	[CompilerGenerated]
	private SBSectOrganSurgeryState _0024urA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024TrA;
		}
		[CompilerGenerated]
		set
		{
			_0024TrA = value;
		}
	}

	public SBSectOrganSurgeryState State
	{
		[CompilerGenerated]
		get
		{
			return _0024urA;
		}
		[CompilerGenerated]
		set
		{
			_0024urA = value;
		}
	}

	public ConfigDataSelfBuildSectOrganSurgeryInfo Config => ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(Id);
}
