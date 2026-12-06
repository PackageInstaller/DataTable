using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using TMPro;
using UnityEngine;

public class EKKKHKMDFCI
{
	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private uint IMJLGLDOPMA__BackingField;

	[CompilerGenerated]
	private uint PMOBLIAFKKA__BackingField;

	public Vector3 PKGABAEELAA;

	[CompilerGenerated]
	private readonly KHIMDKCCACB HGACHNICIFD__BackingField;

	[CompilerGenerated]
	private bool GFGNNFIMMHP__BackingField;

	[CompilerGenerated]
	private FBHPLDDAAHO EAEJMKJMIII__BackingField;

	public Dictionary<uint, uint> PHFFNAIKDEA = new Dictionary<uint, uint>();

	[CompilerGenerated]
	private readonly GameObject GKINJMGHDFH__BackingField;

	public GameObject NOICOLKBNDL;

	public TextMeshPro IPKGEBAGAPD;

	private GameObject PFIKKHLKCJB;

	private uint CODIGLFOKAK;

	[CompilerGenerated]
	private uint FFPBADDCHBG__BackingField;

	private List<GEJLNMPOCNL> AKPDMDMOEBL = new List<GEJLNMPOCNL>();

	[CompilerGenerated]
	private readonly List<uint> IAENIEOEINF__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<uint> PLMBIBFBCCL__BackingField = new List<uint>();

	private FDAPNGJEHHM OBKFIFDAHNF;

	private uint DPAHHABNHMB;

	private static List<PEMCNICCLIB> FBIBECOBLON = new List<PEMCNICCLIB>();

	private GameObject LBGBGPGFFOI;

	private GameObject HHJMKBNCPHP;

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public uint IPPJBPEBEMD
	{
		[CompilerGenerated]
		get
		{
			return IMJLGLDOPMA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMJLGLDOPMA__BackingField = value;
		}
	}

	public uint JEEGDEKJANE
	{
		[CompilerGenerated]
		get
		{
			return PMOBLIAFKKA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PMOBLIAFKKA__BackingField = value;
		}
	}

	public KHIMDKCCACB AKFBPHIKGDJ
	{
		[CompilerGenerated]
		get
		{
			return HGACHNICIFD__BackingField;
		}
	}

	public bool BOIAHKJAFJB
	{
		[CompilerGenerated]
		get
		{
			return GFGNNFIMMHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GFGNNFIMMHP__BackingField = value;
		}
	}

	public FBHPLDDAAHO CNDEEBMOEBB
	{
		[CompilerGenerated]
		get
		{
			return EAEJMKJMIII__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EAEJMKJMIII__BackingField = value;
		}
	}

	public KNEIEALBCIK.LMHBIGFEIHG AADCAMIDAFA
	{
		get
		{
			if (CNDEEBMOEBB != null && Singleton<KMLMIFNHHKP>.Instance.FJDFLINCLEK)
			{
				return (KNEIEALBCIK.LMHBIGFEIHG)CNDEEBMOEBB.LKKDKMMMOKM;
			}
			return (KNEIEALBCIK.LMHBIGFEIHG)AKFBPHIKGDJ.LKKDKMMMOKM;
		}
	}

	public KNEIEALBCIK.LMHBIGFEIHG DKHGHIBLNED
	{
		get
		{
			if (CNDEEBMOEBB != null)
			{
				return (KNEIEALBCIK.LMHBIGFEIHG)CNDEEBMOEBB.LKKDKMMMOKM;
			}
			return (KNEIEALBCIK.LMHBIGFEIHG)AKFBPHIKGDJ.LKKDKMMMOKM;
		}
	}

	public int OPIENLGBLEN
	{
		get
		{
			if (CNDEEBMOEBB != null && Singleton<KMLMIFNHHKP>.Instance.FJDFLINCLEK)
			{
				return (int)CNDEEBMOEBB.PJMGIDJGFCL;
			}
			return (int)AKFBPHIKGDJ.PJMGIDJGFCL;
		}
	}

