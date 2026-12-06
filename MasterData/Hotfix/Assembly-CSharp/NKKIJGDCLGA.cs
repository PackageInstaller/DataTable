using System;
using System.Reflection;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;

public static class NKKIJGDCLGA
{
	private static Camera ONNNJLAIGJN;

	public static Camera NKAPEHMHMDB
	{
		get
		{
			if (ONNNJLAIGJN == null)
			{
				ONNNJLAIGJN = Camera.main;
			}
			return ONNNJLAIGJN;
		}
	}

	public static float FLNBBLJHJOG(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		float max = (float)LKPKEOCIFAI.CAHFMCNKGKL.BHCELGDEDCI / 60f;
		float min = (float)LKPKEOCIFAI.CAHFMCNKGKL.PEIDIJLBAKH / 60f;
		float num = (float)LKPKEOCIFAI.CAHFMCNKGKL.OEFIOPFHPAG;
		Vector3 vector = FEJNILNCPEL - BHPNAHLMIHE;
		vector.y = 0f;
		return Mathf.Clamp(vector.magnitude / num, min, max);
	}

	public static Vector4 AHJFFGJEODG(this HNOIJIAPLAD PLIAKPIMEOB)
	{
		string[] array = PLIAKPIMEOB.ELCJMHEJFIJ.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		float num = float.Parse(array[0]);
		if (Mathf.Approximately(num, 999f))
		{
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
			float result = 0f;
			if (array.Length > 1)
			{
				float.TryParse(array[1], out result);
			}
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.KOABAJHAPNJ(pJMCJFAEDFP.OCOKJBLDFFD, pJMCJFAEDFP.BEMNKOPKJAG);
			NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.KOABAJHAPNJ(pJMCJFAEDFP.KCEBGBAJOJJ, pJMCJFAEDFP.AFLNLPINBHC);
			return new Vector4(nCNLJOAEJGK.DNDDFBCEICN.x + result, nCNLJOAEJGK2.DNDDFBCEICN.x + result, nCNLJOAEJGK.DNDDFBCEICN.z + result, nCNLJOAEJGK2.DNDDFBCEICN.z + result);
		}
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		float w = float.Parse(array[3]);
		return new Vector4(num, y, z, w);
	}

	public static void LIHBLAKMENG(HNOIJIAPLAD PLIAKPIMEOB, out Vector3 IEELGIJIDAL, out float MEEPBPJJGMN, float GKAKDBDCPNO, Vector3 HJLIJANPKMD, bool IDMBFMDOMAH)
	{
		if (!string.IsNullOrEmpty(PLIAKPIMEOB.NMKKMNKICBD))
		{
			Vector3[] array = PLIAKPIMEOB.NMKKMNKICBD.KPDMECPHHBE();
			if (IDMBFMDOMAH && array.Length > 1)
			{
				IEELGIJIDAL = array[1];
			}
			else
			{
				IEELGIJIDAL = array[0];
			}
		}
		else
		{
			IEELGIJIDAL = JAIMFAOLLOH(PLIAKPIMEOB, HJLIJANPKMD);
		}
		if (PLIAKPIMEOB.DJKMEPDLHDA.Count > 0)
		{
			if (IDMBFMDOMAH && PLIAKPIMEOB.DJKMEPDLHDA.Count > 1)
			{
				MEEPBPJJGMN = (float)PLIAKPIMEOB.DJKMEPDLHDA[1];
			}
			else
			{
				MEEPBPJJGMN = (float)PLIAKPIMEOB.DJKMEPDLHDA[0];
			}
		}
		else
		{
			MEEPBPJJGMN = GKAKDBDCPNO;
		}
	}

	public static Vector3 BFGLGPOPCIE(Transform PPJGFEAOAKE, Vector3 IEELGIJIDAL, float MBHJNKJFEFG, float BCJBNJOPFAF, float MEEPBPJJGMN, float COMMBPBKMDG, float JFIPBCJFMLA)
	{
		Quaternion rotation = Quaternion.Euler(MBHJNKJFEFG, 0f - BCJBNJOPFAF, 0f);
		PPJGFEAOAKE.rotation = rotation;
		Vector3 vector = -PPJGFEAOAKE.forward * MEEPBPJJGMN;
		if (NKAPEHMHMDB != null)
		{
			PPJGFEAOAKE.position = IEELGIJIDAL + vector + LFODFJLLHKH(NKAPEHMHMDB, COMMBPBKMDG, vector, MBHJNKJFEFG) + new Vector3(0f, JFIPBCJFMLA, 0f);
		}
		return vector;
	}

