using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class EnergyProgressComponent : BaseComponent
{
	[DontSerialize]
	public List<EnergyProgressBase> EnergyProgressInstanceList = new List<EnergyProgressBase>();

	public EnergyProgressBase? TryFindEnergyProgressBase(EnergyProgressType energyProgressType)
	{
		EnergyProgressBase result = null;
		for (int i = 0; i < EnergyProgressInstanceList.Count; i++)
		{
			if (EnergyProgressInstanceList[i].EnergyProgressType == energyProgressType)
			{
				result = EnergyProgressInstanceList[i];
			}
		}
		return result;
	}

	public void SetMinValue(EnergyProgressType energyProgressType, float value)
	{
		EnergyProgressBase energyProgressBase = TryFindEnergyProgressBase(energyProgressType);
		if (energyProgressBase != null)
		{
			energyProgressBase.MinValue = value;
		}
	}

	public void SetNetSync(EnergyProgressType energyProgressType, EnergyProgressNetSyncType value)
	{
		EnergyProgressBase energyProgressBase = TryFindEnergyProgressBase(energyProgressType);
		if (energyProgressBase != null)
		{
			if (energyProgressBase.NetSync != EnergyProgressNetSyncType.DownSnap && value == EnergyProgressNetSyncType.DownSnap)
			{
				energyProgressBase.LoadSyncCache();
			}
			energyProgressBase.NetSync = value;
		}
	}

	public void SetTriggerValue(EnergyProgressType energyProgressType, float value)
	{
		EnergyProgressBase energyProgressBase = TryFindEnergyProgressBase(energyProgressType);
		if (energyProgressBase != null)
		{
			energyProgressBase.TriggerValue = value;
		}
	}

	public void PostRefreshMinMax(EnergyProgressType energyProgressType)
	{
		TryFindEnergyProgressBase(energyProgressType)?.RefreshMaxValue(default);
	}

	public override void OnReset()
	{
		foreach (EnergyProgressBase energyProgressInstance in EnergyProgressInstanceList)
		{
			energyProgressInstance.OnReset();
		}
		EnergyProgressInstanceList.Clear();
	}
}
