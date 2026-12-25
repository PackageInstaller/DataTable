using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class CliqueManualDataContainer : CliqueManualDataContainerBase, ICliqueManualDataContainer, ICliqueManualDataContainerBase
{
	private CliqueManualDataSection _0024Pgb;

	public IEnumerable<int> _0024dFD()
	{
		return _0024Pgb._0024GVc();
	}

	public IEnumerable<CliqueMissionInfo> _0024DFD()
	{
		return _0024Pgb._0024IVc();
	}

	public IEnumerable<int> _0024eFD()
	{
		IEnumerable<CliqueMissionInfo> enumerable = _0024Pgb._0024IVc();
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

	public override void _0024EFD(CliqueManualDataSectionBase p1)
	{
		base._0024EFD(p1);
		_0024Pgb = p1 as CliqueManualDataSection;
	}
}
