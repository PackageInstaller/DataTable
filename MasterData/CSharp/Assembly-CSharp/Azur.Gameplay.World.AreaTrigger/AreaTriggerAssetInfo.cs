using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Pool;

namespace Azur.Gameplay.World.AreaTrigger;

public class AreaTriggerAssetInfo
{
	public int areaTriggerCfgId;

	public List<CommonActionDataBase> InActionList;

	public List<CommonActionDataBase> StayActionList;

	public List<CommonActionDataBase> OutActionList;

	public List<int> inActionMainPlayerChangeFireIdx;

	public List<int> outActionMainPlayerChangeFireIdx;

	public void OnReset()
	{
		areaTriggerCfgId = -1;
		if (InActionList != null)
		{
			InActionList.Clear();
			AzurCollectionPool<List<CommonActionDataBase>, CommonActionDataBase>.Release(InActionList);
			InActionList = null;
		}
		if (StayActionList != null)
		{
			StayActionList.Clear();
			AzurCollectionPool<List<CommonActionDataBase>, CommonActionDataBase>.Release(StayActionList);
			StayActionList = null;
		}
		if (OutActionList != null)
		{
			OutActionList.Clear();
			AzurCollectionPool<List<CommonActionDataBase>, CommonActionDataBase>.Release(OutActionList);
			OutActionList = null;
		}
		if (inActionMainPlayerChangeFireIdx != null)
		{
			inActionMainPlayerChangeFireIdx.Clear();
			AzurCollectionPool<List<int>, int>.Release(inActionMainPlayerChangeFireIdx);
			inActionMainPlayerChangeFireIdx = null;
		}
		if (outActionMainPlayerChangeFireIdx != null)
		{
			outActionMainPlayerChangeFireIdx.Clear();
			AzurCollectionPool<List<int>, int>.Release(outActionMainPlayerChangeFireIdx);
			outActionMainPlayerChangeFireIdx = null;
		}
	}
}
