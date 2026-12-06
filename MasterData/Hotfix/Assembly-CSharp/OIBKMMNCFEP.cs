using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OIBKMMNCFEP
{
	public enum MBEMFOACECD
	{
		Attack,
		Resource
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform AFPLAKDLJEE;

	private RectTransform IOHPBPBPALL;

	private Text LDKFKIKKCHN;

	private RectTransform MKLLFHOCHEB;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(ANADPOOBMNK HCPOADIFHII)
	{
		LDKFKIKKCHN.text = HCPOADIFHII.BFMLOLHOLPC.EFBNCCHMFCE;
		if (Singleton<DJPFBGFCPHG>.Instance.HGKOPOOBHOK(HCPOADIFHII.OEHBJHOIKDN))
		{
			CEJLOKCKGEN(MBEMFOACECD.Resource);
		}
		else if (Singleton<DJPFBGFCPHG>.Instance.BOFGCNOJHKK(HCPOADIFHII.OEHBJHOIKDN))
		{
			uint num = Singleton<DJPFBGFCPHG>.Instance.BJDJEFAPCME((DJPFBGFCPHG.GGPGJNPBINC)HCPOADIFHII.OEHBJHOIKDN, HCPOADIFHII.AAIHONDHEGA);
			if (num != 0)
			{
				CEJLOKCKGEN((num != 1) ? MBEMFOACECD.Resource : MBEMFOACECD.Attack);
			}
		}
		else
		{
			LoggerHelper.Info("[GuildWar] 未知Buff类型");
		}
	}

	private void CEJLOKCKGEN(MBEMFOACECD PAPJDGEPNMB)
	{
		IOHPBPBPALL.KJKHOEOBEPE(PAPJDGEPNMB == MBEMFOACECD.Attack);
		AFPLAKDLJEE.KJKHOEOBEPE(PAPJDGEPNMB == MBEMFOACECD.Resource);
	}

	public OIBKMMNCFEP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AFPLAKDLJEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconResource");
		IOHPBPBPALL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconBattle");
		LDKFKIKKCHN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Resource");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
	}

	public void KCKMOHCANIL(bool IDJOLHPECMD)
	{
		MKLLFHOCHEB.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
