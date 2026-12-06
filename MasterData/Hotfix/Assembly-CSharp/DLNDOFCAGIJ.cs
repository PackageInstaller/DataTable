using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DLNDOFCAGIJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class EFCGFCMBECN
	{
		public DLNDOFCAGIJ _003C_003E4__this;

		public string spineName;

		public EFCGFCMBECN()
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

		internal void JEDOOPEMABG(string path, Object obj, object userData)
		{
			if (obj == null)
			{
				LoggerHelper.Info("加载失败");
				return;
			}
			_003C_003E4__this.BDADFOGMDCG = obj as GameObject;
			if (_003C_003E4__this.BDADFOGMDCG == null)
			{
				LoggerHelper.Info("加载" + path + "失败");
				return;
			}
			GFSpineUI component = _003C_003E4__this.BDADFOGMDCG.GetComponent<GFSpineUI>();
			if (component != null)
			{
				component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				component.PBEDHJLFBHF(spineName);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
			}
			_003C_003E4__this.BDADFOGMDCG.transform.SetParent(_003C_003E4__this.FFIDCAMBALF, worldPositionStays: false);
		}
	}

	[CompilerGenerated]
	private sealed class COPMADCGNFM
	{
		public DLNDOFCAGIJ _003C_003E4__this;

		public int index;

		public EHCBLGCHOFC abilityItem;

		internal void BICOMKGPMGH(GameObject x)
		{
			_003C_003E4__this.CFHIPHDPNFF(index, abilityItem, abilityItem.DMLAAAJAFLL);
		}

		public COPMADCGNFM()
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

	private IIPNIKLEMEM AMMIMNMLBLG;

	private List<IKACDEAPLHP> FCCMGGKBJJD = new List<IKACDEAPLHP>();

	private List<EHCBLGCHOFC> IFBDKAALJCN = new List<EHCBLGCHOFC>();

	private EHCBLGCHOFC OHBFEAFPFJJ;

	private IKACDEAPLHP CFIDNLABHBF;

	private GameObject BDADFOGMDCG;

	private int ONNHPOMNNNB;

	private const string JFEEEOHHMLN = "{0}_RichManSelectedAbility_{1}";

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private RectTransform FFIDCAMBALF;

	private Text DNALLNIFAHO;

	private Text EGGFMCMCMOK;

	private Button LKCDBAIEFKO;

	private RectTransform JEBCEHIOMLB;

	private Text IADLJMFMNIA;

	private RectTransform EMIBACPOLIB;

	private Text LAIGELNLMIO;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		FFIDCAMBALF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Enemy");
		DNALLNIFAHO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuffName");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		JEBCEHIOMLB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuff");
		IADLJMFMNIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Buff");
		EMIBACPOLIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDebuff");
		LAIGELNLMIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DeBuff");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
	}

	public void NCPEDIMDCEF()
	{
		if (AMMIMNMLBLG.PAPJDGEPNMB == 2)
		{
			JEBCEHIOMLB.KJKHOEOBEPE(JLDANEKNAAH: false);
			EMIBACPOLIB.KJKHOEOBEPE(JLDANEKNAAH: true);
			LAIGELNLMIO.text = HOMJKCMHFCE.OEFJKLGKDEC(410175);
			return;
		}
		HCPMEFFIMNA dataById = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(AMMIMNMLBLG.INEFIDJFIOM);
		if (dataById != null)
		{
			JEBCEHIOMLB.KJKHOEOBEPE(dataById.PAPJDGEPNMB == 1);
			EMIBACPOLIB.KJKHOEOBEPE(dataById.PAPJDGEPNMB == 2);
			IADLJMFMNIA.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
			LAIGELNLMIO.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		}
	}

	public DLNDOFCAGIJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			AMMIMNMLBLG = BLBAOLKJKLI.CEGOMBCLFEM as IIPNIKLEMEM;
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

	public void JNMGMILBDKB()
	{
		EFCGFCMBECN CS_0024_003C_003E8__locals9 = new EFCGFCMBECN();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.spineName = BPEABJHNNOE.NPEBKAIHMNJ();
		if (BDADFOGMDCG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BDADFOGMDCG);
		}
		Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(CS_0024_003C_003E8__locals9.spineName, (string path, Object obj, object userData) =>
		{
			if (obj == null)
			{
				LoggerHelper.Info("加载失败");
			}
			else
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.BDADFOGMDCG = obj as GameObject;
				if (CS_0024_003C_003E8__locals9._003C_003E4__this.BDADFOGMDCG == null)
				{
					LoggerHelper.Info("加载" + path + "失败");
				}
				else
				{
					GFSpineUI component = CS_0024_003C_003E8__locals9._003C_003E4__this.BDADFOGMDCG.GetComponent<GFSpineUI>();
					if (component != null)
					{
						component.DFGBMGNIAOB(NMBFAHLNFFF: true);
						component.PBEDHJLFBHF(CS_0024_003C_003E8__locals9.spineName);
						component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
					}
					CS_0024_003C_003E8__locals9._003C_003E4__this.BDADFOGMDCG.transform.SetParent(CS_0024_003C_003E8__locals9._003C_003E4__this.FFIDCAMBALF, worldPositionStays: false);
				}
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		BLNADMDHGNK();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<HNODGCDADKL>.Instance.CPKCHBLHAGM(AMMIMNMLBLG.IHCHOJFOAAJ, CFIDNLABHBF.IHCHOJFOAAJ, (int JENJHNLHGFO) =>
			{
				if (JENJHNLHGFO == -1000001)
				{
					Singleton<HNODGCDADKL>.Instance.NJEHFFAAOJP = AMMIMNMLBLG.IHCHOJFOAAJ;
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityTourChrStartDialog);
					Singleton<FBMILMFLJFI>.Instance.EFILPNDHIDP(AMMIMNMLBLG.IHCHOJFOAAJ, Singleton<HNODGCDADKL>.Instance.DHIALHLNLFH);
				}
			});
		};
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new EHCBLGCHOFC(OIAPNLFMIFI.HEBBAPGFALO);
	}

	private void CCFDCBCOGGP(IKACDEAPLHP GGIAKEEHKMJ)
	{
		HCPMEFFIMNA dataById = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(GGIAKEEHKMJ.AIGDKNCFJMJ[0]);
		DNALLNIFAHO.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		EGGFMCMCMOK.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
	}

	public void BCOKBMGAOPD()
	{
		FCCMGGKBJJD.Clear();
		foreach (IKACDEAPLHP item in LKPKEOCIFAI.DCAIEEHFIEN.GetList())
		{
			if (item.DJGPNFNMKKD == Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.BEDBACABAJI)
			{
				FCCMGGKBJJD.Add(item);
			}
		}
		ONNHPOMNNNB = GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_RichManSelectedAbility_{Singleton<HNODGCDADKL>.Instance.CALMBONCKAC}");
		if (ONNHPOMNNNB < 0 || ONNHPOMNNNB >= FCCMGGKBJJD.Count)
		{
			ONNHPOMNNNB = 0;
		}
		else if (FCCMGGKBJJD.get_Item(ONNHPOMNNNB).KIAJINHPELL != 0 && !Singleton<HNODGCDADKL>.Instance.LGCNBBKOJNI(FCCMGGKBJJD.get_Item(ONNHPOMNNNB).KIAJINHPELL))
		{
			ONNHPOMNNNB = 0;
		}
		CMKMNMPAKDE.NDHGHLJMJKB = FCCMGGKBJJD.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < IFBDKAALJCN.Count; i++)
		{
			IFBDKAALJCN.get_Item(i).MHEEICBDOEE();
		}
		IFBDKAALJCN.Clear();
		if (BDADFOGMDCG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BDADFOGMDCG);
			BDADFOGMDCG = null;
		}
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		COPMADCGNFM CS_0024_003C_003E8__locals18 = new COPMADCGNFM();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.index = JFDBEBMJNEE;
		if (IFBDKAALJCN.Count > CS_0024_003C_003E8__locals18.index)
		{
			CS_0024_003C_003E8__locals18.abilityItem = IFBDKAALJCN.get_Item(CS_0024_003C_003E8__locals18.index);
		}
		else
		{
			CS_0024_003C_003E8__locals18.abilityItem = OIAPNLFMIFI.DMLAAAJAFLL as EHCBLGCHOFC;
			IFBDKAALJCN.Add(CS_0024_003C_003E8__locals18.abilityItem);
		}
		CS_0024_003C_003E8__locals18.abilityItem.PKBKGFGNFBL(FCCMGGKBJJD.get_Item(CS_0024_003C_003E8__locals18.index));
		MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals18.abilityItem.IIOABMACGMK).onClick = (GameObject x) =>
		{
			CS_0024_003C_003E8__locals18._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals18.index, CS_0024_003C_003E8__locals18.abilityItem, CS_0024_003C_003E8__locals18.abilityItem.DMLAAAJAFLL);
		};
		if (CS_0024_003C_003E8__locals18.index == ONNHPOMNNNB)
		{
			CFHIPHDPNFF(CS_0024_003C_003E8__locals18.index, CS_0024_003C_003E8__locals18.abilityItem, CS_0024_003C_003E8__locals18.abilityItem.DMLAAAJAFLL);
		}
	}

	private void CFHIPHDPNFF(int JFDBEBMJNEE, EHCBLGCHOFC IFJINHIKFGC, IKACDEAPLHP GGIAKEEHKMJ)
	{
		if (CFIDNLABHBF != null && CFIDNLABHBF.IHCHOJFOAAJ == GGIAKEEHKMJ.IHCHOJFOAAJ)
		{
			return;
		}
		if (GGIAKEEHKMJ.KIAJINHPELL != 0 && !Singleton<HNODGCDADKL>.Instance.LGCNBBKOJNI(GGIAKEEHKMJ.KIAJINHPELL))
		{
			PDOCNHDPILG.DLPJCGHFIBL(GGIAKEEHKMJ.IPKLIIIABPE.EFBNCCHMFCE);
			return;
		}
		if (OHBFEAFPFJJ != null)
		{
			OHBFEAFPFJJ.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		CFIDNLABHBF = GGIAKEEHKMJ;
		OHBFEAFPFJJ = IFJINHIKFGC;
		OHBFEAFPFJJ.NKKEJDKGIKJ(GFDABLKFBKG: true);
		OHBFEAFPFJJ.EOKFAGFHLHN();
		CCFDCBCOGGP(GGIAKEEHKMJ);
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_RichManSelectedAbility_{Singleton<HNODGCDADKL>.Instance.CALMBONCKAC}", JFDBEBMJNEE);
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

	public void BLNADMDHGNK()
	{
		BCOKBMGAOPD();
		JNMGMILBDKB();
		NCPEDIMDCEF();
	}

	[CompilerGenerated]
	private void MOCAPGKPBPK(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			Singleton<HNODGCDADKL>.Instance.NJEHFFAAOJP = AMMIMNMLBLG.IHCHOJFOAAJ;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityTourChrStartDialog);
			Singleton<FBMILMFLJFI>.Instance.EFILPNDHIDP(AMMIMNMLBLG.IHCHOJFOAAJ, Singleton<HNODGCDADKL>.Instance.DHIALHLNLFH);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void BFCALFDIPGG(GameObject PJIBLJBPEAO)
	{
		Singleton<HNODGCDADKL>.Instance.CPKCHBLHAGM(AMMIMNMLBLG.IHCHOJFOAAJ, CFIDNLABHBF.IHCHOJFOAAJ, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				Singleton<HNODGCDADKL>.Instance.NJEHFFAAOJP = AMMIMNMLBLG.IHCHOJFOAAJ;
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityTourChrStartDialog);
				Singleton<FBMILMFLJFI>.Instance.EFILPNDHIDP(AMMIMNMLBLG.IHCHOJFOAAJ, Singleton<HNODGCDADKL>.Instance.DHIALHLNLFH);
			}
		});
	}
}
