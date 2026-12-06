using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KDEFEDEECNH
{
	private uint BBADBPKMNDA;

	private uint HNPMAKOFEGO;

	private int OPADFCOKLIM;

	private OMJOLDLEBEG CALAGKJPPDG;

	private AJDICLBNJGB JCEIECIHNLE;

	private List<MJHJCPICCOD> DJNPFDJGPOF = new List<MJHJCPICCOD>();

	private List<MJHJCPICCOD> OMKHIGAFMOJ = new List<MJHJCPICCOD>();

	private Action FGCFIOFCAFG;

	private Action PDKHPNJPKJH;

	private Action HKLHEPIFABJ;

	private Action<uint> OFILPLJCBGP;

	private JEPANPMDMCK NNOKFFAGFFM;

	private JEPANPMDMCK CLBGADEPDOL;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text HKBFFCPCLEB;

	private Button BPJLKLNNENP;

	private ScrollListChild FAALMOIFKAC;

	private Button PGIKCGODCCA;

	private ScrollListChild EJDONFDEFIN;

	private GFButton HFAAEMHJDMG;

	private GFButton KMBEGBIBLCL;

	private Button HHLCCPMCHCB;

	private Button EALJANMLKCJ;

	private ScrollListChild NFBPALMHILK;

	private ScrollListChild ADIPCMOGCNK;

	private RectTransform MDJMMBLOMJP;

	private RectTransform OIBEPODIJJK;

	private Text AEAEMNGPIFA;

	private Button KNFNPHINDAO;

	private RectTransform IIHNDLIHEFF;

	private UICountdown IEDAMBOBOGE;

	private RectTransform LCJBOPKNICI;

	private Text GCCECLGBNNO;

	private RectTransform ILDFHHDOOGJ;

	private RectTransform DMBDDKIPJOL;

	private void DDMGPLNOGHJ()
	{
		for (int i = 0; i < OMKHIGAFMOJ.Count; i++)
		{
			OMKHIGAFMOJ.get_Item(i).MHEEICBDOEE();
		}
		OMKHIGAFMOJ.Clear();
	}

	private void BGHDKLHLGAE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HFAAEMHJDMG).onClick = DPJPNDMKKKJ;
		MHCKECCEIAH.DCCGIKDBLPO(KMBEGBIBLCL).onClick = GGILPNLAPHK;
		MHCKECCEIAH.DCCGIKDBLPO(EALJANMLKCJ).onClick = KPLHMLJPHEC;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = FHFNGGGOEKD;
		MHCKECCEIAH.DCCGIKDBLPO(KNFNPHINDAO).onClick = IFDCNMBMMAI;
		HFAAEMHJDMG.enabled = CALAGKJPPDG != null && CALAGKJPPDG.BFNMHCFDELN == KFPABHOKLIB.None;
		KMBEGBIBLCL.enabled = CALAGKJPPDG != null && CALAGKJPPDG.BFNMHCFDELN == KFPABHOKLIB.None;
	}

	private void PBHIOPICNND(List<uint> DGENDJHBAOM)
	{
		HDEJDLHBBAI dataById = LKPKEOCIFAI.GFAEJELGCMH.GetDataById(CALAGKJPPDG.NCJEBBJBGDG);
		MapField<uint, uint> mapField = dataById.MLJPPGGOMCA;
		float num = 1f;
		bool flag = true;
		foreach (KeyValuePair<uint, uint> item in mapField)
		{
			if (DGENDJHBAOM.Contains(item.Key))
			{
				MNNHBKHCNLN dataById2 = LKPKEOCIFAI.JCEDOBBPLIN.GetDataById(item.Value);
				if (dataById2.HCIIKMGFMON == 2)
				{
					num *= (float)(100 - dataById2.AIHCEBGNFBA) / 100f;
					flag = false;
				}
			}
		}
		if (!flag)
		{
			AEAEMNGPIFA.text = DKPKAKAEJLO.FGFEBGGJAKA((uint)Mathf.Ceil((float)dataById.DCHHBJBFKKI * num));
			AEAEMNGPIFA.color = OGHFECDKBND.MEDJBLNGOHO;
		}
	}

	private void IFDCNMBMMAI(GameObject PJIBLJBPEAO)
	{
		if (HKLHEPIFABJ != null)
		{
			HKLHEPIFABJ();
		}
	}

	private void GFPGLCJCFGO(bool IDHNLKIIHLM)
	{
		if (!IDHNLKIIHLM)
		{
			return;
		}
		Singleton<EJIIEGCBHND>.Instance.PEEIFBCHOEA((int IHIJNGMLPPK) =>
		{
			if (IHIJNGMLPPK == -1000001)
			{
				CALAGKJPPDG = Singleton<EJIIEGCBHND>.Instance.DHACFFAHHDC(BBADBPKMNDA, HNPMAKOFEGO, OPADFCOKLIM);
				CINGBNDIAGE();
			}
		});
	}

	private void CINGBNDIAGE()
	{
		switch (CALAGKJPPDG.BFNMHCFDELN)
		{
		case KFPABHOKLIB.None:
		{
			OIBEPODIJJK.gameObject.SetActive(value: true);
			LCJBOPKNICI.gameObject.SetActive(value: false);
			MDJMMBLOMJP.gameObject.SetActive(value: false);
			IIHNDLIHEFF.gameObject.SetActive(value: false);
			HDEJDLHBBAI dataById = LKPKEOCIFAI.GFAEJELGCMH.GetDataById(HNPMAKOFEGO);
			AEAEMNGPIFA.text = DKPKAKAEJLO.FGFEBGGJAKA(dataById.DCHHBJBFKKI);
			GCCECLGBNNO.text = HOMJKCMHFCE.OEFJKLGKDEC(260194);
			AEAEMNGPIFA.color = OGHFECDKBND.AJGLLNPBLFN;
			break;
		}
		case KFPABHOKLIB.Doing:
			IIHNDLIHEFF.gameObject.SetActive(value: true);
			MDJMMBLOMJP.gameObject.SetActive(value: false);
			OIBEPODIJJK.gameObject.SetActive(value: false);
			IEDAMBOBOGE.GMBABDPHHIL(CALAGKJPPDG.OLFFCCHBKAN + CALAGKJPPDG.DCHHBJBFKKI);
			IEDAMBOBOGE.LANABCFKEAD(GFPGLCJCFGO);
			GCCECLGBNNO.text = HOMJKCMHFCE.OEFJKLGKDEC(260213);
			break;
		case KFPABHOKLIB.Done:
			IIHNDLIHEFF.gameObject.SetActive(value: false);
			MDJMMBLOMJP.gameObject.SetActive(value: true);
			OIBEPODIJJK.gameObject.SetActive(value: false);
			GCCECLGBNNO.text = HOMJKCMHFCE.OEFJKLGKDEC(260213);
			break;
		}
	}

	private void BMHGLFKIELI()
	{
		string[] array = LKPKEOCIFAI.GFAEJELGCMH.GetDataById(HNPMAKOFEGO).HMGBJKGIKJM.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				string[] array2 = array[i].Split(':');
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EJDONFDEFIN.GHHMGPGKEBD());
				mJHJCPICCOD.OEFDOBHINHI(uint.Parse(array2[0]), int.Parse(array2[1]), 0L);
				OMKHIGAFMOJ.Add(mJHJCPICCOD);
			}
		}
	}

	public void NEAKAKJDMDP(Action JJKNCOLEFOO)
	{
		PDKHPNJPKJH = JJKNCOLEFOO;
	}

	public void LGIFONBLNEC(List<uint> DGENDJHBAOM)
	{
		LCJBOPKNICI.gameObject.SetActive(DGENDJHBAOM.Count > 0);
		if (DGENDJHBAOM.Count <= 0 || CALAGKJPPDG == null)
		{
			if (NNOKFFAGFFM != null)
			{
				NNOKFFAGFFM.MHEEICBDOEE();
				NNOKFFAGFFM = null;
			}
			if (CLBGADEPDOL != null)
			{
				CLBGADEPDOL.MHEEICBDOEE();
				CLBGADEPDOL = null;
			}
			HNPDKPBBNJF.BOCNBCKMHOI(ILDFHHDOOGJ, ECACABAAFDJ: true);
			HNPDKPBBNJF.BOCNBCKMHOI(DMBDDKIPJOL, ECACABAAFDJ: true);
		}
		else if (DGENDJHBAOM.Count == 1)
		{
			if (NNOKFFAGFFM == null)
			{
				Transform iIHMKDNGOAA = NFBPALMHILK.GHHMGPGKEBD();
				NNOKFFAGFFM = new JEPANPMDMCK(iIHMKDNGOAA);
			}
			EOICOPLMKAL dMLAAAJAFLL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(DGENDJHBAOM.get_Item(0));
			NNOKFFAGFFM.PKBKGFGNFBL(dMLAAAJAFLL);
			NNOKFFAGFFM.COGMGLANOMN(IDJOLHPECMD: false);
			NNOKFFAGFFM.GAMHCHLKMLK(IDJOLHPECMD: false);
			NNOKFFAGFFM.HGPHDADPPGC(Singleton<EJIIEGCBHND>.Instance.DKGNJLLKCHP(CALAGKJPPDG.NCJEBBJBGDG, DGENDJHBAOM.get_Item(0)) > 0);
			NNOKFFAGFFM.NMPKFNJHIIE(CALAGKJPPDG.BFNMHCFDELN == KFPABHOKLIB.None);
			if (CLBGADEPDOL != null)
			{
				CLBGADEPDOL.MHEEICBDOEE();
				CLBGADEPDOL = null;
			}
			HNPDKPBBNJF.BOCNBCKMHOI(ILDFHHDOOGJ, ECACABAAFDJ: false);
			HNPDKPBBNJF.BOCNBCKMHOI(DMBDDKIPJOL, ECACABAAFDJ: true);
		}
		else
		{
			if (NNOKFFAGFFM == null)
			{
				Transform iIHMKDNGOAA2 = NFBPALMHILK.GHHMGPGKEBD();
				NNOKFFAGFFM = new JEPANPMDMCK(iIHMKDNGOAA2);
			}
			EOICOPLMKAL dMLAAAJAFLL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(DGENDJHBAOM.get_Item(0));
			NNOKFFAGFFM.PKBKGFGNFBL(dMLAAAJAFLL2);
			NNOKFFAGFFM.COGMGLANOMN(IDJOLHPECMD: false);
			NNOKFFAGFFM.GAMHCHLKMLK(IDJOLHPECMD: false);
			NNOKFFAGFFM.HGPHDADPPGC(Singleton<EJIIEGCBHND>.Instance.DKGNJLLKCHP(CALAGKJPPDG.NCJEBBJBGDG, DGENDJHBAOM.get_Item(0)) > 0);
			NNOKFFAGFFM.NMPKFNJHIIE(CALAGKJPPDG.BFNMHCFDELN == KFPABHOKLIB.None);
			if (CLBGADEPDOL == null)
			{
				Transform iIHMKDNGOAA3 = ADIPCMOGCNK.GHHMGPGKEBD();
				CLBGADEPDOL = new JEPANPMDMCK(iIHMKDNGOAA3);
			}
			EOICOPLMKAL dMLAAAJAFLL3 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(DGENDJHBAOM.get_Item(1));
			CLBGADEPDOL.PKBKGFGNFBL(dMLAAAJAFLL3);
			CLBGADEPDOL.COGMGLANOMN(IDJOLHPECMD: false);
			CLBGADEPDOL.GAMHCHLKMLK(IDJOLHPECMD: false);
			CLBGADEPDOL.HGPHDADPPGC(Singleton<EJIIEGCBHND>.Instance.DKGNJLLKCHP(CALAGKJPPDG.NCJEBBJBGDG, DGENDJHBAOM.get_Item(1)) > 0);
			CLBGADEPDOL.NMPKFNJHIIE(CALAGKJPPDG.BFNMHCFDELN == KFPABHOKLIB.None);
			HNPDKPBBNJF.BOCNBCKMHOI(ILDFHHDOOGJ, ECACABAAFDJ: false);
			HNPDKPBBNJF.BOCNBCKMHOI(DMBDDKIPJOL, ECACABAAFDJ: false);
		}
		AEAEMNGPIFA.color = OGHFECDKBND.AJGLLNPBLFN;
		if (CALAGKJPPDG != null && CALAGKJPPDG.BFNMHCFDELN == KFPABHOKLIB.None)
		{
			PBHIOPICNND(DGENDJHBAOM);
		}
		if (CALAGKJPPDG != null)
		{
			BHNENBCCKHC(DGENDJHBAOM);
		}
	}

	private void DPJPNDMKKKJ(GameObject PJIBLJBPEAO)
	{
		if (OFILPLJCBGP != null)
		{
			OFILPLJCBGP(0u);
		}
	}

	private void EOJCBCCJNMN()
	{
		if (NNOKFFAGFFM != null)
		{
			NNOKFFAGFFM.MHEEICBDOEE();
			NNOKFFAGFFM = null;
		}
		if (CLBGADEPDOL != null)
		{
			CLBGADEPDOL.MHEEICBDOEE();
			CLBGADEPDOL = null;
		}
	}

	public void LGBMOLPPHBN(Action JJKNCOLEFOO)
	{
		FGCFIOFCAFG = JJKNCOLEFOO;
	}

	public void MHEEICBDOEE()
	{
		FFOIIHJFIBC();
		EOJCBCCJNMN();
		IEDAMBOBOGE.OEFAIECECGB();
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		if (PDKHPNJPKJH != null)
		{
			PDKHPNJPKJH();
		}
	}

	private void OKCIDFPCPOB()
	{
		FKIGFDDPDBB();
		HDEJDLHBBAI dataById = LKPKEOCIFAI.GFAEJELGCMH.GetDataById(HNPMAKOFEGO);
		HKBFFCPCLEB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.CMJOGKEALJF);
		IFBIAEBMIPB();
	}

	private void IFBIAEBMIPB()
	{
		string[] array = LKPKEOCIFAI.GFAEJELGCMH.GetDataById(HNPMAKOFEGO).MKJOGEMMELC.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				string[] array2 = array[i].Split(':');
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				mJHJCPICCOD.OEFDOBHINHI(uint.Parse(array2[0]), int.Parse(array2[1]), 0L);
				DJNPFDJGPOF.Add(mJHJCPICCOD);
			}
		}
	}

	private void BHNENBCCKHC(List<uint> DGENDJHBAOM)
	{
		MapField<uint, uint> mapField = LKPKEOCIFAI.GFAEJELGCMH.GetDataById(CALAGKJPPDG.NCJEBBJBGDG).MLJPPGGOMCA;
		int num = 0;
		foreach (KeyValuePair<uint, uint> item in mapField)
		{
			if (DGENDJHBAOM.Contains(item.Key) && LKPKEOCIFAI.JCEDOBBPLIN.GetDataById(item.Value).HCIIKMGFMON == 1)
			{
				num++;
			}
		}
		if (num > 0)
		{
			DDMGPLNOGHJ();
			for (int i = 0; i < num; i++)
			{
				BMHGLFKIELI();
			}
		}
		else
		{
			DDMGPLNOGHJ();
		}
	}

	public void PBKIGMIJOPD(Action<uint> JJKNCOLEFOO)
	{
		OFILPLJCBGP = JJKNCOLEFOO;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		BPJLKLNNENP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpTitle");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PGIKCGODCCA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpTitleExtra");
		EJDONFDEFIN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentExtra");
		HFAAEMHJDMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrSel1");
		KMBEGBIBLCL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrSel2");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		EALJANMLKCJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Dispatch");
		NFBPALMHILK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar1");
		ADIPCMOGCNK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar2");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
		OIBEPODIJJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dispatch");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		KNFNPHINDAO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Retract");
		IIHNDLIHEFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Retract");
		IEDAMBOBOGE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_Time");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		GCCECLGBNNO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTip");
		ILDFHHDOOGJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAdd1");
		DMBDDKIPJOL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAdd2");
	}

	private void KPLHMLJPHEC(GameObject PJIBLJBPEAO)
	{
		if (FGCFIOFCAFG != null)
		{
			FGCFIOFCAFG();
		}
	}

	[CompilerGenerated]
	private void ACBOPMDNLPH(int IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK == -1000001)
		{
			CALAGKJPPDG = Singleton<EJIIEGCBHND>.Instance.DHACFFAHHDC(BBADBPKMNDA, HNPMAKOFEGO, OPADFCOKLIM);
			CINGBNDIAGE();
		}
	}

	public KDEFEDEECNH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void FKIGFDDPDBB()
	{
		for (int i = 0; i < DJNPFDJGPOF.Count; i++)
		{
			DJNPFDJGPOF.get_Item(i).MHEEICBDOEE();
		}
		DJNPFDJGPOF.Clear();
	}

	private void FFOIIHJFIBC()
	{
		FKIGFDDPDBB();
		DDMGPLNOGHJ();
	}

	private void GGILPNLAPHK(GameObject PJIBLJBPEAO)
	{
		if (OFILPLJCBGP != null)
		{
			OFILPLJCBGP(1u);
		}
	}

	public void PKBKGFGNFBL(AJDICLBNJGB JCEIECIHNLE, uint BBADBPKMNDA, uint HNPMAKOFEGO, int OPADFCOKLIM)
	{
		this.JCEIECIHNLE = JCEIECIHNLE;
		this.HNPMAKOFEGO = HNPMAKOFEGO;
		this.BBADBPKMNDA = BBADBPKMNDA;
		this.OPADFCOKLIM = OPADFCOKLIM;
		CALAGKJPPDG = Singleton<EJIIEGCBHND>.Instance.DHACFFAHHDC(BBADBPKMNDA, HNPMAKOFEGO, OPADFCOKLIM);
		CINGBNDIAGE();
		BGHDKLHLGAE();
		OKCIDFPCPOB();
		LGIFONBLNEC(CALAGKJPPDG.AIHNOHMJAKL.ToList());
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void EIKNAFAINBM(Action JJKNCOLEFOO)
	{
		HKLHEPIFABJ = JJKNCOLEFOO;
	}
}
