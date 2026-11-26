using UnityEngine;

namespace Lens.Gameplay.Managers;

public class SetterLinker<T>
{
	public static ISetterLink<T> Default { get; set; }

	static SetterLinker()
	{
		SetterLinker<GameObject>.Default = new GameObjectSetterLink();
		SetterLinker<Behaviour>.Default = new BehaviourSetterLink();
		SetterLinker<Renderer>.Default = new RendererSetterLink();
	}
}
