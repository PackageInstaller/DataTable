using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PoperPartyCircleMoveUnit : WorldNpc, IUnitUpdate, IUnitBaseUpdate<IUnitUpdate>, IWorldUnitUpdateOwner
{
	protected long m_GameStartTime;

	protected EntityHandle m_entityHandle;

	protected WorldEntity m_Entity;

	protected float m_OnceTimeMS = 3000f;

	protected Vector3 m_CircleCenter;

	protected float m_CircleRadius = 4f;

	bool IUnitUpdate.FollowOwnerUpdateLod => false;

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_Entity != null)
		{
			float phase = (float)((TimeUtility.NowMillisecond - (double)m_GameStartTime) % (double)m_OnceTimeMS) / m_OnceTimeMS;
			UpdatePositionWithCircle(phase);
		}
	}

	protected void UpdatePositionWithCircle(float phase)
	{
		float f = phase * MathF.PI * 2f;
		Vector3 circleCenter = m_CircleCenter;
		circleCenter.x += m_CircleRadius * Mathf.Cos(f);
		circleCenter.z += m_CircleRadius * Mathf.Sin(f);
		if (m_Entity.data != null)
		{
			m_Entity.SetPosition(circleCenter);
			Vector3 forward = new Vector3(0f - Mathf.Sin(f), 0f, Mathf.Cos(f));
			m_Entity.SetRotation(Quaternion.LookRotation(forward));
			m_Entity.SafeSetPosition(circleCenter, forceMovement: true);
		}
	}

	protected string GetWorldmapPositionAndRadius(WorldEntity entity)
	{
		TDWorldmap worldObjConfig = entity.worldData.GetWorldObjConfig();
		if (worldObjConfig.position != null && worldObjConfig.position.Count >= 3)
		{
			m_CircleCenter = new Vector3(worldObjConfig.position.get_Item(0), worldObjConfig.position.get_Item(1), worldObjConfig.position.get_Item(2));
		}
		return $"{m_CircleCenter.x}|{m_CircleCenter.y}|{m_CircleCenter.z}|{m_CircleRadius}";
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
