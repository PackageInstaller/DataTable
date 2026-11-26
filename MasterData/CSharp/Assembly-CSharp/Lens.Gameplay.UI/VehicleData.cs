using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class VehicleData : IStoreData<VehicleInfo>
{
	public AttrModuleInfo attrModuleInfo;

	public Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrDict = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();

	public AttrInfoCollectionData attrInfoCollection = new AttrInfoCollectionData();

	public double paragliderDismountTime;

	public float paragliderDismountStamina;

	public ulong Guid { get; private set; }

	public int CfgId { get; private set; }

	public int RoulettePos { get; private set; }

	public uint SpeedRate { get; private set; }

	public void Populate(VehicleInfo data)
	{
		Guid = data.guid;
		CfgId = (int)data.confId;
		RoulettePos = (int)data.roulettePos;
		SpeedRate = data.speed;
	}

	public VehicleData(ulong guid)
	{
		Guid = guid;
	}

	private void RefreshAttributes(AttrModuleInfo info, Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrDict)
	{
		attrDict.Clear();
		foreach (KeyValuePair<int, AttrModule> moduel in info.moduels)
		{
			foreach (KeyValuePair<int, HeroAttrSubModuleInfo> subModule in moduel.Value.subModules)
			{
				GameUtil.PackAttrInfoByFightAttr(subModule.Value.attrs, attrDict);
			}
		}
	}

	public void SyncAttrInfo(HeroAttrInfo vehicleInfo)
	{
		if (attrModuleInfo == null)
		{
			attrModuleInfo = new AttrModuleInfo();
		}
		attrModuleInfo.RefreshModules(vehicleInfo);
		RefreshAttributes(attrModuleInfo, attrDict);
		attrInfoCollection.SetAttrInfoes(attrDict);
	}
}
