using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KKLNCCCJJBF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PDBBMFDNDPI
	{
		public uint HADLJHNHFNC;

		public PDBBMFDNDPI(uint BBADBPKMNDA)
		{
			HADLJHNHFNC = BBADBPKMNDA;
		}
	}

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private uint LNELHJPOFHG;

	private AJKNCHEJGEA FJDOPBCEMOH;

	private AJKNCHEJGEA NNJFNFLHPEH;

	private bool NKHFFHGNOHA;

	private bool MFACMEAHKJP = true;

	private long ODAHENDGBND;

	private int EIBELCANGCA;

	private List<uint> LIEOJIMOPEM = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text BENCIODCELI;

	private Text ALECGJNLLNK;

	private Text AEAEMNGPIFA;

	private Text MIFDJNKHAEC;

	private Text PHFCKFEONJG;

	private GFButton CKFHDLPHNPJ;

	private Component EHEHFLOKMCG;

	private GFButton FHCLFODKFHJ;

	private Button PFOLHGFALBN;

	private Button ILHODLOCGOH;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Component HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private Image JLAOPHIJGLJ;

	private Text HFNPHAELKID;

	private Image FONCMLOMEIN;

	private Image FBKJPHGGHNN;

	private Image BDPOOMHIPJL;

	private Image LMOJAIEHJMC;

	private RectTransform KMFLDGIIBLM;

	private Image OFFIMJKPBFF;

	private UIReplaceSkin MFEAHACLOBL;

	private GFButton DHMCPBFGLMK;

	private Animator IIELBLPBLKC;

	private void ELGLELLDFOG()
	{
		if (NKHFFHGNOHA)
		{
			PCIKKIOHMNI();
			return;
		}
		Singleton<BNDNAEHHCIL>.Instance.JFBALIPCJAF(LNELHJPOFHG, () =>
		{
			LLMMMGADMFI();
		});
		PCIKKIOHMNI();
		FJDOPBCEMOH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(10f, (object BPHHALPPCME) =>
		{
			ELGLELLDFOG();
		});
	}

	[CompilerGenerated]
	private void NLHLJMIEDEJ(GameObject PJIBLJBPEAO)
	{
		Singleton<BNDNAEHHCIL>.Instance.HAPNLNJBALH(LNELHJPOFHG, () =>
		{
			OPGFOPIMOPF lCHDHKPOFMB = new OPGFOPIMOPF(LNELHJPOFHG);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossRankPanel, lCHDHKPOFMB);
		});
	}

	private void GGAKNHCFBLM()
	{
		int num = EIBELCANGCA + 1;
		if (num >= LIEOJIMOPEM.Count)
		{
			num = 0;
		}
		if (LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(LIEOJIMOPEM.get_Item(num)) == null)
		{
			LoggerHelper.Error($"WorldbossGunList没有配置对应改造相关人形配置({LIEOJIMOPEM.get_Item(num)})");
			return;
		}
		EIBELCANGCA = num;
		OMNPJHCGDJO(PKMOINEKCNC: true);
	}

	private void OAGKKDKBHPC()
	{
		CPGFJPJHECE();
		NNJFNFLHPEH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(ODAHENDGBND - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), (object BPHHALPPCME) =>
		{
			if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
			{
				Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LLODOHKONNJ.NHKPCEKHMKG);
				KEKNMFBBJNK();
			}
			else
			{
				string title = HOMJKCMHFCE.OEFJKLGKDEC(64);
				string content = HOMJKCMHFCE.OEFJKLGKDEC(272001);
				MessageBox.ShowMidBtn(title, content, null, null, (object FFDCMPAHAMF) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarga 132 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				});
			}
		});
	}

	[CompilerGenerated]
	private void AOKDCOEMDGH(GameObject PJIBLJBPEAO)
	{
		HFKAEGCLGKO.EKLDDJKMGFJ(LNELHJPOFHG, FDOMMNJMGBL.EFBIALINPME.VouchResultEnd);
	}

	[CompilerGenerated]
	private void EHAOIGJHEBA(GameObject PJIBLJBPEAO)
	{
		CPCHHGOFGPK.DFPNIAJFIDH(LLODOHKONNJ.NHKPCEKHMKG);
	}

	[CompilerGenerated]
	private void BBMOBCFCOFF(object BPHHALPPCME)
	{
		ELGLELLDFOG();
	}

	[CompilerGenerated]
	private void FDKKGAHLOMM(object FFDCMPAHAMF)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarga 132 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void KEKNMFBBJNK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CHDDGNJCBHA()
	{
		if (!(KMFLDGIIBLM == null))
		{
			RectTransform kMFLDGIIBLM = KMFLDGIIBLM;
			DOFOMOMPEAD dOFOMOMPEAD = Singleton<BNDNAEHHCIL>.Instance.GGFFHBGJAJE(LNELHJPOFHG);
			kMFLDGIIBLM.KJKHOEOBEPE(dOFOMOMPEAD != null && !dOFOMOMPEAD.JGKFHCJLNGF());
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		IAOOMKHPKAL();
	}

	private void IAOOMKHPKAL()
	{
		if (!(AEAEMNGPIFA == null))
		{
			string text = NJLJGIPKOMP.DPNHHMCGAOC(ODAHENDGBND);
			if (MFOJJCADFLK.FNGCCMMKDEK(text))
			{
				AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(260007);
			}
			else
			{
				AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570001), text);
			}
		}
	}

	private void AIMJNFHFIIJ(AKEMDMCOEGH IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.MJCJGJMKAGE == LNABAMMIJIL.TypeShare)
		{
			CHDDGNJCBHA();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		uint num = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
		LIEOJIMOPEM.Clear();
		Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(num, LIEOJIMOPEM);
		for (int i = 0; i < LIEOJIMOPEM.Count; i++)
		{
			if (LIEOJIMOPEM.get_Item(i) == num)
			{
				EIBELCANGCA = i;
				break;
			}
		}
		DHMCPBFGLMK.KJKHOEOBEPE(LIEOJIMOPEM.Count > 1);
		OMNPJHCGDJO(PKMOINEKCNC: true);
		if (LNELHJPOFHG != 0)
		{
			MHJLIKCPLAK mHJLIKCPLAK = HFKAEGCLGKO.HBECPFFJHJI(LNELHJPOFHG);
			if (mHJLIKCPLAK != null)
			{
				foreach (KeyValuePair<uint, uint> item in mHJLIKCPLAK.NDAGBLJEBPL)
				{
					uint key = item.Key;
					uint value = item.Value;
					OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
					if (LMOJAIEHJMC != null)
					{
						LMOJAIEHJMC.sprite = APCFNMEIDEM.IDCLFCHCJHK("Icon/" + dataById?.BOBFHGFNCKJ, dataById?.HJANMMINPGN);
					}
					if (ALECGJNLLNK != null)
					{
						ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570162), value);
					}
				}
			}
		}
		CHDDGNJCBHA();
		HNCPCDOADJB();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AKEMDMCOEGH>(AFKDMDMGOAJ.MsgScActivityWorldBossGetReward, AIMJNFHFIIJ);
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, LLMMMGADMFI);
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnCampRankMsgReturned, AHEINMHNLHN);
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnShareRewardGot, BKNCJCEJHKD);
		ELGLELLDFOG();
		OAGKKDKBHPC();
		HFKAEGCLGKO.HODENJDBHLB(LNELHJPOFHG, MFEAHACLOBL);
	}

	[CompilerGenerated]
	private void POHPFAOINDL(object BPHHALPPCME)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LLODOHKONNJ.NHKPCEKHMKG);
			KEKNMFBBJNK();
			return;
		}
		string title = HOMJKCMHFCE.OEFJKLGKDEC(64);
		string content = HOMJKCMHFCE.OEFJKLGKDEC(272001);
		MessageBox.ShowMidBtn(title, content, null, null, (object FFDCMPAHAMF) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarga 132 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}

	public bool KBDCFLJLHEP()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(BFLNCHMHGNA(), 0) > 0;
	}

	[CompilerGenerated]
	private void KDLPKPDPJNE(GameObject PJIBLJBPEAO)
	{
		GGAKNHCFBLM();
		IIELBLPBLKC.SetTrigger(GGKJCGLJEKO);
	}

	public KKLNCCCJJBF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM is PDBBMFDNDPI pDBBMFDNDPI)
		{
			LNELHJPOFHG = pDBBMFDNDPI.HADLJHNHFNC;
			ODAHENDGBND = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(LNELHJPOFHG)?.ONICPOLHFEP ?? 0;
		}
	}

	private void BKNCJCEJHKD(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		CHDDGNJCBHA();
	}

	private void PCPANOLKFGF()
	{
		if (NLHEFBAELJH != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarga 132 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			};
		}
		if (MKFMPMFFOLA != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA).onClick = (GameObject go) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			};
		}
		if (HKOJPDINBFE != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(HKOJPDINBFE).onClick = (GameObject PJIBLJBPEAO) =>
			{
				CPCHHGOFGPK.DFPNIAJFIDH(LLODOHKONNJ.NHKPCEKHMKG);
			};
		}
		if (ILHODLOCGOH != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(ILHODLOCGOH).onClick = (GameObject PJIBLJBPEAO) =>
			{
				HFKAEGCLGKO.ANBDJDCPGBG(LNELHJPOFHG);
			};
		}
		if (FHCLFODKFHJ != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(FHCLFODKFHJ).onClick = (GameObject PJIBLJBPEAO) =>
			{
				Singleton<BNDNAEHHCIL>.Instance.HAPNLNJBALH(LNELHJPOFHG, () =>
				{
					OPGFOPIMOPF lCHDHKPOFMB = new OPGFOPIMOPF(LNELHJPOFHG);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossRankPanel, lCHDHKPOFMB);
				});
			};
		}
		if (PFOLHGFALBN != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(PFOLHGFALBN).onClick = (GameObject PJIBLJBPEAO) =>
			{
				HFKAEGCLGKO.EKLDDJKMGFJ(LNELHJPOFHG, FDOMMNJMGBL.EFBIALINPME.VouchResultEnd);
			};
		}
		if (DHMCPBFGLMK != null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(DHMCPBFGLMK).onClick = (GameObject PJIBLJBPEAO) =>
			{
				GGAKNHCFBLM();
				IIELBLPBLKC.SetTrigger(GGKJCGLJEKO);
			};
		}
	}

	private void HNCPCDOADJB()
	{
		if (!KBDCFLJLHEP())
		{
			KCPFKDHJMGG();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossEndDialog, new HPMFDKIDKED.FMNJEEKKEGP
			{
				HADLJHNHFNC = LNELHJPOFHG
			});
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AKEMDMCOEGH>(AFKDMDMGOAJ.MsgScActivityWorldBossGetReward, AIMJNFHFIIJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, LLMMMGADMFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnCampRankMsgReturned, AHEINMHNLHN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnShareRewardGot, BKNCJCEJHKD);
		PCIKKIOHMNI();
		CPGFJPJHECE();
	}

	[CompilerGenerated]
	private void FCGDHMJNMBJ(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarga 132 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void PGFLNLENPFJ(GameObject PJIBLJBPEAO)
	{
		HFKAEGCLGKO.ANBDJDCPGBG(LNELHJPOFHG);
	}

	private void CPGFJPJHECE()
	{
		NNJFNFLHPEH?.OFCHJEBIIKP();
		NNJFNFLHPEH = null;
	}

	public void KCPFKDHJMGG()
	{
		PGCDLFJOLEL.JLMFMPLFJFL(BFLNCHMHGNA(), 1);
	}

	private void OMNPJHCGDJO(bool PKMOINEKCNC = false)
	{
		uint num = LIEOJIMOPEM.get_Item(EIBELCANGCA);
		MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num, ignoreEmpty: true);
		MFACMEAHKJP = dataById != null;
		if (num == 0 || dataById == null)
		{
			JLAOPHIJGLJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			HFNPHAELKID.text = BNDNAEHHCIL.FFHNAOGDKJL();
			BENCIODCELI.KJKHOEOBEPE(JLDANEKNAAH: false);
			MIFDJNKHAEC.text = BNDNAEHHCIL.FFHNAOGDKJL();
			PHFCKFEONJG.text = BNDNAEHHCIL.FFHNAOGDKJL();
		}
		else
		{
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.KOEOHACHIOF);
			OFFIMJKPBFF.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.KOEOHACHIOF);
			BDPOOMHIPJL.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.IEANFILHDBE);
			JLAOPHIJGLJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			HFNPHAELKID.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			BENCIODCELI.text = dataById.MEOLJCLOKGI.EFBNCCHMFCE;
			BENCIODCELI.KJKHOEOBEPE(JLDANEKNAAH: true);
			AMOIIFPPIMJ iELHHBLKHLM = Singleton<BNDNAEHHCIL>.Instance.IELHHBLKHLM;
			AGCKKPCOPKB aGCKKPCOPKB = iELHHBLKHLM?.FKJBGJONBJD;
			if (aGCKKPCOPKB == null)
			{
				PHFCKFEONJG.text = HOMJKCMHFCE.OEFJKLGKDEC(130006);
			}
			else
			{
				string arg = HFKAEGCLGKO.CBCFCHHEGJO(aGCKKPCOPKB.IILPPJKCLIO, iELHHBLKHLM.AGMECIEFKJB);
				uint num2 = Singleton<BNDNAEHHCIL>.Instance.HNEPHGPKNIN();
				PHFCKFEONJG.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570163), num2, arg);
			}
		}
		EMJKHAANINB(PKMOINEKCNC);
	}

	[CompilerGenerated]
	private void EMNCOAOFOPE()
	{
		LLMMMGADMFI();
	}

	private void LLMMMGADMFI(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		OMNPJHCGDJO();
		NKHFFHGNOHA = true;
		PCIKKIOHMNI();
	}

	private void PCIKKIOHMNI()
	{
		FJDOPBCEMOH?.OFCHJEBIIKP();
		FJDOPBCEMOH = null;
	}

	private void EMJKHAANINB(bool PKMOINEKCNC = false)
	{
		if (!MFACMEAHKJP)
		{
			MIFDJNKHAEC.text = HOMJKCMHFCE.OEFJKLGKDEC(PKMOINEKCNC ? 570149 : 570150);
			FONCMLOMEIN.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/WorldBoss", "Img_WorldBoss_Num_0");
			FBKJPHGGHNN.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/WorldBoss", "Img_WorldBoss_Num_0");
			return;
		}
		uint iODEHIBODGP = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
		MIFDJNKHAEC.text = Singleton<BNDNAEHHCIL>.Instance.JHJHPCLIPGN(iODEHIBODGP).ToString();
		uint num = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(iODEHIBODGP);
		string text = $"{num:D2}";
		FONCMLOMEIN.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/WorldBoss", $"Img_WorldBoss_Num_{text.get_Chars(0)}");
		FBKJPHGGHNN.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/WorldBoss", $"Img_WorldBoss_Num_{text.get_Chars(1)}");
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		CKFHDLPHNPJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ImgBg");
		EHEHFLOKMCG = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Rank");
		FHCLFODKFHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rank_1");
		PFOLHGFALBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnShare");
		ILHODLOCGOH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnTimeDetails");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<Component>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		FONCMLOMEIN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num1");
		FBKJPHGGHNN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num2");
		BDPOOMHIPJL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AvatarS");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		KMFLDGIIBLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShareBubby");
		OFFIMJKPBFF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AvatarMask");
		MFEAHACLOBL = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossEndPanel");
		DHMCPBFGLMK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SwitchGunState");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	private void AHEINMHNLHN(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		OMNPJHCGDJO();
	}

	private string BFLNCHMHGNA()
	{
		uint num = BNDNAEHHCIL.KJCDGIMEPEC(LNELHJPOFHG);
		return string.Format("{0}_{1}", "TestFlag_0_IsWorldBossEndDialogChecked", num);
	}

	[CompilerGenerated]
	private void EDBIPEELAIP()
	{
		OPGFOPIMOPF lCHDHKPOFMB = new OPGFOPIMOPF(LNELHJPOFHG);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossRankPanel, lCHDHKPOFMB);
	}
}
