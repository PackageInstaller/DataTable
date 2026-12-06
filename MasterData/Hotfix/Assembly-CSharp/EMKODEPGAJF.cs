using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EMKODEPGAJF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JOFMHHHLBDC
	{
		public uint MPLMLPNCBLE;

		public JOFMHHHLBDC()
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

	[CompilerGenerated]
	private sealed class OGIENLBHKOC
	{
		public EMKODEPGAJF _003C_003E4__this;

		public bool needConfirm;

		public FPMEMJGMAJF _003C_003E9__1;

		public OGIENLBHKOC()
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

		internal void FFCFPAHMLDO(int no)
		{
			if (no.PDGJBGCPCDD())
			{
				GOCBCCGGLMO.DGLPLMEJKOP lCHDHKPOFMB = new GOCBCCGGLMO.DGLPLMEJKOP
				{
					MPLMLPNCBLE = _003C_003E4__this.IBEGCIBBLBF
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportChipStrengthenSuccessDialog, lCHDHKPOFMB, 0u, _003C_003E4__this.HFAKLOGEFPC);
			}
		}

		internal void ECGMCDLKPDN(object o)
		{
			_003C_003E4__this.OBBAHOMKLNP();
			Singleton<CDKEAIBCBLG>.Instance.NKKNKAEAIEO(_003C_003E4__this.IBEGCIBBLBF, _003C_003E4__this.NDDEONBHDOI, needConfirm, (int no) =>
			{
				if (no.PDGJBGCPCDD())
				{
					GOCBCCGGLMO.DGLPLMEJKOP lCHDHKPOFMB = new GOCBCCGGLMO.DGLPLMEJKOP
					{
						MPLMLPNCBLE = _003C_003E4__this.IBEGCIBBLBF
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportChipStrengthenSuccessDialog, lCHDHKPOFMB, 0u, _003C_003E4__this.HFAKLOGEFPC);
				}
			});
		}
	}

	private uint IBEGCIBBLBF;

	private List<uint> NDDEONBHDOI = new List<uint>();

	private HashSet<uint> LIMBEHGKKJK = new HashSet<uint>();

	private HashSet<uint> LGAHOEJHLGE = new HashSet<uint>();

	private HashSet<uint> NNAJDCPDOEL = new HashSet<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDOJMGPBKOJ;

	private Text HBNPOILGGGJ;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private Image GBNBNGCCKIE;

	private Image JNEAKPBDAOL;

	private Text DCLHIBHKHKB;

	private Text OLHEHCEJDAD;

	private ScrollListChild IFBMJMHFBHJ;

	private ScrollListChild KOAOKFEEHHA;

	private Text BHLKDEBBJAB;

	private Image IJCJOJBOPFF;

	private Image LLJCAKGIHOG;

	private Image PBCLPEGNIAK;

	private UIRichText IKJBHMPEFEE;

	private Button MONCEPKNHGF;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDOJMGPBKOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MatName");
		HBNPOILGGGJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MatNum");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		GBNBNGCCKIE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BreakNum1");
		JNEAKPBDAOL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BreakNum2");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		OLHEHCEJDAD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Now");
		IFBMJMHFBHJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttributeItem");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		BHLKDEBBJAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Next");
		IJCJOJBOPFF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarBg");
		LLJCAKGIHOG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarPreview");
		PBCLPEGNIAK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarCurr");
		IKJBHMPEFEE = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mUIRichText_Text_Des");
		MONCEPKNHGF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStrengthen");
	}

	public EMKODEPGAJF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IBEGCIBBLBF = ((JOFMHHHLBDC)BLBAOLKJKLI.CEGOMBCLFEM).MPLMLPNCBLE;
	}

	[CompilerGenerated]
	private void LIOCFCAJGFG(GameObject BPHHALPPCME)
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
	private void OBPKFAGAFPM(GameObject BPHHALPPCME)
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(MONCEPKNHGF).onClick = PLDEKMIFBBM;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = (GameObject BPHHALPPCME) =>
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
		};
		GFPDJEOLCMC gFPDJEOLCMC = Singleton<CDKEAIBCBLG>.Instance.HOELKAKAAKO(IBEGCIBBLBF);
		EGAJENCNBJL eGAJENCNBJL = gFPDJEOLCMC.INPCDELNIBI();
		DJLMPMPJEBI dJLMPMPJEBI = gFPDJEOLCMC.JIEKDHBDPCB();
		DJLMPMPJEBI dJLMPMPJEBI2 = gFPDJEOLCMC.BMHDJIOLBML();
		uint num = dJLMPMPJEBI.GFIJHLCFOMD - dJLMPMPJEBI2.GFIJHLCFOMD;
		NDDEONBHDOI.Clear();
		foreach (GFPDJEOLCMC item in Singleton<CDKEAIBCBLG>.Instance.PJLKEKFBLOK())
		{
			if (item.MCGAGLHLLPG != gFPDJEOLCMC.MCGAGLHLLPG || gFPDJEOLCMC.BJHIGAPDGBP == item.BJHIGAPDGBP)
			{
				continue;
			}
			NDDEONBHDOI.Add(item.BJHIGAPDGBP);
			foreach (ALFOOBAFOFO item2 in Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE)
			{
				foreach (uint item3 in item2.FIIBMIKDFLK)
				{
					if (item3 == item.BJHIGAPDGBP)
					{
						LGAHOEJHLGE.Add(item.BJHIGAPDGBP);
					}
				}
			}
			if (item.ABNCCEFKMDP != 0)
			{
				LIMBEHGKKJK.Add(item.BJHIGAPDGBP);
			}
			if (item.GMAAODLDPNI)
			{
				NNAJDCPDOEL.Add(item.BJHIGAPDGBP);
			}
			if (NDDEONBHDOI.Count >= num)
			{
				break;
			}
		}
		num = (uint)Mathf.Min(NDDEONBHDOI.Count, num);
		num = (uint)Mathf.Max(num, 1f);
		uint num2 = num + dJLMPMPJEBI2.GFIJHLCFOMD;
		DJLMPMPJEBI dJLMPMPJEBI3 = null;
		foreach (uint item4 in LKPKEOCIFAI.IMHCBMNFPIM.GetDataById(gFPDJEOLCMC.MCGAGLHLLPG).BJHIGAPDGBP)
		{
			DJLMPMPJEBI dataById = LKPKEOCIFAI.BNJMKFADMKO.GetDataById(item4);
			if (dataById.GFIJHLCFOMD == num2)
			{
				dJLMPMPJEBI3 = dataById;
			}
		}
		LDOJMGPBKOJ.text = JPKBLHJDOAI.MEKONCAOKFG(eGAJENCNBJL.LOFOELMBDBM);
		HBNPOILGGGJ.text = $"{NDDEONBHDOI.Count}/{num}";
		GBNBNGCCKIE.sprite = APCFNMEIDEM.IEBFHBLONCB($"Img_BreakNum{num2 + 1}");
		JNEAKPBDAOL.sprite = APCFNMEIDEM.IEBFHBLONCB($"Img_BreakNum{num2 + 1}");
		HOOKCBGHHLC hOOKCBGHHLC = gFPDJEOLCMC.CMFKNPKNIGO();
		HOOKCBGHHLC hOOKCBGHHLC2 = LKPKEOCIFAI.FHDAGNCLMFK(dJLMPMPJEBI3.BOEJKPDMCBH);
		DCLHIBHKHKB.text = hOOKCBGHHLC2.LOFOELMBDBM.EFBNCCHMFCE;
		OLHEHCEJDAD.text = $"Lv.{hOOKCBGHHLC.JJDBINEHHEK}";
		BHLKDEBBJAB.text = $"Lv.{hOOKCBGHHLC2.JJDBINEHHEK}";
		string text = EOICOPLMKAL.JGDNDCLHBNO(hOOKCBGHHLC2.IHCHOJFOAAJ);
		IKJBHMPEFEE.EDGMLECEGOB(null);
		IKJBHMPEFEE.text = text;
		DevelopProperty[] array = NALGPDJGEOG.OPFBNANPLAJ;
		foreach (DevelopProperty developProperty in array)
		{
			int num4 = DHCBOKOAOOE.DBCGCFFKLEO(dJLMPMPJEBI3.NJAPFKJDJBP, developProperty);
			if (num4 != 0)
			{
				int iMBDBDFDNLH = num4;
				int iMBDBDFDNLH2 = DHCBOKOAOOE.DBCGCFFKLEO(dJLMPMPJEBI2.NJAPFKJDJBP, developProperty);
				DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(developProperty.OCIGKCMKFJN());
				LuaBindingNew component = IFBMJMHFBHJ.GHHMGPGKEBD().GetComponent<LuaBindingNew>();
				component.GMBACJEEACH<Text>("mText_Name").text = dOJMNCEFIOO.JNBNDPLPCHO.EFBNCCHMFCE;
				string text2 = iMBDBDFDNLH.ToString();
				string text3 = iMBDBDFDNLH2.ToString();
				if (dOJMNCEFIOO.PEHPKKFOKGN == 2)
				{
					text2 = MHCKECCEIAH.BJCPODKDEGO(iMBDBDFDNLH);
					text3 = MHCKECCEIAH.BJCPODKDEGO(iMBDBDFDNLH2);
				}
				component.GMBACJEEACH<Text>("mText_Next").text = text2;
				component.GMBACJEEACH<Text>("mText_Now").text = text3;
			}
		}
		new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD()).AGBIEHDPONB(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(gFPDJEOLCMC.MCGAGLHLLPG), 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		uint num5 = dJLMPMPJEBI.GFIJHLCFOMD + 1;
		IJCJOJBOPFF.material.SetFloat("_Segments", num5);
		LLJCAKGIHOG.material.SetFloat("_Segments", num5);
		PBCLPEGNIAK.material.SetFloat("_Segments", num5);
		if (num5 % 2 == 0)
		{
			IJCJOJBOPFF.material.SetFloat("_Rotation", 360 / num5 / 2);
			LLJCAKGIHOG.material.SetFloat("_Rotation", 360 / num5 / 2);
			PBCLPEGNIAK.material.SetFloat("_Rotation", 360 / num5 / 2);
		}
		else
		{
			IJCJOJBOPFF.material.SetFloat("_Rotation", 0f);
			LLJCAKGIHOG.material.SetFloat("_Rotation", 0f);
			PBCLPEGNIAK.material.SetFloat("_Rotation", 0f);
		}
		PBCLPEGNIAK.fillAmount = (float)(dJLMPMPJEBI2.GFIJHLCFOMD + 1) / (float)num5;
		LLJCAKGIHOG.fillAmount = (float)(dJLMPMPJEBI3.GFIJHLCFOMD + 1) / (float)num5;
	}

	private void BLDKACPOGLN(bool GDAADPHHMEF)
	{
		OGIENLBHKOC CS_0024_003C_003E8__locals8 = new OGIENLBHKOC();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.needConfirm = GDAADPHHMEF;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object o) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.OBBAHOMKLNP();
			Singleton<CDKEAIBCBLG>.Instance.NKKNKAEAIEO(CS_0024_003C_003E8__locals8._003C_003E4__this.IBEGCIBBLBF, CS_0024_003C_003E8__locals8._003C_003E4__this.NDDEONBHDOI, CS_0024_003C_003E8__locals8.needConfirm, (int no) =>
			{
				if (no.PDGJBGCPCDD())
				{
					GOCBCCGGLMO.DGLPLMEJKOP lCHDHKPOFMB = new GOCBCCGGLMO.DGLPLMEJKOP
					{
						MPLMLPNCBLE = CS_0024_003C_003E8__locals8._003C_003E4__this.IBEGCIBBLBF
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportChipStrengthenSuccessDialog, lCHDHKPOFMB, 0u, CS_0024_003C_003E8__locals8._003C_003E4__this.HFAKLOGEFPC);
				}
			});
		});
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

	private void PLDEKMIFBBM(GameObject PJIBLJBPEAO)
	{
		if (NDDEONBHDOI.Count <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(821038));
		}
		else if (LIMBEHGKKJK.Count > 0 || NNAJDCPDOEL.Count > 0 || LGAHOEJHLGE.Count > 0)
		{
			LOEFELBCDJL.JHFADCICPPN jHFADCICPPN = new LOEFELBCDJL.JHFADCICPPN();
			jHFADCICPPN.NFGIOIFGBHL = LGAHOEJHLGE;
			jHFADCICPPN.FNIEJJNLCDF = NNAJDCPDOEL;
			jHFADCICPPN.NNCAANMCPEJ = LIMBEHGKKJK;
			jHFADCICPPN.JJKNCOLEFOO = () =>
			{
				BLDKACPOGLN(GDAADPHHMEF: true);
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryDecomposeSupportChipDialog, jHFADCICPPN, 0u, HFAKLOGEFPC);
		}
		else
		{
			BLDKACPOGLN(GDAADPHHMEF: false);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void OFMJPDEGOED()
	{
		BLDKACPOGLN(GDAADPHHMEF: true);
	}
}