	public GameObject GOOKFMAHKFF
	{
		[CompilerGenerated]
		get
		{
			return GKINJMGHDFH__BackingField;
		}
	}

	public uint MNBJCAMLDAP
	{
		[CompilerGenerated]
		get
		{
			return FFPBADDCHBG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FFPBADDCHBG__BackingField = value;
		}
	}

	public List<uint> CPOALNHNLDA
	{
		[CompilerGenerated]
		get
		{
			return IAENIEOEINF__BackingField;
		}
	}

	public List<uint> EPPCGJOCALJ
	{
		[CompilerGenerated]
		get
		{
			return PLMBIBFBCCL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PLMBIBFBCCL__BackingField = value;
		}
	}

	public Vector2Int NDBMNPAJNFP => MonopolyV2GridConfig.PHKHLMKFBDB((int)BJHIGAPDGBP);

	private void IANHNCIEFEL()
	{
		if (AKFBPHIKGDJ.MAHJLANKDOE == 0)
		{
			return;
		}
		AMBOBCBHDLA dataById = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(AKFBPHIKGDJ.MAHJLANKDOE);
		if (dataById == null)
		{
			return;
		}
		if (LBGBGPGFFOI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LBGBGPGFFOI);
			LBGBGPGFFOI = null;
		}
		string text = KNEIEALBCIK.INIBJNGNEPB + "/" + dataById.MAHJLANKDOE + ".prefab";
		LBGBGPGFFOI = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text);
		if (LBGBGPGFFOI == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"MapResource找不到对应的部件资源:{text}, id:{AKFBPHIKGDJ.MAHJLANKDOE}");
			return;
		}
		if (PFIKKHLKCJB == null)
		{
			PFIKKHLKCJB = new GameObject("BuildingRoot");
			PFIKKHLKCJB.transform.SetParent(GOOKFMAHKFF.transform, worldPositionStays: false);
		}
		LBGBGPGFFOI.transform.SetParent(PFIKKHLKCJB.transform, worldPositionStays: false);
		LBGBGPGFFOI.transform.localPosition = new Vector3(0f, (float)AKFBPHIKGDJ.MAFPOFELALC, 0f);
		LBGBGPGFFOI.transform.localRotation = Quaternion.Euler(0f, (float)AKFBPHIKGDJ.LLKOLAIIBDB, 0f);
	}

	public void LDOOFNLNCDJ<T>(T DKCCIKDMMLJ) where T : class, PEMCNICCLIB, new()
	{
		foreach (GEJLNMPOCNL item in AKPDMDMOEBL)
		{
			item.LDOOFNLNCDJ(DKCCIKDMMLJ);
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (GEJLNMPOCNL item in AKPDMDMOEBL)
		{
			item.GCOIBHGFMOC();
		}
		AKPDMDMOEBL.Clear();
		Singleton<LBGHPDPDKBJ>.Instance.NALMLFBHNBK(OBKFIFDAHNF);
		OBKFIFDAHNF = null;
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LBGBGPGFFOI);
		LBGBGPGFFOI = null;
		IPKGEBAGAPD = null;
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NOICOLKBNDL);
		NOICOLKBNDL = null;
		EPPCGJOCALJ.Clear();
	}

	private Vector3 DGEBIEBEKOM(Vector3 NMKNAJPAIIM)
	{
		return Singleton<GAHOKFNCHNN>.Instance.NKAPEHMHMDB.WorldToScreenPoint(NMKNAJPAIIM);
	}

	public void KNNFAOCCEKM(uint ADGAEJOCILH)
	{
		if (!EPPCGJOCALJ.Contains(ADGAEJOCILH))
		{
			EPPCGJOCALJ.Add(ADGAEJOCILH);
		}
	}

	private void JOEBNCGDKCI()
	{
		CPOALNHNLDA.Clear();
		PHFFNAIKDEA.Clear();
		string eFBNCCHMFCE = ((CNDEEBMOEBB != null) ? CNDEEBMOEBB.PJEBOOMDMLN : AKFBPHIKGDJ.PJEBOOMDMLN);
		PPFFPNFJBPA.BCOENDIHMAE.CMAAAGGFBDD(eFBNCCHMFCE, JBDJIHGGPOJ.GCGEMBKLNGF);
		int num = PPFFPNFJBPA.BCOENDIHMAE.PLOJGEPEHHL();
		for (int i = 0; i < num / 2; i++)
		{
			uint num2 = (uint)PPFFPNFJBPA.BCOENDIHMAE.FCIIPMMABOG();
			uint num3 = (uint)PPFFPNFJBPA.BCOENDIHMAE.FCIIPMMABOG();
			if (PHFFNAIKDEA.ContainsKey(num2))
			{
				JPEAOPCAEDK.MLMGJKIELBH($"monopoly_map_point has same next_point, id = {AKFBPHIKGDJ.IHCHOJFOAAJ}, mapId = {AKFBPHIKGDJ.DPDJMCJOHHP}, point_id = {AKFBPHIKGDJ.ALHBKKJKIEO}");
			}
			else
			{
				PHFFNAIKDEA.Add(num2, num3);
			}
			if (num3 == 1)
			{
				CPOALNHNLDA.Add(num2);
			}
		}
	}

	public T BHABIDDLHHO<T>() where T : class, PEMCNICCLIB
	{
		foreach (GEJLNMPOCNL item in AKPDMDMOEBL)
		{
			T val = item.BHABIDDLHHO<T>();
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}

	public void PCAOGANCGPC(GEJLNMPOCNL MOOIAKONNFG)
	{
		AKPDMDMOEBL.Add(MOOIAKONNFG);
	}

	public void AAHAFAJOEDN(PEMCNICCLIB DKCCIKDMMLJ)
	{
		foreach (GEJLNMPOCNL item in AKPDMDMOEBL)
		{
			if (item.CAECBNLNHBG() == DKCCIKDMMLJ.OBELIANFOBH)
			{
				item.AAHAFAJOEDN(DKCCIKDMMLJ);
				break;
			}
		}
	}

	private void EIDCJCEGPHG()
	{
		if (NOICOLKBNDL == null)
		{
			NOICOLKBNDL = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(KNEIEALBCIK.JHBNBBBLGNE, GOOKFMAHKFF.transform);
			Vector3 localPosition = NOICOLKBNDL.transform.localPosition;
			localPosition.y = KNEIEALBCIK.HAJADDCHJCO;
			NOICOLKBNDL.transform.localPosition = localPosition;
			if (NOICOLKBNDL != null)
			{
				IPKGEBAGAPD = NOICOLKBNDL.GetComponent<TextMeshPro>();
			}
		}
		if (!(IPKGEBAGAPD == null))
		{
			int num = Singleton<HNODGCDADKL>.Instance.HPNMHFIOGFC(OPIENLGBLEN);
			if (num > MNBJCAMLDAP)
			{
				Singleton<CKLDCNIBFAG>.Instance.DMMDEGIMLJD(BJHIGAPDGBP, KNEIEALBCIK.ILAJMCACLDM, 2f);
			}
			MNBJCAMLDAP = (uint)num;
			IPKGEBAGAPD.text = num.ToString();
		}
	}

	public void BIOGBAMNJCB(uint CNHOCHNLFNM)
	{
		if (CODIGLFOKAK == CNHOCHNLFNM)
		{
			HHJMKBNCPHP.KJKHOEOBEPE(JLDANEKNAAH: false);
			LBGBGPGFFOI.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		OAOJAPKLNJB dataById = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(CNHOCHNLFNM);
		if (dataById == null)
		{
			return;
		}
		AMBOBCBHDLA dataById2 = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(dataById.LMCOACNPLMM);
		if (dataById2 == null)
		{
			return;
		}
		LBGBGPGFFOI.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (HHJMKBNCPHP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HHJMKBNCPHP);
			HHJMKBNCPHP = null;
		}
		string text = KNEIEALBCIK.INIBJNGNEPB + "/" + dataById2.MAHJLANKDOE + ".prefab";
		HHJMKBNCPHP = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text);
		if (HHJMKBNCPHP == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"MapResource找不到对应的部件资源:{text}, id:{dataById.LMCOACNPLMM}");
			return;
		}
		HHJMKBNCPHP.transform.SetParent(PFIKKHLKCJB.transform, worldPositionStays: false);
		HHJMKBNCPHP.transform.localPosition = new Vector3(0f, (float)AKFBPHIKGDJ.MAFPOFELALC, 0f);
		HHJMKBNCPHP.transform.localRotation = Quaternion.Euler(0f, (float)AKFBPHIKGDJ.LLKOLAIIBDB, 0f);
		Renderer[] componentsInChildren = HHJMKBNCPHP.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].transform.GGIKAPJFCNL<BuildingFlash>();
		}
	}

	public void LCBEOGLBPLG<T>(List<T> PHAFFOHIKHL) where T : class, PEMCNICCLIB
	{
		if (PHAFFOHIKHL == null)
		{
			return;
		}
		PHAFFOHIKHL.Clear();
		foreach (GEJLNMPOCNL item in AKPDMDMOEBL)
		{
			T val = item.BHABIDDLHHO<T>();
			if (val != null)
			{
				PHAFFOHIKHL.Add(val);
			}
		}
	}

	private bool EJNPKDAADCL(Vector3 POACKOHOEJP)
	{
		if (POACKOHOEJP.x >= 0f && POACKOHOEJP.x <= 1f && POACKOHOEJP.y >= 0f)
		{
			return POACKOHOEJP.y <= 1f;
		}
		return false;
	}

	public void BHABIDDLHHO<T>(List<PEMCNICCLIB> IFHPGKIMHKD) where T : class, PEMCNICCLIB
	{
		IFHPGKIMHKD.Clear();
		foreach (GEJLNMPOCNL item in AKPDMDMOEBL)
		{
			item.BHABIDDLHHO<T>(IFHPGKIMHKD);
		}
	}

	public void FONKDPBJGFO(bool DKBFNEIIAOE)
	{
		if (BOIAHKJAFJB)
		{
			if (DKBFNEIIAOE)
			{
				BNLKIOHNJMA(CNDEEBMOEBB.MPFKIJFGFHJ);
				OBKFIFDAHNF?.LJKDKNBEOJM(CNDEEBMOEBB.GOCOCICHBDO == 0);
				Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<AHDBIEJMJBN>(BJHIGAPDGBP, AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Normal);
				BJHIGAPDGBP = CNDEEBMOEBB.ALHBKKJKIEO;
				IPPJBPEBEMD = CNDEEBMOEBB.GMCHBPOPBLL;
				JEEGDEKJANE = CNDEEBMOEBB.CIDPHPNEPHN;
				MNBJCAMLDAP = CNDEEBMOEBB.PJMGIDJGFCL;
				JOEBNCGDKCI();
				APNDOPEDCFM();
			}
			else
			{
				BNLKIOHNJMA(DPAHHABNHMB);
				OBKFIFDAHNF?.LJKDKNBEOJM(AKFBPHIKGDJ.GOCOCICHBDO == 0);
				BCFKDBAHPAI<AHDBIEJMJBN>();
				BJHIGAPDGBP = AKFBPHIKGDJ.ALHBKKJKIEO;
				IPPJBPEBEMD = AKFBPHIKGDJ.GMCHBPOPBLL;
				JEEGDEKJANE = AKFBPHIKGDJ.CIDPHPNEPHN;
				MNBJCAMLDAP = AKFBPHIKGDJ.PJMGIDJGFCL;
				JOEBNCGDKCI();
				APNDOPEDCFM();
			}
		}
	}

	public PEMCNICCLIB BHABIDDLHHO<T>(int DBCJOJGIAGB) where T : class, PEMCNICCLIB
	{
		foreach (GEJLNMPOCNL item in AKPDMDMOEBL)
		{
			if (item.CAECBNLNHBG() == DBCJOJGIAGB)
			{
				return item.BHABIDDLHHO<T>();
			}
		}
		return null;
	}

	public void FHDCALIHFAP(FBHPLDDAAHO DMLAAAJAFLL)
	{
		BOIAHKJAFJB = true;
		CNDEEBMOEBB = DMLAAAJAFLL;
		FONKDPBJGFO(DKBFNEIIAOE: false);
	}

	public bool IDHNFFCIDGM()
	{
		return CPOALNHNLDA.Count > 1;
	}

	public bool GENHMNKEKID()
	{
		return EPNHAPDFCMO(CJOLDHAGNHI());
	}

	public void APNDOPEDCFM()
	{
		if (AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Normal && OPIENLGBLEN > 0)
		{
			KHCMEEEBLBL();
		}
		else if (AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Build)
		{
			EIDCJCEGPHG();
		}
		else if (AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Land)
		{
			MNFKHFBGBHL();
		}
		else if (NOICOLKBNDL != null)
		{
			IPKGEBAGAPD = null;
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NOICOLKBNDL);
			NOICOLKBNDL = null;
		}
	}

	public void ONCNJENJDAH(List<uint> NBCFIFBPFAE)
	{
		NBCFIFBPFAE.Clear();
		foreach (uint item in CPOALNHNLDA)
		{
			NBCFIFBPFAE.Add(item);
		}
	}

	private void MNFKHFBGBHL()
	{
		int num = Singleton<HNODGCDADKL>.Instance.CJOOKOMMNBJ(BJHIGAPDGBP);
		if (num <= 0)
		{
			return;
		}
		if (NOICOLKBNDL == null)
		{
			NOICOLKBNDL = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(KNEIEALBCIK.JHBNBBBLGNE, GOOKFMAHKFF.transform);
			Vector3 localPosition = NOICOLKBNDL.transform.localPosition;
			localPosition.y = KNEIEALBCIK.HAJADDCHJCO;
			NOICOLKBNDL.transform.localPosition = localPosition;
			if (NOICOLKBNDL != null)
			{
				IPKGEBAGAPD = NOICOLKBNDL.GetComponent<TextMeshPro>();
			}
		}
		if (!(IPKGEBAGAPD == null))
		{
			IPKGEBAGAPD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410185), num);
			if (!KNEIEALBCIK.GABEKEDFIMB.ContainsValue(DPAHHABNHMB) && KNEIEALBCIK.GABEKEDFIMB.ContainsKey(DPAHHABNHMB))
			{
				DPAHHABNHMB = KNEIEALBCIK.GABEKEDFIMB.get_Item(DPAHHABNHMB);
				BNLKIOHNJMA(DPAHHABNHMB);
			}
		}
	}

	private Rect LKNDGKBPEBB(Vector3 JNLDMJGCKEP, Vector3 EGOOMCHELHO)
	{
		float num = Mathf.Min(JNLDMJGCKEP.x, EGOOMCHELHO.x);
		float num2 = Mathf.Min(JNLDMJGCKEP.y, EGOOMCHELHO.y);
		float num3 = Mathf.Max(JNLDMJGCKEP.x, EGOOMCHELHO.x);
		float num4 = Mathf.Max(JNLDMJGCKEP.y, EGOOMCHELHO.y);
		return new Rect(num, num2, num3 - num, num4 - num2);
	}

	public uint DNFAKBEGBAA()
	{
		if (EPPCGJOCALJ.Count > 0)
		{
			return EPPCGJOCALJ.get_Item(0);
		}
		return 0u;
	}

	private Vector3[] CJOLDHAGNHI()
	{
		Vector3 pKGABAEELAA = PKGABAEELAA;
		float num = 1.0231872f;
		Vector3[] array = new Vector3[6];
		for (int i = 0; i < 6; i++)
		{
			float f = (float)Math.PI / 3f * (float)i;
			float x = pKGABAEELAA.x + num * Mathf.Cos(f);
			float z = pKGABAEELAA.z + num * Mathf.Sin(f);
			array[i] = new Vector3(x, pKGABAEELAA.y, z);
		}
		return array;
	}

	public void JBFMKMPCJML()
	{
		if (HHJMKBNCPHP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HHJMKBNCPHP);
			HHJMKBNCPHP = null;
		}
		if (LBGBGPGFFOI != null)
		{
			LBGBGPGFFOI.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			CEANFEIHDCI();
		}
	}

	private bool EPNHAPDFCMO(Vector3[] JDEPPHKMMHG)
	{
		for (int i = 0; i < JDEPPHKMMHG.Length; i++)
		{
			int num = (i + 1) % JDEPPHKMMHG.Length;
			Vector3 position = JDEPPHKMMHG[i];
			Vector3 position2 = JDEPPHKMMHG[num];
			Vector3 vector = Singleton<GAHOKFNCHNN>.Instance.NKAPEHMHMDB.WorldToViewportPoint(position);
			Vector3 vector2 = Singleton<GAHOKFNCHNN>.Instance.NKAPEHMHMDB.WorldToViewportPoint(position2);
			if (EJNPKDAADCL(vector) || EJNPKDAADCL(vector2) || IONOLGGGJCH(vector, vector2))
			{
				return true;
			}
		}
		return false;
	}

	private bool OBLJKHFDHCF(Vector3 HBNPAMGDNCB)
	{
		if (HBNPAMGDNCB.x >= 0f && HBNPAMGDNCB.x <= (float)Screen.width && HBNPAMGDNCB.y >= 0f)
		{
			return HBNPAMGDNCB.y <= (float)Screen.height;
		}
		return false;
	}

	private void NPKGGGHLCMF()
	{
		if (OBKFIFDAHNF == null)
		{
			OBKFIFDAHNF = Singleton<LBGHPDPDKBJ>.Instance.KIOMHMGBHLJ(DPAHHABNHMB);
		}
		OBKFIFDAHNF?.NPKGGGHLCMF(GOOKFMAHKFF);
	}

	public int AEAFFKGLAGO()
	{
		if (AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Build)
		{
			return Singleton<HNODGCDADKL>.Instance.GBOJNOOJOEI(BJHIGAPDGBP).GIHKAGKCKEL;
		}
		return -1;
	}

	private bool IONOLGGGJCH(Vector3 DLLNHDPMJAL, Vector3 BDCFIBDPPCN)
	{
		Rect other = new Rect(0f, 0f, 1f, 1f);
		if (LKNDGKBPEBB(DLLNHDPMJAL, BDCFIBDPPCN).Overlaps(other))
		{
			return true;
		}
		return false;
	}

	public void BCFKDBAHPAI<T>() where T : class, PEMCNICCLIB, new()
	{
		foreach (GEJLNMPOCNL item in AKPDMDMOEBL)
		{
			item.BCFKDBAHPAI<T>();
		}
	}

	private void KHCMEEEBLBL()
	{
		if (NOICOLKBNDL == null)
		{
			NOICOLKBNDL = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(KNEIEALBCIK.JHBNBBBLGNE, GOOKFMAHKFF.transform);
			Vector3 localPosition = NOICOLKBNDL.transform.localPosition;
			localPosition.y = KNEIEALBCIK.HAJADDCHJCO;
			NOICOLKBNDL.transform.localPosition = localPosition;
			if (NOICOLKBNDL != null)
			{
				IPKGEBAGAPD = NOICOLKBNDL.GetComponent<TextMeshPro>();
			}
		}
		if (!(IPKGEBAGAPD == null))
		{
			int num = Singleton<HNODGCDADKL>.Instance.DOJMMABLFGK(OPIENLGBLEN);
			if (num > MNBJCAMLDAP)
			{
				Singleton<CKLDCNIBFAG>.Instance.DMMDEGIMLJD(BJHIGAPDGBP, KNEIEALBCIK.ILAJMCACLDM, 2f);
			}
			MNBJCAMLDAP = (uint)num;
			IPKGEBAGAPD.text = num.ToString();
		}
	}

	public EKKKHKMDFCI(KHIMDKCCACB DMLAAAJAFLL, GameObject MDDBJFCKMHA)
	{
		HGACHNICIFD__BackingField = DMLAAAJAFLL;
		BJHIGAPDGBP = AKFBPHIKGDJ.ALHBKKJKIEO;
		IPPJBPEBEMD = AKFBPHIKGDJ.GMCHBPOPBLL;
		JEEGDEKJANE = AKFBPHIKGDJ.CIDPHPNEPHN;
		GKINJMGHDFH__BackingField = MDDBJFCKMHA;
		MNBJCAMLDAP = AKFBPHIKGDJ.PJMGIDJGFCL;
		PKGABAEELAA = MDDBJFCKMHA.transform.position;
		JOEBNCGDKCI();
		DPAHHABNHMB = ((AKFBPHIKGDJ.MPFKIJFGFHJ != 0) ? AKFBPHIKGDJ.MPFKIJFGFHJ : Singleton<KMLMIFNHHKP>.Instance.IBOAPGPJHDB);
		if (AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Land && Singleton<HNODGCDADKL>.Instance.CJOOKOMMNBJ(BJHIGAPDGBP) > 0)
		{
			DPAHHABNHMB = KNEIEALBCIK.GABEKEDFIMB.get_Item(DPAHHABNHMB);
		}
		NPKGGGHLCMF();
		OBKFIFDAHNF?.LJKDKNBEOJM(DMLAAAJAFLL.GOCOCICHBDO == 0);
		IANHNCIEFEL();
		APNDOPEDCFM();
	}

	private void BNLKIOHNJMA(uint DPAHHABNHMB)
	{
		if (OBKFIFDAHNF != null)
		{
			Singleton<LBGHPDPDKBJ>.Instance.NALMLFBHNBK(OBKFIFDAHNF);
			OBKFIFDAHNF = null;
		}
		OBKFIFDAHNF = Singleton<LBGHPDPDKBJ>.Instance.KIOMHMGBHLJ(DPAHHABNHMB);
		OBKFIFDAHNF?.NPKGGGHLCMF(GOOKFMAHKFF);
	}

	public void CEANFEIHDCI()
	{
		uint num = Singleton<KMLMIFNHHKP>.Instance.JJPJMECCCDJ(AKFBPHIKGDJ.ALHBKKJKIEO);
		JBMCOJOIJKO.FNFAPNNDOMG.IKLHJJEHJDE iKLHJJEHJDE = Singleton<HNODGCDADKL>.Instance.GBOJNOOJOEI(num);
		if (iKLHJJEHJDE == null)
		{
			return;
		}
		OAOJAPKLNJB dataById = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(iKLHJJEHJDE.BJHIGAPDGBP);
		if (dataById == null)
		{
			return;
		}
		CODIGLFOKAK = iKLHJJEHJDE.BJHIGAPDGBP;
		AMBOBCBHDLA dataById2 = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(dataById.LMCOACNPLMM);
		if (dataById2 == null)
		{
			return;
		}
		if (LBGBGPGFFOI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LBGBGPGFFOI);
			LBGBGPGFFOI = null;
		}
		string text = KNEIEALBCIK.INIBJNGNEPB + "/" + dataById2.MAHJLANKDOE + ".prefab";
		LBGBGPGFFOI = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text);
		if (LBGBGPGFFOI == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"MapResource找不到对应的部件资源:{text}, id:{dataById.LMCOACNPLMM}");
			return;
		}
		if (PFIKKHLKCJB == null)
		{
			PFIKKHLKCJB = new GameObject("BuildingRoot");
			PFIKKHLKCJB.transform.SetParent(GOOKFMAHKFF.transform, worldPositionStays: false);
		}
		LBGBGPGFFOI.transform.SetParent(PFIKKHLKCJB.transform, worldPositionStays: false);
		LBGBGPGFFOI.transform.localPosition = new Vector3(0f, (float)AKFBPHIKGDJ.MAFPOFELALC, 0f);
		LBGBGPGFFOI.transform.localRotation = Quaternion.Euler(0f, (float)AKFBPHIKGDJ.LLKOLAIIBDB, 0f);
		JPEAOPCAEDK.EBPLGDHFGAM($"地格id={num}上建造建筑id={CODIGLFOKAK}");
	}
}
