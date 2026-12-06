using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class HitReactionVRIKTrigger : MonoBehaviour
{
	public HitReactionVRIK hitReaction;

	public float hitForce = 1f;

	private string KECODHNFDEC;

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit hitInfo = default;
			if (Physics.Raycast(ray, out hitInfo, 100f))
			{
				hitReaction.NHMNKCHKFHM(hitInfo.collider, ray.direction * hitForce, hitInfo.point);
				KECODHNFDEC = hitInfo.collider.name;
			}
		}
	}

	private void OnGUI()
	{
		GUILayout.Label("LMB to shoot the Dummy, RMB to rotate the camera.");
		if (KECODHNFDEC != string.Empty)
		{
			GUILayout.Label("Last Bone Hit: " + KECODHNFDEC);
		}
	}
}
