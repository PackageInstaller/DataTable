using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SelfBuildSectDataContainer : SelfBuildSectDataContainerBase, ISelfBuildSectDataContainer, ISelfBuildSectDataContainerBase
{
	private SelfBuildSectDataSection _0024eGb;

	public override void _0024AgD(SelfBuildSectDataSectionBase p1)
	{
		base._0024AgD(p1);
		_0024eGb = p1 as SelfBuildSectDataSection;
	}

	public IEnumerable<SBSectCityInfo> _0024ZFD()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024lhE();
		if (sBSectSeasonInfo == null)
		{
			yield break;
		}
		foreach (SBSectCityInfo value in sBSectSeasonInfo.CityInfos.Values)
		{
			yield return value;
		}
	}

	public bool _0024agD()
	{
		return _0024eGb.IsServerInited;
	}
}
