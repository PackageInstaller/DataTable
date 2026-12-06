using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LNFCLLIHKLD
{
	[CompilerGenerated]
	private sealed class FJFHOOHEPEC
	{
		public bool isEnter;

		internal void PMMIKCFOIBN(int ret)
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteChapterPanel, isEnter);
			}
		}

		public FJFHOOHEPEC()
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

	private Text KKDCPNGMMMO;

	private Text CEIIFDLOLHH;

	private Text GBLACFPNGII;

	private Text CDBDBDGHOCG;

	private RectTransform ONHBPIGLEDN;

	private RectTransform GFBMMECLAKF;

	public void LAOHAIGECEA()
	{
		Singleton<KILGDGPEMBF>.Instance.EGAAOGADCGG((int code) =>
		{
			if (code == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				FJFHOOHEPEC CS_0024_003C_003E8__locals2 = new FJFHOOHEPEC();
				CS_0024_003C_003E8__locals2.isEnter = Singleton<KILGDGPEMBF>.Instance.EPFDPEIEDBM();
				Singleton<KILGDGPEMBF>.Instance.HKGFONIOFDM((int ret) =>
				{
					if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteChapterPanel, CS_0024_003C_003E8__locals2.isEnter);
					}
				});
			}
		});
	}

	public void PKBKGFGNFBL()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		int num = Singleton<KILGDGPEMBF>.Instance.KHKMMMPFIJG();
		int num2 = Singleton<KILGDGPEMBF>.Instance.LKKCGHJFOKJ();
		int num3 = Singleton<KILGDGPEMBF>.Instance.MLDBPKMMPDG();
		int num4 = Singleton<KILGDGPEMBF>.Instance.KEMCBHIADKE();
		KKDCPNGMMMO.text = num.ToString();
		CEIIFDLOLHH.text = "/" + num3;
		GBLACFPNGII.text = num2.ToString();
		CDBDBDGHOCG.text = "/" + num4;
		ONHBPIGLEDN.gameObject.JMHGAPHAOEO(num >= num3);
		GFBMMECLAKF.gameObject.JMHGAPHAOEO(num2 >= num4);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public LNFCLLIHKLD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KKDCPNGMMMO = EBPOFLJGDIC.GMBACJEEACH<Text>("mAward1_Num1_1");
		CEIIFDLOLHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mAward1_Num1_2");
		GBLACFPNGII = EBPOFLJGDIC.GMBACJEEACH<Text>("mAward2_Num1_1");
		CDBDBDGHOCG = EBPOFLJGDIC.GMBACJEEACH<Text>("mAward2_Num1_2");
		ONHBPIGLEDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans1_Finish");
		GFBMMECLAKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans2_Finish");
	}
}
