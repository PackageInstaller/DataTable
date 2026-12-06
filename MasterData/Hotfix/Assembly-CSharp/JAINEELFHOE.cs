using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JAINEELFHOE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LEFPLIPJNJL
	{
		public int JONOLPJOCKG;

		public uint KFFADGEBFCD;

		public ALFOOBAFOFO PHKHLAHNGKB;

		public LEFPLIPJNJL()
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

	[CompilerGenerated]
	private sealed class MLJBPDPIOEN
	{
		public JAINEELFHOE _003C_003E4__this;

		public Canvas canvas;

		internal void OBJIINNDDKM()
		{
			_003C_003E4__this.DEHEFBAMMLN.BNJCHEDMEAE(canvas.sortingOrder + 10);
		}

		internal void GIALHEODBEP()
		{
			_003C_003E4__this.LLLBJDNOHNE--;
			if (_003C_003E4__this.LLLBJDNOHNE == 0)
			{
				_003C_003E4__this.LLLBJDNOHNE = 6u;
			}
			_003C_003E4__this.ONGAKDPNHLO = Mathf.Min(_003C_003E4__this.ONGAKDPNHLO, 1);
			_003C_003E4__this.KNLOEPNJDIK.SetTrigger("switchleft");
			_003C_003E4__this.KDAKOHMOOAC();
		}

		internal void KOHEGLBKOPG(GameObject o)
		{
			_003C_003E4__this.NNHIIEKMBGE();
		}

		internal void CGAPBANLOCM(GameObject o)
		{
			_003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut1");
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}

		internal void ILPKKEBKIKG(GameObject o)
		{
			Singleton<CDKEAIBCBLG>.Instance.LPGGAHBACIJ(_003C_003E4__this.BDHOBJKENEE, !_003C_003E4__this.KJIBGGBINAP.GMAAODLDPNI);
		}

		internal void LOLAHEANDMD(GameObject o)
		{
			_003C_003E4__this.KNLOEPNJDIK.SetBool("AttributeInfo", !_003C_003E4__this.KNLOEPNJDIK.GetBool("AttributeInfo"));
		}

		public MLJBPDPIOEN()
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

		internal void AEMJOHFNDKI()
		{
			_003C_003E4__this.LLLBJDNOHNE++;
			if (_003C_003E4__this.LLLBJDNOHNE > 6)
			{
				_003C_003E4__this.LLLBJDNOHNE = 1u;
			}
			_003C_003E4__this.ONGAKDPNHLO = Mathf.Min(_003C_003E4__this.ONGAKDPNHLO, 1);
			_003C_003E4__this.KNLOEPNJDIK.SetTrigger("switchright");
			_003C_003E4__this.KDAKOHMOOAC();
		}

		internal void LCKOOIGPJKJ(GameObject o)
		{
			_003C_003E4__this.DINBPMKBBOM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	[CompilerGenerated]
	private sealed class IJCJKPGDLEH
	{
		public JAINEELFHOE _003C_003E4__this;

		public int index;

		public MJHJCPICCOD item;

		public IJCJKPGDLEH()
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

		internal void BICOMKGPMGH(MJHJCPICCOD o)
		{
			_003C_003E4__this.BDHOBJKENEE = _003C_003E4__this.NGKJMNMPFFP.get_Item(index).BJHIGAPDGBP;
			_003C_003E4__this.FFIPGEIMAPI();
			_003C_003E4__this.CMKMNMPAKDE.OOBMAFNFHCM();
			item.OLFBJKKJLAN(KGLHBNLBMMA: false);
			PGCDLFJOLEL.JPCNGMNFEIE(Singleton<CDKEAIBCBLG>.Instance.IADNFDFDJCH(_003C_003E4__this.NGKJMNMPFFP.get_Item(index).BJHIGAPDGBP));
		}
	}

	private int LALPKBAFPDG;

	private uint LLLBJDNOHNE;

	public int ONGAKDPNHLO;

	private uint BDHOBJKENEE;

	private ALFOOBAFOFO IHFBBBMDDBL;

	private List<OKHKBNDOHJL> MNCMDHJGOBN = new List<OKHKBNDOHJL>();

	private List<EEKJMMPFOHH> DKFKHKFJJPM = new List<EEKJMMPFOHH>();

	public List<DEIMPHBOEJP> AKNHAEAPKHG = new List<DEIMPHBOEJP>();

	public List<IBMHMAJNPLL> AMONFMCPLNL = new List<IBMHMAJNPLL>();

	private List<CCACJCMPLPE> NGKJMNMPFFP = new List<CCACJCMPLPE>();

	public List<IBMHMAJNPLL> DAOAFIDNKMB = new List<IBMHMAJNPLL>();

	private List<AENPBELBPBK> GIODACECIEF = new List<AENPBELBPBK>();

	private ComScreenItemV2 DEHEFBAMMLN;

	private ALFOOBAFOFO DLLEBAHNOFO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private GFButton AKBAHJAGKDM;

	private Button KBEPECPNDLG;

	private RectTransform HKJFIPOLLBL;

	private Image GCLAMIDCKEG;

	private Text KOIAOPNFDFB;

	private Text EHJJHDDOCPM;

	private ScrollListChild PIJJIBDHMPP;

	private ScrollListChild BBGJPEIHAMM;

	private GFButton CLGCPGOHAND;

	private ScrollListChild LHHMDCKJGPJ;

	private Animator KNLOEPNJDIK;

	private RectTransform PFBABGBJCEC;

	private RectTransform CJFGBEHPGAK;

	private GFButton DINBPMKBBOM;

	private ScrollListChild GBGPPNLJHLN;

	private SuperGridScrollerController CMKMNMPAKDE;

	private ScrollListChild EIOLKJPFNDD;

	private Button LDHNHIOGDGO;

	private RectTransform BBNNHGOGLEP;

	private Text KOLGCLAAODI;

	private ScrollListChild NLKCLDPBKJO;

	private RectTransform ABDALNLHEPI;

	private RectTransform NALPCHKFCIJ;

	private Animator COJOJODEGJL;

	private GFButton HOBOFMAOBED;

	private Text LDDOEMDONGI;

	private CCACJCMPLPE KJIBGGBINAP => Singleton<CDKEAIBCBLG>.Instance.BGHEIDDKDMP(BDHOBJKENEE);

	private ALFOOBAFOFO NKKDPJEPIKJ
	{
		get
		{
			if (PPDKKLPAAIC)
			{
				return DLLEBAHNOFO;
			}
			return Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI(LALPKBAFPDG);
		}
	}

	public bool PPDKKLPAAIC => DLLEBAHNOFO != null;

	protected override void FAGHHFMMNLH()
	{
		MLJBPDPIOEN CS_0024_003C_003E8__locals28 = new MLJBPDPIOEN();
		CS_0024_003C_003E8__locals28._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		Singleton<MessageSystemEx>.Instance.AddListener(29103u, BFHCPLDPELO);
		Singleton<MessageSystemEx>.Instance.AddListener(29104u, EKLOGIAJCNB);
		Singleton<MessageSystemEx>.Instance.AddListener(29106u, DDJOIOABAOK);
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals28._003C_003E4__this.KNLOEPNJDIK.SetBool("AttributeInfo", !CS_0024_003C_003E8__locals28._003C_003E4__this.KNLOEPNJDIK.GetBool("AttributeInfo"));
		};
		MHCKECCEIAH.DCCGIKDBLPO(KBEPECPNDLG).onClick = DPNLMHHGFCC;
		MHCKECCEIAH.DCCGIKDBLPO(AKBAHJAGKDM).onClick = LHMLJGFBNEI;
		MHCKECCEIAH.DCCGIKDBLPO(DINBPMKBBOM).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals28._003C_003E4__this.DINBPMKBBOM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		};
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals28._003C_003E4__this.NNHIIEKMBGE();
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals28._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut1");
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		};
		MKFMPMFFOLA.KJKHOEOBEPE(!PPDKKLPAAIC);
		MHCKECCEIAH.DCCGIKDBLPO(LDHNHIOGDGO).onClick = EMKLKCJIMHJ;
		MHCKECCEIAH.DCCGIKDBLPO(HOBOFMAOBED).onClick = (GameObject o) =>
		{
			Singleton<CDKEAIBCBLG>.Instance.LPGGAHBACIJ(CS_0024_003C_003E8__locals28._003C_003E4__this.BDHOBJKENEE, !CS_0024_003C_003E8__locals28._003C_003E4__this.KJIBGGBINAP.GMAAODLDPNI);
		};
		NALPCHKFCIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		NKGGOFPEMDB nKGGOFPEMDB = new NKGGOFPEMDB(PFBABGBJCEC, CJFGBEHPGAK);
		nKGGOFPEMDB.FEJIFPHPEGM(() =>
		{
			CS_0024_003C_003E8__locals28._003C_003E4__this.LLLBJDNOHNE = CS_0024_003C_003E8__locals28._003C_003E4__this.LLLBJDNOHNE - 1;
			if (CS_0024_003C_003E8__locals28._003C_003E4__this.LLLBJDNOHNE == 0)
			{
				CS_0024_003C_003E8__locals28._003C_003E4__this.LLLBJDNOHNE = 6u;
			}
			CS_0024_003C_003E8__locals28._003C_003E4__this.ONGAKDPNHLO = Mathf.Min(CS_0024_003C_003E8__locals28._003C_003E4__this.ONGAKDPNHLO, 1);
			CS_0024_003C_003E8__locals28._003C_003E4__this.KNLOEPNJDIK.SetTrigger("switchleft");
			CS_0024_003C_003E8__locals28._003C_003E4__this.KDAKOHMOOAC();
		});
		nKGGOFPEMDB.COLOPNEGPOD(() =>
		{
			CS_0024_003C_003E8__locals28._003C_003E4__this.LLLBJDNOHNE = CS_0024_003C_003E8__locals28._003C_003E4__this.LLLBJDNOHNE + 1;
			if (CS_0024_003C_003E8__locals28._003C_003E4__this.LLLBJDNOHNE > 6)
			{
				CS_0024_003C_003E8__locals28._003C_003E4__this.LLLBJDNOHNE = 1u;
			}
			CS_0024_003C_003E8__locals28._003C_003E4__this.ONGAKDPNHLO = Mathf.Min(CS_0024_003C_003E8__locals28._003C_003E4__this.ONGAKDPNHLO, 1);
			CS_0024_003C_003E8__locals28._003C_003E4__this.KNLOEPNJDIK.SetTrigger("switchright");
			CS_0024_003C_003E8__locals28._003C_003E4__this.KDAKOHMOOAC();
		});
		AKHHCLHOEAE();
		for (int num = 1; num <= 7; num++)
		{
			MNCMDHJGOBN.Add(new OKHKBNDOHJL(HKJFIPOLLBL.Find($"Chip_{num}").GetComponent<ScrollListChild>().GHHMGPGKEBD(), this));
		}
		for (int num2 = 1; num2 <= 3; num2++)
		{
			DKFKHKFJJPM.Add(new EEKJMMPFOHH(LHHMDCKJGPJ.GHHMGPGKEBD(), this));
		}
		for (uint num3 = 1u; num3 <= 6; num3++)
		{
			uint num4 = num3;
			AKNHAEAPKHG.Add(new DEIMPHBOEJP(PIJJIBDHMPP.GHHMGPGKEBD()));
			AKNHAEAPKHG.get_Item((int)(num4 - 1)).FFGCGIOHHCH(num4);
			AMONFMCPLNL.Add(new IBMHMAJNPLL(BBGJPEIHAMM.GHHMGPGKEBD()));
			AMONFMCPLNL.get_Item((int)(num4 - 1)).FFGCGIOHHCH(num4, num3 % 2 == 1);
			DAOAFIDNKMB.Add(new IBMHMAJNPLL(NLKCLDPBKJO.GHHMGPGKEBD()));
		}
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.NNKAJCALAMA(EIOLKJPFNDD.gameObject, NGKJMNMPFFP, KDMCPMIPHJK);
		CS_0024_003C_003E8__locals28.canvas = EANLGNOHIBE.GetComponent<Canvas>();
		if ((bool)CS_0024_003C_003E8__locals28.canvas)
		{
			DEHEFBAMMLN.KDGHHGAAEKE(HFAKLOGEFPC);
			DEHEFBAMMLN.MJDAJBNFPFI(() =>
			{
				CS_0024_003C_003E8__locals28._003C_003E4__this.DEHEFBAMMLN.BNJCHEDMEAE(CS_0024_003C_003E8__locals28.canvas.sortingOrder + 10);
			});
		}
		DEHEFBAMMLN.IsDown = false;
		DEHEFBAMMLN.JGOOHIABBHB(1);
		DEHEFBAMMLN.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		DEHEFBAMMLN.SortId = 250048;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		KDAKOHMOOAC();
	}

	private void FFIPGEIMAPI()
	{
		AKHHCLHOEAE();
		if (ONGAKDPNHLO != 0)
		{
			for (int i = 0; i < 7; i++)
			{
				if (IHFBBBMDDBL.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ[i] == BDHOBJKENEE)
				{
					IHFBBBMDDBL.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ[i] = IHFBBBMDDBL.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ[ONGAKDPNHLO - 1];
				}
			}
			IHFBBBMDDBL.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ[ONGAKDPNHLO - 1] = BDHOBJKENEE;
		}
		LFAMKCIBPJF dataById = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(LLLBJDNOHNE);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.CEOIKOACMKE(LLLBJDNOHNE);
		KOIAOPNFDFB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(821032), dataById.LOFOELMBDBM.EFBNCCHMFCE);
		LDDOEMDONGI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(821032), dataById.LOFOELMBDBM.EFBNCCHMFCE);
		EHJJHDDOCPM.text = (Singleton<CHBCOICEBKF>.Instance.KLLHPLHJGPG() - NKKDPJEPIKJ.AHJJPLPHEJN()).ToString();
		List<uint> list = CHBCOICEBKF.JOHNBBIBBNC(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK);
		for (int j = 1; j <= 6; j++)
		{
			uint aPHANDKEJDG = NKKDPJEPIKJ.JMJGDAGECHD((uint)j);
			uint pFOFDJHFBLE = IHFBBBMDDBL.JMJGDAGECHD((uint)j);
			AKNHAEAPKHG.get_Item(j - 1).HEFNMPNECFI((int)aPHANDKEJDG, (int)pFOFDJHFBLE);
			AMONFMCPLNL.get_Item(j - 1).HEFNMPNECFI((int)aPHANDKEJDG, (int)list.get_Item(j - 1), (int)pFOFDJHFBLE);
		}
		for (int k = 1; k <= 3; k++)
		{
			DKFKHKFJJPM.get_Item(k - 1).PKBKGFGNFBL(NKKDPJEPIKJ, IHFBBBMDDBL, k);
		}
		for (int l = 1; l <= 7; l++)
		{
			MNCMDHJGOBN.get_Item(l - 1).PKBKGFGNFBL(NKKDPJEPIKJ, LLLBJDNOHNE, l);
		}
		BBNNHGOGLEP.KJKHOEOBEPE(BDHOBJKENEE != 0);
		if (BDHOBJKENEE != 0)
		{
			CCACJCMPLPE cCACJCMPLPE = Singleton<CDKEAIBCBLG>.Instance.BGHEIDDKDMP(BDHOBJKENEE);
			COJOJODEGJL.SetBool("Bool", cCACJCMPLPE.GMAAODLDPNI);
			KJJCMBGPOAE kJJCMBGPOAE = cCACJCMPLPE.INPCDELNIBI();
			KOLGCLAAODI.text = JPKBLHJDOAI.MEKONCAOKFG(kJJCMBGPOAE.LOFOELMBDBM);
			uint num = kJJCMBGPOAE.JHAOFFICMBK;
			foreach (IBMHMAJNPLL item in DAOAFIDNKMB)
			{
				item.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			DAOAFIDNKMB.get_Item(0).AGHHMENBCAK(IDJOLHPECMD: true);
			DAOAFIDNKMB.get_Item(0).FFGCGIOHHCH(num, LEIGNNAGDJL: true);
			DAOAFIDNKMB.get_Item(0).HEFNMPNECFI((int)cCACJCMPLPE.GGHLAMLOCNK[(int)(num - 1)]);
			int num2 = 1;
			for (int m = 1; m <= 6; m++)
			{
				if (m != num)
				{
					uint num3 = cCACJCMPLPE.GGHLAMLOCNK[m - 1];
					if (num3 != 0)
					{
						DAOAFIDNKMB.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: true);
						DAOAFIDNKMB.get_Item(num2).FFGCGIOHHCH((uint)m, LEIGNNAGDJL: true);
						DAOAFIDNKMB.get_Item(num2).HEFNMPNECFI((int)num3);
						num2++;
					}
				}
			}
		}
		Text text = LDHNHIOGDGO.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name");
		if (ONGAKDPNHLO == 0 || BDHOBJKENEE == 0)
		{
			LDHNHIOGDGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			LDHNHIOGDGO.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (NKKDPJEPIKJ.JBGAFOOPCJB(LLLBJDNOHNE, (uint)ONGAKDPNHLO) == 0)
			{
				text.text = HOMJKCMHFCE.OEFJKLGKDEC(821012);
			}
			else if (NKKDPJEPIKJ.JBGAFOOPCJB(LLLBJDNOHNE, (uint)ONGAKDPNHLO) == BDHOBJKENEE)
			{
				text.text = HOMJKCMHFCE.OEFJKLGKDEC(821013);
			}
			else
			{
				text.text = HOMJKCMHFCE.OEFJKLGKDEC(821011);
			}
		}
		bool jLDANEKNAAH = false;
		foreach (uint item2 in NKKDPJEPIKJ.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ)
		{
			if (item2 != 0)
			{
				jLDANEKNAAH = true;
			}
		}
		AKBAHJAGKDM.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		IJCJKPGDLEH CS_0024_003C_003E8__locals25 = new IJCJKPGDLEH();
		CS_0024_003C_003E8__locals25._003C_003E4__this = this;
		CS_0024_003C_003E8__locals25.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals25.item = BPNAMLNEDMJ.DMLAAAJAFLL as MJHJCPICCOD;
		CS_0024_003C_003E8__locals25.item.HIEGOIPGMAI(NGKJMNMPFFP.get_Item(CS_0024_003C_003E8__locals25.index));
		CS_0024_003C_003E8__locals25.item.PPCLPDHBEPJ((MJHJCPICCOD o) =>
		{
			CS_0024_003C_003E8__locals25._003C_003E4__this.BDHOBJKENEE = CS_0024_003C_003E8__locals25._003C_003E4__this.NGKJMNMPFFP.get_Item(CS_0024_003C_003E8__locals25.index).BJHIGAPDGBP;
			CS_0024_003C_003E8__locals25._003C_003E4__this.FFIPGEIMAPI();
			CS_0024_003C_003E8__locals25._003C_003E4__this.CMKMNMPAKDE.OOBMAFNFHCM();
			CS_0024_003C_003E8__locals25.item.OLFBJKKJLAN(KGLHBNLBMMA: false);
			PGCDLFJOLEL.JPCNGMNFEIE(Singleton<CDKEAIBCBLG>.Instance.IADNFDFDJCH(CS_0024_003C_003E8__locals25._003C_003E4__this.NGKJMNMPFFP.get_Item(CS_0024_003C_003E8__locals25.index).BJHIGAPDGBP));
		});
		CS_0024_003C_003E8__locals25.item.KAEKFEPMOGF(BDHOBJKENEE == NGKJMNMPFFP.get_Item(CS_0024_003C_003E8__locals25.index).BJHIGAPDGBP);
		for (uint num = 1u; num <= 7; num++)
		{
			uint num2 = NKKDPJEPIKJ.JBGAFOOPCJB(LLLBJDNOHNE, num);
			if (NGKJMNMPFFP.get_Item(CS_0024_003C_003E8__locals25.index).BJHIGAPDGBP == num2)
			{
				CS_0024_003C_003E8__locals25.item.JLCAAJINKGH(JMIBAFKJDJF: true, num);
				CS_0024_003C_003E8__locals25.item.NKKEJDKGIKJ(ONGAKDPNHLO == num);
				CS_0024_003C_003E8__locals25.item.OJGJCLENOBA(ONGAKDPNHLO == num);
				return;
			}
		}
		CS_0024_003C_003E8__locals25.item.JLCAAJINKGH(JMIBAFKJDJF: false);
		CS_0024_003C_003E8__locals25.item.NKKEJDKGIKJ(JJBLGHEKMCD: false);
		CS_0024_003C_003E8__locals25.item.OJGJCLENOBA(PJEDNEAJODB: false);
		CS_0024_003C_003E8__locals25.item.OLFBJKKJLAN(PGCDLFJOLEL.OOCOIBFDPPE(Singleton<CDKEAIBCBLG>.Instance.IADNFDFDJCH(NGKJMNMPFFP.get_Item(CS_0024_003C_003E8__locals25.index).BJHIGAPDGBP)) == 1);
	}

	private void LHMLJGFBNEI(GameObject PJIBLJBPEAO)
	{
		if (NKKDPJEPIKJ.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ[0] == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(823040));
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(821031), null, (object GLMFLEDLPEK) =>
		{
			List<uint> values = new List<uint> { 0u, 0u, 0u, 0u, 0u, 0u, 0u };
			if (PPDKKLPAAIC)
			{
				NKKDPJEPIKJ.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ.Clear();
				NKKDPJEPIKJ.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ.AddRange(values);
				KDAKOHMOOAC();
			}
			else
			{
				ALFOOBAFOFO aLFOOBAFOFO = NKKDPJEPIKJ.Clone();
				aLFOOBAFOFO.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ.Clear();
				aLFOOBAFOFO.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ.AddRange(values);
				Singleton<CHBCOICEBKF>.Instance.EDJIKOADBEB(LALPKBAFPDG, aLFOOBAFOFO, new List<uint> { LLLBJDNOHNE });
			}
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823060));
		}, null, HFAKLOGEFPC);
	}

	private void BFHCPLDPELO()
	{
		KDAKOHMOOAC();
	}

	private void BFHCPLDPELO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xED*/;
	}

	private void AKHHCLHOEAE()
	{
		IHFBBBMDDBL = NKKDPJEPIKJ.Clone();
	}

	[CompilerGenerated]
	private void CBOEPGOAIAN(object GLMFLEDLPEK)
	{
		List<uint> values = new List<uint> { 0u, 0u, 0u, 0u, 0u, 0u, 0u };
		if (PPDKKLPAAIC)
		{
			NKKDPJEPIKJ.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ.Clear();
			NKKDPJEPIKJ.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ.AddRange(values);
			KDAKOHMOOAC();
		}
		else
		{
			ALFOOBAFOFO aLFOOBAFOFO = NKKDPJEPIKJ.Clone();
			aLFOOBAFOFO.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ.Clear();
			aLFOOBAFOFO.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ.AddRange(values);
			Singleton<CHBCOICEBKF>.Instance.EDJIKOADBEB(LALPKBAFPDG, aLFOOBAFOFO, new List<uint> { LLLBJDNOHNE });
		}
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823060));
	}

	public void GLPKAKBKHJM(int CBJNDIILHBB)
	{
		IHLEIOAGHII iHLEIOAGHII = BLGIFLGBOHI.ENJBMFEMLAJ(LLLBJDNOHNE, (uint)CBJNDIILHBB);
		if (iHLEIOAGHII.DOOMPPCCIDO > Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(821035), iHLEIOAGHII.DOOMPPCCIDO));
			return;
		}
		if (NKKDPJEPIKJ.AHMADCAGALK(LLLBJDNOHNE) < iHLEIOAGHII.HOGLEHGEDLB)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(821036));
			return;
		}
		ONGAKDPNHLO = CBJNDIILHBB;
		KDAKOHMOOAC();
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	protected override void FALCDMCOLAO()
	{
		DEHEFBAMMLN.MHEEICBDOEE();
		Singleton<MessageSystemEx>.Instance.RemoveListener(29103u, BFHCPLDPELO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29104u, EKLOGIAJCNB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29106u, DDJOIOABAOK);
		base.FALCDMCOLAO();
		Singleton<CDKEAIBCBLG>.Instance.IDFCOJLKFON();
	}

	private void HOEONJGOGON()
	{
		KNLOEPNJDIK.SetBool("Tab", ONGAKDPNHLO != 0);
		NALPCHKFCIJ.KJKHOEOBEPE(ONGAKDPNHLO != 0);
		if (ONGAKDPNHLO != 0)
		{
			NGKJMNMPFFP = DEHEFBAMMLN.FNOOFEDENDP() as List<CCACJCMPLPE>;
			BDHOBJKENEE = NKKDPJEPIKJ.JBGAFOOPCJB(LLLBJDNOHNE, (uint)ONGAKDPNHLO);
			if (KJIBGGBINAP != null && NGKJMNMPFFP.Contains(KJIBGGBINAP))
			{
				NGKJMNMPFFP.Remove(KJIBGGBINAP);
				NGKJMNMPFFP.Insert(0, KJIBGGBINAP);
			}
			if (BDHOBJKENEE == 0 && NGKJMNMPFFP.Count > 0)
			{
				BDHOBJKENEE = NGKJMNMPFFP.get_Item(0).BJHIGAPDGBP;
			}
			CMKMNMPAKDE.NDHGHLJMJKB = NGKJMNMPFFP.Count;
			CMKMNMPAKDE.FFBODONHIOJ();
			ABDALNLHEPI.KJKHOEOBEPE(NGKJMNMPFFP.Count == 0);
		}
		FFIPGEIMAPI();
	}

	private void DDJOIOABAOK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CMKMNMPAKDE.OOBMAFNFHCM();
		FFIPGEIMAPI();
	}

	private void NNHIIEKMBGE()
	{
		if (ONGAKDPNHLO != 0)
		{
			ONGAKDPNHLO = 0;
			HOEONJGOGON();
		}
		else
		{
			KNLOEPNJDIK.SetTrigger("FadeOut0");
			OBBAHOMKLNP();
		}
	}

	private void KDMCPMIPHJK()
	{
		HOEONJGOGON();
	}

	private void IOIGFCBIEEN()
	{
		IHLEIOAGHII iHLEIOAGHII = BLGIFLGBOHI.ENJBMFEMLAJ(LLLBJDNOHNE, (uint)ONGAKDPNHLO);
		if (iHLEIOAGHII != null)
		{
			List<CCACJCMPLPE> jPFCMHEDDEJ = Singleton<CDKEAIBCBLG>.Instance.LLALBKHGJFJ(LLLBJDNOHNE, iHLEIOAGHII.HOGLEHGEDLB);
			DEHEFBAMMLN.ELJBEGGFCNM(jPFCMHEDDEJ);
		}
		else
		{
			DEHEFBAMMLN.ELJBEGGFCNM(new List<CCACJCMPLPE>());
		}
		DEHEFBAMMLN.LGCNDICBEGJ();
		DEHEFBAMMLN.HJGEEPHJFBJ();
	}

	public void EEPGGDIDDBO(int KJGNPGCFDHO)
	{
		DINBPMKBBOM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		BGEEAGJOFJG bGEEAGJOFJG = NKKDPJEPIKJ.HBDKGMAGHGP(KJGNPGCFDHO);
		List<uint> list = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(bGEEAGJOFJG.JNPDINAFDHC).BJHIGAPDGBP.ToList();
		list.RemoveAt(0);
		foreach (AENPBELBPBK item in GIODACECIEF)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = GIODACECIEF.Count; i < list.Count; i++)
		{
			GIODACECIEF.Add(new AENPBELBPBK(GBGPPNLJHLN.GHHMGPGKEBD()));
		}
		int index = 0;
		for (int j = 0; j < list.Count; j++)
		{
			uint num = list.get_Item(j);
			BGEEAGJOFJG dataById = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(num);
			if (dataById.GMKDHNNCNDB == bGEEAGJOFJG.GMKDHNNCNDB)
			{
				index = j;
			}
			GIODACECIEF.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: true);
			GIODACECIEF.get_Item(j).PKBKGFGNFBL(dataById, dataById.GMKDHNNCNDB == bGEEAGJOFJG.GMKDHNNCNDB);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(DINBPMKBBOM.transform.parent.GetComponent<RectTransform>());
		float b = GIODACECIEF.get_Item(index).IIOABMACGMK.GetComponent<RectTransform>().anchoredPosition.y - 70f;
		Vector2 anchoredPosition = GBGPPNLJHLN.GetComponent<RectTransform>().anchoredPosition;
		anchoredPosition.y = Mathf.Max(0f, b);
		GBGPPNLJHLN.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void KDAKOHMOOAC()
	{
		IOIGFCBIEEN();
		HOEONJGOGON();
	}

	public JAINEELFHOE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		LEFPLIPJNJL lEFPLIPJNJL = BLBAOLKJKLI.CEGOMBCLFEM as LEFPLIPJNJL;
		LALPKBAFPDG = lEFPLIPJNJL.JONOLPJOCKG;
		LLLBJDNOHNE = lEFPLIPJNJL.KFFADGEBFCD;
		DLLEBAHNOFO = lEFPLIPJNJL.PHKHLAHNGKB;
	}

	private void EMKLKCJIMHJ(GameObject PJIBLJBPEAO)
	{
		if (IHFBBBMDDBL.AHJJPLPHEJN() > CHBCOICEBKF.LFKFHLPDIHK(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(821034));
			return;
		}
		if (NKKDPJEPIKJ.JBGAFOOPCJB(LLLBJDNOHNE, (uint)ONGAKDPNHLO) == 0)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(821015));
		}
		else if (NKKDPJEPIKJ.JBGAFOOPCJB(LLLBJDNOHNE, (uint)ONGAKDPNHLO) == BDHOBJKENEE)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(821016));
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(821014));
		}
		if (NKKDPJEPIKJ.JBGAFOOPCJB(LLLBJDNOHNE, (uint)ONGAKDPNHLO) == BDHOBJKENEE)
		{
			IHFBBBMDDBL.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ[ONGAKDPNHLO - 1] = 0u;
			if (ONGAKDPNHLO < 5)
			{
				IHFBBBMDDBL.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ[4] = 0u;
				IHFBBBMDDBL.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ[5] = 0u;
			}
			if (ONGAKDPNHLO < 7)
			{
				IHFBBBMDDBL.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ[6] = 0u;
			}
		}
		if (PPDKKLPAAIC)
		{
			NKKDPJEPIKJ.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ.Clear();
			NKKDPJEPIKJ.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ.AddRange(IHFBBBMDDBL.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ);
			BFHCPLDPELO();
		}
		else
		{
			Singleton<CHBCOICEBKF>.Instance.EDJIKOADBEB(LALPKBAFPDG, IHFBBBMDDBL, new List<uint> { LLLBJDNOHNE });
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		AKBAHJAGKDM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpBtnRemove");
		KBEPECPNDLG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnInstall");
		HKJFIPOLLBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChipParent");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		KOIAOPNFDFB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Module");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		PIJJIBDHMPP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_AttrSParent");
		BBGJPEIHAMM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_AttrLParent");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
		LHHMDCKJGPJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpUnitAttributesInfo");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PFBABGBJCEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpArrow");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
		DINBPMKBBOM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TipMask");
		GBGPPNLJHLN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TipContent");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		LDHNHIOGDGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnAction");
		BBNNHGOGLEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChipInfo");
		KOLGCLAAODI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChipName");
		NLKCLDPBKJO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChipAttr");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		NALPCHKFCIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChipList");
		COJOJODEGJL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Lock");
		HOBOFMAOBED = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Lock");
		LDDOEMDONGI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Module2");
	}

	private void EKLOGIAJCNB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xED*/;
	}

	private void DPNLMHHGFCC(GameObject PJIBLJBPEAO)
	{
		ALFOOBAFOFO aLFOOBAFOFO = NKKDPJEPIKJ;
		if (!PPDKKLPAAIC)
		{
			aLFOOBAFOFO = NKKDPJEPIKJ.Clone();
		}
		RepeatedField<uint> repeatedField = aLFOOBAFOFO.EOGCOOPNJFA[LLLBJDNOHNE].MBGFAMDIEBJ;
		HashSet<uint> hashSet = new HashSet<uint>();
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			repeatedField[i] = 0u;
		}
		uint num = Singleton<CHBCOICEBKF>.Instance.KLLHPLHJGPG() - aLFOOBAFOFO.AHJJPLPHEJN();
		for (int j = 1; j <= 7; j++)
		{
			IHLEIOAGHII iHLEIOAGHII = BLGIFLGBOHI.ENJBMFEMLAJ(LLLBJDNOHNE, (uint)j);
			if (iHLEIOAGHII == null)
			{
				continue;
			}
			if (iHLEIOAGHII.DOOMPPCCIDO > Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK)
			{
				break;
			}
			if (num < iHLEIOAGHII.HJIEKEMOAPE)
			{
				flag2 = true;
				break;
			}
			foreach (CCACJCMPLPE item in Singleton<CDKEAIBCBLG>.Instance.LLALBKHGJFJ(LLLBJDNOHNE, iHLEIOAGHII.HOGLEHGEDLB, aLFOOBAFOFO.PPFBOPIACKP()))
			{
				if (!hashSet.Contains(item.BJHIGAPDGBP))
				{
					hashSet.Add(item.BJHIGAPDGBP);
					repeatedField[j - 1] = item.BJHIGAPDGBP;
					num -= iHLEIOAGHII.HJIEKEMOAPE;
					flag = true;
					break;
				}
			}
			if (repeatedField[j - 1] == 0)
			{
				break;
			}
		}
		if (flag)
		{
			if (!PPDKKLPAAIC)
			{
				Singleton<CHBCOICEBKF>.Instance.EDJIKOADBEB(LALPKBAFPDG, aLFOOBAFOFO, new List<uint> { LLLBJDNOHNE }, (int ret) =>
				{
					if (ret.PDGJBGCPCDD())
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823038));
					}
				});
			}
			else
			{
				BFHCPLDPELO();
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(823038));
			}
		}
		else if (flag2)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(821034));
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(823039));
		}
	}
}
