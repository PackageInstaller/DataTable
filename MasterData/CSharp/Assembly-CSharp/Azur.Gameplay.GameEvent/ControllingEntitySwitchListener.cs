using System;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.GameEvent;

public sealed class ControllingEntitySwitchListener
{
	private PlayerHandler _handler;

	private Action<EntityHandle, EntityHandle> _callback;

	private int _heroEntityId = -1;

	public void Bind(Action<EntityHandle, EntityHandle> callback)
	{
		_handler = EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.handler;
		_callback = callback;
		_handler?.onControllingEntitySwitch.Add(_callback);
	}

	public bool UpdateHeroBinding(HeroData heroData)
	{
		int num = heroData?.entityId ?? (-1);
		bool result = _heroEntityId != num;
		_heroEntityId = num;
		return result;
	}

	public void Unbind()
	{
		_handler?.onControllingEntitySwitch.Remove(_callback);
		_handler = null;
		_callback = null;
		_heroEntityId = -1;
	}
}
