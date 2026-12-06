using System;
using System.Collections.Generic;
using GF.DarKov.EnvironmentAudio;
using UnityEngine;

public static class DPJKLINPBGO
{
	public const int DALEOCNKLHO = 8;

	private static DateTime MJABDJKOKIM = DateTime.MinValue;

	private static string DGOOJGKLLOB = string.Empty;

	private static void IMKMMAJEDCL(string IHCHOJFOAAJ, HashSet<string> CJNGNFKPNBF, string LJOKKHADJFE, List<OHMJMDBOOPB> PLDNADKNAIA)
	{
		if (string.IsNullOrWhiteSpace(IHCHOJFOAAJ))
		{
			EHPHMEKJBAD(PLDNADKNAIA, LJOKKHADJFE, "标识不能为空");
		}
		else if (!CJNGNFKPNBF.Add(IHCHOJFOAAJ))
		{
			EHPHMEKJBAD(PLDNADKNAIA, LJOKKHADJFE, "标识重复");
		}
	}

	private static void EBOOJFPAMHE(DarKovEnvironmentAudioConfig OHOBGIGFMNL, List<OHMJMDBOOPB> PLDNADKNAIA, bool NGHAOOIBCNC)
	{
		NOPIHPCKAKC(OHOBGIGFMNL.weatherAudios, PLDNADKNAIA, NGHAOOIBCNC);
		IHNKFNGFFLD(OHOBGIGFMNL.areas, PLDNADKNAIA, NGHAOOIBCNC);
		FOIMFBIDJII(OHOBGIGFMNL.pointGroups, PLDNADKNAIA, NGHAOOIBCNC);
		JFCEKDMJLIC(OHOBGIGFMNL.rooms, PLDNADKNAIA, NGHAOOIBCNC);
	}

	public static bool AKOPIIMJIAL(int CFOJAGIBLJB, bool ENOMEJAHDMD, out string PGJKIKKCAPJ)
	{
		bool LEMELAIJBEP;
		return AKOPIIMJIAL(CFOJAGIBLJB, ENOMEJAHDMD, out PGJKIKKCAPJ, out LEMELAIJBEP);
	}

