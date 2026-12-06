using UnityEngine;

public static class JGLAOLPBAMB
{
	public static Vector2 KMAGHDLJADJ(Vector2 HCHCHEPLKCO, Vector2 OEKBDIEELED, Vector2 IBAGNFOHOND, Vector2 GPCDLNDAMNB)
	{
		IBAGNFOHOND += GPCDLNDAMNB;
		OEKBDIEELED = new Vector2(OEKBDIEELED.x % IBAGNFOHOND.x, OEKBDIEELED.y % IBAGNFOHOND.y);
		OEKBDIEELED -= GPCDLNDAMNB * 0.5f;
		Vector4 column = new Vector4(IBAGNFOHOND.x, 0f, 0f, 0f);
		Vector4 column2 = new Vector4(0f, IBAGNFOHOND.y, 0f, 0f);
		Vector4 column3 = new Vector4(0f, 0f, 1f, 0f);
		Vector4 column4 = new Vector4(OEKBDIEELED.x, OEKBDIEELED.y, 0f, 1f);
		Matrix4x4 matrix4x = new Matrix4x4(column, column2, column3, column4);
		Vector3 vector = matrix4x.inverse.MultiplyPoint(HCHCHEPLKCO);
		vector = new Vector2((float)(int)vector.x + 0.5f * (float)KPFEJPDOIFK(vector.x), (float)(int)vector.y + 0.5f * (float)KPFEJPDOIFK(vector.y));
		return matrix4x.MultiplyPoint(vector);
	}

	public static int KPFEJPDOIFK(float ACCGGGPIHAM)
	{
		if (!(ACCGGGPIHAM > 0f))
		{
			return -1;
		}
		return 1;
	}

	public static Vector2Int ECKIIOJOJLF(Vector2 HCHCHEPLKCO, Vector2 BKGPEKNPINF, Vector2 GNPBLFGJKDM, Vector2 HMJFBFPGLEF)
	{
		GNPBLFGJKDM += HMJFBFPGLEF;
		BKGPEKNPINF -= HMJFBFPGLEF * 0.5f;
		Vector4 column = new Vector4(GNPBLFGJKDM.x, 0f, 0f, 0f);
		Vector4 column2 = new Vector4(0f, GNPBLFGJKDM.y, 0f, 0f);
		Vector4 column3 = new Vector4(0f, 0f, 1f, 0f);
		Vector4 column4 = new Vector4(BKGPEKNPINF.x, BKGPEKNPINF.y, 0f, 1f);
		Vector3 vector = new Matrix4x4(column, column2, column3, column4).inverse.MultiplyPoint(HCHCHEPLKCO);
		vector = new Vector2((float)(int)vector.x + 0.5f * (float)KPFEJPDOIFK(vector.x), (float)(int)vector.y + 0.5f * (float)KPFEJPDOIFK(vector.y));
		return new Vector2Int(Mathf.RoundToInt(vector.x - 0.5f), Mathf.RoundToInt(vector.y - 0.5f));
	}

	public static int MIPEEMDCDNB(float ACCGGGPIHAM, float FMDHHEJLPML)
	{
		if (!(ACCGGGPIHAM > FMDHHEJLPML))
		{
			return -1;
		}
		return 1;
	}

	public static Vector2 ECODGCKNFCL(Vector2Int OAIDLDDMEKA, Vector2 OJHPPGBEKEC, Vector2 IBAGNFOHOND, Vector2 GPCDLNDAMNB)
	{
		Vector2 vector = OAIDLDDMEKA + Vector2.one * 0.5f;
		IBAGNFOHOND += GPCDLNDAMNB;
		OJHPPGBEKEC -= GPCDLNDAMNB * 0.5f;
		Vector4 column = new Vector4(IBAGNFOHOND.x, 0f, 0f, 0f);
		Vector4 column2 = new Vector4(0f, IBAGNFOHOND.y, 0f, 0f);
		Vector4 column3 = new Vector4(0f, 0f, 1f, 0f);
		Vector4 column4 = new Vector4(OJHPPGBEKEC.x, OJHPPGBEKEC.y, 0f, 1f);
		return new Matrix4x4(column, column2, column3, column4).MultiplyPoint(vector);
	}
}
