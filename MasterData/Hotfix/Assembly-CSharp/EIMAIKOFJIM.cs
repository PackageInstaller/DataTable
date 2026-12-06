using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EIMAIKOFJIM
{
	[CompilerGenerated]
	private sealed class BPILADBGJOG
	{
		public Action<uint> onClick;

		public uint subType;

		public BPILADBGJOG()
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

		internal void IONALCKIEOG(GameObject o)
		{
			onClick?.Invoke(subType);
		}
	}

	public uint FILEGIMMGKF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Image GCLAMIDCKEG;

	public EIMAIKOFJIM(Transform IIHMKDNGOAA)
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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void PKBKGFGNFBL(uint FILEGIMMGKF, Action<uint> FAPMMFAGJFE)
	{
		BPILADBGJOG CS_0024_003C_003E8__locals7 = new BPILADBGJOG();
		CS_0024_003C_003E8__locals7.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals7.subType = FILEGIMMGKF;
		if (CS_0024_003C_003E8__locals7.subType == 0)
		{
			GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_All"));
		}
		else
		{
			FINNKCHDOKA dataById = LKPKEOCIFAI.BMDLIKFIMPJ.GetDataById(CS_0024_003C_003E8__locals7.subType);
			if (dataById != null)
			{
				GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF(dataById.HNBAJOBBJHJ));
			}
		}
		this.FILEGIMMGKF = CS_0024_003C_003E8__locals7.subType;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals7.onClick?.Invoke(CS_0024_003C_003E8__locals7.subType);
		};
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		FFMKONOGMHJ.interactable = !AEGBDPPNNHC;
	}
}
