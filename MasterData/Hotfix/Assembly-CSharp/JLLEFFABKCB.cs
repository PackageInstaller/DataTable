using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JLLEFFABKCB
{
	private uint MMPBBFEFAJN;

	public bool JGOFOKFGDKI;

	public Action<uint> ODECMFPJLIJ;

	private Func<bool> PCEGJIBDJFM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private GFButton BHMBNPHKLKN;

	public uint GAGKJCMBJHJ => MMPBBFEFAJN;

	public void MHEEICBDOEE()
	{
	}

	public void MLOGMAKDOEA(bool BBIDFCCAKMM)
	{
		if (BBIDFCCAKMM != JGOFOKFGDKI)
		{
			JGOFOKFGDKI = BBIDFCCAKMM;
			BHMBNPHKLKN.interactable = !JGOFOKFGDKI;
		}
	}

	public bool FFCPKNEIDJI()
	{
		return PCEGJIBDJFM?.Invoke() ?? true;
	}

	public void GPCELFAFJFO(Func<bool> GLOMABFJPLO)
	{
		PCEGJIBDJFM = GLOMABFJPLO;
	}

	private void LFOBCGNGCPB(GameObject BPNAMLNEDMJ)
	{
		ODECMFPJLIJ?.Invoke(MMPBBFEFAJN);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
	}

	public void NKKEJDKGIKJ(Action<uint> NNOFPCIGFBM)
	{
		ODECMFPJLIJ = NNOFPCIGFBM;
	}

	public void FFLDFHMCCHN(uint CHKEMPKIOCP)
	{
		MMPBBFEFAJN = CHKEMPKIOCP;
		MIFEONEIAMC dataById = LKPKEOCIFAI.MJEILJEALGN.GetDataById(CHKEMPKIOCP);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = dataById.GOPLCJDKLKP.EFBNCCHMFCE;
			string text = Singleton<MKEEOCNKMMM>.Instance.CFMEDJDNAPM(CHKEMPKIOCP);
			if (string.IsNullOrEmpty(text))
			{
				UIRedPointWatcher.PHPOGLMNDIG(HDNOCBKKKCH);
				HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, text);
			}
		}
	}

	public JLLEFFABKCB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = LFOBCGNGCPB;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
