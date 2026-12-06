using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class ComScreenItemV2WeaponPartMultiBase : ComScreenItemV2
{
	public enum CPKABBMOLNJ
	{
		RankListIndex,
		QualityListIndex,
		EffectListIndex,
		SuitPlayListIndex,
		WeaponModListIndex,
		PolarityListIndex,
		PropertyListIndex,
		IsEquipedListIndex,
		IsLockListIndex
	}

	[CompilerGenerated]
	private sealed class BNFAKNMPELH
	{
		public int i1;

		public ComScreenItemV2WeaponPartMultiBase _003C_003E4__this;

		public BNFAKNMPELH()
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

		internal int MJFGJGCJOID(PACDLCIAFCK d)
		{
			DevelopProperty developProperty = _003C_003E4__this.AJHLJGBGFLE.get_Item(i1);
			int result = 0;
			foreach (PPBLPOHELCD item in d.NPFPOGHDAFD)
			{
				if (item.HOPJAANEKAM.MGAHHAMNLIM.FGGNFGFHFCG() == developProperty)
				{
					result = item.POBKJLPPEFL;
				}
			}
			return result;
		}
	}

	protected int EINAHBABDDE;

	protected bool KKDDPADHPEE;

	[CompilerGenerated]
	private bool BOAEDPBNJOF__BackingField;

	protected int MKELGFFAMPP;

	protected int BNCAPKLDMBC;

	protected List<PACDLCIAFCK> MHFAMHJOIEO;

	protected List<PACDLCIAFCK> DABCNBANMPF = new List<PACDLCIAFCK>();

	protected List<FKFAJICAHEL> OCDANGNHHFI;

	private List<DMCIOPEEOME> IMMGEJKOBJN = new List<DMCIOPEEOME>();

	public static List<int> RankListIds;

	public static List<int> QualityListIds;

	public static List<int> EffectTypeListIds;

	public static List<int> SuitPlanListIds;

	public static List<int> PolarityListIds;

	public static List<int> WeaponModTypeListIds;

	public static List<int> PropertyListIds;

	public static List<int> IsEquipedListIds;

	public static List<int> IsLockListIds;

	protected int HGPPPOMEIPE;

	protected int HJJPLODLDHB;

	protected int NJDKOOMLCIA;

	protected int FJIJMIKJAMF;

	protected int ACPHOFBALAO;

	protected int FIMAEPANLJF;

	protected int KGOALOJFJOI;

	protected int LBEEGMLOFMD;

	protected int PLLEEIDBMNN;

	private int JMGKLPDALDH = -1;

	private Dictionary<DevelopProperty, IDLLBLBKAIL> ALCPIANIOMH = new Dictionary<DevelopProperty, IDLLBLBKAIL>();

	private List<DevelopProperty> AJHLJGBGFLE = new List<DevelopProperty>();

	private Dictionary<DevelopProperty, IDLLBLBKAIL> IDAJDCBABHM = new Dictionary<DevelopProperty, IDLLBLBKAIL>();

	private List<DevelopProperty> DDOHHBAIJEM = new List<DevelopProperty>();

	private bool GIPIEKABMIK;

	public int DCPIPPLDOFG
	{
		get
		{
			return EINAHBABDDE;
		}
		set
		{
			EINAHBABDDE = value;
		}
	}

	public bool BJBJIOLLKIB
	{
		get
		{
			return KKDDPADHPEE;
		}
		set
		{
			KKDDPADHPEE = value;
		}
	}

	public override string APPKJGCOPBM
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public bool AFCBDPIKLJJ
	{
		[CompilerGenerated]
		get
		{
			return BOAEDPBNJOF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BOAEDPBNJOF__BackingField = value;
		}
	}

	public override int NNAFBAPHEBC
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[CompilerGenerated]
	private int DGDEGPICION(PACDLCIAFCK GLMFLEDLPEK)
	{
		return OGAPMNLBHMK(GLMFLEDLPEK);
	}

	protected bool FLLOIIBEDIA(PACDLCIAFCK JJMOIGJDDKD)
	{
		uint num = 0u;
		foreach (PPBLPOHELCD item in JJMOIGJDDKD.NPFPOGHDAFD)
		{
			DevelopProperty iMBDBDFDNLH = item.HOPJAANEKAM.MGAHHAMNLIM.FGGNFGFHFCG();
			if (CEONKPCCCBO.ENAIADAGBCM(6, (int)iMBDBDFDNLH))
			{
				num++;
			}
		}
		int num2 = CEONKPCCCBO.NEIGHNDNDKE(6);
		uint num3 = 0u;
		while (num2 != 0)
		{
			num2 &= num2 - 1;
			num3++;
		}
		return num3 <= num;
	}

	protected void BMEILDDNHHJ()
	{
		IsEquipedListIds = new List<int>();
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		IsEquipedListIds.Add(1);
		list.Add(new DMCIOPEEOME(1, HOMJKCMHFCE.OEFJKLGKDEC(250069), 1, GetInstanceID()));
		IsEquipedListIds.Add(2);
		list.Add(new DMCIOPEEOME(2, HOMJKCMHFCE.OEFJKLGKDEC(250070), 2, GetInstanceID()));
		KJMNDLGGJFB(CPKABBMOLNJ.IsEquipedListIndex, list, HOMJKCMHFCE.OEFJKLGKDEC(250068));
		CEONKPCCCBO.AFEFMOJEIME(7, 0);
	}

	private void DMKAMNDPLON()
	{
		if (JMGKLPDALDH != -1)
		{
			Canvas component = CEONKPCCCBO.EEICGDNBCHC.GetComponent<Canvas>();
			if ((bool)component)
			{
				component.sortingOrder = JMGKLPDALDH;
			}
		}
	}

	public override void HIEAPBKLANK()
	{
		base.HIEAPBKLANK();
		DDOHHBAIJEM.Clear();
		IDAJDCBABHM.Clear();
	}

	private void OHMLCKEBCLL()
	{
		if (DDOHHBAIJEM == null || IDAJDCBABHM.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in IDAJDCBABHM)
		{
			DevelopProperty key = item.Key;
			int num = DDOHHBAIJEM.IndexOf(key);
			if (num != -1)
			{
				item.Value.JFKOOCMNOJE(num + 1);
			}
		}
		ALCPIANIOMH = new Dictionary<DevelopProperty, IDLLBLBKAIL>(IDAJDCBABHM);
		AJHLJGBGFLE = new List<DevelopProperty>(DDOHHBAIJEM);
	}

	[CompilerGenerated]
	private void FPFDMBPJFOF(int LMOJOLOLOCJ, string EFCGPKMLKCM)
	{
		if (mTrans_TextList.Count <= LMOJOLOLOCJ)
		{
			IJJIAAHFJBK();
		}
		RectTransform rectTransform = mTrans_TextList.get_Item(LMOJOLOLOCJ);
		rectTransform.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		rectTransform.Find("Text_Name").GetComponent<Text>().text = EFCGPKMLKCM;
	}

	private void BKLNOBHICGJ()
	{
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			Singleton<MessageSystemEx>.Instance.AddListener(36002u, APABDEMLONP);
		}
	}

	public void KJMNDLGGJFB(CPKABBMOLNJ DFLEKEAPNCA, List<DMCIOPEEOME> ANBBJCNIMGI, string FGEANDDHBBM = "")
	{
		CEONKPCCCBO.KJMNDLGGJFB((int)DFLEKEAPNCA, ANBBJCNIMGI, FGEANDDHBBM);
	}

	public override void JEJKPJJHGJB(PDHNMMKJDLN OIAPNLFMIFI)
	{
		switch (ComScreenItemState)
		{
		case NNGNPFEBGIL.Filter:
			if (CEONKPCCCBO == null)
			{
				AENOHOOAJKC();
			}
			MKELGFFAMPP = OIAPNLFMIFI.HLBEMDFFEFE.BJHIGAPDGBP;
			GFMEDFCPMEL();
			ECMMPHNOABF();
			CEONKPCCCBO.PGGIPMNNIKI();
			break;
		case NNGNPFEBGIL.Sort:
			base.JEJKPJJHGJB(OIAPNLFMIFI);
			break;
		case NNGNPFEBGIL.None:
			break;
		}
	}

	protected void IGMPPHAOEJN()
	{
		SuitPlanListIds = new List<int>();
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(250051).NHIJNFCHPLL;
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		for (int i = 0; i < LKPKEOCIFAI.NIGAIOEHJCM.Count; i++)
		{
			MNBCNOONEKO mNBCNOONEKO = LKPKEOCIFAI.NIGAIOEHJCM[i];
			if (HOMJKCMHFCE.LCKCNCHCODK(mNBCNOONEKO.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.ModPower))
			{
				int num = (int)mNBCNOONEKO.IHCHOJFOAAJ;
				SuitPlanListIds.Add(num);
				list.Add(new DMCIOPEEOME(SuitPlanListIds.Count, mNBCNOONEKO.LOFOELMBDBM.EFBNCCHMFCE, num, GetInstanceID()));
			}
		}
		if (SuitPlanListIds.Count > 0)
		{
			KJMNDLGGJFB(CPKABBMOLNJ.SuitPlayListIndex, list, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
			CEONKPCCCBO.AFEFMOJEIME(3, 0);
		}
	}

	private void KOLJFDFKABL()
	{
		if (ALCPIANIOMH != null && ALCPIANIOMH.Count > 0)
		{
			CEONKPCCCBO.AFEFMOJEIME(6, KGOALOJFJOI, BILGEJJNEOO: true);
			ALCPIANIOMH = new Dictionary<DevelopProperty, IDLLBLBKAIL>(IDAJDCBABHM);
			AJHLJGBGFLE = new List<DevelopProperty>(DDOHHBAIJEM);
		}
	}

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
		PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
		pDHNMMKJDLN.OGFBBIAJFJN(0);
		pDHNMMKJDLN.MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(80044));
		pDHNMMKJDLN.HBOELJDAODM(DOPNDNCHIAB: false);
		pDHNMMKJDLN.NKKEJDKGIKJ(FilterId == 0);
		long count = LKPKEOCIFAI.DDJCIOEBNLP.Count;
		for (int i = 0; i < count; i++)
		{
			EPNHOJCKGEP dataByIndex = LKPKEOCIFAI.DDJCIOEBNLP.GetDataByIndex(i);
			PDHNMMKJDLN pDHNMMKJDLN2 = HECIANNKDEB();
			pDHNMMKJDLN2.OGFBBIAJFJN((int)dataByIndex.JFDCJHCLCCB);
			pDHNMMKJDLN2.MHCBHMHCEJC(dataByIndex.MOLMKCBPIAH.EFBNCCHMFCE);
			pDHNMMKJDLN2.HBOELJDAODM(DOPNDNCHIAB: false);
			pDHNMMKJDLN2.NKKEJDKGIKJ(FilterId == dataByIndex.JFDCJHCLCCB);
		}
	}

	protected int OGAPMNLBHMK(PACDLCIAFCK JJMOIGJDDKD)
	{
		int num = 0;
		foreach (PPBLPOHELCD item in JJMOIGJDDKD.NPFPOGHDAFD)
		{
			DevelopProperty iMBDBDFDNLH = item.HOPJAANEKAM.MGAHHAMNLIM.FGGNFGFHFCG();
			if (CEONKPCCCBO.ENAIADAGBCM(6, (int)iMBDBDFDNLH))
			{
				num++;
			}
		}
		return num;
	}

	protected void ECMMPHNOABF()
	{
		if (!KKDDPADHPEE)
		{
			return;
		}
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(250052);
		IMMGEJKOBJN.Clear();
		WeaponModTypeListIds.Clear();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		IMMGEJKOBJN.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		OMCIIKFMDOM dataById = LKPKEOCIFAI.OKFIJJKJFCP.GetDataById(2L);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			JNMCHPJEOPN dataById2 = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(dataById.BJHIGAPDGBP[i]);
			if ((MKELGFFAMPP == 0 || dataById2.CFMHCDOJPNJ == MKELGFFAMPP) && (BNCAPKLDMBC == 0 || dataById2.IHCHOJFOAAJ == BNCAPKLDMBC))
			{
				int num = (int)dataById2.BJHIGAPDGBP;
				WeaponModTypeListIds.Add(num);
				IMMGEJKOBJN.Add(new DMCIOPEEOME(WeaponModTypeListIds.Count, dataById2.LOFOELMBDBM.EFBNCCHMFCE, num, GetInstanceID()));
			}
		}
		IMMGEJKOBJN.Sort((DMCIOPEEOME l, DMCIOPEEOME r) =>
		{
			if (l.DNKINNAGKKE == 0)
			{
				return -1;
			}
			if (r.DNKINNAGKKE == 0)
			{
				return 1;
			}
			JNMCHPJEOPN dataById3 = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(l.DNKINNAGKKE);
			JNMCHPJEOPN dataById4 = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(r.DNKINNAGKKE);
			int num3 = dataById3.KPNMHPMMINF.CompareTo(dataById4.KPNMHPMMINF);
			if (num3 == 0)
			{
				num3 = l.DNKINNAGKKE.CompareTo(r.DNKINNAGKKE);
			}
			return num3;
		});
		for (int num2 = 0; num2 < IMMGEJKOBJN.Count; num2++)
		{
			IMMGEJKOBJN.get_Item(num2).JGHOMMNALCB = num2;
		}
		KJMNDLGGJFB(CPKABBMOLNJ.WeaponModListIndex, IMMGEJKOBJN, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(4, 0);
	}

	protected void NMHFNBDKJGC()
	{
		QualityListIds = new List<int> { 1, 2, 3 };
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(250049).NHIJNFCHPLL;
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		foreach (int qualityListId in QualityListIds)
		{
			list.Add(new DMCIOPEEOME(qualityListId, LKPKEOCIFAI.FJHELPGOLFH(250000 + qualityListId).NHIJNFCHPLL.EFBNCCHMFCE, qualityListId, GetInstanceID()));
		}
		KJMNDLGGJFB(CPKABBMOLNJ.QualityListIndex, list, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public override void OCJPKFCCKPL(DMCIOPEEOME MGGHKPDABJC)
	{
		bool flag = CEONKPCCCBO.ENAIADAGBCM(2, 3);
		CEONKPCCCBO.DLJBHKHHFLG(3, flag);
		if (!flag)
		{
			CEONKPCCCBO.AFEFMOJEIME(3, 0);
		}
		if (MGGHKPDABJC != null && MGGHKPDABJC.JGHOMMNALCB != 0 && !CEONKPCCCBO.ENAIADAGBCM(3, 0) && CEONKPCCCBO.ENAIADAGBCM(2, 0))
		{
			CEONKPCCCBO.AFEFMOJEIME(2, 4, BILGEJJNEOO: true);
		}
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsMultipleChoice = true;
		OCDANGNHHFI = new List<FKFAJICAHEL>();
		OCDANGNHHFI.Add(new FKFAJICAHEL
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(1062).EIMFKKINHMG.EFBNCCHMFCE,
			FKBFGNOJLHA = Singleton<IDIKFEAIMIJ>.Instance.JDKLMKLBJEG((uint)DCPIPPLDOFG)
		});
		for (int i = 0; i < LKPKEOCIFAI.NIGAIOEHJCM.Count; i++)
		{
			MNBCNOONEKO mNBCNOONEKO = LKPKEOCIFAI.NIGAIOEHJCM[i];
			OCDANGNHHFI.Add(new FKFAJICAHEL
			{
				BJHIGAPDGBP = (int)mNBCNOONEKO.BJHIGAPDGBP,
				MOLMKCBPIAH = mNBCNOONEKO.MOLMKCBPIAH.EFBNCCHMFCE,
				FKBFGNOJLHA = Singleton<IDIKFEAIMIJ>.Instance.JDKLMKLBJEG((uint)DCPIPPLDOFG, mNBCNOONEKO.BJHIGAPDGBP)
			});
		}
		BKLNOBHICGJ();
	}

	protected void MOOLHLFMDLH()
	{
		PolarityListIds = new List<int>();
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(250064).NHIJNFCHPLL;
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		PolarityListIds.Add(1);
		list.Add(new DMCIOPEEOME(1, LKPKEOCIFAI.FJHELPGOLFH(250065).NHIJNFCHPLL.EFBNCCHMFCE, 1, GetInstanceID()));
		PolarityListIds.Add(2);
		list.Add(new DMCIOPEEOME(2, LKPKEOCIFAI.FJHELPGOLFH(250066).NHIJNFCHPLL.EFBNCCHMFCE, 2, GetInstanceID()));
		KJMNDLGGJFB(CPKABBMOLNJ.PolarityListIndex, list, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(5, 0);
	}

	protected void IAGFOKNLAED()
	{
		EffectTypeListIds = new List<int>();
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(250050).NHIJNFCHPLL;
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		for (int i = 0; i < LKPKEOCIFAI.ENFADLEPONC.Count; i++)
		{
			KBCKLPHADDL kBCKLPHADDL = LKPKEOCIFAI.ENFADLEPONC[i];
			int num = (int)kBCKLPHADDL.AOILIMPLLND;
			EffectTypeListIds.Add(num);
			list.Add(new DMCIOPEEOME(EffectTypeListIds.Count, kBCKLPHADDL.LOFOELMBDBM.EFBNCCHMFCE, num, GetInstanceID()));
		}
		KJMNDLGGJFB(CPKABBMOLNJ.EffectListIndex, list, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(2, 0);
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(1, HJJPLODLDHB);
		CEONKPCCCBO.AFEFMOJEIME(2, NJDKOOMLCIA);
		CEONKPCCCBO.AFEFMOJEIME(3, FJIJMIKJAMF);
		CEONKPCCCBO.AFEFMOJEIME(4, ACPHOFBALAO);
		CEONKPCCCBO.AFEFMOJEIME(5, FIMAEPANLJF);
		CEONKPCCCBO.AFEFMOJEIME(6, KGOALOJFJOI, BILGEJJNEOO: true);
		CEONKPCCCBO.AFEFMOJEIME(7, LBEEGMLOFMD);
		CEONKPCCCBO.AFEFMOJEIME(8, PLLEEIDBMNN);
		OHMLCKEBCLL();
		DMKAMNDPLON();
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		MODICEEOPPK();
	}

	public override void JOOFGGJHMFM()
	{
		ComScreenItemState = NNGNPFEBGIL.Filter;
		if (AFCBDPIKLJJ)
		{
			LBBJGGFKIDJ();
			GFMEDFCPMEL();
		}
		else
		{
			HDEPLPCJLMC();
		}
	}

	public override void BOGAIOIAONA()
	{
		base.BOGAIOIAONA();
		KOLJFDFKABL();
		OHMLCKEBCLL();
	}

	protected void MGHEPGBILNC()
	{
		PropertyListIds = new List<int>();
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(101004).NHIJNFCHPLL;
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		List<int> list2 = LKPKEOCIFAI.NFHGNKKDPII.ECDFLGMONEO.ToList();
		for (int i = 0; i < list2.Count; i++)
		{
			PropertyListIds.Add(list2.get_Item(i));
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(((DevelopProperty)list2.get_Item(i)/*cast due to constrained. prefix*/).ToString());
			list.Add(new DMCIOPEEOME(PropertyListIds.Count, dOJMNCEFIOO.JNBNDPLPCHO.EFBNCCHMFCE, list2.get_Item(i), GetInstanceID()));
		}
		KJMNDLGGJFB(CPKABBMOLNJ.PropertyListIndex, list, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(6, 0);
	}

	protected void MOBHMFCNPEO()
	{
		RankListIds = new List<int>();
		foreach (DJOBJEPIONA item in LKPKEOCIFAI.CMCNJMOHNEO.GetList())
		{
			RankListIds.Add((int)item.IHCHOJFOAAJ);
		}
		JPKBLHJDOAI gCHCHHOLLNH = LKPKEOCIFAI.FJHELPGOLFH(250048).NHIJNFCHPLL;
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		for (int i = 0; i < RankListIds.Count; i++)
		{
			int num = RankListIds.get_Item(i);
			list.Add(new DMCIOPEEOME(i + 1, LKPKEOCIFAI.FJHELPGOLFH(250042 + num).NHIJNFCHPLL.EFBNCCHMFCE, num, GetInstanceID()));
		}
		KJMNDLGGJFB(CPKABBMOLNJ.RankListIndex, list, JPKBLHJDOAI.MEKONCAOKFG(gCHCHHOLLNH));
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	private void CAJEEGNEHAB()
	{
		bool flag = false;
		if ((ALCPIANIOMH == null || ALCPIANIOMH.Count == 0) && KGOALOJFJOI == 0)
		{
			flag = true;
		}
		else if (ALCPIANIOMH != null && ALCPIANIOMH.Count != 0 && KGOALOJFJOI != 0)
		{
			int num = 0;
			foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in ALCPIANIOMH)
			{
				DMCIOPEEOME dMCIOPEEOME = item.Value.MCHAMAGIGPF;
				num |= 1 << dMCIOPEEOME.JGHOMMNALCB;
			}
			flag = KGOALOJFJOI == num;
		}
		if (flag)
		{
			DDOHHBAIJEM = new List<DevelopProperty>(AJHLJGBGFLE);
			IDAJDCBABHM = new Dictionary<DevelopProperty, IDLLBLBKAIL>(ALCPIANIOMH);
		}
	}

	public override void EAIBEJKLNHH()
	{
		MGHEPGBILNC();
		MOBHMFCNPEO();
		MOOLHLFMDLH();
		IAGFOKNLAED();
		BMEILDDNHHJ();
		IFHKBJIFBAP();
		IGMPPHAOEJN();
		if (BJBJIOLLKIB)
		{
			NCGBOMCBABN();
		}
	}

	public override void HJGEEPHJFBJ()
	{
		base.HJGEEPHJFBJ();
		if (IsMultipleChoice)
		{
			if (CEONKPCCCBO != null)
			{
				HEFKDEGEPCJ();
			}
			else
			{
				FIJIBCGDPBJ();
			}
		}
	}

	public void MEIPBMPHEOL()
	{
		if (KGOALOJFJOI == 0)
		{
			return;
		}
		IOrderedEnumerable<PACDLCIAFCK> source = DABCNBANMPF.OrderByDescending((PACDLCIAFCK GLMFLEDLPEK) => OGAPMNLBHMK(GLMFLEDLPEK));
		for (int num = 0; num < AJHLJGBGFLE.Count; num++)
		{
			BNFAKNMPELH CS_0024_003C_003E8__locals4 = new BNFAKNMPELH();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			CS_0024_003C_003E8__locals4.i1 = num;
			source = source.ThenByDescending((PACDLCIAFCK d) =>
			{
				DevelopProperty developProperty = CS_0024_003C_003E8__locals4._003C_003E4__this.AJHLJGBGFLE.get_Item(CS_0024_003C_003E8__locals4.i1);
				int result = 0;
				foreach (PPBLPOHELCD item in d.NPFPOGHDAFD)
				{
					if (item.HOPJAANEKAM.MGAHHAMNLIM.FGGNFGFHFCG() == developProperty)
					{
						result = item.POBKJLPPEFL;
					}
				}
				return result;
			});
		}
		DABCNBANMPF = source.ToList();
	}

	public void KBHHDGHNGLE(KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA, int NDELDIDFIFC = -1)
	{
		HFAKLOGEFPC = EPCAPMFKLCA;
		JMGKLPDALDH = NDELDIDFIFC;
	}

	private void MODICEEOPPK()
	{
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(36002u, APABDEMLONP);
		}
	}

	protected void NCGBOMCBABN()
	{
		WeaponModTypeListIds = new List<int>();
		IMMGEJKOBJN = new List<DMCIOPEEOME>();
		ECMMPHNOABF();
	}

	private void APABDEMLONP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is IDLLBLBKAIL iDLLBLBKAIL) || iDLLBLBKAIL.MCHAMAGIGPF.PMPBEJJIHAC != GetInstanceID() || iDLLBLBKAIL.EFKMDBBEEEG != 6)
		{
			return;
		}
		int dNKINNAGKKE = iDLLBLBKAIL.MCHAMAGIGPF.DNKINNAGKKE;
		if (dNKINNAGKKE == 0)
		{
			AJHLJGBGFLE.Clear();
			foreach (KeyValuePair<DevelopProperty, IDLLBLBKAIL> item in ALCPIANIOMH)
			{
				item.Value.JFKOOCMNOJE(0);
			}
			ALCPIANIOMH.Clear();
			return;
		}
		DevelopProperty developProperty = (DevelopProperty)dNKINNAGKKE;
		if (ALCPIANIOMH.Count >= 3 && iDLLBLBKAIL.NOADDMHAKMA.isOn)
		{
			iDLLBLBKAIL.NOADDMHAKMA.isOn = false;
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(45031));
			return;
		}
		if (iDLLBLBKAIL.NOADDMHAKMA.isOn)
		{
			ALCPIANIOMH.Add(developProperty, iDLLBLBKAIL);
			AJHLJGBGFLE.Add(developProperty);
			iDLLBLBKAIL.JFKOOCMNOJE(AJHLJGBGFLE.Count);
			return;
		}
		int num = AJHLJGBGFLE.IndexOf(developProperty);
		if (num != -1)
		{
			AJHLJGBGFLE.Remove(developProperty);
			ALCPIANIOMH.get_Item(developProperty).JFKOOCMNOJE(0);
			ALCPIANIOMH.Remove(developProperty);
			for (int i = num; i < AJHLJGBGFLE.Count; i++)
			{
				DevelopProperty key = AJHLJGBGFLE.get_Item(i);
				int num2 = ALCPIANIOMH.get_Item(key).HJOFBGLFPBO();
				ALCPIANIOMH.get_Item(key).JFKOOCMNOJE(num2 - 1);
			}
		}
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		MKELGFFAMPP = 0;
		DABCNBANMPF = MHFAMHJOIEO;
	}

	protected void IFHKBJIFBAP()
	{
		IsLockListIds = new List<int>();
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = LKPKEOCIFAI.FJHELPGOLFH(80044).NHIJNFCHPLL.EFBNCCHMFCE;
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		IsLockListIds.Add(1);
		list.Add(new DMCIOPEEOME(1, HOMJKCMHFCE.OEFJKLGKDEC(592072), 1, GetInstanceID()));
		IsLockListIds.Add(2);
		list.Add(new DMCIOPEEOME(2, HOMJKCMHFCE.OEFJKLGKDEC(592073), 2, GetInstanceID()));
		KJMNDLGGJFB(CPKABBMOLNJ.IsLockListIndex, list, HOMJKCMHFCE.OEFJKLGKDEC(592071));
		CEONKPCCCBO.AFEFMOJEIME(7, 0);
	}

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		HJJPLODLDHB = CEONKPCCCBO.NEIGHNDNDKE(1);
		NJDKOOMLCIA = CEONKPCCCBO.NEIGHNDNDKE(2);
		FJIJMIKJAMF = CEONKPCCCBO.NEIGHNDNDKE(3);
		ACPHOFBALAO = CEONKPCCCBO.NEIGHNDNDKE(4);
		FIMAEPANLJF = CEONKPCCCBO.NEIGHNDNDKE(5);
		KGOALOJFJOI = CEONKPCCCBO.NEIGHNDNDKE(6);
		LBEEGMLOFMD = CEONKPCCCBO.NEIGHNDNDKE(7);
		PLLEEIDBMNN = CEONKPCCCBO.NEIGHNDNDKE(8);
		if (AFCBDPIKLJJ)
		{
			FilterId = MKELGFFAMPP;
		}
		if (HGPPPOMEIPE == 0 && HJJPLODLDHB == 0 && NJDKOOMLCIA == 0 && FJIJMIKJAMF == 0 && ACPHOFBALAO == 0 && FIMAEPANLJF == 0 && KGOALOJFJOI == 0 && FilterId == 0 && LBEEGMLOFMD == 0 && PLLEEIDBMNN == 0)
		{
			DABCNBANMPF = MHFAMHJOIEO;
		}
		else
		{
			List<PACDLCIAFCK> list = new List<PACDLCIAFCK>();
			CNHKAIGGCEJ cNHKAIGGCEJ = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<CNHKAIGGCEJ>(LODPNJFOIBN.UIFormationBarrackDialog);
			foreach (PACDLCIAFCK item in MHFAMHJOIEO)
			{
				bool flag = CEONKPCCCBO.ENAIADAGBCM(0, (int)item.JBEFJPCGBIH.LLHOLOLDGHL) && CEONKPCCCBO.ENAIADAGBCM(1, (int)item.JBEFJPCGBIH.MFMILBNKCPM) && CEONKPCCCBO.ENAIADAGBCM(2, (int)item.JBEFJPCGBIH.AOILIMPLLND) && CEONKPCCCBO.ENAIADAGBCM(4, (int)item.OFFLEKMMNJB.BJHIGAPDGBP) && CEONKPCCCBO.ENAIADAGBCM(5, (item.DBJAPJGPCKD != 0) ? 1 : 2) && FLLOIIBEDIA(item);
				flag = ((cNHKAIGGCEJ == null) ? (flag & CEONKPCCCBO.ENAIADAGBCM(7, (item.OHGOENDCKKI != 0L) ? 1 : 2)) : (flag & CEONKPCCCBO.ENAIADAGBCM(7, (cNHKAIGGCEJ.KPAKELPOLML(item.IHCHOJFOAAJ) != 0L) ? 1 : 2)));
				flag &= CEONKPCCCBO.ENAIADAGBCM(8, item.OCPCPAPOHFG ? 1 : 2);
				if (item.JBEFJPCGBIH.AOILIMPLLND == 3 && item.CDLJAPOLIKM != null)
				{
					flag &= CEONKPCCCBO.ENAIADAGBCM(3, (int)item.CDLJAPOLIKM.IHCHOJFOAAJ);
				}
				if (flag && FilterId > 0)
				{
					flag = item.OFFLEKMMNJB.CFMHCDOJPNJ == FilterId;
				}
				if (flag)
				{
					list.Add(item);
				}
			}
			DABCNBANMPF = list;
		}
		bool dOPNDNCHIAB = HGPPPOMEIPE != 0 || HJJPLODLDHB != 0 || NJDKOOMLCIA != 0 || FJIJMIKJAMF != 0 || ACPHOFBALAO != 0 || FIMAEPANLJF != 0 || KGOALOJFJOI != 0 || LBEEGMLOFMD != 0 || FilterId > 0 || PLLEEIDBMNN != 0;
		IJHGKFFMLLP(dOPNDNCHIAB, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
		CAJEEGNEHAB();
	}

	public void HHJBICNMPEC(int NBCFIFBPFAE)
	{
		CEONKPCCCBO.AFEFMOJEIME(NBCFIFBPFAE, 0);
	}

	public override void ABLIKIEKFEC()
	{
		foreach (RectTransform mTrans_Text in mTrans_TextList)
		{
			mTrans_Text.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		foreach (KeyValuePair<int, IKLHMNGBCDN> item in CEONKPCCCBO.PHCPHAKNIEO)
		{
			int key = item.Key;
			int num = CEONKPCCCBO.NEIGHNDNDKE(key);
			foreach (DMCIOPEEOME item2 in item.Value.GHMPEKMPECH())
			{
				if (num != 0 && CEONKPCCCBO.ENAIADAGBCM(key, item2.DNKINNAGKKE))
				{
					list.Add(item2);
				}
			}
			if (key != 6)
			{
				continue;
			}
			list = ((IEnumerable<DMCIOPEEOME>)list).OrderBy((Func<DMCIOPEEOME, int>)((DMCIOPEEOME o) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Unknown opcode: 0xA8*/;
			})).ToList();
		}
		int num2 = 0;
		if (FilterId > 0)
		{
			EPNHOJCKGEP dataById = LKPKEOCIFAI.DDJCIOEBNLP.GetDataById(FilterId);
			FPFDMBPJFOF(num2, dataById.LOFOELMBDBM.EFBNCCHMFCE);
			num2++;
		}
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			DMCIOPEEOME dMCIOPEEOME = list.get_Item(num3);
			if (mTrans_TextList.Count <= num3)
			{
				IJJIAAHFJBK();
			}
			FPFDMBPJFOF(num2, dMCIOPEEOME.MCMFMJFPMLH);
			num2++;
		}
	}
}
