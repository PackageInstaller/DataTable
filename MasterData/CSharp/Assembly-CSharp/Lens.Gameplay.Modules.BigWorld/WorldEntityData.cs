using System;
using Azur.Gameplay.Config;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldEntityData : AliveData
{
	private int m_worldId;

	private IPropertyVariable m_propertyVariable;

	public string customNavMoveAnim;

	public NewNavMeshAgent navMeshAgent;

	public float navSpeedRatio;

	public Action onNavStart;

	public Action onNavArrive;

	public WorldAlertData alertData;

	public int worldMapId { get; private set; }

	public ulong worldUnitId { get; private set; }

	public int worldId
	{
		get
		{
			if (m_worldId == 0)
			{
				return AzurWorld.Instance.CurWorldId;
			}
			return m_worldId;
		}
	}

	public EWorldBasicType basicType { get; private set; }

	public EWorldObjectType worldType { get; private set; }

	public Vector3 worldScale { get; private set; }

	public int spawnerId { get; private set; }

	public int AIId { get; private set; }

	public int BlueprintId { get; private set; }

	public int fsmId { get; private set; }

	public int CurrentBevTreeID { get; private set; }

	public int CurrentBlueprintID { get; private set; }

	public int CurrentBlueprintRID { get; private set; }

	public int CurrentBevTreeRID { get; protected set; }

	public int CurrentFsmRID { get; protected set; }

	public bool disableGraphAutoStart { get; protected set; }

	public bool dynamic { get; private set; }

	public EAOILevel aoiLevel { get; private set; }

	public WorldTimelineBehavior TimelineBehavior { get; private set; }

	public PerformProperty PerformProperty { get; set; }

	public PopperPartyProperty popperPartyProperty { get; private set; }

	public WorldBindModelContainer BindModelContainer { get; set; }

	public WorldItemController WorldItemContrl { get; set; }

	public int MovementHighLODSource { get; set; }

	public IPropertyVariable PropertyVariable
	{
		get
		{
			if (m_propertyVariable == null)
			{
				m_propertyVariable = ClassManager.Get<DynamicsPropertyData>();
			}
			return m_propertyVariable;
		}
	}

	public bool IsSTPSpecialIdle { get; private set; }

	public bool IsSTPSitting { get; private set; }

	public override void OnReset()
	{
		base.OnReset();
		worldType = EWorldObjectType.None;
		basicType = EWorldBasicType.None;
		worldMapId = 0;
		worldUnitId = 0uL;
		m_worldId = 0;
		spawnerId = 0;
		AIId = 0;
		BlueprintId = 0;
		fsmId = 0;
		CurrentBevTreeID = 0;
		CurrentBlueprintID = 0;
		CurrentBevTreeRID = 0;
		CurrentFsmRID = 0;
		disableGraphAutoStart = false;
		dynamic = false;
		TimelineBehavior = null;
		alertData.Clear();
		ResetNavData();
		bornPos = Vector3.zero;
		bornRot = Quaternion.identity;
		ClassManager.Free(m_propertyVariable);
		m_propertyVariable = null;
		worldScale = Vector3.zero;
		popperPartyProperty?.OnReset();
		if (PerformProperty != null)
		{
			ClassManager.Free(PerformProperty);
			PerformProperty = null;
		}
		if (BindModelContainer != null)
		{
			ClassManager.Free(BindModelContainer);
			BindModelContainer = null;
		}
		WorldItemContrl = null;
		aoiLevel = EAOILevel.None;
		IsSTPSpecialIdle = false;
		IsSTPSitting = false;
		MovementHighLODSource = 0;
		CurrentBlueprintRID = 0;
	}

	public void SetElementPropertyType(int elementType)
	{
		elementProperty.SetElementType(elementType);
	}

	public void SetWorldMapId(int _worldGuid)
	{
		worldMapId = _worldGuid;
	}

	public void SetWorldUnitId(ulong worldUnitId)
	{
		this.worldUnitId = worldUnitId;
	}

	public void SetWorldId(int _worldId)
	{
		m_worldId = ((_worldId == 0) ? AzurWorld.Instance.CurWorldId : _worldId);
	}

	public void SetWorldType(EWorldObjectType _worldType)
	{
		worldType = _worldType;
	}

	public void SetWorldBasicType(EWorldBasicType basicType)
	{
		this.basicType = basicType;
	}

	public virtual void SetSpawnerId(int _spawnerId)
	{
		spawnerId = _spawnerId;
	}

	public void SetAIId(int aiId)
	{
		AIId = aiId;
	}

	public void SetCurrentBevTreeID(int bevTreeID)
	{
		CurrentBevTreeID = bevTreeID;
	}

	public void SetCurrentBevTreeOwnerRID(int bevTreeRid)
	{
		CurrentBevTreeRID = bevTreeRid;
	}

	public void SetCurrentBlueprintID(int blueprintID)
	{
		CurrentBlueprintID = blueprintID;
	}

	public void SetCurrentBlueprintRID(int blueprintRID)
	{
		CurrentBlueprintRID = blueprintRID;
	}

	public void SetBlueprintId(int _blueprintId)
	{
		BlueprintId = _blueprintId;
	}

	public void SetFSMId(int _fsmId)
	{
		fsmId = _fsmId;
	}

	public void SetCurrentFSMRid(int fsmRid)
	{
		CurrentFsmRID = fsmRid;
	}

	public void SetDisableGraphAutoStart(bool _disableGraphAutoStart)
	{
		disableGraphAutoStart = _disableGraphAutoStart;
	}

	public void SetWorldTimelineBehavior(WorldTimelineBehavior worldTimelineBehavior)
	{
		TimelineBehavior = worldTimelineBehavior;
	}

	public void SetWorldScale(Vector3 scale)
	{
		worldScale = scale;
	}

	public override Vector3 GetModelScale()
	{
		if (worldScale != Vector3.zero && worldScale.x > 0.01f)
		{
			return worldScale;
		}
		return base.GetModelScale();
	}

	public virtual string GetWorldName()
	{
		return worldMapId.ToString();
	}

	public TDWorldmap GetWorldObjConfig()
	{
		return TDWorldmapTable.GetData(worldMapId, worldId);
	}

	public void SetDynamic(bool _dynamic)
	{
		dynamic = _dynamic;
	}

	public void SetAOILevel(EAOILevel _aoiLevel)
	{
		aoiLevel = _aoiLevel;
	}

	private void ResetNavData()
	{
		onNavArrive = null;
		onNavStart = null;
		if (navMeshAgent != null)
		{
			UnityEngine.Object.DestroyImmediate(navMeshAgent);
			navMeshAgent = null;
		}
		customNavMoveAnim = string.Empty;
		navSpeedRatio = 0f;
		onNavArrive = null;
	}

	protected DynamicsPropertySetting LoadDynamicsPropertyData(string path)
	{
		if (worldMapId == 0)
		{
			return null;
		}
		if (!AssetManager.Instance.HasAsset(path))
		{
			return null;
		}
		DynamicsPropertySetting asset = AssetManager.Instance.LoadAssetSync<DynamicsPropertySetting>(path, EAssetOperationModule.Entity).GetAsset<DynamicsPropertySetting>();
		if (asset != null)
		{
			return asset;
		}
		return null;
	}

	private void SetDynamicsConfigPropertyDataToWorldId(int worldId)
	{
		if (worldId != 0)
		{
			string text = StringTool.Format("Dynamics_{0}.asset", worldId);
			string path = "Config/World/DynamicsDesignConfig/WorldMap/" + text;
			LoadDynamicsPropertyData(path)?.SetToPropertyVariable(PropertyVariable);
		}
		SetSubDynamicsPropertyData();
	}

	protected virtual bool SetSubDynamicsPropertyData()
	{
		return false;
	}

	public void SetIsSTPSpecialIdle(bool isSTPSpecialIdle)
	{
		if (IsSTPSpecialIdle != isSTPSpecialIdle)
		{
			IsSTPSpecialIdle = isSTPSpecialIdle;
		}
	}

	public void SetIsSTPSitting(bool isSTPSitting)
	{
		if (IsSTPSitting != isSTPSitting)
		{
			IsSTPSitting = isSTPSitting;
		}
	}

	public void InitPopperPartyProperty()
	{
		if (popperPartyProperty == null)
		{
			popperPartyProperty = new PopperPartyProperty();
		}
	}

	public bool HasWorldAiSubTree(int subTreeNodeId)
	{
		TDWorldAi data = TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetData(AIId);
		if (data == null)
		{
			return false;
		}
		if (data.TryGetSubTreesValue(subTreeNodeId, out var value) && value > 0)
		{
			return true;
		}
		return false;
	}
}
