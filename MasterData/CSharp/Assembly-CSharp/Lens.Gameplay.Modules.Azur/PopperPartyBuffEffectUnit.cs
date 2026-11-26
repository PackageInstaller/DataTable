using Azur.Gameplay.Core;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class PopperPartyBuffEffectUnit : WorldUnit, IPopperPartyBuffEffectUnit, IUnitUpdate, IUnitBaseUpdate<IUnitUpdate>, IWorldUnitUpdateOwner
{
	protected bool m_Show;

	protected float m_InteractRange;

	protected float m_InteractHeight;

	protected WorldEntity m_Entity;

	protected EntityHandle m_EntityHandle;

	protected bool m_IsIn;

	protected int m_WorldMapId;

	bool IUnitUpdate.FollowOwnerUpdateLod => false;

	protected abstract void RefreshState();

	protected abstract void OnWorldEntityCreate();

	protected abstract void OnBuffRangeEnter(bool isIn);

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_Entity == null || !m_Entity.IsValid() || !m_Show)
		{
			return;
		}
		Vector3? vector = EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.transform?.position;
		if (!vector.HasValue)
		{
			return;
		}
		Vector3 position = m_Entity.transform.position;
		float num = vector.Value.y - position.y;
		if (!(num < -0.5f) && !(num > m_InteractHeight))
		{
			bool flag = WorldHelper.IsInRange(vector.Value, position, m_InteractRange);
			if (flag != m_IsIn)
			{
				m_IsIn = flag;
				OnBuffRangeEnter(m_IsIn);
			}
		}
	}

	public void SetState(bool show)
	{
		m_Show = show;
		m_IsIn = false;
		RefreshState();
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		if (worldInstance is WorldEntity worldEntity)
		{
			m_Entity = worldEntity;
			m_EntityHandle = worldEntity.BindHandle;
			m_WorldMapId = worldEntity.worldData.worldMapId;
			OnWorldEntityCreate();
			RefreshState();
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		base.OnDispose(varlist);
		m_Show = false;
		m_InteractRange = 0f;
		m_InteractHeight = 0f;
		m_Entity = null;
		m_IsIn = false;
		m_WorldMapId = 0;
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame();
	}

	void IUnitBaseUpdate<IUnitUpdate>.Update(in UpdateContext context)
	{
		OnUpdate(context.deltaTime);
	}
}
