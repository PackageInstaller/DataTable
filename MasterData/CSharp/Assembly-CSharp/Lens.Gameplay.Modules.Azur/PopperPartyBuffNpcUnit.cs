using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public abstract class PopperPartyBuffNpcUnit : WorldNpc, IUnitUpdate, IUnitBaseUpdate<IUnitUpdate>, IWorldUnitUpdateOwner
{
	protected long m_GameStartTime;

	protected EntityHandle m_entityHandle;

	protected int m_ExpandId;

	protected WorldEntity m_Entity;

	protected float m_OnceTimeMS = 20000f;

	protected float m_ShowTimeMS = 10000f;

	protected double m_ClearFlagTime;

	protected bool m_IsShowing;

	protected IPopperPartyBuffEffectUnit m_EffectUnit;

	bool IUnitUpdate.FollowOwnerUpdateLod => false;

	protected abstract IPopperPartyBuffEffectUnit GetBuffEffectUnit(int expandId);

	protected abstract string GetAnimName();

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_Entity == null)
		{
			return;
		}
		if (m_EffectUnit == null)
		{
			m_EffectUnit = GetBuffEffectUnit(m_ExpandId);
			if (m_EffectUnit == null)
			{
				return;
			}
		}
		bool flag = (float)((TimeUtility.NowMillisecond - (double)m_GameStartTime) / (double)m_OnceTimeMS) % 1f * m_OnceTimeMS < m_ShowTimeMS;
		if (flag != m_IsShowing)
		{
			m_IsShowing = flag;
			if (flag)
			{
				string animName = GetAnimName();
				m_Entity.PlayPerformAnim(animName, 1f, hideHud: false, needAutoStop: true);
			}
			m_EffectUnit.SetState(flag);
		}
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		if (worldInstance is WorldEntity worldEntity)
		{
			m_EffectUnit = GetBuffEffectUnit(m_ExpandId = worldEntity.worldData.GetWorldObjConfig().expandId);
			m_Entity = worldEntity;
			m_GameStartTime = AzurWorld.popperPartyMgr.GetGameStartTime();
			m_entityHandle = worldEntity.BindHandle;
			OnUpdate(0f);
		}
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
