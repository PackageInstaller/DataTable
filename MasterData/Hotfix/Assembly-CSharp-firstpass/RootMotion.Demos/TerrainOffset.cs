using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class TerrainOffset : MonoBehaviour
{
	public AimIK aimIK;

	public Vector3 raycastOffset = new Vector3(0f, 2f, 1.5f);

	public LayerMask raycastLayers;

	public float min = -2f;

	public float max = 2f;

	public float lerpSpeed = 10f;

	private RaycastHit HCAMKFEPJJI;

	private Vector3 MKEMAJFGGCH;

	private Vector3 FPBNKNCLCIG(Vector3 NMKNAJPAIIM)
	{
		Debug.DrawRay(NMKNAJPAIIM, Vector3.down * raycastOffset.y * 2f, Color.green);
		if (Physics.Raycast(NMKNAJPAIIM, Vector3.down, out HCAMKFEPJJI, raycastOffset.y * 2f))
		{
			return Mathf.Clamp(HCAMKFEPJJI.point.y - transform.position.y, min, max) * Vector3.up;
		}
		return Vector3.zero;
	}

	private void LateUpdate()
	{
		Vector3 vector = transform.rotation * raycastOffset;
		Vector3 b = FPBNKNCLCIG(transform.position + vector);
		MKEMAJFGGCH = Vector3.Lerp(MKEMAJFGGCH, b, Time.deltaTime * lerpSpeed);
		Vector3 vector2 = transform.position + new Vector3(vector.x, 0f, vector.z);
		aimIK.solver.transform.LookAt(vector2);
		aimIK.solver.IKPosition = vector2 + MKEMAJFGGCH;
	}
}
