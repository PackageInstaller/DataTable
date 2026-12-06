using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.SDK;
using Google.Protobuf.Collections;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class APDLGFBNGBI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KNNDFOAOGCB
	{
		public uint GICFPAGICGE;

		public uint HIKIEDMENJB;

		public uint MPGPMDEKPFN;

		public uint FJGEBJEBPJG;

		public List<uint> FLIDBOPDCLF;

		public List<GLHJJIHKCFG> NNLNCDFHMCM;

		public bool OJFHACJPLFB;

		public uint NKDKAINGNCP;

		public uint CNIOEGCCLPJ;

		public string PNFAMLODCCC;

		public KNNDFOAOGCB()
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

		public static KNNDFOAOGCB GHMPEKMPECH(DBIADKJGBHE BHEKFOOEJFF)
		{
			KNNDFOAOGCB kNNDFOAOGCB = new KNNDFOAOGCB();
			kNNDFOAOGCB.GICFPAGICGE = BHEKFOOEJFF.GICFPAGICGE;
			kNNDFOAOGCB.NNLNCDFHMCM = new List<GLHJJIHKCFG>();
			if (BHEKFOOEJFF.NNLNCDFHMCM != null)
			{
				kNNDFOAOGCB.NNLNCDFHMCM.AddRange(BHEKFOOEJFF.NNLNCDFHMCM);
			}
			FJMFBIAHIAA fJMFBIAHIAA = BHEKFOOEJFF.AJAHIPPEKMO;
			if (fJMFBIAHIAA != null)
			{
				kNNDFOAOGCB.HIKIEDMENJB = fJMFBIAHIAA.KMBNHIOOGNH;
				kNNDFOAOGCB.MPGPMDEKPFN = fJMFBIAHIAA.OAHPPJHDPHK;
				kNNDFOAOGCB.FJGEBJEBPJG = BHEKFOOEJFF.HPCDKENPEDD;
				kNNDFOAOGCB.FLIDBOPDCLF = new List<uint>();
				if (fJMFBIAHIAA.FLIDBOPDCLF != null)
				{
					kNNDFOAOGCB.FLIDBOPDCLF.AddRange(fJMFBIAHIAA.FLIDBOPDCLF);
				}
			}
			MapField<uint, uint> mapField = LKPKEOCIFAI.PBKDJDIEMAG.AIMNAMBOAIC;
			if (mapField != null && mapField.Count > 0)
			{
				kNNDFOAOGCB.NKDKAINGNCP = mapField.Keys.First();
				kNNDFOAOGCB.CNIOEGCCLPJ = mapField.Values.First();
			}
			kNNDFOAOGCB.OJFHACJPLFB = Singleton<MHJIIPMGNOD>.Instance.OJFHACJPLFB();
			uint num = LBKIEKEGODH.LKLNGGJLHLK(BHEKFOOEJFF.GICFPAGICGE);
			kNNDFOAOGCB.PNFAMLODCCC = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(num)?.LOFOELMBDBM.EFBNCCHMFCE;
			return kNNDFOAOGCB;
		}
	}

	private KNNDFOAOGCB GCEMMBPAAFA;

	private List<GIBJNDPKNNP> FJAJKLJGFFD = new List<GIBJNDPKNNP>();

	private static long JOICHEMOJEO = 0L;

	public static long KFEOBGGGJDE = 3L;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private Button GDAFPBPJKPG;

	private LanguageImageSwitch DOPAEHBDNCO;

	private ScrollListChild FPCPJBDKOAH;

	private Text HBKGPDOGFBG;

	private Text KENNIMOJGHD;

	private Text AEAEMNGPIFA;

	private Image BACNMFFIKIB;

	private Text MDPHBEDHNFI;

	private Text MJMIPKLNPOA;

	private Text JAEEMNNEDDN;

	private Text JNMCIMKNOEH;

	private ScrollListChild MAOKHGADKKO;

	private ScrollListChild JLNMAMADDPL;

	private GFButton NKNOLIPPHIB;

	private GFButton HGKPHLHBIMF;

	private Text NBDNJJMJHHP;

	private RectTransform MOJHOGAOKAL;

	private RectTransform OGEFADHGNCJ;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void PKODLALJBFC()
	{
		FAKAOGGEFPN fAKAOGGEFPN = Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC;
		FPCPJBDKOAH.PNIJEOPHBEE();
		if (fAKAOGGEFPN != null)
		{
			new OLDEEANKNNL(FPCPJBDKOAH.JBJILGPFMHJ()).PKBKGFGNFBL(fAKAOGGEFPN);
			AGAKLCLLJEN.MEGBENKDIPG(HBKGPDOGFBG, Singleton<AccountNetCmdHandler>.Instance.GetName());
			AGAKLCLLJEN.MEGBENKDIPG(KENNIMOJGHD, string.Format(HOMJKCMHFCE.OEFJKLGKDEC(391027) + ": " + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK));
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			AGAKLCLLJEN.MEGBENKDIPG(AEAEMNGPIFA, $"{dateTime:yyyy/MM/dd HH:mm}");
		}
	}

	private void GNPBBHMMAKN()
	{
		PKODLALJBFC();
		DBAIDHKCGMO(GCEMMBPAAFA.HIKIEDMENJB, GCEMMBPAAFA.MPGPMDEKPFN, GCEMMBPAAFA.FJGEBJEBPJG);
		KGBCPENHEFJ(GCEMMBPAAFA.FLIDBOPDCLF);
		EMGIGOAJONI(GCEMMBPAAFA.NNLNCDFHMCM);
		FJFODENCHCM(GCEMMBPAAFA.OJFHACJPLFB, GCEMMBPAAFA.CNIOEGCCLPJ);
	}

	public bool EMFLEMFGFBE()
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(Singleton<BNDNAEHHCIL>.Instance.BNDKJOINOHP(0u)))
		{
			LoggerHelper.Info("bbs的url为空！将尝试重新获取url");
			ClientConfig.TryRequireOssResUrl();
			return false;
		}
		return true;
	}

	private void KGBCPENHEFJ(List<uint> HMCKGIABEOB)
	{
		MAOKHGADKKO.PNIJEOPHBEE();
		if (HMCKGIABEOB == null || HMCKGIABEOB.Count == 0)
		{
			return;
		}
		foreach (uint item in HMCKGIABEOB)
		{
			AEJLJDHDADO dataById = LKPKEOCIFAI.EIBGHMCFHNP.GetDataById(item);
			AELHBFOHMIA dataById2 = LKPKEOCIFAI.EPBDKEHHBHN.GetDataById(dataById.BNFMHENLBAC);
			LuaBindingNew component = MAOKHGADKKO.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
			if (component.DEEGNNPPAOH<Image>("mImg_Icon", out var LFMBGFBHEBI))
			{
				Sprite sprite = APCFNMEIDEM.CJNGONEAOEM("Buff", dataById2?.HJANMMINPGN);
				LFMBGFBHEBI.sprite = sprite;
			}
			if (component.DEEGNNPPAOH<Text>("mText_Num", out var LFMBGFBHEBI2))
			{
				LFMBGFBHEBI2.text = dataById.MDNEEDICPKH.ToString();
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PMFPKGHKKNI()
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DOPAEHBDNCO = EBPOFLJGDIC.GMBACJEEACH<LanguageImageSwitch>("Switch_Logo");
		FPCPJBDKOAH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Head");
		HBKGPDOGFBG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UserName");
		KENNIMOJGHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UserId");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		BACNMFFIKIB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rated");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		JAEEMNNEDDN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MapName");
		JNMCIMKNOEH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MapTime");
		MAOKHGADKKO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_Buff");
		JLNMAMADDPL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_ChrInfo");
		NKNOLIPPHIB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Download");
		HGKPHLHBIMF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeChat");
		NBDNJJMJHHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ShareRewardNum");
		MOJHOGAOKAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ShareReward");
		OGEFADHGNCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ScreenshotRoot");
	}

	public void ACCJMMDNLHE()
	{
		string text = Singleton<BNDNAEHHCIL>.Instance.BNDKJOINOHP(0u);
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			LoggerHelper.Info("bbs的url为空！将尝试重新获取url");
			ClientConfig.TryRequireOssResUrl();
			return;
		}
		string text2 = (KBEBLHEANKM.LHPJEEKKJCE() ? string.Empty : ("?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token)));
		text += text2;
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(text))
		{
			HELGKFALMAF.FJCKNDEFDKB(text, DBCBNIIACHO.OutSourceURL);
		}
	}

	private void FGKEDPIPIHK()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num - JOICHEMOJEO >= KFEOBGGGJDE)
		{
			JOICHEMOJEO = num;
			byte[] bytes = ELPBGDKBNHL().EncodeToPNG();
			string text = $"Screenshot_{DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()}.png";
			string text2 = "GF2Screenshot";
			_ = string.Empty;
			_ = string.Empty;
			string text3 = FFHMEDHDOCG.AFCJHBHEIOE() + "/" + text2;
			string text4 = Application.dataPath.Substring(0, Application.dataPath.Length);
			string text5 = Application.dataPath.Replace('/', '\\');
			string text6 = text5.Substring(text5.LastIndexOf('\\') + 1);
			string text7 = Regex.Replace(text3, text4 ?? "", "");
			string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570157), text6 + "\\" + text7.Substring(1).Replace('/', '\\').Replace("\\\\", "\\"));
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(text3);
			}
			File.WriteAllBytes(text3 + "/" + text, bytes);
			PDOCNHDPILG.DBMKKEFBMDF(fCMKJABEDAA);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
		}
	}

	public static bool PABCHPGPJPA(GLHJJIHKCFG AKHEIPMHGGB, out NJEDNGHNLKB DCNNKENIBCN)
	{
		ulong num = AKHEIPMHGGB.AEAECEAGPED;
		DCNNKENIBCN = null;
		foreach (NJEDNGHNLKB item in AKHEIPMHGGB.ACIDBBLGGGK)
		{
			if (item.MEGFONCMLPG == num)
			{
				DCNNKENIBCN = item;
				break;
			}
		}
		return DCNNKENIBCN != null;
	}

	private void NOIIJEBJLII()
	{
		FGKEDPIPIHK();
	}

	private void LADJJBPMKHH()
	{
		if (!EMFLEMFGFBE())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(279019));
			return;
		}
		FGKEDPIPIHK();
		if (!GCEMMBPAAFA.OJFHACJPLFB)
		{
			INGGPCMMJKB iNGGPCMMJKB = new INGGPCMMJKB();
			iNGGPCMMJKB.MKFJOHEPPLF = GCEMMBPAAFA.GICFPAGICGE;
			iNGGPCMMJKB.MJCJGJMKAGE = MEOKFJCFFGE.EndGame;
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iNGGPCMMJKB, (int ACLKPJIAEPK) =>
			{
				if (ACLKPJIAEPK == -1000001)
				{
					GCEMMBPAAFA.OJFHACJPLFB = true;
					FJFODENCHCM(GCEMMBPAAFA.OJFHACJPLFB, GCEMMBPAAFA.CNIOEGCCLPJ);
				}
				ACCJMMDNLHE();
			});
		}
		else
		{
			ACCJMMDNLHE();
		}
	}

	private void FJFODENCHCM(bool IGCPKCFAHDA, uint INBEPFFJIJG)
	{
		MOJHOGAOKAL.KJKHOEOBEPE(!IGCPKCFAHDA);
		NBDNJJMJHHP.IADCEMBKBHK($"x{INBEPFFJIJG}");
	}

	private void DBAIDHKCGMO(uint NEKAHCCEOJP, uint BKPKCOIDLHE, uint LMPKNNDBFFF)
	{
		ILFGMIDOFMI dataById = LKPKEOCIFAI.CLDMPGPPDGO.GetDataById(NEKAHCCEOJP);
		Sprite iFECOKPIPNB = APCFNMEIDEM.CJNGONEAOEM("End", dataById?.HJANMMINPGN);
		AGAKLCLLJEN.JCDBOJLIDBB(BACNMFFIKIB, iFECOKPIPNB);
		AGAKLCLLJEN.MEGBENKDIPG(MDPHBEDHNFI, dataById?.JJOBIFGBEMI.EFBNCCHMFCE);
		AGAKLCLLJEN.MEGBENKDIPG(MJMIPKLNPOA, BKPKCOIDLHE.ToString());
		TimeSpan timeSpan = TimeSpan.FromSeconds(LMPKNNDBFFF);
		if (timeSpan.Hours > 0)
		{
			AGAKLCLLJEN.MEGBENKDIPG(JNMCIMKNOEH, timeSpan.ToString("hh\\:mm\\:ss"));
		}
		else
		{
			AGAKLCLLJEN.MEGBENKDIPG(JNMCIMKNOEH, timeSpan.ToString("mm\\:ss"));
		}
		AGAKLCLLJEN.MEGBENKDIPG(JAEEMNNEDDN, GCEMMBPAAFA.PNFAMLODCCC);
	}

	public APDLGFBNGBI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	[CompilerGenerated]
	private void FMGBKKDFKLI(int ACLKPJIAEPK)
	{
		if (ACLKPJIAEPK == -1000001)
		{
			GCEMMBPAAFA.OJFHACJPLFB = true;
			FJFODENCHCM(GCEMMBPAAFA.OJFHACJPLFB, GCEMMBPAAFA.CNIOEGCCLPJ);
		}
		ACCJMMDNLHE();
	}

	private Texture2D ELPBGDKBNHL()
	{
		GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		RectTransform oGEFADHGNCJ = OGEFADHGNCJ;
		Camera camera = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
		Vector3[] array = new Vector3[4];
		oGEFADHGNCJ.GetWorldCorners(array);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(camera, array[0]);
		Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(camera, array[2]);
		int num = Mathf.RoundToInt(vector2.x - vector.x);
		int num2 = Mathf.RoundToInt(vector2.y - vector.y);
		RenderTexture renderTexture = new RenderTexture(num, num2, 0);
		Texture2D texture2D = new Texture2D(num, num2, TextureFormat.RGB24, mipChain: false);
		camera.targetTexture = renderTexture;
		camera.Render();
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, num, num2), 0, 0);
		texture2D.Apply();
		camera.targetTexture = null;
		RenderTexture.active = null;
		UnityEngine.Object.Destroy(renderTexture);
		UnityEngine.Object.Destroy(texture2D);
		GDAFPBPJKPG.KJKHOEOBEPE(JLDANEKNAAH: true);
		return texture2D;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GCEMMBPAAFA = (KNNDFOAOGCB)MMCIMBBDCPD.CEGOMBCLFEM;
		AGAKLCLLJEN.IBMAIAPBOFM(GDAFPBPJKPG, PMFPKGHKKNI);
		AGAKLCLLJEN.IBMAIAPBOFM(HGKPHLHBIMF, LADJJBPMKHH);
		AGAKLCLLJEN.IBMAIAPBOFM(NKNOLIPPHIB, NOIIJEBJLII);
		GNPBBHMMAKN();
	}

	protected override void FALCDMCOLAO()
	{
		foreach (GIBJNDPKNNP item in FJAJKLJGFFD)
		{
			item.MHEEICBDOEE();
		}
		MAOKHGADKKO.PNIJEOPHBEE();
		JLNMAMADDPL.PNIJEOPHBEE();
		FPCPJBDKOAH.PNIJEOPHBEE();
		AGAKLCLLJEN.IHDPIKDLLLP(GDAFPBPJKPG, PMFPKGHKKNI);
		AGAKLCLLJEN.IHDPIKDLLLP(HGKPHLHBIMF, LADJJBPMKHH);
		AGAKLCLLJEN.IHDPIKDLLLP(NKNOLIPPHIB, NOIIJEBJLII);
		base.FALCDMCOLAO();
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

	private void EMGIGOAJONI(List<GLHJJIHKCFG> MNKMNPPHLNE)
	{
		JLNMAMADDPL.PNIJEOPHBEE();
		if (MNKMNPPHLNE == null || MNKMNPPHLNE.Count == 0)
		{
			return;
		}
		List<GLHJJIHKCFG> list = new List<GLHJJIHKCFG>();
		List<GLHJJIHKCFG> list2 = new List<GLHJJIHKCFG>();
		foreach (GLHJJIHKCFG item in MNKMNPPHLNE)
		{
			if (PABCHPGPJPA(item, out var DCNNKENIBCN))
			{
				uint eICKOKPLAJM = DCNNKENIBCN.LPPNHNIELOA;
				if (Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(eICKOKPLAJM))
				{
					list.Add(item);
				}
				else
				{
					list2.Add(item);
				}
			}
		}
		foreach (GLHJJIHKCFG item2 in list)
		{
			new GIBJNDPKNNP(JLNMAMADDPL.JBJILGPFMHJ()).ILPPGLBPLAA(item2, BDMDNPEEJEE: true);
		}
		foreach (GLHJJIHKCFG item3 in list2)
		{
			new GIBJNDPKNNP(JLNMAMADDPL.JBJILGPFMHJ()).ILPPGLBPLAA(item3, BDMDNPEEJEE: false);
		}
	}
}
