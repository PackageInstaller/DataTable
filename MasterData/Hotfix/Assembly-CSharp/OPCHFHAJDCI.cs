using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

internal sealed class OPCHFHAJDCI : IFAFKFBACLD
{
	private enum ONEBGBCEABL
	{
		Fixed,
		Follow,
		Depot
	}

	private static List<NOIBENINIII> POGMDINMJJM = new List<NOIBENINIII>(64);

	[CompilerGenerated]
	private readonly uint OKCJANNEIFN__BackingField;

	[CompilerGenerated]
	private readonly object GCIBALJECAF__BackingField;

	[CompilerGenerated]
	private bool OFMCGKJLHJF__BackingField;

	[CompilerGenerated]
	private EIPCANBJING ENNFEFLOICL__BackingField;

	[CompilerGenerated]
	private int PMDBFIMEKIF__BackingField;

	[CompilerGenerated]
	private int IAENDOKNNEN__BackingField;

	[CompilerGenerated]
	private float PLJBHNIJBDD__BackingField;

	[CompilerGenerated]
	private float KGJBGHGKGLF__BackingField;

	[CompilerGenerated]
	private float LFAEIAJEMON__BackingField;

	[CompilerGenerated]
	private LNBPIIFMEAF OINMNHMCCOL__BackingField;

	private Vector3 OJGFPPLBFKP;

	private Quaternion OJDJFGJBFHD = Quaternion.identity;

	private float CMDPGMENBAB = 1f;

	private bool JLCHDMDBEKB;

	private Vector3 PCDCFJLBPFP;

	private Quaternion OGKBIMAGBLO;

	private Quaternion OBNPFBEFHJG = Quaternion.identity;

	private bool GAJCNDLAMMI;

	[CompilerGenerated]
	private JIBFEDKNCFB ICDNFONEGFH__BackingField;

	private ONEBGBCEABL AEDMHHDEKNE;

	private Vector3 ICILHKFPHBL;

	private Transform BCJOCFGJIIN;

	private uint KNNFIKICKPI;

	private bool FHKJIBGONFP;

	private bool MAINBNFHKLK;

	private bool DNDIONNPBML;

	private Vector3 OLLLADCCIML = Vector3.forward;

	public uint OMLJOLDNBOE
	{
		[CompilerGenerated]
		get
		{
			return OKCJANNEIFN__BackingField;
		}
	}

	public object GIHKAGKCKEL
	{
		[CompilerGenerated]
		get
		{
			return GCIBALJECAF__BackingField;
		}
	}

	public bool JEKKLONAJKK
	{
		[CompilerGenerated]
		get
		{
			return OFMCGKJLHJF__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			OFMCGKJLHJF__BackingField = value;
		}
	}

	public EIPCANBJING ILMHHMIHCFL
	{
		[CompilerGenerated]
		get
		{
			return ENNFEFLOICL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENNFEFLOICL__BackingField = value;
		}
	}

	public int HDGKINHCLNP
	{
		[CompilerGenerated]
		get
		{
			return PMDBFIMEKIF__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			PMDBFIMEKIF__BackingField = value;
		}
	}

	public int LEIDNHDEHGJ
	{
		[CompilerGenerated]
		get
		{
			return IAENDOKNNEN__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			IAENDOKNNEN__BackingField = value;
		}
	}

	public float AAMOKIDNHEK
	{
		[CompilerGenerated]
		get
		{
			return PLJBHNIJBDD__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			PLJBHNIJBDD__BackingField = value;
		}
	}

	public float PICJABEICKF
	{
		[CompilerGenerated]
		get
		{
			return KGJBGHGKGLF__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			KGJBGHGKGLF__BackingField = value;
		}
	}

	public float ENLOECOFIDL
	{
		[CompilerGenerated]
		get
		{
			return LFAEIAJEMON__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			LFAEIAJEMON__BackingField = value;
		}
	}

	public LNBPIIFMEAF HFMEINEPBBE
	{
		[CompilerGenerated]
		get
		{
			return OINMNHMCCOL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OINMNHMCCOL__BackingField = value;
		}
	}

