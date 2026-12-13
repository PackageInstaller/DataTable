using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class SelfBuildSectDataContainer : SelfBuildSectDataContainerBase, ISelfBuildSectDataContainer, ISelfBuildSectDataContainerBase
{
	private SelfBuildSectDataSection _0024Ieb;

	public override void _0024baD(SelfBuildSectDataSectionBase _1)
	{
		base._0024baD(_1);
		_0024Ieb = _1 as SelfBuildSectDataSection;
	}

	public IEnumerable<SBSectCityInfo> _0024aaD()
	{
		SBSectSeasonInfo sBSectSeasonInfo = _0024mze();
		if (sBSectSeasonInfo == null)
		{
			yield break;
		}
		foreach (SBSectCityInfo value in sBSectSeasonInfo.CityInfos.Values)
		{
			yield return value;
		}
	}

	public bool _0024AaD()
	{
		return _0024Ieb.IsServerInited;
	}
}
