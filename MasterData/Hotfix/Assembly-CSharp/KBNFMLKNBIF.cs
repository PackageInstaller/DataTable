using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KBNFMLKNBIF
{
	[CompilerGenerated]
	private sealed class IBALGBBFNDG
	{
		public Action onOpenClick;

		public Action onCloseClick;

		internal void LEIBEBIGNNO()
		{
			onOpenClick?.Invoke();
		}

		internal void GBBDBMGJBOD()
		{
			onCloseClick?.Invoke();
		}

		public IBALGBBFNDG()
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

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CJJGDDPMCII;

	private Button GDAFPBPJKPG;

	private Text AEAEMNGPIFA;

	private ScrollListChild BAELEOIGFOD;

	private Animator IIELBLPBLKC;

	public void GCLNGLNOLIK(Dictionary<uint, uint> HCOFFINLOJP)
	{
		if (HCOFFINLOJP == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in HCOFFINLOJP)
		{
			Transform transform = BAELEOIGFOD.JBJILGPFMHJ();
			if (transform == null)
			{
				break;
			}
			new FMDAKPMNNBH(transform).MBKJMCHIMMD(item.Key, item.Value);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public KBNFMLKNBIF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void OPNOACNKPJL(Action LBAIOLLNDDK)
	{
		IIELBLPBLKC.SetTrigger(JFDGPGHLCKL);
		AnimatorWatcher.KDDFGHGBFJK(IIELBLPBLKC, LBAIOLLNDDK);
	}

	public void MLKOIEBPNHC(int HDONKAAPFGN)
	{
		AEAEMNGPIFA.text = NJLJGIPKOMP.GALPPFGJDPA(HDONKAAPFGN);
	}

	public void MHEEICBDOEE()
	{
		CJJGDDPMCII?.onClick.RemoveAllListeners();
		GDAFPBPJKPG?.onClick.RemoveAllListeners();
		BAELEOIGFOD?.PNIJEOPHBEE();
	}

	public void LCADGEOKAPL(Action EBDBOJKCGEE, Action JKOEAIJHCAN)
	{
		IBALGBBFNDG CS_0024_003C_003E8__locals4 = new IBALGBBFNDG();
		CS_0024_003C_003E8__locals4.onOpenClick = EBDBOJKCGEE;
		CS_0024_003C_003E8__locals4.onCloseClick = JKOEAIJHCAN;
		CJJGDDPMCII.onClick.RemoveAllListeners();
		CJJGDDPMCII.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals4.onOpenClick?.Invoke();
		});
		GDAFPBPJKPG.onClick.RemoveAllListeners();
		GDAFPBPJKPG.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals4.onCloseClick?.Invoke();
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CJJGDDPMCII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Open");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		BAELEOIGFOD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Content");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}
}
