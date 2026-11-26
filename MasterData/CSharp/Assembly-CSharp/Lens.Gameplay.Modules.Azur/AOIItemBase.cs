using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using NativeTrees;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class AOIItemBase : IAOIItem, IClass
{
	protected int m_ResetTimes;

	protected int m_sID;

	protected bool m_Inited;

	protected AOIBaseInfo m_AOIBaseInfo;

	protected WorldInstanceCreationData m_UserData;

	protected EAOILevel m_AOILevel = EAOILevel.None;

	private EAOILevel m_RealAOILevel = EAOILevel.None;

	protected EAOIOutOfRangeReason m_OutOfRangeReason = EAOIOutOfRangeReason.None;

	protected bool m_IgnoreRangeCheck;

	protected bool m_IgnoreHeight;

	protected bool m_IgnoreView;

	protected int m_HeightDist;

	private bool m_IsBlockByCond;

	private bool m_IsInRange;

	private bool m_InBattle;

	private AOIItemAppearCond m_AppearCond;

	private AOIItemUserLodComp m_UserLodComp;

	private EAOIItemBusinessShowReason m_BusinessShowReason;

	protected int m_EntityID;

	protected float m_Dist2D;

	protected float m_Dist3D;

	protected float m_CamDist2D;

	protected float m_CamDist3D;

	protected float m_EffectDist2D = -1f;

	protected bool m_InViewCone;

	protected float m_ViewAngleDeg;

	protected AABB2D m_Bounds;

	private EAOILogicType m_LogicType;

	protected EAOIItemCreateSource m_CreateSource;

	private float? m_PrepareDestroyTime;

	protected EAOICheckType m_CheckType;

	private bool m_ExcludeFlag;

	private int m_KiboEffectRange;

	private int m_ItemEffectRange;

	private bool m_NeedRefreshPos;

	private bool m_SlientPosChange;

	private int m_ParentId;

	private int m_AlwaysRange;

	private List<EffectLODTool> m_EffectLodList = new List<EffectLODTool>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EAOILogicType GetLogicType()
	{
		return m_LogicType;
	}

	public EWorldObjectType GetObjectType()
	{
		return m_UserData.objectType;
	}

	public EAOIItemCreateSource GetCreateSource()
	{
		return m_CreateSource;
	}

	public AOIBaseInfo GetBaseInfo()
	{
		return m_AOIBaseInfo;
	}

	public bool IsIgnore()
	{
		return m_IgnoreRangeCheck;
	}

	public void SetIgnoreView(bool ignoreView)
	{
		m_IgnoreView = ignoreView;
	}

	public bool IsIgnoreView()
	{
		return m_IgnoreView;
	}

	public void SetIgnoreHeight(bool ignore)
	{
		m_IgnoreHeight = ignore;
		WorldAOIMgr.SetIgnoreHeight(m_sID, ignore);
	}

	public void SetInBattle(bool inBattle)
	{
		m_InBattle = inBattle;
	}

	public bool IsInBattle()
	{
		return m_InBattle;
	}

	public void SetHeightDist(int dist)
	{
		m_HeightDist = dist;
		WorldAOIMgr.SetHeightDist(m_sID, dist);
	}

	public bool IgnoreHeight()
	{
		return m_IgnoreHeight;
	}

	public int GetHeightDist()
	{
		return m_HeightDist;
	}

	public bool IsBlockByCond()
	{
		return m_IsBlockByCond;
	}

	public AABB2D GetBounds()
	{
		return m_Bounds;
	}

	public virtual bool IsAlwaysShow()
	{
		return m_AOIBaseInfo.isAlways;
	}

	public virtual bool IsPosChangeItem()
	{
		if (this is IAOIPosChangeItem)
		{
			return true;
		}
		return m_NeedRefreshPos;
	}

	public void SetNeedRefreshPos(bool needRefreshPos)
	{
		m_NeedRefreshPos = needRefreshPos;
		WorldAOIMgr.RefreshPosChangeFlag(m_sID, IsPosChangeItem());
		WorldAOIMgr.RefreshBounds(m_sID, m_Bounds);
	}

	public virtual void RefreshPos()
	{
	}

	public float GetDist2D()
	{
		return m_Dist2D;
	}

	public float GetHeightDelta()
	{
		return WorldAOIMgr.GetPlayerPos().y - m_Bounds.Pos.y;
	}

	public float GetDist3D()
	{
		return m_Dist3D;
	}

	public bool IsInViewCone()
	{
		return m_InViewCone;
	}

	public float GetViewAngleDeg()
	{
		return m_ViewAngleDeg;
	}

	public virtual bool IsDynamic()
	{
		return m_UserData.dynamic;
	}

	public virtual bool IsAddExcludeEnemy()
	{
		return false;
	}

	protected void ResetInRangeStateForRecreate()
	{
		m_IsInRange = false;
		m_RealAOILevel = EAOILevel.None;
		m_PrepareDestroyTime = null;
	}

	public void RefreshDataOnly(EAOILevel level, float dist2D, float dist3D, EAOIOutOfRangeReason reason)
	{
		m_AOILevel = level;
		m_Dist2D = dist2D;
		m_Dist3D = dist3D;
		m_OutOfRangeReason = reason;
		OnDistUpdateChange();
	}

	public void RefreshCamDataOnly(float camDist2D, float camDist3D)
	{
		m_CamDist2D = camDist2D;
		m_CamDist3D = camDist3D;
	}

	public void RefreshViewDataOnly(bool inViewCone, float viewAngleDeg)
	{
		m_InViewCone = inViewCone;
		m_ViewAngleDeg = viewAngleDeg;
	}

	public virtual void RefreshOnDataChange()
	{
		RefreshAOILevel(m_AOILevel);
		OnDistChange();
	}

	private void RefreshAOILevel(EAOILevel aoiLevel)
	{
		using (new ProfilerScopeName("RefreshAOILevel"))
		{
			switch (aoiLevel)
			{
			case EAOILevel.Level_0:
			case EAOILevel.Level_0_1:
			case EAOILevel.Level_0_2:
			case EAOILevel.Level_1:
				using (new ProfilerScopeName("RefreshAOILevel Level_1"))
				{
					if (!IsAppearCondFit())
					{
						if (IsEntityCreated())
						{
							OnItemOutOfRange(EAOIOutOfRangeReason.DirectRemove);
						}
						m_IsBlockByCond = true;
					}
					else if (m_RealAOILevel != aoiLevel)
					{
						m_IsBlockByCond = false;
						EAOILevel realAOILevel = m_RealAOILevel;
						if (m_IsInRange && AOIHelper.IsItemShouldCreateByLevel(realAOILevel))
						{
							OnVisibleAOILevelChange(aoiLevel);
						}
						else if (m_InViewCone || (m_Dist2D < 30f && !m_InViewCone) || IsAlwaysShow() || IsIgnore() || IsIgnoreView())
						{
							m_RealAOILevel = aoiLevel;
							InternalGoInRange();
						}
						m_PrepareDestroyTime = null;
					}
					break;
				}
			case EAOILevel.Level_2:
				using (new ProfilerScopeName("RefreshAOILevel Level_2"))
				{
					m_IsBlockByCond = false;
					if (m_OutOfRangeReason == EAOIOutOfRangeReason.Quality || m_OutOfRangeReason == EAOIOutOfRangeReason.Exclude)
					{
						m_AOILevel = EAOILevel.Level_3;
						RefreshAOILevel(EAOILevel.Level_3);
					}
					else
					{
						if (m_OutOfRangeReason == EAOIOutOfRangeReason.Distance && m_IgnoreRangeCheck)
						{
							break;
						}
						if (m_RealAOILevel == EAOILevel.Level_3)
						{
							CheckForceDestroy();
							break;
						}
						m_RealAOILevel = aoiLevel;
						float num = 0f;
						if (AzurWorld.AOI != null)
						{
							num = DestroyDelayTime();
						}
						bool isFirst = false;
						if (!m_PrepareDestroyTime.HasValue)
						{
							m_PrepareDestroyTime = Time.realtimeSinceStartup;
							isFirst = true;
						}
						float num2 = num - (Time.realtimeSinceStartup - m_PrepareDestroyTime.GetValueOrDefault());
						OnFadeOutUpdate(num2, isFirst);
						if (num2 <= 0f)
						{
							m_AOILevel = EAOILevel.Level_3;
							RefreshAOILevel(EAOILevel.Level_3);
						}
					}
					break;
				}
			case EAOILevel.Level_3:
				using (new ProfilerScopeName("RefreshAOILevel Level_3"))
				{
					m_IsBlockByCond = false;
					if (m_RealAOILevel == EAOILevel.Level_3)
					{
						CheckForceDestroy();
						break;
					}
					OnFadeOutUpdate(0f, isFirst: false);
					if (InternalGoOutOfRange(m_OutOfRangeReason) && !IsEntityCreated())
					{
						m_RealAOILevel = aoiLevel;
						m_PrepareDestroyTime = null;
					}
					break;
				}
			}
		}
	}

	private void CheckForceDestroy()
	{
		if (IsEntityCreated())
		{
			InternalGoOutOfRange(EAOIOutOfRangeReason.DirectRemove);
		}
	}

	protected virtual float DestroyDelayTime()
	{
		return 0f;
	}

	protected virtual void OnFadeOutUpdate(float leftTimeToDestroy, bool isFirst)
	{
	}

	protected virtual void OnDistChange()
	{
	}

	protected virtual void OnDistUpdateChange()
	{
	}

	public virtual bool CanCreate(AABB2D playerBounds)
	{
		return WorldAOIMgr.CanCreate(this, playerBounds);
	}

	public Vector3 GetPos()
	{
		return m_Bounds.Pos;
	}

	public float GetRange()
	{
		return m_Bounds.range;
	}

	public virtual void OnReset()
	{
		m_ResetTimes++;
		if (m_sID == 0)
		{
			MJLog.LogError("[{0}]:OnItemReset MultiTimes [{1}] [{2}]", "AOI_DEBUG", GetType(), m_ResetTimes);
		}
		m_AOILevel = EAOILevel.None;
		m_RealAOILevel = EAOILevel.None;
		m_OutOfRangeReason = EAOIOutOfRangeReason.None;
		InternalGoOutOfRange(EAOIOutOfRangeReason.DirectRemove);
		if (m_AppearCond != null)
		{
			m_AppearCond.OnReset();
			PoolManager.Instance.FastRecycle(m_AppearCond);
			m_AppearCond = null;
		}
		m_CheckType = EAOICheckType.None;
		m_sID = 0;
		m_InBattle = false;
		m_LogicType = EAOILogicType.BriefItem;
		m_CreateSource = EAOIItemCreateSource.Unknown;
		m_Bounds = default;
		m_Inited = false;
		m_IgnoreRangeCheck = false;
		m_EntityID = 0;
		m_Dist2D = 0f;
		m_Dist3D = 0f;
		m_CamDist2D = 0f;
		m_CamDist3D = 0f;
		m_EffectDist2D = -1f;
		m_PrepareDestroyTime = null;
		m_IsBlockByCond = false;
		m_IsInRange = false;
		m_IgnoreHeight = false;
		m_HeightDist = 0;
		m_EffectLodList.Clear();
		m_InViewCone = false;
		m_ViewAngleDeg = 0f;
		m_ExcludeFlag = false;
		m_BusinessShowReason = EAOIItemBusinessShowReason.None;
		m_KiboEffectRange = 0;
		m_ItemEffectRange = 0;
		m_NeedRefreshPos = false;
		m_SlientPosChange = false;
		m_ParentId = 0;
	}

	public void RefreshEffectDist(bool isEntityLoaded = true)
	{
		if (m_LogicType != EAOILogicType.Enemy && m_LogicType != EAOILogicType.Npc && m_LogicType != EAOILogicType.Item && m_LogicType != EAOILogicType.PlayableObject)
		{
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(m_EntityID);
		if (entity != null && entity.IsValid())
		{
			entity.entity.AOIDist2D = m_Dist2D;
			entity.entity.AOIDist3D = m_Dist3D;
			float effectCullingDistance;
			if (m_AOIBaseInfo.isAlways)
			{
				m_EffectDist2D = m_AlwaysRange;
			}
			else if (TryGetEffectCullingDistance(out effectCullingDistance))
			{
				m_EffectDist2D = effectCullingDistance;
			}
			else if (m_LogicType == EAOILogicType.Enemy || m_LogicType == EAOILogicType.Npc)
			{
				m_EffectDist2D = m_KiboEffectRange;
			}
			else
			{
				m_EffectDist2D = m_ItemEffectRange;
			}
			entity.entity.AOIEffectDist2D = m_EffectDist2D;
		}
	}

	private bool TryGetEffectCullingDistance(out float effectCullingDistance)
	{
		effectCullingDistance = 0f;
		int logicId = GetLogicId();
		if (logicId != 0)
		{
			TDWorldmap data = TDWorldmapTable.GetData(logicId, AzurWorld.Instance.CurWorldId);
			if (data != null && data.expandParams.TryGetValue("effectCullingDistance", out var value) && float.TryParse(value, out effectCullingDistance))
			{
				return true;
			}
		}
		int spawnerId = m_UserData.spawnerId;
		if (m_LogicType == EAOILogicType.Enemy && this is AOIItemEnemy aOIItemEnemy)
		{
			spawnerId = aOIItemEnemy.GetCheckData().spawnerId;
		}
		if (spawnerId == 0)
		{
			return false;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data2 != null && data2.expandParams.TryGetValue("effectCullingDistance", out var value2))
		{
			return float.TryParse(value2, out effectCullingDistance);
		}
		return false;
	}

	public void ShowItemByBusiness(bool show, EAOIItemBusinessShowReason reason, EAOIOutOfRangeReason destroyType)
	{
		if (show)
		{
			Vector3 playerPos = WorldAOIMgr.GetPlayerPos();
			float range = AzurWorld.AOI.RangeGetter.GetAOIVisibleRange();
			AABB2D playerBounds = new AABB2D(playerPos, range);
			if (CanCreate(playerBounds))
			{
				m_BusinessShowReason |= reason;
				InternalGoInRange();
			}
		}
		else
		{
			m_BusinessShowReason &= ~reason;
			InternalGoOutOfRange(destroyType);
		}
	}

	public bool FindEffectBelongEntity(EffectLODTool lodTool)
	{
		if (null == lodTool)
		{
			return false;
		}
		EntityHandle entity = EntityManager.GetEntity(m_EntityID);
		if (entity != null && entity.IsValid())
		{
			Transform rawTransform = entity.entity.transform.GetRawTransform();
			Transform parent = lodTool.transform.parent;
			while (parent != null && parent != rawTransform)
			{
				parent = parent.parent;
			}
			if (parent == rawTransform && !m_EffectLodList.Contains(lodTool))
			{
				m_EffectLodList.Add(lodTool);
				return true;
			}
		}
		return false;
	}

	public int GetEntityID()
	{
		return m_EntityID;
	}

	protected bool IsInAOIRange()
	{
		return m_IsInRange;
	}

	public virtual bool IsEntityCreated()
	{
		return m_EntityID > 0;
	}

	public void InitSID(int sID, EAOILogicType type)
	{
		if (!m_Inited)
		{
			m_LogicType = type;
			m_AOILevel = EAOILevel.None;
			m_Dist2D = 0f;
			m_Dist3D = 0f;
			m_OutOfRangeReason = EAOIOutOfRangeReason.None;
			m_ResetTimes = 0;
			m_sID = sID;
			m_Inited = true;
			m_InViewCone = false;
			m_ViewAngleDeg = 0f;
			m_KiboEffectRange = TDGameTable.QueryInt(ConstType.QIBO_EFFECT_RANGE, 60);
			m_ItemEffectRange = TDGameTable.QueryInt(ConstType.ITEM_EFFECT_RANGE, 60);
		}
	}

	public void SetIgnoreRangeCheck(bool ignore, bool immediateCreate)
	{
		m_IgnoreRangeCheck = ignore;
		if (ignore & immediateCreate)
		{
			m_AOILevel = EAOILevel.Level_0;
			RefreshAOILevel(m_AOILevel);
		}
	}

	public void Init(AOIBaseInfo createData, WorldInstanceCreationData data)
	{
		m_CreateSource = createData.createSource;
		m_AOIBaseInfo = createData;
		m_UserData = data;
		m_AlwaysRange = TDGameTable.QueryInt(ConstType.AOI_ALWAYS_SHOW_RANGE, 1024);
		SetPos(createData.pos);
		if (NeedAppearCond())
		{
			m_AppearCond = PoolManager.Instance.FastGet<AOIItemAppearCond>();
			m_AppearCond.Init(this);
		}
		OnInit();
	}

	public virtual bool NeedLoadedInLoading(List<int> worldMapWhiteList)
	{
		if (worldMapWhiteList == null)
		{
			return false;
		}
		if (worldMapWhiteList.Contains(m_UserData.guid))
		{
			return true;
		}
		return false;
	}

	public virtual int GetLogicId()
	{
		return m_UserData.guid;
	}

	public WorldInstanceCreationData GetUserData()
	{
		return m_UserData;
	}

	public virtual string GetDebugInfo()
	{
		return ToString();
	}

	public void OnGameTimeChange()
	{
		if (m_AppearCond != null)
		{
			m_AppearCond.OnGameTimeChange();
		}
	}

	public EAOILevel GetAOILevel()
	{
		return m_AOILevel;
	}

	public EAOILevel GetRealAOILevel()
	{
		return m_RealAOILevel;
	}

	public bool NeedDestroyCheck()
	{
		return m_AOILevel == EAOILevel.Level_2;
	}

	public virtual bool NeedUpdateInMainThread()
	{
		return false;
	}

	public void SetPos(Vector3 pos, bool internalUpdate = false)
	{
		_ = m_Bounds.Pos;
		m_Bounds = new AABB2D(pos, m_Bounds.range, m_Bounds.Radius);
		if (!internalUpdate)
		{
			WorldAOIMgr.RefreshBounds(m_sID, m_Bounds);
		}
	}

	public void SetAOIRange(float aoiRange)
	{
		m_Bounds = new AABB2D(m_Bounds.Pos, aoiRange, m_Bounds.Radius);
		WorldAOIMgr.RefreshBounds(m_sID, m_Bounds);
	}

	public void SetBounds(Vector3 min, Vector3 max)
	{
		m_Bounds = new AABB2D(min, max, min.y);
		WorldAOIMgr.RefreshBounds(m_sID, m_Bounds);
	}

	public void SetSlientPosChange(bool silent)
	{
		m_SlientPosChange = silent;
	}

	public bool GetSlientPosChange()
	{
		return m_SlientPosChange;
	}

	public bool SetParentId(int parentId)
	{
		if (parentId == m_sID)
		{
			MJLog.LogError("[AOI_DEBUG][Parent] Item cannot be its own parent [{0}]", m_sID, ELogModule.AOI);
			return false;
		}
		if (!WorldAOIMgr.RefreshParentId(m_sID, parentId))
		{
			return false;
		}
		m_ParentId = parentId;
		return true;
	}

	public int GetParentId()
	{
		return m_ParentId;
	}

	public void SetBoxColliderAABB(Vector3 pos, float aoiRange)
	{
		bool flag = false;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_UserData.spawnerId);
		if (data != null)
		{
			TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
			if (data2.IsHasAABBData())
			{
				flag = true;
				float sqrMagnitude = data2.GetAABBMin().sqrMagnitude;
				float sqrMagnitude2 = data2.GetAABBMax().sqrMagnitude;
				float radius = ((sqrMagnitude > sqrMagnitude2) ? Mathf.Sqrt(sqrMagnitude) : Mathf.Sqrt(sqrMagnitude2));
				m_Bounds = new AABB2D(pos, aoiRange, radius);
			}
		}
		if (!flag)
		{
			m_Bounds = new AABB2D(pos, aoiRange);
		}
		WorldAOIMgr.RefreshBounds(m_sID, m_Bounds);
	}

	public void SetCheckType(EAOICheckType checkType)
	{
		m_CheckType = checkType;
	}

	public void SetExcludeFlag(bool exclude)
	{
		m_ExcludeFlag = exclude;
	}

	public bool GetExcludeFlag()
	{
		return m_ExcludeFlag;
	}

	public EAOICheckType GetCheckType()
	{
		return m_CheckType;
	}

	public int GetSID()
	{
		return m_sID;
	}

	private void InternalGoInRange()
	{
		m_IsInRange = true;
		OnItemInRange();
		m_AOIBaseInfo.itemRangeCallbacks?.OnItemGoInRange(this);
	}

	protected bool InternalGoOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		if (destroyType == EAOIOutOfRangeReason.Distance && m_IgnoreRangeCheck)
		{
			return false;
		}
		m_IsInRange = false;
		if (m_AOIBaseInfo.itemRangeCallbacks != null)
		{
			m_AOIBaseInfo.itemRangeCallbacks.OnItemGoOutOfRange(this);
		}
		OnItemOutOfRange(destroyType);
		return true;
	}

	public virtual bool IsAppearCondFit()
	{
		if (m_AppearCond == null)
		{
			return true;
		}
		return m_AppearCond.IsCanCreateCond();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnItemInRange()
	{
	}

	protected virtual void OnVisibleAOILevelChange(EAOILevel level)
	{
	}

	protected virtual void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
	}

	protected virtual bool NeedAppearCond()
	{
		return true;
	}

	protected virtual void TrySetWorldInteractComponentActive(EntityHandle handle, bool active)
	{
		AzurWorld.InteractMgr.TrySetWorldInteractComponentActive(handle, active);
	}

	protected virtual void TryRemoveWorldInteractComponent(EntityHandle handle)
	{
		AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(handle);
	}

	protected virtual void TryAddWorldInteractComponent(EntityHandle handle)
	{
		AzurWorld.InteractMgr.TryAddWorldInteractComponent(handle);
	}
}
