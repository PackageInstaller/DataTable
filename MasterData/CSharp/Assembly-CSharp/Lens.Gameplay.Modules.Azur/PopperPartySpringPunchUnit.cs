using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartySpringPunchUnit : WorldUnit, IUnitUpdate, IUnitBaseUpdate<IUnitUpdate>, IWorldUnitUpdateOwner
{
	private long m_GameStartTime;

	private float m_OnceTimeMS = 10000f;

	private PlayableDirector m_Director;

	private WorldEntity m_Entity;

	private float m_CurProgress;

	bool IUnitUpdate.FollowOwnerUpdateLod => false;

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!(null == m_Director))
		{
			float num = (float)((TimeUtility.NowMillisecond - (double)m_GameStartTime) / (double)m_OnceTimeMS);
			if (num >= m_CurProgress + 1f)
			{
				m_CurProgress = num;
				m_Director.time = 0.0;
				m_Director.Evaluate();
				m_Director.Play();
				m_Entity.worldData.popperPartyProperty.isPlayingPunch = true;
			}
		}
	}

	private void OnStoped(PlayableDirector obj)
	{
		if (m_Entity != null && m_Entity.IsValid())
		{
			m_Entity.worldData.popperPartyProperty.isPlayingPunch = false;
		}
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		if (worldInstance is WorldEntity worldEntity)
		{
			m_Entity = worldEntity;
			worldEntity.worldData.InitPopperPartyProperty();
			m_Director = worldEntity.GetTransform().GetComponentInChildren<PlayableDirector>();
			m_Director.time = 0.0;
			m_Director.Evaluate();
			m_Director.stopped -= OnStoped;
			m_Director.stopped += OnStoped;
			m_GameStartTime = AzurWorld.popperPartyMgr.GetGameStartTime();
			m_CurProgress = (float)((TimeUtility.NowMillisecond - (double)m_GameStartTime) / (double)m_OnceTimeMS);
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		base.OnDispose(varlist);
		if (null != m_Director)
		{
			m_Director.stopped -= OnStoped;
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
