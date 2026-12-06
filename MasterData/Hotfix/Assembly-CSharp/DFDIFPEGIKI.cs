using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DFDIFPEGIKI
{
	public AMIFOLALMAD JPCDKDEOKMG;

	public uint DLLNHEHNJLO;

	private GlobalTab GDLKJFPIGPK;

	private Action OBCBPFPFOEO;

	private bool GMNCJDFKJGE;

	public bool CDDJKLOJGNF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private GFButton BHMBNPHKLKN;

	private RectTransform DLKGNKNFGEA;

	private RectTransform LPDGCOLEGKN;

	private Text GGJFHDIOIOA;

	private RectTransform NDKDJMEBOGA;

	public void MHEEICBDOEE()
	{
	}

	private void LMLDNPCELOL()
	{
		OKDGDDLGOAH(!IGEOKNILOCF());
		if (IGEOKNILOCF())
		{
			switch (JPCDKDEOKMG.IHCHOJFOAAJ)
			{
			case 1005u:
				UIRedPointWatcher.FNHOIPPPNIL(NDKDJMEBOGA, "FurnitureStoreRoot/Theme");
				break;
			case 1006u:
				UIRedPointWatcher.FNHOIPPPNIL(NDKDJMEBOGA, "FurnitureStoreRoot/Outfit");
				break;
			case 1007u:
				UIRedPointWatcher.FNHOIPPPNIL(NDKDJMEBOGA, "FurnitureStoreRoot/Handmade");
				break;
			case 1009u:
				UIRedPointWatcher.FNHOIPPPNIL(NDKDJMEBOGA, "FurnitureStoreRoot/Customwall");
				break;
			case 1012u:
				UIRedPointWatcher.FNHOIPPPNIL(NDKDJMEBOGA, "FurnitureStoreRoot/ExclusiveFurniture");
				break;
			default:
				UIRedPointWatcher.FNHOIPPPNIL(NDKDJMEBOGA, Singleton<OILGONAIODM>.Instance.GNJPDACANBC.MGOOJFKGHOB(JPCDKDEOKMG.IHCHOJFOAAJ));
				break;
			}
		}
	}

	public void LIECKMJFODD(bool HGJCJACOFBD)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(HGJCJACOFBD);
	}

	public void OKDGDDLGOAH(bool OLNJLCGMCGL)
	{
		CDDJKLOJGNF = OLNJLCGMCGL;
		DLKGNKNFGEA.KJKHOEOBEPE(CDDJKLOJGNF);
	}

	public void KBHKCIHMBBK(bool JJBLGHEKMCD)
	{
		GMNCJDFKJGE = JJBLGHEKMCD;
		BHMBNPHKLKN.interactable = !JJBLGHEKMCD;
	}

	public void LEBKLCHKDGI(string EFAOABPGIJN)
	{
	}

	public void FNHOIPPPNIL(string JOKMLKMJMFD)
	{
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, JOKMLKMJMFD);
	}

	public DFDIFPEGIKI(Transform NMMILDIJDLE)
	{
		string oICLNGFHCKK = "StoreExchange/Btn_StoreLeftTabItem.prefab";
		GameObject gameObject = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(oICLNGFHCKK, MOAEJIFDJCF: false), NMMILDIJDLE);
		MHCKECCEIAH.CDGBJPIFIIN(gameObject.gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OBCBPFPFOEO?.Invoke();
		};
		LPDGCOLEGKN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public GlobalTab BNMGLCDJFAD()
	{
		return GDLKJFPIGPK;
	}

	public void MPJLIKCKPBC(Action FAPMMFAGJFE)
	{
		OBCBPFPFOEO = FAPMMFAGJFE;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		LPDGCOLEGKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WishItemNum");
		GGJFHDIOIOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WishItemNum");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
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

	public void Update()
	{
		if (CDDJKLOJGNF)
		{
			LMLDNPCELOL();
		}
	}

	public void GIKJINDPGJH()
	{
		UIRedPointWatcher.PHPOGLMNDIG(HDNOCBKKKCH);
	}

	public void MNFCIEHCAKO(int INBEPFFJIJG)
	{
		LPDGCOLEGKN.KJKHOEOBEPE(INBEPFFJIJG > 0);
		GGJFHDIOIOA.text = INBEPFFJIJG.ToString();
	}

	public void GLLIJFLJDIK(bool NMBFAHLNFFF)
	{
	}

	public bool JMPMDLNJKKJ()
	{
		return IIOABMACGMK.gameObject.activeSelf;
	}

	[CompilerGenerated]
	private void MDEOPLJMOLO(GameObject PJIBLJBPEAO)
	{
		OBCBPFPFOEO?.Invoke();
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
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, string EFAOABPGIJN)
	{
		DLLNHEHNJLO = IHCHOJFOAAJ;
		DCLHIBHKHKB.text = EFAOABPGIJN;
	}
}
