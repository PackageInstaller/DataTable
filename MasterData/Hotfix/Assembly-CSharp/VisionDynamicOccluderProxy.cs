using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class VisionDynamicOccluderProxy : MonoBehaviour
{
	private static readonly List<VisionDynamicOccluderProxy> OOBKGDFPKBN = new List<VisionDynamicOccluderProxy>(128);

	private const float DKNMJKOIJEA = 0.001f;

	public const int DefaultCylinderSegments = 16;

	[Header("Shape")]
	public BBCINKCOFFF shapeMode;

	public Vector2 centerXZ = Vector2.zero;

	public Vector2 sizeXZ = Vector2.one;

	public float radius = 0.5f;

	[Header("Legacy Bounds")]
	public bool includeChildren = true;

	public bool includeInactive;

	public float footprintExpandWS;

	[Header("Bake")]
	public bool enableDynamicOcclusion = true;

	private Vector2 OPHFBOHDKLJ;

	private float POPIBKCNFNN;

	private Vector2 HEHDCIHJKIH;

	private bool ONGNCHDOPMN;

	private bool DDEJHIAABPM = true;

	public static int PLOJGEPEHHL => OOBKGDFPKBN.Count;

	private bool JNDDLKOCJFC(out KBCJDJFLEOL EOHKODKCFMI)
	{
		EOHKODKCFMI = default;
		Vector2 pJENDCENCEL = LNHBEKCAAAC();
		float num = Mathf.Abs(sizeXZ.x) * pJENDCENCEL.x;
		float num2 = Mathf.Abs(sizeXZ.y) * pJENDCENCEL.y;
		if (num <= 0.001f || num2 <= 0.001f)
		{
			return false;
		}
		Quaternion quaternion = GFHHNHIAJHE();
		Vector3 vector = OGCBPEAGKFL(quaternion, pJENDCENCEL);
		Vector3 vector2 = quaternion * new Vector3(num * 0.5f, 0f, 0f);
		Vector3 vector3 = quaternion * new Vector3(0f, 0f, num2 * 0.5f);
		Vector3[] array = new Vector3[4]
		{
			vector - vector2 - vector3,
			vector + vector2 - vector3,
			vector + vector2 + vector3,
			vector - vector2 + vector3
		};
		int[] hJGEGCDHKEF = new int[6] { 0, 1, 2, 0, 2, 3 };
		EOHKODKCFMI = new KBCJDJFLEOL
		{
			IKKDMMPBHEL = array,
			HJGEGCDHKEF = hJGEGCDHKEF,
			NOOCIDIJLCD = FICILLCEGJN(array)
		};
		return true;
	}

	private static float GMPBOOIAEAC(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	private bool JIHOANNAHGO(out Bounds DFADCJIPDON, bool KHOECEELMCJ)
	{
		DFADCJIPDON = default;
		bool flag = false;
		if (includeChildren)
		{
			Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (!(renderer == null) && (includeInactive || renderer.enabled) && (includeInactive || renderer.gameObject.activeInHierarchy))
				{
					if (!flag)
					{
						DFADCJIPDON = renderer.bounds;
						flag = true;
					}
					else
					{
						DFADCJIPDON.Encapsulate(renderer.bounds);
					}
				}
			}
		}
		else
		{
			Renderer component = GetComponent<Renderer>();
			if (component != null && (includeInactive || (component.enabled && component.gameObject.activeInHierarchy)))
			{
				DFADCJIPDON = component.bounds;
				flag = true;
			}
		}
		if (flag & KHOECEELMCJ)
		{
			IBJLMNAFOCA(ref DFADCJIPDON, Mathf.Max(0f, footprintExpandWS));
		}
		return flag;
	}

	public void LGCCIIADBKA()
	{
		OPHFBOHDKLJ = EFPGJBGKJOP();
		POPIBKCNFNN = AJHHHFJBCCM();
		HEHDCIHJKIH = LNHBEKCAAAC();
		ONGNCHDOPMN = true;
		DDEJHIAABPM = false;
	}

	private int JPNNBONHLKE()
	{
		int num = 17;
		Vector2 vector = LNHBEKCAAAC();
		num = num * 31 + FDGJJLMHDOC(centerXZ.x);
		num = num * 31 + FDGJJLMHDOC(centerXZ.y);
		num = num * 31 + FDGJJLMHDOC(vector.x);
		num = num * 31 + FDGJJLMHDOC(vector.y);
		if (ILBOBDHHKPD())
		{
			num = num * 31 + FDGJJLMHDOC(AJHHHFJBCCM());
		}
		switch (shapeMode)
		{
		case BBCINKCOFFF.Box:
			num = num * 31 + FDGJJLMHDOC(Mathf.Abs(sizeXZ.x));
			num = num * 31 + FDGJJLMHDOC(Mathf.Abs(sizeXZ.y));
			break;
		case BBCINKCOFFF.Cylinder:
			num = num * 31 + FDGJJLMHDOC(Mathf.Max(0f, radius));
			break;
		case BBCINKCOFFF.LegacyBounds:
			num = num * 31 + FDGJJLMHDOC(footprintExpandWS);
			num = num * 31 + (includeChildren ? 1 : 0);
			num = num * 31 + (includeInactive ? 1 : 0);
			break;
		}
		return num;
	}

	private static bool FLJGHDJKMJG(Bounds ACCGGGPIHAM, Bounds FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.min.x <= FMDHHEJLPML.max.x && ACCGGGPIHAM.max.x >= FMDHHEJLPML.min.x && ACCGGGPIHAM.min.z <= FMDHHEJLPML.max.z)
		{
			return ACCGGGPIHAM.max.z >= FMDHHEJLPML.min.z;
		}
		return false;
	}

	public void EOGOLICEBPL()
	{
		DDEJHIAABPM = true;
	}

	public static LLKHNJCLGHL BDOMGAIIEJK(Bounds DFADCJIPDON)
	{
		int KMIPOIEIBOB = 17;
		int num = 0;
		for (int i = 0; i < OOBKGDFPKBN.Count; i++)
		{
			VisionDynamicOccluderProxy visionDynamicOccluderProxy = OOBKGDFPKBN.get_Item(i);
			if (!(visionDynamicOccluderProxy == null) && visionDynamicOccluderProxy.isActiveAndEnabled && visionDynamicOccluderProxy.enableDynamicOcclusion && visionDynamicOccluderProxy.MFGKLCEHKDG(out var DFADCJIPDON2) && FLJGHDJKMJG(DFADCJIPDON2, DFADCJIPDON))
			{
				IHDLJGEOACK(ref KMIPOIEIBOB, visionDynamicOccluderProxy, DFADCJIPDON2);
				num++;
			}
		}
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + num;
		return new LLKHNJCLGHL
		{
			AMNBOCAFBLE = KMIPOIEIBOB,
			OJHKIPMFAPD = num
		};
	}

	private bool JOKGLNELINF(int BMMHBABLIHC, out KBCJDJFLEOL EOHKODKCFMI)
	{
		EOHKODKCFMI = default;
		Vector2 pJENDCENCEL = LNHBEKCAAAC();
		float num = Mathf.Max(0f, radius) * Mathf.Max(pJENDCENCEL.x, pJENDCENCEL.y);
		if (num <= 0.001f)
		{
			return false;
		}
		int num2 = Mathf.Clamp(BMMHBABLIHC, 3, 64);
		Quaternion aIKGIJGNKKH = GFHHNHIAJHE();
		Vector3 vector = OGCBPEAGKFL(aIKGIJGNKKH, pJENDCENCEL);
		Vector3[] array = new Vector3[num2 + 1];
		int[] array2 = new int[num2 * 3];
		array[0] = vector;
		for (int i = 0; i < num2; i++)
		{
			float f = (float)Math.PI * 2f * (float)i / (float)num2;
			Vector3 vector2 = new Vector3(Mathf.Cos(f) * num, 0f, Mathf.Sin(f) * num);
			array[i + 1] = vector + vector2;
		}
		for (int j = 0; j < num2; j++)
		{
			int num3 = j + 1;
			int num4 = (j + 1) % num2 + 1;
			int num5 = j * 3;
			array2[num5] = 0;
			array2[num5 + 1] = num3;
			array2[num5 + 2] = num4;
		}
		EOHKODKCFMI = new KBCJDJFLEOL
		{
			IKKDMMPBHEL = array,
			HJGEGCDHKEF = array2,
			NOOCIDIJLCD = FICILLCEGJN(array)
		};
		return true;
	}

	private void OnEnable()
	{
		if (!OOBKGDFPKBN.Contains(this))
		{
			OOBKGDFPKBN.Add(this);
		}
		EOGOLICEBPL();
	}

	private static void IHDLJGEOACK(ref int KMIPOIEIBOB, VisionDynamicOccluderProxy GPCMDMHHFIH, Bounds IIGDCNFLHBO)
	{
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + GPCMDMHHFIH.GetInstanceID();
		KMIPOIEIBOB = (int)(KMIPOIEIBOB * 31 + GPCMDMHHFIH.shapeMode);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + FDGJJLMHDOC(IIGDCNFLHBO.center.x);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + FDGJJLMHDOC(IIGDCNFLHBO.center.z);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + FDGJJLMHDOC(IIGDCNFLHBO.extents.x);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + FDGJJLMHDOC(IIGDCNFLHBO.extents.z);
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + GPCMDMHHFIH.JPNNBONHLKE();
	}

	private Quaternion GFHHNHIAJHE()
	{
		return Quaternion.Euler(0f, AJHHHFJBCCM(), 0f);
	}

	private bool NBKJFLINBHB(out Bounds DFADCJIPDON)
	{
		Vector2 pJENDCENCEL = LNHBEKCAAAC();
		float num = Mathf.Abs(sizeXZ.x) * pJENDCENCEL.x;
		float num2 = Mathf.Abs(sizeXZ.y) * pJENDCENCEL.y;
		if (num <= 0.001f || num2 <= 0.001f)
		{
			DFADCJIPDON = default;
			return false;
		}
		Quaternion quaternion = GFHHNHIAJHE();
		Vector3 vector = OGCBPEAGKFL(quaternion, pJENDCENCEL);
		Vector3 vector2 = quaternion * new Vector3(num * 0.5f, 0f, 0f);
		Vector3 vector3 = quaternion * new Vector3(0f, 0f, num2 * 0.5f);
		DFADCJIPDON = new Bounds(vector - vector2 - vector3, Vector3.zero);
		DFADCJIPDON.Encapsulate(vector + vector2 - vector3);
		DFADCJIPDON.Encapsulate(vector + vector2 + vector3);
		DFADCJIPDON.Encapsulate(vector - vector2 + vector3);
		Vector3 size = DFADCJIPDON.size;
		if (size.x < 0.001f)
		{
			size.x = 0.001f;
		}
		if (size.y < 0.001f)
		{
			size.y = 0.001f;
		}
		if (size.z < 0.001f)
		{
			size.z = 0.001f;
		}
		DFADCJIPDON.size = size;
		return true;
	}

	private void OnDrawGizmosSelected()
	{
		if (shapeMode == BBCINKCOFFF.LegacyBounds || !PPMEGJFLKJI(16, out var EOHKODKCFMI) || EOHKODKCFMI.IKKDMMPBHEL == null || EOHKODKCFMI.IKKDMMPBHEL.Length == 0)
		{
			return;
		}
		Gizmos.color = (enableDynamicOcclusion ? new Color(1f, 0.72f, 0.18f, 1f) : new Color(0.45f, 0.45f, 0.45f, 0.85f));
		int num = ((shapeMode == BBCINKCOFFF.Cylinder) ? 1 : 0);
		int num2 = EOHKODKCFMI.IKKDMMPBHEL.Length - num;
		if (num2 >= 2)
		{
			for (int i = 0; i < num2; i++)
			{
				Vector3 vector = EOHKODKCFMI.IKKDMMPBHEL[num + i];
				Vector3 to = EOHKODKCFMI.IKKDMMPBHEL[num + (i + 1) % num2];
				Gizmos.DrawLine(vector, to);
			}
		}
	}

	private void Update()
	{
		if (enableDynamicOcclusion && ILAKFEJGGNK())
		{
			DDEJHIAABPM = true;
		}
	}

	public bool MFGKLCEHKDG(out Bounds DFADCJIPDON)
	{
		return shapeMode switch
		{
			BBCINKCOFFF.Box => NBKJFLINBHB(out DFADCJIPDON), 
			BBCINKCOFFF.Cylinder => KPNAAEOJGJA(out DFADCJIPDON), 
			_ => JIHOANNAHGO(out DFADCJIPDON, KHOECEELMCJ: true), 
		};
	}

	private float AJHHHFJBCCM()
	{
		Vector3 vector = transform.rotation * Vector3.forward;
		vector.y = 0f;
		if (vector.sqrMagnitude > 1E-06f)
		{
			return Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		}
		return transform.eulerAngles.y;
	}

	private Vector2 EFPGJBGKJOP()
	{
		Vector3 position = transform.position;
		return new Vector2(position.x, position.z);
	}

	private static void IBJLMNAFOCA(ref Bounds DFADCJIPDON, float NLHCIPFCDDI)
	{
		if (!(NLHCIPFCDDI <= 0f))
		{
			Vector3 min = DFADCJIPDON.min;
			Vector3 max = DFADCJIPDON.max;
			min.x -= NLHCIPFCDDI;
			min.z -= NLHCIPFCDDI;
			max.x += NLHCIPFCDDI;
			max.z += NLHCIPFCDDI;
			DFADCJIPDON.SetMinMax(min, max);
		}
	}

	private void OnDisable()
	{
		OOBKGDFPKBN.Remove(this);
		DDEJHIAABPM = true;
	}

	public static void MMOCDJEKFKB(Bounds DFADCJIPDON, List<VisionDynamicOccluderProxy> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			return;
		}
		JNPKKNPHAOK.Clear();
		for (int i = 0; i < OOBKGDFPKBN.Count; i++)
		{
			VisionDynamicOccluderProxy visionDynamicOccluderProxy = OOBKGDFPKBN.get_Item(i);
			if (!(visionDynamicOccluderProxy == null) && visionDynamicOccluderProxy.isActiveAndEnabled && visionDynamicOccluderProxy.enableDynamicOcclusion && visionDynamicOccluderProxy.MFGKLCEHKDG(out var DFADCJIPDON2) && FLJGHDJKMJG(DFADCJIPDON2, DFADCJIPDON))
			{
				JNPKKNPHAOK.Add(visionDynamicOccluderProxy);
			}
		}
	}

	public static bool AKLOBKDHAND(Bounds DFADCJIPDON)
	{
		for (int i = 0; i < OOBKGDFPKBN.Count; i++)
		{
			VisionDynamicOccluderProxy visionDynamicOccluderProxy = OOBKGDFPKBN.get_Item(i);
			if (!(visionDynamicOccluderProxy == null) && visionDynamicOccluderProxy.isActiveAndEnabled && visionDynamicOccluderProxy.enableDynamicOcclusion && visionDynamicOccluderProxy.MKBACBHADCP() && visionDynamicOccluderProxy.MFGKLCEHKDG(out var DFADCJIPDON2) && FLJGHDJKMJG(DFADCJIPDON2, DFADCJIPDON))
			{
				return true;
			}
		}
		return false;
	}

	private Vector3 OGCBPEAGKFL(Quaternion AIKGIJGNKKH, Vector2 PJENDCENCEL)
	{
		Vector2 vector = new Vector2(centerXZ.x * PJENDCENCEL.x, centerXZ.y * PJENDCENCEL.y);
		return transform.position + AIKGIJGNKKH * new Vector3(vector.x, 0f, vector.y);
	}

	public bool PPMEGJFLKJI(int BMMHBABLIHC, out KBCJDJFLEOL EOHKODKCFMI)
	{
		return shapeMode switch
		{
			BBCINKCOFFF.Box => JNDDLKOCJFC(out EOHKODKCFMI), 
			BBCINKCOFFF.Cylinder => JOKGLNELINF(BMMHBABLIHC, out EOHKODKCFMI), 
			_ => PLOINEENLIC(out EOHKODKCFMI), 
		};
	}

	public static int ADOIDKAGJJJ(Bounds DFADCJIPDON)
	{
		return BDOMGAIIEJK(DFADCJIPDON).AMNBOCAFBLE;
	}

	private bool KPNAAEOJGJA(out Bounds DFADCJIPDON)
	{
		Vector2 pJENDCENCEL = LNHBEKCAAAC();
		float num = Mathf.Max(0f, radius) * Mathf.Max(pJENDCENCEL.x, pJENDCENCEL.y);
		if (num <= 0.001f)
		{
			DFADCJIPDON = default;
			return false;
		}
		Vector3 center = OGCBPEAGKFL(GFHHNHIAJHE(), pJENDCENCEL);
		DFADCJIPDON = new Bounds(center, new Vector3(num * 2f, 0.001f, num * 2f));
		return true;
	}

	private Vector2 LNHBEKCAAAC()
	{
		Vector3 lossyScale = transform.lossyScale;
		return new Vector2(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.z));
	}

	private bool PLOINEENLIC(out KBCJDJFLEOL EOHKODKCFMI)
	{
		EOHKODKCFMI = default;
		if (!JIHOANNAHGO(out var DFADCJIPDON, KHOECEELMCJ: true))
		{
			return false;
		}
		Vector3 min = DFADCJIPDON.min;
		Vector3 max = DFADCJIPDON.max;
		Vector3[] array = new Vector3[4]
		{
			new Vector3(min.x, 0f, min.z),
			new Vector3(max.x, 0f, min.z),
			new Vector3(max.x, 0f, max.z),
			new Vector3(min.x, 0f, max.z)
		};
		int[] hJGEGCDHKEF = new int[6] { 0, 1, 2, 0, 2, 3 };
		EOHKODKCFMI = new KBCJDJFLEOL
		{
			IKKDMMPBHEL = array,
			HJGEGCDHKEF = hJGEGCDHKEF,
			NOOCIDIJLCD = FICILLCEGJN(array)
		};
		return true;
	}

	private bool ILBOBDHHKPD()
	{
		if (shapeMode != BBCINKCOFFF.Cylinder)
		{
			return true;
		}
		return centerXZ.sqrMagnitude > 1E-06f;
	}

	public static LLKHNJCLGHL MKLBLIGIAOE(List<VisionDynamicOccluderProxy> MMCELOFLKGB)
	{
		int KMIPOIEIBOB = 17;
		int num = 0;
		if (MMCELOFLKGB != null)
		{
			for (int i = 0; i < MMCELOFLKGB.Count; i++)
			{
				VisionDynamicOccluderProxy visionDynamicOccluderProxy = MMCELOFLKGB.get_Item(i);
				if (!(visionDynamicOccluderProxy == null) && visionDynamicOccluderProxy.isActiveAndEnabled && visionDynamicOccluderProxy.enableDynamicOcclusion && visionDynamicOccluderProxy.MFGKLCEHKDG(out var DFADCJIPDON))
				{
					IHDLJGEOACK(ref KMIPOIEIBOB, visionDynamicOccluderProxy, DFADCJIPDON);
					num++;
				}
			}
		}
		KMIPOIEIBOB = KMIPOIEIBOB * 31 + num;
		return new LLKHNJCLGHL
		{
			AMNBOCAFBLE = KMIPOIEIBOB,
			OJHKIPMFAPD = num
		};
	}

	private static int FDGJJLMHDOC(float NECKPKCEBJM)
	{
		return Mathf.RoundToInt(NECKPKCEBJM * 1000f);
	}

	private static Bounds FICILLCEGJN(Vector3[] JDEPPHKMMHG)
	{
		Bounds result = new Bounds(JDEPPHKMMHG[0], Vector3.zero);
		for (int i = 1; i < JDEPPHKMMHG.Length; i++)
		{
			result.Encapsulate(JDEPPHKMMHG[i]);
		}
		Vector3 size = result.size;
		if (size.x < 0.001f)
		{
			size.x = 0.001f;
		}
		if (size.y < 0.001f)
		{
			size.y = 0.001f;
		}
		if (size.z < 0.001f)
		{
			size.z = 0.001f;
		}
		result.size = size;
		return result;
	}

	private bool ILAKFEJGGNK()
	{
		if (!ONGNCHDOPMN)
		{
			return true;
		}
		bool flag = Mathf.Abs(Mathf.DeltaAngle(AJHHHFJBCCM(), POPIBKCNFNN)) > 0.001f;
		if (!(GMPBOOIAEAC(EFPGJBGKJOP(), OPHFBOHDKLJ) > 1E-06f) && (!flag || !ILBOBDHHKPD()))
		{
			return GMPBOOIAEAC(LNHBEKCAAAC(), HEHDCIHJKIH) > 1E-06f;
		}
		return true;
	}

	public bool MKBACBHADCP()
	{
		if (DDEJHIAABPM)
		{
			return true;
		}
		return ILAKFEJGGNK();
	}
}
