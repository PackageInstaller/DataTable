using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBBAOMDHLJA
{
	[CompilerGenerated]
	private sealed class NFIBGAHFONK
	{
		public LBBAOMDHLJA _003C_003E4__this;

		public Transform root;

		public GameObject scrollRectObj;

		internal void BKCCEEPOPLL(GameObject go)
		{
			_003C_003E4__this.CLBLKEGJNCF?.Invoke(_003C_003E4__this);
			_003C_003E4__this.PGOAKMKOPFD(!_003C_003E4__this.NGHJDJCNPPC.gameObject.activeSelf);
			Singleton<NNHAJKKJGGJ>.Instance.MAOKHGLOKKB(root.gameObject, scrollRectObj);
		}

		public NFIBGAHFONK()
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

	private DOJMNCEFIOO KDPONNACHCP;

	private Action<LBBAOMDHLJA> CLBLKEGJNCF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EPCMBLPKIEN;

	private Text ALECGJNLLNK;

	private GFButton DCKKOFFKOJA;

	private Animator LIHKDGNOENB;

	private ScrollListChild FAALMOIFKAC;

	private Image GCLAMIDCKEG;

	private RectTransform NGHJDJCNPPC;

	private Text NIHMLGPMDIC;

	private RectTransform OEJJFBBMOGN;

	private RectTransform LBJAMBJGDIO;

	private RectTransform HAFMJHEIHJK;

	private Text BOJBMFKGDHI;

	private Text GLLBONAPAIB;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCKKOFFKOJA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AttributeNum");
		LIHKDGNOENB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_AttributeNum");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NGHJDJCNPPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BaseFrom");
		NIHMLGPMDIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BaseTitle");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		HAFMJHEIHJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextLv");
		BOJBMFKGDHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvBefore");
		GLLBONAPAIB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvAfter");
	}

	public void EDLBKDIJAIJ(DOJMNCEFIOO PBNFDMCPKGO, int IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH == 0)
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		KDPONNACHCP = PBNFDMCPKGO;
		EPCMBLPKIEN.text = KDPONNACHCP.JNBNDPLPCHO.EFBNCCHMFCE;
		HAFMJHEIHJK.KJKHOEOBEPE(JLDANEKNAAH: false);
		ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: true);
		string text = ((KDPONNACHCP.PEHPKKFOKGN != 2) ? ("+" + IMBDBDFDNLH.ToString("F2")) : ("+" + MHCKECCEIAH.BJCPODKDEGO(IMBDBDFDNLH, 2)));
		ALECGJNLLNK.text = text;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.LJKFCBPIPDA(KDPONNACHCP.HJANMMINPGN);
		NIHMLGPMDIC.text = KDPONNACHCP.HGJEHAGCKCE.EFBNCCHMFCE;
	}

	public void BENMEDLNAMJ(Action<LBBAOMDHLJA> EKKHGACDHMG)
	{
		CLBLKEGJNCF = EKKHGACDHMG;
	}

	public LBBAOMDHLJA(Transform IIHMKDNGOAA, GameObject NBEMBLLBGBD)
	{
		NFIBGAHFONK CS_0024_003C_003E8__locals10 = new NFIBGAHFONK();
		CS_0024_003C_003E8__locals10.root = IIHMKDNGOAA;
		CS_0024_003C_003E8__locals10.scrollRectObj = NBEMBLLBGBD;
		base._002Ector();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CABFAEFNFJI(CS_0024_003C_003E8__locals10.root);
		ButtonEventTriggerListener.GMBACJEEACH(DCKKOFFKOJA.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.CLBLKEGJNCF?.Invoke(CS_0024_003C_003E8__locals10._003C_003E4__this);
			CS_0024_003C_003E8__locals10._003C_003E4__this.PGOAKMKOPFD(!CS_0024_003C_003E8__locals10._003C_003E4__this.NGHJDJCNPPC.gameObject.activeSelf);
			Singleton<NNHAJKKJGGJ>.Instance.MAOKHGLOKKB(CS_0024_003C_003E8__locals10.root.gameObject, CS_0024_003C_003E8__locals10.scrollRectObj);
		};
	}

	public void KMAJBCADAHD(Sprite IFECOKPIPNB, string LOFOELMBDBM, string HPIJOGCMPPH, string KONABJEOPHJ, string JNKJGPLPKNN, bool JMIBAFKJDJF)
	{
		if (!JMIBAFKJDJF)
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		HAFMJHEIHJK.KJKHOEOBEPE(JLDANEKNAAH: true);
		ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: false);
		GCLAMIDCKEG.sprite = IFECOKPIPNB;
		EPCMBLPKIEN.text = LOFOELMBDBM;
		BOJBMFKGDHI.text = HPIJOGCMPPH;
		GLLBONAPAIB.text = KONABJEOPHJ;
		NIHMLGPMDIC.text = JNKJGPLPKNN;
	}

	private void PGOAKMKOPFD(bool HAGLNLAFGNA)
	{
		OEJJFBBMOGN.KJKHOEOBEPE(HAGLNLAFGNA);
		NGHJDJCNPPC.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(Sprite IFECOKPIPNB, string LOFOELMBDBM, string IMBDBDFDNLH, string JNKJGPLPKNN)
	{
		HAFMJHEIHJK.KJKHOEOBEPE(JLDANEKNAAH: false);
		ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: true);
		GCLAMIDCKEG.sprite = IFECOKPIPNB;
		EPCMBLPKIEN.text = LOFOELMBDBM;
		ALECGJNLLNK.text = IMBDBDFDNLH;
		NIHMLGPMDIC.text = JNKJGPLPKNN;
	}

	public void MHEEICBDOEE()
	{
	}

	public void GPMBLAPNMHN(DOJMNCEFIOO PBNFDMCPKGO, int HPIJOGCMPPH, int KONABJEOPHJ)
	{
		if (HPIJOGCMPPH == KONABJEOPHJ)
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		KDPONNACHCP = PBNFDMCPKGO;
		EPCMBLPKIEN.text = KDPONNACHCP.JNBNDPLPCHO.EFBNCCHMFCE;
		HAFMJHEIHJK.KJKHOEOBEPE(JLDANEKNAAH: true);
		ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: false);
		string text;
		string text2;
		if (KDPONNACHCP.PEHPKKFOKGN == 2)
		{
			text = "+" + MHCKECCEIAH.BJCPODKDEGO(HPIJOGCMPPH, 2);
			text2 = "+" + MHCKECCEIAH.BJCPODKDEGO(KONABJEOPHJ, 2);
		}
		else
		{
			text = "+" + HPIJOGCMPPH.ToString("F2");
			text2 = "+" + KONABJEOPHJ.ToString("F2");
		}
		BOJBMFKGDHI.text = text;
		GLLBONAPAIB.text = text2;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.LJKFCBPIPDA(KDPONNACHCP.HJANMMINPGN);
		NIHMLGPMDIC.text = KDPONNACHCP.HGJEHAGCKCE.EFBNCCHMFCE;
	}

	public void FALCDMCOLAO()
	{
		PGOAKMKOPFD(HAGLNLAFGNA: false);
	}
}
