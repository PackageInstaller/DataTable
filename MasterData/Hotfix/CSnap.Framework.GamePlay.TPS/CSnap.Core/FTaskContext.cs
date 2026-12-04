using CSnap.Gameplay;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using NodeCanvas.Framework;

namespace CSnap.Core;

public struct FTaskContext
{
	public EntityActor EntityActor { get; private set; }

	public World AttachedEntityWorld => EntityActor.World;

	public Entity OwnerEntity => EntityActor.OwnerEntity;

	public INavigationAgent Agent => EntityActor as INavigationAgent;

	public ITransformView ViewProxy => EntityActor as ITransformView;

	public ITransformView CharacterControllerProxy => EntityActor as ITransformView;

	public IPerceptionProxy PerceptionProxy => EntityActor as IPerceptionProxy;

	public IController Controller => EntityActor as IController;

	public IAnimCommand AnimCommand => EntityActor as IAnimCommand;

	public IControllerExtend ControllerExtend => EntityActor as IControllerExtend;

	public IBrain Brain => (EntityActor as IBrainGetter)?.GetIBrain();

	public IAISkillCaster SkillCaster => EntityActor as IAISkillCaster;

	public IAIAbilityCaster AbilityCaster => EntityActor as IAIAbilityCaster;

	public IMessageSystem MessageSystem => AttachedEntityWorld.GetService<IMessageSystem>("MessageService");

	public IAICommand AICommand => EntityActor as IAICommand;

	public FTaskContext(GraphOwner graphOwner)
	{
		EntityActor = graphOwner.GetComponent<EntityActor>();
	}

	public void Clear()
	{
		EntityActor = null;
	}
}
