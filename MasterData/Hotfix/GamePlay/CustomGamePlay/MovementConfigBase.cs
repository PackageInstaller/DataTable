using System;
using UnityEngine;

namespace CustomGamePlay;

public abstract class MovementConfigBase : ScriptableObject, IComparable<MovementConfigBase>
{
	[SerializeField]
	public uint moveConfigID;

	[HideInInspector]
	public uint movementSourceEntityId;

	public ESubMoveState subMoveState;

	public FSMUpdateMode fsmUpdateMode;

	public abstract bool isAdditiveMove { get; }

	[HideInInspector]
	public abstract byte eMoveState { get; }

	public int CompareTo(MovementConfigBase? other)
	{
		if ((object)this == other)
		{
			return 0;
		}
		if ((object)other == null)
		{
			return 1;
		}
		return eMoveState.CompareTo(other.eMoveState);
	}
}
