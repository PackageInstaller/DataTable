using System;
using System.Collections.Generic;
using GF.DarKov.EnvironmentAudio;
using UnityEngine;

public sealed class LAKLLKAEEEN
{
	public sealed class FIOEMDJBPPH
	{
		public readonly string BJHIGAPDGBP;

		public readonly int KGFHPBMADND;

		public readonly int GMMDDKGEFAI;

		public readonly List<KFPDGIIIOED> OMMAAMDGOFC;

		internal FIOEMDJBPPH(string IHCHOJFOAAJ, int CFOJAGIBLJB, int OFEAMDIDEMG, List<KFPDGIIIOED> IKMMIINHKJK)
		{
			BJHIGAPDGBP = IHCHOJFOAAJ;
			KGFHPBMADND = CFOJAGIBLJB;
			GMMDDKGEFAI = OFEAMDIDEMG;
			OMMAAMDGOFC = IKMMIINHKJK;
		}

		public bool IFJABGMAMOB(Vector3 OPADFCOKLIM, float MFFPMCGLOIO)
		{
			for (int i = 0; i < OMMAAMDGOFC.Count; i++)
			{
				if (OMMAAMDGOFC.get_Item(i).IFJABGMAMOB(OPADFCOKLIM, MFFPMCGLOIO))
				{
					return true;
				}
			}
			return false;
		}
	}

	public sealed class APJLMLDOBKA
	{
		public readonly string BJHIGAPDGBP;

		public readonly int KGFHPBMADND;

		public readonly int GMMDDKGEFAI;

		public readonly IReadOnlyList<string> BJCEPHEDLFN;

		public readonly IReadOnlyList<HBKKODEOLBO> CFNLFOMFNPL;

		public readonly List<KFPDGIIIOED> OMMAAMDGOFC;

		public readonly List<NHDFLCFNPKD> GMDOPEGBJJH;

		internal APJLMLDOBKA(string IHCHOJFOAAJ, int CFOJAGIBLJB, int OFEAMDIDEMG, List<string> EJPEHJHKAGC, List<HBKKODEOLBO> IBGJLEDICFP, List<KFPDGIIIOED> IKMMIINHKJK, List<NHDFLCFNPKD> FBCPHHMKOBD)
		{
			BJHIGAPDGBP = IHCHOJFOAAJ;
			KGFHPBMADND = CFOJAGIBLJB;
			GMMDDKGEFAI = OFEAMDIDEMG;
			BJCEPHEDLFN = EJPEHJHKAGC;
			CFNLFOMFNPL = IBGJLEDICFP;
			OMMAAMDGOFC = IKMMIINHKJK;
			GMDOPEGBJJH = FBCPHHMKOBD;
		}

		public bool IFJABGMAMOB(Vector3 OPADFCOKLIM, float MFFPMCGLOIO)
		{
			for (int i = 0; i < OMMAAMDGOFC.Count; i++)
			{
				if (OMMAAMDGOFC.get_Item(i).IFJABGMAMOB(OPADFCOKLIM, MFFPMCGLOIO))
				{
					return true;
				}
			}
			return false;
		}
	}

	public sealed class HBKKODEOLBO
	{
		public readonly string EAFDBBKJPPI;

		public readonly string JOGMLGOADNO;

		internal HBKKODEOLBO(string BMOFCGCFEBO, string BEFHOJLAKLN)
		{
			EAFDBBKJPPI = BMOFCGCFEBO;
			JOGMLGOADNO = BEFHOJLAKLN;
		}
	}

	public sealed class OAKJIBNKJCA
	{
		public readonly string BJHIGAPDGBP;

		public readonly int KGFHPBMADND;

		public readonly float NBNFBGAJJNN;

		public readonly float HDJBNEEPBMK;

		public readonly List<EGEFGOANFGP> IJKEAFKNBND;

		internal OAKJIBNKJCA(string IHCHOJFOAAJ, int CFOJAGIBLJB, float JAJKHNBHOPI, float ICFMOAFKMDE, List<EGEFGOANFGP> MGGAMAAKFEI)
		{
			BJHIGAPDGBP = IHCHOJFOAAJ;
			KGFHPBMADND = CFOJAGIBLJB;
			NBNFBGAJJNN = JAJKHNBHOPI * JAJKHNBHOPI;
			HDJBNEEPBMK = ICFMOAFKMDE * ICFMOAFKMDE;
			IJKEAFKNBND = MGGAMAAKFEI;
		}
	}

