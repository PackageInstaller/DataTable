using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HIFPIANIAJK
{
	[CompilerGenerated]
	private sealed class GKJIBJDBHHC
	{
		public Action<int> onClickSupportChipItem;

		public int index;

		public GKJIBJDBHHC()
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
			onClickSupportChipItem(index);
		}
	}

	public int JFDBEBMJNEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Image GCLAMIDCKEG;

	private RectTransform IJOMEACFEBG;

	private RectTransform BFOOKOHMLPL;

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, Action<int> IPKHHIMJDNE, string CBJFCPEKEPN, uint INBEPFFJIJG, Sprite CNGDHEDGPMP)
	{
		GKJIBJDBHHC CS_0024_003C_003E8__locals5 = new GKJIBJDBHHC();
		CS_0024_003C_003E8__locals5.onClickSupportChipItem = IPKHHIMJDNE;
		CS_0024_003C_003E8__locals5.index = JFDBEBMJNEE;
		this.JFDBEBMJNEE = CS_0024_003C_003E8__locals5.index;
		DCLHIBHKHKB.text = CBJFCPEKEPN;
		ALECGJNLLNK.text = INBEPFFJIJG.ToString();
		GCLAMIDCKEG.transform.parent.EJIOKCJNFOL(CNGDHEDGPMP != null);
		if (CNGDHEDGPMP != null)
		{
			GCLAMIDCKEG.sprite = CNGDHEDGPMP;
		}
		BFOOKOHMLPL.EJIOKCJNFOL(JMIBAFKJDJF: false);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals5.onClickSupportChipItem(CS_0024_003C_003E8__locals5.index);
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		IJOMEACFEBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconWarn");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		FFMKONOGMHJ.interactable = !JGOFOKFGDKI;
	}

	public HIFPIANIAJK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
