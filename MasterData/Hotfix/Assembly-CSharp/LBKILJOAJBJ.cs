using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal static class LBKILJOAJBJ
{
	public static void LHLNOGLOMJO(Graphic IEELGIJIDAL, int NDMNMGOMDAJ)
	{
		if (!(IEELGIJIDAL == null))
		{
			TextImgColorList component = IEELGIJIDAL.GetComponent<TextImgColorList>();
			if (!(component == null) && component.ImageColor != null && component.ImageColor.Count != 0)
			{
				NDMNMGOMDAJ = Mathf.Clamp(NDMNMGOMDAJ, 0, component.ImageColor.Count - 1);
				component.JPMGGLICMPB(NDMNMGOMDAJ);
			}
		}
	}

	private static void LHLNOGLOMJO(Graphic IEELGIJIDAL, IList<uint> ACJIHIBBGFB, float JOCLPKEJGPM, float HIDMHKCBMGC)
	{
		if (IEELGIJIDAL == null)
		{
			return;
		}
		TextImgColorList component = IEELGIJIDAL.GetComponent<TextImgColorList>();
		if (!(component == null) && component.ImageColor != null && component.ImageColor.Count != 0)
		{
			int num = DHJJAFMLIAN(ACJIHIBBGFB, JOCLPKEJGPM, HIDMHKCBMGC);
			int num2 = (ACJIHIBBGFB?.Count ?? 0) + 1 - component.ImageColor.Count;
			if (num2 > 0)
			{
				num -= num2;
			}
			num = Mathf.Clamp(num, 0, component.ImageColor.Count - 1);
			component.JPMGGLICMPB(num);
		}
	}

	internal static void ACGHAMDANGJ(Graphic IEELGIJIDAL, float JOCLPKEJGPM, float HIDMHKCBMGC)
	{
		LHLNOGLOMJO(IEELGIJIDAL, LKPKEOCIFAI.PBKDJDIEMAG?.BPOGFNDEBOK, JOCLPKEJGPM, HIDMHKCBMGC);
	}

	internal static void JBKADKGOBEP(Graphic KMKLEOPABII, Graphic AJECFPCBFLE, GKOGKIDJBAP DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			LHLNOGLOMJO(KMKLEOPABII, AEHLPIGBDEC(DMLAAAJAFLL.DAMAFFHJCHG), DMLAAAJAFLL.CPBCCELOMJJ, DMLAAAJAFLL.ECFJNJHLJDG);
			AJECFPCBFLE.color = KMKLEOPABII.color;
		}
	}

	private static IList<uint> AEHLPIGBDEC(KPNIDJECOML DDGNMKAKPDI)
	{
		AFBOOGAAHOB pBKDJDIEMAG = LKPKEOCIFAI.PBKDJDIEMAG;
		if (pBKDJDIEMAG == null)
		{
			return null;
		}
		return DDGNMKAKPDI switch
		{
			KPNIDJECOML.Hp => (IList<uint>)pBKDJDIEMAG.HOMIBCJENAB, 
			KPNIDJECOML.SheildCurrent => pBKDJDIEMAG.MKLFPBMPLJK, 
			KPNIDJECOML.UnitHeat => pBKDJDIEMAG.BHDANIOPCFJ, 
			KPNIDJECOML.Energy => pBKDJDIEMAG.OGJAPIJBIPJ, 
			KPNIDJECOML.UnitDur => pBKDJDIEMAG.OCBMCCPGMGL, 
			KPNIDJECOML.UnitSignal => pBKDJDIEMAG.PNECJPNIGCF, 
			_ => null, 
		};
	}

	internal static void BDOLMIDFENA(Graphic IEELGIJIDAL, GKOGKIDJBAP DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			LHLNOGLOMJO(IEELGIJIDAL, AEHLPIGBDEC(DMLAAAJAFLL.DAMAFFHJCHG), DMLAAAJAFLL.CPBCCELOMJJ, DMLAAAJAFLL.ECFJNJHLJDG);
		}
	}

	private static int DHJJAFMLIAN(IList<uint> ACJIHIBBGFB, float JOCLPKEJGPM, float HIDMHKCBMGC)
	{
		if (ACJIHIBBGFB == null || ACJIHIBBGFB.Count == 0)
		{
			return 0;
		}
		float num = ((HIDMHKCBMGC <= 0f) ? 0f : (Mathf.Clamp01(JOCLPKEJGPM / HIDMHKCBMGC) * 1000f));
		for (int i = 0; i < ACJIHIBBGFB.Count; i++)
		{
			if (num > (float)ACJIHIBBGFB.get_Item(i))
			{
				return i;
			}
		}
		return ACJIHIBBGFB.Count;
	}
}