	public sealed class EGEFGOANFGP
	{
		public readonly string BJHIGAPDGBP;

		public readonly Vector3 BMPKMJAHGJB;

		internal EGEFGOANFGP(string IHCHOJFOAAJ, Vector3 OPADFCOKLIM)
		{
			BJHIGAPDGBP = IHCHOJFOAAJ;
			BMPKMJAHGJB = OPADFCOKLIM;
		}
	}

	public sealed class KFPDGIIIOED
	{
		public readonly string BJHIGAPDGBP;

		public readonly Vector3 LLNFIDOBHCG;

		public readonly Vector3 OCIPEFDNGOB;

		public readonly Quaternion MBBACMGANGM;

		private readonly Quaternion JADFKIIIKJA;

		internal KFPDGIIIOED(string IHCHOJFOAAJ, Vector3 OEKBDIEELED, Vector3 MICLJJNHJEA, Quaternion LLKOLAIIBDB)
		{
			BJHIGAPDGBP = IHCHOJFOAAJ;
			LLNFIDOBHCG = OEKBDIEELED;
			OCIPEFDNGOB = MICLJJNHJEA;
			MBBACMGANGM = LLKOLAIIBDB;
			JADFKIIIKJA = Quaternion.Inverse(LLKOLAIIBDB);
		}

		public bool IFJABGMAMOB(Vector3 OPADFCOKLIM, float MFFPMCGLOIO)
		{
			Vector3 vector = JADFKIIIKJA * (OPADFCOKLIM - LLNFIDOBHCG);
			Vector3 vector2 = OCIPEFDNGOB * 0.5f + Vector3.one * Mathf.Max(0f, MFFPMCGLOIO);
			if (Mathf.Abs(vector.x) <= vector2.x && Mathf.Abs(vector.y) <= vector2.y)
			{
				return Mathf.Abs(vector.z) <= vector2.z;
			}
			return false;
		}
	}

	public sealed class NHDFLCFNPKD
	{
		public readonly string BJHIGAPDGBP;

		public readonly Vector3 GKAJGGPDEPI;

		public readonly Vector3 CIHOBLAFLGL;

		public readonly float PHNDOHGOODA;

		public readonly float PHJPKDECOHA;

		internal NHDFLCFNPKD(string IHCHOJFOAAJ, Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, float IHHBJNIJIOE, float OLIMBPEFBFO)
		{
			BJHIGAPDGBP = IHCHOJFOAAJ;
			GKAJGGPDEPI = CONEILLICCH;
			CIHOBLAFLGL = JCECOLIPJCB;
			PHNDOHGOODA = IHHBJNIJIOE;
			PHJPKDECOHA = OLIMBPEFBFO;
		}

		public bool CNLIKIMLMEE(Vector3 OPADFCOKLIM, out float HEHGOKEBIPF, out float MEEPBPJJGMN)
		{
			HEHGOKEBIPF = 0f;
			MEEPBPJJGMN = float.MaxValue;
			Vector2 vector = new Vector2(GKAJGGPDEPI.x, GKAJGGPDEPI.z);
			Vector2 vector2 = new Vector2(CIHOBLAFLGL.x, CIHOBLAFLGL.z);
			Vector2 vector3 = new Vector2(OPADFCOKLIM.x, OPADFCOKLIM.z);
			Vector2 vector4 = vector2 - vector;
			float sqrMagnitude = vector4.sqrMagnitude;
			if (sqrMagnitude < 0.0001f || PHNDOHGOODA <= 0f || PHJPKDECOHA <= 0f)
			{
				return false;
			}
			float num = Vector2.Dot(vector3 - vector, vector4) / sqrMagnitude;
			if (num < 0f || num > 1f)
			{
				return false;
			}
			Vector2 vector5 = vector + vector4 * num;
			Vector2 normalized = new Vector2(0f - vector4.y, vector4.x).normalized;
			float num2 = Vector2.Dot(vector3 - vector5, normalized);
			float num3 = PHNDOHGOODA * 0.5f;
			if (Mathf.Abs(num2) > num3)
			{
				return false;
			}
			float num4 = Mathf.Lerp(GKAJGGPDEPI.y, CIHOBLAFLGL.y, num);
			float num5 = Mathf.Abs(OPADFCOKLIM.y - num4);
			if (num5 > PHJPKDECOHA)
			{
				return false;
			}
			HEHGOKEBIPF = Mathf.Clamp01(num);
			MEEPBPJJGMN = Mathf.Sqrt(num2 * num2 + num5 * num5);
			return true;
		}
	}

