using UnityEngine;

internal struct GOMPKAKEGOL
{
	public uint JMDOGCNAFMP;

	public Vector2 LNCPGHKBIDB;

	public Vector2 IOAHDOMAJCD;

	public string JEJNADDGAPN;

	public bool HINKHPHGKJN;

	public float HILCOLJHMNG;

	public float EDLKPEIPPIG;

	public float DOLOKNHEMDK;

	public float MFBCNFCGABP;

	public Vector2 AICHLLLHMPC(Vector3 MJKKFAGFKPA)
	{
		float value = Mathf.InverseLerp(LNCPGHKBIDB.x, LNCPGHKBIDB.x + IOAHDOMAJCD.x, MJKKFAGFKPA.x);
		return new Vector2(y: Mathf.Clamp01(Mathf.InverseLerp(LNCPGHKBIDB.y, LNCPGHKBIDB.y + IOAHDOMAJCD.y, MJKKFAGFKPA.z)), x: Mathf.Clamp01(value));
	}
}
