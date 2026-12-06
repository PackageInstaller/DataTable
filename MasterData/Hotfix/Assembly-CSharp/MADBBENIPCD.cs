using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MADBBENIPCD
{
	[CompilerGenerated]
	private sealed class OFNPGNKDNLA
	{
		public uint curLevel;

		public uint level;

		public MADBBENIPCD _003C_003E4__this;

		public OFNPGNKDNLA()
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

		internal void BLGFMGPPNOL(object o)
		{
			if (curLevel > level)
			{
				_003C_003E4__this.IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 2);
			}
			else if (curLevel == level)
			{
				_003C_003E4__this.IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 1);
			}
			else
			{
				_003C_003E4__this.IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
			}
		}
	}

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text LDIMAGLOLCN;

	private RectTransform HKBGGDMJFKF;

	private ScrollListChild LHNMKBPDLMK;

	private Animator IIELBLPBLKC;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void ABAGOKIGIEJ(uint JJDBINEHHEK, uint JNBGDIEACLI)
	{
		OFNPGNKDNLA CS_0024_003C_003E8__locals12 = new OFNPGNKDNLA();
		CS_0024_003C_003E8__locals12.curLevel = JNBGDIEACLI;
		CS_0024_003C_003E8__locals12.level = JJDBINEHHEK;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(55) + CS_0024_003C_003E8__locals12.level;
		LHNMKBPDLMK.PNIJEOPHBEE();
		KIKJDCOFFCL dataById = LKPKEOCIFAI.LKIOOPGAHFC.GetDataById(CS_0024_003C_003E8__locals12.level);
		LHNMKBPDLMK.PNIJEOPHBEE();
		Image hJANMMINPGN = LHNMKBPDLMK.JBJILGPFMHJ().GetComponent<LuaBindingNew>().GMBACJEEACH<Image>("mImg_Item");
		GKKOCPAFCKM.GJMKAIIMBJG(dataById.HJIEKEMOAPE, dataById.AGIAEBKPEIM.First(), LDIMAGLOLCN, hJANMMINPGN);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object o) =>
		{
			if (CS_0024_003C_003E8__locals12.curLevel > CS_0024_003C_003E8__locals12.level)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 2);
			}
			else if (CS_0024_003C_003E8__locals12.curLevel == CS_0024_003C_003E8__locals12.level)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 1);
			}
			else
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.IIELBLPBLKC.SetInteger(GGKJCGLJEKO, 0);
			}
		});
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		HKBGGDMJFKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNow");
		LHNMKBPDLMK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpIcon");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public MADBBENIPCD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
