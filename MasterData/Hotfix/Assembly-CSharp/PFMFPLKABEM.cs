using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PFMFPLKABEM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<DLCKIJMFIAL> JOIIJNEBKOB = new List<DLCKIJMFIAL>();

	private List<JOICMKFCNCL> FICNCDIILMD = new List<JOICMKFCNCL>();

	private int HBJICCIFJLL;

	private List<MIGIKFNPFBF> BFCDHIEPKNN = new List<MIGIKFNPFBF>();

	private MIGIKFNPFBF NLAIIEPMNNH;

	private const int AGGJKPGFGNH = 2;

	private uint NMJGIKODDBJ;

	private BKCFEIKNINI EJDBIFLELGF;

	private MCHPIMHPNGB LHLONOJKIFE;

	private int JJOFAOEPCCB;

	private DAGCHNGFPOE JFIECNDENNP;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CMCGFHBFLKD;

	private RectTransform HPNIEEEHHFO;

	private Button NLHEFBAELJH;

	private SuperGridScrollerController ACMHOLFIKCH;

	private Image MAPEPBNPBGI;

	private Image NOIGMJFFMKG;

	private Text KKCAKFGEILN;

	private Button LKCDBAIEFKO;

	private Text EHKMMNDNGNA;

	private Animator KNLOEPNJDIK;

	private Text EIHPIHONEAL;

	private Text BENCIODCELI;

	private ScrollListChild HELHNKHPJAG;

	private RectTransform AIMALKJOFOJ;

	private RectTransform GFMAALELJOD;

	private SuperGridScrollerController FDGJALFJJFL;

	private Button FGCKHLMGCDG;

	private Text BIPOJNKLOJN;

	[CompilerGenerated]
	private void FJCPIFHJGAN(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.PDIIIKCIFBB(0u, EJDBIFLELGF.BNHHGADIKDA.OFKAECKPDPN.CGBPBKEOHLI, LHLONOJKIFE.PLIAKPIMEOB.EHPGDGCOFFM);
		}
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

	private void PIGGDJNNILD()
	{
		GFMAALELJOD.KJKHOEOBEPE(JLDANEKNAAH: true);
		HGNIDEMOHAE();
	}

	private void ALACCILLHBL(DAGCHNGFPOE OIAPNLFMIFI)
	{
		if (JFIECNDENNP != null)
		{
			JFIECNDENNP.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		JFIECNDENNP = OIAPNLFMIFI;
		JFIECNDENNP.NKKEJDKGIKJ(GFDABLKFBKG: true);
		JJOFAOEPCCB = OIAPNLFMIFI.COACHGFPJNP;
	}

	private void BLNADMDHGNK()
	{
		foreach (MIGIKFNPFBF item in BFCDHIEPKNN)
		{
			item?.OOBMAFNFHCM();
		}
		JNPLIFIMMFG();
		HGNIDEMOHAE();
	}

	public void KFFCABHHLDA(LoopGridViewItem FJBGLHBOJJI)
	{
		DAGCHNGFPOE iMBDBDFDNLH = new DAGCHNGFPOE(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void JEDHJLEFIMN(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (JFIECNDENNP == null)
		{
			return;
		}
		Singleton<ELCLECKEIGP>.Instance.GOGIKJBJIBD(JFIECNDENNP.ILMNHLAODPK.CDINNLJGAOJ.JMKKBGLBBEP, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.DENABLGGLCK(JFIECNDENNP.ILMNHLAODPK.CDINNLJGAOJ.JMKKBGLBBEP);
			}
		});
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		BKCFEIKNINI iMBDBDFDNLH = new BKCFEIKNINI(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void DOGIMGPAMGA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyButtGameRewardDialog);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		HPNIEEEHHFO.KJKHOEOBEPE(Singleton<ELCLECKEIGP>.Instance.BBGNBEDPCNH());
	}

	private void ENOPLBKKHJI(DLCKIJMFIAL OFKAECKPDPN)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(OFKAECKPDPN.OFKAECKPDPN.KOPEKKOAHAD);
		if (dataById != null)
		{
			KKCAKFGEILN.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			CLHFHGJABNF dataById2 = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN);
			if (dataById2 != null)
			{
				NOIGMJFFMKG.sprite = APCFNMEIDEM.LJLKKMFHMAO("Img_LobbyButtGame_Name_" + dataById2.KDOFGHLOOCC);
				MAPEPBNPBGI.sprite = APCFNMEIDEM.LJLKKMFHMAO("Img_LobbyButtGame_Chr_" + dataById2.KDOFGHLOOCC);
				if (dataById2.HNFCEGMCAJB == 1)
				{
					EHKMMNDNGNA.text = HOMJKCMHFCE.OEFJKLGKDEC(802502);
				}
				else if (dataById2.HNFCEGMCAJB == 2)
				{
					EHKMMNDNGNA.text = HOMJKCMHFCE.OEFJKLGKDEC(802503);
				}
				else
				{
					EHKMMNDNGNA.text = HOMJKCMHFCE.OEFJKLGKDEC(802504);
				}
			}
		}
		EIHPIHONEAL.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		BENCIODCELI.text = OFKAECKPDPN.OFKAECKPDPN.EEIIDNHPNJB.EFBNCCHMFCE;
	}

	[CompilerGenerated]
	private void MHNJJBLFKHG(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.DENABLGGLCK(JFIECNDENNP.ILMNHLAODPK.CDINNLJGAOJ.JMKKBGLBBEP);
		}
	}

	private void EHBFICGNFFB(BKCFEIKNINI OIAPNLFMIFI, bool ALHAGDECFFB)
	{
		if (EJDBIFLELGF != null)
		{
			EJDBIFLELGF.OnSelect(GFDABLKFBKG: false);
		}
		EJDBIFLELGF = OIAPNLFMIFI;
		NMJGIKODDBJ = (uint)OIAPNLFMIFI.COACHGFPJNP;
		EJDBIFLELGF.OnSelect(GFDABLKFBKG: true);
		EJDBIFLELGF.KOLLOHEBLOO(CGHGLMCGGEN: false);
		LHLONOJKIFE = OIAPNLFMIFI.BNHHGADIKDA.HJAPNINMDFE.get_Item(0);
		ENOPLBKKHJI(OIAPNLFMIFI.BNHHGADIKDA);
		if (ALHAGDECFFB)
		{
			KNLOEPNJDIK.SetTrigger("Switch");
		}
		Singleton<ELCLECKEIGP>.Instance.HPJHEIJGKAA(OIAPNLFMIFI.BNHHGADIKDA.OFKAECKPDPN.CGBPBKEOHLI);
		foreach (MCHPIMHPNGB item in OIAPNLFMIFI.BNHHGADIKDA.HJAPNINMDFE)
		{
			if (item.BNNJGICMDMC == JPCGLJLEFIE.Unlocked)
			{
				Singleton<ELCLECKEIGP>.Instance.PINAJBJNLNG(item.PLIAKPIMEOB.EHPGDGCOFFM);
			}
		}
	}

	public void FGMGKGMOFHK(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		DAGCHNGFPOE dAGCHNGFPOE = OIAPNLFMIFI.DMLAAAJAFLL as DAGCHNGFPOE;
		dAGCHNGFPOE.PKBKGFGNFBL(FICNCDIILMD.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, ALACCILLHBL);
		if (JJOFAOEPCCB == JFDBEBMJNEE)
		{
			ALACCILLHBL(dAGCHNGFPOE);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void HGNIDEMOHAE()
	{
		FICNCDIILMD = Singleton<ELCLECKEIGP>.Instance.IGMIAMBKENA();
		JJOFAOEPCCB = -1;
		int jJOFAOEPCCB = -1;
		for (int i = 0; i < FICNCDIILMD.Count; i++)
		{
			if (FICNCDIILMD.get_Item(i).DOCPLLNIPDC == JPCGLJLEFIE.Unlocked)
			{
				JJOFAOEPCCB = i;
				break;
			}
			if (FICNCDIILMD.get_Item(i).DOCPLLNIPDC == JPCGLJLEFIE.Finished)
			{
				jJOFAOEPCCB = i;
			}
		}
		if (JJOFAOEPCCB == -1)
		{
			JJOFAOEPCCB = jJOFAOEPCCB;
		}
		FDGJALFJJFL.NDHGHLJMJKB = FICNCDIILMD.Count;
		FDGJALFJJFL.OOBMAFNFHCM();
		FDGJALFJJFL.CHMBEHKCGJE(JJOFAOEPCCB);
	}

	private void JANJCJEIHJC(MIGIKFNPFBF OIAPNLFMIFI)
	{
		if (NLAIIEPMNNH != null)
		{
			NLAIIEPMNNH.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		NLAIIEPMNNH = OIAPNLFMIFI;
		NLAIIEPMNNH.NKKEJDKGIKJ(GFDABLKFBKG: true);
		NLAIIEPMNNH.MKHOMKGKKHK(KNFEIEGADEF: false);
		AGFAGCHLBPB();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		EMBLEDGHGBM();
		BIPOJNKLOJN.text = Singleton<ELCLECKEIGP>.Instance.JFAKHFNKKGD.GLJEKJNOIEN.EFBNCCHMFCE;
		Singleton<ELCLECKEIGP>.Instance.NJLBOHGHAPN();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void EMBLEDGHGBM()
	{
		foreach (MIGIKFNPFBF item in BFCDHIEPKNN)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < 2; i++)
		{
			MIGIKFNPFBF mIGIKFNPFBF;
			if (i < BFCDHIEPKNN.Count)
			{
				mIGIKFNPFBF = BFCDHIEPKNN.get_Item(i);
			}
			else
			{
				mIGIKFNPFBF = new MIGIKFNPFBF(HELHNKHPJAG.GHHMGPGKEBD());
				BFCDHIEPKNN.Add(mIGIKFNPFBF);
			}
			mIGIKFNPFBF.OMNCNFGADNN(i, JANJCJEIHJC);
			mIGIKFNPFBF.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		JANJCJEIHJC(BFCDHIEPKNN.get_Item(HBJICCIFJLL));
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		BKCFEIKNINI bKCFEIKNINI = OIAPNLFMIFI.DMLAAAJAFLL as BKCFEIKNINI;
		bKCFEIKNINI.PKBKGFGNFBL(JOIIJNEBKOB.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, EHBFICGNFFB);
		if (NMJGIKODDBJ == JFDBEBMJNEE)
		{
			EHBFICGNFFB(bKCFEIKNINI, ALHAGDECFFB: false);
		}
	}

	private void JNPLIFIMMFG()
	{
		JOIIJNEBKOB = Singleton<ELCLECKEIGP>.Instance.OMLEPPEFCEI();
		ACMHOLFIKCH.NDHGHLJMJKB = JOIIJNEBKOB.Count;
		ACMHOLFIKCH.OOBMAFNFHCM();
		HPNIEEEHHFO.KJKHOEOBEPE(Singleton<ELCLECKEIGP>.Instance.BBGNBEDPCNH());
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BLNADMDHGNK();
	}

	private void HJOMJBKODMC()
	{
		NLHEFBAELJH.HNHNMLLJGOI(PMFPKGHKKNI);
		CMCGFHBFLKD.HNHNMLLJGOI(DOGIMGPAMGA);
		LKCDBAIEFKO.HNHNMLLJGOI(FACEKGCKGEN);
		FGCKHLMGCDG.HNHNMLLJGOI(JEDHJLEFIMN);
		ACMHOLFIKCH.FNDPOPNPFMI = KFPHNKPNIPP;
		ACMHOLFIKCH.PLPAJEHLGFB = IBKHNIKNMJB;
		FDGJALFJJFL.FNDPOPNPFMI = KFFCABHHLDA;
		FDGJALFJJFL.PLPAJEHLGFB = FGMGKGMOFHK;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CMCGFHBFLKD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpBtnTask");
		HPNIEEEHHFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointTask");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChrList");
		MAPEPBNPBGI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrBg");
		NOIGMJFFMKG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrName");
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		EHKMMNDNGNA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag1");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		EIHPIHONEAL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag2");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		HELHNKHPJAG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabList");
		AIMALKJOFOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Game");
		GFMAALELJOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WatchBattle");
		FDGJALFJJFL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpWatchBattleList");
		FGCKHLMGCDG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_StartWatch");
		BIPOJNKLOJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TaskTips");
	}

	private void CJCAOPPJOKL()
	{
		AIMALKJOFOJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		JNPLIFIMMFG();
	}

	private void AGFAGCHLBPB()
	{
		AIMALKJOFOJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		GFMAALELJOD.KJKHOEOBEPE(JLDANEKNAAH: false);
		HBJICCIFJLL = 0;
		if (NLAIIEPMNNH != null)
		{
			HBJICCIFJLL = NLAIIEPMNNH.EOPPKHCIGKG;
		}
		switch (HBJICCIFJLL)
		{
		case 0:
			CJCAOPPJOKL();
			break;
		case 1:
			PIGGDJNNILD();
			break;
		}
	}

	[CompilerGenerated]
	private void NFJJMNMPLJO()
	{
		Singleton<ELCLECKEIGP>.Instance.CBBFOIAJDEK(LHLONOJKIFE.PLIAKPIMEOB.EHPGDGCOFFM, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.PDIIIKCIFBB(0u, EJDBIFLELGF.BNHHGADIKDA.OFKAECKPDPN.CGBPBKEOHLI, LHLONOJKIFE.PLIAKPIMEOB.EHPGDGCOFFM);
			}
		});
	}

	private void FACEKGCKGEN(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (EJDBIFLELGF == null || LHLONOJKIFE == null)
		{
			return;
		}
		Action action = () =>
		{
			Singleton<ELCLECKEIGP>.Instance.CBBFOIAJDEK(LHLONOJKIFE.PLIAKPIMEOB.EHPGDGCOFFM, (int JDDALMNFPKL) =>
			{
				if (JDDALMNFPKL == -1000001)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.PDIIIKCIFBB(0u, EJDBIFLELGF.BNHHGADIKDA.OFKAECKPDPN.CGBPBKEOHLI, LHLONOJKIFE.PLIAKPIMEOB.EHPGDGCOFFM);
				}
			});
		};
		if (EJDBIFLELGF.BNHHGADIKDA.OFKAECKPDPN.KOPEKKOAHAD == 1066)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyButtGameAbstractDialog, action);
		}
		else
		{
			action?.Invoke();
		}
	}

	public PFMFPLKABEM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}
}
