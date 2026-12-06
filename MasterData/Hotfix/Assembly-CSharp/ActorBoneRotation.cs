using UnityEngine;

[DefaultExecutionOrder(9998)]
public class ActorBoneRotation : MonoBehaviour
{
	public Transform Bone;

	private GLPOLCCJPLN MOJCIOMLIOJ;

	private Vector3 GAKOONFKBNN = Vector3.zero;

	public void NCOHBKLJKPN(Transform AJLOLMHNIPN, float MKLGCENPBKL, Vector3 IEELGIJIDAL, AnimationCurve PGOKBCDFBNF)
	{
		Bone = AJLOLMHNIPN;
		MOJCIOMLIOJ = new GLPOLCCJPLN(GAKOONFKBNN, IEELGIJIDAL, MKLGCENPBKL, PGOKBCDFBNF);
	}

	private void LateUpdate()
	{
		if (!(Bone == null) && MOJCIOMLIOJ != null)
		{
			MOJCIOMLIOJ.Update(Time.deltaTime);
			Quaternion localRotation = Bone.localRotation;
			Vector3 vector = (GAKOONFKBNN = MOJCIOMLIOJ.IMBDBDFDNLH);
			Quaternion quaternion = Quaternion.AngleAxis(vector.x, Vector3.right);
			Quaternion quaternion2 = Quaternion.AngleAxis(vector.y, Vector3.up);
			Quaternion quaternion3 = Quaternion.AngleAxis(vector.z, Vector3.forward) * quaternion2 * quaternion;
			Bone.localRotation = localRotation * quaternion3;
		}
	}

	public void Reset()
	{
		Bone = null;
		MOJCIOMLIOJ = null;
		GAKOONFKBNN = Vector3.zero;
	}

	public void NCOHBKLJKPN(Transform AJLOLMHNIPN, float MKLGCENPBKL, Vector3 IEELGIJIDAL, DLKCFCPAFPC PAPJDGEPNMB = DLKCFCPAFPC.linear)
	{
		Bone = AJLOLMHNIPN;
		MOJCIOMLIOJ = new GLPOLCCJPLN(GAKOONFKBNN, IEELGIJIDAL, MKLGCENPBKL, PAPJDGEPNMB);
	}
}
