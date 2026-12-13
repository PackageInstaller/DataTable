using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class CliqueManualDataContainer : CliqueManualDataContainerBase, ICliqueManualDataContainer, ICliqueManualDataContainerBase
{
	private CliqueManualDataSection _0024uDb;

	public IEnumerable<int> _0024DZd()
	{
		return _0024uDb._0024Qqc();
	}

	public IEnumerable<CliqueMissionInfo> _0024eZd()
	{
		return _0024uDb._0024Sqc();
	}

	public IEnumerable<int> _0024EZd()
	{
		IEnumerable<CliqueMissionInfo> enumerable = _0024uDb._0024Sqc();
		List<int> list = null;
		foreach (CliqueMissionInfo item in enumerable)
		{
			if (item.State != CliqueMissionState.Accept)
			{
				continue;
			}
			ConfigDataCliqueMission configDataCliqueMission = ConfigDataLoader.Instance.GetConfigDataCliqueMission(item.Id);
			if (configDataCliqueMission == null)
			{
				continue;
			}
			CliqueMissionType condType = configDataCliqueMission.MissionType.First().CondType;
			if (condType == CliqueMissionType.CliqueMissionType_CreateLife || condType == CliqueMissionType.CliqueMissionType_SpiritLight)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.Id);
			}
		}
		return list;
	}

	public override void _0024fZd(CliqueManualDataSectionBase _1)
	{
		base._0024fZd(_1);
		_0024uDb = _1 as CliqueManualDataSection;
	}
}
