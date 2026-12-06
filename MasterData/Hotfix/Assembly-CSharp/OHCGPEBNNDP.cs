using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHCGPEBNNDP
{
	[CompilerGenerated]
	private sealed class BBOOFGLPNIA
	{
		public OHCGPEBNNDP _003C_003E4__this;

		public int complete;

		internal void GNCOFNMIFOB(object o)
		{
			_003C_003E4__this.IIELBLPBLKC.SetBool(IBNGOMEDHEE, complete != 0);
		}

		public BBOOFGLPNIA()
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

	private uint IHGDNGKAEBP;

	private static readonly int IBNGOMEDHEE = Animator.StringToHash("Complete");

	private ELFHGMIKNKC GDNEOGBMPII;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Animator IIELBLPBLKC;

	public OHCGPEBNNDP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		IHGDNGKAEBP = IHCHOJFOAAJ;
		PPLLHILLAJP();
		OJEBPCEDGBL();
	}

	private void PPLLHILLAJP()
	{
		BBOOFGLPNIA CS_0024_003C_003E8__locals4 = new BBOOFGLPNIA();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		HGAJIHAHOFM dataById = LKPKEOCIFAI.FBEMAIHBOBL.GetDataById(IHGDNGKAEBP);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC);
		CS_0024_003C_003E8__locals4.complete = Singleton<OAFHAKMMDCN>.Instance.NJCNKICMBLO(IHGDNGKAEBP);
		GDNEOGBMPII = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.IIELBLPBLKC.SetBool(IBNGOMEDHEE, CS_0024_003C_003E8__locals4.complete != 0);
		});
		uint val = Singleton<OAFHAKMMDCN>.Instance.CFGCPCKAMNN(IHGDNGKAEBP);
		val = Math.Min(val, dataById.HBKAGACFDJP);
		ALECGJNLLNK.text = $"{val}/{dataById.HBKAGACFDJP}";
	}

	public void DDENIJADGMB()
	{
		PPLLHILLAJP();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void DIAOCBNCOLB(GameObject PJIBLJBPEAO)
	{
		if (Singleton<OAFHAKMMDCN>.Instance.NJCNKICMBLO(IHGDNGKAEBP) == 0)
		{
			HGAJIHAHOFM dataById = LKPKEOCIFAI.FBEMAIHBOBL.GetDataById(IHGDNGKAEBP);
			if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.HDJGHIGNODI))
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(dataById.HDJGHIGNODI));
			}
		}
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = DIAOCBNCOLB;
	}

	public void MHEEICBDOEE()
	{
		GDNEOGBMPII?.OFCHJEBIIKP();
		GDNEOGBMPII = null;
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}
}
