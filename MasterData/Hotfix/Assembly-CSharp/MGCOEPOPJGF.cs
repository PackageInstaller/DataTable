using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MGCOEPOPJGF
{
	[CompilerGenerated]
	private sealed class EFLDPDPNNEP
	{
		public int num;

		public bool isTemp;

		public EFLDPDPNNEP()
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
	private sealed class GPAEEICDHBC
	{
		public OIJFLKHENML itemData;

		public EFLDPDPNNEP CS_0024_003C_003E8__locals1;

		internal void IONALCKIEOG(GameObject go)
		{
			NLMJDPDDGON.AGEIDALCLMF(itemData, CS_0024_003C_003E8__locals1.num, CS_0024_003C_003E8__locals1.isTemp);
		}

		public GPAEEICDHBC()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private GFButton BHMBNPHKLKN;

	private RectTransform OOAPFHPHPAE;

	private Image MCLCEDOAKLC;

	private RectTransform GNMDEMAPHGN;

	public void PKBKGFGNFBL(uint ALILHFIFOGH, int INBEPFFJIJG, bool BOAPNOPEKNH, bool BADPCBMBLEJ)
	{
		EFLDPDPNNEP eFLDPDPNNEP = new EFLDPDPNNEP();
		eFLDPDPNNEP.num = INBEPFFJIJG;
		eFLDPDPNNEP.isTemp = BOAPNOPEKNH;
		OOAPFHPHPAE.KJKHOEOBEPE(eFLDPDPNNEP.isTemp);
		GNMDEMAPHGN.KJKHOEOBEPE(BADPCBMBLEJ);
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(ALILHFIFOGH);
		if (dataById != null)
		{
			GPAEEICDHBC CS_0024_003C_003E8__locals6 = new GPAEEICDHBC();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = eFLDPDPNNEP;
			CS_0024_003C_003E8__locals6.itemData = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.EILCGKOGKIP);
			APCFNMEIDEM.KCDPEBICDPI((int)CS_0024_003C_003E8__locals6.itemData.IHCHOJFOAAJ, GCLAMIDCKEG);
			BHMBNPHKLKN.HNHNMLLJGOI((GameObject go) =>
			{
				NLMJDPDDGON.AGEIDALCLMF(CS_0024_003C_003E8__locals6.itemData, CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.num, CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.isTemp);
			});
		}
		if (eFLDPDPNNEP.num >= LKPKEOCIFAI.KBFJJEPNPOD.ILEDOILDOAD[0] && eFLDPDPNNEP.num < LKPKEOCIFAI.KBFJJEPNPOD.ILEDOILDOAD[1])
		{
			MCLCEDOAKLC.sprite = APCFNMEIDEM.GNJPECGNGKP("Img_GuildWarFactionQuestScore_Up1");
		}
		else if (eFLDPDPNNEP.num >= LKPKEOCIFAI.KBFJJEPNPOD.KOAJBFLKCMM[0] && eFLDPDPNNEP.num < LKPKEOCIFAI.KBFJJEPNPOD.KOAJBFLKCMM[1])
		{
			MCLCEDOAKLC.sprite = APCFNMEIDEM.GNJPECGNGKP("Img_GuildWarFactionQuestScore_Up2");
		}
		else if (eFLDPDPNNEP.num >= LKPKEOCIFAI.KBFJJEPNPOD.ADMPMKDALAH[0])
		{
			MCLCEDOAKLC.sprite = APCFNMEIDEM.GNJPECGNGKP("Img_GuildWarFactionQuestScore_Up3");
		}
		else if (eFLDPDPNNEP.num > LKPKEOCIFAI.KBFJJEPNPOD.BGGJCCFANNM[0] && eFLDPDPNNEP.num <= LKPKEOCIFAI.KBFJJEPNPOD.BGGJCCFANNM[1])
		{
			MCLCEDOAKLC.sprite = APCFNMEIDEM.GNJPECGNGKP("Img_GuildWarFactionQuestScore_Down1");
		}
		else if (eFLDPDPNNEP.num > LKPKEOCIFAI.KBFJJEPNPOD.DMCPKJFAADP[0] && eFLDPDPNNEP.num <= LKPKEOCIFAI.KBFJJEPNPOD.DMCPKJFAADP[1])
		{
			MCLCEDOAKLC.sprite = APCFNMEIDEM.GNJPECGNGKP("Img_GuildWarFactionQuestScore_Down2");
		}
		else if (eFLDPDPNNEP.num <= LKPKEOCIFAI.KBFJJEPNPOD.PNHJOJOKILC[1])
		{
			MCLCEDOAKLC.sprite = APCFNMEIDEM.GNJPECGNGKP("Img_GuildWarFactionQuestScore_Down3");
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		OOAPFHPHPAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Limit");
		MCLCEDOAKLC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_State");
		GNMDEMAPHGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Received");
	}

	public MGCOEPOPJGF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