	public Quaternion JDJFNGBBPJK
	{
		get
		{
			Quaternion quaternion = ((AEDMHHDEKNE == ONEBGBCEABL.Follow && BCJOCFGJIIN != null) ? BCJOCFGJIIN.rotation : OJDJFGJBFHD);
			Vector3 vector = Vector3.ProjectOnPlane(quaternion * Vector3.forward, Vector3.up);
			if (!(vector.sqrMagnitude > 0.0001f))
			{
				return quaternion;
			}
			return Quaternion.LookRotation(vector.normalized, Vector3.up);
		}
	}

	public Vector3 FFLFLJPOPHF
	{
		get
		{
			if (!JLCHDMDBEKB)
			{
				return JDJFNGBBPJK * Vector3.back;
			}
			return PCDCFJLBPFP;
		}
	}

	private float ICMAGBBEHGC => OJGFPPLBFKP.y + 1f;

	private Quaternion CPBEFHJPEGL
	{
		get
		{
			Quaternion quaternion = JDJFNGBBPJK;
			if (!GAJCNDLAMMI || quaternion != OGKBIMAGBLO)
			{
				OGKBIMAGBLO = quaternion;
				OBNPFBEFHJG = Quaternion.Inverse(quaternion);
				GAJCNDLAMMI = true;
			}
			return OBNPFBEFHJG;
		}
	}

	public Vector3 CLBABLFGBFG => OJGFPPLBFKP * 2f;

	public JIBFEDKNCFB NNJELAHPNIH
	{
		[CompilerGenerated]
		get
		{
			return ICDNFONEGFH__BackingField;
		}
		[CompilerGenerated]
		internal set
		{
			ICDNFONEGFH__BackingField = value;
		}
	}

