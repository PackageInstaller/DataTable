using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MEOEOMDHIDN
{
	[CompilerGenerated]
	private sealed class ILFLDONBODF
	{
		public StageBattle.Types.SLGAddtionalEvent slgAddtionalEvent;

		public ILFLDONBODF()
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

		internal void AHMFBEANFLL()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101144u, slgAddtionalEvent);
		}
	}

	private Image AMGDCGBFLAP;

	private Text OIKANHPLMJB;

	private Text MEGECGJGIEE;

	private GFButton ODBJDHBEBMK;

	private Image POGMMJDKPFJ;

	private GameObject KDEEIFHFNEE;

	private StageBattle.Types.SLGAddtionalEvent BOAPHBEKHNJ;

	public MEOEOMDHIDN()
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

	public void ICCAAPLIKOD(bool LIGNLLAANKI)
	{
		ODBJDHBEBMK.interactable = LIGNLLAANKI;
	}

	public void OGFFHNPNCEJ(StageBattle.Types.SLGAddtionalEvent GMDEDPKOFIC, Transform OFMMBJAKPIN)
	{
		ILFLDONBODF CS_0024_003C_003E8__locals4 = new ILFLDONBODF();
		CS_0024_003C_003E8__locals4.slgAddtionalEvent = GMDEDPKOFIC;
		BOAPHBEKHNJ = CS_0024_003C_003E8__locals4.slgAddtionalEvent;
		KDEEIFHFNEE = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Btn_CombatEventBuffItem.prefab");
		KDEEIFHFNEE.transform.SetParent(OFMMBJAKPIN, worldPositionStays: false);
		LuaBindingNew component = KDEEIFHFNEE.GetComponent<LuaBindingNew>();
		OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
		AMGDCGBFLAP = component.GMBACJEEACH<Image>("mImgBuffEvent");
		OIKANHPLMJB = component.GMBACJEEACH<Text>("mTxtNum");
		MEGECGJGIEE = component.GMBACJEEACH<Text>("mTxtState");
		ODBJDHBEBMK = component.GMBACJEEACH<GFButton>("mBtnBuffEvent");
		POGMMJDKPFJ = component.GMBACJEEACH<Image>("mImgBuff");
		ODBJDHBEBMK.onClick.AddListener(() =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101144u, CS_0024_003C_003E8__locals4.slgAddtionalEvent);
		});
		OIKANHPLMJB.text = ((int)CS_0024_003C_003E8__locals4.slgAddtionalEvent.TriggerRound - oGNDAJIEOHA.FLELAEACHCH + 1).ToString();
		POGMMJDKPFJ.sprite = APCFNMEIDEM.IIIPKEMOKOD(LKPKEOCIFAI.FNDKCHDODEH.MKODFPFEPPE);
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KDEEIFHFNEE.gameObject);
	}

	public StageBattle.Types.SLGAddtionalEvent EODJBKACIBN()
	{
		return BOAPHBEKHNJ;
	}
}
