using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FGLLCBHJPGM
{
	[CompilerGenerated]
	private sealed class OIGEJLCHAKC
	{
		public Action onClick;

		public OIGEJLCHAKC()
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
			onClick?.Invoke();
		}
	}

	[CompilerGenerated]
	private int EEHILFMHHOH__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform BLDJJFDKDJN;

	private Text DCLHIBHKHKB;

	private GFButton IBLKJPFNKJE;

	private Animator EGNPOJKKLOB;

	public int BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		BLDJJFDKDJN.KJKHOEOBEPE(AEGBDPPNNHC);
	}

	public void PKBKGFGNFBL(int IHCHOJFOAAJ, string LOFOELMBDBM, Action FAPMMFAGJFE = null)
	{
		OIGEJLCHAKC CS_0024_003C_003E8__locals2 = new OIGEJLCHAKC();
		CS_0024_003C_003E8__locals2.onClick = FAPMMFAGJFE;
		BJHIGAPDGBP = IHCHOJFOAAJ;
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = LOFOELMBDBM ?? string.Empty;
		}
		if (IBLKJPFNKJE != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = (GameObject o) =>
			{
				CS_0024_003C_003E8__locals2.onClick?.Invoke();
			};
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IBLKJPFNKJE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Select");
		EGNPOJKKLOB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESSettingDropDownItem");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public FGLLCBHJPGM(Transform NMMILDIJDLE)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("ES/Setting/Btn_ESSettingDropDownItem.prefab", MOAEJIFDJCF: false), NMMILDIJDLE, worldPositionStays: false);
		CABFAEFNFJI(gameObject.transform);
	}

	public void HNANKLNENBI(bool FJMLGHGOJAE)
	{
		if (EGNPOJKKLOB != null)
		{
			EGNPOJKKLOB.SetBool("Bool", FJMLGHGOJAE);
		}
	}
}
