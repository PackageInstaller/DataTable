using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLBCLBBBJPB
{
	private AOCNCHBALPK FMLLEMBLDKL;

	private List<KGMCKCGNLHH> EKJLKAFCHGL;

	private List<CFNIDHGNAPI> KLCBNCGKNPH = new List<CFNIDHGNAPI>();

	private AJKNCHEJGEA FLJLLILPOHI;

	private float FMKCIFKKBCA = 3f;

	private bool BMEINEOPFBJ;

	private long OCFEEOEPOME = long.MaxValue;

	private bool NDHAPAGIINA;

	private EMFFNKCBGJB PJFFJNOPMNC;

	private List<CFNIDHGNAPI> NDMKMKOIIAN = new List<CFNIDHGNAPI>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text AINPMEKJEKG;

	private GFButton FFMKONOGMHJ;

	private ScrollListChild AHMOFOEOPHH;

	private RectTransform DBMEFEAIKOF;

	private Image GCLAMIDCKEG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void DMAKPDFODJP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
		{
			return;
		}
		INFPEFNEJMB iNFPEFNEJMB = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ;
		if (iNFPEFNEJMB == null)
		{
			return;
		}
		if (iNFPEFNEJMB.DNGDKJONIMN())
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
			{
				MDPHBEDHNFI.text = iNFPEFNEJMB.NAHEPDAHGII.LOFOELMBDBM.EFBNCCHMFCE;
				string pPLJJKBFGDO = "Lobby_Inter_" + iNFPEFNEJMB.NAHEPDAHGII.DJHKCIMONGH + "_M";
				GCLAMIDCKEG.sprite = APCFNMEIDEM.PLFANNNABBO(pPLJJKBFGDO);
			}
			DBMEFEAIKOF.KJKHOEOBEPE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party);
			foreach (CFNIDHGNAPI item in KLCBNCGKNPH)
			{
				item.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			CFNIDHGNAPI cFNIDHGNAPI = null;
			if (KLCBNCGKNPH.Count <= 0)
			{
				cFNIDHGNAPI = new CFNIDHGNAPI(AHMOFOEOPHH.GHHMGPGKEBD());
				KLCBNCGKNPH.Add(cFNIDHGNAPI);
			}
			else
			{
				cFNIDHGNAPI = KLCBNCGKNPH.get_Item(0);
			}
			NDHAPAGIINA = true;
			string eFBNCCHMFCE = HOMJKCMHFCE.OEFJKLGKDEC(802043);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
			{
				eFBNCCHMFCE = HOMJKCMHFCE.OEFJKLGKDEC(802703);
			}
			cFNIDHGNAPI.MEGBENKDIPG(eFBNCCHMFCE);
			return;
		}
		foreach (AOCNCHBALPK value in Singleton<ELCLECKEIGP>.Instance.LDODNLOMBNL.Values)
		{
			if (value.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.Locked && value.GLLPFMAIMAG < OCFEEOEPOME)
			{
				OCFEEOEPOME = value.GLLPFMAIMAG;
			}
		}
		if (OCFEEOEPOME <= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			return;
		}
		FMLLEMBLDKL = null;
		EKJLKAFCHGL = null;
		BMEINEOPFBJ = true;
		INFPEFNEJMB jCOMFDOMCBJ = Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			MDPHBEDHNFI.text = jCOMFDOMCBJ.NAHEPDAHGII.LOFOELMBDBM.EFBNCCHMFCE;
		}
		DBMEFEAIKOF.KJKHOEOBEPE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party);
		foreach (CFNIDHGNAPI item2 in KLCBNCGKNPH)
		{
			item2.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		CFNIDHGNAPI cFNIDHGNAPI2 = null;
		if (KLCBNCGKNPH.Count <= 0)
		{
			cFNIDHGNAPI2 = new CFNIDHGNAPI(AHMOFOEOPHH.GHHMGPGKEBD());
			KLCBNCGKNPH.Add(cFNIDHGNAPI2);
		}
		else
		{
			cFNIDHGNAPI2 = KLCBNCGKNPH.get_Item(0);
		}
		string pPLJJKBFGDO2 = "Lobby_Inter_" + iNFPEFNEJMB.NAHEPDAHGII.DJHKCIMONGH + "_M";
		GCLAMIDCKEG.sprite = APCFNMEIDEM.PLFANNNABBO(pPLJJKBFGDO2);
		cFNIDHGNAPI2.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(802033, NJLJGIPKOMP.DPNHHMCGAOC(OCFEEOEPOME)));
		DBMEFEAIKOF.KJKHOEOBEPE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party);
	}

	private void BGEGJEIFHDF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FLJLLILPOHI?.OFCHJEBIIKP();
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		foreach (CFNIDHGNAPI item in KLCBNCGKNPH)
		{
			if (item.BGMIMEHDPNK.OMLLHNECHED == num)
			{
				item.JNPEHNHCKML();
				break;
			}
		}
		FLJLLILPOHI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(FMKCIFKKBCA, (object BPHHALPPCME) =>
		{
			bool flag = true;
			bool flag2 = false;
			foreach (CFNIDHGNAPI item2 in KLCBNCGKNPH)
			{
				if (item2.BGMIMEHDPNK.PFHPKCEANMK != KGMCKCGNLHH.LJHICHKABBF.Completed)
				{
					flag = false;
				}
				if (item2.BGMIMEHDPNK.FKOJLNCAIDB())
				{
					flag2 = true;
				}
			}
			if (flag && !flag2 && !NDHAPAGIINA)
			{
				PKBKGFGNFBL();
				FJAJLKFGFEF();
			}
		});
	}

	public void MHEEICBDOEE()
	{
		if (PJFFJNOPMNC == EMFFNKCBGJB.Quest)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyNodeFinish, BGEGJEIFHDF);
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyNodeUpdate, NENGHJGMEBE);
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartySectionFinish, DMAKPDFODJP);
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartySectionStart, GFADMCJABBG);
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyStartEntrance, KFEJFBPBEBC);
			FLJLLILPOHI?.OFCHJEBIIKP();
		}
	}

	public void LKOLLIOIEBI()
	{
		if (PJFFJNOPMNC == EMFFNKCBGJB.Quest && BMEINEOPFBJ && KLCBNCGKNPH != null && KLCBNCGKNPH.Count > 0)
		{
			KLCBNCGKNPH.get_Item(0).MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(802033, NJLJGIPKOMP.DPNHHMCGAOC(OCFEEOEPOME)));
			DBMEFEAIKOF.KJKHOEOBEPE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party);
			if (OCFEEOEPOME < DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
			{
				BMEINEOPFBJ = false;
				Singleton<ELCLECKEIGP>.Instance.FGIHGLLAOEC();
			}
		}
	}

	[CompilerGenerated]
	private void MFDHFNCGPNA(object BPHHALPPCME)
	{
		bool flag = true;
		bool flag2 = false;
		foreach (CFNIDHGNAPI item in KLCBNCGKNPH)
		{
			if (item.BGMIMEHDPNK.PFHPKCEANMK != KGMCKCGNLHH.LJHICHKABBF.Completed)
			{
				flag = false;
			}
			if (item.BGMIMEHDPNK.FKOJLNCAIDB())
			{
				flag2 = true;
			}
		}
		if (flag && !flag2 && !NDHAPAGIINA)
		{
			PKBKGFGNFBL();
			FJAJLKFGFEF();
		}
	}

	private void NENGHJGMEBE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PKBKGFGNFBL();
		FJAJLKFGFEF();
	}

	public void KJEPNMEBJOI()
	{
		PJFFJNOPMNC = EMFFNKCBGJB.Quest;
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyNodeFinish, BGEGJEIFHDF);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyNodeUpdate, NENGHJGMEBE);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartySectionFinish, DMAKPDFODJP);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartySectionStart, GFADMCJABBG);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyStartEntrance, KFEJFBPBEBC);
		MDPHBEDHNFI.text = "";
		FFMKONOGMHJ.HNHNMLLJGOI(LFOBCGNGCPB);
		DBMEFEAIKOF.KJKHOEOBEPE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party);
		if (Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA() == 0 || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode != LINLGPJHBJL.Normal)
		{
			return;
		}
		INFPEFNEJMB iNFPEFNEJMB = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA());
		MDPHBEDHNFI.text = iNFPEFNEJMB.NAHEPDAHGII.LOFOELMBDBM.EFBNCCHMFCE;
		string pPLJJKBFGDO = "Lobby_Inter_" + iNFPEFNEJMB.NAHEPDAHGII.DJHKCIMONGH + "_M";
		GCLAMIDCKEG.sprite = APCFNMEIDEM.PLFANNNABBO(pPLJJKBFGDO);
		foreach (CFNIDHGNAPI item in KLCBNCGKNPH)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		CFNIDHGNAPI cFNIDHGNAPI = null;
		if (KLCBNCGKNPH.Count <= 0)
		{
			cFNIDHGNAPI = new CFNIDHGNAPI(AHMOFOEOPHH.GHHMGPGKEBD());
			KLCBNCGKNPH.Add(cFNIDHGNAPI);
		}
		else
		{
			cFNIDHGNAPI = KLCBNCGKNPH.get_Item(0);
		}
		cFNIDHGNAPI.MEGBENKDIPG(HOMJKCMHFCE.OEFJKLGKDEC(802039));
		DBMEFEAIKOF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void KFEJFBPBEBC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.GOIMCNGCGPJ == null && (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.KBCNPIGHKIF == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.KBCNPIGHKIF.Count <= 0))
		{
			DMAKPDFODJP(DKMPBDOFJNA);
		}
	}

	private void PKBKGFGNFBL()
	{
		FMLLEMBLDKL = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.GOIMCNGCGPJ;
		EKJLKAFCHGL = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.KBCNPIGHKIF;
	}

	private void GFADMCJABBG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		BMEINEOPFBJ = false;
		OCFEEOEPOME = long.MaxValue;
	}

	public LLBCLBBBJPB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		AINPMEKJEKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title_1");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		AHMOFOEOPHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Target");
		DBMEFEAIKOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReturn");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	private void FJAJLKFGFEF()
	{
		if (FMLLEMBLDKL == null || EKJLKAFCHGL == null || EKJLKAFCHGL.Count <= 0)
		{
			DBMEFEAIKOF.KJKHOEOBEPE(JLDANEKNAAH: false);
			{
				foreach (CFNIDHGNAPI item in KLCBNCGKNPH)
				{
					item.AGHHMENBCAK(IDJOLHPECMD: false);
				}
				return;
			}
		}
		string pPLJJKBFGDO = "";
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			MDPHBEDHNFI.text = FMLLEMBLDKL.LFCEIDHJLBJ.IAIJNOLCJLE.EFBNCCHMFCE;
			PGHHLLCJJJH dataById = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(FMLLEMBLDKL.EKOGLCCPAPK);
			pPLJJKBFGDO = "Lobby_Inter_" + dataById.DJHKCIMONGH + "_M";
			DBMEFEAIKOF.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			MDPHBEDHNFI.text = FMLLEMBLDKL.AMKMKEOMPMN.PJBHCOIIBAN.EFBNCCHMFCE;
			pPLJJKBFGDO = "Lobby_Inter_AmoWish";
			DBMEFEAIKOF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GCLAMIDCKEG.sprite = APCFNMEIDEM.PLFANNNABBO(pPLJJKBFGDO);
		foreach (CFNIDHGNAPI item2 in KLCBNCGKNPH)
		{
			item2.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		if (EKJLKAFCHGL == null)
		{
			return;
		}
		for (int i = 0; i < EKJLKAFCHGL.Count; i++)
		{
			CFNIDHGNAPI cFNIDHGNAPI = null;
			if (i >= KLCBNCGKNPH.Count)
			{
				cFNIDHGNAPI = new CFNIDHGNAPI(AHMOFOEOPHH.GHHMGPGKEBD());
				KLCBNCGKNPH.Add(cFNIDHGNAPI);
			}
			else
			{
				cFNIDHGNAPI = KLCBNCGKNPH.get_Item(i);
			}
			cFNIDHGNAPI.PKBKGFGNFBL(i, EKJLKAFCHGL.get_Item(i));
		}
	}

	public void DADOOOFGKHD()
	{
		PJFFJNOPMNC = EMFFNKCBGJB.Cleanliness;
		FFMKONOGMHJ.interactable = false;
		DBMEFEAIKOF.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < NDMKMKOIIAN.Count; i++)
		{
			NDMKMKOIIAN.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		BPFLPEPFCEE mOJJDDMMIGE = Singleton<BKEHAFOPMIA>.Instance.MOJJDDMMIGE;
		if (mOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Vitality)
		{
			NNIAJFAHOHP dataById = LKPKEOCIFAI.LHPBCFMNOPJ.GetDataById(mOJJDDMMIGE.EGMMPPMFOHG);
			LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(dataById.ELICMKOKKFL);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.PLFANNNABBO("Lobby_Inter_DailyHeatTrace_L");
			MDPHBEDHNFI.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
			if (dataById.FDKMFJFIDEI.Count > 0)
			{
				if (NDMKMKOIIAN.Count <= 0)
				{
					NDMKMKOIIAN.Add(new CFNIDHGNAPI(AHMOFOEOPHH.GHHMGPGKEBD()));
				}
				NGGBAOMODNK dataById2 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(mOJJDDMMIGE.DNCPHADKJMG);
				NDMKMKOIIAN.get_Item(0).MEGBENKDIPG(dataById2.NAIMIILIFKG.EFBNCCHMFCE);
			}
		}
		else if (mOJJDDMMIGE.ONCCNADKNHO == EECCAIEJDDD.Cleanliness)
		{
			LKPKEOCIFAI.NMJJMGJINDK.GetDataById(mOJJDDMMIGE.EGMMPPMFOHG);
			GKCBAPJODHF dataById3 = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(mOJJDDMMIGE.OMLLHNECHED);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.PLFANNNABBO("Lobby_Inter_Durability_01_L");
			MDPHBEDHNFI.text = dataById3.DDHPKJBACAD.EFBNCCHMFCE;
			if (NDMKMKOIIAN.Count <= 0)
			{
				NDMKMKOIIAN.Add(new CFNIDHGNAPI(AHMOFOEOPHH.GHHMGPGKEBD()));
			}
			NDMKMKOIIAN.get_Item(0).MEGBENKDIPG(dataById3.JOGGGNAOGMD.EFBNCCHMFCE);
		}
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
		{
			PPHGMHJPLOG lCHDHKPOFMB = new PPHGMHJPLOG
			{
				BBADBPKMNDA = Singleton<BNCAOIBMLMO>.Instance.EHOAAJOFOMF,
				NHDBGMOPHDO = Singleton<BNCAOIBMLMO>.Instance.LOONMFJGDJG,
				PMHMCMEDFPD = true
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAmoWishLiushihPanel, lCHDHKPOFMB);
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			if (FMLLEMBLDKL != null && FMLLEMBLDKL.HKDJKMBBANP != AOCNCHBALPK.NNJBNKIHJJB.Completed)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyTargetDialog, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.MJBLFKOOPJB);
				return;
			}
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(802025);
			if (NDHAPAGIINA)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(802051);
			}
			else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(802026);
			}
			MessageBox.IDEHOODMEJI(Singleton<ELCLECKEIGP>.Instance.NBNCOCKNHGI, fCMKJABEDAA, () =>
			{
				Singleton<ELCLECKEIGP>.Instance.CBOBGFJBHFE();
			});
		}
		else if (Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA() != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyTargetDialog, Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA());
		}
	}
}
