using System;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public abstract class TriggerFunc : IDisposable
{
	protected WorldTrigger _trigger;

	protected WorldTrigger.Param _param;

	protected Collider _col;

	public virtual void Init(WorldTrigger trigger, WorldTrigger.Param param, Collider col)
	{
		_trigger = trigger;
		_param = param;
		_col = col;
	}

	public abstract void Dispose();

	public abstract void Update();

	public abstract bool CharacterEnter(Character character, Collider other);

	public abstract void CharacterExit(Character character, Collider other);

	public abstract void ColliderEnter(Collider other);

	public abstract void ColliderExit(Collider other);

	protected bool CheckInRing(float circleWidth, int effectAngle, Collider other)
	{
		CapsuleCollider component = _col.GetComponent<CapsuleCollider>();
		if (component == null)
		{
			Debug.LogError("Error, has no CapsuleCollider: " + _col.gameObject.name);
			return false;
		}
		float num = component.radius * _col.transform.lossyScale.x - circleWidth;
		Vector3 vector = GLMisc.FindApproximateCollisionPoint(_col, other);
		if (Vector2.Distance(new Vector2(vector.x, vector.z), new Vector2(_col.transform.position.x, _col.transform.position.z)) < num)
		{
			return false;
		}
		if (effectAngle != 360)
		{
			Vector2 vector2 = new Vector2(vector.x, vector.z) - new Vector2(_col.transform.position.x, _col.transform.position.z);
			vector2.Normalize();
			Vector3 vector3 = _col.transform.rotation * Vector3.forward;
			Vector2 normalized = new Vector2(vector3.x, vector3.z).normalized;
			if (Mathf.Abs(Vector2.SignedAngle(vector2, normalized)) > (float)effectAngle / 2f)
			{
				return false;
			}
		}
		return true;
	}
}
