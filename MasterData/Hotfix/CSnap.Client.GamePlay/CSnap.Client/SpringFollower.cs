using UnityEngine;

namespace CSnap.Client;

public class SpringFollower
{
	public Transform self;

	public Transform target;

	public Transform modelRoot;

	public Vector3 localPos;

	public Quaternion localRotation;

	[Header("弹簧属性")]
	public float springStrength = 100f;

	public float damping = 10f;

	public float mass = 1f;

	[Header("旋转属性")]
	public float rotationSpringStrength = 10f;

	private Vector3 velocity;

	public SpringFollower(Transform selfTransform, Transform targetTransform, Vector3 localPos, Quaternion localRotation, Transform modelRoot = null)
	{
		self = selfTransform;
		target = targetTransform;
		this.localPos = localPos;
		this.localRotation = localRotation;
		this.modelRoot = modelRoot;
		self.position = target.position + target.rotation * this.localPos;
		self.rotation = target.rotation * this.localRotation;
		velocity = Vector3.zero;
	}

	private Vector3 GetVelocity(Vector3 baseVelocity, Vector3 velocityFactor, Transform characterTransform = null)
	{
		if (characterTransform == null)
		{
			return new Vector3(baseVelocity.x * velocityFactor.x, baseVelocity.y * velocityFactor.y, baseVelocity.z * velocityFactor.z);
		}
		Vector3 vector = characterTransform.InverseTransformDirection(baseVelocity);
		Vector3 direction = new Vector3(vector.x * velocityFactor.x, vector.y * velocityFactor.y, vector.z * velocityFactor.z);
		return characterTransform.TransformDirection(direction);
	}

	public void OnUpdate(Vector3 parentVelocity, Vector3 factor, float dt)
	{
		if (!(target == null) && !(dt <= 0f))
		{
			dt = Mathf.Min(dt, 0.5f);
			float t = 1f - Mathf.Exp((0f - rotationSpringStrength) * dt);
			self.rotation = Quaternion.Slerp(self.rotation, target.rotation * localRotation, t);
			Vector3 vector = target.position + target.rotation * localPos;
			Vector3 vector2 = self.position - vector;
			if (vector2.magnitude > 25f)
			{
				velocity = Vector3.zero;
				self.position = vector;
				return;
			}
			Vector3 vector3 = velocity + GetVelocity(parentVelocity, factor, modelRoot);
			Vector3 vector4 = (0f - springStrength) * vector2;
			Vector3 vector5 = (0f - damping) * vector3;
			Vector3 vector6 = (vector4 + vector5) / mass;
			velocity += vector6 * dt;
			self.position += velocity * dt;
		}
	}
}
