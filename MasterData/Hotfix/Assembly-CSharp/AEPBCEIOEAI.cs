using System.Runtime.CompilerServices;
using UnityEngine;

public static class AEPBCEIOEAI
{
	public struct MOCDJABAMKK
	{
		public readonly bool AFFJPPPMDLD;

		public readonly bool OBEGIMMIOPO;

		public readonly Vector2 LPFDLKGBAOD;

		public readonly Vector3 LGGFOHPKGBI;

		public readonly float NMPHIFKHEOH;

		public readonly float PIFEBLBKAIK;

		public MOCDJABAMKK(bool FDHDDJIMNGG, Vector2 LLEFBNOPGNC, Vector3 HPKFHKCGLKF, float KCHHHDKKHIA, float CIAEDNKDLPG)
		{
			AFFJPPPMDLD = true;
			OBEGIMMIOPO = FDHDDJIMNGG;
			LPFDLKGBAOD = LLEFBNOPGNC;
			LGGFOHPKGBI = HPKFHKCGLKF;
			PIFEBLBKAIK = Mathf.Max(0.0001f, CIAEDNKDLPG);
			NMPHIFKHEOH = Mathf.Clamp(KCHHHDKKHIA, 0f, PIFEBLBKAIK);
		}
	}

	public struct JIILCACAPAD
	{
		public bool AFFJPPPMDLD;

		public Vector2 AFHEICMMMNH;

		public Vector2 EMMLLMCKAIC;

		public float AMKGOJBJIKL;
	}

	public const int FFBJKDDINJA = 4;

	private static readonly MOCDJABAMKK[] BJDAOKGEDCI = new MOCDJABAMKK[4];

	[CompilerGenerated]
	private static Camera NPCPBKJBGJB__BackingField;

	public static Camera EIAFEBKMFFJ
	{
		[CompilerGenerated]
		get
		{
			return NPCPBKJBGJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NPCPBKJBGJB__BackingField = value;
		}
	}

	public static int KGMKPEMMGFF
	{
		get
		{
			int num = 0;
			for (int i = 0; i < BJDAOKGEDCI.Length; i++)
			{
				if (BJDAOKGEDCI[i].AFFJPPPMDLD)
				{
					num++;
				}
			}
			return num;
		}
	}

	public static bool DDGAKBEPMKK(Camera NBKOHMKKJII, MOCDJABAMKK FHPEIBHNCNJ, out JIILCACAPAD CLAPMGOLBMG)
	{
		CLAPMGOLBMG = default;
		if (NBKOHMKKJII == null || !FHPEIBHNCNJ.AFFJPPPMDLD)
		{
			return false;
		}
		Vector3 iMBDBDFDNLH = NBKOHMKKJII.WorldToViewportPoint(FHPEIBHNCNJ.LGGFOHPKGBI);
		if (!KHJMECKLPGG(iMBDBDFDNLH) || iMBDBDFDNLH.z <= NBKOHMKKJII.nearClipPlane)
		{
			return false;
		}
		Vector2 POACKOHOEJP;
		if (FHPEIBHNCNJ.OBEGIMMIOPO)
		{
			if (!HEKCKJOJGCG(NBKOHMKKJII.pixelRect, FHPEIBHNCNJ.LPFDLKGBAOD, out POACKOHOEJP))
			{
				return false;
			}
		}
		else
		{
			POACKOHOEJP = new Vector2(iMBDBDFDNLH.x, iMBDBDFDNLH.y);
		}
		Vector3 iMBDBDFDNLH2 = NBKOHMKKJII.WorldToViewportPoint(FHPEIBHNCNJ.LGGFOHPKGBI + NBKOHMKKJII.transform.right * FHPEIBHNCNJ.PIFEBLBKAIK);
		Vector3 iMBDBDFDNLH3 = NBKOHMKKJII.WorldToViewportPoint(FHPEIBHNCNJ.LGGFOHPKGBI + NBKOHMKKJII.transform.up * FHPEIBHNCNJ.PIFEBLBKAIK);
		if (!KHJMECKLPGG(iMBDBDFDNLH2) || !KHJMECKLPGG(iMBDBDFDNLH3))
		{
			return false;
		}
		Vector2 vector = new Vector2(Mathf.Abs(iMBDBDFDNLH2.x - iMBDBDFDNLH.x), Mathf.Abs(iMBDBDFDNLH3.y - iMBDBDFDNLH.y));
		if (!KHJMECKLPGG(vector) || vector.x <= 0.0001f || vector.y <= 0.0001f)
		{
			return false;
		}
		CLAPMGOLBMG = new JIILCACAPAD
		{
			AFFJPPPMDLD = true,
			AFHEICMMMNH = POACKOHOEJP,
			EMMLLMCKAIC = vector,
			AMKGOJBJIKL = Mathf.Clamp01(FHPEIBHNCNJ.NMPHIFKHEOH / Mathf.Max(FHPEIBHNCNJ.PIFEBLBKAIK, 0.0001f))
		};
		return true;
	}

