using UnityEngine;

public class LAPNMCKOFOK
{
	public static LOINPGLKPAB LOHCPJMDIFG(JJHIGFGHGMP FJGNLLKNIHD, Vector3 OEKBDIEELED, Vector3 MICLJJNHJEA, ref Mesh CEMFPDKCEDH, int OCMBBOHMIPN = 36)
	{
		return LOHCPJMDIFG(FJGNLLKNIHD, OEKBDIEELED, new float[3] { MICLJJNHJEA.x, MICLJJNHJEA.y, MICLJJNHJEA.z }, ref CEMFPDKCEDH, OCMBBOHMIPN);
	}

	public static LOINPGLKPAB FHNPKMAHPIC(FOBNIENIKIH FJGNLLKNIHD, float[] FJOHFBDLKDH, int OCMBBOHMIPN = 36)
	{
		LOINPGLKPAB result = null;
		switch (FJGNLLKNIHD)
		{
		case FOBNIENIKIH.Rectangle:
			result = new EIONPFCMKGJ(FJOHFBDLKDH[0], FJOHFBDLKDH[1]);
			break;
		case FOBNIENIKIH.Circle:
			result = new BHEJLNELOHA(FJOHFBDLKDH[0], OCMBBOHMIPN);
			break;
		case FOBNIENIKIH.Annular:
			result = new BJJIDMBCGMO(FJOHFBDLKDH[0], FJOHFBDLKDH[1], OCMBBOHMIPN);
			break;
		case FOBNIENIKIH.AnnularSector:
			result = new DDBMIGHKCOJ(FJOHFBDLKDH[0], FJOHFBDLKDH[1], FJOHFBDLKDH[2], OCMBBOHMIPN);
			break;
		default:
			Debug.LogError($"未支持类型{FJGNLLKNIHD}，有待补充");
			break;
		}
		return result;
	}

	public static Vector3 OFIJEOGLOIF(Vector3 PLBJLNMMDCI, Vector3 CONEILLICCH, Vector3 JCECOLIPJCB)
	{
		return NOCOJCHDIFK.OFIJEOGLOIF(PLBJLNMMDCI, CONEILLICCH, JCECOLIPJCB);
	}

	public LAPNMCKOFOK()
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

	public static LOINPGLKPAB LOHCPJMDIFG(JJHIGFGHGMP FJGNLLKNIHD, Vector3 OEKBDIEELED, float[] FJOHFBDLKDH, ref Mesh CEMFPDKCEDH, int OCMBBOHMIPN = 36)
	{
		if (CEMFPDKCEDH == null)
		{
			CEMFPDKCEDH = new Mesh();
		}
		LOINPGLKPAB lOINPGLKPAB = FHNPKMAHPIC(FJGNLLKNIHD, FJOHFBDLKDH, OCMBBOHMIPN);
		if (lOINPGLKPAB == null)
		{
			return null;
		}
		Vector3[] array = new Vector3[lOINPGLKPAB.JDEPPHKMMHG.Length];
		for (int i = 0; i < lOINPGLKPAB.JDEPPHKMMHG.Length; i++)
		{
			array[i] = lOINPGLKPAB.JDEPPHKMMHG[i] + OEKBDIEELED;
		}
		CEMFPDKCEDH.Clear();
		CEMFPDKCEDH.vertices = array;
		CEMFPDKCEDH.triangles = lOINPGLKPAB.IGAIOFCCAMM;
		CEMFPDKCEDH.uv = lOINPGLKPAB.KBNNPDPJIGB ?? new Vector2[0];
		CEMFPDKCEDH.RecalculateNormals();
		CEMFPDKCEDH.RecalculateBounds();
		CEMFPDKCEDH.UploadMeshData(markNoLongerReadable: false);
		return lOINPGLKPAB;
	}

