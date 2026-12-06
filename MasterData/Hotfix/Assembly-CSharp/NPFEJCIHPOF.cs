using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPFEJCIHPOF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MJCFALACHIP
	{
		public NPFEJCIHPOF _003C_003E4__this;

		public AJOLHIHCOCD curBoxSectionData;

		public FPMEMJGMAJF _003C_003E9__1;

		public Action _003C_003E9__0;

		internal void HBPLGKEMJMO(int errorCode)
		{
			if (!errorCode.PDGJBGCPCDD())
			{
				_003C_003E4__this.DCCKHAMKBKM = false;
				return;
			}
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, _003C_003E4__this.CNINGLEFFBC);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			Singleton<MessageSystemEx>.Instance.SendMessage(1104u, null);
			_003C_003E4__this.DCCKHAMKBKM = false;
		}

		internal void NAIFAPLGAAM()
		{
			if (_003C_003E4__this.DCCKHAMKBKM)
			{
				return;
			}
			if (curBoxSectionData.NCJGGAEGIEC && !curBoxSectionData.EDLALKJILIH)
			{
				_003C_003E4__this.DCCKHAMKBKM = true;
				Singleton<KILGDGPEMBF>.Instance.IHAJKGHCJOL(curBoxSectionData.BJHIGAPDGBP, (int errorCode) =>
				{
					if (!errorCode.PDGJBGCPCDD())
					{
						_003C_003E4__this.DCCKHAMKBKM = false;
					}
					else
					{
						PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, _003C_003E4__this.CNINGLEFFBC);
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
						Singleton<MessageSystemEx>.Instance.SendMessage(1104u, null);
						_003C_003E4__this.DCCKHAMKBKM = false;
					}
				});
			}
			else
			{
				_003C_003E4__this.ABECAKIMLPI.MFHKLOCOCCF();
			}
		}

		public MJCFALACHIP()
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

	private bool JODGKOELNFA = true;

	private uint CJMKOOAOHJF;

	private uint NGAMFJNPIPD;

	private uint CCMKHOBFOCB;

	private uint AMMGGEOAPEG;

	private MapField<uint, AJOLHIHCOCD> GKLNMAIMPGE = new MapField<uint, AJOLHIHCOCD>();

	private Dictionary<uint, BOFFHPCFAFJ> CNJIBBNKKDE = new Dictionary<uint, BOFFHPCFAFJ>();

	private List<DDGLJAGIPOG> FIMKIHFODDB = new List<DDGLJAGIPOG>();

	private bool OJADHIIJMKE;

	private int MDHGDJMPLHL = -1;

	private MJHJCPICCOD ABECAKIMLPI;

	private bool DCCKHAMKBKM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild GLKEKILMFFN;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Image KNGEOLAIADA;

	private Animator KNLOEPNJDIK;

	private Text MDPHBEDHNFI;

	private Text ANMAALFOGFO;

	private Text DPEHCGAOFJL;

	private ScrollListChild BKILDOFOPMC;

	private RectTransform AMCEGDLMKLJ;

	private Text JNOIGDCEIOJ;

	private RectTransform GNOOOKHNMEK;

	private RectTransform IBJOCGEIPMH;

	private void DPJNKPGBBDO()
	{
		JMNKAHAFJKC(8f / 15f, BADIDMJGBGI);
	}

	private void JMIMJLGFKGJ()
	{
		ABECAKIMLPI.LIECKMJFODD(JMIBAFKJDJF: false);
		ABECAKIMLPI.OEHACFHOMIH(CEBFNMDHFAA: false);
		AJOLHIHCOCD aJOLHIHCOCD = GKLNMAIMPGE[AMMGGEOAPEG];
		if (aJOLHIHCOCD.NCJGGAEGIEC && !aJOLHIHCOCD.EDLALKJILIH)
		{
			ABECAKIMLPI.LIECKMJFODD(JMIBAFKJDJF: true);
		}
		if (aJOLHIHCOCD.NCJGGAEGIEC && aJOLHIHCOCD.EDLALKJILIH)
		{
			ABECAKIMLPI.OEHACFHOMIH(CEBFNMDHFAA: true);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KEIIAFBCGAK();
		foreach (KeyValuePair<uint, BOFFHPCFAFJ> item in CNJIBBNKKDE)
		{
			item.Value.MHEEICBDOEE();
		}
		CMKMNMPAKDE.NENPBJGEFNC();
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
		CMKMNMPAKDE.NBMOCKPCHGI();
		ABECAKIMLPI?.MHEEICBDOEE();
		CCMKHOBFOCB = 0u;
		AMMGGEOAPEG = 0u;
		CNJIBBNKKDE.Clear();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		DOCDHKPFMMG();
		CKNFHPAFFMM();
		JMIMJLGFKGJ();
		DKDJKNNKMPD();
		FGJMJLMDPGG();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CJMKOOAOHJF = Singleton<KILGDGPEMBF>.Instance.ABPFAHMNMME;
		NGAMFJNPIPD = Singleton<KILGDGPEMBF>.Instance.MNKDAIEENCI;
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		IKPFHNPIEPD();
		NKKKNGDEPOD();
		IFKNBAPOCIJ();
		IGCAFILHOKD(CCMKHOBFOCB);
		MJKGJFGOPAL();
		DOCDHKPFMMG();
		CKNFHPAFFMM();
		JMIMJLGFKGJ();
		DKDJKNNKMPD();
		EAIELJDFLDI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FAALMOIFKAC.GetComponent<GFGridLayoutGroup>().enabled = true;
	}

	protected override void ALOHINJCNFG()
	{
	}

	private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		ECJLLKGDLFI iMBDBDFDNLH = new ECJLLKGDLFI(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		KEIIAFBCGAK();
		HEIOIBOCHLK();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		FGJMJLMDPGG();
	}

	private void KEIIAFBCGAK()
	{
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void IKPFHNPIEPD()
	{
		if (NGAMFJNPIPD == 0)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(103403);
		}
		else
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(103402);
		}
		string text = "";
		text = ((!Singleton<KILGDGPEMBF>.Instance.MLOBILMLLLL()) ? Singleton<KILGDGPEMBF>.Instance.EMABPNIMCMC("Img_SimCombatTutorialEntrance_") : Singleton<KILGDGPEMBF>.Instance.MKDPGONENBK("Img_SimCombatTutorialEntrance_"));
		KNGEOLAIADA.sprite = APCFNMEIDEM.FLBLCJAKKCJ(text);
	}

	private void NKKKNGDEPOD()
	{
		GKLNMAIMPGE = Singleton<KILGDGPEMBF>.Instance.GMNPEGMNAKN();
		int num = 0;
		uint cCMKHOBFOCB = 0u;
		foreach (KeyValuePair<uint, AJOLHIHCOCD> item in GKLNMAIMPGE)
		{
			bool flag = Singleton<KILGDGPEMBF>.Instance.GOGKCJDDHJB(item.Key);
			if (CNJIBBNKKDE.ContainsKey(item.Key))
			{
				CNJIBBNKKDE.get_Item(item.Key).AGHHMENBCAK(flag);
				if (flag)
				{
					CNJIBBNKKDE.get_Item(item.Key).FMLOJIJGJJI();
				}
			}
			else
			{
				BOFFHPCFAFJ bOFFHPCFAFJ = new BOFFHPCFAFJ(GLKEKILMFFN.GHHMGPGKEBD());
				bOFFHPCFAFJ.PKBKGFGNFBL(item);
				bOFFHPCFAFJ.CNGBBOMHMPJ(JANJCJEIHJC);
				CNJIBBNKKDE.set_Item(item.Key, bOFFHPCFAFJ);
				bOFFHPCFAFJ.AGHHMENBCAK(flag);
			}
			if (item.Value.FNLGCMJABCJ && !item.Value.ANCLLGMIGPE && item.Value.FCCMPKJFACA())
			{
				CCMKHOBFOCB = ((item.Key == 1) ? 1u : (item.Key - 1));
				JODGKOELNFA = false;
			}
			if (item.Value.FNLGCMJABCJ && !item.Value.ANCLLGMIGPE && JODGKOELNFA)
			{
				JODGKOELNFA = false;
				CCMKHOBFOCB = item.Key;
			}
			if (item.Value.ANCLLGMIGPE)
			{
				num++;
				cCMKHOBFOCB = item.Key;
			}
		}
		if (num == GKLNMAIMPGE.Count && JODGKOELNFA)
		{
			CCMKHOBFOCB = cCMKHOBFOCB;
			JODGKOELNFA = false;
		}
	}

	private void CBGFKFKIBBE()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatTutorialRewardDialog, GKLNMAIMPGE);
	}

	private int PCGMEIJDCFE(DDGLJAGIPOG ACCGGGPIHAM, DDGLJAGIPOG FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.FNLGCMJABCJ && FMDHHEJLPML.FNLGCMJABCJ)
		{
			if (ACCGGGPIHAM.ANCLLGMIGPE && FMDHHEJLPML.ANCLLGMIGPE)
			{
				if (GKLNMAIMPGE.ContainsKey(CCMKHOBFOCB) && GKLNMAIMPGE[CCMKHOBFOCB] != null)
				{
					if (GKLNMAIMPGE[CCMKHOBFOCB].JKBFIAPPDKF.CFABEMEOOOI.Contains(ACCGGGPIHAM.BJHIGAPDGBP) && GKLNMAIMPGE[CCMKHOBFOCB].JKBFIAPPDKF.CFABEMEOOOI.Contains(FMDHHEJLPML.BJHIGAPDGBP))
					{
						if (ACCGGGPIHAM.BJHIGAPDGBP <= FMDHHEJLPML.BJHIGAPDGBP)
						{
							return -1;
						}
						return 1;
					}
					if (GKLNMAIMPGE[CCMKHOBFOCB].JKBFIAPPDKF.CFABEMEOOOI.Contains(ACCGGGPIHAM.BJHIGAPDGBP))
					{
						return -1;
					}
					if (GKLNMAIMPGE[CCMKHOBFOCB].JKBFIAPPDKF.CFABEMEOOOI.Contains(FMDHHEJLPML.BJHIGAPDGBP))
					{
						return 1;
					}
				}
			}
			else
			{
				if (ACCGGGPIHAM.ANCLLGMIGPE)
				{
					return 1;
				}
				if (FMDHHEJLPML.ANCLLGMIGPE)
				{
					return -1;
				}
			}
		}
		else
		{
			if (ACCGGGPIHAM.FNLGCMJABCJ)
			{
				return -1;
			}
			if (FMDHHEJLPML.FNLGCMJABCJ)
			{
				return 1;
			}
		}
		if (ACCGGGPIHAM.BJHIGAPDGBP <= FMDHHEJLPML.BJHIGAPDGBP)
		{
			return -1;
		}
		return 1;
	}

	private void APGJKEMDMFI(int JBLHFEEIOIH)
	{
	}

	private void IGCAFILHOKD(uint NFPANPHGCEB)
	{
		if (CCMKHOBFOCB != 0)
		{
			CNJIBBNKKDE.get_Item(CCMKHOBFOCB).LIFGEAPPCNK(NMBFAHLNFFF: true);
			CNJIBBNKKDE.get_Item(CCMKHOBFOCB).FMLOJIJGJJI();
		}
		if (NFPANPHGCEB == 0)
		{
			NFPANPHGCEB = 1u;
		}
		CCMKHOBFOCB = NFPANPHGCEB;
		CNJIBBNKKDE.get_Item(CCMKHOBFOCB).LIFGEAPPCNK(NMBFAHLNFFF: false);
		if (GKLNMAIMPGE[CCMKHOBFOCB].EMAFBBDHPEB())
		{
			GKLNMAIMPGE[CCMKHOBFOCB].NNECMCBLDMM();
		}
		CNJIBBNKKDE.get_Item(CCMKHOBFOCB).FMLOJIJGJJI();
	}

	private void IFKNBAPOCIJ()
	{
		if (OJADHIIJMKE)
		{
			FAEHAADGHNP dataById = LKPKEOCIFAI.JGEBGIIMNHD.GetDataById(MDHGDJMPLHL);
			if (MDHGDJMPLHL > 0 && dataById != null && Singleton<KILGDGPEMBF>.Instance.GOGKCJDDHJB((uint)MDHGDJMPLHL))
			{
				CCMKHOBFOCB = (uint)MDHGDJMPLHL;
			}
			OJADHIIJMKE = false;
		}
	}

	private void CKNFHPAFFMM()
	{
		MJCFALACHIP CS_0024_003C_003E8__locals17 = new MJCFALACHIP();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.curBoxSectionData = GKLNMAIMPGE[AMMGGEOAPEG];
		if (CS_0024_003C_003E8__locals17.curBoxSectionData.CFDDLCKAEEB < CS_0024_003C_003E8__locals17.curBoxSectionData.OBCPFFEOLPO)
		{
			ANMAALFOGFO.text = $"{CS_0024_003C_003E8__locals17.curBoxSectionData.CFDDLCKAEEB.ToString()}/{CS_0024_003C_003E8__locals17.curBoxSectionData.OBCPFFEOLPO}";
		}
		else
		{
			ANMAALFOGFO.text = $"<color=#F26C1C>{CS_0024_003C_003E8__locals17.curBoxSectionData.CFDDLCKAEEB.ToString()}</color>/{CS_0024_003C_003E8__locals17.curBoxSectionData.OBCPFFEOLPO}";
		}
		ABECAKIMLPI?.MHEEICBDOEE();
		EBPOFLJGDIC.BOMPAAMLPKN();
		ABECAKIMLPI = new MJHJCPICCOD(BKILDOFOPMC.transform, OCGOGGDCOFE: true);
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, ABECAKIMLPI.IGPGPFPFPKL(), GNOOOKHNMEK);
		EKPINDPCIKI dataById = LKPKEOCIFAI.KFHDFCEKFEA.GetDataById(AMMGGEOAPEG);
		if (dataById != null && dataById.JLMBMBFEDOJ != null && dataById.JLMBMBFEDOJ.Count > 0)
		{
			IBJOCGEIPMH.KJKHOEOBEPE(JLDANEKNAAH: true);
			using IEnumerator<KeyValuePair<uint, uint>> enumerator = dataById.JLMBMBFEDOJ.GetEnumerator();
			if (!enumerator.MoveNext())
			{
				return;
			}
			KeyValuePair<uint, uint> current = enumerator.Current;
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(current.Key);
			ABECAKIMLPI.AGBIEHDPONB(dataById2, (int)current.Value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
			{
				if (!CS_0024_003C_003E8__locals17._003C_003E4__this.DCCKHAMKBKM)
				{
					if (CS_0024_003C_003E8__locals17.curBoxSectionData.NCJGGAEGIEC && !CS_0024_003C_003E8__locals17.curBoxSectionData.EDLALKJILIH)
					{
						CS_0024_003C_003E8__locals17._003C_003E4__this.DCCKHAMKBKM = true;
						Singleton<KILGDGPEMBF>.Instance.IHAJKGHCJOL(CS_0024_003C_003E8__locals17.curBoxSectionData.BJHIGAPDGBP, (int errorCode) =>
						{
							if (!errorCode.PDGJBGCPCDD())
							{
								CS_0024_003C_003E8__locals17._003C_003E4__this.DCCKHAMKBKM = false;
							}
							else
							{
								PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, CS_0024_003C_003E8__locals17._003C_003E4__this.CNINGLEFFBC);
								Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
								Singleton<MessageSystemEx>.Instance.SendMessage(1104u, null);
								CS_0024_003C_003E8__locals17._003C_003E4__this.DCCKHAMKBKM = false;
							}
						});
					}
					else
					{
						CS_0024_003C_003E8__locals17._003C_003E4__this.ABECAKIMLPI.MFHKLOCOCCF();
					}
				}
			}, LOJFBLFMMMJ: true, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			ABECAKIMLPI.FPNPPHIPMGF(JMIBAFKJDJF: true);
			return;
		}
		IBJOCGEIPMH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void DKDJKNNKMPD()
	{
		ANMAALFOGFO.KJKHOEOBEPE(JLDANEKNAAH: true);
		AJOLHIHCOCD aJOLHIHCOCD = GKLNMAIMPGE[AMMGGEOAPEG];
		if (aJOLHIHCOCD.NCJGGAEGIEC && aJOLHIHCOCD.EDLALKJILIH)
		{
			DPEHCGAOFJL.text = HOMJKCMHFCE.OEFJKLGKDEC(103413);
		}
		else if (aJOLHIHCOCD.NCJGGAEGIEC && !aJOLHIHCOCD.EDLALKJILIH)
		{
			DPEHCGAOFJL.text = HOMJKCMHFCE.OEFJKLGKDEC(103410);
		}
		else
		{
			DPEHCGAOFJL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103409));
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		GLKEKILMFFN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTop");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ANMAALFOGFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BoxNum");
		DPEHCGAOFJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BoxText");
		BKILDOFOPMC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BoxGrpItem");
		AMCEGDLMKLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LockText");
		JNOIGDCEIOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockText");
		GNOOOKHNMEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS");
		IBJOCGEIPMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bottom");
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
	}

	private void DOCDHKPFMMG()
	{
		GKLNMAIMPGE = Singleton<KILGDGPEMBF>.Instance.GMNPEGMNAKN();
		if (!GKLNMAIMPGE.ContainsKey(CCMKHOBFOCB))
		{
			LoggerHelper.Error($"allSectionDatasDict does not Contain Key {CCMKHOBFOCB}");
		}
		else
		{
			AMMGGEOAPEG = CCMKHOBFOCB;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		foreach (KeyValuePair<uint, BOFFHPCFAFJ> item in CNJIBBNKKDE)
		{
			item.Value.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	[CompilerGenerated]
	private void LCKLPBMAIJE(object BPNAMLNEDMJ)
	{
		KNLOEPNJDIK.SetTrigger("LvUp");
		DPJNKPGBBDO();
	}

	private void BADIDMJGBGI(object BPHHALPPCME)
	{
		string fMEGPAFPPMG = Singleton<KILGDGPEMBF>.Instance.EMABPNIMCMC("Img_SimCombatTutorialEntrance_");
		KNGEOLAIADA.sprite = APCFNMEIDEM.FLBLCJAKKCJ(fMEGPAFPPMG);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MJKGJFGOPAL()
	{
		AMCEGDLMKLJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!GKLNMAIMPGE[CCMKHOBFOCB].FNLGCMJABCJ)
		{
			AMCEGDLMKLJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (CCMKHOBFOCB == 5)
			{
				JNOIGDCEIOJ.text = LKPKEOCIFAI.JGEBGIIMNHD.GetDataById(CCMKHOBFOCB).HCHBJPNFOKN.EFBNCCHMFCE;
			}
			else
			{
				JNOIGDCEIOJ.text = HOMJKCMHFCE.OEFJKLGKDEC(103416);
			}
		}
		FIMKIHFODDB = Singleton<KILGDGPEMBF>.Instance.DIFIJAHBGON(CCMKHOBFOCB);
		FIMKIHFODDB.Sort(PCGMEIJDCFE);
		CMKMNMPAKDE.NDHGHLJMJKB = FIMKIHFODDB.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void FGJMJLMDPGG()
	{
		if (Singleton<KILGDGPEMBF>.Instance.MLOBILMLLLL())
		{
			Singleton<KILGDGPEMBF>.Instance.PAEKNCFDEKI = true;
			PDOCNHDPILG.LKIEPGNONHF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103417), NGAMFJNPIPD));
			JMNKAHAFJKC(2f, (object BPNAMLNEDMJ) =>
			{
				KNLOEPNJDIK.SetTrigger("LvUp");
				DPJNKPGBBDO();
			});
		}
	}

	public NPFEJCIHPOF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null && BLBAOLKJKLI.CEGOMBCLFEM is int[] array && array.Length != 0)
		{
			OJADHIIJMKE = true;
			MDHGDJMPLHL = array[0];
		}
	}

	private void CNINGLEFFBC()
	{
		if (CNJIBBNKKDE.ContainsKey(CCMKHOBFOCB))
		{
			CNJIBBNKKDE.get_Item(CCMKHOBFOCB).FMLOJIJGJJI();
		}
		CKNFHPAFFMM();
		JMIMJLGFKGJ();
		DKDJKNNKMPD();
	}

	private void FFIHABJCMFF()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		ECJLLKGDLFI eCJLLKGDLFI = (ECJLLKGDLFI)OIAPNLFMIFI.DMLAAAJAFLL;
		if (JFDBEBMJNEE < FIMKIHFODDB.Count)
		{
			DDGLJAGIPOG bMHPOCMOHPH = FIMKIHFODDB.get_Item(JFDBEBMJNEE);
			eCJLLKGDLFI.PKBKGFGNFBL(JFDBEBMJNEE + 1, bMHPOCMOHPH, GKLNMAIMPGE[CCMKHOBFOCB]);
			eCJLLKGDLFI.CNGBBOMHMPJ(APGJKEMDMFI);
			LuaBindingNew component = eCJLLKGDLFI.IIOABMACGMK.GetComponent<LuaBindingNew>();
			component.BOMPAAMLPKN();
			if (!eCJLLKGDLFI.MDGMOALONOI)
			{
				component.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, component.JOKJKBCBJAG("mBtn_Root").transform, null, PPMBNIEFEDN.Common_Submit);
			}
		}
	}

	private void JANJCJEIHJC(uint NFPANPHGCEB)
	{
		IGCAFILHOKD(NFPANPHGCEB);
		MJKGJFGOPAL();
		DOCDHKPFMMG();
		CKNFHPAFFMM();
		JMIMJLGFKGJ();
		DKDJKNNKMPD();
	}
}
