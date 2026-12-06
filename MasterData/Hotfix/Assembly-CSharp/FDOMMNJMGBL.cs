using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using LogEngine;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FDOMMNJMGBL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum EFBIALINPME
	{
		SupportCharacter = 1,
		BattleResult,
		VouchResultEnd,
		VouchResultBattle
	}

	public class JGMIDKLABHE
	{
		public uint HADLJHNHFNC;

		public EFBIALINPME BPGODFHABBN;

		public uint MBFICIEIMCL;

		public Action MICGDCPMEBJ;

		public List<Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint>> HPAIIEKCBNN;

		public void KBNPEGEOKDM(uint MBFICIEIMCL, List<Tuple<IMIPKEGHHMP, EOICOPLMKAL, HAGAKAADOFL, uint>> HPAIIEKCBNN)
		{
			this.MBFICIEIMCL = MBFICIEIMCL;
			this.HPAIIEKCBNN = HPAIIEKCBNN;
		}

		public void BKCOBMLPMOF(Action JJKNCOLEFOO)
		{
			MICGDCPMEBJ = JJKNCOLEFOO;
		}

		public JGMIDKLABHE(uint BBADBPKMNDA, EFBIALINPME PAPJDGEPNMB = EFBIALINPME.SupportCharacter)
		{
			HADLJHNHFNC = BBADBPKMNDA;
			BPGODFHABBN = PAPJDGEPNMB;
		}
	}

	private uint LNELHJPOFHG;

	private EFBIALINPME KPGHILHHFMB;

	private JGMIDKLABHE FJOHFBDLKDH;

	private GDDLOAOPFFK DPNICLONFKL;

	private static long JOICHEMOJEO = 0L;

	public static long KFEOBGGGJDE = 3L;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private Text MDPHBEDHNFI;

	private Text AINPMEKJEKG;

	private Text EAKDOFGFIMB;

	private Text KCDGAIEEALN;

	private Text KGMAEMCMHIG;

	private Text PCKHDCEHFFF;

	private Text BKLFOGGFGHI;

	private Text ALECGJNLLNK;

	private Text AHJJALEDFOD;

	private Text DCLHIBHKHKB;

	private Text LGOGPEMOLDN;

	private Text MIFDJNKHAEC;

	private Button GDAFPBPJKPG;

	private GFButton CIJKMPKNICP;

	private GFButton HGKPHLHBIMF;

	private Button MDOKDHOMPNJ;

	private ScrollListChild JEFGCKMENJG;

	private RectTransform HMEFOPBCPEN;

	private RectTransform IODLNKPODAF;

	private RectTransform LNPBCLBBDPO;

	private RectTransform PBBEDPCDDPB;

	private Image JLAOPHIJGLJ;

	private Image KAHBJFFPCGE;

	private RectTransform OGEFADHGNCJ;

	private Image GIFLEONBHIE;

	private Image LMOJAIEHJMC;

	private RectTransform KMFLDGIIBLM;

	private RectTransform ICNPIAEKMDK;

	private UIReplaceSkin FFJLACAGJMO;

	private RectTransform HILDPIOJDLJ;

	private RectTransform OBOMNBPPEBP;

	private RectTransform FKMLMONLAIE;

	private RectTransform LFMJCJCLBOF;

	private RectTransform OLFDCPEMDHH;

	private void OEOBMBPCACM()
	{
		KMFLDGIIBLM.KJKHOEOBEPE(!BEHLIBDOEDL());
	}

	private void FNENLMFPENL()
	{
		if (LNELHJPOFHG == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in HFKAEGCLGKO.HBECPFFJHJI(LNELHJPOFHG).NDAGBLJEBPL)
		{
			uint key = item.Key;
			uint value = item.Value;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
			LMOJAIEHJMC.sprite = APCFNMEIDEM.IDCLFCHCJHK("Icon/" + dataById?.BOBFHGFNCKJ, dataById?.HJANMMINPGN);
			MIFDJNKHAEC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570162), value);
		}
	}

	public FDOMMNJMGBL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (!(BLBAOLKJKLI.CEGOMBCLFEM is JGMIDKLABHE jGMIDKLABHE))
		{
			LoggerHelper.Error("没有传入有效参数!");
			return;
		}
		LNELHJPOFHG = jGMIDKLABHE.HADLJHNHFNC;
		KPGHILHHFMB = jGMIDKLABHE.BPGODFHABBN;
		FJOHFBDLKDH = jGMIDKLABHE;
	}

	[CompilerGenerated]
	private void JNLALLLOEAN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public bool EMFLEMFGFBE()
	{
		if (MFOJJCADFLK.FNGCCMMKDEK(Singleton<BNDNAEHHCIL>.Instance.BNDKJOINOHP(LNELHJPOFHG)))
		{
			LoggerHelper.Info("bbs的url为空！将尝试重新获取url");
			ClientConfig.TryRequireOssResUrl();
			return false;
		}
		return true;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		AINPMEKJEKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title_1");
		EAKDOFGFIMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Support1");
		KCDGAIEEALN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank");
		KGMAEMCMHIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Support2");
		PCKHDCEHFFF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RankNum");
		BKLFOGGFGHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ValueNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		AHJJALEDFOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank2");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LGOGPEMOLDN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Uid");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		CIJKMPKNICP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DownLoad");
		HGKPHLHBIMF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_WeChat");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		JEFGCKMENJG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpChrItemList");
		HMEFOPBCPEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Boss");
		IODLNKPODAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Avater");
		LNPBCLBBDPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Support");
		PBBEDPCDDPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Settlement");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		KAHBJFFPCGE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AvatarHead");
		OGEFADHGNCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ScreenshotRoot");
		GIFLEONBHIE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AvatarShadow");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		KMFLDGIIBLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShareBubby");
		ICNPIAEKMDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRank");
		FFJLACAGJMO = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossSupportShareDialog");
		HILDPIOJDLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LogoCH");
		OBOMNBPPEBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LogoUS");
		FKMLMONLAIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LogoJP");
		LFMJCJCLBOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LogoKR");
		OLFDCPEMDHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DynamicHead");
	}

	[CompilerGenerated]
	private void PNNLCFCEPLF(int ACLKPJIAEPK)
	{
		if (ACLKPJIAEPK == -1000001)
		{
			HFKAEGCLGKO.ECGBIBIKJPB(LNELHJPOFHG, KGKLCFEOLPC.ReasonSub2Share);
			FJOHFBDLKDH.MICGDCPMEBJ?.Invoke();
		}
		ACCJMMDNLHE();
	}

	private void MEGIHKALMNO()
	{
	}

	private uint AKNHCLPODMM(EFBIALINPME PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case EFBIALINPME.SupportCharacter:
			return 1u;
		case EFBIALINPME.BattleResult:
			return 2u;
		case EFBIALINPME.VouchResultEnd:
		case EFBIALINPME.VouchResultBattle:
			return 3u;
		default:
			return 0u;
		}
	}

	private Texture2D ELPBGDKBNHL()
	{
		MDOKDHOMPNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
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
		MDOKDHOMPNJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		return texture2D;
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
			OIIOOCMHDAO.BAHFIJKHLEE(AKNHCLPODMM(KPGHILHHFMB), PKBIMDCKBGL.LocalSave, GFIHBAKAAHG(KPGHILHHFMB));
		}
	}

	public void ACCJMMDNLHE()
	{
		string text = Singleton<BNDNAEHHCIL>.Instance.BNDKJOINOHP(LNELHJPOFHG);
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			LoggerHelper.Info("bbs的url为空！将尝试重新获取url");
			ClientConfig.TryRequireOssResUrl();
			return;
		}
		string text2 = (KBEBLHEANKM.LHPJEEKKJCE() ? string.Empty : ("?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token)));
		text += text2;
		OIIOOCMHDAO.BAHFIJKHLEE(AKNHCLPODMM(KPGHILHHFMB), PKBIMDCKBGL.OfficialCommunity, GFIHBAKAAHG(KPGHILHHFMB));
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(text))
		{
			HELGKFALMAF.FJCKNDEFDKB(text, DBCBNIIACHO.OutSourceURL);
		}
	}

	private uint GFIHBAKAAHG(EFBIALINPME PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			EFBIALINPME.SupportCharacter => 1u, 
			EFBIALINPME.VouchResultBattle => 2u, 
			EFBIALINPME.BattleResult => 3u, 
			EFBIALINPME.VouchResultEnd => 4u, 
			_ => 0u, 
		};
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnShareRewardGot, BKNCJCEJHKD);
		if (DPNICLONFKL != null)
		{
			DPNICLONFKL.MHEEICBDOEE();
			DPNICLONFKL = null;
		}
		base.FALCDMCOLAO();
	}

	private void BLNADMDHGNK()
	{
		BNDNAEHHCIL.FBGJMJOALOO(LNELHJPOFHG);
		IODLNKPODAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		HMEFOPBCPEN.KJKHOEOBEPE(JLDANEKNAAH: false);
		LNPBCLBBDPO.KJKHOEOBEPE(JLDANEKNAAH: false);
		PBBEDPCDDPB.KJKHOEOBEPE(JLDANEKNAAH: false);
		OEOBMBPCACM();
		switch (KPGHILHHFMB)
		{
		case EFBIALINPME.SupportCharacter:
		{
			AINPMEKJEKG.text = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(LNELHJPOFHG)?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
			IODLNKPODAF.KJKHOEOBEPE(JLDANEKNAAH: true);
			LNPBCLBBDPO.KJKHOEOBEPE(JLDANEKNAAH: true);
			uint num3 = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
			MBMALCLKELO dataById2 = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num3);
			Sprite sprite2 = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById2.KOEOHACHIOF);
			JLAOPHIJGLJ.sprite = sprite2;
			GIFLEONBHIE.sprite = sprite2;
			EAKDOFGFIMB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570036), dataById2.LOFOELMBDBM.EFBNCCHMFCE);
			uint lLHOLOLDGHL = Singleton<BNDNAEHHCIL>.Instance.FIJDFFCHEJB(num3);
			KCDGAIEEALN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570037), HFKAEGCLGKO.CBCFCHHEGJO(lLHOLOLDGHL));
			break;
		}
		case EFBIALINPME.BattleResult:
			DPNICLONFKL = new GDDLOAOPFFK(HMEFOPBCPEN);
			DPNICLONFKL.AGHHMENBCAK(IDJOLHPECMD: true);
			DPNICLONFKL.JAIGFGCLDOD(LNELHJPOFHG);
			DPNICLONFKL.LFNCHMAJOPH(FJOHFBDLKDH.MBFICIEIMCL);
			DPNICLONFKL.PANJLKJCLIB(FJOHFBDLKDH.HPAIIEKCBNN);
			break;
		case EFBIALINPME.VouchResultEnd:
		case EFBIALINPME.VouchResultBattle:
		{
			IODLNKPODAF.KJKHOEOBEPE(JLDANEKNAAH: true);
			PBBEDPCDDPB.KJKHOEOBEPE(JLDANEKNAAH: true);
			uint num = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
			MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
			Sprite sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.KOEOHACHIOF);
			JLAOPHIJGLJ.sprite = sprite;
			GIFLEONBHIE.sprite = sprite;
			KGMAEMCMHIG.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570112), dataById.LOFOELMBDBM.EFBNCCHMFCE);
			PCKHDCEHFFF.text = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(num).ToString();
			BKLFOGGFGHI.text = Singleton<BNDNAEHHCIL>.Instance.JHJHPCLIPGN(num).ToString();
			if (BNDNAEHHCIL.FBGJMJOALOO(LNELHJPOFHG) == GKJLPBCKBLK.Battle)
			{
				ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570115), Singleton<BNDNAEHHCIL>.Instance.OMMHPKBDFDO(LNELHJPOFHG));
			}
			else
			{
				ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570115), Singleton<BNDNAEHHCIL>.Instance.OMMHPKBDFDO(LNELHJPOFHG));
			}
			ICNPIAEKMDK.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (Singleton<BNDNAEHHCIL>.Instance.EBBEEKCDLJO(LNELHJPOFHG, out var GGELCJBEGHB))
			{
				string arg = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570107), GGELCJBEGHB);
				AHJJALEDFOD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570116), arg);
				break;
			}
			uint num2 = Singleton<BNDNAEHHCIL>.Instance.IELHHBLKHLM?.AGMECIEFKJB ?? 0;
			if (num2 != 0)
			{
				string arg2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570108), num2);
				AHJJALEDFOD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570116), arg2);
			}
			else
			{
				AHJJALEDFOD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570116), HOMJKCMHFCE.OEFJKLGKDEC(570131));
			}
			break;
		}
		}
	}

	[CompilerGenerated]
	private void HHLKBHJIABC(GameObject PJIBLJBPEAO)
	{
		FGKEDPIPIHK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		FNENLMFPENL();
		if (LNELHJPOFHG != 0)
		{
			NLOAICMLDPL();
			BLNADMDHGNK();
			Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnShareRewardGot, BKNCJCEJHKD);
			HFKAEGCLGKO.HODENJDBHLB(LNELHJPOFHG, FFJLACAGJMO);
			MEGIHKALMNO();
		}
	}

	private bool BEHLIBDOEDL()
	{
		return BNDNAEHHCIL.FBGJMJOALOO(LNELHJPOFHG) switch
		{
			GKJLPBCKBLK.Prepare => Singleton<BNDNAEHHCIL>.Instance.FIMBEDNAPNL(LNELHJPOFHG).JGKFHCJLNGF(), 
			GKJLPBCKBLK.Battle => Singleton<BNDNAEHHCIL>.Instance.GEMGHFMPHGI(LNELHJPOFHG).JGKFHCJLNGF(), 
			GKJLPBCKBLK.Result => Singleton<BNDNAEHHCIL>.Instance.GGFFHBGJAJE(LNELHJPOFHG).JGKFHCJLNGF(), 
			_ => false, 
		};
	}

	[CompilerGenerated]
	private void AFLNALJIAAE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void BKNCJCEJHKD(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		OEOBMBPCACM();
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		ButtonEventTriggerListener.GMBACJEEACH(HGKPHLHBIMF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!EMFLEMFGFBE())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(279019));
			}
			else
			{
				FGKEDPIPIHK();
				if (!BEHLIBDOEDL())
				{
					AAFNKLJPFCM dKMPBDOFJNA = new AAFNKLJPFCM
					{
						KPHCPDGPJBC = LNELHJPOFHG,
						MJCJGJMKAGE = LNABAMMIJIL.TypeShare
					};
					Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int ACLKPJIAEPK) =>
					{
						if (ACLKPJIAEPK == -1000001)
						{
							HFKAEGCLGKO.ECGBIBIKJPB(LNELHJPOFHG, KGKLCFEOLPC.ReasonSub2Share);
							FJOHFBDLKDH.MICGDCPMEBJ?.Invoke();
						}
						ACCJMMDNLHE();
					});
				}
				else
				{
					ACCJMMDNLHE();
				}
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(CIJKMPKNICP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FGKEDPIPIHK();
		};
	}

	[CompilerGenerated]
	private void HDDKOMGKFNB(GameObject PJIBLJBPEAO)
	{
		if (!EMFLEMFGFBE())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(279019));
			return;
		}
		FGKEDPIPIHK();
		if (!BEHLIBDOEDL())
		{
			AAFNKLJPFCM dKMPBDOFJNA = new AAFNKLJPFCM
			{
				KPHCPDGPJBC = LNELHJPOFHG,
				MJCJGJMKAGE = LNABAMMIJIL.TypeShare
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int ACLKPJIAEPK) =>
			{
				if (ACLKPJIAEPK == -1000001)
				{
					HFKAEGCLGKO.ECGBIBIKJPB(LNELHJPOFHG, KGKLCFEOLPC.ReasonSub2Share);
					FJOHFBDLKDH.MICGDCPMEBJ?.Invoke();
				}
				ACCJMMDNLHE();
			});
		}
		else
		{
			ACCJMMDNLHE();
		}
	}

	private void NLOAICMLDPL()
	{
		JHGMLCBBPHM.HKNFIHOKLMN(KAHBJFFPCGE, OLFDCPEMDHH, Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO?.GDCAAELMKBE ?? 0, Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Female);
		DCLHIBHKHKB.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		LGOGPEMOLDN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(391027) + ": " + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		AEAEMNGPIFA.text = $"{dateTime:yyyy/MM/dd HH:mm}";
	}
}
