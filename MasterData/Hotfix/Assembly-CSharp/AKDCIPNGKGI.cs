using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AKDCIPNGKGI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NIIKLGOMHDA
	{
		public uint LOFLACBIOLH;

		public ADKKOFDHNJG GFHNAHCPKBN;

		public bool ANIGFJEMAFD;

		public uint LLHOLOLDGHL;

		public NIIKLGOMHDA(uint KELLJMLLFPK, ADKKOFDHNJG DMOLFPGOGGI)
		{
			LOFLACBIOLH = KELLJMLLFPK;
			GFHNAHCPKBN = DMOLFPGOGGI;
			ANIGFJEMAFD = true;
			LLHOLOLDGHL = 5u;
			if (KELLJMLLFPK == 0)
			{
				return;
			}
			switch (DMOLFPGOGGI)
			{
			case ADKKOFDHNJG.LobbyAvatarGun:
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(KELLJMLLFPK);
				ANIGFJEMAFD = eOICOPLMKAL != null;
				if (ANIGFJEMAFD)
				{
					LLHOLOLDGHL = (uint)eOICOPLMKAL.LLHOLOLDGHL;
				}
				else
				{
					LLHOLOLDGHL = (uint)(Singleton<JPNCPBHPNLA>.Instance.EDIDLJDOPMF(KELLJMLLFPK)?.LLHOLOLDGHL ?? 0);
				}
				break;
			}
			case ADKKOFDHNJG.LobbyAvatarNpc:
				ANIGFJEMAFD = Singleton<ELCLECKEIGP>.Instance.EEGBBGEJJCL(KELLJMLLFPK);
				LLHOLOLDGHL = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(KELLJMLLFPK)?.LLHOLOLDGHL ?? 0;
				break;
			}
		}
	}

	private List<LEBHIFNFPCK> KJGOBAGNBMJ = new List<LEBHIFNFPCK>();

	private LEBHIFNFPCK NLAIIEPMNNH;

	private FNIEOLIBBKI ELNFFLLBGJN;

	private bool GFEGEPGDLEB;

	private List<NIIKLGOMHDA> AMCDACNJMOM = new List<NIIKLGOMHDA>();

	private LNHECHIEIEM KPOLOLBHBGI;

	private NIIKLGOMHDA CDOJBHHNOIF;

	private List<AFLDDPJFLJD> CEOGBHEEMAP = new List<AFLDDPJFLJD>();

	private List<BNOBLHEGPIF> CAMBCOOILBI = new List<BNOBLHEGPIF>();

	private BNOBLHEGPIF OCPLPJJPBNE;

	private const int HGDFAEIOJAJ = 9;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController DHFELOPCHBM;

	private Button AHPKDCHMMLK;

	private RectTransform ELOACBFFLGO;

	private ScrollListChild PJELKAAHGML;

	private RectTransform BPEMOAPOIEE;

	private RectTransform MOKJDOFHKNM;

	private ScrollListChild FAALMOIFKAC;

	private AutoScrollFade DGCBHFJCAIB;

	private RectTransform LCJBOPKNICI;

	private Button GLPJIOOPPGJ;

	[CompilerGenerated]
	private void LKAKIHDKKBO(bool OPBFALBBDNO)
	{
		if (OPBFALBBDNO)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(803005));
			BJJMJLDCFCH();
			DGCBHFJCAIB.JIIOAIEHLDE();
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	private void EHBFICGNFFB(LNHECHIEIEM OIAPNLFMIFI)
	{
		if (!OIAPNLFMIFI.FJFJHNBDGDA.ANIGFJEMAFD)
		{
			if (OIAPNLFMIFI.FJFJHNBDGDA.GFHNAHCPKBN == ADKKOFDHNJG.LobbyAvatarNpc)
			{
				FKMNILKEKEL dataById = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(OIAPNLFMIFI.FJFJHNBDGDA.LOFLACBIOLH);
				PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(dataById.ALIEKLKFKJL).BFMLOLHOLPC.EFBNCCHMFCE);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(801904));
			}
			return;
		}
		if (KPOLOLBHBGI != null)
		{
			KPOLOLBHBGI.PBAPOINLKED(AEGBDPPNNHC: false);
		}
		KPOLOLBHBGI = OIAPNLFMIFI;
		KPOLOLBHBGI.PBAPOINLKED(AEGBDPPNNHC: true);
		CDOJBHHNOIF = OIAPNLFMIFI.FJFJHNBDGDA;
		uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.KMAMEEAPIGE();
		ELOACBFFLGO.KJKHOEOBEPE(num == OIAPNLFMIFI.FJFJHNBDGDA.LOFLACBIOLH);
		AHPKDCHMMLK.transform.parent.KJKHOEOBEPE(num != OIAPNLFMIFI.FJFJHNBDGDA.LOFLACBIOLH);
	}

	[CompilerGenerated]
	private void BOBFIGHDJJP(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ALIIMEMECCM(0u, (GameObject PJIBLJBPEAO) =>
			{
				PGCDAOHKLNO();
			}, NINHIAKHIOK: true, 0u, LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO);
		}
	}

	[CompilerGenerated]
	private void JLANHMLFMND(GameObject PJIBLJBPEAO)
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

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000f: Not a type handle*/;
	}

	private void ENGHDGCNDDG()
	{
		foreach (LEBHIFNFPCK item in KJGOBAGNBMJ)
		{
			if (item.CJJHEKHEBLB == FNIEOLIBBKI.ChangeClothes)
			{
				bool cGHGLMCGGEN = Singleton<ELCLECKEIGP>.Instance.MJFBAPPCGKG();
				item.MKHOMKGKKHK(cGHGLMCGGEN);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.KMAMEEAPIGE() == 0 && Singleton<ELCLECKEIGP>.Instance.AOCELBLBPCF())
		{
			Singleton<ELCLECKEIGP>.Instance.JBGOINHDFMM(LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO, ADKKOFDHNJG.LobbyAvatarNpc, (int JDDALMNFPKL) =>
			{
				if (JDDALMNFPKL == -1000001)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ALIIMEMECCM(0u, (GameObject PJIBLJBPEAO) =>
					{
						PGCDAOHKLNO();
					}, NINHIAKHIOK: true, 0u, LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO);
				}
			});
		}
		else
		{
			PGCDAOHKLNO();
		}
	}

	private void KCJKENPJPPO()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		switch (ELNFFLLBGJN)
		{
		case FNIEOLIBBKI.SimulateGun:
			if (CDOJBHHNOIF == null)
			{
				break;
			}
			Singleton<ELCLECKEIGP>.Instance.JBGOINHDFMM(CDOJBHHNOIF.LOFLACBIOLH, CDOJBHHNOIF.GFHNAHCPKBN, (int JDDALMNFPKL) =>
			{
				if (JDDALMNFPKL == -1000001)
				{
					if (CDOJBHHNOIF.GFHNAHCPKBN == ADKKOFDHNJG.LobbyAvatarGun)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ALIIMEMECCM(CDOJBHHNOIF.LOFLACBIOLH, (GameObject PJIBLJBPEAO) =>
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
					else if (CDOJBHHNOIF.GFHNAHCPKBN == ADKKOFDHNJG.LobbyAvatarNpc)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ALIIMEMECCM(0u, (GameObject PJIBLJBPEAO) =>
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
						}, NINHIAKHIOK: true, 0u, CDOJBHHNOIF.LOFLACBIOLH);
					}
				}
			});
			break;
		case FNIEOLIBBKI.ChangeClothes:
			if (OCPLPJJPBNE == null)
			{
				break;
			}
			Singleton<ELCLECKEIGP>.Instance.PEADKGCPBHD(OCPLPJJPBNE.IMGOHLBEKFF.NFNNCOGKONI, (int JDDALMNFPKL) =>
			{
				if (JDDALMNFPKL == -1000001)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HGPOOODPEKF(OCPLPJJPBNE.IMGOHLBEKFF.NFNNCOGKONI, (bool OPBFALBBDNO) =>
					{
						if (OPBFALBBDNO)
						{
							PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(803005));
							BJJMJLDCFCH();
							DGCBHFJCAIB.JIIOAIEHLDE();
						}
						else
						{
							OBBAHOMKLNP();
						}
					});
				}
			});
			break;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		DHFELOPCHBM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChList");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		ELOACBFFLGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Now");
		PJELKAAHGML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabBtn");
		BPEMOAPOIEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChList");
		MOKJDOFHKNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrSkinList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (BNOBLHEGPIF item in CAMBCOOILBI)
		{
			item.MHEEICBDOEE();
		}
		CAMBCOOILBI.Clear();
	}

	public AKDCIPNGKGI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is FNIEOLIBBKI)
		{
			ELNFFLLBGJN = (FNIEOLIBBKI)BLBAOLKJKLI.CEGOMBCLFEM;
		}
		GFEGEPGDLEB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is bool gFEGEPGDLEB)
		{
			GFEGEPGDLEB = gFEGEPGDLEB;
		}
		if (GFEGEPGDLEB)
		{
			ELNFFLLBGJN = FNIEOLIBBKI.ChangeClothes;
		}
		if (!HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.LobbyCommanderClothes) || Singleton<ELCLECKEIGP>.Instance.AOCELBLBPCF())
		{
			GFEGEPGDLEB = true;
			ELNFFLLBGJN = FNIEOLIBBKI.SimulateGun;
		}
	}

	[CompilerGenerated]
	private void JLLDOFFMACN(GameObject PJIBLJBPEAO)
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

	[CompilerGenerated]
	private void AMDEJCDBFMG(GameObject PJIBLJBPEAO)
	{
		PGCDAOHKLNO();
	}

	private void CHKDBILLCIM()
	{
		CEOGBHEEMAP.Clear();
		LKPKEOCIFAI.MINKPNHIEAA.ForcePreLoadAll();
		foreach (AFLDDPJFLJD item in LKPKEOCIFAI.MINKPNHIEAA.GetList())
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item.NFNNCOGKONI, HOMJKCMHFCE.AMIMOHLAOML.LobbyCommanderClothesId))
			{
				CEOGBHEEMAP.Add(item);
			}
		}
		CEOGBHEEMAP.Sort((AFLDDPJFLJD a, AFLDDPJFLJD b) =>
		{
			bool flag = a.CICBJAGANKJ == 0 || Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.LobbyCommanderClothes.GetHashCode(), a.CICBJAGANKJ) > 0;
			bool flag2 = b.CICBJAGANKJ == 0 || Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.LobbyCommanderClothes.GetHashCode(), b.CICBJAGANKJ) > 0;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			if (a.CJNEODFGAGP != b.CJNEODFGAGP)
			{
				if (a.CJNEODFGAGP >= b.CJNEODFGAGP)
				{
					return 1;
				}
				return -1;
			}
			return (a.NFNNCOGKONI >= b.NFNNCOGKONI) ? 1 : (-1);
		});
	}

	[CompilerGenerated]
	private void GGAGJJCJMKD(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL != -1000001)
		{
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HGPOOODPEKF(OCPLPJJPBNE.IMGOHLBEKFF.NFNNCOGKONI, (bool OPBFALBBDNO) =>
		{
			if (OPBFALBBDNO)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(803005));
				BJJMJLDCFCH();
				DGCBHFJCAIB.JIIOAIEHLDE();
			}
			else
			{
				OBBAHOMKLNP();
			}
		});
	}

	[CompilerGenerated]
	private void HHAKECMPFEN(GameObject PJIBLJBPEAO)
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

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		LNHECHIEIEM lNHECHIEIEM = OIAPNLFMIFI.DMLAAAJAFLL as LNHECHIEIEM;
		lNHECHIEIEM.FKBMECLHLNP(AMCDACNJMOM.get_Item(JFDBEBMJNEE), EHBFICGNFFB);
		uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.KMAMEEAPIGE();
		if (AMCDACNJMOM.get_Item(JFDBEBMJNEE).LOFLACBIOLH == num)
		{
			EHBFICGNFFB(lNHECHIEIEM);
		}
	}

	private void BJJMJLDCFCH()
	{
		foreach (BNOBLHEGPIF item in CAMBCOOILBI)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		int num = ((CEOGBHEEMAP.Count < 9) ? 9 : CEOGBHEEMAP.Count);
		for (int i = 0; i < num; i++)
		{
			BNOBLHEGPIF bNOBLHEGPIF;
			if (i < CAMBCOOILBI.Count)
			{
				bNOBLHEGPIF = CAMBCOOILBI.get_Item(i);
			}
			else
			{
				bNOBLHEGPIF = new BNOBLHEGPIF(FAALMOIFKAC.GHHMGPGKEBD());
				CAMBCOOILBI.Add(bNOBLHEGPIF);
			}
			bNOBLHEGPIF.PKBKGFGNFBL((i < CEOGBHEEMAP.Count) ? CEOGBHEEMAP.get_Item(i) : null, PPLNFIIFLHP);
			bNOBLHEGPIF.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		DGCBHFJCAIB.BPPOJBOJODO();
		uint num2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MBNJNCHOOPF();
		foreach (BNOBLHEGPIF item2 in CAMBCOOILBI)
		{
			if (item2.IMGOHLBEKFF.NFNNCOGKONI == num2)
			{
				PPLNFIIFLHP(item2);
				break;
			}
		}
	}

	private void HNCAGCBCKOL(FNIEOLIBBKI GGFKMNJJDLE)
	{
		if (NLAIIEPMNNH != null)
		{
			NLAIIEPMNNH.GPKHFHEANKG(GFDABLKFBKG: false);
		}
		NLAIIEPMNNH = KJGOBAGNBMJ.get_Item((int)GGFKMNJJDLE);
		NLAIIEPMNNH.GPKHFHEANKG(GFDABLKFBKG: true);
		ELNFFLLBGJN = GGFKMNJJDLE;
		if (ELNFFLLBGJN == FNIEOLIBBKI.SimulateGun)
		{
			AGDMGKAIDJN();
			BPEMOAPOIEE.KJKHOEOBEPE(JLDANEKNAAH: true);
			MOKJDOFHKNM.KJKHOEOBEPE(JLDANEKNAAH: false);
			LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: true);
			foreach (BNOBLHEGPIF item in CAMBCOOILBI)
			{
				item.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			DHFELOPCHBM.NDHGHLJMJKB = AMCDACNJMOM.Count;
			DHFELOPCHBM.OOBMAFNFHCM();
		}
		else if (ELNFFLLBGJN == FNIEOLIBBKI.ChangeClothes)
		{
			CHKDBILLCIM();
			DHFELOPCHBM.NDHGHLJMJKB = 0;
			BPEMOAPOIEE.KJKHOEOBEPE(JLDANEKNAAH: false);
			MOKJDOFHKNM.KJKHOEOBEPE(JLDANEKNAAH: true);
			LCJBOPKNICI.KJKHOEOBEPE(JLDANEKNAAH: false);
			BJJMJLDCFCH();
		}
	}

	[CompilerGenerated]
	private void BCDOALMEMDO(GameObject PJIBLJBPEAO)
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

	private void AGDMGKAIDJN()
	{
		AMCDACNJMOM.Clear();
		Singleton<JPNCPBHPNLA>.Instance.KEALDINMFGC().ForEach((PCODPEIDJAH KHPNDKKKENF) =>
		{
			if (Singleton<ELCLECKEIGP>.Instance.HMCJJLOLKJD(KHPNDKKKENF.IHCHOJFOAAJ))
			{
				AMCDACNJMOM.Add(new NIIKLGOMHDA(KHPNDKKKENF.IHCHOJFOAAJ, ADKKOFDHNJG.LobbyAvatarGun));
			}
		});
		LKPKEOCIFAI.EDNMADKKMCG.ForcePreLoadAll();
		foreach (FKMNILKEKEL item in LKPKEOCIFAI.EDNMADKKMCG.GetList())
		{
			if (item.GEGJFFENGFG && HOMJKCMHFCE.LCKCNCHCODK(item.CEIHHNFIKJP, HOMJKCMHFCE.AMIMOHLAOML.LobbyNpcControl))
			{
				AMCDACNJMOM.Add(new NIIKLGOMHDA(item.CEIHHNFIKJP, ADKKOFDHNJG.LobbyAvatarNpc));
			}
		}
		AMCDACNJMOM.Sort((NIIKLGOMHDA a, NIIKLGOMHDA b) =>
		{
			if (a.ANIGFJEMAFD != b.ANIGFJEMAFD)
			{
				if (!a.ANIGFJEMAFD)
				{
					return 1;
				}
				return -1;
			}
			if (a.GFHNAHCPKBN != b.GFHNAHCPKBN)
			{
				if (a.GFHNAHCPKBN <= b.GFHNAHCPKBN)
				{
					return 1;
				}
				return -1;
			}
			if (a.LLHOLOLDGHL != b.LLHOLOLDGHL)
			{
				if (a.LLHOLOLDGHL <= b.LLHOLOLDGHL)
				{
					return 1;
				}
				return -1;
			}
			return (a.LOFLACBIOLH >= b.LOFLACBIOLH) ? 1 : (-1);
		});
		if (!Singleton<ELCLECKEIGP>.Instance.AOCELBLBPCF())
		{
			AMCDACNJMOM.Insert(0, new NIIKLGOMHDA(0u, ADKKOFDHNJG.LobbyAvatarGun));
		}
	}

	[CompilerGenerated]
	private void PFLMMOEOAEK(GameObject PJIBLJBPEAO)
	{
		KCJKENPJPPO();
	}

	[CompilerGenerated]
	private void ILGLJDPHMIJ(PCODPEIDJAH KHPNDKKKENF)
	{
		if (Singleton<ELCLECKEIGP>.Instance.HMCJJLOLKJD(KHPNDKKKENF.IHCHOJFOAAJ))
		{
			AMCDACNJMOM.Add(new NIIKLGOMHDA(KHPNDKKKENF.IHCHOJFOAAJ, ADKKOFDHNJG.LobbyAvatarGun));
		}
	}

	[CompilerGenerated]
	private void DEFPGANDKMO(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL != -1000001)
		{
			return;
		}
		if (CDOJBHHNOIF.GFHNAHCPKBN == ADKKOFDHNJG.LobbyAvatarGun)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ALIIMEMECCM(CDOJBHHNOIF.LOFLACBIOLH, (GameObject PJIBLJBPEAO) =>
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
			if (CDOJBHHNOIF.GFHNAHCPKBN != ADKKOFDHNJG.LobbyAvatarNpc)
			{
				return;
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ALIIMEMECCM(0u, (GameObject PJIBLJBPEAO) =>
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
			}, NINHIAKHIOK: true, 0u, CDOJBHHNOIF.LOFLACBIOLH);
		}
	}

	private void PGCDAOHKLNO()
	{
		int num = ((!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyCommanderClothes)) ? 1 : 2);
		foreach (LEBHIFNFPCK item in KJGOBAGNBMJ)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < num; i++)
		{
			LEBHIFNFPCK lEBHIFNFPCK;
			if (i < KJGOBAGNBMJ.Count)
			{
				lEBHIFNFPCK = KJGOBAGNBMJ.get_Item(i);
			}
			else
			{
				lEBHIFNFPCK = new LEBHIFNFPCK(PJELKAAHGML.GHHMGPGKEBD());
				KJGOBAGNBMJ.Add(lEBHIFNFPCK);
			}
			lEBHIFNFPCK.PKBKGFGNFBL((FNIEOLIBBKI)i, HNCAGCBCKOL);
			lEBHIFNFPCK.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		HNCAGCBCKOL(ELNFFLLBGJN);
		ENGHDGCNDDG();
		PJELKAAHGML.KJKHOEOBEPE(!GFEGEPGDLEB);
	}

	[CompilerGenerated]
	private void FALMBBHOANE(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		Singleton<FBMILMFLJFI>.Instance.ICBOHJPBEPC(107u, 10710u, KLDJMLMACHB.SkinChange);
		Singleton<ELCLECKEIGP>.Instance.BPOJOHHOHOE = true;
	}

	private void EAIELJDFLDI()
	{
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		MDOKDHOMPNJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		AHPKDCHMMLK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			KCJKENPJPPO();
		});
		GLPJIOOPPGJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OBBAHOMKLNP();
			Singleton<FBMILMFLJFI>.Instance.ICBOHJPBEPC(107u, 10710u, KLDJMLMACHB.SkinChange);
			Singleton<ELCLECKEIGP>.Instance.BPOJOHHOHOE = true;
		});
		DHFELOPCHBM.FNDPOPNPFMI = KFPHNKPNIPP;
		DHFELOPCHBM.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void PPLNFIIFLHP(BNOBLHEGPIF OIAPNLFMIFI)
	{
		if (OCPLPJJPBNE != null)
		{
			OCPLPJJPBNE.OnSelect(GFDABLKFBKG: false);
		}
		OCPLPJJPBNE = OIAPNLFMIFI;
		OCPLPJJPBNE.OnSelect(GFDABLKFBKG: true);
		OCPLPJJPBNE.KOLLOHEBLOO(IEDFNEGOLPB: false);
		ENGHDGCNDDG();
		uint num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MBNJNCHOOPF();
		ELOACBFFLGO.KJKHOEOBEPE(num == OIAPNLFMIFI.IMGOHLBEKFF.NFNNCOGKONI);
		AHPKDCHMMLK.transform.parent.KJKHOEOBEPE(num != OIAPNLFMIFI.IMGOHLBEKFF.NFNNCOGKONI);
	}
}
