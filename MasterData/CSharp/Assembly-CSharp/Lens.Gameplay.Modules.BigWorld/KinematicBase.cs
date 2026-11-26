using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[RequireComponent(typeof(Rigidbody))]
public abstract class KinematicBase : MonoBehaviour
{
	public enum MoveMode
	{
		One,
		PingPong,
		OneInching,
		MoveProvider
	}

	protected Rigidbody p_rigidbody;

	private void Awake()
	{
		if (TryGetComponent<Rigidbody>(out p_rigidbody))
		{
			p_rigidbody.isKinematic = true;
		}
	}

	private void OnDisable()
	{
		OnReset();
	}

	private void OnDestroy()
	{
		OnReset();
	}

	protected void UpdatePosition(Vector3 pos)
	{
		p_rigidbody.position = pos;
		transform.position = pos;
	}

	protected void UpdateRotation(Quaternion qua)
	{
		p_rigidbody.rotation = qua;
		transform.rotation = qua;
	}

	protected void UpdatePositionAndRotation(Vector3 pos, Quaternion qua)
	{
		p_rigidbody.rotation = qua;
		p_rigidbody.position = pos;
		transform.SetPositionAndRotation(pos, qua);
	}

	public void Init(MoveMode moveMode)
	{
		OnInit(moveMode);
	}

	public void Init(float speed, Vector3 startPos, Vector3 endPos, MoveMode moveMode)
	{
		OnInit(speed, startPos, endPos, moveMode);
	}

	public void Init(VehicleEventData data, MoveMode moveMode)
	{
		OnInit(data, moveMode);
	}

	public void Play(Action endCb)
	{
		OnPlay(endCb);
	}

	public void SetPos()
	{
		OnSetPos();
	}

	protected virtual void OnInit(MoveMode moveMode)
	{
	}

	protected virtual void OnInit(float speed, Vector3 startPos, Vector3 endPos, MoveMode moveMode)
	{
	}

	protected virtual void OnInit(VehicleEventData data, MoveMode moveMode)
	{
	}

	protected virtual void OnPlay(Action endCb)
	{
	}

	protected virtual void OnSetPos()
	{
	}

	public abstract void Init();

	public abstract void BeforeUpdate();

	protected virtual void OnReset()
	{
	}
}