	public const float FNDKFOAJPHD = 0.25f;

	public readonly uint GICFPAGICGE;

	public readonly string DMMMCJNEBOB;

	public readonly Dictionary<int, int> AINGAENHJEI = new Dictionary<int, int>();

	public readonly List<FIOEMDJBPPH> BJDAOKGEDCI = new List<FIOEMDJBPPH>();

	public readonly List<OAKJIBNKJCA> OPDPKCGMMFM = new List<OAKJIBNKJCA>();

	public readonly List<APJLMLDOBKA> DECHLHBMABO = new List<APJLMLDOBKA>();

	public readonly Dictionary<string, FIOEMDJBPPH> NMCKEDHCHJJ = new Dictionary<string, FIOEMDJBPPH>();

	public readonly Dictionary<string, OAKJIBNKJCA> OHIPDPEKOPE = new Dictionary<string, OAKJIBNKJCA>();

	public readonly Dictionary<string, APJLMLDOBKA> GDACNKBFMAG = new Dictionary<string, APJLMLDOBKA>();

	private LAKLLKAEEEN(uint PAPNJOHELJJ, string IGCJFEMAFAG)
	{
		GICFPAGICGE = PAPNJOHELJJ;
		DMMMCJNEBOB = IGCJFEMAFAG ?? string.Empty;
	}

	public FIOEMDJBPPH JJKEICFHPFN(Vector3 OPADFCOKLIM, string BEPJLBIHMAF, float HLGPDLPFFHG = 0.25f)
	{
		FIOEMDJBPPH fIOEMDJBPPH = JAFJOCEDKDC(BEPJLBIHMAF);
		FIOEMDJBPPH fIOEMDJBPPH2 = null;
		for (int i = 0; i < BJDAOKGEDCI.Count; i++)
		{
			FIOEMDJBPPH fIOEMDJBPPH3 = BJDAOKGEDCI.get_Item(i);
			if (fIOEMDJBPPH3.IFJABGMAMOB(OPADFCOKLIM, 0f) && (fIOEMDJBPPH2 == null || fIOEMDJBPPH3.GMMDDKGEFAI > fIOEMDJBPPH2.GMMDDKGEFAI))
			{
				fIOEMDJBPPH2 = fIOEMDJBPPH3;
			}
		}
		if (fIOEMDJBPPH != null && fIOEMDJBPPH.IFJABGMAMOB(OPADFCOKLIM, HLGPDLPFFHG) && (fIOEMDJBPPH2 == null || fIOEMDJBPPH.GMMDDKGEFAI >= fIOEMDJBPPH2.GMMDDKGEFAI))
		{
			return fIOEMDJBPPH;
		}
		return fIOEMDJBPPH2;
	}

	private static bool EGHHMNIEKJL(DarKovRoomAudioConfig IMJEPJKHLDA, bool NGHAOOIBCNC, out APJLMLDOBKA FDDMBOMMIPI)
	{
		FDDMBOMMIPI = null;
		if (IMJEPJKHLDA == null || string.IsNullOrEmpty(IMJEPJKHLDA.id) || !JFEJMOHBFOE(IMJEPJKHLDA.boxes, out var IKMMIINHKJK))
		{
			return false;
		}
		if (NGHAOOIBCNC && (IMJEPJKHLDA.audioId <= 0 || !DPJKLINPBGO.AKOPIIMJIAL(IMJEPJKHLDA.audioId, ENOMEJAHDMD: false, out var _)))
		{
			return false;
		}
		List<NHDFLCFNPKD> list = new List<NHDFLCFNPKD>();
		HashSet<string> hashSet = new HashSet<string>();
		if (IMJEPJKHLDA.entrances != null)
		{
			for (int i = 0; i < IMJEPJKHLDA.entrances.Count; i++)
			{
				DarKovRoomEntranceConfig darKovRoomEntranceConfig = IMJEPJKHLDA.entrances.get_Item(i);
				if (darKovRoomEntranceConfig != null && !string.IsNullOrEmpty(darKovRoomEntranceConfig.id) && !(darKovRoomEntranceConfig.transitionWidth <= 0f) && !(darKovRoomEntranceConfig.heightTolerance <= 0f) && hashSet.Add(darKovRoomEntranceConfig.id))
				{
					Vector3 cONEILLICCH = DABFGEAIMIC(darKovRoomEntranceConfig.start);
					Vector3 jCECOLIPJCB = DABFGEAIMIC(darKovRoomEntranceConfig.end);
					if (!(new Vector2(jCECOLIPJCB.x - cONEILLICCH.x, jCECOLIPJCB.z - cONEILLICCH.z).sqrMagnitude < 0.0001f))
					{
						list.Add(new NHDFLCFNPKD(darKovRoomEntranceConfig.id, cONEILLICCH, jCECOLIPJCB, darKovRoomEntranceConfig.transitionWidth, darKovRoomEntranceConfig.heightTolerance));
					}
				}
			}
		}
		FDDMBOMMIPI = new APJLMLDOBKA(IMJEPJKHLDA.id, IMJEPJKHLDA.audioId, IMJEPJKHLDA.priority, IJIHALNNMGJ(IMJEPJKHLDA.roomVoiceAisacs), LFNNNHLEHEH(IMJEPJKHLDA.categoryAisacs), IKMMIINHKJK, list);
		return true;
	}

