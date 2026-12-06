using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HNDCIJOKNLO
{
	[CompilerGenerated]
	private sealed class NEICGACLNJK
	{
		public Action callback;

		internal void NKJLJJLOBEP(GameObject o)
		{
			callback?.Invoke();
		}

		public NEICGACLNJK()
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

	private GameObject BAOHHJPDPNJ;

	private Animator CKEKLHMHBFF;

	private GameObject EDMNHOBBIAD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform OAJGGADPEJC;

	private Text PDBODOOLDOD;

	private RectTransform HDNOCBKKKCH;

	private GFButton FFMKONOGMHJ;

	public void JDPJBDMMFIK(string KBANAIMPALF)
	{
		if (BAOHHJPDPNJ != null)
		{
			UnityEngine.Object.DestroyImmediate(BAOHHJPDPNJ);
			BAOHHJPDPNJ = null;
		}
		string oICLNGFHCKK = $"CommandCenter/ChrBlessing/{KBANAIMPALF}.prefab";
		if (EDMNHOBBIAD != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(EDMNHOBBIAD);
		}
		EDMNHOBBIAD = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(oICLNGFHCKK, MOAEJIFDJCF: false);
		BAOHHJPDPNJ = UnityEngine.Object.Instantiate(EDMNHOBBIAD, OAJGGADPEJC);
	}

	public void LIECKMJFODD(bool JMIBAFKJDJF)
	{
		HDNOCBKKKCH.gameObject.KLCJCELOAKB(JMIBAFKJDJF);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OAJGGADPEJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBg");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	public void DHDDIAKBKOB(int BLBAOLKJKLI)
	{
		if (CKEKLHMHBFF == null)
		{
			CKEKLHMHBFF = FFMKONOGMHJ.GetComponent<Animator>();
		}
		if (CKEKLHMHBFF != null)
		{
			if (BLBAOLKJKLI == 1)
			{
				CKEKLHMHBFF.Play("FadeOut");
			}
			else
			{
				CKEKLHMHBFF.Play("FadeIn");
			}
		}
	}

	public void GOFECCKNCBK(Action JJKNCOLEFOO)
	{
		NEICGACLNJK CS_0024_003C_003E8__locals2 = new NEICGACLNJK();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		if (EDMNHOBBIAD != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(EDMNHOBBIAD);
		}
		if (BAOHHJPDPNJ != null)
		{
			UnityEngine.Object.DestroyImmediate(BAOHHJPDPNJ);
			BAOHHJPDPNJ = null;
		}
		UnityEngine.Object.DestroyImmediate(IIOABMACGMK.gameObject);
	}

	private void AKACJLIEGKK(string LOFOELMBDBM, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL)
	{
		GameObject bAOHHJPDPNJ = (GameObject)BPNAMLNEDMJ;
		BAOHHJPDPNJ = bAOHHJPDPNJ;
	}

	public void OGGCIBGBFGL(string OHDCDGHMLOG)
	{
		PDBODOOLDOD.text = OHDCDGHMLOG;
	}

	public HNDCIJOKNLO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
