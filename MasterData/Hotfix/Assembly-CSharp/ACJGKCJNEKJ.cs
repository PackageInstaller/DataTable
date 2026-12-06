using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;

public class ACJGKCJNEKJ : MDGFLBGGDFO
{
	private DHGEKDFNCAP JHCEICKGPPH;

	private float HKILCBIGPDC;

	private float CDNKGFIECBB;

	private int HCKKEHKIBCO;

	[CompilerGenerated]
	private void LPGKKGIFBAM(float IMBDBDFDNLH)
	{
		JHCEICKGPPH.ALECGJNLLNK.text = Mathf.FloorToInt(IMBDBDFDNLH).ToString();
	}

	[CompilerGenerated]
	private void NOIBCJEPCJC(float IMBDBDFDNLH)
	{
		JHCEICKGPPH.ALECGJNLLNK.text = Mathf.FloorToInt(IMBDBDFDNLH).ToString();
	}

	[CompilerGenerated]
	private void FPIEOFHNNGD(float IMBDBDFDNLH)
	{
		JHCEICKGPPH.ALECGJNLLNK.text = Mathf.FloorToInt(IMBDBDFDNLH).ToString();
	}

	private void JMBNKBDHCOI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		IPEDFCLPJCD iPEDFCLPJCD = Singleton<IPEDFCLPJCD>.Instance;
		if (iPEDFCLPJCD == null)
		{
			return;
		}
		JKDALJHGKOK jKDALJHGKOK = iPEDFCLPJCD.DPBGBJIILHH(iPEDFCLPJCD.CHKKFHNDLNA.JJDBINEHHEK);
		if (jKDALJHGKOK == null)
		{
			return;
		}
		JHCEICKGPPH.AKMOFPMJPGL.fillAmount = HKILCBIGPDC;
		JHCEICKGPPH.MOADEILKMGP.fillAmount = 1f;
		JHCEICKGPPH.IDBLPEJIIMM.text = HOMJKCMHFCE.OEFJKLGKDEC(120080) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), iPEDFCLPJCD.LFDHJNNAENN, jKDALJHGKOK.IHNCFNKFHGH + 1);
		JHCEICKGPPH.MOADEILKMGP.fillAmount = 1f;
		DOTween.To((float IMBDBDFDNLH) =>
		{
			JHCEICKGPPH.AKMOFPMJPGL.fillAmount = IMBDBDFDNLH;
			if (Mathf.Floor(IMBDBDFDNLH) != 0f)
			{
				CGBMGEDJEOK.HOJGFFBKCPA(1020073);
			}
		}, 1f, HKILCBIGPDC, 1.5f).SetAutoKill(autoKillOnCompletion: true).Play();
		DOTween.To((float IMBDBDFDNLH) =>
		{
			JHCEICKGPPH.ALECGJNLLNK.text = Mathf.FloorToInt(IMBDBDFDNLH).ToString();
		}, iPEDFCLPJCD.ICIJDPMKLJG + HCKKEHKIBCO, 0f, 1.5f).SetAutoKill(autoKillOnCompletion: true).Play()
			.OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			});
	}

	[CompilerGenerated]
	private unsafe void NAJMIDDMPMI(float IMBDBDFDNLH)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(ushort*)(nint)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		float num = *(float*)(nint)/*Error near IL_0007: Stack underflow*/;
		if ((int)/*Error near IL_0007: ldarg 190 (out-of-bounds)*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0010: Stack underflow*/ > num)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0015: Invalid branch target*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		JHCEICKGPPH = new DHGEKDFNCAP(KMJIHGABOMM);
		LCPLMCLEMML(null, JHCEICKGPPH.HHACCHJFOGN);
		int childCount = JHCEICKGPPH.HHACCHJFOGN.childCount;
		JHCEICKGPPH.IHOIBCLNMCD.gameObject.SetActive(childCount == 0);
		JHCEICKGPPH.MNCKFADLBHH.gameObject.SetActive(childCount != 0);
		JHCEICKGPPH.AHPKDCHMMLK.onClick.AddListener(NPEOKMCCAMM);
		Singleton<MessageSystemEx>.Instance.AddListener(1143u, JMBNKBDHCOI);
	}

	protected override void DLMJPLHAHOP(bool LFAFCNAEHPO = true, object[] NOKFLIKKJAF = null)
	{
		Dictionary<IPJEBGDPLAL, Action> dictionary = NAEHDEKEFAB();
		if (dictionary.ContainsKey(CECJHNFPEKF))
		{
			dictionary.get_Item(CECJHNFPEKF)();
		}
		else if (!NDLNKDOMKAG(LFAFCNAEHPO, NOKFLIKKJAF))
		{
			AHGGIFMAKAB();
		}
	}

	private unsafe void EDIEEOPCNLN()
	{
		IPEDFCLPJCD iPEDFCLPJCD = Singleton<IPEDFCLPJCD>.Instance;
		if (iPEDFCLPJCD == null)
		{
			return;
		}
		JKDALJHGKOK jKDALJHGKOK = iPEDFCLPJCD.DPBGBJIILHH(iPEDFCLPJCD.CHKKFHNDLNA.JJDBINEHHEK);
		JKDALJHGKOK jKDALJHGKOK2 = iPEDFCLPJCD.DPBGBJIILHH(iPEDFCLPJCD.AKKIFFODMBJ);
		JHCEICKGPPH.ALECGJNLLNK.text = iPEDFCLPJCD.ICIJDPMKLJG.ToString();
		JHCEICKGPPH.ALECGJNLLNK.gameObject.SetActive(iPEDFCLPJCD.ICIJDPMKLJG != 0);
		JHCEICKGPPH.IDBLPEJIIMM.text = HOMJKCMHFCE.OEFJKLGKDEC(120080) + iPEDFCLPJCD.NNJMLBBACBL;
		Singleton<IPEDFCLPJCD>.Instance.PBMOJMDGKKI(Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK, JHCEICKGPPH.GCLAMIDCKEG, JHCEICKGPPH.EGMJHKAAIDG);
		Singleton<IPEDFCLPJCD>.Instance.CNHABJBBFJI(Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK, JHCEICKGPPH.OCNNJIPGHLC);
		HCKKEHKIBCO = iPEDFCLPJCD.NNJMLBBACBL - jKDALJHGKOK2.EAOPCOGOFCJ;
		HKILCBIGPDC = 1f * (float)(iPEDFCLPJCD.LFDHJNNAENN - jKDALJHGKOK.EAOPCOGOFCJ) / (float)(jKDALJHGKOK.IHNCFNKFHGH - jKDALJHGKOK.EAOPCOGOFCJ);
		CDNKGFIECBB = 1f * (float)(iPEDFCLPJCD.NNJMLBBACBL - jKDALJHGKOK2.EAOPCOGOFCJ) / (float)(jKDALJHGKOK2.IHNCFNKFHGH - jKDALJHGKOK2.EAOPCOGOFCJ);
		JHCEICKGPPH.MOADEILKMGP.fillAmount = 1f * HKILCBIGPDC;
		JHCEICKGPPH.AKMOFPMJPGL.fillAmount = HKILCBIGPDC;
		if (iPEDFCLPJCD.IIFCEJIKOHG)
		{
			JHCEICKGPPH.AKMOFPMJPGL.fillAmount = 0f;
			DOTween.To((float IMBDBDFDNLH) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				//IL_000e: Invalid comparison between Unknown and F4
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(ushort*)(nint)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				float num = *(float*)(nint)/*Error near IL_0007: Stack underflow*/;
				if ((int)/*Error near IL_0007: ldarg 190 (out-of-bounds)*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_0010: Stack underflow*/ > num)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0015: Invalid branch target*/;
			}, CDNKGFIECBB, 0f, CDNKGFIECBB).SetAutoKill(autoKillOnCompletion: true).Play()
				.OnComplete(() =>
				{
					//IL_0002: Invalid comparison between Unknown and I
					if ((nint)/*Error near IL_0004: Stack underflow*/ <= (nint)6)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0009: Invalid branch target*/;
				});
			DOTween.To((float IMBDBDFDNLH) =>
			{
				JHCEICKGPPH.ALECGJNLLNK.text = Mathf.FloorToInt(IMBDBDFDNLH).ToString();
			}, iPEDFCLPJCD.ICIJDPMKLJG, iPEDFCLPJCD.ICIJDPMKLJG + HCKKEHKIBCO, CDNKGFIECBB).SetAutoKill(autoKillOnCompletion: true).Play();
			return;
		}
		JHCEICKGPPH.IDBLPEJIIMM.text = HOMJKCMHFCE.OEFJKLGKDEC(120080) + string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), iPEDFCLPJCD.LFDHJNNAENN, jKDALJHGKOK.IHNCFNKFHGH + 1);
		DOTween.To((float IMBDBDFDNLH) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			//IL_000e: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(ushort*)(nint)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			float num = *(float*)(nint)/*Error near IL_0007: Stack underflow*/;
			if ((int)/*Error near IL_0007: ldarg 190 (out-of-bounds)*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0010: Stack underflow*/ > num)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0015: Invalid branch target*/;
		}, CDNKGFIECBB, HKILCBIGPDC, 1.5f).SetAutoKill(autoKillOnCompletion: true).Play();
		DOTween.To((float IMBDBDFDNLH) =>
		{
			JHCEICKGPPH.ALECGJNLLNK.text = Mathf.FloorToInt(IMBDBDFDNLH).ToString();
		}, iPEDFCLPJCD.ICIJDPMKLJG, 0f, 1.5f).SetAutoKill(autoKillOnCompletion: true).Play()
			.OnComplete(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			});
	}

	[CompilerGenerated]
	private void OBDBDGDAHOL()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
	}

	[CompilerGenerated]
	private void GCNALECHHPF(float IMBDBDFDNLH)
	{
		JHCEICKGPPH.AKMOFPMJPGL.fillAmount = IMBDBDFDNLH;
		if (Mathf.Floor(IMBDBDFDNLH) != 0f)
		{
			CGBMGEDJEOK.HOJGFFBKCPA(1020073);
		}
	}

	[CompilerGenerated]
	private void CCBJOIKJKEP()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
	}

	public ACJGKCJNEKJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MAFFLMBCKEJ = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
		Singleton<MessageSystemEx>.Instance.SendMessage(301039u, MAFFLMBCKEJ.PLIAKPIMEOB.PAPJDGEPNMB);
		EDIEEOPCNLN();
	}

	public void NPEOKMCCAMM()
	{
		BPCKNBCBGCL();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JHCEICKGPPH.AHPKDCHMMLK.onClick.RemoveListener(NPEOKMCCAMM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1143u, JMBNKBDHCOI);
	}

	[CompilerGenerated]
	private unsafe void LEHNLBLGHLH(float IMBDBDFDNLH)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(ushort*)(nint)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		float num = *(float*)(nint)/*Error near IL_0007: Stack underflow*/;
		if ((int)/*Error near IL_0007: ldarg 190 (out-of-bounds)*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0010: Stack underflow*/ > num)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0015: Invalid branch target*/;
	}
}
