using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JOEJPGCALJO : LAFHHMMEIFI
{
	public enum NBNMCFHGAOA
	{
		Unknow,
		Active,
		Return
	}

	private List<FKHILMIJADF> GHBGMDFJHDF = new List<FKHILMIJADF>();

	private GameObject AOEPKPEPOMG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PDBODOOLDOD;

	private Text AEAEMNGPIFA;

	private Text JLANDIPLNBF;

	private Text ALECGJNLLNK;

	private Text AFEPPIHOHLD;

	private GFButton LJNEGJLMBGI;

	private Button CLGCPGOHAND;

	private Button MFOACPGPPMN;

	private Text HKEBCGEBLJD;

	private Image IFDBPEJFMPA;

	private UICountdown IEDAMBOBOGE;

	private RectTransform AGPHHJONIJP;

	private RectTransform GANNDBHLNGD;

	private RectTransform PBCJNDEPJJL;

	private Image ELHMPAGCFIJ;

	private Image LMOJAIEHJMC;

	private Text MIFDJNKHAEC;

	private RectTransform AEHBPFHAHAC;

	private GFButton PEKBBEDNNEL;

	private RectTransform CMKLGAFEKJI;

	private RectTransform AKNIOOFFHHF;

	private RectTransform BJDKKBHOBPJ;

	private void FIAIBJKGKMO()
	{
		if (AOEPKPEPOMG != null)
		{
			AOEPKPEPOMG.KJKHOEOBEPE(!Singleton<EEONBPCNGAH>.Instance.OIHHBFNPPFH() || Singleton<EEONBPCNGAH>.Instance.NLAEFNOKJHC > 0);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		AFEPPIHOHLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ProgressNum");
		LJNEGJLMBGI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpBtnCopy");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HKEBCGEBLJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextInfo2");
		IFDBPEJFMPA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBar");
		IEDAMBOBOGE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_Time");
		AGPHHJONIJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_InvitedList");
		GANNDBHLNGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHeadList");
		PBCJNDEPJJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStep2");
		ELHMPAGCFIJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgPic");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		AEHBPFHAHAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTicket");
		PEKBBEDNNEL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ImgIcon");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		AKNIOOFFHHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTitleText");
		BJDKKBHOBPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgress");
	}

	[CompilerGenerated]
	private void PKCHJADACOO(GameObject BPHHALPPCME)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(JJCPCAMCGPJ?.BJHIGAPDGBP ?? 0))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(3300106));
			return;
		}
		Singleton<EEONBPCNGAH>.Instance.IMLCGPFBBMJ();
		FIAIBJKGKMO();
		string text = Singleton<EEONBPCNGAH>.Instance.BNMFKCPBHHB();
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(593014));
			ClientConfig.TryRequireOssResUrl();
			return;
		}
		OIIOOCMHDAO.AMFGFCBLEDG(1u, Singleton<EEONBPCNGAH>.Instance.PCIEIPDLPGP());
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(text))
		{
			HELGKFALMAF.FJCKNDEFDKB(text, DBCBNIIACHO.OutSourceURL);
		}
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	[CompilerGenerated]
	private unsafe void KOBNAKGEHLE(GameObject BPHHALPPCME)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0004: Stack underflow*/ == checked(/*Error near IL_0002: Stack underflow*/ * 7))
		{
			if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0006: Stack underflow*/)
			{
				if ((int)/*Error near IL_000b: Stack underflow*/ < (int)(*(ushort*)(int)(*(ushort*)(int)(*(uint*)(nint)/*Error near IL_0007: Stack underflow*/))))
				{
					if (uint.MaxValue <= 2u)
					{
						/*Error near IL_000f: Stack underflow*/;
						/*Error near IL_0010: ldloca 51 (out-of-bounds)*/;
						_ = 2;
						/*Error near IL_0013: Invalid metadata token for ldtoken instruction.*/;
					}
					if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 7f;
					/*Error near IL_0026: Unknown opcode: 0xAF*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_003c: Stack underflow*/ < /*Error near IL_003c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		/*Error near IL_0037: Unknown opcode: 0x77*/;
	}

	public void MHEEICBDOEE()
	{
	}

	private unsafe void EFGDDDIDPFC()
	{
		ButtonEventTriggerListener.GMBACJEEACH(CLGCPGOHAND).onClick = (GameObject BPHHALPPCME) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Invalid comparison between Unknown and I4
			if (/*Error near IL_0004: Stack underflow*/ == checked(/*Error near IL_0002: Stack underflow*/ * 7))
			{
				if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
				{
					if (/*Error near IL_003c: Stack underflow*/ < /*Error near IL_003c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}
				if ((int)/*Error near IL_000b: Stack underflow*/ >= (int)(*(ushort*)(int)(*(ushort*)(int)(*(uint*)(nint)/*Error near IL_0007: Stack underflow*/))))
				{
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
				if (uint.MaxValue <= 2u)
				{
					/*Error near IL_000f: Stack underflow*/;
					/*Error near IL_0010: ldloca 51 (out-of-bounds)*/;
					_ = 2;
					/*Error near IL_0013: Invalid metadata token for ldtoken instruction.*/;
				}
				if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 7f;
				/*Error near IL_0026: Unknown opcode: 0xAF*/;
			}
			/*Error near IL_0037: Unknown opcode: 0x77*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(PEKBBEDNNEL).onClick = (GameObject o) =>
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(1L), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		};
		ButtonEventTriggerListener.GMBACJEEACH(LJNEGJLMBGI).onClick = (GameObject BPHHALPPCME) =>
		{
			GUIUtility.systemCopyBuffer = HKEBCGEBLJD.text;
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(593012));
		};
		ButtonEventTriggerListener.GMBACJEEACH(MFOACPGPPMN).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(JJCPCAMCGPJ?.BJHIGAPDGBP ?? 0))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(3300106));
			}
			else
			{
				Singleton<EEONBPCNGAH>.Instance.IMLCGPFBBMJ();
				FIAIBJKGKMO();
				string text = Singleton<EEONBPCNGAH>.Instance.BNMFKCPBHHB();
				if (MFOJJCADFLK.FNGCCMMKDEK(text))
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(593014));
					ClientConfig.TryRequireOssResUrl();
				}
				else
				{
					OIIOOCMHDAO.AMFGFCBLEDG(1u, Singleton<EEONBPCNGAH>.Instance.PCIEIPDLPGP());
					if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(text))
					{
						HELGKFALMAF.FJCKNDEFDKB(text, DBCBNIIACHO.OutSourceURL);
					}
				}
			}
		};
	}

	private void PFLEHJPBKNO(int MBJFDNPFFDM, int KJINGCOFNIN)
	{
		for (int i = 0; i < KJINGCOFNIN; i++)
		{
			FKHILMIJADF fKHILMIJADF = null;
			if (GHBGMDFJHDF.Count > i)
			{
				fKHILMIJADF = GHBGMDFJHDF.get_Item(i);
			}
			else
			{
				if (i >= GANNDBHLNGD.childCount)
				{
					if (GANNDBHLNGD.childCount > 0)
					{
						fKHILMIJADF = new FKHILMIJADF(Object.Instantiate(GANNDBHLNGD.GetChild(0), GANNDBHLNGD), OGNKJJLEODG: true);
					}
				}
				else
				{
					fKHILMIJADF = new FKHILMIJADF(GANNDBHLNGD.GetChild(i));
				}
				GHBGMDFJHDF.Add(fKHILMIJADF);
			}
			fKHILMIJADF?.EALLLAMAINK(i >= MBJFDNPFFDM);
			if (fKHILMIJADF != null)
			{
				fKHILMIJADF.IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		for (int j = KJINGCOFNIN; j < GANNDBHLNGD.childCount; j++)
		{
			GANNDBHLNGD.GetChild(j).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void BDMOEGHEDFD()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41610u, HPEKGOLDKMC);
		Singleton<MessageSystemEx>.Instance.AddListener(41611u, HPEKGOLDKMC);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		HPEKGOLDKMC();
		Singleton<EEONBPCNGAH>.Instance.FCJANODCMOJ();
		Singleton<EEONBPCNGAH>.Instance.GKPOPFBGEHI(Singleton<EEONBPCNGAH>.Instance.ANFADBFCOOO);
		Singleton<EEONBPCNGAH>.Instance.HDPFONPFPJA(Singleton<EEONBPCNGAH>.Instance.OCDINPGGJHF);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(Singleton<EEONBPCNGAH>.Instance.JCMFDADMGFG());
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(41610u, HPEKGOLDKMC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41611u, HPEKGOLDKMC);
		foreach (FKHILMIJADF item in GHBGMDFJHDF)
		{
			item.MHEEICBDOEE();
		}
	}

	[CompilerGenerated]
	private void EONKMJGCGLH(GameObject BPHHALPPCME)
	{
		GUIUtility.systemCopyBuffer = HKEBCGEBLJD.text;
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(593012));
	}

	private void HPEKGOLDKMC(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		bool dKAPEHINOAP = Singleton<EEONBPCNGAH>.Instance.DKAPEHINOAP;
		uint num = Singleton<EEONBPCNGAH>.Instance.PCIEIPDLPGP();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(num, ignoreEmpty: true);
		if (dataById != null)
		{
			PDBODOOLDOD.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		IEDAMBOBOGE.GMBABDPHHIL(JJCPCAMCGPJ?.ONICPOLHFEP ?? 0);
		JLANDIPLNBF.text = ((Singleton<EEONBPCNGAH>.Instance.KMKLNPFKCGJ == 2) ? HOMJKCMHFCE.OEFJKLGKDEC(593004) : HOMJKCMHFCE.OEFJKLGKDEC(593003));
		JLANDIPLNBF.KJKHOEOBEPE(Singleton<EEONBPCNGAH>.Instance.KMKLNPFKCGJ != 0);
		HKEBCGEBLJD.text = Singleton<EEONBPCNGAH>.Instance.ICGDDBANGMJ;
		HKEBCGEBLJD.KJKHOEOBEPE(!MFOJJCADFLK.FNGCCMMKDEK(Singleton<EEONBPCNGAH>.Instance.ICGDDBANGMJ));
		LJNEGJLMBGI.KJKHOEOBEPE(!MFOJJCADFLK.FNGCCMMKDEK(Singleton<EEONBPCNGAH>.Instance.ICGDDBANGMJ));
		if (Singleton<EEONBPCNGAH>.Instance.ECOHPFMECLJ <= 0)
		{
			AGPHHJONIJP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			AGPHHJONIJP.KJKHOEOBEPE(JLDANEKNAAH: true);
			int a = Singleton<EEONBPCNGAH>.Instance.ANFADBFCOOO;
			int num2 = Singleton<EEONBPCNGAH>.Instance.ECOHPFMECLJ;
			a = Mathf.Min(a, num2);
			ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(593007), a.ToString(), num2.ToString());
			PFLEHJPBKNO(a, num2);
		}
		if (Singleton<EEONBPCNGAH>.Instance.LLGCJGNMENN <= 0)
		{
			CMKLGAFEKJI.KJKHOEOBEPE(JLDANEKNAAH: false);
			AKNIOOFFHHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			IFDBPEJFMPA.fillAmount = 0f;
		}
		else
		{
			int a2 = Singleton<EEONBPCNGAH>.Instance.OCDINPGGJHF;
			int num3 = Singleton<EEONBPCNGAH>.Instance.LLGCJGNMENN;
			a2 = Mathf.Min(a2, num3);
			CMKLGAFEKJI.KJKHOEOBEPE(JLDANEKNAAH: true);
			AKNIOOFFHHF.KJKHOEOBEPE(JLDANEKNAAH: true);
			BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			IFDBPEJFMPA.fillAmount = 1f * (float)a2 / (float)num3;
			AFEPPIHOHLD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(593007), a2.ToString(), num3.ToString());
		}
		if (Singleton<EEONBPCNGAH>.Instance.JPFFFFOEFMA != null)
		{
			ELHMPAGCFIJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			ELHMPAGCFIJ.sprite = Singleton<EEONBPCNGAH>.Instance.JPFFFFOEFMA;
		}
		else
		{
			ELHMPAGCFIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (dKAPEHINOAP)
		{
			AEHBPFHAHAC.KJKHOEOBEPE(JLDANEKNAAH: true);
			MIFDJNKHAEC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(593010), Singleton<EEONBPCNGAH>.Instance.NLAEFNOKJHC.ToString());
		}
		else
		{
			AEHBPFHAHAC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		FIAIBJKGKMO();
	}

	public JOEJPGCALJO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BDMOEGHEDFD();
		EFGDDDIDPFC();
		if (AOEPKPEPOMG == null)
		{
			AOEPKPEPOMG = MFOACPGPPMN.transform.Find("Root/Trans_RedPoint").gameObject;
		}
		HPEKGOLDKMC();
		Singleton<EEONBPCNGAH>.Instance.FCJANODCMOJ();
	}
}
