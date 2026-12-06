using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIKMBBAMGJK : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public struct CPCIMECABIO
	{
		public bool DOJOJIEAMOI;

		public List<OMIENPJFNGL> KKMKCKCBHEN;
	}

	public class OMIENPJFNGL
	{
		public uint MMAIMBFFEIL;

		public uint DMNFLGOJGPC;

		public uint GNNMEHDEDEC;

		public OMIENPJFNGL()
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

	public class NDMFJMKLLNB
	{
		[CompilerGenerated]
		private sealed class HDHNKONHFPO
		{
			public OIJFLKHENML itemData;

			public HDHNKONHFPO()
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

			internal void LDNHEEIOIFC()
			{
				NLMJDPDDGON.JLKLAKGIIAK(itemData, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL, null, LEOJMAMPPDH: false, FIODDCNPDGO: false, OEAHHPPIFJI: false, DMOHOGKAKJN: true);
			}
		}

		private GameObject EANLGNOHIBE;

		private Text KDEDNMHEKIJ;

		private Text KPPJMBJHOID;

		private ScrollListChild KGHNMDAFLIB;

		private uint NJNDNJICCGK;

		private MJHJCPICCOD AOLKMAGPBPJ;

		private GameObject KHDLGCKFJJI;

		private bool NLCIDOAOKIG;

		private TextImgColorList GCLDGBDNAPK;

		private TextImgColorList LIPEHOILKHA;

		private void JALDOOEPCMN(GameObject OIAPNLFMIFI)
		{
			HDHNKONHFPO CS_0024_003C_003E8__locals5 = new HDHNKONHFPO();
			LuaBindingNew component = OIAPNLFMIFI.GetComponent<LuaBindingNew>();
			ScrollListChild scrollListChild = component.GMBACJEEACH<ScrollListChild>("mGrpItem");
			Text text = component.GMBACJEEACH<Text>("mTextName");
			GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(NJNDNJICCGK);
			CS_0024_003C_003E8__locals5.itemData = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(NJNDNJICCGK);
			if (CS_0024_003C_003E8__locals5.itemData != null)
			{
				text.text = CS_0024_003C_003E8__locals5.itemData.LOFOELMBDBM.EFBNCCHMFCE;
			}
			Text text2 = component.GMBACJEEACH<Text>("mTextNum");
			int num2;
			int num = (num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(NJNDNJICCGK, 0L));
			if (NLCIDOAOKIG)
			{
				num = (int)Math.Max(0L, num - dataById.JGAEACFOCNA);
			}
			else
			{
				num2 = (int)Math.Max(0L, num2 + dataById.JGAEACFOCNA);
			}
			text2.text = ((dataById.JGAEACFOCNA == 0) ? "∞" : num2.ToString());
			component.GMBACJEEACH<Text>("mCostNum").text = ((dataById.JGAEACFOCNA == 0) ? "-" : dataById.JGAEACFOCNA.ToString());
			Text text3 = component.GMBACJEEACH<Text>("mLeftNum");
			if (dataById.JGAEACFOCNA == 0)
			{
				text3.text = "∞";
			}
			else if (num > 0)
			{
				text3.text = num.ToString();
			}
			else
			{
				string text4 = ColorUtility.ToHtmlStringRGB(Color.red);
				text3.text = "<color=#" + text4 + ">" + num + "</color>";
			}
			if (AOLKMAGPBPJ == null)
			{
				AOLKMAGPBPJ = new MJHJCPICCOD(scrollListChild.transform, OCGOGGDCOFE: true);
			}
			AOLKMAGPBPJ.AGBIEHDPONB(CS_0024_003C_003E8__locals5.itemData, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
			{
				NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals5.itemData, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL, null, LEOJMAMPPDH: false, FIODDCNPDGO: false, OEAHHPPIFJI: false, DMOHOGKAKJN: true);
			}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L, CHEKMPBOPHL: false, HKOEGMLAKNC: true);
		}

		public NDMFJMKLLNB(Transform IIHMKDNGOAA)
		{
			EANLGNOHIBE = IIHMKDNGOAA.gameObject;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			KDEDNMHEKIJ = component.GMBACJEEACH<Text>("mTextType");
			GCLDGBDNAPK = KDEDNMHEKIJ.GetComponent<TextImgColorList>();
			LIPEHOILKHA = component.GMBACJEEACH<TextImgColorList>("mImgBg");
			KPPJMBJHOID = component.GMBACJEEACH<Text>("mTextTitle");
			KGHNMDAFLIB = component.GMBACJEEACH<ScrollListChild>("mGrpItem");
		}

		public void PKBKGFGNFBL(uint CMNBDGFPNIB, uint LIIAEDJDEMG, uint CABMHIFLLGP, bool NIIJCGALMCP)
		{
			NLCIDOAOKIG = NIIJCGALMCP;
			NJNDNJICCGK = CMNBDGFPNIB;
			switch (LIIAEDJDEMG)
			{
			case 1u:
				GCLDGBDNAPK.PNEEPLALPDA(0);
				LIPEHOILKHA.JPMGGLICMPB(0);
				KDEDNMHEKIJ.text = LKPKEOCIFAI.FJHELPGOLFH(6065).NHIJNFCHPLL.EFBNCCHMFCE;
				break;
			case 2u:
				GCLDGBDNAPK.PNEEPLALPDA(1);
				LIPEHOILKHA.JPMGGLICMPB(1);
				KDEDNMHEKIJ.text = LKPKEOCIFAI.FJHELPGOLFH(6066).NHIJNFCHPLL.EFBNCCHMFCE;
				break;
			case 3u:
				GCLDGBDNAPK.PNEEPLALPDA(1);
				LIPEHOILKHA.JPMGGLICMPB(1);
				KDEDNMHEKIJ.text = LKPKEOCIFAI.FJHELPGOLFH(6067).NHIJNFCHPLL.EFBNCCHMFCE;
				break;
			}
			JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(CABMHIFLLGP);
			if (dataById != null)
			{
				KPPJMBJHOID.text = dataById.DJALINLLLHN.EFBNCCHMFCE;
			}
			if (KHDLGCKFJJI == null)
			{
				KHDLGCKFJJI = KGHNMDAFLIB.GHHMGPGKEBD(KGHNMDAFLIB.transform).gameObject;
			}
			JALDOOEPCMN(KHDLGCKFJJI);
		}
	}

	private Button GDAFPBPJKPG;

	private Button OOBJFAIBLBM;

	private SuperChatScrollerController FAALMOIFKAC;

	private CPCIMECABIO HMNJJFJNLEM;

	private void DKOFLGBCGHI()
	{
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		GDAFPBPJKPG = component.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = component.GMBACJEEACH<SuperChatScrollerController>("mScrollListChild_Content");
		GDAFPBPJKPG.OFGHPEHAJFA(GPPHFCCOBHM);
		OOBJFAIBLBM = component.GMBACJEEACH<Transform>("mBtn_XClose").GetComponent<UIContainer>().BAELAHFIHKD();
		OOBJFAIBLBM.OFGHPEHAJFA(GPPHFCCOBHM);
		SuperChatScrollerController fAALMOIFKAC = FAALMOIFKAC;
		fAALMOIFKAC.FNDPOPNPFMI = (Action<LoopListViewItem2ForChat>)Delegate.Combine(fAALMOIFKAC.FNDPOPNPFMI, new Action<LoopListViewItem2ForChat>(MMOFPIEJBJE));
		SuperChatScrollerController fAALMOIFKAC2 = FAALMOIFKAC;
		fAALMOIFKAC2.PLPAJEHLGFB = (Action<int, LoopListViewItem2ForChat>)Delegate.Combine(fAALMOIFKAC2.PLPAJEHLGFB, new Action<int, LoopListViewItem2ForChat>(HEPLFDHMLPC));
	}

	private void HEPLFDHMLPC(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		NDMFJMKLLNB obj = OIAPNLFMIFI.DMLAAAJAFLL as NDMFJMKLLNB;
		OMIENPJFNGL oMIENPJFNGL = HMNJJFJNLEM.KKMKCKCBHEN.get_Item(JFDBEBMJNEE);
		obj.PKBKGFGNFBL(oMIENPJFNGL.MMAIMBFFEIL, oMIENPJFNGL.DMNFLGOJGPC, oMIENPJFNGL.GNNMEHDEDEC, HMNJJFJNLEM.DOJOJIEAMOI);
	}

	private void MMOFPIEJBJE(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		NDMFJMKLLNB iMBDBDFDNLH = new NDMFJMKLLNB(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void GPPHFCCOBHM()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		HMNJJFJNLEM = (CPCIMECABIO)MDOEPDEILIN;
		DKOFLGBCGHI();
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, GPPHFCCOBHM);
		LBOPJCOALEE();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		SuperChatScrollerController fAALMOIFKAC = FAALMOIFKAC;
		fAALMOIFKAC.FNDPOPNPFMI = (Action<LoopListViewItem2ForChat>)Delegate.Remove(fAALMOIFKAC.FNDPOPNPFMI, new Action<LoopListViewItem2ForChat>(MMOFPIEJBJE));
		SuperChatScrollerController fAALMOIFKAC2 = FAALMOIFKAC;
		fAALMOIFKAC2.PLPAJEHLGFB = (Action<int, LoopListViewItem2ForChat>)Delegate.Remove(fAALMOIFKAC2.PLPAJEHLGFB, new Action<int, LoopListViewItem2ForChat>(HEPLFDHMLPC));
	}

	public MIKMBBAMGJK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Not a type handle*/;
	}

	private void LBOPJCOALEE()
	{
		FAALMOIFKAC.NDHGHLJMJKB = HMNJJFJNLEM.KKMKCKCBHEN.Count;
		FAALMOIFKAC.OOBMAFNFHCM();
	}
}
