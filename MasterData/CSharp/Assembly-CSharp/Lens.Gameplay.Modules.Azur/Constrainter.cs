using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class Constrainter : IClass
{
	public abstract ItemMoveConst.ConstraintType Type { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract void Reset();

	public abstract Vector3 TickAndGetDisplacement(float delTime);

	public virtual void Init(EntityHandle entity, ConstrainterData data)
	{
	}

	public virtual Vector3 ModifyDisplacement(ItemMoveNavigator navigator, Vector3 displacement, ItemMoveConst.ConstraintStage stage)
	{
		return displacement;
	}

	public virtual Vector3 GetConstraintDisplacement()
	{
		return Vector3.zero;
	}

	public void OnReset()
	{
		Reset();
	}
}
