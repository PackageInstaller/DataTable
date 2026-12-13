using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectOrganSurgeryInfo
{
	[CompilerGenerated]
	private int _0024qqA;

	[CompilerGenerated]
	private SBSectOrganSurgeryState _0024QqA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024qqA;
		}
		[CompilerGenerated]
		set
		{
			_0024qqA = value;
		}
	}

	public SBSectOrganSurgeryState State
	{
		[CompilerGenerated]
		get
		{
			return _0024QqA;
		}
		[CompilerGenerated]
		set
		{
			_0024QqA = value;
		}
	}

	public ConfigDataSelfBuildSectOrganSurgeryInfo Config => ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(Id);
}
