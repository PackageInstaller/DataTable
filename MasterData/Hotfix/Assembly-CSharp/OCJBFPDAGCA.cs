using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCJBFPDAGCA
{
	[CompilerGenerated]
	private sealed class OLHAGGIAPDN
	{
		public Action<OCJBFPDAGCA> onClick;

		public OCJBFPDAGCA _003C_003E4__this;

		public OLHAGGIAPDN()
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

		internal void AHJGIHDPLNG()
		{
			onClick?.Invoke(_003C_003E4__this);
		}
	}

	private static readonly int GMAAODLDPNI = Animator.StringToHash("Lock");

	[CompilerGenerated]
	private NOIEPNFADMM DOAKMDMIKAH__BackingField;

	[CompilerGenerated]
	private OOEDOMCFFAM FILFHEFNGGH__BackingField;

	private bool DOLLCPJIPHF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BFHCDDBABKH;

	private GFButton EKPPDHJPPMA;

	private Image GAMHADPCEPN;

	private RectTransform NGAHDLCHJLE;

	private RectTransform IIOJHCBMEDD;

	private Animator EOBHELMIIEL;

	private RectTransform AMHIJDNANLG;

	private RectTransform NDKDJMEBOGA;

	public NOIEPNFADMM COCHMNAMING
	{
		[CompilerGenerated]
		get
		{
			return DOAKMDMIKAH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DOAKMDMIKAH__BackingField = value;
		}
	}

	public OOEDOMCFFAM HNGFJEBBPGP
	{
		[CompilerGenerated]
		get
		{
			return FILFHEFNGGH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FILFHEFNGGH__BackingField = value;
		}
	}

	public bool OCPCPAPOHFG => DOLLCPJIPHF;

	public void PBAPOINLKED(bool AEGBDPPNNHC)
	{
		IIOJHCBMEDD.KJKHOEOBEPE(AEGBDPPNNHC);
	}

	public void PKBKGFGNFBL(NOIEPNFADMM MJJDLJOKAIP, Action<OCJBFPDAGCA> FAPMMFAGJFE)
	{
		OLHAGGIAPDN CS_0024_003C_003E8__locals4 = new OLHAGGIAPDN();
		CS_0024_003C_003E8__locals4.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		COCHMNAMING = MJJDLJOKAIP;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(COCHMNAMING.PKKACPLBJDE);
		if (oIJFLKHENML == null)
		{
			return;
		}
		HNGFJEBBPGP = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0]);
		if (HNGFJEBBPGP == null)
		{
			return;
		}
		BFHCDDBABKH.text = COCHMNAMING.JIKLFKMPINJ.EFBNCCHMFCE;
		GAMHADPCEPN.sprite = APCFNMEIDEM.NHJEDHPGNFD("Img_ChrSkinPic_" + HNGFJEBBPGP.CLPIBAHMDDP);
		DOLLCPJIPHF = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(MJJDLJOKAIP.PFGFLECNPJF) == null;
		EOBHELMIIEL.SetBool(GMAAODLDPNI, !DOLLCPJIPHF);
		if (DOLLCPJIPHF)
		{
			EKPPDHJPPMA.ABKMCKCGHPF(() =>
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(800118));
			});
		}
		else
		{
			EKPPDHJPPMA.ABKMCKCGHPF(() =>
			{
				CS_0024_003C_003E8__locals4.onClick?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
			});
		}
		EHCHFGJNPJH();
		MAIFJPCNBGP();
	}

	private void EHCHFGJNPJH()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BFHCDDBABKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkinName");
		EKPPDHJPPMA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrSkinChangeItem");
		GAMHADPCEPN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Skin");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		IIOJHCBMEDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equipped");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		AMHIJDNANLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Several");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void MAIFJPCNBGP()
	{
	}

	public void CBIPHMHCHHI(bool AEGBDPPNNHC)
	{
		EKPPDHJPPMA.interactable = !AEGBDPPNNHC;
	}

	public OCJBFPDAGCA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