	private bool HFFHGFFPCDH()
	{
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			return false;
		}
		POGMDINMJJM.Clear();
		gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.InterationEntity, ref POGMDINMJJM);
		bool result = false;
		for (int i = 0; i < POGMDINMJJM.Count; i++)
		{
			NOIBENINIII nOIBENINIII = POGMDINMJJM.get_Item(i);
			if (nOIBENINIII?.EECLMFDFDOC != null && nOIBENINIII.EECLMFDFDOC.KDILAFCPNBE == KNNFIKICKPI)
			{
				ICILHKFPHBL = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
				KNNFIKICKPI = 0u;
				result = true;
				break;
			}
		}
		POGMDINMJJM.Clear();
		return result;
	}

	public Vector3 EGCJLNBOIAB(Vector3 HGPJDIAPPIH)
	{
		EFGFALMINEO(out var OEKBDIEELED);
		if (HFMEINEPBBE == LNBPIIFMEAF.Box)
		{
			if (JLCHDMDBEKB)
			{
				return JEALBLFJMKK(OEKBDIEELED);
			}
			float x = Mathf.Clamp(OGAAJBLHODE(HGPJDIAPPIH, OEKBDIEELED).x, (0f - OJGFPPLBFKP.x) * 0.8f, OJGFPPLBFKP.x * 0.8f);
			return OEKBDIEELED + JDJFNGBBPJK * new Vector3(x, 0f, 0f - (OJGFPPLBFKP.z + CMDPGMENBAB));
		}
		if (NNJELAHPNIH.LPPCENGLFMO)
		{
			return NNJELAHPNIH.MJKMNCDMMKE;
		}
		Vector3 vector = HGPJDIAPPIH - OEKBDIEELED;
		vector.y = 0f;
		Vector3 vector2 = ((vector.magnitude < 0.01f) ? OLLLADCCIML : vector.normalized);
		return OEKBDIEELED + vector2 * NNJELAHPNIH.CPCMMLIGENA;
	}

	public void GBAFNLNLGGD()
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII != null)
		{
			GLGCEOLENGP(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI);
		}
	}

	public void LJKCEOMAKPP()
	{
		if (DNDIONNPBML)
		{
			DNDIONNPBML = false;
			KKEOKEBKONI.BPHECINOEEH(this);
		}
	}

	public bool LBPBCLICLMB(Vector3 HGPJDIAPPIH)
	{
		if (!EFGFALMINEO(out var OEKBDIEELED))
		{
			return false;
		}
		if (HFMEINEPBBE == LNBPIIFMEAF.Box)
		{
			if (JLCHDMDBEKB)
			{
				float num = Vector3.Dot(JEALBLFJMKK(OEKBDIEELED) - OEKBDIEELED, PCDCFJLBPFP);
				if (Vector3.Dot(HGPJDIAPPIH - OEKBDIEELED, PCDCFJLBPFP) >= num - 0.3f)
				{
					return true;
				}
				return false;
			}
			if (OGAAJBLHODE(HGPJDIAPPIH, OEKBDIEELED).z <= 0f - (OJGFPPLBFKP.z + CMDPGMENBAB) + 0.3f)
			{
				return true;
			}
			return NNANHFAGKBI(HGPJDIAPPIH) == EIPCANBJING.Inside;
		}
		float num2 = NFGGKNFMHFC(HGPJDIAPPIH);
		if (num2 >= 0f)
		{
			return num2 <= NNJELAHPNIH.CPCMMLIGENA + 0.3f;
		}
		return false;
	}

	public void BCFDGEGLHOO(Transform PAHPBBBPIBC)
	{
		AEDMHHDEKNE = ONEBGBCEABL.Follow;
		BCJOCFGJIIN = PAHPBBBPIBC;
		KNNFIKICKPI = 0u;
		FHKJIBGONFP = false;
	}

	public string EDCJICJLMJO(float NGGLJOIMHDF)
	{
		EFGFALMINEO(out var OEKBDIEELED);
		string text = ((HFMEINEPBBE == LNBPIIFMEAF.Box) ? ($"box size=({CLBABLFGBFG.x:F1},{CLBABLFGBFG.y:F1},{CLBABLFGBFG.z:F1}) margin={CMDPGMENBAB:F1}" + " return=" + (JLCHDMDBEKB ? "away" : "back")) : $"circle r1={NNJELAHPNIH.GJLIHAJEGHC:F1} ret={NNJELAHPNIH.CPCMMLIGENA:F1}");
		return $"zone={OMLJOLDNBOE} enabled={JEKKLONAJKK} relation={ILMHHMIHCFL} center=({OEKBDIEELED.x:F1},{OEKBDIEELED.y:F1},{OEKBDIEELED.z:F1}) {text} " + $"fail={HDGKINHCLNP} fuse={LEIDNHDEHGJ} cooldown={HGAEJCKCOMH(NGGLJOIMHDF):F0}s wallDormant={MAINBNFHKLK}";
	}

	public float HGAEJCKCOMH(float NGGLJOIMHDF)
	{
		return Mathf.Max(0f, AAMOKIDNHEK - NGGLJOIMHDF);
	}

	public float KJEDFPBOMOM(Vector3 HGPJDIAPPIH)
	{
		return Vector3.Distance(HGPJDIAPPIH, EGCJLNBOIAB(HGPJDIAPPIH));
	}

	public void EEKPOKFMFIJ(Vector3 MICLJJNHJEA, Quaternion LLKOLAIIBDB, float CGLGEOEAIBH)
	{
		EEKPOKFMFIJ(MICLJJNHJEA, LLKOLAIIBDB, CGLGEOEAIBH, Vector3.zero);
	}

	public void IONMGKDACKH(uint OPKGGMEDAML)
	{
		AEDMHHDEKNE = ONEBGBCEABL.Depot;
		KNNFIKICKPI = OPKGGMEDAML;
		BCJOCFGJIIN = null;
		FHKJIBGONFP = false;
	}

	public void GLGCEOLENGP(Vector3 JOAIKBAPKHA)
	{
		if (HFMEINEPBBE == LNBPIIFMEAF.Box)
		{
			if (!EFGFALMINEO(out var OEKBDIEELED))
			{
				MAINBNFHKLK = true;
			}
			else
			{
				MAINBNFHKLK = OGAAJBLHODE(JOAIKBAPKHA, OEKBDIEELED).z > OJGFPPLBFKP.z;
			}
		}
		else
		{
			MAINBNFHKLK = false;
		}
	}

	private Vector3 OGAAJBLHODE(Vector3 MJKKFAGFKPA, Vector3 OEKBDIEELED)
	{
		return CPBEFHJPEGL * (MJKKFAGFKPA - OEKBDIEELED);
	}

	public void BCFDGEGLHOO(Vector3 OEKBDIEELED)
	{
		AEDMHHDEKNE = ONEBGBCEABL.Fixed;
		ICILHKFPHBL = OEKBDIEELED;
		BCJOCFGJIIN = null;
		KNNFIKICKPI = 0u;
		FHKJIBGONFP = false;
	}

	private Vector3 JEALBLFJMKK(Vector3 OEKBDIEELED)
	{
		Vector3 vector = CPBEFHJPEGL * PCDCFJLBPFP;
		float num = float.MaxValue;
		if (Mathf.Abs(vector.x) > 0.0001f)
		{
			num = Mathf.Min(num, OJGFPPLBFKP.x / Mathf.Abs(vector.x));
		}
		if (Mathf.Abs(vector.z) > 0.0001f)
		{
			num = Mathf.Min(num, OJGFPPLBFKP.z / Mathf.Abs(vector.z));
		}
		return OEKBDIEELED + PCDCFJLBPFP * (num + CMDPGMENBAB);
	}

	public bool EFGFALMINEO(out Vector3 OEKBDIEELED)
	{
		OEKBDIEELED = ICILHKFPHBL;
		switch (AEDMHHDEKNE)
		{
		case ONEBGBCEABL.Depot:
			if (KNNFIKICKPI != 0 && !HFFHGFFPCDH())
			{
				return false;
			}
			OEKBDIEELED = ICILHKFPHBL;
			return true;
		case ONEBGBCEABL.Follow:
			if (BCJOCFGJIIN == null)
			{
				if (!FHKJIBGONFP)
				{
					FHKJIBGONFP = true;
					ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] zone={OMLJOLDNBOE} 圆心 Transform 已销毁,退回最后已知圆心并需人工处理");
				}
				return false;
			}
			OEKBDIEELED = BCJOCFGJIIN.position;
			ICILHKFPHBL = OEKBDIEELED;
			return true;
		default:
			return true;
		}
	}

	public bool DNKNBABAIKK(NOIBENINIII AGFOOEIJDHF, Vector3 BLDENLPOKIM, ref Vector3 LNMBPJHDCHD)
	{
		if (!JEKKLONAJKK)
		{
			return false;
		}
		if (!EFGFALMINEO(out var OEKBDIEELED))
		{
			return false;
		}
		if (HFMEINEPBBE == LNBPIIFMEAF.Box)
		{
			Vector3 vector = OGAAJBLHODE(BLDENLPOKIM, OEKBDIEELED);
			if (Mathf.Abs(vector.x) > OJGFPPLBFKP.x || Mathf.Abs(vector.y) > ICMAGBBEHGC || vector.z > OJGFPPLBFKP.z + 3f)
			{
				return false;
			}
			if (MAINBNFHKLK)
			{
				if (vector.z <= OJGFPPLBFKP.z)
				{
					MAINBNFHKLK = false;
				}
				return false;
			}
			Vector3 vector2 = CPBEFHJPEGL * LNMBPJHDCHD;
			if (vector2.z <= 0f || vector.z + vector2.z <= OJGFPPLBFKP.z)
			{
				return false;
			}
			vector2.z = Mathf.Max(0f, OJGFPPLBFKP.z - vector.z);
			LNMBPJHDCHD = JDJFNGBBPJK * vector2;
			return true;
		}
		return false;
	}

	public Vector3 AJPCHLDBHPH()
	{
		EFGFALMINEO(out var OEKBDIEELED);
		if (HFMEINEPBBE == LNBPIIFMEAF.Box)
		{
			if (JLCHDMDBEKB)
			{
				return JEALBLFJMKK(OEKBDIEELED);
			}
			return OEKBDIEELED + JDJFNGBBPJK * new Vector3(0f, 0f, 0f - (OJGFPPLBFKP.z + CMDPGMENBAB));
		}
		return OEKBDIEELED;
	}

	private bool DMHODKNEKOO(float DCNANCGEOOA)
	{
		if (NNJELAHPNIH.HDFIMBHMIFK > 0f && DCNANCGEOOA < 0f - NNJELAHPNIH.HDFIMBHMIFK)
		{
			return false;
		}
		if (NNJELAHPNIH.OKCEAHPFAHH > 0f && DCNANCGEOOA > NNJELAHPNIH.OKCEAHPFAHH)
		{
			return false;
		}
		return true;
	}

	public void EEKPOKFMFIJ(Vector3 MICLJJNHJEA, Quaternion LLKOLAIIBDB, float CGLGEOEAIBH, Vector3 FBEJPLDGOGK)
	{
		HFMEINEPBBE = LNBPIIFMEAF.Box;
		OJGFPPLBFKP = MICLJJNHJEA * 0.5f;
		OJDJFGJBFHD = LLKOLAIIBDB;
		CMDPGMENBAB = CGLGEOEAIBH;
		FBEJPLDGOGK.y = 0f;
		JLCHDMDBEKB = FBEJPLDGOGK.sqrMagnitude > 0.0001f;
		PCDCFJLBPFP = (JLCHDMDBEKB ? FBEJPLDGOGK.normalized : Vector3.zero);
		GAJCNDLAMMI = false;
		GBAFNLNLGGD();
	}

	public OPCHFHAJDCI(object AGFOOEIJDHF, uint JJHIEGJDPCP, in JIBFEDKNCFB EGDBNFCGDDA)
	{
		GCIBALJECAF__BackingField = AGFOOEIJDHF;
		OKCJANNEIFN__BackingField = JJHIEGJDPCP;
		NNJELAHPNIH = EGDBNFCGDDA;
	}

	public EIPCANBJING NNANHFAGKBI(Vector3 JOAIKBAPKHA)
	{
		if (!EFGFALMINEO(out var OEKBDIEELED))
		{
			return ILMHHMIHCFL;
		}
		if (HFMEINEPBBE == LNBPIIFMEAF.Box)
		{
			if (JLCHDMDBEKB)
			{
				Vector3 vector = OGAAJBLHODE(JOAIKBAPKHA, OEKBDIEELED);
				bool flag = Mathf.Abs(vector.x) <= OJGFPPLBFKP.x && Mathf.Abs(vector.y) <= ICMAGBBEHGC && Mathf.Abs(vector.z) <= OJGFPPLBFKP.z;
				ILMHHMIHCFL = ((!flag) ? EIPCANBJING.Inside : EIPCANBJING.Beyond1);
				return ILMHHMIHCFL;
			}
			Vector3 vector2 = OGAAJBLHODE(JOAIKBAPKHA, OEKBDIEELED);
			if (!(Mathf.Abs(vector2.x) <= OJGFPPLBFKP.x) || !(Mathf.Abs(vector2.y) <= ICMAGBBEHGC) || vector2.z < 0f - OJGFPPLBFKP.z || vector2.z > OJGFPPLBFKP.z + 3f)
			{
				ILMHHMIHCFL = EIPCANBJING.Inside;
			}
			else if (vector2.z > OJGFPPLBFKP.z)
			{
				ILMHHMIHCFL = EIPCANBJING.Beyond2;
			}
			else
			{
				ILMHHMIHCFL = EIPCANBJING.Beyond1;
			}
			return ILMHHMIHCFL;
		}
		Vector3 vector3 = JOAIKBAPKHA - OEKBDIEELED;
		if (!DMHODKNEKOO(vector3.y))
		{
			ILMHHMIHCFL = EIPCANBJING.Inside;
			return ILMHHMIHCFL;
		}
		vector3.y = 0f;
		float magnitude = vector3.magnitude;
		if (magnitude > 0.01f)
		{
			OLLLADCCIML = vector3 / magnitude;
		}
		float gJLIHAJEGHC = NNJELAHPNIH.GJLIHAJEGHC;
		float num = NNJELAHPNIH.GJLIHAJEGHC - 0.5f;
		EIPCANBJING eIPCANBJING = ILMHHMIHCFL;
		if (eIPCANBJING == EIPCANBJING.Inside)
		{
			if (magnitude > gJLIHAJEGHC)
			{
				ILMHHMIHCFL = EIPCANBJING.Beyond1;
			}
		}
		else
		{
			ILMHHMIHCFL = ((magnitude <= num) ? EIPCANBJING.Inside : EIPCANBJING.Beyond1);
		}
		return ILMHHMIHCFL;
	}

	public float NFGGKNFMHFC(Vector3 JOAIKBAPKHA)
	{
		if (!EFGFALMINEO(out var OEKBDIEELED))
		{
			return -1f;
		}
		Vector3 vector = JOAIKBAPKHA - OEKBDIEELED;
		vector.y = 0f;
		return vector.magnitude;
	}

	public void MNLECGOPEDO()
	{
		HFMEINEPBBE = LNBPIIFMEAF.Circle;
		GBAFNLNLGGD();
	}

	public void LFNEFACOCFA()
	{
		if (!DNDIONNPBML)
		{
			DNDIONNPBML = true;
			KKEOKEBKONI.LDLOOKIHCMO(this);
		}
	}
}
