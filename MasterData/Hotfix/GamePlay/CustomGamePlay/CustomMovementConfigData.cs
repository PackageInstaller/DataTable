using System;

namespace CustomGamePlay;

[Serializable]
public class CustomMovementConfigData
{
	public byte eMoveState;

	public bool isAdditiveMove;

	public virtual void Reset()
	{
	}
}
