using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCODLKGDLAF
{
	[CompilerGenerated]
	private sealed class ELGNOEAEDCK
	{
		public DOLCKPBHMGD boxData;

		public ELGNOEAEDCK()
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

		internal void IONALCKIEOG(MJHJCPICCOD i)
		{
			JDCPIKIOHNO.KHOPKGIFLDC lCHDHKPOFMB = new JDCPIKIOHNO.KHOPKGIFLDC(CBJLPPMNDPD: false, boxData);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStoreOptionalGiftDialog, lCHDHKPOFMB);
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform HJACHMMDFAL;

	private Image GBPKIOJKBPO;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
	}

	public void MHEEICBDOEE()
	{
	}

	public KCODLKGDLAF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(NPJHNPIMKKL DMLAAAJAFLL, bool CMOFJPIHIFN)
	{
		MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HJACHMMDFAL);
		GBPKIOJKBPO.color = (CMOFJPIHIFN ? OGHFECDKBND.JPDCCPKBBJJ("3E3E3E") : OGHFECDKBND.JPDCCPKBBJJ("212121"));
		foreach (KeyValuePair<uint, uint> item in DMLAAAJAFLL.AGIAEBKPEIM)
		{
			ELGNOEAEDCK CS_0024_003C_003E8__locals4 = new ELGNOEAEDCK();
			CS_0024_003C_003E8__locals4.boxData = LKPKEOCIFAI.BHHNLGACIMG.GetDataById(item.Key);
			if (CS_0024_003C_003E8__locals4.boxData != null)
			{
				uint num = Singleton<BKOLMKMKCJA>.Instance.IBHMCIPOBGC(35u, DMLAAAJAFLL.IHCHOJFOAAJ);
				mJHJCPICCOD.CHNIONLAFDE((item.Key == 1001) ? 4 : 5, APCFNMEIDEM.JJGIPFFFDLA(CS_0024_003C_003E8__locals4.boxData.HJANMMINPGN), -1, (int)item.Value);
				mJHJCPICCOD.OEHACFHOMIH(num >= DMLAAAJAFLL.HBKAGACFDJP);
				mJHJCPICCOD.NEKENOLFAJM(num < DMLAAAJAFLL.HBKAGACFDJP);
				mJHJCPICCOD.MMGENNMKPJJ();
				mJHJCPICCOD.PPCLPDHBEPJ((MJHJCPICCOD i) =>
				{
					JDCPIKIOHNO.KHOPKGIFLDC lCHDHKPOFMB = new JDCPIKIOHNO.KHOPKGIFLDC(CBJLPPMNDPD: false, CS_0024_003C_003E8__locals4.boxData);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStoreOptionalGiftDialog, lCHDHKPOFMB);
				});
			}
		}
		ALECGJNLLNK.text = DMLAAAJAFLL.HBKAGACFDJP.ToString();
	}
}
