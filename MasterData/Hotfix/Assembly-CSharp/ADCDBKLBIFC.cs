using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ADCDBKLBIFC
{
	[CompilerGenerated]
	private sealed class MEKMBNAJNOM
	{
		public uint bossId;

		public MEKMBNAJNOM()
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

		internal void IONALCKIEOG(GameObject go)
		{
			BHDILCOGMIB.KDAJHLLHCCA lCHDHKPOFMB = new BHDILCOGMIB.KDAJHLLHCCA
			{
				MHNEDBJJAJC = bossId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESComEnemyInfoDialog, lCHDHKPOFMB);
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton EKCECNHKBEA;

	private Image OLLHFPJANGP;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EKCECNHKBEA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESComEnemyItem");
		OLLHFPJANGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Head");
	}

	public ADCDBKLBIFC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint AAPCABNCGEA)
	{
		MEKMBNAJNOM CS_0024_003C_003E8__locals3 = new MEKMBNAJNOM();
		CS_0024_003C_003E8__locals3.bossId = AAPCABNCGEA;
		FHCOGMKFCOD dataById = LKPKEOCIFAI.KBIPJHOOKDL.GetDataById(CS_0024_003C_003E8__locals3.bossId);
		OLLHFPJANGP.sprite = APCFNMEIDEM.MGDHICNJGFG("Monster", dataById.GECJANICDID);
		EKCECNHKBEA.HNHNMLLJGOI((GameObject go) =>
		{
			BHDILCOGMIB.KDAJHLLHCCA lCHDHKPOFMB = new BHDILCOGMIB.KDAJHLLHCCA
			{
				MHNEDBJJAJC = CS_0024_003C_003E8__locals3.bossId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESComEnemyInfoDialog, lCHDHKPOFMB);
		});
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
