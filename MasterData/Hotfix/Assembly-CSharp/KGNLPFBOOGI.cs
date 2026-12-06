using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGNLPFBOOGI
{
	[CompilerGenerated]
	private sealed class JOGACOGOMCL
	{
		public Action<CLHFHGJABNF> callback;

		public CLHFHGJABNF data;

		public JOGACOGOMCL()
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

		internal void IONALCKIEOG(GameObject x)
		{
			callback?.Invoke(data);
		}
	}

	private EOICOPLMKAL BHADJBBLBDL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private RectTransform DLKGNKNFGEA;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private Image JLAOPHIJGLJ;

	private GFButton EIIGOGEMOOD;

	private Animator HADIONIHGDO;

	private RectTransform JHDCMNKNMNF;

	private RectTransform DFOHAOMJPJG;

	private RectTransform HMOBGFEKGDA;

	private RectTransform MEPDEHFKNLD;

	private Text AMFPGGLMNAH;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		EIIGOGEMOOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ArchivesCenterChrItemV2");
		HADIONIHGDO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ArchivesCenterChrItemV2");
		JHDCMNKNMNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_State");
		DFOHAOMJPJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Progress");
		HMOBGFEKGDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Assessing");
		MEPDEHFKNLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Assessed");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
	}

	public KGNLPFBOOGI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(CLHFHGJABNF DMLAAAJAFLL, int JFDBEBMJNEE, Action<CLHFHGJABNF> JJKNCOLEFOO)
	{
		JOGACOGOMCL CS_0024_003C_003E8__locals10 = new JOGACOGOMCL();
		CS_0024_003C_003E8__locals10.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals10.data = DMLAAAJAFLL;
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.LLABCDOFIJG("Avatar", CS_0024_003C_003E8__locals10.data.EIKDDGKKAMG);
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals10.data.LOFOELMBDBM.EFBNCCHMFCE;
		if (CS_0024_003C_003E8__locals10.data.NMELFILMEOH.Count > 0)
		{
			HDNOCBKKKCH.gameObject.SetActive(value: false);
			if (CS_0024_003C_003E8__locals10.data.PAPJDGEPNMB == GLICENCLDEM.Gun)
			{
				if (Singleton<DMDCDBLCFBL>.Instance.MPALJGCPIFK(CS_0024_003C_003E8__locals10.data.NMELFILMEOH[0]))
				{
					HADIONIHGDO.SetBool("Bool", value: true);
				}
				else
				{
					HADIONIHGDO.SetBool("Bool", value: false);
				}
				GCLAMIDCKEG.gameObject.SetActive(value: false);
			}
			else if (CS_0024_003C_003E8__locals10.data.PAPJDGEPNMB == GLICENCLDEM.Npc)
			{
				HADIONIHGDO.SetBool("Bool", value: false);
				GCLAMIDCKEG.sprite = APCFNMEIDEM.EHPGOAAHIPF("Icon_Professional_NPC");
				GCLAMIDCKEG.gameObject.SetActive(value: true);
			}
			else
			{
				HADIONIHGDO.SetBool("Bool", value: false);
				GCLAMIDCKEG.gameObject.SetActive(value: false);
			}
		}
		else
		{
			HDNOCBKKKCH.gameObject.SetActive(value: false);
			HADIONIHGDO.SetBool("Bool", value: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(EIIGOGEMOOD.gameObject).onClick = (GameObject x) =>
		{
			CS_0024_003C_003E8__locals10.callback?.Invoke(CS_0024_003C_003E8__locals10.data);
		};
	}

	public void MHEEICBDOEE()
	{
	}
}
