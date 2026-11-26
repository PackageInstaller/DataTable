using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CollectionToolStore : BaseStore
{
	private const int BaseUsableRarity = 1;

	private int m_maxUsableRarity;

	public static CollectionToolStore GetStore()
	{
		return StoreManager.GetStore<CollectionToolStore>();
	}

	public override void Initialize()
	{
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, OnUnlockStateChanged);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.InitSystem, OnUnlockStateChanged);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.OnDataChange, OnUnlockStateChanged);
		if (EventAdapter<ETechnologyEvent>.instance == null)
		{
			EventAdapter<ETechnologyEvent>.CreateInstance();
		}
		EventAdapter<ETechnologyEvent>.instance?.Listen(ETechnologyEvent.SyncTechInfo, OnTechnologyChanged);
		RefreshUnlockState(dispatchEvent: false);
	}

	public override void Clear()
	{
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, OnUnlockStateChanged);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.InitSystem, OnUnlockStateChanged);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.OnDataChange, OnUnlockStateChanged);
		EventAdapter<ETechnologyEvent>.instance?.Cancel(ETechnologyEvent.SyncTechInfo, OnTechnologyChanged);
		m_maxUsableRarity = 0;
	}

	public bool CanUseCollectionTool()
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(1506);
	}

	public int GetMaxUsableRarity()
	{
		return m_maxUsableRarity;
	}

	public bool HasUsableTool(int toolTypeId)
	{
		return GetBestToolConfigId(toolTypeId) > 0;
	}

	public int GetBestToolConfigId(int toolTypeId)
	{
		if (m_maxUsableRarity <= 0)
		{
			return 0;
		}
		TDCollectionToolType data = TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetData(toolTypeId);
		if (data.typegroup == null || data.typegroup.Count == 0)
		{
			return 0;
		}
		return TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetBestConfigIdForTypes(data.typegroup, m_maxUsableRarity);
	}

	public void RefreshUnlockState(bool dispatchEvent = true)
	{
		int num = CalcMaxUsableRarity();
		if (num != m_maxUsableRarity)
		{
			m_maxUsableRarity = num;
			if (dispatchEvent)
			{
				EventAdapter<ECollectionToolStoreEvent>.instance.Dispatch(ECollectionToolStoreEvent.DataUpdate);
			}
		}
	}

	private int CalcMaxUsableRarity()
	{
		if (!CanUseCollectionTool())
		{
			return 0;
		}
		int num = 0;
		List<int> list = TechnologyStore.GetStore()?.getAllCurTechnologyList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				TDHomeTechnology data = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(list.get_Item(i));
				if (data.id == 0 || data.buffId == null || data.buffParams == null)
				{
					continue;
				}
				for (int j = 0; j < data.buffId.Count; j++)
				{
					if (data.buffId.get_Item(j) == 5027 && j < data.buffParams.Count && data.buffParams.get_Item(j) != null && data.buffParams.get_Item(j).Count > 0)
					{
						num += data.buffParams.get_Item(j).get_Item(0);
					}
				}
			}
		}
		return 1 + num;
	}

	private void OnUnlockStateChanged(ESystemUnlockEvent id, VarList args)
	{
		RefreshUnlockState();
	}

	private void OnTechnologyChanged(ETechnologyEvent id, VarList args)
	{
		RefreshUnlockState();
	}
}
