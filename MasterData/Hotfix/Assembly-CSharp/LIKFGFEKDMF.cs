using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LIKFGFEKDMF
{
	private class KFOFBNFHEHI
	{
		private Text BFDBOIFOODE;

		private Text AGJPLNGDACD;

		private Animator BLPJDLEKHEC;

		private float EOEAHNJLFNK;

		private Action<KFOFBNFHEHI> IMPLFNMCACC;

		private AJKNCHEJGEA EFHLGPIADLL;

		private GameObject JFBOCEGEODG;

		public KFOFBNFHEHI(Transform KMJIHGABOMM, Action<KFOFBNFHEHI> LEIGMIBJIPM)
		{
			JFBOCEGEODG = KMJIHGABOMM.gameObject;
			LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
			BFDBOIFOODE = component.GMBACJEEACH<Text>("mTextDes");
			AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
			BLPJDLEKHEC = component.GMBACJEEACH<Animator>("mAniComplete");
			IMPLFNMCACC = LEIGMIBJIPM;
		}

		[CompilerGenerated]
		private void JLMNDIBKKKO(object BPHHALPPCME)
		{
			IMPLFNMCACC?.Invoke(this);
			MHEEICBDOEE();
		}

		public void MHEEICBDOEE()
		{
			EFHLGPIADLL.OFCHJEBIIKP();
			EFHLGPIADLL = null;
			if (JFBOCEGEODG != null)
			{
				UnityEngine.Object.Destroy(JFBOCEGEODG);
			}
		}

		public void OHAPCAEJAGC(string EFAOABPGIJN, string PFKAPJDKDEG, bool PNPKGJGDIMB)
		{
			JFBOCEGEODG.SetActive(value: true);
			BLPJDLEKHEC.SetInteger("Switch", PNPKGJGDIMB ? 1 : 0);
			BLPJDLEKHEC.updateMode = AnimatorUpdateMode.UnscaledTime;
			EOEAHNJLFNK = 4f;
			EFHLGPIADLL = new AJKNCHEJGEA();
			EFHLGPIADLL = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(EOEAHNJLFNK, (object BPHHALPPCME) =>
			{
				IMPLFNMCACC?.Invoke(this);
				MHEEICBDOEE();
			});
			BFDBOIFOODE.text = EFAOABPGIJN;
			if (MFOJJCADFLK.FNGCCMMKDEK(EFAOABPGIJN))
			{
				AGJPLNGDACD.gameObject.SetActive(value: false);
				return;
			}
			AGJPLNGDACD.gameObject.SetActive(value: true);
			AGJPLNGDACD.text = PFKAPJDKDEG;
		}
	}

	private Transform OFHBODHCILP;

	private Text IEEEIDLJGNL;

	private Text COODDKIEOPL;

	private Transform LNOBFIALOOB;

	private Button OLEMNMDGKEI;

	private Button EABOCLFAKFB;

	private Animator NGOGLHKHNAJ;

	private List<KFOFBNFHEHI> HDHOALOKBCL;

	private List<LGAPOGHGGOB.MJHDJPDKNID> IABMDILKHJD;

	private LGAPOGHGGOB BLMPGPCNAOE;

	private uint LAMEPKHMMCO;

	private uint OLLECOFAPHA;

	private static readonly Color IKCNBJBDMNI = BJELBPNBMGF.JPDCCPKBBJJ("28A4DB");

	private static readonly Color DDAAHKENCDC = BJELBPNBMGF.JPDCCPKBBJJ("f26c1c");

	public LIKFGFEKDMF(Transform KMJIHGABOMM)
	{
		OFHBODHCILP = KMJIHGABOMM;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		IEEEIDLJGNL = component.GMBACJEEACH<Text>("mText_Des");
		COODDKIEOPL = component.GMBACJEEACH<Text>("mText_Num");
		LNOBFIALOOB = component.GMBACJEEACH<Transform>("mGrpComplete");
		LNOBFIALOOB.gameObject.SetActive(value: false);
		OLEMNMDGKEI = component.GMBACJEEACH<Button>("mBtn_Detail");
		EABOCLFAKFB = component.GMBACJEEACH<Button>("mBtn_Score");
		NGOGLHKHNAJ = component.GMBACJEEACH<Animator>("mGrpScore");
		HDHOALOKBCL = new List<KFOFBNFHEHI>();
		IABMDILKHJD = new List<LGAPOGHGGOB.MJHDJPDKNID>();
		OLEMNMDGKEI.onClick.AddListener(PKGLOJLANLG);
		EABOCLFAKFB.onClick.AddListener(KEENHJIKLOJ);
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
		{
			BLMPGPCNAOE = new LGAPOGHGGOB(pDGJKNFBLCF.KAHENOIHBPM);
		}
		GHNHMKCADPF();
	}

	private void PPFJLPBPNIJ()
	{
		uint num = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.BJHIGAPDGBP;
		GDAKNBEGIIL dataById = LKPKEOCIFAI.DNABOKFGJIG.GetDataById(num, ignoreEmpty: true);
		OLEMNMDGKEI.transform.parent.gameObject.SetActive(dataById != null);
	}

	private void FJKECKDODOE(KFOFBNFHEHI CALAGKJPPDG)
	{
		HDHOALOKBCL.Remove(CALAGKJPPDG);
	}

	private void GHNHMKCADPF()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(101201u, AAHHNIAMICI);
	}

	private void AAHHNIAMICI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LGAPOGHGGOB.MJHDJPDKNID item = (LGAPOGHGGOB.MJHDJPDKNID)IHIJNGMLPPK.PGLIFEADPLM;
		IABMDILKHJD.Add(item);
	}

	public void LAEAFPAPJJB(bool GIBBOOPGKKK = true)
	{
		BLMPGPCNAOE?.CCECCAJHDDJ(GIBBOOPGKKK);
		IABMDILKHJD.Sort(OFOPFDHCENF);
		if (IABMDILKHJD != null)
		{
			foreach (LGAPOGHGGOB.MJHDJPDKNID item in IABMDILKHJD)
			{
				if (item != null)
				{
					KIKPEIIILDC(item.NCJEBBJBGDG, item.EFICINCBBCD + item.LOLLOOADACH);
				}
			}
		}
		IABMDILKHJD.Clear();
	}

	public void EPPDCKEBEEF(uint EGPFHEPOAOP, uint NHNKCJPCILC)
	{
		OLLECOFAPHA = EGPFHEPOAOP;
		LAMEPKHMMCO = NHNKCJPCILC;
	}

	public void KEBECBCMBBP()
	{
		COODDKIEOPL.gameObject.SetActive(value: false);
		IEEEIDLJGNL.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82035L).NHIJNFCHPLL.EFBNCCHMFCE;
		PPFJLPBPNIJ();
	}

	public void JEENEEHNPJN(bool JMKDHFOIHCF)
	{
		if (NGOGLHKHNAJ != null)
		{
			NGOGLHKHNAJ.keepAnimatorControllerStateOnDisable = true;
			NGOGLHKHNAJ.ResetTrigger("FadeOut");
			NGOGLHKHNAJ.ResetTrigger("FadeIn");
			if (JMKDHFOIHCF)
			{
				NGOGLHKHNAJ.SetTrigger("FadeIn");
			}
			else
			{
				NGOGLHKHNAJ.SetTrigger("FadeOut");
			}
		}
	}

	private void KEENHJIKLOJ()
	{
		if (!(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF { KAHENOIHBPM: var dONIJOKCEHD, AABOHNOOMCM: var num } pDGJKNFBLCF))
		{
			return;
		}
		HJFEJIAOIBL.JGBILIJAMDJ value = default;
		MKKFBLBNOOI dataById = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(pDGJKNFBLCF.KAHENOIHBPM);
		uint num2 = LAMEPKHMMCO;
		if (dataById != null && OLLECOFAPHA >= dataById.BMHEJHPANMB)
		{
			num2 = (uint)Mathf.Max(0f, num2 - OLLECOFAPHA + dataById.BMHEJHPANMB);
		}
		value.BAKDNDAAMGE = num2;
		if (BLMPGPCNAOE != null)
		{
			value.EDJPIHLJLOO = new Dictionary<uint, uint>();
			value.BOCLMPOPODO = new Dictionary<uint, bool>();
			foreach (KeyValuePair<uint, LGAPOGHGGOB.MJHDJPDKNID> item in BLMPGPCNAOE.KMCHLPCHFAC)
			{
				value.EDJPIHLJLOO.Add(item.Key, item.Value.LOLLOOADACH + item.Value.EFICINCBBCD);
				value.BOCLMPOPODO.Add(item.Key, !item.Value.PDJJHHLJBEH);
			}
		}
		HJFEJIAOIBL hJFEJIAOIBL = new HJFEJIAOIBL(1, null, dONIJOKCEHD, num, value);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISettlementControlFightDialog, new object[6] { true, dataById2, null, null, 0u, hJFEJIAOIBL }, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<MessageSystemEx>.Instance.SendMessage(101202u, false);
		if (BLMPGPCNAOE == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, LGAPOGHGGOB.MJHDJPDKNID> item2 in BLMPGPCNAOE.KMCHLPCHFAC)
		{
			item2.Value.HMBPLJKMCDB();
		}
	}

	public void FPJIIJCFJFN()
	{
		if (!(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF))
		{
			return;
		}
		_ = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.BJHIGAPDGBP;
		MKKFBLBNOOI dataById = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(pDGJKNFBLCF.KAHENOIHBPM);
		if (dataById == null || dataById.BMHEJHPANMB == 0)
		{
			COODDKIEOPL.text = "-";
			return;
		}
		uint num = OLLECOFAPHA;
		if (num >= dataById.BMHEJHPANMB)
		{
			num = dataById.BMHEJHPANMB;
			COODDKIEOPL.color = DDAAHKENCDC;
		}
		else
		{
			COODDKIEOPL.color = IKCNBJBDMNI;
		}
		COODDKIEOPL.text = num.ToString();
	}

	public void KIKPEIIILDC(uint HNPMAKOFEGO, uint CCFNJIAIHMB)
	{
		KFOFBNFHEHI kFOFBNFHEHI = new KFOFBNFHEHI(UnityEngine.Object.Instantiate(LNOBFIALOOB.gameObject, OFHBODHCILP).transform, FJKECKDODOE);
		MOODOJDJEEL dataById = LKPKEOCIFAI.JCNDBCDOOBC.GetDataById(HNPMAKOFEGO);
		if (dataById != null)
		{
			uint num = dataById.JANBCAGKDBA;
			string empty = string.Empty;
			string pFKAPJDKDEG = string.Empty;
			bool flag = CCFNJIAIHMB >= num;
			if (flag)
			{
				empty = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82042L).NHIJNFCHPLL.EFBNCCHMFCE, dataById.LOFOELMBDBM.EFBNCCHMFCE);
			}
			else
			{
				empty = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				pFKAPJDKDEG = CCFNJIAIHMB + "/" + dataById.JANBCAGKDBA;
			}
			kFOFBNFHEHI.OHAPCAEJAGC(empty, pFKAPJDKDEG, flag);
		}
		HDHOALOKBCL.Add(kFOFBNFHEHI);
	}

	private int OFOPFDHCENF(LGAPOGHGGOB.MJHDJPDKNID ACCGGGPIHAM, LGAPOGHGGOB.MJHDJPDKNID FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.KELAGKMBLLE && !FMDHHEJLPML.KELAGKMBLLE)
		{
			return -1;
		}
		if (FMDHHEJLPML.KELAGKMBLLE && !ACCGGGPIHAM.KELAGKMBLLE)
		{
			return 1;
		}
		return 0;
	}

	public void PFMPPEHDFCP()
	{
		foreach (KFOFBNFHEHI item in HDHOALOKBCL)
		{
			item.MHEEICBDOEE();
		}
		HDHOALOKBCL.Clear();
	}

	private void BKGBAOOCLPA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101201u, AAHHNIAMICI);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(OFHBODHCILP.gameObject);
		OFHBODHCILP = null;
		foreach (KFOFBNFHEHI item in HDHOALOKBCL)
		{
			item.MHEEICBDOEE();
		}
		OLEMNMDGKEI.onClick.RemoveListener(PKGLOJLANLG);
		EABOCLFAKFB.onClick.RemoveListener(KEENHJIKLOJ);
		BKGBAOOCLPA();
		BLMPGPCNAOE?.GCOIBHGFMOC();
		IABMDILKHJD.Clear();
		IABMDILKHJD = null;
	}

	private void PKGLOJLANLG()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatControlFightScoreDialog, new NACHILFDIHE.HIILKBMEDOE
		{
			GICFPAGICGE = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.BJHIGAPDGBP
		}, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void IOPJMLFAFON()
	{
		IEEEIDLJGNL.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82035L).NHIJNFCHPLL.EFBNCCHMFCE;
		COODDKIEOPL.gameObject.SetActive(value: true);
		PPFJLPBPNIJ();
	}
}
