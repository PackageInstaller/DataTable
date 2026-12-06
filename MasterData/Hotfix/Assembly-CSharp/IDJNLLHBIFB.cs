using UnityEngine;

public struct IDJNLLHBIFB : HAJKBPMKPKJ
{
	private Vector3 GPAMMKPMLML;

	public void ANAKHIOHHFB(NOIBENINIII GEEIOAEFEIG)
	{
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;
		Transform transform = GEEIOAEFEIG.DIMLPEDMIBI.FMFKPIGFEJD;
		Vector3 up = transform.up;
		Vector3 position = transform.position;
		Ray ray = camera.ScreenPointToRay(GPAMMKPMLML);
		Plane plane = new Plane(up, position);
		float num = 0.5f;
		Vector3 vector;
		if (plane.Raycast(ray, out var enter) && enter > 0f && !float.IsNaN(enter) && !float.IsInfinity(enter))
		{
			vector = ray.GetPoint(enter);
		}
		else
		{
			Vector3 vector2 = Vector3.ProjectOnPlane(ray.direction, up);
			if (vector2.sqrMagnitude < 1E-06f)
			{
				vector2 = Vector3.ProjectOnPlane(transform.forward, up);
			}
			vector2.Normalize();
			vector = position + vector2 * num;
		}
		Vector3 vector3 = Vector3.ProjectOnPlane(vector - position, up);
		Vector3 normalized;
		if (vector3.sqrMagnitude >= num * num)
		{
			normalized = vector3.normalized;
		}
		else
		{
			Vector3 vector4 = Vector3.ProjectOnPlane(ray.direction, up);
			if (vector4.sqrMagnitude < 1E-06f)
			{
				vector4 = Vector3.ProjectOnPlane(transform.forward, up);
			}
			normalized = vector4.normalized;
			vector = position + normalized * num;
		}
		GEEIOAEFEIG.HPMHAMDGPII.JMPFMEIHELG.KJKLIJABDBG("MouseHitPointKey", vector);
		GEEIOAEFEIG.HPMHAMDGPII.JMPFMEIHELG.KJKLIJABDBG("MouseDirectionKey", normalized);
		GEEIOAEFEIG.HPMHAMDGPII.JMPFMEIHELG.NDAOGGFFPGD("InputForwardKey", new Vector2(normalized.x, normalized.z));
	}

	public IDJNLLHBIFB(Vector3 GPAMMKPMLML)
	{
		this.GPAMMKPMLML = GPAMMKPMLML;
	}

	public bool AGLNCOHJFDO(NOIBENINIII GEEIOAEFEIG)
	{
		return true;
	}
}
