using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SelfBuildSectDataContainer : SelfBuildSectDataContainerBase, ISelfBuildSectDataContainer, ISelfBuildSectDataContainerBase
{
	private SelfBuildSectDataSection _0024Ggb;

	public override void _0024YED(SelfBuildSectDataSectionBase _1)
	{
		base._0024YED(_1);
		_0024Ggb = _1 as SelfBuildSectDataSection;
	}

	public IEnumerable<SBSectCityInfo> _0024XED()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024UFE();
		if (sBSectSeasonInfo == null)
		{
			yield break;
		}
		foreach (SBSectCityInfo value in sBSectSeasonInfo.CityInfos.Values)
		{
			yield return value;
		}
	}

	public bool _0024yED()
	{
		return _0024Ggb.IsServerInited;
	}
}