	private static bool KHJMECKLPGG(Vector3 IMBDBDFDNLH)
	{
		if (KHJMECKLPGG(IMBDBDFDNLH.x) && KHJMECKLPGG(IMBDBDFDNLH.y))
		{
			return KHJMECKLPGG(IMBDBDFDNLH.z);
		}
		return false;
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	public static void JEGBJGHMKIF(int ODBABIEKGEG, Vector3 HPKFHKCGLKF, float KCHHHDKKHIA, float CIAEDNKDLPG)
	{
		if (ODBABIEKGEG == 2 || ODBABIEKGEG == 4)
		{
			CHCOHBFJPBN(ODBABIEKGEG, FDHDDJIMNGG: false, Vector2.zero, HPKFHKCGLKF, KCHHHDKKHIA, CIAEDNKDLPG);
		}
	}

	public static void KJBFLKMKIGL(int ODBABIEKGEG, Vector2 LLEFBNOPGNC, Vector3 HPKFHKCGLKF, float KCHHHDKKHIA, float CIAEDNKDLPG)
	{
		if (ODBABIEKGEG == 1 || ODBABIEKGEG == 3)
		{
			CHCOHBFJPBN(ODBABIEKGEG, FDHDDJIMNGG: true, LLEFBNOPGNC, HPKFHKCGLKF, KCHHHDKKHIA, CIAEDNKDLPG);
		}
	}

	public static void HBOONEAAKGD(int ODBABIEKGEG)
	{
		int num = ODBABIEKGEG - 1;
		if (num >= 0 && num < BJDAOKGEDCI.Length)
		{
			BJDAOKGEDCI[num] = default;
		}
	}

	private static bool HEKCKJOJGCG(Rect GIAEBJMCCBN, Vector2 HOCCILHDMBC, out Vector2 POACKOHOEJP)
	{
		if (GIAEBJMCCBN.width <= 0f || GIAEBJMCCBN.height <= 0f)
		{
			POACKOHOEJP = Vector2.zero;
			return false;
		}
		POACKOHOEJP = new Vector2((HOCCILHDMBC.x - GIAEBJMCCBN.x) / GIAEBJMCCBN.width, (HOCCILHDMBC.y - GIAEBJMCCBN.y) / GIAEBJMCCBN.height);
		return KHJMECKLPGG(POACKOHOEJP);
	}

	private static void CHCOHBFJPBN(int ODBABIEKGEG, bool FDHDDJIMNGG, Vector2 LLEFBNOPGNC, Vector3 HPKFHKCGLKF, float KCHHHDKKHIA, float CIAEDNKDLPG)
	{
		int num = ODBABIEKGEG - 1;
		if (!KHJMECKLPGG(HPKFHKCGLKF) || (FDHDDJIMNGG && !KHJMECKLPGG(LLEFBNOPGNC)) || !KHJMECKLPGG(KCHHHDKKHIA) || !KHJMECKLPGG(CIAEDNKDLPG) || CIAEDNKDLPG <= 0f)
		{
			BJDAOKGEDCI[num] = default;
			if (DFBFPIPEODI.FCMAOCEFOGO)
			{
				DFBFPIPEODI.IMEHFOJFKKB.AMBIBGFPJIE(ODBABIEKGEG, "The gameplay Area publisher supplied non-finite coordinates or an invalid radius.");
			}
		}
		else
		{
			BJDAOKGEDCI[num] = new MOCDJABAMKK(FDHDDJIMNGG, LLEFBNOPGNC, HPKFHKCGLKF, KCHHHDKKHIA, CIAEDNKDLPG);
		}
	}

	public static int FMGMCEJGNEJ(Camera NBKOHMKKJII, JIILCACAPAD[] DCPJCKFKKAP)
	{
		if (DCPJCKFKKAP == null || DCPJCKFKKAP.Length < 4)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			if (BJDAOKGEDCI[i].AFFJPPPMDLD && DDGAKBEPMKK(NBKOHMKKJII, BJDAOKGEDCI[i], out var CLAPMGOLBMG))
			{
				DCPJCKFKKAP[i] = CLAPMGOLBMG;
				num++;
			}
			else
			{
				DCPJCKFKKAP[i] = default;
			}
		}
		return num;
	}

	public static void BHNNKCGGBLK(Camera NBKOHMKKJII)
	{
		EIAFEBKMFFJ = NBKOHMKKJII;
	}

	private static bool KHJMECKLPGG(Vector2 IMBDBDFDNLH)
	{
		if (KHJMECKLPGG(IMBDBDFDNLH.x))
		{
			return KHJMECKLPGG(IMBDBDFDNLH.y);
		}
		return false;
	}

	public static bool HMBHCJBBEBO(int ODBABIEKGEG, out MOCDJABAMKK FHPEIBHNCNJ)
	{
		int num = ODBABIEKGEG - 1;
		if (num < 0 || num >= BJDAOKGEDCI.Length)
		{
			FHPEIBHNCNJ = default;
			return false;
		}
		FHPEIBHNCNJ = BJDAOKGEDCI[num];
		return FHPEIBHNCNJ.AFFJPPPMDLD;
	}

	public static void KGMHJINBNED()
	{
		for (int i = 0; i < BJDAOKGEDCI.Length; i++)
		{
			BJDAOKGEDCI[i] = default;
		}
	}
}
