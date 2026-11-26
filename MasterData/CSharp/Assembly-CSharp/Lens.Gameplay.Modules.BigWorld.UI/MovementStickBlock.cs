using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class MovementStickBlock : MonoBehaviour, IBlock
{
	public LJoystick movementJoystick;

	public GameObject controlRing;

	private Vector3 m_currentVector;

	private float m_curMagitude;

	private bool isMoving;

	void IBlock.Initialize()
	{
	}

	public void OnStart()
	{
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
	}

	void IBlock.Dispose()
	{
	}
}
