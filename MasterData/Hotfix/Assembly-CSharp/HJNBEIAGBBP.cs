using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Spine.Unity;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HJNBEIAGBBP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class JGLNAKLIPJE
	{
		public MAILIGGMICF playerData;

		public HJNBEIAGBBP _003C_003E4__this;

		internal void MKANFGKHCMJ(string s, UnityEngine.Object o, object arg3)
		{
			if (o != null)
			{
				GameObject gameObject = (GameObject)o;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if ((bool)component)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				}
				SkeletonGraphic component2 = gameObject.GetComponent<SkeletonGraphic>();
				if ((bool)component2)
				{
					component2.initialSkinName = (MFOJJCADFLK.FNGCCMMKDEK(playerData.HKABJEGPDIO) ? "default" : playerData.HKABJEGPDIO);
					component2.Initialize(overwrite: true);
				}
				MHCKECCEIAH.CDGBJPIFIIN(gameObject, _003C_003E4__this.KDNGDCHEIHO.gameObject);
				_003C_003E4__this.LBKNACBGNPI.Add(playerData.ENLMGGLOEFO, component);
				_003C_003E4__this.LPFMCAJHENM(component);
			}
		}

		public JGLNAKLIPJE()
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

	private DANBANMBJHL DPOJDKCOLCA;

	private uint AEOGONDJLKH;

	private List<uint> DOFDIMPANLJ;

	private int MGCMJABFOLB = -1;

	private Dictionary<string, GFSpineUI> LBKNACBGNPI = new Dictionary<string, GFSpineUI>();

	private GFSpineUI NEKDGFKLKPH;

	private List<GameObject> IBCNEMCPAEG = new List<GameObject>();

	private List<GameObject> JLMBHPNGBCN = new List<GameObject>();

	private uint AJOOHMMEMPF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button LKCDBAIEFKO;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform DFPEHKNGGPM;

	private RectTransform IKENEOJGBGO;

	private SuperGridScrollerController PCBOGLHCIEF;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform KDNGDCHEIHO;

	private Text DCLHIBHKHKB;

	private RectTransform JCJMIEOKEAI;

	private Text KMHNCLFGFCE;

	private Text GHPKNKCOMNF;

	private Text KADOAFBFPNH;

	private RectTransform HFIFOOHKIBM;

	private Animator EGNGGOKFPNM;

	private Image CINMLHCJGPD;

	private void LPFMCAJHENM(GFSpineUI FOCCLDMLHJB)
	{
		if (NEKDGFKLKPH != null)
		{
			NEKDGFKLKPH.PADJHECFOCO(OMMJIBKJKGE.KOKDAPHLDLA, EIJJJNEBLLN: true);
			NEKDGFKLKPH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		NEKDGFKLKPH = FOCCLDMLHJB;
		NEKDGFKLKPH.PADJHECFOCO(OMMJIBKJKGE.FEEJPOONKEC, EIJJJNEBLLN: true);
		NEKDGFKLKPH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		DPOJDKCOLCA = LKPKEOCIFAI.NLLCGKOLKID.GetDataById(BMDIPEFJKEB.HALKIJFLACK);
		IGFIOIKFKEO();
		PCBOGLHCIEF.FNDPOPNPFMI = GMEFNBIMCGK;
		PCBOGLHCIEF.PLPAJEHLGFB = LONFKADMIAH;
		OONPFEHKJFE();
		BKLNOBHICGJ();
		LNFDMFPNLHI(DOFDIMPANLJ.get_Item(0), 0, NICMJKNHLGO: true);
	}

	private void LNFDMFPNLHI(uint GLMHFKJLMDP, int JFDBEBMJNEE, bool NICMJKNHLGO)
	{
		if (NICMJKNHLGO)
		{
			if (MGCMJABFOLB > -1 && MGCMJABFOLB != JFDBEBMJNEE)
			{
				(PCBOGLHCIEF.LKJODPPBHEN(MGCMJABFOLB).DMLAAAJAFLL as CCGKKGNHJKK).BEDBMODOIEI(MPGDNMFPONO: true);
			}
			(PCBOGLHCIEF.LKJODPPBHEN(JFDBEBMJNEE).DMLAAAJAFLL as CCGKKGNHJKK).BEDBMODOIEI(MPGDNMFPONO: false);
			MGCMJABFOLB = JFDBEBMJNEE;
			CKPMCCCGHCG(GLMHFKJLMDP);
		}
		else
		{
			AJOOHMMEMPF = GLMHFKJLMDP;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyShootBuyDialog, new PGBHGMCMELG
			{
				BJHIGAPDGBP = GLMHFKJLMDP,
				JPGEEKBDADE = ENPFCNDIMII.Gun
			});
		}
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = EKDBNFGOFHG;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FGNAEAMHKMI;
	}

	public HJNBEIAGBBP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (KeyValuePair<string, GFSpineUI> item in LBKNACBGNPI)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.gameObject);
		}
		LBKNACBGNPI.Clear();
		MODICEEOPPK();
	}

	private void OONPFEHKJFE()
	{
		PCBOGLHCIEF.NDHGHLJMJKB = DOFDIMPANLJ.Count;
		PCBOGLHCIEF.FFBODONHIOJ();
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void FGNAEAMHKMI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.EFKBALBLACF();
		Singleton<MessageSystemEx>.Instance.SendMessage(41605u, null);
	}

	private void JHFGNMKEANC(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			Singleton<OMJKCNPMLBH>.Instance.CMOAPHLBAJD(BMDIPEFJKEB.HALKIJFLACK, AEOGONDJLKH, Singleton<LLDABKLNGOM>.Instance.DBAOJAMOMGC);
			Singleton<LLDABKLNGOM>.Instance.PILFGDCHEAF(-1L);
			Singleton<FBMILMFLJFI>.Instance.EMCKNBHCAHB();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		DFPEHKNGGPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ImgArrow1");
		IKENEOJGBGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ImgArrow2");
		PCBOGLHCIEF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSGS_Gun");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		KDNGDCHEIHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineChr");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JCJMIEOKEAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hp");
		KMHNCLFGFCE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ShootSpeed");
		GHPKNKCOMNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MoveSpeed");
		KADOAFBFPNH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attack");
		HFIFOOHKIBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute");
		EGNGGOKFPNM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimRoot");
		CINMLHCJGPD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BgAvatar");
	}

	private void EEDCJMMEBBI()
	{
		MAILIGGMICF dataById = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(AEOGONDJLKH);
		OEMIGOBGELC(dataById);
		DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		JCJMIEOKEAI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		string dODKGCADFJN = "Assets/_UI/UIRes/Atlas/Icon/Avatar/Avatar_Half_" + dataById.FKDGELDHGHP + ".png";
		CINMLHCJGPD.sprite = APCFNMEIDEM.FMDKIMCMDMB(dODKGCADFJN);
		for (int i = 0; i < IBCNEMCPAEG.Count; i++)
		{
			IBCNEMCPAEG.get_Item(i).JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		for (int j = 0; j < dataById.FNLEFMLEHNK; j++)
		{
			if (j >= IBCNEMCPAEG.Count)
			{
				IBCNEMCPAEG.Add(UnityEngine.Object.Instantiate(JCJMIEOKEAI, JCJMIEOKEAI.parent).gameObject);
			}
			IBCNEMCPAEG.get_Item(j).JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		HFIFOOHKIBM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		for (int k = 0; k < JLMBHPNGBCN.Count; k++)
		{
			JLMBHPNGBCN.get_Item(k).JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		for (int l = 0; l < dataById.OBMPCABEPHF.Count; l++)
		{
			if (l >= JLMBHPNGBCN.Count)
			{
				JLMBHPNGBCN.Add(UnityEngine.Object.Instantiate(HFIFOOHKIBM, HFIFOOHKIBM.parent).gameObject);
			}
			LuaBindingNew component = JLMBHPNGBCN.get_Item(l).GetComponent<LuaBindingNew>();
			Text text = component.GMBACJEEACH<Text>("mText_Attribute");
			Image image = component.GMBACJEEACH<Image>("mImg_Color");
			ICEKBIKCAMH dataById2 = LKPKEOCIFAI.NKGAIFNBNEN.GetDataById(dataById.LCHEENAAGGA[l]);
			text.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
			image.color = BJELBPNBMGF.JPDCCPKBBJJ(dataById2.LFPLAOOIIHC);
			component.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		KMHNCLFGFCE.text = dataById.BHPOIKAKNJE.EFBNCCHMFCE;
		GHPKNKCOMNF.text = dataById.GNFKMFKDMGO.EFBNCCHMFCE;
		KADOAFBFPNH.text = dataById.MKDONAPKNPG.EFBNCCHMFCE;
	}

	private void JGPPPDCNMEA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IGFIOIKFKEO();
		OONPFEHKJFE();
		List<LoopGridViewItem> list = PCBOGLHCIEF.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			(list.get_Item(i).DMLAAAJAFLL as CCGKKGNHJKK).BEDBMODOIEI(MPGDNMFPONO: true);
		}
		int jFDBEBMJNEE = DOFDIMPANLJ.IndexOf(AJOOHMMEMPF);
		LNFDMFPNLHI(AJOOHMMEMPF, jFDBEBMJNEE, NICMJKNHLGO: true);
	}

	private void EKDBNFGOFHG(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<BMDIPEFJKEB>.Instance.HDMOJMJNJHN.TryGetValue(GLFPDCJGILN.GLODCKNEHJF.JKFAPOCBCEL.RankGun, out var _))
		{
			Singleton<BFCFEOIOHLE>.Instance.JFMDIINDDKD(1u, FLGNOCOJBGK.JDMJHNDKKEA.AGLOHJMFIBK.RankGun, null, (int KBNDPNOLPBP) =>
			{
				Singleton<BMDIPEFJKEB>.Instance.CINDMMCNCKP(Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI, AEOGONDJLKH, JHFGNMKEANC);
			});
		}
		else
		{
			Singleton<BMDIPEFJKEB>.Instance.CINDMMCNCKP(Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI, AEOGONDJLKH, JHFGNMKEANC);
		}
		Singleton<BNBBMLJDNKF>.Instance.DHMFNHAFLIH(Singleton<BNBBMLJDNKF>.Instance.DILCMLDDIIE, KLDJMLMACHB.IsoMiniGame);
	}

	[CompilerGenerated]
	private void LMLLDKILEAF(int KBNDPNOLPBP)
	{
		Singleton<BMDIPEFJKEB>.Instance.CINDMMCNCKP(Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI, AEOGONDJLKH, JHFGNMKEANC);
	}

	private void OEMIGOBGELC(MAILIGGMICF IOMJJOIODFH)
	{
		JGLNAKLIPJE CS_0024_003C_003E8__locals10 = new JGLNAKLIPJE();
		CS_0024_003C_003E8__locals10.playerData = IOMJJOIODFH;
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if (LBKNACBGNPI.TryGetValue(CS_0024_003C_003E8__locals10.playerData.ENLMGGLOEFO, out var value))
		{
			LPFMCAJHENM(value);
			return;
		}
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals10.playerData.ENLMGGLOEFO, (string s, UnityEngine.Object o, object arg3) =>
		{
			if (o != null)
			{
				GameObject gameObject = (GameObject)o;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if ((bool)component)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				}
				SkeletonGraphic component2 = gameObject.GetComponent<SkeletonGraphic>();
				if ((bool)component2)
				{
					component2.initialSkinName = (MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals10.playerData.HKABJEGPDIO) ? "default" : CS_0024_003C_003E8__locals10.playerData.HKABJEGPDIO);
					component2.Initialize(overwrite: true);
				}
				MHCKECCEIAH.CDGBJPIFIIN(gameObject, CS_0024_003C_003E8__locals10._003C_003E4__this.KDNGDCHEIHO.gameObject);
				CS_0024_003C_003E8__locals10._003C_003E4__this.LBKNACBGNPI.Add(CS_0024_003C_003E8__locals10.playerData.ENLMGGLOEFO, component);
				CS_0024_003C_003E8__locals10._003C_003E4__this.LPFMCAJHENM(component);
			}
		});
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as CCGKKGNHJKK).PKBKGFGNFBL(JFDBEBMJNEE, DOFDIMPANLJ.get_Item(JFDBEBMJNEE), LNFDMFPNLHI);
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41314u, JGPPPDCNMEA);
	}

	private unsafe void IGFIOIKFKEO()
	{
		DOFDIMPANLJ = ((IEnumerable<uint>)DPOJDKCOLCA.GBLNDGCCJJJ).OrderByDescending((Func<uint, bool>)((uint o) =>
		{
			if (6uL != 660157236uL)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ != /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0011: Stack underflow*/ = /*Error near IL_0011: Stack underflow*/;
			/*Error near IL_0011: Invalid branch target*/;
		})).ToList();
	}

	private void CKPMCCCGHCG(uint GLMHFKJLMDP)
	{
		AEOGONDJLKH = GLMHFKJLMDP;
		EEDCJMMEBBI();
	}

	private void GMEFNBIMCGK(LoopGridViewItem FJBGLHBOJJI)
	{
		CCGKKGNHJKK iMBDBDFDNLH = new CCGKKGNHJKK(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41314u, JGPPPDCNMEA);
	}
}
