using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCINOKGJJJE
{
	[CompilerGenerated]
	private sealed class CHGHAJIPKLG
	{
		public Action callBack;

		public CHGHAJIPKLG()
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
			callBack();
		}
	}

	public uint BJHIGAPDGBP;

	private uint CCFNJIAIHMB;

	private bool NHGJFIGOIGG;

	private bool CBJLPPMNDPD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Text DCLHIBHKHKB;

	private CanvasGroup EAKMIDEBFMN;

	private Button BIBBLDBHDHH;

	public OCINOKGJJJE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void JBPKCCPHNCO()
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(BJHIGAPDGBP);
		DCLHIBHKHKB.text = oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE;
		new MJHJCPICCOD(BIBBLDBHDHH.transform).OEFDOBHINHI(BJHIGAPDGBP, (int)CCFNJIAIHMB, 0L);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		if (CBJLPPMNDPD)
		{
			EAKMIDEBFMN.gameObject.KLCJCELOAKB(!NHGJFIGOIGG | GFDABLKFBKG);
		}
		else
		{
			EAKMIDEBFMN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, uint CCFNJIAIHMB, bool NHGJFIGOIGG, bool CBJLPPMNDPD, Action LBMGENDDBAI = null)
	{
		CHGHAJIPKLG CS_0024_003C_003E8__locals3 = new CHGHAJIPKLG();
		CS_0024_003C_003E8__locals3.callBack = LBMGENDDBAI;
		BJHIGAPDGBP = IHCHOJFOAAJ;
		this.CCFNJIAIHMB = CCFNJIAIHMB;
		this.NHGJFIGOIGG = NHGJFIGOIGG;
		this.CBJLPPMNDPD = CBJLPPMNDPD;
		JBPKCCPHNCO();
		if (NHGJFIGOIGG && CS_0024_003C_003E8__locals3.callBack != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject o) =>
			{
				CS_0024_003C_003E8__locals3.callBack();
			};
		}
		else
		{
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(FFMKONOGMHJ.gameObject, IHCHOJFOAAJ);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mTrans_Select");
		BIBBLDBHDHH = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_InstantObj");
	}
}
