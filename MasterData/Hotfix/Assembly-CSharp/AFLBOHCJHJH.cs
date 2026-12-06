using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AFLBOHCJHJH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private readonly uint LNELHJPOFHG;

	private readonly bool OFOPCGMMGCO;

	private readonly long ODAHENDGBND;

	private readonly GKJLPBCKBLK PMENKMAIEBE;

	private EHIMLDNAFOP IJAMDEBLILO;

	private uint JIHHCDIMAGD;

	private List<JCNCKLAHKLE.OLHAIHPFBMN> NAHPLEIOIGJ;

	private readonly JCNCKLAHKLE MLJEICPLNLD;

	private AJKNCHEJGEA NNJFNFLHPEH;

	private AJKNCHEJGEA FJDOPBCEMOH;

	private bool NKHFFHGNOHA;

	private bool FAOFFJBLIMG;

	private List<BDNIKFGIKIE> NPCBDOEHCLA = new List<BDNIKFGIKIE>();

	private ComScreenItemV2PublicTalent LJBHMKDBLIM;

	private DBANNHOBLNH EBEMOFAKLOH;

	private NIIHMMBJNKI FPEPCGJOGAF;

	private Outline BANHBOHOLNN;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KKCAKFGEILN;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Text PHFCKFEONJG;

	private Text AEAEMNGPIFA;

	private GFButton CKFHDLPHNPJ;

	private GFButton BLJOMMMLNOP;

	private GFButton CNGKLLAMINE;

	private Button PFOLHGFALBN;

	private Button ILHODLOCGOH;

	private Button ABCHOJPCOGJ;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollRect ODDKEKFADEO;

	private Image JLAOPHIJGLJ;

	private Text KLCFNLOKGNK;

	private Text CODCJAHHAHH;

	private Image OFFIMJKPBFF;

	private Image LMOJAIEHJMC;

	private RectTransform KMFLDGIIBLM;

	private RectTransform KKCNAAACCDH;

	private RectTransform HFGHFMJGDEH;

	private ScrollListChild KADCKLFNFFC;

	private ScrollListChild HDONMDBEDGE;

	private Text DFIBDEAGAJL;

	private RectTransform FNNFOPMCBPO;

	private RectTransform BHKOOKHEOHA;

	private Image GGFPJCBDKAK;

	private UIReplaceSkin GCNOBBBKNON;

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		FAOFFJBLIMG = false;
	}

	public AFLBOHCJHJH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (!(BLBAOLKJKLI.CEGOMBCLFEM is CPAOPEBMFMG cPAOPEBMFMG))
		{
			LoggerHelper.Error("没有传入有效参数!");
			OFOPCGMMGCO = true;
			return;
		}
		LNELHJPOFHG = cPAOPEBMFMG.HADLJHNHFNC;
		PMENKMAIEBE = BNDNAEHHCIL.FBGJMJOALOO(LNELHJPOFHG);
		if (PMENKMAIEBE == GKJLPBCKBLK.Prepare)
		{
			MLJEICPLNLD = Singleton<BNDNAEHHCIL>.Instance.FIMBEDNAPNL(LNELHJPOFHG);
		}
		ODAHENDGBND = Singleton<AGGGDPHMFMI>.Instance.HMJBLFCBCGG(LNELHJPOFHG)?.ONICPOLHFEP ?? 0;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		IAOOMKHPKAL();
		AAKEAGMENPJ();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem DPIHLKPJEIH)
	{
		if (NAHPLEIOIGJ != null && JFDBEBMJNEE < NAHPLEIOIGJ.Count && DPIHLKPJEIH.DMLAAAJAFLL is BDNIKFGIKIE bDNIKFGIKIE)
		{
			bDNIKFGIKIE.PKBKGFGNFBL(NAHPLEIOIGJ.get_Item(JFDBEBMJNEE));
		}
	}

	private void BBAHFHJFANH(bool AIOGINLADGN = true)
	{
		if (MLJEICPLNLD == null)
		{
			return;
		}
		NAHPLEIOIGJ = MLJEICPLNLD.NKDFGOLEHCE;
		NAHPLEIOIGJ.Sort(NOGGPPICCFL);
		int num = 0;
		for (int i = 0; i < NAHPLEIOIGJ.Count; i++)
		{
			BDNIKFGIKIE bDNIKFGIKIE;
			if (num >= NPCBDOEHCLA.Count)
			{
				bDNIKFGIKIE = new BDNIKFGIKIE(FAALMOIFKAC.GHHMGPGKEBD(), LNELHJPOFHG);
				NPCBDOEHCLA.Add(bDNIKFGIKIE);
			}
			else
			{
				bDNIKFGIKIE = NPCBDOEHCLA.get_Item(num);
			}
			bDNIKFGIKIE.PKBKGFGNFBL(NAHPLEIOIGJ.get_Item(num));
			bDNIKFGIKIE.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
		for (int j = num; j < NPCBDOEHCLA.Count; j++)
		{
			NPCBDOEHCLA.get_Item(j).IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GCPLPFHKOMO();
		BOOFLEAHHLK();
		if (AIOGINLADGN)
		{
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: false);
			ODDKEKFADEO.verticalNormalizedPosition = 1f;
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void ELGLELLDFOG()
	{
		if (NKHFFHGNOHA)
		{
			MMIIHANAGME();
			return;
		}
		Singleton<BNDNAEHHCIL>.Instance.JFBALIPCJAF(LNELHJPOFHG, () =>
		{
			LLMMMGADMFI();
		});
		MMIIHANAGME();
		FJDOPBCEMOH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(10f, (object BPHHALPPCME) =>
		{
			ELGLELLDFOG();
		});
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (OFOPCGMMGCO)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
		OAGKKDKBHPC();
		FAOFFJBLIMG = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (ALECGJNLLNK != null)
		{
			BANHBOHOLNN = ALECGJNLLNK.transform.GetComponent<Outline>();
		}
		Singleton<BNDNAEHHCIL>.Instance.COCCHLHJMPJ = LNELHJPOFHG;
		PCPANOLKFGF();
		FAEGIFIGCJN();
		PAKGKBFDKAB();
		AJEPKDIFEPL();
		if (LNELHJPOFHG != 0)
		{
			foreach (KeyValuePair<uint, uint> item in HFKAEGCLGKO.HBECPFFJHJI(LNELHJPOFHG).NDAGBLJEBPL)
			{
				uint key = item.Key;
				uint value = item.Value;
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
				LMOJAIEHJMC.sprite = APCFNMEIDEM.IDCLFCHCJHK("Icon/" + dataById?.BOBFHGFNCKJ, dataById?.HJANMMINPGN);
				PHFCKFEONJG.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570162), value);
			}
		}
		CHDDGNJCBHA();
		ELGLELLDFOG();
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnShareRewardGot, BKNCJCEJHKD);
		HFKAEGCLGKO.HODENJDBHLB(LNELHJPOFHG, GCNOBBBKNON);
	}

	private void KEKNMFBBJNK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void BKNCJCEJHKD(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		CHDDGNJCBHA();
	}

	[CompilerGenerated]
	private void DMGANLEMOFP(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			MAIPMNJOAIF();
		}
	}

	private void MMIIHANAGME()
	{
		FJDOPBCEMOH?.OFCHJEBIIKP();
		FJDOPBCEMOH = null;
	}

	private void AJEPKDIFEPL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, HPIPECOBGCE);
		Singleton<MessageSystemEx>.Instance.AddListener(6007u, HPIPECOBGCE);
		Singleton<MessageSystemEx>.Instance.AddListener(6009u, HPIPECOBGCE);
		Singleton<MessageSystemEx>.Instance.AddListener(6012u, HPIPECOBGCE);
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnSupportCharaChanged, ILLNPDBPEJF);
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, LLMMMGADMFI);
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnEnterLobbyScene, DDBKOMFAOLC);
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(HKOJPDINBFE.gameObject).onClick = (GameObject go) =>
		{
			CPCHHGOFGPK.DFPNIAJFIDH(30081);
		};
		ButtonEventTriggerListener.GMBACJEEACH(ILHODLOCGOH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HFKAEGCLGKO.ANBDJDCPGBG(LNELHJPOFHG);
		};
		ButtonEventTriggerListener.GMBACJEEACH(CNGKLLAMINE).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				MLJEICPLNLD.ABDCFDPMGPK();
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(BLJOMMMLNOP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				ANMHHBNLECL();
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(ABCHOJPCOGJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				MAIPMNJOAIF();
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(PFOLHGFALBN.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			HFKAEGCLGKO.EKLDDJKMGFJ(LNELHJPOFHG, FDOMMNJMGBL.EFBIALINPME.SupportCharacter);
		};
	}

	public void IAOOMKHPKAL()
	{
		IJAMDEBLILO = DKPKAKAEJLO.IMEHFOJFKKB.CJPPAGLPALD();
		JIHHCDIMAGD = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DKPKAKAEJLO.IMEHFOJFKKB.LDKNOKJMBIE(IJAMDEBLILO, JIHHCDIMAGD);
		string text = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(11L, ignoreEmpty: true).JAEAJPOPOIN;
		int num = Convert.ToInt32(text.get_Chars(0)) - 48;
		int num2 = Convert.ToInt32(text.get_Chars(2)) - 48;
		long num3 = 23 + num - IJAMDEBLILO.IFOHLEPBJHI;
		if (num3 >= 24)
		{
			num3 -= 24;
		}
		long num4 = 59 + num2 - IJAMDEBLILO.LANEEMMFOCD;
		if (num4 >= 60)
		{
			num4 -= 60;
			num3++;
		}
		uint num5 = 60 - IJAMDEBLILO.JLOBEIGHBJN;
		if (num5 == 60)
		{
			num5 = 0u;
			num4++;
			if (num4 == 60)
			{
				num4 = 0L;
				num3++;
			}
		}
		if (CODCJAHHAHH != null)
		{
			string text2 = "";
			if (num3 > 0)
			{
				text2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(190002), num3, num4);
			}
			else if (num4 > 0)
			{
				text2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(190001), num4, num5);
			}
			else
			{
				text2 = ((num5 == 0) ? string.Empty : string.Format(num5 + HOMJKCMHFCE.OEFJKLGKDEC(50)));
			}
			if (!MFOJJCADFLK.FNGCCMMKDEK(text2))
			{
				if (ODAHENDGBND - JIHHCDIMAGD > 86400)
				{
					CODCJAHHAHH.text = HOMJKCMHFCE.CEKDGPMKOLP(570026, text2 ?? "");
				}
				else
				{
					CODCJAHHAHH.text = HOMJKCMHFCE.CEKDGPMKOLP(570026, text2 ?? "");
				}
			}
			else
			{
				CODCJAHHAHH.text = "";
			}
		}
		string text3 = NJLJGIPKOMP.DPNHHMCGAOC(ODAHENDGBND);
		if (MFOJJCADFLK.FNGCCMMKDEK(text3))
		{
			AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(260007);
		}
		else
		{
			AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570001), text3);
		}
	}

	private void IDEDHPLLMMC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, HPIPECOBGCE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6007u, HPIPECOBGCE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6009u, HPIPECOBGCE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6012u, HPIPECOBGCE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnSupportCharaChanged, ILLNPDBPEJF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, LLMMMGADMFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnEnterLobbyScene, DDBKOMFAOLC);
	}

	[CompilerGenerated]
	private void IHLIBOGGAON(object BPHHALPPCME)
	{
		ELGLELLDFOG();
	}

	private void LLMMMGADMFI(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		PAKGKBFDKAB();
		NKHFFHGNOHA = true;
		MMIIHANAGME();
	}

	[CompilerGenerated]
	private void BEFMNFAJHBH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void MHPIGAJBKNH(object BPHHALPPCME)
	{
		FOKNEBDMEDC();
	}

	private void MAIPMNJOAIF()
	{
		List<uint> list = KDOEALCCCEC();
		if (list.Count <= 0)
		{
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WorldBoss, list.ToArray(), (int code) =>
		{
			//IL_0002: Invalid comparison between Unknown and I
			//IL_000a: Invalid comparison between Unknown and F4
			if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		});
	}

	private void DDBKOMFAOLC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FAOFFJBLIMG = true;
	}

	private void ILLNPDBPEJF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PAKGKBFDKAB();
	}

	[CompilerGenerated]
	private void CDHIFGHPKFH()
	{
		LLMMMGADMFI();
	}

	private void PMIOLPPKBAM()
	{
		uint num = MLJEICPLNLD?.IFJFCMHELAI() ?? 0;
		if (num == 0)
		{
			LoggerHelper.Error("当前没有支持中的人形！");
			return;
		}
		if (FPEPCGJOGAF == null)
		{
			FPEPCGJOGAF = new NIIHMMBJNKI(HDONMDBEDGE.GHHMGPGKEBD(), MJNHLHOIFMD);
			FPEPCGJOGAF.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		FPEPCGJOGAF.AGHHMENBCAK(IDJOLHPECMD: true);
		uint mGNODHKCFCA = Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(num)?.GNJKHHNHNDO?.IKFEJIEOGIP ?? 0;
		FPEPCGJOGAF.GDCNKCFENBG(mGNODHKCFCA);
	}

	public void AAKEAGMENPJ()
	{
		bool flag = LNELHJPOFHG == 0 || BNDNAEHHCIL.DGDMDOLKJEG(LNELHJPOFHG);
		FNNFOPMCBPO.KJKHOEOBEPE(!flag);
		BHKOOKHEOHA.KJKHOEOBEPE(flag);
	}

	private void FOKNEBDMEDC()
	{
		string title = HOMJKCMHFCE.OEFJKLGKDEC(64);
		string content = HOMJKCMHFCE.OEFJKLGKDEC(272001);
		MessageBox.ShowMidBtn(title, content, null, null, (object o2) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private void CHDDGNJCBHA()
	{
		bool flag = Singleton<BNDNAEHHCIL>.Instance.FIMBEDNAPNL(LNELHJPOFHG)?.JGKFHCJLNGF() ?? false;
		KMFLDGIIBLM.KJKHOEOBEPE(!flag);
	}

	[CompilerGenerated]
	private void EPOPDHIBHND(GameObject PJIBLJBPEAO)
	{
		HFKAEGCLGKO.EKLDDJKMGFJ(LNELHJPOFHG, FDOMMNJMGBL.EFBIALINPME.SupportCharacter);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		CKFHDLPHNPJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ImgBg");
		BLJOMMMLNOP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnChange");
		CNGKLLAMINE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnDetails");
		PFOLHGFALBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnShare");
		ILHODLOCGOH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnTimeDetails");
		ABCHOJPCOGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Support");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		KLCFNLOKGNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextQuest");
		CODCJAHHAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_1");
		OFFIMJKPBFF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AvatarMask");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		KMFLDGIIBLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShareBubby");
		KKCNAAACCDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBtnSupport");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		KADCKLFNFFC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBtnAssistance");
		HDONMDBEDGE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TalentEffectInfo");
		DFIBDEAGAJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuffContent");
		FNNFOPMCBPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgGray");
		BHKOOKHEOHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNormal");
		GGFPJCBDKAK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgQualityColor");
		GCNOBBBKNON = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossSupportQuestPanel");
	}

	[CompilerGenerated]
	private void ECGNBPJHDNL(GameObject PJIBLJBPEAO)
	{
		HFKAEGCLGKO.ANBDJDCPGBG(LNELHJPOFHG);
	}

	private List<uint> KDOEALCCCEC()
	{
		if (NAHPLEIOIGJ == null)
		{
			return new List<uint>();
		}
		List<uint> list = new List<uint>(NAHPLEIOIGJ.Count);
		foreach (JCNCKLAHKLE.OLHAIHPFBMN item in NAHPLEIOIGJ)
		{
			if (item.NCJGGAEGIEC)
			{
				list.Add(item.BJHIGAPDGBP);
			}
		}
		return list;
	}

	private void IMEGMNLEKDE(LoopGridViewItem DPIHLKPJEIH)
	{
		DPIHLKPJEIH.DMLAAAJAFLL = new BDNIKFGIKIE(DPIHLKPJEIH.transform, LNELHJPOFHG);
	}

	private void HPIPECOBGCE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!FAOFFJBLIMG)
		{
			BBAHFHJFANH();
		}
	}

	private void PAKGKBFDKAB()
	{
		uint num = MLJEICPLNLD?.IFJFCMHELAI() ?? 0;
		if (num == 0)
		{
			LoggerHelper.Error("当前没有支持中的人形！");
			PBLBMBJDBKA();
			return;
		}
		MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
		if (dataById == null)
		{
			LoggerHelper.Error($"人形数据为空, id:[{num}]");
			PBLBMBJDBKA();
			return;
		}
		Sprite sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.KOEOHACHIOF);
		JLAOPHIJGLJ.sprite = sprite;
		OFFIMJKPBFF.sprite = sprite;
		JLAOPHIJGLJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		KKCAKFGEILN.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		GGFPJCBDKAK.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)dataById.LLHOLOLDGHL);
		bool gOECLLAIGAP = Singleton<BNDNAEHHCIL>.Instance.GOECLLAIGAP;
		bool flag = false;
		if (gOECLLAIGAP)
		{
			uint num2 = Singleton<BNDNAEHHCIL>.Instance.FIJDFFCHEJB(num);
			if (num2 != 0)
			{
				flag = num2 <= BNDNAEHHCIL.JPAHAOECGKM();
				ALECGJNLLNK.text = (flag ? $"<color=#f0af14>{num2}</color>" : $"{num2}");
			}
			else
			{
				ALECGJNLLNK.text = BNDNAEHHCIL.FFHNAOGDKJL();
			}
		}
		else
		{
			ALECGJNLLNK.text = BNDNAEHHCIL.FFHNAOGDKJL();
		}
		if (BANHBOHOLNN != null)
		{
			BANHBOHOLNN.enabled = flag;
		}
		MIFDJNKHAEC.text = (gOECLLAIGAP ? Singleton<BNDNAEHHCIL>.Instance.IGFENNHHNFC(num).ToString() : BNDNAEHHCIL.FFHNAOGDKJL());
		if (EBEMOFAKLOH == null)
		{
			EBEMOFAKLOH = new DBANNHOBLNH(KADCKLFNFFC.GHHMGPGKEBD());
		}
		EBEMOFAKLOH.ILPPGLBPLAA(num);
		EBEMOFAKLOH.BIAOPJMJOEO(PMIOLPPKBAM);
		uint num3 = HFKAEGCLGKO.ONBIKANFAGH(BNDNAEHHCIL.KJCDGIMEPEC(LNELHJPOFHG), num);
		AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(num3);
		DFIBDEAGAJL.text = dataById2?.JNKJGPLPKNN?.EFBNCCHMFCE ?? "";
	}

	[CompilerGenerated]
	private void LECECHNDNDJ(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			MLJEICPLNLD.ABDCFDPMGPK();
		}
	}

	private void GCPLPFHKOMO()
	{
		if (NAHPLEIOIGJ == null)
		{
			KLCFNLOKGNK.text = string.Empty;
			return;
		}
		int num = 0;
		int count = NAHPLEIOIGJ.Count;
		foreach (JCNCKLAHKLE.OLHAIHPFBMN item in NAHPLEIOIGJ)
		{
			if (item.OCMKMMFMIAG)
			{
				num++;
			}
		}
		KLCFNLOKGNK.text = HOMJKCMHFCE.OEFJKLGKDEC(570027) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570028), num.ToString(), count.ToString());
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnShareRewardGot, BKNCJCEJHKD);
		foreach (BDNIKFGIKIE item in NPCBDOEHCLA)
		{
			item.MHEEICBDOEE();
		}
		NPCBDOEHCLA.Clear();
		if (EBEMOFAKLOH != null)
		{
			EBEMOFAKLOH.MHEEICBDOEE();
			EBEMOFAKLOH = null;
		}
		ODDKEKFADEO.verticalNormalizedPosition = 1f;
		IDEDHPLLMMC();
		MMIIHANAGME();
		PCIKKIOHMNI();
		base.FALCDMCOLAO();
	}

	private void PCIKKIOHMNI()
	{
		if (NNJFNFLHPEH != null)
		{
			NNJFNFLHPEH.OFCHJEBIIKP();
			NNJFNFLHPEH = null;
		}
	}

	private int NOGGPPICCFL(JCNCKLAHKLE.OLHAIHPFBMN ACCGGGPIHAM, JCNCKLAHKLE.OLHAIHPFBMN FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.NCJGGAEGIEC != FMDHHEJLPML.NCJGGAEGIEC)
		{
			return FMDHHEJLPML.NCJGGAEGIEC.CompareTo(ACCGGGPIHAM.NCJGGAEGIEC);
		}
		if (ACCGGGPIHAM.EIODNKMIMFA != FMDHHEJLPML.EIODNKMIMFA)
		{
			return ACCGGGPIHAM.EIODNKMIMFA.CompareTo(FMDHHEJLPML.EIODNKMIMFA);
		}
		return ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP);
	}

	private void OAGKKDKBHPC()
	{
		PCIKKIOHMNI();
		long num = ODAHENDGBND - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num <= 0)
		{
			FOKNEBDMEDC();
			return;
		}
		NNJFNFLHPEH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num, (object BPHHALPPCME) =>
		{
			FOKNEBDMEDC();
		});
	}

	private void ANMHHBNLECL()
	{
		if (BNDNAEHHCIL.DGDMDOLKJEG(LNELHJPOFHG, NCEKNECJKOI: true))
		{
			MLJEICPLNLD?.LGGBOLKJLPE();
		}
	}

	[CompilerGenerated]
	private void FLDCALBDHFP(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			ANMHHBNLECL();
		}
	}

	private void FAEGIFIGCJN()
	{
		BBAHFHJFANH();
	}

	private void PBLBMBJDBKA()
	{
		JLAOPHIJGLJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		KKCAKFGEILN.text = BNDNAEHHCIL.CMIOHCNIDFP();
		ALECGJNLLNK.text = BNDNAEHHCIL.CMIOHCNIDFP();
		MIFDJNKHAEC.text = BNDNAEHHCIL.CMIOHCNIDFP();
	}

	private void BOOFLEAHHLK()
	{
		KKCNAAACCDH.KJKHOEOBEPE(KDOEALCCCEC().Count > 0);
	}
}
