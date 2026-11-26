using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldPlayAnimationHandlerFactory
{
	private EntityHandle m_EntityHandle;

	private int m_RandomHandlerID;

	public void Init(EntityHandle owner)
	{
		m_EntityHandle = owner;
	}

	public BaseWorldPlayAnimationHandler CreateAnimationHandler(string animName)
	{
		WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
		if (HasLoopAnimation(animName))
		{
			WorldPlayLoopAnimationHandler worldPlayLoopAnimationHandler = ClassManager.Get<WorldPlayLoopAnimationHandler>();
			worldPlayLoopAnimationHandler.Init(entity, ++m_RandomHandlerID);
			return worldPlayLoopAnimationHandler;
		}
		if (entity.data.animator.HasState(animName))
		{
			WorldPlayOnceAnimationHandler worldPlayOnceAnimationHandler = ClassManager.Get<WorldPlayOnceAnimationHandler>();
			worldPlayOnceAnimationHandler.Init(entity, ++m_RandomHandlerID);
			return worldPlayOnceAnimationHandler;
		}
		return null;
	}

	public void RecycleAnimationHandler(BaseWorldPlayAnimationHandler handler)
	{
		ClassManager.Free(handler);
	}

	private bool HasLoopAnimation(string animName)
	{
		return m_EntityHandle.GetEntity<WorldEntity>().data.animator.HasState(WorldAnimationConst.GetLoopName(animName));
	}
}
