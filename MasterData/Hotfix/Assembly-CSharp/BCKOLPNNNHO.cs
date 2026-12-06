using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BCKOLPNNNHO
{
	private Transform HEJHNPCEBIN;

	private LuaBindingNew PALECNAMDPD;

	private GFButton NADOIAKHBDI;

	private Text OJEAMNBLNJG;

	private uint DAMDDNBNJMP;

	private Action OFIKNMJGGJL;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	[CompilerGenerated]
	private void GANEDFLGDCF()
	{
		JHLCHFDPPJE();
	}

	public void MHEEICBDOEE(bool HBBIHLOGEDB)
	{
		if (HBBIHLOGEDB && (bool)HEJHNPCEBIN)
		{
			UnityEngine.Object.Destroy(HEJHNPCEBIN.gameObject);
		}
		HEJHNPCEBIN = null;
		PALECNAMDPD = null;
		if ((bool)NADOIAKHBDI)
		{
			NADOIAKHBDI.onClick.RemoveAllListeners();
			NADOIAKHBDI = null;
		}
		OJEAMNBLNJG = null;
		DAMDDNBNJMP = 0u;
	}

	public void JHLCHFDPPJE()
	{
		if (OFIKNMJGGJL != null)
		{
			OFIKNMJGGJL();
		}
	}

	public void LPGHBBNLIFA(uint GLMHFKJLMDP)
	{
		DAMDDNBNJMP = GLMHFKJLMDP;
	}

	public void KFEHMMKEJLO(Action KGJIMDGBCLA)
	{
		OFIKNMJGGJL = KGJIMDGBCLA;
	}

	public BCKOLPNNNHO(Transform OJEBGDAMEPG)
	{
		HEJHNPCEBIN = OJEBGDAMEPG;
		PALECNAMDPD = HEJHNPCEBIN.gameObject.GetComponent<LuaBindingNew>();
		NADOIAKHBDI = PALECNAMDPD.GMBACJEEACH<GFButton>("mBtn_Root");
		if ((bool)NADOIAKHBDI)
		{
			NADOIAKHBDI.onClick.AddListener(() =>
			{
				JHLCHFDPPJE();
			});
		}
	}

	public void OOBMAFNFHCM()
	{
		DGKGGJCCNMH dGKGGJCCNMH = Singleton<IPOOJMGOLIE>.Instance.KGNNIJPIBCB(DAMDDNBNJMP);
		OJEAMNBLNJG = PALECNAMDPD.GMBACJEEACH<Text>("mText_Num");
		if (dGKGGJCCNMH == null)
		{
			OJEAMNBLNJG.text = "-";
		}
		else
		{
			OJEAMNBLNJG.text = dGKGGJCCNMH.IHCHOJFOAAJ.ToString();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}
}
