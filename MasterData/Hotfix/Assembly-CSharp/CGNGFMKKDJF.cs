using System.Collections.Generic;
using UnityEngine;

public class CGNGFMKKDJF
{
	private const int ICAHFGCPIAE = 2;

	public CGNGFMKKDJF()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static List<Vector3> HAFLGBCMHID(List<Vector3> MGGAMAAKFEI, int BKBMDBHPAOA, int OLPFNENJJLB)
	{
		int num = MGGAMAAKFEI.Count - BKBMDBHPAOA;
		if (num <= 2)
		{
			return MGGAMAAKFEI;
		}
		if (num % 2 == 1 || num <= 3)
		{
			HEPFABHPKDN(1, ref MGGAMAAKFEI, BKBMDBHPAOA);
		}
		List<Vector3> MGGAMAAKFEI2 = new List<Vector3>();
		for (int i = BKBMDBHPAOA; i < MGGAMAAKFEI.Count - 2 - 1; i += 2)
		{
			MGGAMAAKFEI2.AddRange(AJIEGCLAABE(MGGAMAAKFEI.get_Item(i), MGGAMAAKFEI.get_Item(i + 1), MGGAMAAKFEI.get_Item(i + 2), MGGAMAAKFEI.get_Item(i + 3), OLPFNENJJLB));
			if (i != 0)
			{
				OMPKOCJAIOG(ref MGGAMAAKFEI2, MGGAMAAKFEI2.Count - OLPFNENJJLB);
			}
		}
		return MGGAMAAKFEI2;
	}

	public static Vector3 IJEKIIFDKPN(Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE, Vector3 GLNHIDAOGFN, float GIANBBJADPH)
	{
		GIANBBJADPH = Mathf.Clamp01(GIANBBJADPH);
		Vector3 vector = Mathf.Pow(1f - GIANBBJADPH, 2f) * DHJCDCCAMOA;
		Vector3 vector2 = 2f * (1f - GIANBBJADPH) * GIANBBJADPH * MMDAOCFNNBE;
		Vector3 vector3 = Mathf.Pow(GIANBBJADPH, 2f) * GLNHIDAOGFN;
		return vector + vector2 + vector3;
	}

	public static Vector3 GDDNADBEHOJ(List<Vector3> JLDDPMOFLEN, int JFDBEBMJNEE, int HNCOOLDLPDC)
	{
		if (JLDDPMOFLEN.Count < 2)
		{
			return Vector3.zero;
		}
		if (JFDBEBMJNEE >= JLDDPMOFLEN.Count - 1)
		{
			return Vector3.zero;
		}
		JFDBEBMJNEE = Mathf.Max(0, JFDBEBMJNEE - HNCOOLDLPDC);
		HNCOOLDLPDC = Mathf.Min(JFDBEBMJNEE + HNCOOLDLPDC, JLDDPMOFLEN.Count - 1);
		Vector3 zero = Vector3.zero;
		for (int i = JFDBEBMJNEE; i < HNCOOLDLPDC; i++)
		{
			zero += (JLDDPMOFLEN.get_Item(i + 1) - JLDDPMOFLEN.get_Item(i)).normalized;
		}
		return zero / (HNCOOLDLPDC - JFDBEBMJNEE - 1);
	}

	private static void OMPKOCJAIOG(ref List<Vector3> MGGAMAAKFEI, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE <= 0 || JFDBEBMJNEE >= MGGAMAAKFEI.Count)
		{
			return;
		}
		float num = float.MaxValue;
		int num2 = -1;
		int num3 = -1;
		int num4 = JFDBEBMJNEE - 1;
		MGGAMAAKFEI.get_Item(JFDBEBMJNEE);
		while (num4 >= 0)
		{
			for (int i = JFDBEBMJNEE; i < MGGAMAAKFEI.Count; i++)
			{
				float sqrMagnitude = (MGGAMAAKFEI.get_Item(num4) - MGGAMAAKFEI.get_Item(i)).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num2 = num4;
					num3 = i;
					num = sqrMagnitude;
				}
			}
			num4--;
		}
		MGGAMAAKFEI.RemoveRange(num2, num3 - num2 + 1);
	}

	public static Vector3 NBJNMFOCBKM(Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE, Vector3 GLNHIDAOGFN, Vector3 LNFJDDMFIMN, float GIANBBJADPH)
	{
		GIANBBJADPH = Mathf.Clamp01(GIANBBJADPH);
		Vector3 vector = Mathf.Pow(1f - GIANBBJADPH, 3f) * DHJCDCCAMOA;
		Vector3 vector2 = 3f * Mathf.Pow(1f - GIANBBJADPH, 2f) * GIANBBJADPH * MMDAOCFNNBE;
		Vector3 vector3 = 3f * (1f - GIANBBJADPH) * Mathf.Pow(GIANBBJADPH, 2f) * GLNHIDAOGFN;
		Vector3 vector4 = Mathf.Pow(GIANBBJADPH, 3f) * LNFJDDMFIMN;
		return vector + vector2 + vector3 + vector4;
	}

	private static void HEPFABHPKDN(int CCFNJIAIHMB, ref List<Vector3> MGGAMAAKFEI, int BKBMDBHPAOA)
	{
		for (int i = 1; i <= CCFNJIAIHMB; i++)
		{
			int num = BKBMDBHPAOA + i * 2;
			if (num < MGGAMAAKFEI.Count)
			{
				Vector3 vector = MGGAMAAKFEI.get_Item(num - 1);
				Vector3 vector2 = MGGAMAAKFEI.get_Item(num) - vector;
				MGGAMAAKFEI.Insert(num, vector + vector2 * 0.02f);
			}
			else
			{
				Vector3 vector3 = MGGAMAAKFEI.get_Item(MGGAMAAKFEI.Count - 2);
				Vector3 vector4 = MGGAMAAKFEI.get_Item(MGGAMAAKFEI.Count - 1) - vector3;
				MGGAMAAKFEI.Insert(MGGAMAAKFEI.Count - 1, vector3 + vector4 * 0.02f);
			}
		}
	}

	public static List<Vector3> AJIEGCLAABE(Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE, Vector3 GLNHIDAOGFN, Vector3 LNFJDDMFIMN, int OLPFNENJJLB)
	{
		List<Vector3> list = new List<Vector3>();
		int num = OLPFNENJJLB + 1;
		float num2 = OLPFNENJJLB;
		for (int i = 1; i < num; i++)
		{
			Vector3 item = ((LNFJDDMFIMN == Vector3.zero) ? IJEKIIFDKPN(DHJCDCCAMOA, MMDAOCFNNBE, GLNHIDAOGFN, (float)i / num2) : NBJNMFOCBKM(DHJCDCCAMOA, MMDAOCFNNBE, GLNHIDAOGFN, LNFJDDMFIMN, (float)i / num2));
			list.Add(item);
		}
		return list;
	}
}
