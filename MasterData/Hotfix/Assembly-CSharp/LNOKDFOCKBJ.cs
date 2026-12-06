using System.Collections.Generic;
using UnityEngine;
using XLua.LuaUiBind;

public class LNOKDFOCKBJ
{
	private Dictionary<MJBABAJDFAN, Transform> NHFKBIBFKLM;

	private MJBABAJDFAN CAAECOLCMNF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform NGKFANAMAKG;

	private RectTransform EPJKIDJGOND;

	private RectTransform HOOEFPOOLLP;

	private RectTransform AKDJAKOLOCK;

	private RectTransform ILLKLAGEHCL;

	private RectTransform EAIDFPNFMLP;

	private RectTransform OHLCHCGPLKH;

	private RectTransform IMLJEMDDOCI;

	private RectTransform BJFJNMBJFOG;

	private RectTransform AIMDKNMEDKI;

	private RectTransform NMIHOILFFEM;

	private RectTransform DBMOOMDKFEL;

	public void MHEEICBDOEE()
	{
	}

	public LNOKDFOCKBJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		NHFKBIBFKLM = new Dictionary<MJBABAJDFAN, Transform>
		{
			{
				MJBABAJDFAN.Sunny,
				OHLCHCGPLKH
			},
			{
				MJBABAJDFAN.Cloudy,
				EPJKIDJGOND
			},
			{
				MJBABAJDFAN.Cool,
				AIMDKNMEDKI
			},
			{
				MJBABAJDFAN.Rainy,
				NMIHOILFFEM
			},
			{
				MJBABAJDFAN.Smoggy,
				IMLJEMDDOCI
			},
			{
				MJBABAJDFAN.Snowy,
				BJFJNMBJFOG
			},
			{
				MJBABAJDFAN.FloatingDusty,
				HOOEFPOOLLP
			},
			{
				MJBABAJDFAN.Windy,
				NGKFANAMAKG
			},
			{
				MJBABAJDFAN.ThunderStorm,
				EAIDFPNFMLP
			},
			{
				MJBABAJDFAN.ColdWave,
				ILLKLAGEHCL
			},
			{
				MJBABAJDFAN.HighTemperatures,
				AKDJAKOLOCK
			},
			{
				MJBABAJDFAN.Hail,
				DBMOOMDKFEL
			}
		};
		foreach (KeyValuePair<MJBABAJDFAN, Transform> item in NHFKBIBFKLM)
		{
			item.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		CAAECOLCMNF = MJBABAJDFAN.None;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NGKFANAMAKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Wind");
		EPJKIDJGOND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cloud");
		HOOEFPOOLLP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FloatingDust");
		AKDJAKOLOCK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HighTemperature");
		ILLKLAGEHCL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ColdWave");
		EAIDFPNFMLP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Thunderstorm");
		OHLCHCGPLKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sunny");
		IMLJEMDDOCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Haze");
		BJFJNMBJFOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Snow");
		AIMDKNMEDKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cool");
		NMIHOILFFEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rain");
		DBMOOMDKFEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hail");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PGMOHELLOMG(MJBABAJDFAN PBOAPBOOKLK)
	{
		if (PBOAPBOOKLK != CAAECOLCMNF)
		{
			Transform value = null;
			if (NHFKBIBFKLM.TryGetValue(CAAECOLCMNF, out value))
			{
				value.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			CAAECOLCMNF = PBOAPBOOKLK;
			if (NHFKBIBFKLM.TryGetValue(CAAECOLCMNF, out value))
			{
				value.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}
}
