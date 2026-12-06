using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GILJBOABHEI
{
	public enum JBCLMJENGKK
	{
		Buy,
		Sell
	}

	[CompilerGenerated]
	private sealed class BHBOJHBOIGP
	{
		public Action<uint> onClick;

		public uint subType;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick?.Invoke(subType);
		}

		public BHBOJHBOIGP()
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

	private JBCLMJENGKK BAHMLNBGDEE;

	public uint FILEGIMMGKF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HBIKALEDCHO;

	private RectTransform HCCCMKBBEIF;

	private Image BGGGAFKCENO;

	private Animator PJIGLJLDBIJ;

	private RectTransform OGDCODHAKIF;

	private Text ALECGJNLLNK;

	private void JGNJENEBELA()
	{
		if (FILEGIMMGKF == 0)
		{
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_All"));
			return;
		}
		GOHMINAOAOF dataById = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(FILEGIMMGKF);
		if (dataById != null)
		{
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF(dataById.HJANMMINPGN));
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HBIKALEDCHO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		BGGGAFKCENO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_icon");
		PJIGLJLDBIJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Item");
		OGDCODHAKIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RepairNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void MHEEICBDOEE()
	{
	}

	public GILJBOABHEI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void JGHNDLHIKLO()
	{
		if (FILEGIMMGKF == 0)
		{
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_All"));
			return;
		}
		FDHPGANCBJC dataById = LKPKEOCIFAI.AHLAIPGBLII.GetDataById(FILEGIMMGKF);
		if (dataById != null)
		{
			BGGGAFKCENO.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF(dataById.HJANMMINPGN));
		}
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		HBIKALEDCHO.interactable = !AEGBDPPNNHC;
	}

	public void PKBKGFGNFBL(JBCLMJENGKK PAPJDGEPNMB, uint FILEGIMMGKF, Action<uint> FAPMMFAGJFE)
	{
		BHBOJHBOIGP CS_0024_003C_003E8__locals5 = new BHBOJHBOIGP();
		CS_0024_003C_003E8__locals5.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals5.subType = FILEGIMMGKF;
		BAHMLNBGDEE = PAPJDGEPNMB;
		this.FILEGIMMGKF = CS_0024_003C_003E8__locals5.subType;
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals5.onClick?.Invoke(CS_0024_003C_003E8__locals5.subType);
		};
		if (BAHMLNBGDEE == JBCLMJENGKK.Buy)
		{
			JGHNDLHIKLO();
		}
		else if (BAHMLNBGDEE == JBCLMJENGKK.Sell)
		{
			JGNJENEBELA();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LIECKMJFODD(bool FMDHHEJLPML)
	{
		HCCCMKBBEIF.EJIOKCJNFOL(FMDHHEJLPML);
	}
}
