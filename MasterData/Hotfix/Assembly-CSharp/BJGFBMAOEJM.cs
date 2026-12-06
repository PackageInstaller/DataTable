using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BJGFBMAOEJM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class HIHJLMOGMIK
	{
		[CompilerGenerated]
		private uint LEGBCLIOJBP__BackingField;

		public uint PLCKJOKPHBA
		{
			[CompilerGenerated]
			get
			{
				return LEGBCLIOJBP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LEGBCLIOJBP__BackingField = value;
			}
		}

		public HIHJLMOGMIK(uint MIDHPOMKBOM)
		{
			PLCKJOKPHBA = MIDHPOMKBOM;
		}
	}

	private class MHJFAGAJBEP : global::IEHFMHJIOKH<uint>
	{
		private Text DCLHIBHKHKB;

		private Text JLANDIPLNBF;

		private Image GCLAMIDCKEG;

		private RectTransform MHJBILDBJLP;

		private RectTransform KNLOEPNJDIK;

		public MHJFAGAJBEP(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			JLANDIPLNBF = componentInChildren.GMBACJEEACH<Text>("mText_Info");
			GCLAMIDCKEG = componentInChildren.GMBACJEEACH<Image>("mImage_Icon");
			MHJBILDBJLP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Tag");
			KNLOEPNJDIK = componentInChildren.GMBACJEEACH<RectTransform>("mAnimator_Root");
			MHJBILDBJLP.gameObject.SetActive(value: false);
		}

		public override void OOBMAFNFHCM()
		{
			uint jPCDKDEOKMG = JPCDKDEOKMG;
			LMAKDPECGDF dataById = LKPKEOCIFAI.EJPIJJLLGAF.GetDataById(jPCDKDEOKMG);
			if (dataById == null)
			{
				return;
			}
			HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(dataById.PAICNDDONKG);
			if (dataById2 != null)
			{
				uint num = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.HBGPCKPIHHB(dataById.MFCEICGKLFP);
				string text = $"[{Mathf.Min(num, dataById.INBEPFFJIJG)}/{dataById.INBEPFFJIJG}]";
				if (num >= dataById.INBEPFFJIJG)
				{
					text = "<color=#F26C1C>" + text + "</color>";
				}
				DCLHIBHKHKB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE + text;
				JLANDIPLNBF.text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
				KNLOEPNJDIK.PLEEIGGKEIJ<CanvasGroup>().alpha = ((num < dataById.INBEPFFJIJG) ? 0.5f : 1f);
				GCLAMIDCKEG.sprite = APCFNMEIDEM.LGJEJJEGPKH(dataById.HJANMMINPGN);
			}
		}
	}

	private Text HFNPHAELKID;

	private Text DOAJLEEHMAH;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private HIHJLMOGMIK ADDKIFNONCJ;

	private readonly List<MHJFAGAJBEP> KBDEDFFPCNM = new List<MHJFAGAJBEP>();

	private void AEFFCPOCIBL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HFNPHAELKID = componentInChildren.GMBACJEEACH<Text>("mText_TextTitle");
		DOAJLEEHMAH = componentInChildren.GMBACJEEACH<Text>("mText_TextDes");
		GDAFPBPJKPG = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = componentInChildren.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = AEFFCPOCIBL;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = OONPCFFJLGJ;
	}

	protected override void CGECMKLPJAO()
	{
		uint num = ADDKIFNONCJ.PLCKJOKPHBA;
		BAKDEEOMEOF dataById = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(num);
		if (dataById != null)
		{
			HFNPHAELKID.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			DOAJLEEHMAH.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		}
	}

	protected override void MHEEICBDOEE()
	{
		KBDEDFFPCNM.HIBOLFFMMNI();
		base.MHEEICBDOEE();
	}

	public BJGFBMAOEJM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	protected override void FAGHHFMMNLH()
	{
		ADDKIFNONCJ = (HIHJLMOGMIK)MMCIMBBDCPD.CEGOMBCLFEM;
		uint num = ADDKIFNONCJ.PLCKJOKPHBA;
		foreach (uint item in LKPKEOCIFAI.OKNGNKDDJCM.GetDataById(num).BJHIGAPDGBP)
		{
			MHJFAGAJBEP mHJFAGAJBEP = new MHJFAGAJBEP(FAALMOIFKAC.AGKMMNILDEP());
			mHJFAGAJBEP.PKBKGFGNFBL(item);
			mHJFAGAJBEP.OOBMAFNFHCM();
			KBDEDFFPCNM.Add(mHJFAGAJBEP);
		}
		base.FAGHHFMMNLH();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
