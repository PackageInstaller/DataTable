using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartyRotatingFanUnit : WorldUnit, IUnitUpdate, IUnitBaseUpdate<IUnitUpdate>, IWorldUnitUpdateOwner
{
	private long m_GameStartTime;

	private Transform m_Root;

	private Quaternion m_Rot = Quaternion.identity;

	private float m_RotAngle = 60f;

	private float m_RotTimeMS = 1000f;

	bool IUnitUpdate.FollowOwnerUpdateLod => false;

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!(null == m_Root))
		{
			float z = Mathf.Repeat((float)((TimeUtility.NowMillisecond - (double)m_GameStartTime) / (double)m_RotTimeMS) * m_RotAngle, 360f);
			m_Root.localRotation = Quaternion.Euler(0f, 0f, z);
		}
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		if (worldInstance is WorldEntity worldEntity)
		{
			PlayableDirector componentInChildren = worldEntity.GetTransform().GetComponentInChildren<PlayableDirector>();
			if (null != componentInChildren)
			{
				componentInChildren.enabled = false;
			}
			m_GameStartTime = AzurWorld.popperPartyMgr.GetGameStartTime();
			m_Root = worldEntity.GetTransform().Find("[Assets]/[GPO]/[Puzzle]");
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
