using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EBHLEAMECCI : EHKDLBMHLFP
{
	[CompilerGenerated]
	private sealed class AECCKFNEPFO
	{
		public GPIAEFBODDC step;

		public AECCKFNEPFO()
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

		internal void HICNBIHLGOL(MJHJCPICCOD com)
		{
			Singleton<MKEEOCNKMMM>.Instance.CPCNBFMPLDE(step.IHCHOJFOAAJ);
		}
	}

	private long DFENLGALDEA;

	private uint EMOEHKBLDPE;

	private AGOFPLGPKPD DAOPIELGJLD;

	private List<AGOFPLGPKPD> HGKJJODBDFJ = new List<AGOFPLGPKPD>();

	private List<GOOCNOKHLLB> CIPKMMJPNCF = new List<GOOCNOKHLLB>();

	private List<MJHJCPICCOD> GDFKNIDIJAP = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button EBKJPOHGDOK;

	private UICountdown AEAEMNGPIFA;

	private ScrollListChild EHMFICHCPGB;

	private Text AMFPGGLMNAH;

	private Image HPCKLOCNBFE;

	private RectTransform KCPDPDDLBBB;

	private RectTransform MPNCOFNJBLE;

	private Button GDAFPBPJKPG;

	private AutoScrollFade APHJGJJEDNA;

	private ScrollListChild PJELKAAHGML;

	private void BLNADMDHGNK()
	{
		List<BNOJCLFBGHP> list = LKPKEOCIFAI.JBJAINABLGI.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			BNOJCLFBGHP bNOJCLFBGHP = list.get_Item(i);
			bool kGLHBNLBMMA = Singleton<MKEEOCNKMMM>.Instance.MPOKDJOHPLD(bNOJCLFBGHP.IHCHOJFOAAJ);
			bool kGLHBNLBMMA2 = Singleton<MKEEOCNKMMM>.Instance.BLAOLLKKBDK(bNOJCLFBGHP.IHCHOJFOAAJ);
			HGKJJODBDFJ.get_Item(i).OHCIPMJEGKO(kGLHBNLBMMA);
			HGKJJODBDFJ.get_Item(i).LNNKGPBOHMF(kGLHBNLBMMA2);
		}
		HOHOPBDLHME();
	}

	private void HOHOPBDLHME()
	{
		JJDHLIPINEL();
		int num = 0;
		uint num2 = Singleton<MKEEOCNKMMM>.Instance.CAFCHGOJFFJ();
		long count = LKPKEOCIFAI.JBJAINABLGI.Count;
		for (int i = 0; i < count; i++)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.JBJAINABLGI.GetDataById(i + 1).JFHGPAIMHEA;
			num += repeatedField.Count;
		}
		AMFPGGLMNAH.text = $"{num2}/{num}";
		List<int> list = new List<int>();
		int num3 = 0;
		List<GPIAEFBODDC> list2 = LKPKEOCIFAI.IDBHODNNKLJ.GetList();
		for (int j = 0; j < list2.Count; j++)
		{
			AECCKFNEPFO CS_0024_003C_003E8__locals8 = new AECCKFNEPFO();
			CS_0024_003C_003E8__locals8.step = list2.get_Item(j);
			RectTransform rectTransform = UnityEngine.Object.Instantiate(KCPDPDDLBBB, MPNCOFNJBLE);
			rectTransform.gameObject.SetActive(value: true);
			rectTransform.transform.Find("GrpText/Text_Num").GetComponent<Text>().text = CS_0024_003C_003E8__locals8.step.KMGIDJIJBOL.ToString();
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(rectTransform.transform.Find("GrpItem"), OCGOGGDCOFE: true);
			foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals8.step.NLDIEBOKMDP)
			{
				_ = item.Key;
				_ = item.Value;
				mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			}
			int num4 = -460;
			int num5 = 920;
			Transform transform = rectTransform.transform;
			transform.localPosition = new Vector3((float)num4 + (float)num5 * (((float)j + 1f) / (float)list2.Count), transform.localPosition.y, 0f);
			mJHJCPICCOD.OEHACFHOMIH(CEBFNMDHFAA: false);
			mJHJCPICCOD.OEHACFHOMIH(CEBFNMDHFAA: false);
			if (num2 >= CS_0024_003C_003E8__locals8.step.KMGIDJIJBOL)
			{
				if (!Singleton<MKEEOCNKMMM>.Instance.IPLBONLPFBP(CS_0024_003C_003E8__locals8.step.IHCHOJFOAAJ))
				{
					mJHJCPICCOD.PPCLPDHBEPJ((MJHJCPICCOD com) =>
					{
						Singleton<MKEEOCNKMMM>.Instance.CPCNBFMPLDE(CS_0024_003C_003E8__locals8.step.IHCHOJFOAAJ);
					});
					mJHJCPICCOD.LIECKMJFODD(JMIBAFKJDJF: true);
				}
				else
				{
					mJHJCPICCOD.OEHACFHOMIH(CEBFNMDHFAA: true);
				}
			}
			GDFKNIDIJAP.Add(mJHJCPICCOD);
			list.Add((int)CS_0024_003C_003E8__locals8.step.KMGIDJIJBOL - num3);
			num3 = (int)CS_0024_003C_003E8__locals8.step.KMGIDJIJBOL;
		}
		float num6 = 0f;
		float num7 = 1f / (float)list2.Count;
		for (int num8 = 0; num8 < list.Count; num8++)
		{
			if (num2 >= list.get_Item(num8))
			{
				num6 += num7;
				num2 -= (uint)list.get_Item(num8);
				continue;
			}
			num6 += (float)num2 * 1f / (float)list.get_Item(num8) * num7;
			break;
		}
		HPCKLOCNBFE.fillAmount = num6;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		OJEBPCEDGBL();
		BFMLDBBMELJ();
		DFCLAJHAKPH();
		HOHOPBDLHME();
		PEFEECLIDJG();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		EHMFICHCPGB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_TaskContent");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		HPCKLOCNBFE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ProgressBar");
		KCPDPDDLBBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mRewardItem");
		MPNCOFNJBLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StepRewards");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		APHJGJJEDNA = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mTrans_AutoFade");
		PJELKAAHGML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabBtn");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public EBHLEAMECCI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			DFENLGALDEA = (long)BLBAOLKJKLI.CEGOMBCLFEM;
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void MEJDGDBDICM()
	{
		Singleton<MKEEOCNKMMM>.Instance.LPMJBJNIIGE();
		BLNADMDHGNK();
		FJJOIAIDANB(EMOEHKBLDPE, HMKIGLJEGNK: true);
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GPHNFJHIPEF;
	}

	private void FCLHDLIDHAN()
	{
		for (int num = CIPKMMJPNCF.Count - 1; num >= 0; num--)
		{
			CIPKMMJPNCF.get_Item(num).MHEEICBDOEE();
		}
		CIPKMMJPNCF.Clear();
	}

	protected override long DMOHGDOLALP()
	{
		return DFENLGALDEA;
	}

	[CompilerGenerated]
	private void LJAGBGBHKJE()
	{
		Singleton<MKEEOCNKMMM>.Instance.LPMJBJNIIGE();
		BLNADMDHGNK();
	}

	private void MOFCONBGMND(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			Singleton<MKEEOCNKMMM>.Instance.LPMJBJNIIGE();
			BLNADMDHGNK();
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void HNPILLMBDAK(int JFDBEBMJNEE)
	{
		BNOJCLFBGHP bNOJCLFBGHP = LKPKEOCIFAI.JBJAINABLGI.GetList().get_Item(JFDBEBMJNEE);
		uint num = Singleton<MKEEOCNKMMM>.Instance.FPDLNCNNAMM().KJCMEPFCJDE;
		if (Singleton<MKEEOCNKMMM>.Instance.NCJBNMHJCJE(bNOJCLFBGHP.BJHIGAPDGBP))
		{
			uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			DateTime dateTime = ((DKPKAKAEJLO.ODOGCFLNIEM(num2).Hour < 5) ? DKPKAKAEJLO.ODOGCFLNIEM(num2 + 86400 * (bNOJCLFBGHP.BJHIGAPDGBP - num - 1)) : DKPKAKAEJLO.ODOGCFLNIEM(num2 + 86400 * (bNOJCLFBGHP.BJHIGAPDGBP - num)));
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260021), dateTime.Month, dateTime.Day));
			return;
		}
		if (DAOPIELGJLD != null)
		{
			DAOPIELGJLD.LIFGEAPPCNK(NGADOECMJMP: true);
		}
		FJJOIAIDANB(bNOJCLFBGHP.IHCHOJFOAAJ);
		HGKJJODBDFJ.get_Item(JFDBEBMJNEE).LIFGEAPPCNK(NGADOECMJMP: false);
		DAOPIELGJLD = HGKJJODBDFJ.get_Item(JFDBEBMJNEE);
		EMOEHKBLDPE = bNOJCLFBGHP.BJHIGAPDGBP;
	}

	private void GPHNFJHIPEF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void FHFFPEKHGMJ()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6005u, MOFCONBGMND);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, AGAJLEOLIGO);
	}

	private void AGAJLEOLIGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			Singleton<MKEEOCNKMMM>.Instance.LPMJBJNIIGE();
			BLNADMDHGNK();
			FJJOIAIDANB(EMOEHKBLDPE, HMKIGLJEGNK: true);
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void CCKIFCANLOO()
	{
		for (int num = HGKJJODBDFJ.Count - 1; num >= 0; num--)
		{
			HGKJJODBDFJ.get_Item(num).MHEEICBDOEE();
		}
		HGKJJODBDFJ.Clear();
	}

	private void BFMLDBBMELJ()
	{
		CCKIFCANLOO();
		List<BNOJCLFBGHP> list = LKPKEOCIFAI.JBJAINABLGI.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			BNOJCLFBGHP bNOJCLFBGHP = list.get_Item(i);
			Transform iIHMKDNGOAA = PJELKAAHGML.GHHMGPGKEBD();
			FADFLBJMJCN dMLAAAJAFLL = new FADFLBJMJCN
			{
				JGHOMMNALCB = (int)(bNOJCLFBGHP.BJHIGAPDGBP - 1),
				BPNKIHNBAED = HNPILLMBDAK,
				MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(bNOJCLFBGHP.MOLMKCBPIAH)
			};
			AGOFPLGPKPD aGOFPLGPKPD = new AGOFPLGPKPD(iIHMKDNGOAA, dMLAAAJAFLL);
			bool kGLHBNLBMMA = Singleton<MKEEOCNKMMM>.Instance.NCJBNMHJCJE(bNOJCLFBGHP.IHCHOJFOAAJ);
			bool kGLHBNLBMMA2 = Singleton<MKEEOCNKMMM>.Instance.MPOKDJOHPLD(bNOJCLFBGHP.IHCHOJFOAAJ);
			bool kGLHBNLBMMA3 = Singleton<MKEEOCNKMMM>.Instance.BLAOLLKKBDK(bNOJCLFBGHP.IHCHOJFOAAJ);
			aGOFPLGPKPD.CPLMKGKHOAA(kGLHBNLBMMA);
			aGOFPLGPKPD.OHCIPMJEGKO(kGLHBNLBMMA2);
			aGOFPLGPKPD.LNNKGPBOHMF(kGLHBNLBMMA3);
			HGKJJODBDFJ.Add(aGOFPLGPKPD);
		}
	}

	private void DFCLAJHAKPH()
	{
		for (int num = HGKJJODBDFJ.Count - 1; num >= 0; num--)
		{
			uint nPFIMMGKEMM = (uint)(num + 1);
			bool flag = Singleton<MKEEOCNKMMM>.Instance.NCJBNMHJCJE(nPFIMMGKEMM);
			bool flag2 = Singleton<MKEEOCNKMMM>.Instance.IBNBAJCHHJP(nPFIMMGKEMM);
			if (!flag & flag2)
			{
				HNPILLMBDAK(num);
				return;
			}
		}
		HNPILLMBDAK(0);
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(6005u, MOFCONBGMND);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, AGAJLEOLIGO);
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

	private void JJDHLIPINEL()
	{
		for (int num = GDFKNIDIJAP.Count - 1; num >= 0; num--)
		{
			GDFKNIDIJAP.get_Item(num).MHEEICBDOEE();
		}
		GDFKNIDIJAP.Clear();
	}

	private void FJJOIAIDANB(uint IHCHOJFOAAJ, bool HMKIGLJEGNK = false)
	{
		FCLHDLIDHAN();
		List<uint> list = CPCHHGOFGPK.KNCONLNNDEP(LKPKEOCIFAI.JBJAINABLGI.GetDataById(IHCHOJFOAAJ).JFHGPAIMHEA.ToList(), JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Back);
		for (int i = 0; i < list.Count; i++)
		{
			GOOCNOKHLLB gOOCNOKHLLB = new GOOCNOKHLLB(EHMFICHCPGB.GHHMGPGKEBD());
			gOOCNOKHLLB.PKBKGFGNFBL(list.get_Item(i));
			CIPKMMJPNCF.Add(gOOCNOKHLLB);
		}
		if (!HMKIGLJEGNK)
		{
			EHMFICHCPGB.transform.localPosition = Vector3.zero;
			APHJGJJEDNA.EMIDGKKCKEG();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CCKIFCANLOO();
		FCLHDLIDHAN();
		JJDHLIPINEL();
		FHFFPEKHGMJ();
	}
}
