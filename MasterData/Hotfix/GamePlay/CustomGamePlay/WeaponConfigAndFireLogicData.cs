using System.Collections.Generic;
using cfg.GamePlay;

namespace CustomGamePlay;

internal class WeaponConfigAndFireLogicData
{
	public List<WeaponFireLogicData> weaponFireLogicDataList;

	public WeaponPersistenceConfigComponentData persistenceConfigData { get; private set; }

	public WeaponDecalAndHitData weaponDecalAndHitData { get; private set; }

	public WeaponDecalAndHitData weaponSecondDecalAndHitData { get; private set; }

	public WeaponConfigAndFireLogicData()
	{
		weaponFireLogicDataList = new List<WeaponFireLogicData>();
	}

	public void SetweaponConfigData(WeaponPersistenceConfigComponentData configData)
	{
		persistenceConfigData = configData;
	}

	public void SetWeaponDecalAndHitData(WeaponDecalAndHitData data)
	{
		weaponDecalAndHitData = data;
	}

	public void SetSecondWeaponDecalAndHitData(WeaponDecalAndHitData data)
	{
		weaponSecondDecalAndHitData = data;
	}

	public WeaponFireLogicData GetWeaponLogicDataByMode(FireMode mode)
	{
		int count = weaponFireLogicDataList.Count;
		for (int i = 0; i < count; i++)
		{
			if (weaponFireLogicDataList[i].m_FireMode == mode)
			{
				return weaponFireLogicDataList[i];
			}
		}
		return null;
	}

	public WeaponFireLogicData SetFireLogicData(BaseFireLogicConfigData data, FireMode fireMode, string configFileName)
	{
		WeaponFireLogicData weaponFireLogicData = new WeaponFireLogicData();
		weaponFireLogicData.SetFireLogicData(data, fireMode, configFileName);
		weaponFireLogicDataList.Add(weaponFireLogicData);
		return weaponFireLogicData;
	}

	public void Clear()
	{
		weaponFireLogicDataList.Clear();
		weaponFireLogicDataList = null;
	}
}
