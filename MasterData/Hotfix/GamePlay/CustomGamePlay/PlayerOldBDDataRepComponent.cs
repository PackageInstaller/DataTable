using System;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PlayerOldBDDataRepComponent : BaseComponent, IClearOnStageChange
{
	[DontSerialize]
	private PlayerOldBDDataRepComponent_BDList_OnRepNotify _OnRep_BDList;

	[Obsolete]
	public VersionList<int> BDWarehouseList = new VersionList<int>();

	public int BDTriggerSequence;

	public VersionList<eBDTriggerStat> BDTriggerSeqData = new VersionList<eBDTriggerStat>();

	[ValueChangeNotify]
	public VersionList<int> BDList = new VersionList<int>();

	public int SpBD_TriggerSequence;

	public int SpBD_Times;

	public int SpBD_NewGet;

	public uint CurBossIDMS;

	public int CurBossBDSelectd;

	public VersionList<int> CurBossBdSelectableList = new VersionList<int>();

	public PlayerOldBDDataRepComponent_BDList_OnRepNotify OnRep_BDList
	{
		get
		{
			if (_OnRep_BDList == null)
			{
				_OnRep_BDList = new PlayerOldBDDataRepComponent_BDList_OnRepNotify();
			}
			return _OnRep_BDList;
		}
	}

	public bool Has_OnRep_BDList => _OnRep_BDList != null;

	public void SetAndSimulateOnRepBDList(World world, VersionList<int> newValue)
	{
		OnRep_BDList.SaveOldValueParam(BDList);
		OnRep_BDList.SaveNewValueParam(newValue);
		BDList = newValue;
		world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(OnRep_BDList);
	}

	protected override void OnPartialReset()
	{
		_OnRep_BDList?.Reset();
	}

	public override void OnReset()
	{
		CurBossIDMS = 0u;
		CurBossBDSelectd = 0;
		CurBossBdSelectableList?.Reset();
		BDWarehouseList.Reset();
	}

	public void ClearOnStageChange()
	{
	}

	public void ClearOnPOIChange()
	{
		BDTriggerSequence = 0;
		BDTriggerSeqData?.Reset();
		BDList?.Reset();
		CurBossIDMS = 0u;
		CurBossBDSelectd = 0;
		CurBossBdSelectableList?.Clear();
	}

	public override string ToString()
	{
		string empty = string.Empty;
		empty += "[PlayerBDDataComponent]  ---|--- CurBossBdSelectableList:";
		if (CurBossBdSelectableList != null)
		{
			for (int i = 0; i < CurBossBdSelectableList.Count; i++)
			{
				empty += $"index:{i},{CurBossBdSelectableList.get_Item(i)}";
			}
		}
		return empty + $"CurBossBDSelectd is {CurBossBDSelectd}";
	}
}
