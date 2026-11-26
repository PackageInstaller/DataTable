using System;
using System.IO;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Units.World;

public class WildBuffBuilding : WorldBuildBase, IWorldBuildState
{
	private const int FADE_INTERACT_ID = 3001;

	private StageBase currentStage;

	private StageBase lastStage;

	private EntityHandle m_Entity;

	public WildBuffBuildData CurData;

	private int m_CollotionWorld;

	public EntityHandle GetWorldEntity()
	{
		return m_Entity;
	}

	public int GetCollectBuidId()
	{
		return 0;
	}

	public WorldCollectInfo GetWorldCollectInfo()
	{
		return default;
	}

	public void SetWorldCollectInfo(WorldCollectInfo worldCollectInfo)
	{
	}

	public override bool AutoGenAOIObjectData()
	{
		int buildingId;
		return TDHomeCollectionWorldTable.GetWorkingPointBuildId(WorldMapId, out buildingId);
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		WorldEntity worldEntity = worldInstance as WorldEntity;
		m_Entity = EntityManager.GetEntity(worldEntity.data.entityId);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnWildBuffBuildSync, OnServerSync);
		WildBuffBuildData wildBuffBuildData = StoreManager.GetStore<WildBuffBuildStore>()[OnGetCollectWorldId()];
		ChangeToState(wildBuffBuildData, init: true);
		CurData = wildBuffBuildData;
	}

	protected override void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		base.OnAOIItemGoOutOfRange(aoiItem);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnWildBuffBuildSync, OnServerSync);
		currentStage?.Exit();
		currentStage?.Destroy();
		lastStage?.Exit();
		lastStage?.Destroy();
		currentStage = null;
		lastStage = null;
		CurData = null;
		m_Entity = null;
	}

	private void OnServerSync(EWorldEvent ev, VarList args)
	{
		int num = args.GetInt(0);
		if (num == OnGetCollectWorldId())
		{
			WildBuffBuildData wildBuffBuildData = StoreManager.GetStore<WildBuffBuildStore>()[num];
			ChangeToState(wildBuffBuildData);
			CurData = wildBuffBuildData;
		}
	}

	private void ChangeToState(WildBuffBuildData sData, bool init = false)
	{
		if (m_Entity == null)
		{
			return;
		}
		CurData = sData;
		lastStage = currentStage;
		if (sData != null)
		{
			TDHomeBuildingBuffWorld data = TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetData(sData.BuildId);
			if (data.level > 0)
			{
				WorldInteractTransmitData worldInteractTransmitData = ClassManager.Get<WorldInteractTransmitData>();
				worldInteractTransmitData.interactId = 55;
				m_Entity.entity.Transmit(ETransmitType.RemoveInteractHudByType, worldInteractTransmitData);
				ClassManager.Free(worldInteractTransmitData);
			}
			StageBase stageBase = currentStage;
			if (stageBase != null && stageBase.StageType == EStage.Preview && data.level > 0)
			{
				SetStage(EStage.Building);
			}
			else
			{
				SetStage(EStage.Final);
			}
		}
		else
		{
			SetStage(EStage.Preview);
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshInteract, VarList.Get() < (m_Entity.entity as WorldEntity).worldData.entityId);
	}

	public void SetStage(EStage stage)
	{
		if (currentStage == null || currentStage.StageType != stage)
		{
			lastStage = currentStage;
			currentStage = CreateStage(stage);
			string path = OnGetResourcePath(currentStage.StageType);
			currentStage.Enter(this, path);
		}
	}

	public void ReleaseLastStage()
	{
		lastStage.Exit();
		lastStage.Destroy();
	}

	private string OnGetResourcePath(EStage stage)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		if (data == null)
		{
			return string.Empty;
		}
		TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
		if (data2 == null)
		{
			return string.Empty;
		}
		string text = data2.resPath[0];
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
		switch (stage)
		{
		case EStage.Preview:
			text = text.Replace(fileNameWithoutExtension, fileNameWithoutExtension + "_pre");
			break;
		case EStage.Building:
			text = text.Replace(fileNameWithoutExtension, "pre_home_build_collect_common_building");
			break;
		case EStage.Final:
			text = text.Replace(fileNameWithoutExtension, fileNameWithoutExtension + "_final");
			break;
		}
		return text;
	}

	private StageBase CreateStage(EStage stage)
	{
		return stage switch
		{
			EStage.Preview => (StageBase)new PreviewStage(), 
			EStage.Building => new BuildingStage(), 
			EStage.Final => new FinalStage(), 
			_ => throw new ArgumentOutOfRangeException("stage", stage, null), 
		};
	}

	public int OnGetBuildLevel()
	{
		int result = 0;
		if (CurData != null)
		{
			result = TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetData(CurData.BuildId).level;
		}
		return result;
	}

	public bool OnGetIsMaxLevel()
	{
		bool result = false;
		if (CurData != null)
		{
			TDHomeBuildingBuffWorld data = TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetData(CurData.BuildId);
			result = TDHomeBuildingBuffWorldTable.GetIsMaxLevel(data.groupId, data.level);
		}
		return result;
	}

	public bool OnIsHadBuild()
	{
		return StoreManager.GetStore<WildBuffBuildStore>()[OnGetCollectWorldId()] != null;
	}

	public int OnGetBuffBuildId()
	{
		int num = 0;
		if (CurData != null)
		{
			return CurData.BuildId;
		}
		int buildGroupId = OnGetBuffBuildGroupId();
		int level = 1;
		return TDHomeBuildingBuffWorldTable.GetDataBuildIdByGroupWithLevel(buildGroupId, level);
	}

	public int OnGetNextBuffBuildId()
	{
		if (OnGetIsMaxLevel())
		{
			return 0;
		}
		int buildGroupId = OnGetBuffBuildGroupId();
		int level = OnGetBuildLevel() + 1;
		return TDHomeBuildingBuffWorldTable.GetDataBuildIdByGroupWithLevel(buildGroupId, level);
	}

	public int OnGetBuffBuildGroupId()
	{
		int num = OnGetCollectWorldId();
		if (num <= 0)
		{
			return 0;
		}
		TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(num);
		if (data == null)
		{
			return 0;
		}
		return data.groupId;
	}

	public int OnGetCollectWorldId()
	{
		if (m_CollotionWorld > 0)
		{
			return m_CollotionWorld;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		TDWorldmap data = TDWorldmapTable.GetData(WorldMapId, curWorldId);
		if (data == null)
		{
			return 0;
		}
		m_CollotionWorld = data.expandId;
		return m_CollotionWorld;
	}

	public void OnReqCreatBuffBuild()
	{
		int u = OnGetCollectWorldId();
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)u;
		NetManager.SendMessage(CSProtoIDType.CSProtoCreatBuffBuild, cSUint);
	}

	public void OnReqUpBuffBuild()
	{
		int u = OnGetCollectWorldId();
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)u;
		NetManager.SendMessage(CSProtoIDType.CSProtoCreatBuffBuild, cSUint);
	}

	protected override void OnDispose(VarList varlist = null)
	{
		base.OnDispose(varlist);
		m_CollotionWorld = 0;
	}
}
