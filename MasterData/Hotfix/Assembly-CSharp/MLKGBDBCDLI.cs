using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MLKGBDBCDLI
{
	public enum JBDLHAKCFEO
	{
		None,
		Friend,
		Applier,
		Stranger,
		BlackList,
		PlaystationBlackList
	}

	[CompilerGenerated]
	private sealed class PAHCKPHJJJK
	{
		public JNGHCLDEGDI assistant;

		public MLKGBDBCDLI _003C_003E4__this;

		internal void OGAAJAHOAMJ()
		{
			int iHGGHEGNJIJ = ((_003C_003E4__this.NLCEOGLCJCH == JBDLHAKCFEO.Friend) ? 1 : 0);
			IGHDDMDBAMI.ABHOEMAOEBL(_003C_003E4__this.NEPGIDBICHN.FMMHLGLPKKM, assistant.LKOCAJICBBD.BJHIGAPDGBP, iHGGHEGNJIJ, assistant.LKOCAJICBBD.BOFNDDFNGMD);
		}

		public PAHCKPHJJJK()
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

	public int JGHOMMNALCB;

	public RolePublicCmdData NEPGIDBICHN;

	public JBDLHAKCFEO NLCEOGLCJCH;

	private LBOIMNHJOBI NJGENGMECOO;

	private LJGLOPFEINF DICJINLHDHM;

	private HGCHPJOHMAA NHFJAMHEHOM;

	private PGKHNDBDEBM CFHAOMFKAAM;

	private List<FDPIHLGLPHL> CLBGPBLIBFA = new List<FDPIHLGLPHL>();

	private List<PJNPACGBAKN> PLACKAHLKEB = new List<PJNPACGBAKN>();

	private GFButton BEIKHDHMBNB;

	private bool FMMBNIDCIAG = true;

	private float PMEPCGKLHKJ = 40f;

	private float DAHFINDELPM = 30f;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private RectTransform MLBPDCNIENG;

	private RectTransform DMIDJJKJPLJ;

	private Text JDHONFBEKIM;

	private RectTransform IKOAEMJADDO;

	private Text FFMFIJEHNCO;

	private RectTransform HKOEKOBNHKI;

	private ScrollListChild HECHEGEIDBF;

	private RectTransform AJICGEMDODC;

	private RectTransform MPIJNJIAOMB;

	private RectTransform PIOAADHLCOE;

	private GFButton MCMJCFGFILD;

	private GFButton BBFLFFAIFLJ;

	private GFButton CGMFDIEJJII;

	private GFButton PPHNJBLEHPM;

	private Text JIPMHEBILAI;

	private ScrollListChild IEMANPIGNKA;

	private Text KCIOGHKJAFI;

	private ScrollListChild OHIKFGLHAPK;

	private RectTransform HDNOCBKKKCH;

	private RectTransform DBLBJNDMKFB;

	private ScrollListChild BNMHIDIPLCJ;

	private RectTransform OPIAMCINHNL;

	private RectTransform HFGHFMJGDEH;

	private ScrollListChild LGHMBFMJLDE;

	private Image GICNEIJBONM;

	private RectTransform MKGKOFGBIHF;

	private RectTransform AGOEFBHKMFJ;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MAIFJPCNBGP()
	{
		HDNOCBKKKCH.gameObject.KLCJCELOAKB(NLCEOGLCJCH == JBDLHAKCFEO.Friend && NEPGIDBICHN.NOCMOPPGCKH != 0);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MCMJCFGFILD).onClick = CLGBNNKPHPH;
		MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = JINGAMMNEPB;
		MHCKECCEIAH.DCCGIKDBLPO(CGMFDIEJJII).onClick = GINCGKBACMG;
		MHCKECCEIAH.DCCGIKDBLPO(PPHNJBLEHPM).onClick = JMLKGDLDBAO;
		if (BEIKHDHMBNB != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(BEIKHDHMBNB).onClick = NIAEDPLPIOK;
		}
	}

	[CompilerGenerated]
	private void MAJDJFFFEDC(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
			if (cNGCIHFGPBD != null)
			{
				NEPGIDBICHN.AIDHMDEGJPD(cNGCIHFGPBD);
				BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(NEPGIDBICHN);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
			}
		}
	}

	[CompilerGenerated]
	private void MJJCIMBKBEH()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChatDialog, NEPGIDBICHN.FMMHLGLPKKM);
	}

	public void CNOJEBGJKCK(int JFDBEBMJNEE, RolePublicCmdData FOKCCMBPPMC, JBDLHAKCFEO PAPJDGEPNMB = JBDLHAKCFEO.Stranger)
	{
		Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
		anchoredPosition.x = 0f;
		HFGHFMJGDEH.anchoredPosition = anchoredPosition;
		JGHOMMNALCB = JFDBEBMJNEE;
		NEPGIDBICHN = FOKCCMBPPMC;
		NJGENGMECOO = new FALCBODPJIG(NEPGIDBICHN);
		NLCEOGLCJCH = PAPJDGEPNMB;
		if (FOKCCMBPPMC == null)
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		bool flag = PAPJDGEPNMB == JBDLHAKCFEO.Friend && FOKCCMBPPMC.IOAGMPDHOMG != null && FOKCCMBPPMC.IOAGMPDHOMG != string.Empty;
		DCLHIBHKHKB.text = FOKCCMBPPMC.MOLMKCBPIAH;
		KCIOGHKJAFI.gameObject.KLCJCELOAKB(flag);
		if (flag)
		{
			KCIOGHKJAFI.text = FOKCCMBPPMC.IOAGMPDHOMG;
			DCLHIBHKHKB.text = "(" + FOKCCMBPPMC.MOLMKCBPIAH + ")";
		}
		MLBPDCNIENG.gameObject.KLCJCELOAKB(FOKCCMBPPMC.KNKHBGHONKN());
		DMIDJJKJPLJ.gameObject.KLCJCELOAKB(FOKCCMBPPMC.GDNMDEGNDEK);
		HKOEKOBNHKI.gameObject.KLCJCELOAKB(PAPJDGEPNMB == JBDLHAKCFEO.Friend && FOKCCMBPPMC.BCFBEMOGGHD);
		IKOAEMJADDO.gameObject.KLCJCELOAKB(PAPJDGEPNMB == JBDLHAKCFEO.Friend && !FOKCCMBPPMC.BCFBEMOGGHD);
		if (!FOKCCMBPPMC.BCFBEMOGGHD)
		{
			FFMFIJEHNCO.text = Singleton<PDAFHONNGIH>.Instance.ECPBNDKAHNG(FOKCCMBPPMC.CLJIHFNBOGI);
		}
		if (FOKCCMBPPMC.PDHMHNHKIIP.Equals(string.Empty))
		{
			JIPMHEBILAI.text = HOMJKCMHFCE.OEFJKLGKDEC(391084);
		}
		else
		{
			string text = string.Empty;
			char[] array = FOKCCMBPPMC.PDHMHNHKIIP.ToCharArray();
			foreach (char c in array)
			{
				JIPMHEBILAI.text = $"{text}{c}";
				if (JIPMHEBILAI.preferredWidth > JIPMHEBILAI.rectTransform.rect.width)
				{
					JIPMHEBILAI.text = text + "...";
					break;
				}
				text = $"{text}{c}";
			}
		}
		JDHONFBEKIM.text = $"Lv.{FOKCCMBPPMC.CBLHHMLLKCE}";
		AJICGEMDODC.gameObject.KLCJCELOAKB(PAPJDGEPNMB == JBDLHAKCFEO.Friend);
		PIOAADHLCOE.gameObject.KLCJCELOAKB(PAPJDGEPNMB == JBDLHAKCFEO.Applier);
		DBLBJNDMKFB.gameObject.KLCJCELOAKB(PAPJDGEPNMB == JBDLHAKCFEO.Stranger && !Singleton<PDAFHONNGIH>.Instance.PHILIMIFOPO(FOKCCMBPPMC.FMMHLGLPKKM));
		MPIJNJIAOMB.gameObject.KLCJCELOAKB(PAPJDGEPNMB == JBDLHAKCFEO.Stranger && Singleton<PDAFHONNGIH>.Instance.PHILIMIFOPO(FOKCCMBPPMC.FMMHLGLPKKM));
		for (int j = 0; j < HECHEGEIDBF.transform.childCount; j++)
		{
			Object.Destroy(HECHEGEIDBF.transform.GetChild(j).gameObject);
		}
		Transform transform = HECHEGEIDBF.GHHMGPGKEBD();
		BEIKHDHMBNB = transform.GetComponent<GFButton>();
		new OLDEEANKNNL(transform).PKBKGFGNFBL(FOKCCMBPPMC.OJMMBKNFBDC);
		if (NHFJAMHEHOM != null)
		{
			NHFJAMHEHOM.MHEEICBDOEE();
			NHFJAMHEHOM = null;
		}
		for (int k = 0; k < OHIKFGLHAPK.transform.childCount; k++)
		{
			Transform child = OHIKFGLHAPK.transform.GetChild(k);
			if (!child.gameObject.name.Equals("Text_LV"))
			{
				Object.Destroy(child.gameObject);
			}
		}
		if (FOKCCMBPPMC.MDEGFOMNGGA != 0 && FOKCCMBPPMC.MDEGFOMNGGA != LKPKEOCIFAI.HJEOEEHIBHG.KHOKEBELKDA)
		{
			Transform iIHMKDNGOAA = OHIKFGLHAPK.GHHMGPGKEBD();
			NHFJAMHEHOM = new HGCHPJOHMAA(iIHMKDNGOAA);
			NHFJAMHEHOM.AGHHMENBCAK(IDJOLHPECMD: true);
			NHFJAMHEHOM.AEODKCAPBCM(NMBFAHLNFFF: false);
			NHFJAMHEHOM.JDICMDMNGHK(FOKCCMBPPMC);
		}
		MAIFJPCNBGP();
		LJPJGLFFJGH();
		EAIELJDFLDI();
		JJKLAPIFKKC();
		OOBLBIHLJJB();
		CFHAOMFKAAM.PKBKGFGNFBL(NJGENGMECOO.LLGEIAAGBNG(0));
		AKCGLEODELE();
	}

	public void GINCGKBACMG(GameObject BPNAMLNEDMJ)
	{
		Singleton<PDAFHONNGIH>.Instance.EMABCMGIAMI(NEPGIDBICHN.FMMHLGLPKKM, BKMJLFJOHCN: true);
	}

	public void NIAEDPLPIOK(GameObject BPNAMLNEDMJ)
	{
		Singleton<PDAFHONNGIH>.Instance.AKHHAFHKOAA(NEPGIDBICHN.FMMHLGLPKKM, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
				if (cNGCIHFGPBD != null)
				{
					NEPGIDBICHN.AIDHMDEGJPD(cNGCIHFGPBD);
					BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(NEPGIDBICHN);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
				}
			}
		});
	}

	private void IBGPOCMBBNE(GameObject BPNAMLNEDMJ)
	{
		Singleton<CFJIDOGOJDE>.Instance.KJCGKELMEKK(NEPGIDBICHN.FMMHLGLPKKM);
	}

	private void OOBLBIHLJJB()
	{
		if (NEPGIDBICHN == null || NEPGIDBICHN.OJMMBKNFBDC == null)
		{
			BNMHIDIPLCJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		BNMHIDIPLCJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		uint jJDBINEHHEK = KFFABGLBALF.PKEDMIHHDJI(NEPGIDBICHN.OJMMBKNFBDC.LGCGKHFJGIK);
		DICJINLHDHM.DLLKBLONLCE(jJDBINEHHEK);
	}

	public void LKOLLIOIEBI()
	{
		float width = OPIAMCINHNL.rect.width;
		float num = HFGHFMJGDEH.rect.width * HFGHFMJGDEH.localScale.x;
		if (num + DAHFINDELPM < width)
		{
			return;
		}
		float num2 = num + DAHFINDELPM - width;
		Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
		float x = anchoredPosition.x;
		if (FMMBNIDCIAG)
		{
			x -= PMEPCGKLHKJ * Time.deltaTime;
			if (x <= 0f - num2)
			{
				FMMBNIDCIAG = false;
				x = 0f - num2;
			}
		}
		else
		{
			x += PMEPCGKLHKJ * Time.deltaTime;
			if (x >= 0f)
			{
				FMMBNIDCIAG = true;
				x = 0f;
			}
		}
		anchoredPosition.x = x;
		HFGHFMJGDEH.anchoredPosition = anchoredPosition;
	}

	public void MHEEICBDOEE()
	{
		NHFJAMHEHOM?.MHEEICBDOEE();
		DICJINLHDHM.MHEEICBDOEE();
	}

	public void JMLKGDLDBAO(GameObject BPNAMLNEDMJ)
	{
		Singleton<PDAFHONNGIH>.Instance.EMABCMGIAMI(NEPGIDBICHN.FMMHLGLPKKM, BKMJLFJOHCN: false);
	}

	[CompilerGenerated]
	private void HIAELCIFJDB(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO.PDGJBGCPCDD())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391017));
			DBLBJNDMKFB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			MPIJNJIAOMB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
	}

	public MLKGBDBCDLI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DICJINLHDHM = new LJGLOPFEINF(BNMHIDIPLCJ.JBJILGPFMHJ());
		CFHAOMFKAAM = new PGKHNDBDEBM(AGOEFBHKMFJ);
	}

	private void AKCGLEODELE()
	{
		if (NEPGIDBICHN == null || NEPGIDBICHN.OJMMBKNFBDC == null || NEPGIDBICHN.OJMMBKNFBDC.FHIJJKLFAHG == 0)
		{
			MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IKHLLNMKHGP dataById = LKPKEOCIFAI.CENANFMKJCH.GetDataById(NEPGIDBICHN.OJMMBKNFBDC.FHIJJKLFAHG);
		if (dataById == null)
		{
			MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (string.IsNullOrEmpty(dataById.GMMOMGEMNBG))
		{
			MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		MKGKOFGBIHF.KJKHOEOBEPE(JLDANEKNAAH: true);
		GICNEIJBONM.sprite = dataById.JCECKOKCBHN();
	}

	public void BMDKBMCPDKO(string FJNMJHHEEME)
	{
		Singleton<PDAFHONNGIH>.Instance.DENIIDMALBA(NEPGIDBICHN.FMMHLGLPKKM, FJNMJHHEEME);
	}

	public void JINGAMMNEPB(GameObject BPNAMLNEDMJ)
	{
		if (Singleton<PDAFHONNGIH>.Instance.IGIGDLOGLDD().Count >= LKPKEOCIFAI.NFHGNKKDPII.PNNHILLLLCK)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391095));
			return;
		}
		Singleton<PDAFHONNGIH>.Instance.HNPHMJEHIEO(NEPGIDBICHN.FMMHLGLPKKM, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO.PDGJBGCPCDD())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391017));
				DBLBJNDMKFB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				MPIJNJIAOMB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			}
		});
	}

	public void CLGBNNKPHPH(GameObject BPNAMLNEDMJ)
	{
		HNPDKPBBNJF.CDCMOABGELG(() =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChatDialog, NEPGIDBICHN.FMMHLGLPKKM);
		});
	}

	private void LJPJGLFFJGH()
	{
		foreach (PJNPACGBAKN item in PLACKAHLKEB)
		{
			Object.Destroy(item.IIOABMACGMK.gameObject);
		}
		PLACKAHLKEB.Clear();
		int num = 0;
		using (IEnumerator<JNGHCLDEGDI> enumerator2 = NEPGIDBICHN.EAIDKDPDABO.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				PAHCKPHJJJK CS_0024_003C_003E8__locals7 = new PAHCKPHJJJK();
				CS_0024_003C_003E8__locals7._003C_003E4__this = this;
				CS_0024_003C_003E8__locals7.assistant = enumerator2.Current;
				num++;
				PJNPACGBAKN pJNPACGBAKN = new PJNPACGBAKN(IEMANPIGNKA.GHHMGPGKEBD());
				JKJMBBELLHG jKJMBBELLHG = new JKJMBBELLHG(NEPGIDBICHN.FMMHLGLPKKM, CS_0024_003C_003E8__locals7.assistant.LKOCAJICBBD);
				pJNPACGBAKN.KENHJPCCCJB(jKJMBBELLHG.LNFLJEKNLOI);
				pJNPACGBAKN.FKMOPLFDHKC(() =>
				{
					int iHGGHEGNJIJ = ((CS_0024_003C_003E8__locals7._003C_003E4__this.NLCEOGLCJCH == JBDLHAKCFEO.Friend) ? 1 : 0);
					IGHDDMDBAMI.ABHOEMAOEBL(CS_0024_003C_003E8__locals7._003C_003E4__this.NEPGIDBICHN.FMMHLGLPKKM, CS_0024_003C_003E8__locals7.assistant.LKOCAJICBBD.BJHIGAPDGBP, iHGGHEGNJIJ, CS_0024_003C_003E8__locals7.assistant.LKOCAJICBBD.BOFNDDFNGMD);
				});
				PLACKAHLKEB.Add(pJNPACGBAKN);
			}
		}
		for (int num2 = 0; num2 < 3 - num; num2++)
		{
			PJNPACGBAKN pJNPACGBAKN2 = new PJNPACGBAKN(IEMANPIGNKA.GHHMGPGKEBD());
			pJNPACGBAKN2.ODFPNIBMLGC(JCKLKPMBLED: true);
			PLACKAHLKEB.Add(pJNPACGBAKN2);
		}
		IEMANPIGNKA.KJKHOEOBEPE(NLCEOGLCJCH != JBDLHAKCFEO.PlaystationBlackList && NLCEOGLCJCH != JBDLHAKCFEO.BlackList);
	}

	private void JJKLAPIFKKC()
	{
		int num = LKPKEOCIFAI.EBONOGLMHLD.GMNAABLKBEM;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			FAMJDPHBNPO fAMJDPHBNPO = NJGENGMECOO.KJLNPLELJAC(i);
			if (fAMJDPHBNPO != null && fAMJDPHBNPO.AFFJPPPMDLD())
			{
				FDPIHLGLPHL fDPIHLGLPHL;
				if (num2 < CLBGPBLIBFA.Count)
				{
					fDPIHLGLPHL = CLBGPBLIBFA.get_Item(num2);
				}
				else
				{
					fDPIHLGLPHL = new FDPIHLGLPHL(LGHMBFMJLDE.JBJILGPFMHJ());
					CLBGPBLIBFA.Add(fDPIHLGLPHL);
				}
				fDPIHLGLPHL.AGHHMENBCAK(IDJOLHPECMD: true);
				fDPIHLGLPHL.PKBKGFGNFBL(fAMJDPHBNPO);
				num2++;
			}
		}
		for (int j = num2; j < CLBGPBLIBFA.Count; j++)
		{
			CLBGPBLIBFA.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		LGHMBFMJLDE.KJKHOEOBEPE(num2 > 0);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MLBPDCNIENG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Vip");
		DMIDJJKJPLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Star");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		IKOAEMJADDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Offline");
		FFMFIJEHNCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OfflineTime");
		HKOEKOBNHKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Online");
		HECHEGEIDBF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Avatar");
		AJICGEMDODC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chat");
		MPIJNJIAOMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Add");
		PIOAADHLCOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Apply");
		MCMJCFGFILD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Chat");
		BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Add");
		CGMFDIEJJII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Agree");
		PPHNJBLEHPM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Refuse");
		JIPMHEBILAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sign");
		IEMANPIGNKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Chr");
		KCIOGHKJAFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Mark");
		OHIKFGLHAPK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Reputation");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DBLBJNDMKFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sent");
		BNMHIDIPLCJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_OutfitCollection");
		OPIAMCINHNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Viewport");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		LGHMBFMJLDE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_GameplayTag");
		GICNEIJBONM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ThemeBg");
		MKGKOFGBIHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Theme");
		AGOEFBHKMFJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ESTag");
	}
}