	public static LOINPGLKPAB FHNPKMAHPIC(JJHIGFGHGMP FJGNLLKNIHD, float[] FJOHFBDLKDH, int OCMBBOHMIPN = 36)
	{
		LOINPGLKPAB result = null;
		switch (FJGNLLKNIHD)
		{
		case JJHIGFGHGMP.Cube:
			result = new PLDBIINLIHP(FJOHFBDLKDH[0], FJOHFBDLKDH[1], FJOHFBDLKDH[2], OCMBBOHMIPN);
			break;
		case JJHIGFGHGMP.Sphere:
			result = new NMDLLAGNKKM(FJOHFBDLKDH[0], OCMBBOHMIPN);
			break;
		case JJHIGFGHGMP.Cylinder:
			result = new AJJAHIIJOGG(FJOHFBDLKDH[0], FJOHFBDLKDH[1], OCMBBOHMIPN);
			break;
		case JJHIGFGHGMP.Pyramid:
			result = new LMIBEDPJDBC(FJOHFBDLKDH[0], FJOHFBDLKDH[1], FJOHFBDLKDH[2]);
			break;
		case JJHIGFGHGMP.Sector:
			result = new KDICHEGHGOL(FJOHFBDLKDH[0], FJOHFBDLKDH[2], FJOHFBDLKDH[1], OCMBBOHMIPN);
			break;
		case JJHIGFGHGMP.Toroidal:
			result = new PFBOODFMOMC(FJOHFBDLKDH[0], FJOHFBDLKDH[1], FJOHFBDLKDH[2], OCMBBOHMIPN);
			break;
		default:
			Debug.LogError($"未支持类型{FJGNLLKNIHD}，有待补充");
			break;
		}
		return result;
	}

	public static Vector3 OFIJEOGLOIF(Vector3 PLBJLNMMDCI, Vector3[] ODKPJDPIGOE)
	{
		return NOCOJCHDIFK.OFIJEOGLOIF(PLBJLNMMDCI, ODKPJDPIGOE);
	}

	public static void FBEPBOAODPF(ref Vector2[] DFADCJIPDON, params Vector3[] MGGAMAAKFEI)
	{
		NOCOJCHDIFK.FBEPBOAODPF(ref DFADCJIPDON, MGGAMAAKFEI);
	}

	public static bool NKEPNKDBIAA(Vector3 KDBNEJJLEJH, Vector3 GLHAHEGCOED, Vector3 FLCHFMLAKHE, Vector3 NEJOGHFLELD, ref Vector3 CDDENBGIPKG)
	{
		return NOCOJCHDIFK.NKEPNKDBIAA(KDBNEJJLEJH, GLHAHEGCOED, FLCHFMLAKHE, NEJOGHFLELD, ref CDDENBGIPKG);
	}

	public static LOINPGLKPAB LOHCPJMDIFG(FOBNIENIKIH FJGNLLKNIHD, Vector3 MICLJJNHJEA, ref Mesh CEMFPDKCEDH, int OCMBBOHMIPN = 36)
	{
		return LOHCPJMDIFG(FJGNLLKNIHD, new float[3] { MICLJJNHJEA.x, MICLJJNHJEA.y, MICLJJNHJEA.z }, ref CEMFPDKCEDH, OCMBBOHMIPN);
	}

	public static LOINPGLKPAB LOHCPJMDIFG(FOBNIENIKIH FJGNLLKNIHD, float[] FJOHFBDLKDH, ref Mesh CEMFPDKCEDH, int OCMBBOHMIPN = 36)
	{
		if (CEMFPDKCEDH == null)
		{
			CEMFPDKCEDH = new Mesh();
		}
		LOINPGLKPAB lOINPGLKPAB = FHNPKMAHPIC(FJGNLLKNIHD, FJOHFBDLKDH, OCMBBOHMIPN);
		if (lOINPGLKPAB == null)
		{
			return null;
		}
		CEMFPDKCEDH.Clear();
		CEMFPDKCEDH.vertices = lOINPGLKPAB.JDEPPHKMMHG;
		Vector3[] array = new Vector3[lOINPGLKPAB.JDEPPHKMMHG.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Vector3.up;
		}
		CEMFPDKCEDH.normals = array;
		CEMFPDKCEDH.triangles = lOINPGLKPAB.IGAIOFCCAMM;
		Vector2[] uvs = lOINPGLKPAB.KBNNPDPJIGB ?? new Vector2[0];
		CEMFPDKCEDH.SetUVs(0, uvs);
		CEMFPDKCEDH.SetUVs(1, uvs);
		CEMFPDKCEDH.SetUVs(2, uvs);
		CEMFPDKCEDH.RecalculateNormals();
		CEMFPDKCEDH.RecalculateBounds();
		CEMFPDKCEDH.UploadMeshData(markNoLongerReadable: false);
		return lOINPGLKPAB;
	}
}
