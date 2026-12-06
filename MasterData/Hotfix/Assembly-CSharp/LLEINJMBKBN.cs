using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLEINJMBKBN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class AJDIMBANBJG
	{
		public RectTransform parent;

		public LLEINJMBKBN _003C_003E4__this;

		public string spineName;

		public int rank;

		internal void ODEPGMPKAGM(string path, UnityEngine.Object o, object u)
		{
			GameObject gameObject = (GameObject)o;
			if (!(gameObject == null))
			{
				gameObject.transform.SetParent(parent, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				_003C_003E4__this.BDADFOGMDCG.Add(gameObject);
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				component.PBEDHJLFBHF(spineName);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				if (rank == 1)
				{
					component.PADJHECFOCO(1, "happy", EIJJJNEBLLN: true);
				}
				else if ((_003C_003E4__this.HBFJFJMFKOP.Count <= 3 && rank == _003C_003E4__this.HBFJFJMFKOP.Count) || (_003C_003E4__this.HBFJFJMFKOP.Count > 3 && (rank == _003C_003E4__this.HBFJFJMFKOP.Count || rank == _003C_003E4__this.HBFJFJMFKOP.Count - 1)))
				{
					component.PADJHECFOCO(1, "cry", EIJJJNEBLLN: true);
				}
			}
		}

		public AJDIMBANBJG()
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

	private List<GameObject> BDADFOGMDCG = new List<GameObject>();

	private List<Tuple<uint, int>> HBFJFJMFKOP = new List<Tuple<uint, int>>();

	private List<uint> MHPCJGKHFHP = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private RectTransform APODIHBKPFP;

	private RectTransform LIALHMFKJNB;

	private RectTransform GCPMAIMCIDG;

	private RectTransform KGGNMHJNJDO;

	private Text MGPNNPOCFOE;

	private RectTransform HFLOMFINAEK;

	private Text BLFLJHCHDNM;

	private RectTransform EFDAKFAMDFB;

	private Text NCOPFMODLEM;

	private RectTransform KHBMPHJMGFA;

	private Text FPNADCOHAGP;

	private RectTransform OCOMPEBKMCP;

	private RectTransform GDHKLGKFCEG;

	private RectTransform GCPCFFICOJO;

	private RectTransform DGEFCGMCOPP;

	private RectTransform IECOOKKNLPP;

	private Text KCDGAIEEALN;

	private RectTransform AOOBCELKIHN;

	private Text MJMIPKLNPOA;

	private RectTransform LJKLFIBJGNG;

	private Text MPKCOJMEAIO;

	private Button MNBFMOHHPOI;

	private Button LCFOMOHCNJA;

	private Animator AJAGGLGJNBH;

	private Image EMDOLJLHDAJ;

	private Image FNGKPCGCDOE;

	private Image FDLKBCJGAFM;

	private Image FBHHNELCJAL;

	private Animator KNLOEPNJDIK;

	private Image MFHHKJBENNP;

	private Image KFLMEJFKILG;

	private Image LNIOBADIAMH;

	private Image DAMJBODKEPK;

	private CanvasGroup HBCAICIOFHO;

	private Text EEJLNMGHIBD;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CCJDDPODJCN();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		GDAFPBPJKPG.interactable = false;
		EAIELJDFLDI();
		LAAIFPIJDIM();
		Singleton<HNODGCDADKL>.Instance.KCNDHEMDDEP(Singleton<HNODGCDADKL>.Instance.CALMBONCKAC);
	}

	[CompilerGenerated]
	private void GECDKLFFDBL(GameObject PJIBLJBPEAO)
	{
		GDAFPBPJKPG.interactable = false;
		HBCAICIOFHO.blocksRaycasts = true;
		KNLOEPNJDIK.SetTrigger("FadeIn");
		KIIKHAHCGJC();
	}

	private void LAAIFPIJDIM()
	{
		if (Singleton<HNODGCDADKL>.Instance.KIOALEFJLPO.Count <= 0)
		{
			return;
		}
		HBCAICIOFHO.blocksRaycasts = false;
		APODIHBKPFP.KJKHOEOBEPE(JLDANEKNAAH: false);
		LIALHMFKJNB.KJKHOEOBEPE(JLDANEKNAAH: false);
		GCPMAIMCIDG.KJKHOEOBEPE(JLDANEKNAAH: false);
		KGGNMHJNJDO.KJKHOEOBEPE(JLDANEKNAAH: false);
		HBFJFJMFKOP.Clear();
		MHPCJGKHFHP.Clear();
		for (int i = 0; i < Singleton<HNODGCDADKL>.Instance.KIOALEFJLPO.Count; i++)
		{
			HBFJFJMFKOP.Add(null);
		}
		foreach (KeyValuePair<uint, int> item in Singleton<HNODGCDADKL>.Instance.KIOALEFJLPO)
		{
			HBFJFJMFKOP.set_Item(item.Value - 1, Tuple.Create(item.Key, Singleton<HNODGCDADKL>.Instance.CEGLOOFCBEG[item.Key]));
			MHPCJGKHFHP.Add(item.Key);
		}
		MHPCJGKHFHP.Sort();
		for (int j = 0; j < HBFJFJMFKOP.Count; j++)
		{
			switch (j)
			{
			case 0:
			{
				APODIHBKPFP.KJKHOEOBEPE(JLDANEKNAAH: true);
				MGPNNPOCFOE.text = HBFJFJMFKOP.get_Item(0).Item2.ToString();
				Color color4 = BPEABJHNNOE.JHHGFFKLCLA(MHPCJGKHFHP.IndexOf(HBFJFJMFKOP.get_Item(0).Item1));
				EMDOLJLHDAJ.color = color4;
				MFHHKJBENNP.color = color4;
				NJMKOBMKNGK(HBFJFJMFKOP.get_Item(0).Item1, 1, HFLOMFINAEK);
				break;
			}
			case 1:
			{
				LIALHMFKJNB.KJKHOEOBEPE(JLDANEKNAAH: true);
				BLFLJHCHDNM.text = HBFJFJMFKOP.get_Item(1).Item2.ToString();
				Color color3 = BPEABJHNNOE.JHHGFFKLCLA(MHPCJGKHFHP.IndexOf(HBFJFJMFKOP.get_Item(1).Item1));
				FNGKPCGCDOE.color = color3;
				KFLMEJFKILG.color = color3;
				NJMKOBMKNGK(HBFJFJMFKOP.get_Item(1).Item1, 2, EFDAKFAMDFB);
				break;
			}
			case 2:
			{
				GCPMAIMCIDG.KJKHOEOBEPE(JLDANEKNAAH: true);
				NCOPFMODLEM.text = HBFJFJMFKOP.get_Item(2).Item2.ToString();
				Color color2 = BPEABJHNNOE.JHHGFFKLCLA(MHPCJGKHFHP.IndexOf(HBFJFJMFKOP.get_Item(2).Item1));
				FDLKBCJGAFM.color = color2;
				LNIOBADIAMH.color = color2;
				NJMKOBMKNGK(HBFJFJMFKOP.get_Item(2).Item1, 3, KHBMPHJMGFA);
				break;
			}
			case 3:
			{
				KGGNMHJNJDO.KJKHOEOBEPE(JLDANEKNAAH: true);
				FPNADCOHAGP.text = HBFJFJMFKOP.get_Item(3).Item2.ToString();
				Color color = BPEABJHNNOE.JHHGFFKLCLA(MHPCJGKHFHP.IndexOf(HBFJFJMFKOP.get_Item(3).Item1));
				FBHHNELCJAL.color = color;
				DAMJBODKEPK.color = color;
				NJMKOBMKNGK(HBFJFJMFKOP.get_Item(3).Item1, 4, OCOMPEBKMCP);
				break;
			}
			}
		}
		JMNKAHAFJKC(1f, (object BPHHALPPCME) =>
		{
			int value = MHPCJGKHFHP.IndexOf(HBFJFJMFKOP.get_Item(0).Item1);
			AJAGGLGJNBH.SetInteger("Switch", value);
		});
	}

	private unsafe void EAIELJDFLDI()
	{
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			GDAFPBPJKPG.interactable = false;
			HBCAICIOFHO.blocksRaycasts = true;
			KNLOEPNJDIK.SetTrigger("FadeIn");
			KIIKHAHCGJC();
		});
		MNBFMOHHPOI.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0004: Stack underflow*/ > (int)(*(short*)8))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000b: Not a type handle*/;
		});
		LCFOMOHCNJA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0004: Stack underflow*/ > (int)(*(short*)8))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000b: Not a type handle*/;
		});
	}

	private void KIIKHAHCGJC()
	{
		CCJDDPODJCN();
		NJMKOBMKNGK(0u, Singleton<HNODGCDADKL>.Instance.KIOALEFJLPO[0u], DGEFCGMCOPP);
		int num = Singleton<HNODGCDADKL>.Instance.CEGLOOFCBEG[0u];
		int num2 = Mathf.Max(Singleton<HNODGCDADKL>.Instance.CEGLOOFCBEG[0u], Singleton<HNODGCDADKL>.Instance.OKKPCGEFADK);
		if (Singleton<HNODGCDADKL>.Instance.EMOMBNLDJLK == -1)
		{
			num2 = Singleton<HNODGCDADKL>.Instance.CEGLOOFCBEG[0u];
		}
		int num3 = Singleton<HNODGCDADKL>.Instance.KIOALEFJLPO[0u];
		Mathf.Min(Singleton<HNODGCDADKL>.Instance.KIOALEFJLPO[0u], Singleton<HNODGCDADKL>.Instance.EMOMBNLDJLK);
		IECOOKKNLPP.KJKHOEOBEPE(Singleton<HNODGCDADKL>.Instance.EMOMBNLDJLK == -1 || num3 < Singleton<HNODGCDADKL>.Instance.EMOMBNLDJLK);
		KCDGAIEEALN.text = num3.ToString();
		AOOBCELKIHN.KJKHOEOBEPE(Singleton<HNODGCDADKL>.Instance.EMOMBNLDJLK == -1 || num > Singleton<HNODGCDADKL>.Instance.OKKPCGEFADK);
		MJMIPKLNPOA.text = num.ToString();
		LJKLFIBJGNG.KJKHOEOBEPE(Singleton<HNODGCDADKL>.Instance.EMOMBNLDJLK == -1 || num > Singleton<HNODGCDADKL>.Instance.OKKPCGEFADK);
		MPKCOJMEAIO.text = num2.ToString();
		EEJLNMGHIBD.text = Singleton<HNODGCDADKL>.Instance.FCHOELBFMEO.ToString();
		MNBFMOHHPOI.transform.parent.KJKHOEOBEPE(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is GGJBMFCIMLP);
		LCFOMOHCNJA.GetComponentInParent<UIContainer>().MHLFEFBFICI((Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is GGJBMFCIMLP) ? HOMJKCMHFCE.OEFJKLGKDEC(410129) : HOMJKCMHFCE.OEFJKLGKDEC(410070));
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		GDAFPBPJKPG.interactable = true;
	}

	private void CCJDDPODJCN()
	{
		foreach (GameObject item in BDADFOGMDCG)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		BDADFOGMDCG.Clear();
	}

	[CompilerGenerated]
	private unsafe void DCFJKPABMFP(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ > (int)(*(short*)8))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Not a type handle*/;
	}

	[CompilerGenerated]
	private unsafe void OKOANAMPJOG(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ > (int)(*(short*)8))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Not a type handle*/;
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

	private void NJMKOBMKNGK(uint IHCHOJFOAAJ, int LLHOLOLDGHL, RectTransform NMMILDIJDLE)
	{
		AJDIMBANBJG CS_0024_003C_003E8__locals19 = new AJDIMBANBJG();
		CS_0024_003C_003E8__locals19.parent = NMMILDIJDLE;
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.rank = LLHOLOLDGHL;
		CS_0024_003C_003E8__locals19.spineName = "";
		if (IHCHOJFOAAJ == 0)
		{
			CS_0024_003C_003E8__locals19.spineName = BPEABJHNNOE.NPEBKAIHMNJ();
		}
		else
		{
			LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(IHCHOJFOAAJ);
			if (dataById != null)
			{
				CS_0024_003C_003E8__locals19.spineName = dataById.ENLMGGLOEFO;
			}
		}
		Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(CS_0024_003C_003E8__locals19.spineName, (string path, UnityEngine.Object o, object u) =>
		{
			GameObject gameObject = (GameObject)o;
			if (!(gameObject == null))
			{
				gameObject.transform.SetParent(CS_0024_003C_003E8__locals19.parent, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				CS_0024_003C_003E8__locals19._003C_003E4__this.BDADFOGMDCG.Add(gameObject);
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				component.PBEDHJLFBHF(CS_0024_003C_003E8__locals19.spineName);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				if (CS_0024_003C_003E8__locals19.rank == 1)
				{
					component.PADJHECFOCO(1, "happy", EIJJJNEBLLN: true);
				}
				else if ((CS_0024_003C_003E8__locals19._003C_003E4__this.HBFJFJMFKOP.Count <= 3 && CS_0024_003C_003E8__locals19.rank == CS_0024_003C_003E8__locals19._003C_003E4__this.HBFJFJMFKOP.Count) || (CS_0024_003C_003E8__locals19._003C_003E4__this.HBFJFJMFKOP.Count > 3 && (CS_0024_003C_003E8__locals19.rank == CS_0024_003C_003E8__locals19._003C_003E4__this.HBFJFJMFKOP.Count || CS_0024_003C_003E8__locals19.rank == CS_0024_003C_003E8__locals19._003C_003E4__this.HBFJFJMFKOP.Count - 1)))
				{
					component.PADJHECFOCO(1, "cry", EIJJJNEBLLN: true);
				}
			}
		});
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		APODIHBKPFP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRank1");
		LIALHMFKJNB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRank2");
		GCPMAIMCIDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRank3");
		KGGNMHJNJDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRank4");
		MGPNNPOCFOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score1");
		HFLOMFINAEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Spine1");
		BLFLJHCHDNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score2");
		EFDAKFAMDFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Spine2");
		NCOPFMODLEM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score3");
		KHBMPHJMGFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Spine3");
		FPNADCOHAGP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score4");
		OCOMPEBKMCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Spine4");
		GDHKLGKFCEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_0");
		GCPCFFICOJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_1");
		DGEFCGMCOPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineSelf");
		IECOOKKNLPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNewRank");
		KCDGAIEEALN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank");
		AOOBCELKIHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNewScore");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		LJKLFIBJGNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNewMax");
		MPKCOJMEAIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreMax");
		MNBFMOHHPOI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnQuit");
		LCFOMOHCNJA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRetry");
		AJAGGLGJNBH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpEffect");
		EMDOLJLHDAJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ColorNum1");
		FNGKPCGCDOE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ColorNum2");
		FDLKBCJGAFM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ColorNum3");
		FBHHNELCJAL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ColorNum4");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		MFHHKJBENNP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line1");
		KFLMEJFKILG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line2");
		LNIOBADIAMH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line3");
		DAMJBODKEPK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line4");
		HBCAICIOFHO = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_1");
		EEJLNMGHIBD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Round");
	}

	[CompilerGenerated]
	private void OFAFIEGBIIE(object BPHHALPPCME)
	{
		int value = MHPCJGKHFHP.IndexOf(HBFJFJMFKOP.get_Item(0).Item1);
		AJAGGLGJNBH.SetInteger("Switch", value);
	}

	public LLEINJMBKBN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		CCJDDPODJCN();
	}
}
