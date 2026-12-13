using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class CliqueManualDataContainer : CliqueManualDataContainerBase, ICliqueManualDataContainer, ICliqueManualDataContainerBase
{
	private CliqueManualDataSection _0024sFb;

	public IEnumerable<int> _0024bED()
	{
		return _0024sFb._0024LUc();
	}

	public IEnumerable<CliqueMissionInfo> _0024BED()
	{
		return _0024sFb._0024NUc();
	}

	public IEnumerable<int> _0024cED()
	{
		IEnumerable<CliqueMissionInfo> enumerable = _0024sFb._0024NUc();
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

	public override void _0024CED(CliqueManualDataSectionBase _1)
	{
		base._0024CED(_1);
		_0024sFb = _1 as CliqueManualDataSection;
	}
}
