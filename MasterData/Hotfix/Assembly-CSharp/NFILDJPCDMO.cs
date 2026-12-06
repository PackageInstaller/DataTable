using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NFILDJPCDMO
{
	public AMIFOLALMAD JPCDKDEOKMG;

	public uint DLLNHEHNJLO;

	private GlobalTab GDLKJFPIGPK;

	private Action OBCBPFPFOEO;

	private bool GMNCJDFKJGE;

	public bool CDDJKLOJGNF;

	public bool GFIPNKOFFHK;

	private string BKCHOMMAKHJ = "_PVPStoreRedPoint_";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private GFButton PKGGHELKPNM;

	private RectTransform DLKGNKNFGEA;

	private RectTransform NGAHDLCHJLE;

	private GFButton BHMBNPHKLKN;

	private Animator EOBHELMIIEL;

	private RectTransform JOEKJKCILAF;

	private Text LDIMAGLOLCN;

	private RectTransform CJFGBEHPGAK;

	public void GLLIJFLJDIK(bool NMBFAHLNFFF)
	{
		JOEKJKCILAF.KJKHOEOBEPE(NMBFAHLNFFF);
	}

	public unsafe void MAIFJPCNBGP()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nuint)(nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/) < 2)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ != /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < checked(/*Error near IL_000b: Stack underflow*/ + 4))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_000e: Read out of bounds.*/;
	}

	private unsafe void MAIFJPCNBGP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nuint)(nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/) < 2)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ != /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < checked(/*Error near IL_000b: Stack underflow*/ + 4))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_000e: Read out of bounds.*/;
	}

	public GlobalTab BNMGLCDJFAD()
	{
		return GDLKJFPIGPK;
	}

	public NFILDJPCDMO(Transform NMMILDIJDLE, bool OLIIJIHNFLE)
	{
		string oICLNGFHCKK = "UICommonFramework/ComLeftTab1ItemV2.prefab";
		if (OLIIJIHNFLE)
		{
			oICLNGFHCKK = "UICommonFramework/ComLeftTab1ItemV2_W.prefab";
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(oICLNGFHCKK, MOAEJIFDJCF: false), NMMILDIJDLE);
		MHCKECCEIAH.CDGBJPIFIIN(gameObject.gameObject, NMMILDIJDLE.gameObject);
		MNNNOJPJELD(gameObject.transform);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1187u, MAIFJPCNBGP);
	}

	private bool IGEOKNILOCF()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)JPCDKDEOKMG.AKJFLNJEBCF))
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (JPCDKDEOKMG.MNHAHNPNCGH > 0 && num < JPCDKDEOKMG.MNHAHNPNCGH)
		{
			return false;
		}
		if (JPCDKDEOKMG.DPNEGCDHJHI > 0 && num >= JPCDKDEOKMG.DPNEGCDHJHI)
		{
			return false;
		}
		return true;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PKGGHELKPNM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComTab1ItemV2");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		JOEKJKCILAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTipsText");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LIECKMJFODD(bool HGJCJACOFBD)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(HGJCJACOFBD);
	}

	public void PKBKGFGNFBL(string GKLHMFMBJBG, bool JJBLGHEKMCD, Action BIFACKGDONA)
	{
		OBCBPFPFOEO = BIFACKGDONA;
		DCLHIBHKHKB.text = GKLHMFMBJBG;
		KBHKCIHMBBK(JJBLGHEKMCD);
	}

	private void MNNNOJPJELD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OBCBPFPFOEO?.Invoke();
		};
	}

	public void MBDDHOJJAHL()
	{
		CJFGBEHPGAK.KJKHOEOBEPE(GMNCJDFKJGE && !CDDJKLOJGNF);
	}

	[CompilerGenerated]
	private void IMCHGNMNHAM(GameObject PJIBLJBPEAO)
	{
		OBCBPFPFOEO?.Invoke();
	}

	public void LEBKLCHKDGI(string EFAOABPGIJN)
	{
		LDIMAGLOLCN.text = EFAOABPGIJN;
	}

	public void Update()
	{
		if (CDDJKLOJGNF)
		{
			LMLDNPCELOL();
		}
	}

	public void KBHKCIHMBBK(bool JJBLGHEKMCD)
	{
		GMNCJDFKJGE = JJBLGHEKMCD;
		BHMBNPHKLKN.interactable = !JJBLGHEKMCD;
		MBDDHOJJAHL();
	}

	public void PKBKGFGNFBL(AMIFOLALMAD DMLAAAJAFLL, Action BIFACKGDONA)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		OBCBPFPFOEO = BIFACKGDONA;
		DLLNHEHNJLO = DMLAAAJAFLL.IHCHOJFOAAJ;
		DCLHIBHKHKB.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
		LMLDNPCELOL();
		GDLKJFPIGPK = IIOABMACGMK.gameObject.GetComponent<GlobalTab>() ?? IIOABMACGMK.gameObject.AddComponent<GlobalTab>();
		GDLKJFPIGPK.LMHPHFOAOAJ(DMLAAAJAFLL.JBALMEAODIK);
		JOEKJKCILAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		CJFGBEHPGAK.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public bool JMPMDLNJKKJ()
	{
		return IIOABMACGMK.gameObject.activeSelf;
	}

	public NFILDJPCDMO(Transform IIHMKDNGOAA)
	{
		MNNNOJPJELD(IIHMKDNGOAA);
	}

	private void LMLDNPCELOL()
	{
		CDDJKLOJGNF = !IGEOKNILOCF();
		DLKGNKNFGEA.KJKHOEOBEPE(CDDJKLOJGNF);
	}

	public void NPHCKOCNAPD(AMIFOLALMAD DMLAAAJAFLL, Action BIFACKGDONA)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		OBCBPFPFOEO = BIFACKGDONA;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1187u, MAIFJPCNBGP);
		Singleton<MessageSystemEx>.Instance.AddListener(1187u, MAIFJPCNBGP);
		DCLHIBHKHKB.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
		GFIPNKOFFHK = true;
		bool flag = false;
		RepeatedField<uint> repeatedField = DMLAAAJAFLL.GOEBBCOMNFP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			PKPHAFMGFLC dataById = LKPKEOCIFAI.PLHJOBIOIGC.GetDataById(repeatedField[i]);
			if (dataById != null && dataById.AKJFLNJEBCF != 0 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF))
			{
				GFIPNKOFFHK = false;
			}
			if (dataById.AKJFLNJEBCF == 0)
			{
				GFIPNKOFFHK = false;
			}
			if (PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + BKCHOMMAKHJ + dataById.BJHIGAPDGBP) == 1)
			{
				flag = true;
			}
		}
		if (DMLAAAJAFLL.AKJFLNJEBCF != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB((uint)DMLAAAJAFLL.AKJFLNJEBCF))
		{
			GFIPNKOFFHK = true;
		}
		DLKGNKNFGEA.KJKHOEOBEPE(GFIPNKOFFHK);
		if (GFIPNKOFFHK)
		{
			LIECKMJFODD(HGJCJACOFBD: false);
		}
		else
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(3007u);
			bool flag2 = false;
			if (lDLDDKKCPLH != null)
			{
				AMIFOLALMAD dataById2 = LKPKEOCIFAI.DAAJOIMGFPN.GetDataById(JPCDKDEOKMG.IHCHOJFOAAJ);
				flag2 = dataById2 != null && dataById2.OINKMJNEJLD.Contains(lDLDDKKCPLH.NDNLKANMBJF().LCHEENAAGGA) && !lDLDDKKCPLH.NGIAOPAAMNG();
			}
			LIECKMJFODD(flag | flag2);
		}
		if (GFIPNKOFFHK)
		{
			DCLHIBHKHKB.color = new Color(DCLHIBHKHKB.color.r, DCLHIBHKHKB.color.g, DCLHIBHKHKB.color.b, 160f / 255f);
		}
		else
		{
			DCLHIBHKHKB.color = new Color(DCLHIBHKHKB.color.r, DCLHIBHKHKB.color.g, DCLHIBHKHKB.color.b, 1f);
		}
	}
}
