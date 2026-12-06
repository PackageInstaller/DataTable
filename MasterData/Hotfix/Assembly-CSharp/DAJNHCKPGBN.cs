using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DAJNHCKPGBN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<uint> JGLPGFAKMLF = new List<uint>();

	private List<uint> MNMPPGEBOHJ = new List<uint>();

	private List<PEILLOBHGEH> AEOALHOFMBO = new List<PEILLOBHGEH>();

	private PEILLOBHGEH CEMIKKBKNBP;

	private int DLHIIOEHKEK;

	private List<CMCHANKHLPE> MHCFPODONIE = new List<CMCHANKHLPE>();

	private DLDFJDBDFBF OFABLGPAKEE;

	private bool HJJBGOAGHNJ;

	private bool IGIIDPCEIIL;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private ScrollListChild CFGDHLNPNAD;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Button AHPKDCHMMLK;

	private Button NLHEFBAELJH;

	private RectTransform MKHIDAGGAKH;

	private GFButton FDHBJBMCHJD;

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		DLDFJDBDFBF dLDFJDBDFBF = OIAPNLFMIFI.DMLAAAJAFLL as DLDFJDBDFBF;
		dLDFJDBDFBF.PKBKGFGNFBL(MHCFPODONIE.get_Item(JFDBEBMJNEE), GDMCELHGNGI);
		dLDFJDBDFBF.GIKHANDENLK(JGLPGFAKMLF.get_Item(DLHIIOEHKEK) == MHCFPODONIE.get_Item(JFDBEBMJNEE).KOKKEMABOMA);
		if (MNMPPGEBOHJ.get_Item(DLHIIOEHKEK) == MHCFPODONIE.get_Item(JFDBEBMJNEE).KOKKEMABOMA)
		{
			GDMCELHGNGI(dLDFJDBDFBF);
		}
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new DLDFJDBDFBF(OIAPNLFMIFI.HEBBAPGFALO);
	}

	private void AFDLAGFHHBI(CMCHANKHLPE DIOGHKJCDOI)
	{
		MNMPPGEBOHJ.set_Item(DLHIIOEHKEK, DIOGHKJCDOI.KOKKEMABOMA);
	}

	private void PJPGOFPCBMK()
	{
		BKGKMAEKCJB();
		CMKMNMPAKDE.NDHGHLJMJKB = MHCFPODONIE.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PlantManager.DCMHKEEFMEK();
	}

	private void NJBPBIEDOKG()
	{
		foreach (PEILLOBHGEH item in AEOALHOFMBO)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		PEILLOBHGEH pEILLOBHGEH = null;
		List<LEPPMJMDLIE> list = LKPKEOCIFAI.GLIFOAKLKNO.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			PEILLOBHGEH pEILLOBHGEH2;
			if (i < AEOALHOFMBO.Count)
			{
				pEILLOBHGEH2 = AEOALHOFMBO.get_Item(i);
			}
			else
			{
				pEILLOBHGEH2 = new PEILLOBHGEH(CFGDHLNPNAD.GHHMGPGKEBD());
				AEOALHOFMBO.Add(pEILLOBHGEH2);
			}
			BEALALKENOM(list.get_Item(i).DKCCCEBJICB);
			if (MHCFPODONIE.Count <= 1)
			{
				pEILLOBHGEH2.AGHHMENBCAK(IDJOLHPECMD: false);
				continue;
			}
			pEILLOBHGEH2.PKBKGFGNFBL(MNMPPGEBOHJ.get_Item(i), i, list.get_Item(i).DKCCCEBJICB, BHJDPPFLDPM);
			pEILLOBHGEH2.AGHHMENBCAK(IDJOLHPECMD: true);
			if (pEILLOBHGEH == null || i == DLHIIOEHKEK)
			{
				pEILLOBHGEH = pEILLOBHGEH2;
			}
			switch (i)
			{
			case 0:
				CPABNECANMF(KeyCode.Alpha1, pEILLOBHGEH2.KKKKBAPNKPF(), JAHJKNABLFO: true);
				CPABNECANMF(KeyCode.Keypad1, pEILLOBHGEH2.KKKKBAPNKPF(), JAHJKNABLFO: true);
				break;
			case 1:
				CPABNECANMF(KeyCode.Alpha2, pEILLOBHGEH2.KKKKBAPNKPF(), JAHJKNABLFO: true);
				CPABNECANMF(KeyCode.Keypad2, pEILLOBHGEH2.KKKKBAPNKPF(), JAHJKNABLFO: true);
				break;
			case 2:
				CPABNECANMF(KeyCode.Alpha3, pEILLOBHGEH2.KKKKBAPNKPF(), JAHJKNABLFO: true);
				CPABNECANMF(KeyCode.Keypad3, pEILLOBHGEH2.KKKKBAPNKPF(), JAHJKNABLFO: true);
				break;
			case 3:
				CPABNECANMF(KeyCode.Alpha4, pEILLOBHGEH2.KKKKBAPNKPF(), JAHJKNABLFO: true);
				CPABNECANMF(KeyCode.Keypad4, pEILLOBHGEH2.KKKKBAPNKPF(), JAHJKNABLFO: true);
				break;
			}
		}
		if (pEILLOBHGEH != null)
		{
			BHJDPPFLDPM(pEILLOBHGEH);
			return;
		}
		CEMIKKBKNBP = null;
		OFABLGPAKEE = null;
		DLHIIOEHKEK = -1;
		MHCFPODONIE.Clear();
		PJPGOFPCBMK();
	}

	private void BLNADMDHGNK()
	{
		NJBPBIEDOKG();
		OAPCJLJDEDA oAPCJLJDEDA = Singleton<ELCLECKEIGP>.Instance.KBIMHCOBFIF();
		FDHBJBMCHJD.transform.parent.KJKHOEOBEPE(oAPCJLJDEDA == OAPCJLJDEDA.None);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
		if (DLHIIOEHKEK >= 0)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PlantManager.HLAPNLHMHPJ(DLHIIOEHKEK, DODIOJALIDM: true);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.BPKHPPEIBDM.KJKHOEOBEPE(JLDANEKNAAH: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FLLCAMFFDPP.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CFGDHLNPNAD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpListFlower");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		FDHBJBMCHJD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Plant");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void BKGKMAEKCJB()
	{
		ODLDEEFDLNL();
		HLPFGLLLPOK();
		MHCFPODONIE.Sort((CMCHANKHLPE a, CMCHANKHLPE b) =>
		{
			if (a.KOKKEMABOMA == 0 || b.KOKKEMABOMA == 0)
			{
				if (a.KOKKEMABOMA != 0)
				{
					return 1;
				}
				return -1;
			}
			if (a.HMEADPFGPBP != b.HMEADPFGPBP)
			{
				if (a.HMEADPFGPBP >= b.HMEADPFGPBP)
				{
					return 1;
				}
				return -1;
			}
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(a.KOKKEMABOMA);
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(b.KOKKEMABOMA);
			if (dataById.LLHOLOLDGHL != dataById2.LLHOLOLDGHL)
			{
				if (dataById.LLHOLOLDGHL <= dataById2.LLHOLOLDGHL)
				{
					return 1;
				}
				return -1;
			}
			return (a.KOKKEMABOMA >= b.KOKKEMABOMA) ? 1 : (-1);
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IGIIDPCEIIL = true;
		HJOMJBKODMC();
		ABHKAKGMLAF();
		BLNADMDHGNK();
	}

	private void HLPFGLLLPOK()
	{
		foreach (CMCHANKHLPE item in MHCFPODONIE)
		{
			item.IKPCCILKCGD(MNMPPGEBOHJ.get_Item(DLHIIOEHKEK));
		}
	}

	private void ODLDEEFDLNL()
	{
		foreach (CMCHANKHLPE item in MHCFPODONIE)
		{
			item.GHFPCCLJOIL(MNMPPGEBOHJ);
		}
	}

	private void HJOMJBKODMC()
	{
		NLHEFBAELJH.HNHNMLLJGOI(ELNDJNFKFON);
		AHPKDCHMMLK.HNHNMLLJGOI(NHLOMINDDPJ);
		FDHBJBMCHJD.HNHNMLLJGOI(LDPDPADEPBP);
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		if (KGNDALFOMCL())
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(803164), null, (object BPNAMLNEDMJ) =>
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
			});
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	private void ABHKAKGMLAF()
	{
		JGLPGFAKMLF.Clear();
		MNMPPGEBOHJ.Clear();
		for (int i = 0; i < LKPKEOCIFAI.GLIFOAKLKNO.GetList().Count; i++)
		{
			JGLPGFAKMLF.Add(0u);
			MNMPPGEBOHJ.Add(0u);
		}
		RepeatedField<uint> repeatedField = Singleton<ELCLECKEIGP>.Instance.MDKMJFGKKPK.DPOFEFNKBDA;
		for (int j = 0; j < LKPKEOCIFAI.GLIFOAKLKNO.GetList().Count; j++)
		{
			if (repeatedField.Count > j)
			{
				JGLPGFAKMLF.set_Item(j, repeatedField[j]);
				MNMPPGEBOHJ.set_Item(j, repeatedField[j]);
			}
		}
	}

	private void LDPDPADEPBP(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UILobbyFlowerPlantingDecoratePanel);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingPanel);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void BEALALKENOM(uint JKPHHAKBEMD)
	{
		MHCFPODONIE.Clear();
		MHCFPODONIE.Add(new CMCHANKHLPE(0u));
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (HKJDEHHCHOI item in LKPKEOCIFAI.CHGHFLBEGFC.GetList())
		{
			if (!HOMJKCMHFCE.LCKCNCHCODK(item.GCAFOENGOKM, HOMJKCMHFCE.AMIMOHLAOML.LobbyPlant))
			{
				hashSet.UnionWith(item.PHPAAAOANGM);
			}
		}
		foreach (uint item2 in LKPKEOCIFAI.EGFIDGNJPGB.GetDataById(JKPHHAKBEMD).BJHIGAPDGBP)
		{
			if (!hashSet.Contains(item2))
			{
				CMCHANKHLPE cMCHANKHLPE = new CMCHANKHLPE(item2);
				cMCHANKHLPE.GHFPCCLJOIL(MNMPPGEBOHJ);
				MHCFPODONIE.Add(cMCHANKHLPE);
			}
		}
	}

	private void NHLOMINDDPJ(GameObject PJIBLJBPEAO)
	{
		Singleton<ELCLECKEIGP>.Instance.MKJBGIOMGJM(MNMPPGEBOHJ, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				ABHKAKGMLAF();
				BLNADMDHGNK();
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(803171));
			}
		});
	}

	private void BHJDPPFLDPM(PEILLOBHGEH OIAPNLFMIFI)
	{
		if (CEMIKKBKNBP != null)
		{
			CEMIKKBKNBP.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		CEMIKKBKNBP = OIAPNLFMIFI;
		CEMIKKBKNBP.NKKEJDKGIKJ(GFDABLKFBKG: true);
		DLHIIOEHKEK = OIAPNLFMIFI.COACHGFPJNP;
		BEALALKENOM(OIAPNLFMIFI.LKEKCALONHE);
		PJPGOFPCBMK();
		if (IGIIDPCEIIL)
		{
			IGIIDPCEIIL = false;
		}
		else
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PlantManager.HLAPNLHMHPJ(DLHIIOEHKEK);
		}
	}

	public DAJNHCKPGBN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void KCGFODNAEBK(object BPNAMLNEDMJ)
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

	private bool KGNDALFOMCL()
	{
		bool flag = true;
		for (int i = 0; i < MNMPPGEBOHJ.Count; i++)
		{
			if (MNMPPGEBOHJ.get_Item(i) != JGLPGFAKMLF.get_Item(i))
			{
				flag = false;
				break;
			}
		}
		return !flag;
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

	[CompilerGenerated]
	private void JJJIFHKEHEM(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			ABHKAKGMLAF();
			BLNADMDHGNK();
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(803171));
		}
	}

	private void GDMCELHGNGI(DLDFJDBDFBF OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.AHANOADAFFH.KOKKEMABOMA != 0 && OIAPNLFMIFI.AHANOADAFFH.DLFEAJKFHMC <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(803169));
			return;
		}
		if (OIAPNLFMIFI.AHANOADAFFH.KOKKEMABOMA != 0 && OIAPNLFMIFI.AHANOADAFFH.DLFEAJKFHMC == OIAPNLFMIFI.AHANOADAFFH.EFPLLKFBLOI && MNMPPGEBOHJ.get_Item(DLHIIOEHKEK) != OIAPNLFMIFI.AHANOADAFFH.KOKKEMABOMA)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(803170));
			return;
		}
		AFDLAGFHHBI(OIAPNLFMIFI.AHANOADAFFH);
		ODLDEEFDLNL();
		if (OFABLGPAKEE != null)
		{
			OFABLGPAKEE.NKKEJDKGIKJ(GFDABLKFBKG: false);
			OFABLGPAKEE.OOBMAFNFHCM();
		}
		OFABLGPAKEE = OIAPNLFMIFI;
		OFABLGPAKEE.NKKEJDKGIKJ(GFDABLKFBKG: true);
		CEMIKKBKNBP.OOBMAFNFHCM(OFABLGPAKEE.AHANOADAFFH.KOKKEMABOMA);
		OFABLGPAKEE.OOBMAFNFHCM();
		MKHIDAGGAKH.KJKHOEOBEPE(KGNDALFOMCL());
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PlantManager.NANIIJFMONH(DLHIIOEHKEK, MNMPPGEBOHJ.get_Item(DLHIIOEHKEK));
	}
}
