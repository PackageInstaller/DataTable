using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDDANNKHMJP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PGONFKLKIND
	{
		public Action OBEDKLNBJGK;

		public bool MMKCOLLOAFB;

		public PGONFKLKIND()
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

	private List<uint> PFFIEDGMOBL = new List<uint>();

	private List<MPCAEBJJGFD> IPEGDCNJKMG = new List<MPCAEBJJGFD>();

	private PGONFKLKIND FJOHFBDLKDH;

	private static readonly int GFDOANFMECB = Animator.StringToHash("Rate");

	private LuaBindingNew EBPOFLJGDIC;

	private Button KEAPNJMDKFB;

	private Button JJANDLPLIGB;

	private Text CNLOLDNAFND;

	private ScrollListChild IAGKOHBEPOM;

	private SuperGridScrollerController FIODEEOAEAI;

	private SuperGridScrollerController KEBEDJFMOMJ;

	private RectTransform KOJJIGGAMKE;

	private RectTransform OGPILLLFANB;

	private RectTransform ELMCFHCPMJC;

	private RectTransform BONDHAHGFKB;

	private RectTransform FGHKKAPJGJI;

	private Button FOMLGNMAFPJ;

	private Animator IDCNAPBLHLC;

	private RectTransform ILMLPMCPEAJ;

	private RectTransform LOAOHMCALCD;

	private Text PLGHIBLGIBG;

	private Text KJIAHGGCKDC;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		AKPKDCKBMAJ();
		IBPOHIGMLMA();
		JAOFIKAHFPM();
	}

	private void MALLLDIPANG(List<MPCAEBJJGFD> MJBEIBBKNIN, MPCAEBJJGFD JIGKPMKMBBD)
	{
		for (int i = 0; i < MJBEIBBKNIN.Count; i++)
		{
			if (MJBEIBBKNIN.get_Item(i).IMJMMNPMIEH == JIGKPMKMBBD.IMJMMNPMIEH)
			{
				MJBEIBBKNIN.get_Item(i).INBEPFFJIJG += JIGKPMKMBBD.INBEPFFJIJG;
				return;
			}
		}
		MJBEIBBKNIN.Add(JIGKPMKMBBD);
	}

	[CompilerGenerated]
	private void IBMMNNOLNFF(object BPHHALPPCME)
	{
		Singleton<EJNANJKMKOA>.Instance.AAHKHADHOMO((int JENJHNLHGFO) =>
		{
			//IL_0015: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
			{
				if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/] = 3;
				if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0022: Read out of bounds.*/;
			}
			/*Error near IL_000c: stloc 145 (out-of-bounds)*/;
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0017: Stack underflow*/ < 819863345)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ <= (/*Error near IL_0018: Stack underflow*/ & /*Error near IL_0018: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/] = 25;
			if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0022: Read out of bounds.*/;
		});
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KEAPNJMDKFB).onClick = IECAEFGPGIO;
		MHCKECCEIAH.DCCGIKDBLPO(JJANDLPLIGB).onClick = IFIBHFNAELA;
		MHCKECCEIAH.DCCGIKDBLPO(FOMLGNMAFPJ).onClick = KGFGDJPHNLP;
		FIODEEOAEAI.FNDPOPNPFMI = GJMHJKAMMFN;
		FIODEEOAEAI.PLPAJEHLGFB = MFBFBGEHFOG;
		KEBEDJFMOMJ.FNDPOPNPFMI = LDDAPABDBGD;
		KEBEDJFMOMJ.PLPAJEHLGFB = HMOGMEBIJBG;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KEAPNJMDKFB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Abandon");
		JJANDLPLIGB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Comfirm");
		CNLOLDNAFND = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ResultScore");
		IAGKOHBEPOM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_ResultScoreContent");
		FIODEEOAEAI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_ResultCollection");
		KEBEDJFMOMJ = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_ResultRewards");
		KOJJIGGAMKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ResultRewardsRoot");
		OGPILLLFANB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ResultRewardsEmptyRoot");
		ELMCFHCPMJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ResultCollectionRoot");
		BONDHAHGFKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ResultCollectionEmptyRoot");
		FGHKKAPJGJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Restart");
		FOMLGNMAFPJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Restart");
		IDCNAPBLHLC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Rank");
		ILMLPMCPEAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Abandon");
		LOAOHMCALCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewScore");
		PLGHIBLGIBG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ResultCollectionEmpty");
		KJIAHGGCKDC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ResultRewardsEmpty");
	}

	[CompilerGenerated]
	private void BDNDNIGNCBH(int JENJHNLHGFO)
	{
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/)
		{
			/*Error near IL_000c: stloc 145 (out-of-bounds)*/;
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0017: Stack underflow*/ < 819863345)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ <= (/*Error near IL_0018: Stack underflow*/ & /*Error near IL_0018: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/] = 25;
			if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0022: Read out of bounds.*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/] = 3;
		if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0022: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private void MIMKJIHMFEG(int JENJHNLHGFO)
	{
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/)
		{
			/*Error near IL_000c: stloc 145 (out-of-bounds)*/;
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0017: Stack underflow*/ < 819863345)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ <= (/*Error near IL_0018: Stack underflow*/ & /*Error near IL_0018: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/] = 25;
			if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0022: Read out of bounds.*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/] = 3;
		if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0022: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private void BMMIHNBJLGN(bool DMABCFMOFHP)
	{
		if (DMABCFMOFHP)
		{
			FECNNFABIII content = new FECNNFABIII();
			Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreTask, null, content);
			OBBAHOMKLNP();
		}
	}

	private void IIDCJBLHANL(int JFDBEBMJNEE)
	{
		CFLDFBFEKPP.NJCIFIOEKHK lCHDHKPOFMB = new CFLDFBFEKPP.NJCIFIOEKHK
		{
			OEFOFOENJAE = PFFIEDGMOBL.get_Item(JFDBEBMJNEE)
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarSpecialItemDetailsDialog, lCHDHKPOFMB);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KEAPNJMDKFB).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(JJANDLPLIGB).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(FOMLGNMAFPJ).onClick = null;
		FIODEEOAEAI.FNDPOPNPFMI = null;
		FIODEEOAEAI.PLPAJEHLGFB = null;
		KEBEDJFMOMJ.FNDPOPNPFMI = null;
		KEBEDJFMOMJ.PLPAJEHLGFB = null;
	}

	private void KGFGDJPHNLP(GameObject ILBHDFODPJI)
	{
		Singleton<EJNANJKMKOA>.Instance.BFPMGOJPAHG((bool DMABCFMOFHP) =>
		{
			if (DMABCFMOFHP)
			{
				FECNNFABIII content = new FECNNFABIII();
				Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreTask, null, content);
				OBBAHOMKLNP();
			}
		});
	}

	private void IECAEFGPGIO(GameObject ILBHDFODPJI)
	{
		MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(399383), HOMJKCMHFCE.OEFJKLGKDEC(399467), null, (object BPHHALPPCME) =>
		{
			Singleton<EJNANJKMKOA>.Instance.AAHKHADHOMO((int JENJHNLHGFO) =>
			{
				//IL_0015: Invalid comparison between Unknown and I4
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
				{
					if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/] = 3;
					if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0022: Read out of bounds.*/;
				}
				/*Error near IL_000c: stloc 145 (out-of-bounds)*/;
				if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0017: Stack underflow*/ < 819863345)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001d: Stack underflow*/ <= (/*Error near IL_0018: Stack underflow*/ & /*Error near IL_0018: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/] = 25;
				if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0022: Read out of bounds.*/;
			});
		}, (object o) =>
		{
		}, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	private void LDDAPABDBGD(LoopGridViewItem OIAPNLFMIFI)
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
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		bool flag = EFBEMALADAI.JJHHJGMNHOG(Singleton<EJNANJKMKOA>.Instance.IFAGJBMDIEC);
		FGHKKAPJGJI.KJKHOEOBEPE(!flag && FJOHFBDLKDH.MMKCOLLOAFB);
		ILMLPMCPEAJ.KJKHOEOBEPE(!flag);
		BAPLPIKFMKH();
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		if (FJOHFBDLKDH != null)
		{
			FJOHFBDLKDH.OBEDKLNBJGK?.Invoke();
		}
		base.FALCDMCOLAO();
	}

	private void HMOGMEBIJBG(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
		{
			MPCAEBJJGFD mPCAEBJJGFD = IPEGDCNJKMG.get_Item(JFDBEBMJNEE);
			mJHJCPICCOD.OEFDOBHINHI((uint)mPCAEBJJGFD.IMJMMNPMIEH, mPCAEBJJGFD.INBEPFFJIJG, 0L);
		}
	}

	private void AKPKDCKBMAJ()
	{
		uint eIGGGKAIBMI = Singleton<EJNANJKMKOA>.Instance.GGNALMEANDN();
		int num = EFBEMALADAI.PPLMNKKBOBJ(Singleton<EJNANJKMKOA>.Instance.IFAGJBMDIEC, eIGGGKAIBMI);
		IDCNAPBLHLC.SetInteger(GFDOANFMECB, 5 - num);
		CNLOLDNAFND.text = eIGGGKAIBMI.ToString();
		LOAOHMCALCD.KJKHOEOBEPE(Singleton<EJNANJKMKOA>.Instance.IGHBHNMFKJH());
		new DIBFIPANGHA(IAGKOHBEPOM.JBJILGPFMHJ()).NLIODEOLIOF(HOMJKCMHFCE.OEFJKLGKDEC(399367), BJMENJHCOMK.LDFDFFIOPIG(EIJDILBKAGF.InvestigationTypeCombat), Singleton<EJNANJKMKOA>.Instance.NCLFBGBMJIH(EIJDILBKAGF.InvestigationTypeCombat).ToString());
		new DIBFIPANGHA(IAGKOHBEPOM.JBJILGPFMHJ()).NLIODEOLIOF(HOMJKCMHFCE.OEFJKLGKDEC(399368), BJMENJHCOMK.LDFDFFIOPIG(EIJDILBKAGF.InvestigationTypeCollect), Singleton<EJNANJKMKOA>.Instance.NCLFBGBMJIH(EIJDILBKAGF.InvestigationTypeCollect).ToString());
		new DIBFIPANGHA(IAGKOHBEPOM.JBJILGPFMHJ()).NLIODEOLIOF(HOMJKCMHFCE.OEFJKLGKDEC(399369), BJMENJHCOMK.LDFDFFIOPIG(EIJDILBKAGF.InvestigationTypeExploration), Singleton<EJNANJKMKOA>.Instance.NCLFBGBMJIH(EIJDILBKAGF.InvestigationTypeExploration).ToString());
		new DIBFIPANGHA(IAGKOHBEPOM.JBJILGPFMHJ()).NLIODEOLIOF(HOMJKCMHFCE.OEFJKLGKDEC(399370), BJMENJHCOMK.LDFDFFIOPIG(EIJDILBKAGF.InvestigationTypeMapping), Singleton<EJNANJKMKOA>.Instance.NCLFBGBMJIH(EIJDILBKAGF.InvestigationTypeMapping).ToString());
	}

	private void MFBFBGEHFOG(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is COCAFHBMANJ cOCAFHBMANJ)
		{
			cOCAFHBMANJ.PBGMGGFDEEJ(PFFIEDGMOBL.get_Item(JFDBEBMJNEE));
			cOCAFHBMANJ.CBHNBBGNINH(0u);
			cOCAFHBMANJ.BBHKCMPPLOE(JFDBEBMJNEE, IIDCJBLHANL);
		}
	}

	private void JAOFIKAHFPM()
	{
		PFFIEDGMOBL.Clear();
		PFFIEDGMOBL.AddRange(Singleton<EJNANJKMKOA>.Instance.MHAFGEJIABA());
		PFFIEDGMOBL.Sort((uint l, uint r) =>
		{
			FEJHIIBMOMM dataById2 = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(l);
			FEJHIIBMOMM dataById3 = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(r);
			int num4 = -dataById2.MFMILBNKCPM.CompareTo(dataById3.MFMILBNKCPM);
			if (num4 == 0)
			{
				num4 = l.CompareTo(r);
			}
			return num4;
		});
		if (Singleton<EJNANJKMKOA>.Instance.HEJEHFMKKIJ)
		{
			int count = PFFIEDGMOBL.Count;
			ELMCFHCPMJC.KJKHOEOBEPE(count > 0);
			BONDHAHGFKB.KJKHOEOBEPE(count <= 0);
			FIODEEOAEAI.FHFAPLPACHG(count);
			FIODEEOAEAI.OOBMAFNFHCM();
			PLGHIBLGIBG.text = HOMJKCMHFCE.OEFJKLGKDEC(399189);
		}
		else
		{
			BONDHAHGFKB.KJKHOEOBEPE(JLDANEKNAAH: true);
			PLGHIBLGIBG.text = HOMJKCMHFCE.OEFJKLGKDEC(399552);
		}
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(Singleton<EJNANJKMKOA>.Instance.IFAGJBMDIEC);
		int num = dataById.CMNOIIABILJ(Singleton<EJNANJKMKOA>.Instance.GGNALMEANDN());
		int num2 = 0;
		if (!Singleton<EJNANJKMKOA>.Instance.HEJEHFMKKIJ)
		{
			num2 = dataById.CMNOIIABILJ(Singleton<DJPFBGFCPHG>.Instance.BOIEDFDBJGM(Singleton<EJNANJKMKOA>.Instance.IFAGJBMDIEC));
		}
		IPEGDCNJKMG.Clear();
		for (int num3 = num2 + 1; num3 <= num; num3++)
		{
			foreach (MPCAEBJJGFD item in dataById.PGGOENGCKPM(num3))
			{
				MALLLDIPANG(IPEGDCNJKMG, item);
			}
		}
		int count2 = IPEGDCNJKMG.Count;
		KOJJIGGAMKE.KJKHOEOBEPE(count2 > 0);
		OGPILLLFANB.KJKHOEOBEPE(count2 <= 0);
		KEBEDJFMOMJ.FHFAPLPACHG(count2);
		KEBEDJFMOMJ.OOBMAFNFHCM();
		if (Singleton<EJNANJKMKOA>.Instance.HEJEHFMKKIJ)
		{
			KJIAHGGCKDC.text = HOMJKCMHFCE.OEFJKLGKDEC(399189);
		}
		else
		{
			KJIAHGGCKDC.text = HOMJKCMHFCE.OEFJKLGKDEC(399553);
		}
	}

	private void IBPOHIGMLMA()
	{
		ELMCFHCPMJC.KJKHOEOBEPE(JLDANEKNAAH: false);
		BONDHAHGFKB.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void GJMHJKAMMFN(LoopGridViewItem OIAPNLFMIFI)
	{
		COCAFHBMANJ iMBDBDFDNLH = new COCAFHBMANJ(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public PDDANNKHMJP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		FJOHFBDLKDH = BLBAOLKJKLI.CEGOMBCLFEM as PGONFKLKIND;
	}

	private void IFIBHFNAELA(GameObject ILBHDFODPJI)
	{
		Singleton<EJNANJKMKOA>.Instance.LDDBMDHOAFO((int JENJHNLHGFO) =>
		{
			//IL_0015: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
			{
				if (/*Error near IL_001e: Stack underflow*/ <= /*Error near IL_001e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/] = 3;
				if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0022: Read out of bounds.*/;
			}
			/*Error near IL_000c: stloc 145 (out-of-bounds)*/;
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0017: Stack underflow*/ < 819863345)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ <= (/*Error near IL_0018: Stack underflow*/ & /*Error near IL_0018: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/] = 25;
			if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0022: Read out of bounds.*/;
		});
	}
}
