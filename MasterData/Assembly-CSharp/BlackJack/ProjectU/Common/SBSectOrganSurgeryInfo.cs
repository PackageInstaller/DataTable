using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectOrganSurgeryInfo
{
	[CompilerGenerated]
	private int _0024ArA;

	[CompilerGenerated]
	private SBSectOrganSurgeryState _0024brA;

	public int Id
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

	public SBSectOrganSurgeryState State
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

	public ConfigDataSelfBuildSectOrganSurgeryInfo Config => ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(Id);
}
