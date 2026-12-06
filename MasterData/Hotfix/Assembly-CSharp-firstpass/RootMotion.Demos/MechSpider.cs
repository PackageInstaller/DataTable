using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Demos;

public class MechSpider : MonoBehaviour
{
	public LayerMask raycastLayers;

	public float scale = 1f;

	public Transform body;

	public MechSpiderLeg[] legs;

	public float legRotationWeight = 1f;

	public float rootPositionSpeed = 5f;

	public float rootRotationSpeed = 30f;

	public float breatheSpeed = 2f;

	public float breatheMagnitude = 0.2f;

	public float height = 3.5f;

	public float minHeight = 2f;

	public float raycastHeight = 10f;

	public float raycastDistance = 5f;

	[CompilerGenerated]
	private Vector3 GGGMAGCFONK__BackingField;

	private Vector3 HOIOOMJHBJL;

	private Vector3 BNBKKNAEFCM;

	private float NNLIFECKMKM;

	private RaycastHit NKMHDGEEDOE;

	public Vector3 BIMLBBMNGDF
	{
		[CompilerGenerated]
		get
		{
			return GGGMAGCFONK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGGMAGCFONK__BackingField = value;
		}
	}

	private Vector3 INALEPDOMDF()
	{
		Vector3 zero = Vector3.zero;
		float num = 1f / (float)legs.Length;
		for (int i = 0; i < legs.Length; i++)
		{
			zero += legs[i].OPADFCOKLIM * num;
		}
		return zero;
	}

	private void Update()
	{
		BIMLBBMNGDF = (transform.position - HOIOOMJHBJL) / Time.deltaTime;
		HOIOOMJHBJL = transform.position;
		Vector3 toDirection = BNFMOCDNEHC();
		Quaternion quaternion = Quaternion.FromToRotation(transform.up, toDirection);
		transform.rotation = Quaternion.Slerp(transform.rotation, quaternion * transform.rotation, Time.deltaTime * rootRotationSpeed);
		Vector3 vector = Vector3.Project(INALEPDOMDF() + transform.up * height * scale - transform.position, transform.up);
		transform.position += vector * Time.deltaTime * (rootPositionSpeed * scale);
		if (Physics.Raycast(transform.position + transform.up * raycastHeight * scale, -transform.up, out NKMHDGEEDOE, raycastHeight * scale + raycastDistance * scale, raycastLayers))
		{
			NKMHDGEEDOE.distance -= raycastHeight * scale + minHeight * scale;
			if (NKMHDGEEDOE.distance < 0f)
			{
				Vector3 b = transform.position - transform.up * NKMHDGEEDOE.distance;
				transform.position = Vector3.Lerp(transform.position, b, Time.deltaTime * rootPositionSpeed * scale);
			}
		}
		NNLIFECKMKM += Time.deltaTime * breatheSpeed;
		if (NNLIFECKMKM >= (float)Math.PI * 2f)
		{
			NNLIFECKMKM -= (float)Math.PI * 2f;
		}
		float num = Mathf.Sin(NNLIFECKMKM) * breatheMagnitude * scale;
		Vector3 vector2 = transform.up * num;
		body.transform.position = transform.position + vector2;
	}

	private Vector3 BNFMOCDNEHC()
	{
		Vector3 vector = transform.up;
		if (legRotationWeight <= 0f)
		{
			return vector;
		}
		float t = 1f / Mathf.Lerp(legs.Length, 1f, legRotationWeight);
		for (int i = 0; i < legs.Length; i++)
		{
			Vector3 vector2 = legs[i].OPADFCOKLIM - (transform.position - transform.up * height * scale);
			Vector3 normal = transform.up;
			Vector3 tangent = vector2;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			Quaternion b = Quaternion.FromToRotation(tangent, vector2);
			b = Quaternion.Lerp(Quaternion.identity, b, t);
			vector = b * vector;
		}
		return vector;
	}

	private void Start()
	{
		HOIOOMJHBJL = transform.position;
	}
}
