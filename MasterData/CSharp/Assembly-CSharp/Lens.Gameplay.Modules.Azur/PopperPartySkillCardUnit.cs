using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartySkillCardUnit : WorldUnit, IUnitUpdate, IUnitBaseUpdate<IUnitUpdate>, IWorldUnitUpdateOwner
{
	private Vector3 m_GroundPos;

	private bool m_OnEnter;

	private int m_EntityId;

	private SphereRaycast m_CardCollider;

	private EffectPool.EffectHandleRef m_EffectHandle;

	private EffectPool.EffectHandleRef m_EffectEndHandle;

	private ulong m_CoolDown;

	private int m_TimerId;

	private long m_GameStartTime;

	bool IUnitUpdate.FollowOwnerUpdateLod => false;

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		UpdateCollect(deltaTime);
	}

	private void UpdateCollect(float deltaTime)
	{
		if (m_DefaultAOIContainerId <= 0 || AzurWorld.popperPartyMgr.IsPlayerSelfDead())
		{
			return;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid() || !(controllingHeroEntity.entity is AliveEntity))
		{
			return;
		}
		CapsuleCollider mainControlCapsule = AzurWorld.popperPartyMgr.GetMainControlCapsule();
		if (null == mainControlCapsule)
		{
			return;
		}
		CapsuleRaycast capsule = new CapsuleRaycast
		{
			center = mainControlCapsule.transform.TransformPoint(mainControlCapsule.center),
			radius = mainControlCapsule.radius
		};
		float num = Mathf.Max(0f, mainControlCapsule.height / 2f - mainControlCapsule.radius);
		capsule.point1 = mainControlCapsule.transform.TransformPoint(mainControlCapsule.center + Vector3.up * num);
		capsule.point2 = mainControlCapsule.transform.TransformPoint(mainControlCapsule.center + Vector3.down * num);
		if (CollisionUtility.CheckSphereToCapsuleIntersectionDetection(m_CardCollider, capsule))
		{
			if (!m_OnEnter)
			{
				m_OnEnter = true;
				PopperPartyTakeCardReq popperPartyTakeCardReq = ProtoFactory.Get<PopperPartyTakeCardReq>();
				popperPartyTakeCardReq.configId = (uint)WorldMapId;
				NetManager.SendMessage(CSProtoIDType.CSProtoPopperPartyTakeCard, popperPartyTakeCardReq, OnCollect);
			}
		}
		else
		{
			m_OnEnter = false;
		}
	}

	private void OnCollect(int errorcode, object msgdata)
	{
	}

	public void RefreshCard(ulong cooldownTime)
	{
		m_CoolDown = cooldownTime;
		if (cooldownTime != 0)
		{
			RefreshEffect();
			return;
		}
		if (m_TimerId > 0)
		{
			OnFadeOutEnd(0f);
			TimerMgr.instance.Stop(m_TimerId);
			m_TimerId = 0;
		}
		GenAOIObjectData();
	}

	public override bool TryGetAOIObjectCreateData(out AOIBaseInfo aoiCreateData, out WorldInstanceCreationData creationData)
	{
		bool result = base.TryGetAOIObjectCreateData(out aoiCreateData, out creationData);
		float num = TDGameTable.QueryFloat(ConstType.PARTY_CARD_COLLISION_RADIUS, 1.8f);
		Vector3 center = aoiCreateData.pos + new Vector3(0f, num, 0f);
		m_GroundPos = aoiCreateData.pos;
		m_CardCollider = default;
		m_CardCollider.center = center;
		m_CardCollider.radius = num;
		return result;
	}

	public override void CreateAOIOject(ref AOIBaseInfo aoiCreateData, ref WorldInstanceCreationData creationData)
	{
		base.CreateAOIOject(ref aoiCreateData, ref creationData);
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		int num = 0;
		WorldEntity worldEntity = worldInstance as WorldEntity;
		if (worldEntity != null)
		{
			num = worldEntity.data.entityId;
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack("pre_popperparty_paopao");
			if (mediaPack != null && !string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)))
			{
				if (m_EffectHandle.IsValid())
				{
					MJLog.LogError("[PopperParty][SkillCard][OnWorldInstanceCreated][DuplicateCreate][{0}][{1}][{2}]", WorldMapId, m_DefaultAOIContainerId, num, ELogModule.PopperParty);
					EffectManager.FreeEffectHandleRefImmediately(m_EffectHandle);
				}
				m_EffectHandle = EffectManager.GetEffectHandleRef(mediaPack.GetVfxPrefab(0), Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect go, EffectPool.EffectHandleRef effectHandleRef) =>
				{
					go.transform.SetParent(worldEntity.GetTransform());
					go.transform.position = m_GroundPos;
					go.Play();
				});
				m_EffectHandle.effectHandle.RegisterBindEntityHandle(EntityManager.GetEntity(num));
				RefreshEffect();
			}
		}
		m_EntityId = num;
	}

	private void RefreshEffect()
	{
		if (m_EffectHandle.IsValid() && m_CoolDown != 0L)
		{
			m_CoolDown = 0uL;
			EffectManager.FreeEffectHandleRef(m_EffectHandle);
			m_EffectHandle = default;
			m_TimerId = TimerMgr.instance.Once(OnFadeOutEnd, 5f);
		}
	}

	private void OnFadeOutEnd(float deltatime)
	{
		m_TimerId = 0;
		DestroyAOIObject();
	}

	public override bool AutoGenAOIObjectData()
	{
		return false;
	}

	protected override void OnDispose(VarList varlist = null)
	{
		base.OnDispose(varlist);
	}

	public override void DestroyAOIObject()
	{
		EffectManager.FreeEffectHandleRef(m_EffectHandle, -1);
		m_EffectHandle = default;
		base.DestroyAOIObject();
		m_OnEnter = false;
		m_EntityId = 0;
		m_CoolDown = 0uL;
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
