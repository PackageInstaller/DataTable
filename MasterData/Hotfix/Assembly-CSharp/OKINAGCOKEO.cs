using UnityEngine;

internal struct OKINAGCOKEO(Vector3 KEEEHFNDALF, Vector3 IJJEHCKPCJO, Vector3 POFGIHJHKGH, float GNPBLFGJKDM)
{
	public Vector3 KEEEHFNDALF = KEEEHFNDALF;

	public Vector3 IJJEHCKPCJO = IJJEHCKPCJO;

	public Vector3 POFGIHJHKGH = POFGIHJHKGH;

	public float GNPBLFGJKDM = GNPBLFGJKDM;

	public Vector2 EEGBJGGJCHI()
	{
		return new Vector2((Mathf.Abs(IJJEHCKPCJO.x) + Mathf.Abs(POFGIHJHKGH.x)) * 0.5f, (Mathf.Abs(IJJEHCKPCJO.z) + Mathf.Abs(POFGIHJHKGH.z)) * 0.5f);
	}

	public Vector2 ECKIIOJOJLF(Vector3 NMKNAJPAIIM)
	{
		Vector3 lhs = NMKNAJPAIIM - KEEEHFNDALF;
		float num = Mathf.Max(1E-07f, IJJEHCKPCJO.sqrMagnitude);
		float num2 = Mathf.Max(1E-07f, POFGIHJHKGH.sqrMagnitude);
		return new Vector2(Vector3.Dot(lhs, IJJEHCKPCJO) / num, Vector3.Dot(lhs, POFGIHJHKGH) / num2);
	}

	public Vector2Int DNEGEDNKGLB(Vector3 NMKNAJPAIIM)
	{
		Vector2 vector = ECKIIOJOJLF(NMKNAJPAIIM);
		return new Vector2Int(Mathf.RoundToInt(vector.x), Mathf.RoundToInt(vector.y));
	}

	public Vector3 ECODGCKNFCL(float FABHKIENPEK, float LMBGELDDLDF, float IIDLNHFNHMB)
	{
		Vector3 result = KEEEHFNDALF + IJJEHCKPCJO * FABHKIENPEK + POFGIHJHKGH * LMBGELDDLDF;
		result.y = IIDLNHFNHMB;
		return result;
	}
}
