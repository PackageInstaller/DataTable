using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using UnityEngine;
using XLua.LuaUiBind;

public class PJIIOCLIKNL : global::ONKMKGKDLOA<LBOIMNHJOBI>
{
	private bool MGKBIPBIACH;

	private KOMENLBHCMC DAKLKKOCNAK;

	private PKIHOCJABJE LLAMFMOFKAP;

	private HDHAHCNAICI MMFDPIEFOPK;

	private AIHNJIPMPAL BCDCDHHBKEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GCGPDOBNOGK;

	private RectTransform CGLCFMBFJMB;

	private RectTransform BKICDLMJCGD;

	private RectTransform ENDPNGAIIKP;

	protected override void JCIJBBHKLCP()
	{
		base.JCIJBBHKLCP();
		DAKLKKOCNAK.PKBKGFGNFBL(JPCDKDEOKMG);
		LLAMFMOFKAP.PKBKGFGNFBL(JPCDKDEOKMG);
		MMFDPIEFOPK.PKBKGFGNFBL(JPCDKDEOKMG);
		BCDCDHHBKEE.PKBKGFGNFBL(JPCDKDEOKMG);
		IOGCLGKELPJ(JPCDKDEOKMG.HLCEPNJOOLH);
		if (!MGKBIPBIACH && JPCDKDEOKMG.COLCLFFJDDI)
		{
			Singleton<JEPOOGBMJDN>.Instance.IFCKDOKPECA(OOKAFHJKHIG.Outfit);
			Singleton<JEPOOGBMJDN>.Instance.IFCKDOKPECA(OOKAFHJKHIG.Regular);
			Singleton<JEPOOGBMJDN>.Instance.IFCKDOKPECA(OOKAFHJKHIG.LobbyAppearance);
			Singleton<JEPOOGBMJDN>.Instance.IFCKDOKPECA(OOKAFHJKHIG.LobbyGameplay);
			MGKBIPBIACH = true;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCGPDOBNOGK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LobbyRecord");
		CGLCFMBFJMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Achievement");
		BKICDLMJCGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Handbook");
		ENDPNGAIIKP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Badge");
	}

	private unsafe void CKEIMMIMHME(DNJBEJGCEKM IHIJNGMLPPK)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
			{
				if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
				{
					_ = *(int*)(nint)/*Error near IL_004b: Stack underflow*/;
					/*Error near IL_004b: Invalid field token*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
				{
					_ = (short)/*Error near IL_000f: Stack underflow*/;
					/*Error near IL_000f: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
			}
			if ((int)/*Error near IL_0042: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0047: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0049: Stack underflow*/ < /*Error near IL_0049: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_004e: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0050: Stack underflow*/ >= /*Error near IL_0050: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0055: Stack underflow*/ <= /*Error near IL_0055: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0056: Stack underflow*/ = /*Error near IL_0056: Stack underflow*/;
			/*Error near IL_0056: Unknown opcode: 0xED*/;
		}
		if (/*Error near IL_005b: Stack underflow*/ < /*Error near IL_005b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void IBFLLHDMMKE()
	{
		DAKLKKOCNAK.MHEEICBDOEE();
		LLAMFMOFKAP.MHEEICBDOEE();
		MMFDPIEFOPK.MHEEICBDOEE();
		BCDCDHHBKEE.MHEEICBDOEE();
	}

	public override void OOBMAFNFHCM()
	{
		base.OOBMAFNFHCM();
		if (JPCDKDEOKMG != null)
		{
			DAKLKKOCNAK.PKBKGFGNFBL(JPCDKDEOKMG);
			LLAMFMOFKAP.PKBKGFGNFBL(JPCDKDEOKMG);
			MMFDPIEFOPK.PKBKGFGNFBL(JPCDKDEOKMG);
			BCDCDHHBKEE.PKBKGFGNFBL(JPCDKDEOKMG);
		}
	}

	public void IOGCLGKELPJ(uint LCHBIFICKIB)
	{
		DAKLKKOCNAK.IOGCLGKELPJ(LCHBIFICKIB);
		LLAMFMOFKAP.IOGCLGKELPJ(LCHBIFICKIB);
		MMFDPIEFOPK.IOGCLGKELPJ(LCHBIFICKIB);
	}

	protected override UniTask HAPIHHEIADM()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(42402u, CKEIMMIMHME);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42403u, IGNGPBBMPCD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2020u, GOHIBEJIOHL);
		OOBMAFNFHCM();
		return base.HAPIHHEIADM();
	}

	private unsafe void IGNGPBBMPCD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
			{
				if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
				{
					_ = *(int*)(nint)/*Error near IL_004b: Stack underflow*/;
					/*Error near IL_004b: Invalid field token*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
				{
					_ = (short)/*Error near IL_000f: Stack underflow*/;
					/*Error near IL_000f: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
			}
			if ((int)/*Error near IL_0042: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0047: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0049: Stack underflow*/ < /*Error near IL_0049: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_004e: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0050: Stack underflow*/ >= /*Error near IL_0050: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0055: Stack underflow*/ <= /*Error near IL_0055: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0056: Stack underflow*/ = /*Error near IL_0056: Stack underflow*/;
			/*Error near IL_0056: Unknown opcode: 0xED*/;
		}
		if (/*Error near IL_005b: Stack underflow*/ < /*Error near IL_005b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public PJIIOCLIKNL(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA, (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)null)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DAKLKKOCNAK = new KOMENLBHCMC(GCGPDOBNOGK);
		LLAMFMOFKAP = new PKIHOCJABJE(CGLCFMBFJMB);
		MMFDPIEFOPK = new HDHAHCNAICI(BKICDLMJCGD);
		BCDCDHHBKEE = new AIHNJIPMPAL(ENDPNGAIIKP);
	}

	protected override UniTask ABFGFMNBKDO()
	{
		OOBMAFNFHCM();
		Singleton<MessageSystemEx>.Instance.AddListener(42402u, CKEIMMIMHME);
		Singleton<MessageSystemEx>.Instance.AddListener(42403u, IGNGPBBMPCD);
		Singleton<MessageSystemEx>.Instance.AddListener(2020u, GOHIBEJIOHL);
		return base.ABFGFMNBKDO();
	}

	private void GOHIBEJIOHL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BCDCDHHBKEE.PKBKGFGNFBL(JPCDKDEOKMG);
	}
}
