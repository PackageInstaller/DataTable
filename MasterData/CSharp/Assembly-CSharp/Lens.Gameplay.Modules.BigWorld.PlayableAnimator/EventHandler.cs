using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

internal struct EventHandler<T, K>
{
	public int id;

	public int listIndex;

	public bool isSleep;

	public Action<T, K> callback;
}
internal struct EventHandler<T>
{
	public int id;

	public int listIndex;

	public bool isActive;

	public Action<T> callback;
}
internal struct EventHandler
{
	public int id;

	public int listIndex;

	public bool isActive;

	public Action callback;
}
