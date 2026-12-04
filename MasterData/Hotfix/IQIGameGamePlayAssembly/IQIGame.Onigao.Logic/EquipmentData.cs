using CfgTable;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class EquipmentData
{
	public int lv { get; private set; }

	public int exp { get; private set; }

	public bool isLock { get; private set; }

	public int star { get; private set; }

	public EquipmentData(CfgItem itemCfg)
	{
		lv = itemCfg.InitialLevel;
		star = itemCfg.InitialStar;
		isLock = itemCfg.Quality == 5;
	}

	public EquipmentData(ItemEquipmentPOD pod)
	{
		SyncData(pod);
	}

	public void SyncData(ItemEquipmentPOD pod)
	{
		lv = pod.level;
		exp = pod.exp;
		isLock = pod.isLock;
		star = pod.star;
	}

	public ItemEquipmentPOD GeneratePOD()
	{
		return new ItemEquipmentPOD
		{
			level = lv,
			exp = exp,
			isLock = isLock,
			star = star
		};
	}
}
