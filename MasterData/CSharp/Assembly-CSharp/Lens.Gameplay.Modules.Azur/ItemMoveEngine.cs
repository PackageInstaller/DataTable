using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class ItemMoveEngine : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract void Init(MoveEngineInitData data);

	public void Update(float dTime)
	{
		OnUpdate(dTime);
	}

	protected abstract void OnUpdate(float dTime);

	public abstract Vector3 GetMoveVector(ItemMoveNavigator navigator);

	public virtual bool IsCompleted(ItemMoveNavigator navigator)
	{
		return navigator.IsCompleted();
	}

	public void OnReset()
	{
		Reset();
	}

	protected abstract void Reset();
}
