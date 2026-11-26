using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class AssetCollection : ScriptableObject
{
	public RaceData[] raceData;

	public SlotDataAsset[] slotData;

	public OverlayDataAsset[] overlayData;

	public virtual void AddToContext(ContextBase context)
	{
		if (context == null)
		{
			return;
		}
		if (overlayData.Length != 0)
		{
			for (int i = 0; i < overlayData.Length; i++)
			{
				context.AddOverlayAsset(overlayData[i]);
			}
		}
		if (slotData.Length != 0)
		{
			for (int j = 0; j < slotData.Length; j++)
			{
				context.AddSlotAsset(slotData[j]);
			}
		}
		if (raceData.Length != 0)
		{
			for (int k = 0; k < raceData.Length; k++)
			{
				context.AddRace(raceData[k]);
			}
		}
	}
}
