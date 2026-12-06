using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GLJLMPLKPEK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class NIBABCAANFG
	{
		public PGHHLLCJJJH partyData;

		internal void CGNGKGJJJAC(int code)
		{
			if (code == -1000001)
			{
				FPDHLLPDCIB.HNDAONHBICF lCHDHKPOFMB = new FPDHLLPDCIB.HNDAONHBICF(partyData.IHCHOJFOAAJ);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyRecordPanel, lCHDHKPOFMB);
			}
		}

		public NIBABCAANFG()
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

	private List<PGHHLLCJJJH> HDIOLKOFDFM = new List<PGHHLLCJJJH>();

	private int NKNKCKNBOAA;

	private BEAKDACNHBE IEHJGDFOIFB;

	private AJKNCHEJGEA PMLBDLGIFAE;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALLNCEDDPDP;

	private Text HKBFFCPCLEB;

	private Button GDAFPBPJKPG;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button CNGKLLAMINE;

	private Component BLJOMMMLNOP;

	private Button AHPKDCHMMLK;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController ACMHOLFIKCH;

	private Image FOBCCEGPHCE;

	private RectTransform MKHIDAGGAKH;

	private RectTransform BJBMLPGCAHJ;

	private Button JEPLCIEJPFF;

	private RectTransform OFCBCPLJACP;

	private Image CNCEPMELENN;

	private ScrollListChild JJFHKCCLJOC;

	private RectTransform KFGFMMLDGGE;

	private RectTransform AJICGEMDODC;

	private RectTransform ECGHPEIAMDG;

	private List<ANKPCLEFLPB> MMACABJNDCI = new List<ANKPCLEFLPB>();

	private List<HKKMPBNDJIH> NAMGMBINHDH = new List<HKKMPBNDJIH>
	{
		HKKMPBNDJIH.Party,
		HKKMPBNDJIH.MultiPerson
	};

	private List<string> JPGJHAGLNAH = new List<string>
	{
		HOMJKCMHFCE.OEFJKLGKDEC(802407),
		HOMJKCMHFCE.OEFJKLGKDEC(802408),
		HOMJKCMHFCE.OEFJKLGKDEC(802901)
	};

	private HKKMPBNDJIH FHIKGFDJGEH;

	private OPOMCMGFNAK HFFMMMDNIBG;

	private MKDKAPIMLHM ALGAKLCNCIA;

	private AJKNCHEJGEA GPMFNDKIIPD;

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/PartyPlotEntrance/Party");
		Singleton<ELCLECKEIGP>.Instance.NKDBDALCLGP();
		if (HFFMMMDNIBG != null && HFFMMMDNIBG.IIOABMACGMK.gameObject.activeSelf)
		{
			HFFMMMDNIBG?.IPPHGLHMOEI(NLKMHFFNFHE: false);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		ACMHOLFIKCH.OOBMAFNFHCM();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (PMLBDLGIFAE != null)
		{
			PMLBDLGIFAE?.OFCHJEBIIKP();
		}
		PMLBDLGIFAE = null;
		KHPDNKIENDA();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DStart, MFJPDBEEAAO);
		GPMFNDKIIPD?.OFCHJEBIIKP();
		GPMFNDKIIPD = null;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
	}

	private void PPPODDKFIIB(GameObject PJIBLJBPEAO)
	{
		NIBABCAANFG CS_0024_003C_003E8__locals3 = new NIBABCAANFG();
		CS_0024_003C_003E8__locals3.partyData = HDIOLKOFDFM.get_Item(NKNKCKNBOAA);
		Singleton<NFEBLKDCHJI>.Instance.JEBEDOJOAEM(CS_0024_003C_003E8__locals3.partyData.IHCHOJFOAAJ, (int code) =>
		{
			if (code == -1000001)
			{
				FPDHLLPDCIB.HNDAONHBICF lCHDHKPOFMB = new FPDHLLPDCIB.HNDAONHBICF(CS_0024_003C_003E8__locals3.partyData.IHCHOJFOAAJ);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyRecordPanel, lCHDHKPOFMB);
			}
		});
	}

	private void CFHIPHDPNFF(NPELFJPPGIC MPAEEPBKAFK)
	{
		NKNKCKNBOAA = MPAEEPBKAFK.JFDBEBMJNEE;
		ACMHOLFIKCH.OOBMAFNFHCM();
		MNCFPNJMNFI();
	}

	private void MNCFPNJMNFI()
	{
		PGHHLLCJJJH pGHHLLCJJJH = HDIOLKOFDFM.get_Item(NKNKCKNBOAA);
		ALLNCEDDPDP.text = JPKBLHJDOAI.MEKONCAOKFG(pGHHLLCJJJH.LOFOELMBDBM);
		HKBFFCPCLEB.text = JPKBLHJDOAI.MEKONCAOKFG(pGHHLLCJJJH.CKDEHPPKOEB);
		string oICLNGFHCKK = "UIRes/Atlas/Lobby/Party/" + pGHHLLCJJJH.KOEOHACHIOF + "_L";
		FOBCCEGPHCE.sprite = APCFNMEIDEM.CBCCOEEJCOB(oICLNGFHCKK);
		MKHIDAGGAKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		BJBMLPGCAHJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		INFPEFNEJMB iNFPEFNEJMB = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(pGHHLLCJJJH.IHCHOJFOAAJ);
		if (iNFPEFNEJMB != null)
		{
			JEPLCIEJPFF.transform.parent.KJKHOEOBEPE(iNFPEFNEJMB.FHCNEMIIKKN && Singleton<NFEBLKDCHJI>.Instance.OAEIBMFIPKK(pGHHLLCJJJH.IHCHOJFOAAJ).Count > 0);
			OFCBCPLJACP.KJKHOEOBEPE(iNFPEFNEJMB.FHCNEMIIKKN);
			bool flag = iNFPEFNEJMB.DNGDKJONIMN();
			MKHIDAGGAKH.KJKHOEOBEPE(!flag);
			BJBMLPGCAHJ.KJKHOEOBEPE(flag);
		}
		else
		{
			JEPLCIEJPFF.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			OFCBCPLJACP.KJKHOEOBEPE(JLDANEKNAAH: false);
			MKHIDAGGAKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			BJBMLPGCAHJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		CNCEPMELENN.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + pGHHLLCJJJH.DJHKCIMONGH + "/Icon_LobbyParty_PlotEntrance");
		IKNJCFGJNKD();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALLNCEDDPDP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FurnitureName");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		CNGKLLAMINE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDetails");
		BLJOMMMLNOP = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_BtnChange");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChrList");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		BJBMLPGCAHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinished");
		JEPLCIEJPFF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Record");
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
		CNCEPMELENN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FurnitureIcon");
		JJFHKCCLJOC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTopTabContent");
		KFGFMMLDGGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEnterance");
		AJICGEMDODC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chat");
		ECGHPEIAMDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Care");
	}

	[CompilerGenerated]
	private void FPLKOEFNPOE(object BPHHALPPCME)
	{
		PGHHLLCJJJH pGHHLLCJJJH = HDIOLKOFDFM.get_Item(NKNKCKNBOAA);
		if (pGHHLLCJJJH == null || JEPLCIEJPFF == null)
		{
			if (PMLBDLGIFAE != null)
			{
				PMLBDLGIFAE?.OFCHJEBIIKP();
			}
			PMLBDLGIFAE = null;
		}
		else
		{
			INFPEFNEJMB iNFPEFNEJMB = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(pGHHLLCJJJH.IHCHOJFOAAJ);
			if (iNFPEFNEJMB != null)
			{
				JEPLCIEJPFF.transform.parent.KJKHOEOBEPE(iNFPEFNEJMB.FHCNEMIIKKN && Singleton<NFEBLKDCHJI>.Instance.OAEIBMFIPKK(pGHHLLCJJJH.IHCHOJFOAAJ).Count > 0);
			}
			else
			{
				JEPLCIEJPFF.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	private void NKMKAMAAGBN()
	{
		NAMGMBINHDH.Clear();
		JPGJHAGLNAH.Clear();
		if (IEHJGDFOIFB != null)
		{
			if (IEHJGDFOIFB.PEBLLKKKKPK)
			{
				NAMGMBINHDH.Add(HKKMPBNDJIH.Party);
				JPGJHAGLNAH.Add(HOMJKCMHFCE.OEFJKLGKDEC(802407));
			}
			if (IEHJGDFOIFB.KFJMDNJECFJ)
			{
				NAMGMBINHDH.Add(HKKMPBNDJIH.MultiPerson);
				Singleton<ELCLECKEIGP>.Instance.OKHGJODCDLJ();
				JPGJHAGLNAH.Add(HOMJKCMHFCE.OEFJKLGKDEC(802408));
			}
			List<uint> list = Singleton<ELCLECKEIGP>.Instance.HKNJFEGIPKO();
			if (IEHJGDFOIFB.GGILAEAEPBG && list.Count > 0 && list.Count > 0)
			{
				NAMGMBINHDH.Add(HKKMPBNDJIH.Care);
				JPGJHAGLNAH.Add(HOMJKCMHFCE.OEFJKLGKDEC(802901));
			}
		}
		else
		{
			NAMGMBINHDH.Add(HKKMPBNDJIH.Party);
			JPGJHAGLNAH.Add(HOMJKCMHFCE.OEFJKLGKDEC(802407));
			NAMGMBINHDH.Add(HKKMPBNDJIH.MultiPerson);
			Singleton<ELCLECKEIGP>.Instance.OKHGJODCDLJ();
			JPGJHAGLNAH.Add(HOMJKCMHFCE.OEFJKLGKDEC(802408));
			List<uint> list2 = Singleton<ELCLECKEIGP>.Instance.HKNJFEGIPKO();
			if (list2.Count > 0 && list2.Count > 0)
			{
				NAMGMBINHDH.Add(HKKMPBNDJIH.Care);
				JPGJHAGLNAH.Add(HOMJKCMHFCE.OEFJKLGKDEC(802901));
			}
		}
		for (int i = 0; i < NAMGMBINHDH.Count; i++)
		{
			if (MMACABJNDCI.Count <= i)
			{
				ANKPCLEFLPB item = new ANKPCLEFLPB(JJFHKCCLJOC.GHHMGPGKEBD());
				MMACABJNDCI.Add(item);
			}
			MMACABJNDCI.get_Item(i).PKBKGFGNFBL(JPGJHAGLNAH.get_Item(i), ODKIEMGCDBB, i);
			MMACABJNDCI.get_Item(i).LDAEHIJLPDJ(JPCEOHBHHGJ: false);
			MMACABJNDCI.get_Item(i).ANBLLJCOING(NECKPKCEBJM: false);
		}
		if (0 < MMACABJNDCI.Count)
		{
			UIRedPointWatcher.FNHOIPPPNIL(MMACABJNDCI.get_Item(0).IBJLGPDJCPN(), "Main/Lobby/PartyPlotEntrance/Party");
		}
		if (2 < MMACABJNDCI.Count)
		{
			UIRedPointWatcher.FNHOIPPPNIL(MMACABJNDCI.get_Item(2).NEDAHPKNLFL(), "Main/Lobby/PartyPlotEntrance/Care");
		}
		if (IEHJGDFOIFB != null && IEHJGDFOIFB.KFJMDNJECFJ && 1 < MMACABJNDCI.Count)
		{
			UIRedPointWatcher.FNHOIPPPNIL(MMACABJNDCI.get_Item(1).IBJLGPDJCPN(), "Main/Lobby/PartyPlotEntrance/MultiPersion");
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/PartyPlotEntrance/Care");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		KGODOKHDMEE(HDIOLKOFDFM.get_Item(NKNKCKNBOAA).IHCHOJFOAAJ);
	}

	private void ODKIEMGCDBB(int JFDBEBMJNEE)
	{
		for (int i = 0; i < MMACABJNDCI.Count; i++)
		{
			MMACABJNDCI.get_Item(i).NKKEJDKGIKJ(i == JFDBEBMJNEE);
		}
		FHIKGFDJGEH = NAMGMBINHDH.get_Item(JFDBEBMJNEE);
		KFGFMMLDGGE.KJKHOEOBEPE(FHIKGFDJGEH == HKKMPBNDJIH.Party);
		AJICGEMDODC.KJKHOEOBEPE(FHIKGFDJGEH == HKKMPBNDJIH.MultiPerson);
		ECGHPEIAMDG.KJKHOEOBEPE(FHIKGFDJGEH == HKKMPBNDJIH.Care);
		if (FHIKGFDJGEH != HKKMPBNDJIH.MultiPerson)
		{
			HFFMMMDNIBG?.PCJBBBLLILO();
		}
		if (FHIKGFDJGEH == HKKMPBNDJIH.Care)
		{
			ALGAKLCNCIA?.PCJBBBLLILO();
		}
		if (FHIKGFDJGEH == HKKMPBNDJIH.MultiPerson)
		{
			if (HFFMMMDNIBG == null)
			{
				HFFMMMDNIBG = new OPOMCMGFNAK(AJICGEMDODC);
			}
			HFFMMMDNIBG.IPPHGLHMOEI();
		}
		else if (FHIKGFDJGEH == HKKMPBNDJIH.Care)
		{
			if (ALGAKLCNCIA == null)
			{
				ALGAKLCNCIA = new MKDKAPIMLHM(ECGHPEIAMDG);
			}
			ALGAKLCNCIA.IPPHGLHMOEI();
		}
	}

	public static bool BDHAHJPBOBF()
	{
		LKPKEOCIFAI.EBBBJOHEIII.ForcePreLoadAll();
		foreach (PGHHLLCJJJH item in LKPKEOCIFAI.EBBBJOHEIII.GetList().Where((PGHHLLCJJJH partyData) =>
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(partyData.OBEPKIONOOC);
			return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.PJGLDKEOBNI;
		}))
		{
			if (CKGLMFKGFCO(item.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	private void OEOPMDLNFED(GameObject PJIBLJBPEAO)
	{
		PGHHLLCJJJH pGHHLLCJJJH = HDIOLKOFDFM.get_Item(NKNKCKNBOAA);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyPlotPanel, new DNHBOFKLGFI.KODFCGLLJDL(pGHHLLCJJJH.IHCHOJFOAAJ));
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MFJPDBEEAAO(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < HDIOLKOFDFM.Count && OIAPNLFMIFI.DMLAAAJAFLL is NPELFJPPGIC nPELFJPPGIC)
		{
			PGHHLLCJJJH dBFNPPNBMAB = HDIOLKOFDFM.get_Item(JFDBEBMJNEE);
			nPELFJPPGIC.PKBKGFGNFBL(JFDBEBMJNEE, dBFNPPNBMAB, CFHIPHDPNFF);
			nPELFJPPGIC.NKKEJDKGIKJ(JFDBEBMJNEE == NKNKCKNBOAA);
		}
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		PGHHLLCJJJH pGHHLLCJJJH = HDIOLKOFDFM.get_Item(NKNKCKNBOAA);
		Singleton<ELCLECKEIGP>.Instance.LLNIFLLHDHH(pGHHLLCJJJH.IHCHOJFOAAJ);
	}

	public static void KGODOKHDMEE(uint PKKBGPMCCOA)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("LobbyPartyAlEnter_" + PKKBGPMCCOA, 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/PartyPlotEntrance/Party");
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		NPELFJPPGIC iMBDBDFDNLH = new NPELFJPPGIC(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void IKNJCFGJNKD()
	{
		if (PMLBDLGIFAE != null)
		{
			PMLBDLGIFAE?.OFCHJEBIIKP();
		}
		PMLBDLGIFAE = null;
		PMLBDLGIFAE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			PGHHLLCJJJH pGHHLLCJJJH = HDIOLKOFDFM.get_Item(NKNKCKNBOAA);
			if (pGHHLLCJJJH == null || JEPLCIEJPFF == null)
			{
				if (PMLBDLGIFAE != null)
				{
					PMLBDLGIFAE?.OFCHJEBIIKP();
				}
				PMLBDLGIFAE = null;
			}
			else
			{
				INFPEFNEJMB iNFPEFNEJMB = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(pGHHLLCJJJH.IHCHOJFOAAJ);
				if (iNFPEFNEJMB != null)
				{
					JEPLCIEJPFF.transform.parent.KJKHOEOBEPE(iNFPEFNEJMB.FHCNEMIIKKN && Singleton<NFEBLKDCHJI>.Instance.OAEIBMFIPKK(pGHHLLCJJJH.IHCHOJFOAAJ).Count > 0);
				}
				else
				{
					JEPLCIEJPFF.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
		}, null, -1);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NKMKAMAAGBN();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(CNGKLLAMINE).onClick = OEOPMDLNFED;
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK).onClick = DHKANLEIBBF;
		ButtonEventTriggerListener.GMBACJEEACH(JEPLCIEJPFF).onClick = PPPODDKFIIB;
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DStart, MFJPDBEEAAO);
		MKFMPMFFOLA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		SuperGridScrollerController aCMHOLFIKCH = ACMHOLFIKCH;
		aCMHOLFIKCH.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(aCMHOLFIKCH.FNDPOPNPFMI, new Action<LoopGridViewItem>(IMEGMNLEKDE));
		SuperGridScrollerController aCMHOLFIKCH2 = ACMHOLFIKCH;
		aCMHOLFIKCH2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(aCMHOLFIKCH2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
		LKPKEOCIFAI.EBBBJOHEIII.ForcePreLoadAll();
		HDIOLKOFDFM = LKPKEOCIFAI.EBBBJOHEIII.GetList();
		HDIOLKOFDFM = HDIOLKOFDFM.Where((PGHHLLCJJJH partyData) =>
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(partyData.OBEPKIONOOC);
			return dataById != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.PJGLDKEOBNI;
		}).OrderByDescending((PGHHLLCJJJH partyData) =>
		{
			INFPEFNEJMB iNFPEFNEJMB = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(partyData.IHCHOJFOAAJ);
			bool item = iNFPEFNEJMB?.FHCNEMIIKKN ?? false;
			bool item2 = iNFPEFNEJMB?.DNGDKJONIMN() ?? false;
			return (isCurActivity: item, isComplete: item2);
		}).ThenByDescending((PGHHLLCJJJH partyData) => partyData.IHCHOJFOAAJ)
			.ToList();
		ACMHOLFIKCH.NDHGHLJMJKB = HDIOLKOFDFM.Count;
		ACMHOLFIKCH.OOBMAFNFHCM();
		NKNKCKNBOAA = 0;
		if (HDIOLKOFDFM.Count > 0)
		{
			MNCFPNJMNFI();
		}
		ODKIEMGCDBB(0);
	}

	private void KHPDNKIENDA()
	{
		HFFMMMDNIBG?.PCJBBBLLILO();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (PMLBDLGIFAE != null)
		{
			PMLBDLGIFAE?.OFCHJEBIIKP();
		}
		PMLBDLGIFAE = null;
		OBBAHOMKLNP();
	}

	public static bool CKGLMFKGFCO(uint PKKBGPMCCOA)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("LobbyPartyAlEnter_" + PKKBGPMCCOA, 0) == 0;
	}

	public GLJLMPLKPEK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as BEAKDACNHBE;
	}
}
