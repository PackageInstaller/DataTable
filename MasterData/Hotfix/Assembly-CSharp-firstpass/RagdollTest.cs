using MLSpace;
using UnityEngine;

public class RagdollTest : MonoBehaviour
{
	public float force = 10f;

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			IIDNELHEINA(force);
		}
		if (Input.GetMouseButtonDown(1))
		{
			CKIHMNKAPEE(3f * force);
		}
	}

	private void IIDNELHEINA(float IMBDBDFDNLH)
	{
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		int mask = LayerMask.GetMask("Hit", "Ragdoll");
		if (Physics.Raycast(ray, out var hitInfo, 120f, mask))
		{
			BodyColliderScript component = hitInfo.collider.GetComponent<BodyColliderScript>();
			int[] oOPOJIGOBDJ = new int[1] { component.index };
			component.NABAPMAIKPA.GAAKHNOLOFK(oOPOJIGOBDJ, ray.direction * IMBDBDFDNLH);
		}
	}

	private void CKIHMNKAPEE(float IMBDBDFDNLH)
	{
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		int mask = LayerMask.GetMask("Hit", "Ragdoll");
		if (Physics.Raycast(ray, out var hitInfo, 120f, mask))
		{
			BodyColliderScript component = hitInfo.collider.GetComponent<BodyColliderScript>();
			int[] oOPOJIGOBDJ = new int[1] { component.index };
			component.NABAPMAIKPA.FAOPDMGEFMB(oOPOJIGOBDJ, ray.direction * IMBDBDFDNLH);
		}
	}
}
