using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Azur.Gameplay.Units.World;

public class WorldAreaUnit : WorldUnit
{
	private int m_AreaCfgId;

	private int m_AOIItemSID;

	private uint m_AreaUID;

	private bool m_TriggerCreated;

	private bool m_CanCreateByCondition;

	public override string ClassName => "WorldAreaUnit";

	public override bool AutoGenAOIObjectData()
	{
		return false;
	}

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
		m_AreaCfgId = GetAreaCfgId();
		m_TriggerCreated = false;
		m_AOIItemSID = 0;
		m_AreaUID = 0u;
		if (m_AreaCfgId > 0)
		{
			WorldAreaCreationConditionComponent worldAreaCreationConditionComponent = AddComponent<WorldAreaCreationConditionComponent>();
			if (worldAreaCreationConditionComponent != null)
			{
				worldAreaCreationConditionComponent.InitCanCreateChangedCallback(OnAreaCreationConditionChanged, invokeImmediately: false);
				OnAreaCreationConditionChanged(worldAreaCreationConditionComponent.CanCreate);
			}
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		TryRemoveAreaTrigger();
		m_AreaCfgId = 0;
		m_CanCreateByCondition = false;
		base.OnDispose(varlist);
	}

	private void OnAreaCreationConditionChanged(bool canCreate)
	{
		m_CanCreateByCondition = canCreate;
		RefreshAreaCreationState();
	}

	private void RefreshAreaCreationState()
	{
		if (m_CanCreateByCondition && LogicActive)
		{
			TryCreateAreaTrigger();
		}
		else
		{
			TryRemoveAreaTrigger();
		}
	}

	private void TryCreateAreaTrigger()
	{
		if (!m_TriggerCreated && m_AreaCfgId > 0)
		{
			TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(m_AreaCfgId);
			if (!(data == null))
			{
				AOIBaseInfo baseData = new AOIBaseInfo
				{
					pos = data.GetAreaPos().ToVec3(),
					aoiRange = data.CalculateRange(),
					ignoreAoiHeightLimit = true,
					logicType = EAOILogicType.RangeCheck
				};
				m_AOIItemSID = AzurWorld.AOI.CreateRangeCheck(baseData, OnInRangeChange, ignorePlayerRange: true);
				m_TriggerCreated = true;
			}
		}
	}

	private void OnInRangeChange(int sid, bool isIn)
	{
		if (sid != m_AOIItemSID)
		{
			MJLog.LogError("WorldAreaUnit OnInRangeChange 错误回调 {0} {1} 区域cfgId:{2}", sid, m_AOIItemSID, m_AreaCfgId, ELogModule.WorldAreaCheck);
		}
		else if (isIn)
		{
			AzurWorld.areaManager.AddAreaCheck(m_AreaCfgId, out m_AreaUID);
		}
		else
		{
			RemoveAreaCheck();
		}
	}

	private void RemoveAreaCheck()
	{
		if (m_AreaUID != 0)
		{
			AzurWorld.areaManager.RemoveAreaCheck(m_AreaUID);
			m_AreaUID = 0u;
		}
	}

	private void TryRemoveAreaTrigger()
	{
		RemoveAreaCheck();
		if (m_AOIItemSID > 0)
		{
			AzurWorld.AOI.RemoveItem(m_AOIItemSID);
			m_AOIItemSID = 0;
		}
		m_TriggerCreated = false;
	}

	public int GetWorldMapQueryId()
	{
		if (m_CreateDataCache == null || m_CreateDataCache.worldmapTemplateId <= 0)
		{
			return WorldMapId;
		}
		return m_CreateDataCache.worldmapTemplateId;
	}

	private int GetAreaCfgId()
	{
		if (m_CreateDataCache != null && m_CreateDataCache.expandId > 0)
		{
			return m_CreateDataCache.expandId;
		}
		TDWorldmap data = TDWorldmapTable.GetData(GetWorldMapQueryId(), AzurWorld.Instance.CurWorldId);
		if (!(data != null))
		{
			return 0;
		}
		return data.expandId;
	}

	protected override void OnLogicActive()
	{
		RefreshAreaCreationState();
	}
}