	private static Vector3 JAIMFAOLLOH(HNOIJIAPLAD PLIAKPIMEOB, Vector3 HJLIJANPKMD)
	{
		HHJMIOFNAOC hHJMIOFNAOC = PLIAKPIMEOB.OPHCNFHPCBI;
		if (hHJMIOFNAOC == null)
		{
			return HJLIJANPKMD;
		}
		LMCGCNEBIEH[] mCFANOOPINK = hHJMIOFNAOC.MCFANOOPINK;
		if (mCFANOOPINK == null || mCFANOOPINK.Length == 0)
		{
			return HJLIJANPKMD;
		}
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		uint num4 = 0u;
		LMCGCNEBIEH[] array = mCFANOOPINK;
		for (int i = 0; i < array.Length; i++)
		{
			LMCGCNEBIEH lMCGCNEBIEH = array[i];
			if (lMCGCNEBIEH.OGCDMPENHOI != 0)
			{
				if (num3 == 0)
				{
					num4 = (uint)lMCGCNEBIEH.OGCDMPENHOI;
				}
				num += (float)(int)OEOECJDKKGM.PNLPOAPCPPF((uint)lMCGCNEBIEH.OGCDMPENHOI);
				num2 += (float)(int)OEOECJDKKGM.MGPCLHCKCHA((uint)lMCGCNEBIEH.OGCDMPENHOI);
				num3++;
			}
		}
		if (num3 == 0)
		{
			return HJLIJANPKMD;
		}
		float x = num / (float)num3;
		float z = num2 / (float)num3;
		float y = 0.01f;
		if (num4 != 0)
		{
			DPGFMPFLDLF dataById = LKPKEOCIFAI.AGIKAGIICKI.GetDataById(hHJMIOFNAOC.OBABGIKACIM);
			if (dataById != null)
			{
				uint num5 = dataById.BJHIGAPDGBP * 1000;
				for (int j = 0; j < dataById.NIGKAKJPCEH; j++)
				{
					FHOACECHAHK dataById2 = LKPKEOCIFAI.MBHENJMLAOJ.GetDataById(num5 + j);
					if (dataById2.BJHIGAPDGBP == num4)
					{
						y = (float)dataById2.EIDIBPDDAPG;
						break;
					}
				}
			}
		}
		return OEOECJDKKGM.JBMGCHNFEPO(new Vector3(x, y, z));
	}

	public static LensSettings BEGPBCHMPAN(Camera NBKOHMKKJII)
	{
		LensSettings result = default;
		if (NBKOHMKKJII != null)
		{
			result.NearClipPlane = NBKOHMKKJII.nearClipPlane;
			result.FarClipPlane = NBKOHMKKJII.farClipPlane;
			result.FieldOfView = NBKOHMKKJII.fieldOfView;
			result.Orthographic = NBKOHMKKJII.orthographic;
			if (NBKOHMKKJII.orthographic)
			{
				result.OrthographicSize = NBKOHMKKJII.orthographicSize;
			}
			else
			{
				result.IsPhysicalCamera = NBKOHMKKJII.usePhysicalProperties;
				result.LensShift = NBKOHMKKJII.lensShift;
			}
		}
		return result;
	}

