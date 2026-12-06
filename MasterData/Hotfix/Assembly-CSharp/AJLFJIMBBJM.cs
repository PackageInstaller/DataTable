using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public static class AJLFJIMBBJM
{
	private class NKDCPHGMHBM : DIAEJNMOHEA
	{
		public struct PILMMCJIGLI
		{
			public GameObject LLJMDMEOLKJ;

			public Transform PPJGFEAOAKE;

			public Vector3 ANDDEMIPBPJ;

			public Quaternion LAFKEFECLGE;

			public POOCGMINPMD NLCEOGLCJCH;
		}

		public class FLEJFCFPBEE : global::DBLDMAKHLAP<POOCGMINPMD>
		{
			private GameObject BJPHPFFLPPA;

			private GameObject BKPBMCCNEPA;

			private GameObject PCJECDFLDPH;

			private GameObject NOHIHOABBGH;

			private Transform EANLGNOHIBE;

			public global::MJMEAMOOOIG<POOCGMINPMD> EJHIBBDABEK;

			public NKDCPHGMHBM OHCOPELLMPE(string LOFOELMBDBM, int FGCMPAFPBJP, int KLCPEBDGJAM)
			{
				NKDCPHGMHBM nKDCPHGMHBM = new NKDCPHGMHBM();
				nKDCPHGMHBM.GCGHHNOJEGE = new List<PILMMCJIGLI>(FGCMPAFPBJP * KLCPEBDGJAM);
				nKDCPHGMHBM.LOFOELMBDBM = LOFOELMBDBM;
				for (int i = 0; i < FGCMPAFPBJP; i++)
				{
					if (i == 0 || i == FGCMPAFPBJP - 1)
					{
						GameObject gameObject = OKPMJBNKIHO(POOCGMINPMD.Angle, nKDCPHGMHBM, Vector3.right * (KIOGICOKJEK * (float)i));
						if (FGCMPAFPBJP == 1)
						{
							gameObject = OKPMJBNKIHO(POOCGMINPMD.Angle, nKDCPHGMHBM, Vector3.zero);
							gameObject.transform.Rotate(Vector3.up, -90f, Space.World);
						}
						else if (i == FGCMPAFPBJP - 1)
						{
							gameObject.transform.Rotate(Vector3.up, -90f, Space.World);
						}
					}
					else
					{
						OKPMJBNKIHO(POOCGMINPMD.Line, nKDCPHGMHBM, Vector3.right * (KIOGICOKJEK * (float)i));
					}
					OKPMJBNKIHO(POOCGMINPMD.Center, nKDCPHGMHBM, Vector3.right * (KIOGICOKJEK * (float)i));
				}
				for (int j = 1; j < KLCPEBDGJAM - 1; j++)
				{
					for (int k = 0; k < FGCMPAFPBJP; k++)
					{
						if (k == 0 || k == FGCMPAFPBJP - 1)
						{
							GameObject gameObject = OKPMJBNKIHO(POOCGMINPMD.Line, nKDCPHGMHBM, Vector3.right * (KIOGICOKJEK * (float)k) + Vector3.forward * (KIOGICOKJEK * (float)j));
							if (FGCMPAFPBJP == 1)
							{
								gameObject.transform.Rotate(Vector3.up, 90f, Space.World);
								gameObject = OKPMJBNKIHO(POOCGMINPMD.Line, nKDCPHGMHBM, Vector3.forward * (KIOGICOKJEK * (float)j));
								gameObject.transform.Rotate(Vector3.up, -90f, Space.World);
							}
							else if (k == 0)
							{
								gameObject.transform.Rotate(Vector3.up, 90f, Space.World);
							}
							else
							{
								gameObject.transform.Rotate(Vector3.up, -90f, Space.World);
							}
							OKPMJBNKIHO(POOCGMINPMD.Center, nKDCPHGMHBM, Vector3.right * (KIOGICOKJEK * (float)k) + Vector3.forward * (KIOGICOKJEK * (float)j));
						}
						else
						{
							OKPMJBNKIHO(POOCGMINPMD.Center, nKDCPHGMHBM, Vector3.right * (KIOGICOKJEK * (float)k) + Vector3.forward * (KIOGICOKJEK * (float)j));
						}
					}
				}
				for (int l = 0; l < FGCMPAFPBJP; l++)
				{
					if (l == 0 || l == FGCMPAFPBJP - 1)
					{
						GameObject gameObject = OKPMJBNKIHO(POOCGMINPMD.Angle, nKDCPHGMHBM, Vector3.right * (KIOGICOKJEK * (float)l) + Vector3.forward * (KIOGICOKJEK * (float)(KLCPEBDGJAM - 1)));
						if (FGCMPAFPBJP == 1)
						{
							gameObject.transform.Rotate(Vector3.up, 90f, Space.World);
							gameObject = OKPMJBNKIHO(POOCGMINPMD.Angle, nKDCPHGMHBM, Vector3.forward * (KIOGICOKJEK * (float)(KLCPEBDGJAM - 1)));
							gameObject.transform.Rotate(Vector3.up, 180f, Space.World);
						}
						else if (l == 0)
						{
							gameObject.transform.Rotate(Vector3.up, 90f, Space.World);
						}
						else
						{
							gameObject.transform.Rotate(Vector3.up, 180f, Space.World);
						}
					}
					else
					{
						GameObject gameObject = OKPMJBNKIHO(POOCGMINPMD.Line, nKDCPHGMHBM, Vector3.right * (KIOGICOKJEK * (float)l) + Vector3.forward * (KIOGICOKJEK * (float)(KLCPEBDGJAM - 1)));
						gameObject.transform.Rotate(Vector3.up, 180f, Space.World);
					}
					if (KLCPEBDGJAM != 1)
					{
						OKPMJBNKIHO(POOCGMINPMD.Center, nKDCPHGMHBM, Vector3.right * (KIOGICOKJEK * (float)l) + Vector3.forward * (KIOGICOKJEK * (float)(KLCPEBDGJAM - 1)));
					}
				}
				return nKDCPHGMHBM;
			}

			public void GCOIBHGFMOC()
			{
				if (BJPHPFFLPPA != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BJPHPFFLPPA);
					BJPHPFFLPPA = null;
				}
				BKPBMCCNEPA = null;
				PCJECDFLDPH = null;
				NOHIHOABBGH = null;
				EJHIBBDABEK.BGEOHDGJPOC();
			}

			public void GCCMABMJBBD(GameObject BJNGHCLFJAL)
			{
				UnityEngine.Object.Destroy(BJNGHCLFJAL);
			}

			public void MDOBNMNGPPI(DIAEJNMOHEA IHAGLOMNLHH, bool NPAPDIMPIKI = true)
			{
				if (!(IHAGLOMNLHH is NKDCPHGMHBM nKDCPHGMHBM))
				{
					return;
				}
				foreach (PILMMCJIGLI item in nKDCPHGMHBM.GCGHHNOJEGE)
				{
					item.PPJGFEAOAKE.rotation = item.LAFKEFECLGE;
					EJHIBBDABEK.PAGFAABHEIO(item.NLCEOGLCJCH, item.LLJMDMEOLKJ, NPAPDIMPIKI);
				}
				nKDCPHGMHBM.GCGHHNOJEGE.Clear();
			}

			private GameObject OKPMJBNKIHO(POOCGMINPMD PAPJDGEPNMB, NKDCPHGMHBM IHAGLOMNLHH, Vector3 ANDDEMIPBPJ)
			{
				GameObject gameObject = EJHIBBDABEK.KIOMHMGBHLJ(PAPJDGEPNMB);
				gameObject.transform.SetParent(EANLGNOHIBE);
				gameObject.transform.localPosition = ANDDEMIPBPJ;
				PILMMCJIGLI item = new PILMMCJIGLI
				{
					LLJMDMEOLKJ = gameObject,
					ANDDEMIPBPJ = ANDDEMIPBPJ,
					PPJGFEAOAKE = gameObject.transform,
					NLCEOGLCJCH = PAPJDGEPNMB,
					LAFKEFECLGE = gameObject.transform.rotation
				};
				IHAGLOMNLHH.GCGHHNOJEGE.Add(item);
				return gameObject;
			}

			public FLEJFCFPBEE(GameObject JOKHGFMKLHL, GameObject DHGMFPJDFNG, GameObject ODKPJDPIGOE, GameObject OEKBDIEELED)
			{
				BJPHPFFLPPA = JOKHGFMKLHL;
				BKPBMCCNEPA = DHGMFPJDFNG;
				PCJECDFLDPH = ODKPJDPIGOE;
				NOHIHOABBGH = OEKBDIEELED;
				EJHIBBDABEK = new global::MJMEAMOOOIG<POOCGMINPMD>(this);
				GameObject gameObject = GameObject.Find("DistrictVFX");
				if (gameObject == null)
				{
					gameObject = new GameObject("DistrictVFX");
				}
				EANLGNOHIBE = gameObject.transform;
			}

			public GameObject OFAKLPKEPBD(POOCGMINPMD PAPJDGEPNMB, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
			{
				switch (PAPJDGEPNMB)
				{
				case POOCGMINPMD.Angle:
					return UnityEngine.Object.Instantiate(BKPBMCCNEPA);
				case POOCGMINPMD.Center:
					if (!(NOHIHOABBGH != null))
					{
						return new GameObject("_CenterNull");
					}
					return UnityEngine.Object.Instantiate(NOHIHOABBGH);
				case POOCGMINPMD.Line:
					return UnityEngine.Object.Instantiate(PCJECDFLDPH);
				default:
					throw new NotImplementedException($"这个类型{PAPJDGEPNMB}还未没支持，请联系程序确认！");
				}
			}

			public void IJKAHFLAHLG(POOCGMINPMD LJOKKHADJFE, Action<POOCGMINPMD, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null, Transform NMMILDIJDLE = null, bool DEOFNMNBAKN = false)
			{
				switch (LJOKKHADJFE)
				{
				case POOCGMINPMD.Angle:
					JJKNCOLEFOO?.Invoke(LJOKKHADJFE, UnityEngine.Object.Instantiate(BKPBMCCNEPA), LCHDHKPOFMB);
					break;
				case POOCGMINPMD.Center:
					JJKNCOLEFOO?.Invoke(LJOKKHADJFE, (NOHIHOABBGH != null) ? UnityEngine.Object.Instantiate(NOHIHOABBGH) : new GameObject("_CenterNull"), LCHDHKPOFMB);
					break;
				case POOCGMINPMD.Line:
					JJKNCOLEFOO?.Invoke(LJOKKHADJFE, UnityEngine.Object.Instantiate(PCJECDFLDPH), LCHDHKPOFMB);
					break;
				default:
					throw new NotImplementedException($"这个类型{LJOKKHADJFE}还未没支持，请联系程序确认！");
				}
			}
		}

		private Vector3 AHKLGLNKDPL;

		[CompilerGenerated]
		private string FFBKPFAOHNK__BackingField;

		private List<PILMMCJIGLI> GCGHHNOJEGE;

		public string LOFOELMBDBM
		{
			[CompilerGenerated]
			get
			{
				return FFBKPFAOHNK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FFBKPFAOHNK__BackingField = value;
			}
		}

		public Vector3 OPADFCOKLIM
		{
			get
			{
				return AHKLGLNKDPL;
			}
			set
			{
				if (AHKLGLNKDPL.Equals(value))
				{
					return;
				}
				AHKLGLNKDPL = value;
				foreach (PILMMCJIGLI item in GCGHHNOJEGE)
				{
					item.PPJGFEAOAKE.localPosition = AHKLGLNKDPL + item.ANDDEMIPBPJ;
				}
			}
		}

		public void FPNPPHIPMGF(bool ECACABAAFDJ)
		{
			foreach (PILMMCJIGLI item in GCGHHNOJEGE)
			{
				item.LLJMDMEOLKJ.SetActive(ECACABAAFDJ);
			}
		}

		private NKDCPHGMHBM()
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
	}

	private enum POOCGMINPMD
	{
		Angle,
		Line,
		Center
	}

	private static Dictionary<string, NKDCPHGMHBM.FLEJFCFPBEE> FHLNCKAHOND = new Dictionary<string, NKDCPHGMHBM.FLEJFCFPBEE>();

	private static readonly string CCADJJBJGKM = "_Angle";

	private static readonly string NNMBCHKJANP = "_Line";

	private static readonly string HPFIJNFEMIB = "_Center";

	private static readonly float KIOGICOKJEK = 1.8f;

	private static DIAEJNMOHEA CELKKNNJFLA(string LOFOELMBDBM, int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		if (!FHLNCKAHOND.TryGetValue(LOFOELMBDBM, out var value))
		{
			return null;
		}
		return value.OHCOPELLMPE(LOFOELMBDBM, FGCMPAFPBJP, KLCPEBDGJAM);
	}

	public static void CBGCCLGFIID()
	{
		foreach (KeyValuePair<string, NKDCPHGMHBM.FLEJFCFPBEE> item in FHLNCKAHOND)
		{
			item.Value.GCOIBHGFMOC();
		}
		FHLNCKAHOND.Clear();
	}

	private static bool PHOAHLMBBDK(string LOFOELMBDBM)
	{
		Transform transform = Singleton<JIHMNDGPNMF>.Instance.IJEMHDFEJII(LOFOELMBDBM).transform;
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		GameObject oEKBDIEELED = null;
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.name.Contains(CCADJJBJGKM))
			{
				gameObject = child.gameObject;
			}
			else if (child.name.Contains(NNMBCHKJANP))
			{
				gameObject2 = child.gameObject;
			}
			else if (child.name.Contains(HPFIJNFEMIB))
			{
				oEKBDIEELED = child.gameObject;
			}
		}
		if (gameObject == null || gameObject2 == null)
		{
			return false;
		}
		NKDCPHGMHBM.FLEJFCFPBEE value = new NKDCPHGMHBM.FLEJFCFPBEE(transform.gameObject, gameObject, gameObject2, oEKBDIEELED);
		FHLNCKAHOND.Add(LOFOELMBDBM, value);
		return true;
	}

	public static DIAEJNMOHEA IIBPCFJKPHL(string LOFOELMBDBM, int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		if (FHLNCKAHOND.ContainsKey(LOFOELMBDBM))
		{
			return CELKKNNJFLA(LOFOELMBDBM, FGCMPAFPBJP, KLCPEBDGJAM);
		}
		if (!PHOAHLMBBDK(LOFOELMBDBM))
		{
			return null;
		}
		return CELKKNNJFLA(LOFOELMBDBM, FGCMPAFPBJP, KLCPEBDGJAM);
	}

	public static void MDOBNMNGPPI(DIAEJNMOHEA IIIFEJNFFJM, bool NPAPDIMPIKI = true)
	{
		if (FHLNCKAHOND.TryGetValue(IIIFEJNFFJM.LOFOELMBDBM, out var value))
		{
			value.MDOBNMNGPPI(IIIFEJNFFJM, NPAPDIMPIKI);
		}
	}
}
