using System.Collections.Generic;
using UnityEngine;

namespace com.csnap.framework.Vehicle;

public class VehicleInfo : MonoBehaviour
{
	public List<AxleInfo> axleInfos;

	public float maxMotorTorque;

	public float maxSteeringAngle;

	public float maxBreakTorque;

	public Rigidbody rb;

	public float tireRadius = 6f;

	public float wheelBase = 1.5f;

	public float tread = 2.55f;

	public float steeringInput;

	public float motorInput;

	private IAboard parent;

	private void Start()
	{
		parent = GetComponentInParent<IAboard>();
	}

	private void OnTriggerStay(Collider other)
	{
		if (parent != null)
		{
			parent.OnAboardTriggerStay(other);
		}
	}
}
