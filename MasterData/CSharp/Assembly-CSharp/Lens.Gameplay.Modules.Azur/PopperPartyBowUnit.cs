using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartyBowUnit : WorldUnit, IUnitUpdate, IUnitBaseUpdate<IUnitUpdate>, IWorldUnitUpdateOwner
{
	private long m_GameStartTime;

	private Transform m_Root;

	private EntityHandle m_entityHandle;

	bool IUnitUpdate.FollowOwnerUpdateLod => false;

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		PopperPartyProperty popperPartyProperty = m_entityHandle?.GetEntity<WorldEntity>()?.worldData.popperPartyProperty;
		if (!(null == m_Root) && popperPartyProperty != null && popperPartyProperty.InBowCd && !(TimeUtility.NowMillisecond - popperPartyProperty.BowCdTime < (double)popperPartyProperty.BowCd))
		{
			popperPartyProperty.SetBowCdState(value: false);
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
			m_entityHandle = worldEntity.BindHandle;
			worldEntity.worldData.InitPopperPartyProperty();
			worldEntity.worldData.popperPartyProperty?.SetBowCd(20000);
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