	private static void GOIJNBHMFKJ(List<DarKovAudioBoxConfig> IKMMIINHKJK, string LJOKKHADJFE, List<OHMJMDBOOPB> PLDNADKNAIA)
	{
		if (IKMMIINHKJK == null || IKMMIINHKJK.Count == 0)
		{
			EHPHMEKJBAD(PLDNADKNAIA, LJOKKHADJFE, "至少需要一个 OBB");
			return;
		}
		HashSet<string> cJNGNFKPNBF = new HashSet<string>();
		for (int i = 0; i < IKMMIINHKJK.Count; i++)
		{
			DarKovAudioBoxConfig darKovAudioBoxConfig = IKMMIINHKJK.get_Item(i);
			string text = $"{LJOKKHADJFE}[{i}]";
			if (darKovAudioBoxConfig == null)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text, "OBB 为空");
				continue;
			}
			IMKMMAJEDCL(darKovAudioBoxConfig.id, cJNGNFKPNBF, text + ".id", PLDNADKNAIA);
			if (darKovAudioBoxConfig.size.x <= 0f || darKovAudioBoxConfig.size.y <= 0f || darKovAudioBoxConfig.size.z <= 0f)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".size", "OBB 尺寸必须全部大于 0");
			}
		}
	}

	public static bool BMAKFEGJBII(List<OHMJMDBOOPB> EKHPKDCJEEC)
	{
		if (EKHPKDCJEEC == null)
		{
			return false;
		}
		for (int i = 0; i < EKHPKDCJEEC.Count; i++)
		{
			if (EKHPKDCJEEC.get_Item(i).LJGBNPFFJDM == EKLDBCMGOCA.Error)
			{
				return true;
			}
		}
		return false;
	}

	private static void GNKCDIDALLN(List<DarKovRoomVoiceAisacConfig> IINEHHIDJBB, string LJOKKHADJFE, List<OHMJMDBOOPB> PLDNADKNAIA)
	{
		if (IINEHHIDJBB == null)
		{
			return;
		}
		if (IINEHHIDJBB.Count > 8)
		{
			EHPHMEKJBAD(PLDNADKNAIA, LJOKKHADJFE, $"房间音实例 AISAC 数量不能超过 CRI Player 上限 {8}");
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		for (int i = 0; i < IINEHHIDJBB.Count; i++)
		{
			DarKovRoomVoiceAisacConfig darKovRoomVoiceAisacConfig = IINEHHIDJBB.get_Item(i);
			string text = $"{LJOKKHADJFE}[{i}]";
			if (darKovRoomVoiceAisacConfig == null)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text, "条目为空");
				continue;
			}
			string text2 = darKovRoomVoiceAisacConfig.controlName?.Trim();
			if (string.IsNullOrEmpty(text2))
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".controlName", "AISAC Control 名不能为空");
			}
			else if (!hashSet.Add(text2))
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".controlName", "同一房间内的 AISAC Control 名不能重复");
			}
		}
	}

	public static List<OHMJMDBOOPB> DPDOMOFBFAB(DarKovEnvironmentAudioConfig OHOBGIGFMNL, uint LDMFHALCHMD = 0u, string KFDLDBJEKKP = null, bool NGHAOOIBCNC = true)
	{
		List<OHMJMDBOOPB> list = new List<OHMJMDBOOPB>();
		if (OHOBGIGFMNL == null)
		{
			EHPHMEKJBAD(list, "config", "配置为空");
			return list;
		}
		if (OHOBGIGFMNL.schemaVersion <= 0 || OHOBGIGFMNL.schemaVersion > 5)
		{
			EHPHMEKJBAD(list, "schemaVersion", $"不支持的配置版本 {OHOBGIGFMNL.schemaVersion}");
		}
		if (OHOBGIGFMNL.stageId == 0)
		{
			EHPHMEKJBAD(list, "stageId", "StageId 必须大于 0");
		}
		if (LDMFHALCHMD != 0 && OHOBGIGFMNL.stageId != LDMFHALCHMD)
		{
			EHPHMEKJBAD(list, "stageId", $"配置 StageId={OHOBGIGFMNL.stageId} 与当前 StageId={LDMFHALCHMD} 不一致");
		}
		if (string.IsNullOrWhiteSpace(OHOBGIGFMNL.sceneName))
		{
			EHPHMEKJBAD(list, "sceneName", "sceneName 不能为空");
		}
		if (!string.IsNullOrEmpty(KFDLDBJEKKP) && OHOBGIGFMNL.sceneName != KFDLDBJEKKP)
		{
			EHPHMEKJBAD(list, "sceneName", "配置场景 " + OHOBGIGFMNL.sceneName + " 与当前 Stage 场景 " + KFDLDBJEKKP + " 不一致");
		}
		EBOOJFPAMHE(OHOBGIGFMNL, list, NGHAOOIBCNC);
		return list;
	}

	private static void IHNKFNGFFLD(List<DarKovAreaAudioConfig> IINEHHIDJBB, List<OHMJMDBOOPB> PLDNADKNAIA, bool NGHAOOIBCNC)
	{
		if (IINEHHIDJBB == null)
		{
			return;
		}
		HashSet<string> cJNGNFKPNBF = new HashSet<string>();
		for (int i = 0; i < IINEHHIDJBB.Count; i++)
		{
			DarKovAreaAudioConfig darKovAreaAudioConfig = IINEHHIDJBB.get_Item(i);
			string text = $"areas[{i}]";
			if (darKovAreaAudioConfig == null)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text, "条目为空");
				continue;
			}
			IMKMMAJEDCL(darKovAreaAudioConfig.id, cJNGNFKPNBF, text + ".id", PLDNADKNAIA);
			if (NGHAOOIBCNC)
			{
				MNFGDCHCCGK(darKovAreaAudioConfig.audioId, ENOMEJAHDMD: false, text + ".audioId", PLDNADKNAIA);
			}
			GOIJNBHMFKJ(darKovAreaAudioConfig.boxes, text + ".boxes", PLDNADKNAIA);
		}
	}

	private static bool AKOPIIMJIAL(int CFOJAGIBLJB, bool ENOMEJAHDMD, out string PGJKIKKCAPJ, out bool LEMELAIJBEP)
	{
		PGJKIKKCAPJ = string.Empty;
		LEMELAIJBEP = false;
		if (CFOJAGIBLJB <= 0)
		{
			PGJKIKKCAPJ = "audioId 必须大于 0";
			return false;
		}
		DateTime utcNow = DateTime.UtcNow;
		if (utcNow < MJABDJKOKIM)
		{
			PGJKIKKCAPJ = DGOOJGKLLOB;
			LEMELAIJBEP = true;
			return false;
		}
		bool flag;
		PIHHLFFNOCK BEBFPFAFNNB;
		try
		{
			flag = CGBMGEDJEOK.ICPHCBHKMOM(CFOJAGIBLJB, out var _, out var _, out BEBFPFAFNNB, JJILELKKDLH: false);
			MJABDJKOKIM = DateTime.MinValue;
			DGOOJGKLLOB = string.Empty;
		}
		catch (Exception ex)
		{
			MJABDJKOKIM = utcNow.AddSeconds(3.0);
			DGOOJGKLLOB = "音频表当前不可用，暂时无法校验 audioId（" + ex.GetType().Name + ": " + ex.Message + "）";
			PGJKIKKCAPJ = DGOOJGKLLOB;
			LEMELAIJBEP = true;
			return false;
		}
		if (!flag)
		{
			PGJKIKKCAPJ = "audioId 不存在、路径不是单一 Cue 或音频类型不受支持";
			return false;
		}
		if (BEBFPFAFNNB != PIHHLFFNOCK.BGEffect)
		{
			PGJKIKKCAPJ = (ENOMEJAHDMD ? $"点音源需要可独立 3D 播放的 BGEffect，当前为 {BEBFPFAFNNB}" : $"环境音仅支持可独立停止的 BGEffect，当前为 {BEBFPFAFNNB}");
			return false;
		}
		return true;
	}

	private static void GPBHJKMPPIG(List<DarKovCategoryAisacConfig> IINEHHIDJBB, string LJOKKHADJFE, List<OHMJMDBOOPB> PLDNADKNAIA)
	{
		if (IINEHHIDJBB == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		for (int i = 0; i < IINEHHIDJBB.Count; i++)
		{
			DarKovCategoryAisacConfig darKovCategoryAisacConfig = IINEHHIDJBB.get_Item(i);
			string text = $"{LJOKKHADJFE}[{i}]";
			if (darKovCategoryAisacConfig == null)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text, "条目为空");
				continue;
			}
			string text2 = darKovCategoryAisacConfig.categoryName?.Trim();
			string text3 = darKovCategoryAisacConfig.controlName?.Trim();
			if (string.IsNullOrEmpty(text2))
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".categoryName", "Category 名不能为空");
			}
			if (string.IsNullOrEmpty(text3))
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".controlName", "AISAC Control 名不能为空");
			}
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
			{
				string item = text2 + "\u001f" + text3;
				if (!hashSet.Add(item))
				{
					EHPHMEKJBAD(PLDNADKNAIA, text, "同一房间内的 (Category, AISAC Control) 组合不能重复");
				}
			}
		}
	}

	private static void IHIPFGNMFMB(List<OHMJMDBOOPB> PLDNADKNAIA, string LJOKKHADJFE, string DKMPBDOFJNA)
	{
		PLDNADKNAIA.Add(new OHMJMDBOOPB(EKLDBCMGOCA.Warning, LJOKKHADJFE, DKMPBDOFJNA));
	}

	private static void PLHHANPPFPL(List<OHMJMDBOOPB> PLDNADKNAIA, string LJOKKHADJFE, string DKMPBDOFJNA, bool MJGEKLEPNJO)
	{
		if (MJGEKLEPNJO)
		{
			EHPHMEKJBAD(PLDNADKNAIA, LJOKKHADJFE, DKMPBDOFJNA);
		}
		else
		{
			IHIPFGNMFMB(PLDNADKNAIA, LJOKKHADJFE, DKMPBDOFJNA + "；当前房间未配置 AISAC，可保存但请确认入口方向");
		}
	}

	private static void NOPIHPCKAKC(List<DarKovWeatherAudioConfig> IINEHHIDJBB, List<OHMJMDBOOPB> PLDNADKNAIA, bool NGHAOOIBCNC)
	{
		if (IINEHHIDJBB == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < IINEHHIDJBB.Count; i++)
		{
			DarKovWeatherAudioConfig darKovWeatherAudioConfig = IINEHHIDJBB.get_Item(i);
			string text = $"weatherAudios[{i}]";
			if (darKovWeatherAudioConfig == null)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text, "条目为空");
				continue;
			}
			if (darKovWeatherAudioConfig.weatherId <= 0)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".weatherId", "weatherId 必须大于 0");
			}
			else if (!Enum.IsDefined(typeof(DGKDAPLGOAK), darKovWeatherAudioConfig.weatherId) || darKovWeatherAudioConfig.weatherId == 0)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".weatherId", $"weatherId={darKovWeatherAudioConfig.weatherId} 不是当前天气配置");
			}
			if (!hashSet.Add(darKovWeatherAudioConfig.weatherId))
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".weatherId", "weatherId 重复");
			}
			if ((darKovWeatherAudioConfig.audioId > 0) & NGHAOOIBCNC)
			{
				MNFGDCHCCGK(darKovWeatherAudioConfig.audioId, ENOMEJAHDMD: false, text + ".audioId", PLDNADKNAIA);
			}
		}
	}

	private static void MNFGDCHCCGK(int CFOJAGIBLJB, bool ENOMEJAHDMD, string LJOKKHADJFE, List<OHMJMDBOOPB> PLDNADKNAIA)
	{
		if (!AKOPIIMJIAL(CFOJAGIBLJB, ENOMEJAHDMD, out var PGJKIKKCAPJ, out var LEMELAIJBEP))
		{
			PLDNADKNAIA.Add(new OHMJMDBOOPB(EKLDBCMGOCA.Error, LJOKKHADJFE, PGJKIKKCAPJ, LEMELAIJBEP));
		}
	}

	public static List<OHMJMDBOOPB> PDEGLHNPKNJ(DarKovEnvironmentAudioConfig OHOBGIGFMNL, string OAMIGAHCEPF, bool NGHAOOIBCNC = true)
	{
		List<OHMJMDBOOPB> list = new List<OHMJMDBOOPB>();
		if (OHOBGIGFMNL == null)
		{
			EHPHMEKJBAD(list, "config", "配置为空");
			return list;
		}
		if (!OLCGCEBEIBO.BBANAEOCGGG(OAMIGAHCEPF, out var PGJKIKKCAPJ))
		{
			EHPHMEKJBAD(list, "sceneName", PGJKIKKCAPJ);
		}
		if (!DarKovEnvironmentAudioConfig.IsSupportedSchemaVersion(OHOBGIGFMNL.schemaVersion))
		{
			EHPHMEKJBAD(list, "schemaVersion", $"不支持的配置版本 {OHOBGIGFMNL.schemaVersion}");
		}
		if (!string.Equals(OHOBGIGFMNL.sceneName, OAMIGAHCEPF, StringComparison.Ordinal))
		{
			EHPHMEKJBAD(list, "sceneName", "配置场景 " + OHOBGIGFMNL.sceneName + " 与 Scene key " + OAMIGAHCEPF + " 不一致");
		}
		EBOOJFPAMHE(OHOBGIGFMNL, list, NGHAOOIBCNC);
		if (OHOBGIGFMNL.schemaVersion == 5 && OHOBGIGFMNL.rooms != null)
		{
			for (int i = 0; i < OHOBGIGFMNL.rooms.Count; i++)
			{
				DarKovRoomAudioConfig darKovRoomAudioConfig = OHOBGIGFMNL.rooms.get_Item(i);
				if (darKovRoomAudioConfig != null && (string.IsNullOrWhiteSpace(darKovRoomAudioConfig.regionId) || darKovRoomAudioConfig.boxes == null || darKovRoomAudioConfig.boxes.Count == 0))
				{
					EHPHMEKJBAD(list, $"rooms[{i}].regionId", "公共室内区域引用无效或几何不可用");
				}
			}
		}
		return list;
	}

	private unsafe static Vector3 DABFGEAIMIC(DarKovAudioFloat3 IMBDBDFDNLH)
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

	private static void JFCEKDMJLIC(List<DarKovRoomAudioConfig> IINEHHIDJBB, List<OHMJMDBOOPB> PLDNADKNAIA, bool NGHAOOIBCNC)
	{
		if (IINEHHIDJBB == null)
		{
			return;
		}
		HashSet<string> cJNGNFKPNBF = new HashSet<string>();
		for (int i = 0; i < IINEHHIDJBB.Count; i++)
		{
			DarKovRoomAudioConfig darKovRoomAudioConfig = IINEHHIDJBB.get_Item(i);
			string text = $"rooms[{i}]";
			if (darKovRoomAudioConfig == null)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text, "条目为空");
				continue;
			}
			IMKMMAJEDCL(darKovRoomAudioConfig.id, cJNGNFKPNBF, text + ".id", PLDNADKNAIA);
			if (NGHAOOIBCNC)
			{
				MNFGDCHCCGK(darKovRoomAudioConfig.audioId, ENOMEJAHDMD: false, text + ".audioId", PLDNADKNAIA);
			}
			GOIJNBHMFKJ(darKovRoomAudioConfig.boxes, text + ".boxes", PLDNADKNAIA);
			bool mJGEKLEPNJO = (darKovRoomAudioConfig.roomVoiceAisacs != null && darKovRoomAudioConfig.roomVoiceAisacs.Count > 0) || (darKovRoomAudioConfig.categoryAisacs != null && darKovRoomAudioConfig.categoryAisacs.Count > 0);
			GNKCDIDALLN(darKovRoomAudioConfig.roomVoiceAisacs, text + ".roomVoiceAisacs", PLDNADKNAIA);
			GPBHJKMPPIG(darKovRoomAudioConfig.categoryAisacs, text + ".categoryAisacs", PLDNADKNAIA);
			HashSet<string> cJNGNFKPNBF2 = new HashSet<string>();
			if (darKovRoomAudioConfig.entrances == null)
			{
				continue;
			}
			for (int j = 0; j < darKovRoomAudioConfig.entrances.Count; j++)
			{
				DarKovRoomEntranceConfig darKovRoomEntranceConfig = darKovRoomAudioConfig.entrances.get_Item(j);
				string text2 = $"{text}.entrances[{j}]";
				if (darKovRoomEntranceConfig == null)
				{
					EHPHMEKJBAD(PLDNADKNAIA, text2, "入口为空");
					continue;
				}
				IMKMMAJEDCL(darKovRoomEntranceConfig.id, cJNGNFKPNBF2, text2 + ".id", PLDNADKNAIA);
				if (darKovRoomEntranceConfig.transitionWidth <= 0f)
				{
					EHPHMEKJBAD(PLDNADKNAIA, text2 + ".transitionWidth", "过渡带宽度必须大于 0");
				}
				if (darKovRoomEntranceConfig.heightTolerance <= 0f)
				{
					EHPHMEKJBAD(PLDNADKNAIA, text2 + ".heightTolerance", "高度容差必须大于 0");
				}
				Vector3 oPADFCOKLIM = DABFGEAIMIC(darKovRoomEntranceConfig.start);
				Vector3 oPADFCOKLIM2 = DABFGEAIMIC(darKovRoomEntranceConfig.end);
				if (new Vector2(oPADFCOKLIM2.x - oPADFCOKLIM.x, oPADFCOKLIM2.z - oPADFCOKLIM.z).sqrMagnitude < 0.0001f)
				{
					EHPHMEKJBAD(PLDNADKNAIA, text2, "入口室外端与室内端在水平面上不能重合");
				}
				if (OMNAIAAGPDD(darKovRoomAudioConfig.boxes, oPADFCOKLIM))
				{
					PLHHANPPFPL(PLDNADKNAIA, text2 + ".start", "室外端 0 应位于所属房间 OBB 外", mJGEKLEPNJO);
				}
				if (!OMNAIAAGPDD(darKovRoomAudioConfig.boxes, oPADFCOKLIM2))
				{
					PLHHANPPFPL(PLDNADKNAIA, text2 + ".end", "室内端 1 应位于所属房间 OBB 内", mJGEKLEPNJO);
				}
			}
		}
	}

	private static bool OMNAIAAGPDD(List<DarKovAudioBoxConfig> IKMMIINHKJK, Vector3 OPADFCOKLIM)
	{
		if (IKMMIINHKJK == null)
		{
			return false;
		}
		for (int i = 0; i < IKMMIINHKJK.Count; i++)
		{
			DarKovAudioBoxConfig darKovAudioBoxConfig = IKMMIINHKJK.get_Item(i);
			if (darKovAudioBoxConfig != null && !(darKovAudioBoxConfig.size.x <= 0f) && !(darKovAudioBoxConfig.size.y <= 0f) && !(darKovAudioBoxConfig.size.z <= 0f))
			{
				Vector3 vector = DABFGEAIMIC(darKovAudioBoxConfig.center);
				Vector3 vector2 = DABFGEAIMIC(darKovAudioBoxConfig.size);
				Vector3 vector3 = Quaternion.Inverse(Quaternion.Euler(DABFGEAIMIC(darKovAudioBoxConfig.rotationEuler))) * (OPADFCOKLIM - vector);
				Vector3 vector4 = vector2 * 0.5f;
				if (Mathf.Abs(vector3.x) <= vector4.x && Mathf.Abs(vector3.y) <= vector4.y && Mathf.Abs(vector3.z) <= vector4.z)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static void EHPHMEKJBAD(List<OHMJMDBOOPB> PLDNADKNAIA, string LJOKKHADJFE, string DKMPBDOFJNA)
	{
		PLDNADKNAIA.Add(new OHMJMDBOOPB(EKLDBCMGOCA.Error, LJOKKHADJFE, DKMPBDOFJNA));
	}

	private static void FOIMFBIDJII(List<DarKovPointAudioGroupConfig> IINEHHIDJBB, List<OHMJMDBOOPB> PLDNADKNAIA, bool NGHAOOIBCNC)
	{
		if (IINEHHIDJBB == null)
		{
			return;
		}
		HashSet<string> cJNGNFKPNBF = new HashSet<string>();
		for (int i = 0; i < IINEHHIDJBB.Count; i++)
		{
			DarKovPointAudioGroupConfig darKovPointAudioGroupConfig = IINEHHIDJBB.get_Item(i);
			string text = $"pointGroups[{i}]";
			if (darKovPointAudioGroupConfig == null)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text, "条目为空");
				continue;
			}
			IMKMMAJEDCL(darKovPointAudioGroupConfig.id, cJNGNFKPNBF, text + ".id", PLDNADKNAIA);
			if (NGHAOOIBCNC)
			{
				MNFGDCHCCGK(darKovPointAudioGroupConfig.audioId, ENOMEJAHDMD: true, text + ".audioId", PLDNADKNAIA);
			}
			if (darKovPointAudioGroupConfig.startDistance <= 0f)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".startDistance", "startDistance 必须大于 0");
			}
			if (darKovPointAudioGroupConfig.stopDistance <= darKovPointAudioGroupConfig.startDistance)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".stopDistance", "stopDistance 必须大于 startDistance");
			}
			HashSet<string> cJNGNFKPNBF2 = new HashSet<string>();
			if (darKovPointAudioGroupConfig.points == null)
			{
				continue;
			}
			for (int j = 0; j < darKovPointAudioGroupConfig.points.Count; j++)
			{
				DarKovPointAudioConfig darKovPointAudioConfig = darKovPointAudioGroupConfig.points.get_Item(j);
				string text2 = $"{text}.points[{j}]";
				if (darKovPointAudioConfig == null)
				{
					EHPHMEKJBAD(PLDNADKNAIA, text2, "点数据为空");
					continue;
				}
				IMKMMAJEDCL(darKovPointAudioConfig.id, cJNGNFKPNBF2, text2 + ".id", PLDNADKNAIA);
				if (string.IsNullOrEmpty(darKovPointAudioConfig.sourceHierarchyPath))
				{
					IHIPFGNMFMB(PLDNADKNAIA, text2 + ".sourceHierarchyPath", "缺少场景同步辅助路径，运行时不受影响");
				}
			}
		}
	}
}