	private static List<string> IJIHALNNMGJ(List<DarKovRoomVoiceAisacConfig> IMJEPJKHLDA)
	{
		List<string> list = new List<string>();
		if (IMJEPJKHLDA == null)
		{
			return list;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		int num = Math.Min(IMJEPJKHLDA.Count, 8);
		for (int i = 0; i < IMJEPJKHLDA.Count; i++)
		{
			if (list.Count >= num)
			{
				break;
			}
			string text = IMJEPJKHLDA.get_Item(i)?.controlName?.Trim();
			if (!string.IsNullOrEmpty(text) && hashSet.Add(text))
			{
				list.Add(text);
			}
		}
		return list;
	}

	private static LAKLLKAEEEN LCDPGLOIAGK(DarKovEnvironmentAudioConfig IMJEPJKHLDA, bool NGHAOOIBCNC)
	{
		IMJEPJKHLDA.EnsureDefaults();
		LAKLLKAEEEN lAKLLKAEEEN = new LAKLLKAEEEN(IMJEPJKHLDA.stageId, IMJEPJKHLDA.sceneName);
		for (int i = 0; i < IMJEPJKHLDA.weatherAudios.Count; i++)
		{
			DarKovWeatherAudioConfig darKovWeatherAudioConfig = IMJEPJKHLDA.weatherAudios.get_Item(i);
			if (darKovWeatherAudioConfig != null && darKovWeatherAudioConfig.weatherId > 0 && darKovWeatherAudioConfig.audioId > 0 && Enum.IsDefined(typeof(DGKDAPLGOAK), darKovWeatherAudioConfig.weatherId) && darKovWeatherAudioConfig.weatherId != 0 && (!NGHAOOIBCNC || DPJKLINPBGO.AKOPIIMJIAL(darKovWeatherAudioConfig.audioId, ENOMEJAHDMD: false, out var _)) && !lAKLLKAEEEN.AINGAENHJEI.ContainsKey(darKovWeatherAudioConfig.weatherId))
			{
				lAKLLKAEEEN.AINGAENHJEI.Add(darKovWeatherAudioConfig.weatherId, darKovWeatherAudioConfig.audioId);
			}
		}
		for (int j = 0; j < IMJEPJKHLDA.areas.Count; j++)
		{
			if (GJELOPOHBHF(IMJEPJKHLDA.areas.get_Item(j), NGHAOOIBCNC, out var FHPEIBHNCNJ) && !lAKLLKAEEEN.NMCKEDHCHJJ.ContainsKey(FHPEIBHNCNJ.BJHIGAPDGBP))
			{
				lAKLLKAEEEN.BJDAOKGEDCI.Add(FHPEIBHNCNJ);
				lAKLLKAEEEN.NMCKEDHCHJJ.Add(FHPEIBHNCNJ.BJHIGAPDGBP, FHPEIBHNCNJ);
			}
		}
		for (int k = 0; k < IMJEPJKHLDA.pointGroups.Count; k++)
		{
			if (LIJPEGIAHKN(IMJEPJKHLDA.pointGroups.get_Item(k), NGHAOOIBCNC, out var NLNIODAMACF) && !lAKLLKAEEEN.OHIPDPEKOPE.ContainsKey(NLNIODAMACF.BJHIGAPDGBP))
			{
				lAKLLKAEEEN.OPDPKCGMMFM.Add(NLNIODAMACF);
				lAKLLKAEEEN.OHIPDPEKOPE.Add(NLNIODAMACF.BJHIGAPDGBP, NLNIODAMACF);
			}
		}
		for (int l = 0; l < IMJEPJKHLDA.rooms.Count; l++)
		{
			if (EGHHMNIEKJL(IMJEPJKHLDA.rooms.get_Item(l), NGHAOOIBCNC, out var FDDMBOMMIPI) && !lAKLLKAEEEN.GDACNKBFMAG.ContainsKey(FDDMBOMMIPI.BJHIGAPDGBP))
			{
				lAKLLKAEEEN.DECHLHBMABO.Add(FDDMBOMMIPI);
				lAKLLKAEEEN.GDACNKBFMAG.Add(FDDMBOMMIPI.BJHIGAPDGBP, FDDMBOMMIPI);
			}
		}
		return lAKLLKAEEEN;
	}

	public bool BJBKEDCJOFA(APJLMLDOBKA FDDMBOMMIPI, Vector3 OPADFCOKLIM, out NHDFLCFNPKD EDONHPHBIHI, out float HEHGOKEBIPF)
	{
		float MEEPBPJJGMN;
		return BJBKEDCJOFA(FDDMBOMMIPI, OPADFCOKLIM, out EDONHPHBIHI, out HEHGOKEBIPF, out MEEPBPJJGMN);
	}

	private FIOEMDJBPPH JAFJOCEDKDC(string IHCHOJFOAAJ)
	{
		if (string.IsNullOrEmpty(IHCHOJFOAAJ))
		{
			return null;
		}
		NMCKEDHCHJJ.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public APJLMLDOBKA OILABAJBINL(Vector3 OPADFCOKLIM, string BEPJLBIHMAF, float HLGPDLPFFHG = 0.25f)
	{
		APJLMLDOBKA aPJLMLDOBKA = OJILFJIJCFD(BEPJLBIHMAF);
		APJLMLDOBKA aPJLMLDOBKA2 = null;
		for (int i = 0; i < DECHLHBMABO.Count; i++)
		{
			APJLMLDOBKA aPJLMLDOBKA3 = DECHLHBMABO.get_Item(i);
			if (aPJLMLDOBKA3.IFJABGMAMOB(OPADFCOKLIM, 0f) && (aPJLMLDOBKA2 == null || aPJLMLDOBKA3.GMMDDKGEFAI > aPJLMLDOBKA2.GMMDDKGEFAI))
			{
				aPJLMLDOBKA2 = aPJLMLDOBKA3;
			}
		}
		if (aPJLMLDOBKA != null && aPJLMLDOBKA.IFJABGMAMOB(OPADFCOKLIM, HLGPDLPFFHG) && (aPJLMLDOBKA2 == null || aPJLMLDOBKA.GMMDDKGEFAI >= aPJLMLDOBKA2.GMMDDKGEFAI))
		{
			return aPJLMLDOBKA;
		}
		return aPJLMLDOBKA2;
	}

	private static List<HBKKODEOLBO> LFNNNHLEHEH(List<DarKovCategoryAisacConfig> IMJEPJKHLDA)
	{
		List<HBKKODEOLBO> list = new List<HBKKODEOLBO>();
		if (IMJEPJKHLDA == null)
		{
			return list;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		for (int i = 0; i < IMJEPJKHLDA.Count; i++)
		{
			DarKovCategoryAisacConfig darKovCategoryAisacConfig = IMJEPJKHLDA.get_Item(i);
			string text = darKovCategoryAisacConfig?.categoryName?.Trim();
			string text2 = darKovCategoryAisacConfig?.controlName?.Trim();
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				string item = text + "\u001f" + text2;
				if (hashSet.Add(item))
				{
					list.Add(new HBKKODEOLBO(text, text2));
				}
			}
		}
		return list;
	}

	public bool BJBKEDCJOFA(Vector3 OPADFCOKLIM, out APJLMLDOBKA FDDMBOMMIPI, out NHDFLCFNPKD EDONHPHBIHI, out float HEHGOKEBIPF)
	{
		FDDMBOMMIPI = null;
		EDONHPHBIHI = null;
		HEHGOKEBIPF = 0f;
		float num = float.MaxValue;
		for (int i = 0; i < DECHLHBMABO.Count; i++)
		{
			APJLMLDOBKA aPJLMLDOBKA = DECHLHBMABO.get_Item(i);
			if (BJBKEDCJOFA(aPJLMLDOBKA, OPADFCOKLIM, out var EDONHPHBIHI2, out var HEHGOKEBIPF2, out var MEEPBPJJGMN) && !(MEEPBPJJGMN >= num))
			{
				num = MEEPBPJJGMN;
				FDDMBOMMIPI = aPJLMLDOBKA;
				EDONHPHBIHI = EDONHPHBIHI2;
				HEHGOKEBIPF = HEHGOKEBIPF2;
			}
		}
		return EDONHPHBIHI != null;
	}

	private static bool GJELOPOHBHF(DarKovAreaAudioConfig IMJEPJKHLDA, bool NGHAOOIBCNC, out FIOEMDJBPPH FHPEIBHNCNJ)
	{
		FHPEIBHNCNJ = null;
		if (IMJEPJKHLDA == null || string.IsNullOrEmpty(IMJEPJKHLDA.id) || !JFEJMOHBFOE(IMJEPJKHLDA.boxes, out var IKMMIINHKJK))
		{
			return false;
		}
		if (NGHAOOIBCNC && (IMJEPJKHLDA.audioId <= 0 || !DPJKLINPBGO.AKOPIIMJIAL(IMJEPJKHLDA.audioId, ENOMEJAHDMD: false, out var _)))
		{
			return false;
		}
		FHPEIBHNCNJ = new FIOEMDJBPPH(IMJEPJKHLDA.id, IMJEPJKHLDA.audioId, IMJEPJKHLDA.priority, IKMMIINHKJK);
		return true;
	}

	private static bool JFEJMOHBFOE(List<DarKovAudioBoxConfig> IMJEPJKHLDA, out List<KFPDGIIIOED> IKMMIINHKJK)
	{
		IKMMIINHKJK = new List<KFPDGIIIOED>();
		if (IMJEPJKHLDA == null)
		{
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < IMJEPJKHLDA.Count; i++)
		{
			DarKovAudioBoxConfig darKovAudioBoxConfig = IMJEPJKHLDA.get_Item(i);
			if (darKovAudioBoxConfig != null && !string.IsNullOrEmpty(darKovAudioBoxConfig.id) && hashSet.Add(darKovAudioBoxConfig.id) && !(darKovAudioBoxConfig.size.x <= 0f) && !(darKovAudioBoxConfig.size.y <= 0f) && !(darKovAudioBoxConfig.size.z <= 0f))
			{
				IKMMIINHKJK.Add(new KFPDGIIIOED(darKovAudioBoxConfig.id, DABFGEAIMIC(darKovAudioBoxConfig.center), DABFGEAIMIC(darKovAudioBoxConfig.size), Quaternion.Euler(DABFGEAIMIC(darKovAudioBoxConfig.rotationEuler))));
			}
		}
		return IKMMIINHKJK.Count > 0;
	}

	private APJLMLDOBKA OJILFJIJCFD(string IHCHOJFOAAJ)
	{
		if (string.IsNullOrEmpty(IHCHOJFOAAJ))
		{
			return null;
		}
		GDACNKBFMAG.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	internal unsafe static Vector3 DABFGEAIMIC(DarKovAudioFloat3 IMBDBDFDNLH)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > checked(/*Error near IL_0004: Stack underflow*/ - (int)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/- (nint)(*unchecked((uint*)(nint)/*Error near IL_000e: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
		}
		_ = *(uint*)(nint)/*Error near IL_0013: Stack underflow*/;
		/*Error near IL_0013: Unknown opcode: 0xFD*/;
	}

	private static bool BJBKEDCJOFA(APJLMLDOBKA FDDMBOMMIPI, Vector3 OPADFCOKLIM, out NHDFLCFNPKD EDONHPHBIHI, out float HEHGOKEBIPF, out float MEEPBPJJGMN)
	{
		EDONHPHBIHI = null;
		HEHGOKEBIPF = 0f;
		MEEPBPJJGMN = float.MaxValue;
		if (FDDMBOMMIPI == null || FDDMBOMMIPI.GMDOPEGBJJH == null)
		{
			return false;
		}
		for (int i = 0; i < FDDMBOMMIPI.GMDOPEGBJJH.Count; i++)
		{
			NHDFLCFNPKD nHDFLCFNPKD = FDDMBOMMIPI.GMDOPEGBJJH.get_Item(i);
			if (nHDFLCFNPKD.CNLIKIMLMEE(OPADFCOKLIM, out var HEHGOKEBIPF2, out var MEEPBPJJGMN2) && !(MEEPBPJJGMN2 >= MEEPBPJJGMN))
			{
				MEEPBPJJGMN = MEEPBPJJGMN2;
				EDONHPHBIHI = nHDFLCFNPKD;
				HEHGOKEBIPF = HEHGOKEBIPF2;
			}
		}
		return EDONHPHBIHI != null;
	}

	public static bool AOIDHLMJAPP(DarKovEnvironmentAudioConfig IMJEPJKHLDA, string OAMIGAHCEPF, out LAKLLKAEEEN EEPGILDJNCD, out List<OHMJMDBOOPB> EKHPKDCJEEC, bool NGHAOOIBCNC = false)
	{
		EEPGILDJNCD = null;
		EKHPKDCJEEC = DPJKLINPBGO.PDEGLHNPKNJ(IMJEPJKHLDA, OAMIGAHCEPF, NGHAOOIBCNC);
		if (IMJEPJKHLDA == null || !DarKovEnvironmentAudioConfig.IsSupportedSchemaVersion(IMJEPJKHLDA.schemaVersion) || !OLCGCEBEIBO.BBANAEOCGGG(OAMIGAHCEPF, out var _) || !string.Equals(IMJEPJKHLDA.sceneName, OAMIGAHCEPF, StringComparison.Ordinal))
		{
			return false;
		}
		EEPGILDJNCD = LCDPGLOIAGK(IMJEPJKHLDA, NGHAOOIBCNC);
		return true;
	}

	private static bool LIJPEGIAHKN(DarKovPointAudioGroupConfig IMJEPJKHLDA, bool NGHAOOIBCNC, out OAKJIBNKJCA NLNIODAMACF)
	{
		NLNIODAMACF = null;
		if (IMJEPJKHLDA == null || string.IsNullOrEmpty(IMJEPJKHLDA.id) || IMJEPJKHLDA.audioId <= 0 || IMJEPJKHLDA.startDistance <= 0f || IMJEPJKHLDA.stopDistance <= IMJEPJKHLDA.startDistance)
		{
			return false;
		}
		if (NGHAOOIBCNC && !DPJKLINPBGO.AKOPIIMJIAL(IMJEPJKHLDA.audioId, ENOMEJAHDMD: true, out var _))
		{
			return false;
		}
		List<EGEFGOANFGP> list = new List<EGEFGOANFGP>();
		HashSet<string> hashSet = new HashSet<string>();
		if (IMJEPJKHLDA.points != null)
		{
			for (int i = 0; i < IMJEPJKHLDA.points.Count; i++)
			{
				DarKovPointAudioConfig darKovPointAudioConfig = IMJEPJKHLDA.points.get_Item(i);
				if (darKovPointAudioConfig != null && !string.IsNullOrEmpty(darKovPointAudioConfig.id) && hashSet.Add(darKovPointAudioConfig.id))
				{
					list.Add(new EGEFGOANFGP(darKovPointAudioConfig.id, DABFGEAIMIC(darKovPointAudioConfig.position)));
				}
			}
		}
		NLNIODAMACF = new OAKJIBNKJCA(IMJEPJKHLDA.id, IMJEPJKHLDA.audioId, IMJEPJKHLDA.startDistance, IMJEPJKHLDA.stopDistance, list);
		return true;
	}

	public static bool PFMOKNBCNKK(DarKovEnvironmentAudioConfig IMJEPJKHLDA, uint LDMFHALCHMD, out LAKLLKAEEEN EEPGILDJNCD, out List<OHMJMDBOOPB> EKHPKDCJEEC, bool NGHAOOIBCNC = false)
	{
		EEPGILDJNCD = null;
		EKHPKDCJEEC = DPJKLINPBGO.DPDOMOFBFAB(IMJEPJKHLDA, LDMFHALCHMD, null, NGHAOOIBCNC);
		if (IMJEPJKHLDA == null || IMJEPJKHLDA.schemaVersion > 5 || IMJEPJKHLDA.stageId != LDMFHALCHMD)
		{
			return false;
		}
		EEPGILDJNCD = LCDPGLOIAGK(IMJEPJKHLDA, NGHAOOIBCNC);
		return true;
	}
}