	public static void AGDMHCHGDGN(this CinemachineTargetGroup APBMLACHJDO)
	{
		Type type = APBMLACHJDO.GetType();
		type.GetMethod(APBMLACHJDO.m_UpdateMethod switch
		{
			CinemachineTargetGroup.UpdateMethod.FixedUpdate => "FixedUpdate", 
			CinemachineTargetGroup.UpdateMethod.LateUpdate => "LateUpdate", 
			_ => "Update", 
		}, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(APBMLACHJDO, new object[0]);
	}

	public static Vector3 HMHGCBPAIPA(float HCKICGIGPHG, float EGGEFINGMOK, float JMLDIMPIMDI)
	{
		return -(Quaternion.Euler(HCKICGIGPHG, 0f - EGGEFINGMOK, 0f) * Vector3.forward) * JMLDIMPIMDI;
	}

	private static Vector3 LFODFJLLHKH(Camera NBKOHMKKJII, float NLEPJEHDPIN, Vector3 HIBJHKBGELE, float MBHJNKJFEFG)
	{
		if (Mathf.Approximately(NLEPJEHDPIN, 0.5f))
		{
			return Vector3.zero;
		}
		float y = HIBJHKBGELE.y;
		HIBJHKBGELE.y = 0f;
		float num2;
		if (NBKOHMKKJII.orthographic)
		{
			float num = NBKOHMKKJII.orthographicSize * 2f / Mathf.Sin(MBHJNKJFEFG * ((float)Math.PI / 180f));
			num2 = (NLEPJEHDPIN - 0.5f) * num;
		}
		else
		{
			float num3 = 90f - MBHJNKJFEFG + (NLEPJEHDPIN - 0.5f) * NBKOHMKKJII.fieldOfView;
			float num4 = y * Mathf.Tan(num3 * ((float)Math.PI / 180f));
			float magnitude = HIBJHKBGELE.magnitude;
			num2 = num4 - magnitude;
		}
		return HIBJHKBGELE.normalized * num2;
	}

	public static void PGPEKBDFAJF(Transform PPJGFEAOAKE, HNOIJIAPLAD PLIAKPIMEOB, bool IDMBFMDOMAH = false)
	{
		HHJMIOFNAOC hHJMIOFNAOC = PLIAKPIMEOB.OPHCNFHPCBI;
		if (hHJMIOFNAOC == null || PLIAKPIMEOB == null)
		{
			return;
		}
		float cOMMBPBKMDG = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHFLHJDCHCB[0];
		float mBHJNKJFEFG = (float)LKPKEOCIFAI.CAHFMCNKGKL.ALIBCEPBKEA;
		int num = ((PLIAKPIMEOB.IMBIMBAHBLL.Count > 0) ? PLIAKPIMEOB.IMBIMBAHBLL[0] : 0);
		if (IDMBFMDOMAH)
		{
			num = ((PLIAKPIMEOB.IMBIMBAHBLL.Count > 1) ? PLIAKPIMEOB.IMBIMBAHBLL[1] : 180);
		}
		string[] array = hHJMIOFNAOC.GLMHEDCMLCJ.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		LMCGCNEBIEH lMCGCNEBIEH = new LMCGCNEBIEH(array[0]);
		float gKAKDBDCPNO = (float)LKPKEOCIFAI.CAHFMCNKGKL.PHFIBKHDCCG;
		DPGFMPFLDLF dataById = LKPKEOCIFAI.AGIKAGIICKI.GetDataById(hHJMIOFNAOC.OBABGIKACIM);
		uint num2 = dataById.BJHIGAPDGBP * 1000;
		int num3 = dataById.NIGKAKJPCEH;
		uint oGCDMPENHOI = (uint)lMCGCNEBIEH.OGCDMPENHOI;
		float y = 0.01f;
		for (uint num4 = 0u; num4 < num3; num4++)
		{
			FHOACECHAHK dataById2 = LKPKEOCIFAI.MBHENJMLAOJ.GetDataById(num2 + num4);
			if (dataById2.BJHIGAPDGBP == oGCDMPENHOI)
			{
				y = (float)dataById2.EIDIBPDDAPG;
				break;
			}
		}
		Vector3 hJLIJANPKMD = OEOECJDKKGM.JBMGCHNFEPO(new Vector3((int)OEOECJDKKGM.PNLPOAPCPPF(oGCDMPENHOI), y, (int)OEOECJDKKGM.MGPCLHCKCHA(oGCDMPENHOI)));
		LIHBLAKMENG(PLIAKPIMEOB, out var IEELGIJIDAL, out var MEEPBPJJGMN, gKAKDBDCPNO, hJLIJANPKMD, IDMBFMDOMAH);
		BFGLGPOPCIE(PPJGFEAOAKE, IEELGIJIDAL, mBHJNKJFEFG, num, MEEPBPJJGMN, cOMMBPBKMDG, 1f);
	}
}
