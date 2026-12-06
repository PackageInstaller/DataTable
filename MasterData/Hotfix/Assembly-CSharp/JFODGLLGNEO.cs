using System.Collections.Generic;
using UnityEngine;

public class JFODGLLGNEO
{
	public Vector3 ACEDCBDGEDK;

	public float MICLJJNHJEA;

	public Dictionary<long, HIIFAJBJAPE> DGFKPLFDKBP = new Dictionary<long, HIIFAJBJAPE>();

	public static long HHJCIPNBEAK(int EGCOIJFBDHL, int AMMLMJHEIJE)
	{
		return ((long)EGCOIJFBDHL << 32) | (uint)AMMLMJHEIJE;
	}

	public long MOHODOBNACA(Vector3 MJKKFAGFKPA, out Vector2Int EBPKEEHAMOP)
	{
		EBPKEEHAMOP = BEMIOAOCOKA(MJKKFAGFKPA);
		return HHJCIPNBEAK(EBPKEEHAMOP.x, EBPKEEHAMOP.y);
	}

	public Vector2Int BEMIOAOCOKA(Vector3 MJKKFAGFKPA)
	{
		return new Vector2Int(Mathf.FloorToInt((MJKKFAGFKPA.x - ACEDCBDGEDK.x) / MICLJJNHJEA), Mathf.FloorToInt((MJKKFAGFKPA.z - ACEDCBDGEDK.z) / MICLJJNHJEA));
	}
}
