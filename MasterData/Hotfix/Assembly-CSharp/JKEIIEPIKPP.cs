using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class JKEIIEPIKPP
{
	public static readonly string[] MLPFIEGGMHP = new string[6] { "Assets/Plugins/PIDI Game Development Framework", "Packages/com.sunborn.rp.universal/Runtime", "Assets/Resources/InnerRes/EditorRes", "Assets/Resources/UI", "Assets/ArtsResource/Player/Currency Ramp", "Assets/Scripts/Windfoliage" };

	public static readonly string[] DBOBHANJIDM = new string[5] { "Assets/Scene", "Assets/ArtsResource/Scene", "Assets/lounge/Scene", "Assets/ArtsResource/Scene/Weekly", "Assets/ArtsResource/Scene/PVP" };

	public static readonly string[] LFILEIBMMLB = new string[66]
	{
		"Assets/UI/BattleHud", "Assets/ArtsResource/CommonRes/Materials", "Assets/Config/TextData", "Assets/Config/ConfigPlayer", "Assets/Config/ConfigEnemy", "Assets/Cutscene/3D/Common/Timeline", "Assets/ArtsResource/Scene/Timeline", "Assets/Cutscene/3D/Common/Timeline/ReinforceSpawn", "Assets/UI/UIRes/UIAtlas", "Assets/ArtsResource/Scene/Items",
		"Assets/ConfigPrefab/VictoryPerfomance/Environment", "Assets/Cutscene/Timeline/AVGTimeline", "Assets/ArtsResource/Fonts", "Assets/ConfigPrefab/VictoryPerfomance", "Assets/ConfigPrefab/Tokens", "Assets/Config/AnimCfg", "Assets/Config/TextData", "Assets/Config/AVGCfg", "Assets/_UI/Icon/Weapon", "Assets/Cutscene/Film/MainStory/Temp/Video/Prefab",
		"Assets/ConfigPrefab/AVG/Character", "Assets/Config/MoveData", "Assets/Config/DormData", "Assets/ProCore/ProBuilder/Material", "Assets/ProCore/ProBuilder/Resources", "Assets/ProCore/ProBuilder/Shader", "Assets/ConfigPrefab/OtherPrefab", "Assets/_UI/Picture/ChapterStory", "Assets/ArtsResource/DormRes", "Assets/ConfigPrefab/Dorm",
		"Assets/ShaderLab", "Assets/ArtsResource/2DRes/TutorialRes", "Assets/ArtsResource/2DRes/CG", "Assets/ArtsResource/2DRes/CommandCenter", "Assets/ArtsResource/2DRes/Barrack", "Assets/ConfigPrefab/AVG/Background", "Assets/ProFlares", "Assets/Cutscene/3D/Timeline/Dorm", "Assets/CpuGrade/", "Assets/ArtsResource/VolumeProfile",
		"Assets/Adv", "Assets/Settings", "Assets/ArtsResource/SkillTimeline", "Assets/ConfigPrefab/SkillTimeline", "Assets/ConfigPrefab/Summon_Cover", "Assets/ArtsResource/DarkSpace", "Assets/Cutscene/DarkSpace/Timeline", "Assets/Level/Timeline", "Assets/Config/OssCfg", "Assets/Level/Monopoly",
		"Assets/Level/SandBox", "Assets/Cutscene/Monopoly/Timeline", "Assets/Cutscene/SandBox/Timeline", "Assets/Level/Weekly", "Assets/Level/PVP", "Assets/ArtsResource/Dorm/Prop", "Assets/ArtsResource/MNgame", "Assets/Level/RichMan", "Assets/Level/CandyCatch", "Assets/Utage/BuildResources/",
		"Assets/AVG3D", "Assets/Level/Lobby", "Assets/ConfigPrefab/LobbyModel", "Assets/ArtsResource/Commander", "Assets/Config/Darkov", "Assets/ConfigPrefab/DarKov"
	};

	public static readonly string[] OPPLNMNBIKM = new string[46]
	{
		"Assets/ArtsResource/CommonRes", "Assets/_UI", "Assets/_UI/Combat", "Assets/_UI/UIRes/Atlas", "Assets/_UI/UIRes/Sprites", "Assets/_UI/Icon", "Assets/ArtsResource/Effect", "Assets/ArtsResource/Effect/BattleEffectRes", "Assets/ArtsResource/Effect/Effect_sum", "Assets/ArtsResource/Effect/Effect_sub/Textures",
		"Assets/ArtsResource/Effect/Effect_sub", "Assets/_UI/CharacterRes", "Assets/_UI", "Assets/ConfigPrefab/Character/Enemy", "Assets/ConfigPrefab/Character/Player", "Assets/Cutscene/3D/Common/Timeline/BossPerform", "Assets/ConfigPrefab/Character/NPC", "Assets/ConfigPrefab/VictoryPerfomance", "Assets/ConfigPrefab/Weapon", "Assets/ArtsResource/PlayerNonBattle",
		"Assets/ConfigPrefab/BarrackModel/Character", "Assets/ConfigPrefab/BarrackModel/Weapon", "Assets/ArtsResource/PlayerDorm", "Assets/ArtsResource/Scene", "Assets/ArtsResource/Scene/SLG", "Assets/ArtsResource/Weapon", "Assets/Level/Main", "Assets/ConfigPrefab/LobbyModel", "Assets/ArtsResource/Commander", "Assets/Level/Darkzone",
		"Assets/Level/DarkNodes/", "Assets/lounge", "Assets/ArtsResource/PlayerLounge", "Assets/Config/darkzone_config", "Assets/ConfigPrefab/Darkzone", "Assets/ConfigPrefab", "Assets/Level/LevelItem", "Assets/ConfigPrefab/Debug", "Assets/ArtsResource/2DRes", "Assets/ArtsResource/LobbyMNgame",
		"Assets/ArtsResource/Scene/InteractItem/Aimo_room", "Assets/ArtsResource/Scene/Aimo_room", "Assets/Config/Lobby", "Assets/Level/Sim", "Assets/ArtsResource/Lobby_NPC", "Assets/ArtsResource/Scene/SLG_01"
	};

	public static readonly string[] GIPEILJGBJK = new string[6] { "Assets/ArtsResource/Player", "Assets/ArtsResource/Enemy", "Assets/ArtsResource/NPC", "Assets/ArtsResource/Scene/Main", "Assets/ConfigPrefab/Weapon/Attachments", "Assets/ConfigPrefab/Character/DarKov" };

	public static readonly string[] FMJIFNODEEO = new string[3] { "Assets/ArtsResource/Effect/BattleEffectRes", "Assets/ArtsResource/Scene/LightingTest", "Assets/ArtsResource/Scene/SceneAssetsUseInEditor" };

	public static readonly string[] KMNHKNCIDFC = new string[4] { "Assets/ArtsResource/Scene/SLG_01", "Assets/Config/Darkov/AVG/Graph", "Assets/Utage/NewAVG/Graph", "Assets/AVG3D/Config/Graph" };

	public static readonly Dictionary<string, string> BGPKEBHEIDF = new Dictionary<string, string>();

	public static readonly List<string> CLPLPOIBOOD = new List<string> { "Assets/Shader/Character/shader_android.ab", "Assets/Shader/Character/shader_ios.ab", "Assets/Shader/Character/shader_standalonewindows", "Assets/Shader/Character/shader_switch.ab" };

	private static Dictionary<string, BAAHGBBPNLA> HBIPCHACFPH = new Dictionary<string, BAAHGBBPNLA>();

	public static List<string> EMBLHPCMAOG(bool PICKACMEKEJ)
	{
		List<KHCMKKHEIFD> list = new List<KHCMKKHEIFD>();
		string[] dBOBHANJIDM;
		if (PICKACMEKEJ)
		{
			dBOBHANJIDM = DBOBHANJIDM;
			foreach (string text in dBOBHANJIDM)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Application.dataPath + text.Replace("Assets", ""));
				if (!directoryInfo.Exists)
				{
					continue;
				}
				FileInfo[] files = directoryInfo.GetFiles("*.unity", SearchOption.AllDirectories);
				foreach (FileInfo fileInfo in files)
				{
					if (!fileInfo.FullName.Contains("_ed.unity") && !fileInfo.FullName.Contains("_EDIT") && (!fileInfo.FullName.Contains("_GFMB") || !EHOHPEIGEMI()) && (!fileInfo.FullName.Contains("_GFPC") || EHOHPEIGEMI()))
					{
						string lJOKKHADJFE = "Assets" + fileInfo.FullName.Replace("\\", "/").Replace(Application.dataPath, "");
						if (!EMFMFOMDKCK(lJOKKHADJFE))
						{
							list.Add(new KHCMKKHEIFD(lJOKKHADJFE));
						}
					}
				}
			}
		}
		dBOBHANJIDM = MLPFIEGGMHP;
		foreach (string text2 in dBOBHANJIDM)
		{
			DirectoryInfo directoryInfo2 = null;
			if (Directory.Exists(Application.dataPath + text2.Replace("Assets", "")))
			{
				directoryInfo2 = new DirectoryInfo(Application.dataPath + text2.Replace("Assets", ""));
			}
			else if (Directory.Exists(Path.Combine(Application.dataPath.Replace("Assets", ""), text2)))
			{
				directoryInfo2 = new DirectoryInfo(Path.Combine(Application.dataPath.Replace("Assets", ""), text2));
			}
			if (directoryInfo2 != null && HBJIJMAOPHB(directoryInfo2) && !EMFMFOMDKCK(text2))
			{
				list.Add(new KHCMKKHEIFD(text2));
			}
		}
		dBOBHANJIDM = LFILEIBMMLB;
		foreach (string text3 in dBOBHANJIDM)
		{
			if (Directory.Exists(Application.dataPath + text3.Replace("Assets", "")) && HBJIJMAOPHB(new DirectoryInfo(Application.dataPath + text3.Replace("Assets", ""))) && !EMFMFOMDKCK(text3))
			{
				list.Add(new KHCMKKHEIFD(text3));
			}
		}
		dBOBHANJIDM = OPPLNMNBIKM;
		foreach (string text4 in dBOBHANJIDM)
		{
			if (Directory.Exists(Application.dataPath + text4.Replace("Assets", "")))
			{
				DirectoryInfo directoryInfo3 = new DirectoryInfo(Application.dataPath + text4.Replace("Assets", ""));
				if (HBJIJMAOPHB(directoryInfo3))
				{
					AFDOMNHAAEH(directoryInfo3.GetDirectories(), 1, list);
				}
			}
		}
		dBOBHANJIDM = GIPEILJGBJK;
		foreach (string text5 in dBOBHANJIDM)
		{
			if (Directory.Exists(Application.dataPath + text5.Replace("Assets", "")))
			{
				DirectoryInfo directoryInfo4 = new DirectoryInfo(Application.dataPath + text5.Replace("Assets", ""));
				if (HBJIJMAOPHB(directoryInfo4))
				{
					AFDOMNHAAEH(directoryInfo4.GetDirectories(), 2, list);
				}
			}
		}
		List<KHCMKKHEIFD> list2 = list.OrderByDescending((KHCMKKHEIFD s) => s.KABDNJFGKME).ToList();
		List<string> list3 = new List<string>();
		foreach (KHCMKKHEIFD item in list2)
		{
			list3.Add(item.LJOKKHADJFE);
		}
		return list3;
	}

	public static bool HBJIJMAOPHB(DirectoryInfo MPCHFDHCAAL)
	{
		string lJOKKHADJFE = "Assets" + MPCHFDHCAAL.FullName.Replace("\\", "/").Replace(Application.dataPath, "");
		IEnumerable<FileInfo> enumerable = MPCHFDHCAAL.EnumerateFiles("*.*", SearchOption.AllDirectories);
		if (!enumerable.Any())
		{
			return false;
		}
		if (JKGINDGMJPI(enumerable))
		{
			return false;
		}
		if (EMFMFOMDKCK(lJOKKHADJFE))
		{
			return false;
		}
		return true;
	}

	public JKEIIEPIKPP()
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

	public static bool EHOHPEIGEMI()
	{
		return true;
	}

	public static bool JKGINDGMJPI(IEnumerable<FileInfo> DCLJNNAOIHP)
	{
		bool flag = true;
		foreach (FileInfo item in DCLJNNAOIHP)
		{
			if (!Path.GetExtension(item.FullName).Equals(".meta"))
			{
				flag = false;
				if (BGPKEBHEIDF.Count == 0)
				{
					return false;
				}
			}
			if (flag)
			{
				continue;
			}
			foreach (KeyValuePair<string, string> item2 in BGPKEBHEIDF)
			{
				if (item.FullName.Replace("\\", "/").Contains(item2.Key))
				{
					if (Path.GetExtension(item.FullName).Equals(item2.Value))
					{
						flag = false;
						return false;
					}
					flag = true;
				}
			}
		}
		return flag;
	}

	public static bool EMFMFOMDKCK(string LJOKKHADJFE)
	{
		bool result = false;
		string[] fMJIFNODEEO = FMJIFNODEEO;
		foreach (string value in fMJIFNODEEO)
		{
			if (LJOKKHADJFE.Contains(value))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static void AFDOMNHAAEH(DirectoryInfo[] ENJPAFGLKIP, int PHHJKGDEIFB, List<KHCMKKHEIFD> EHMFOKJHELD)
	{
		int num = PHHJKGDEIFB - 1;
		foreach (DirectoryInfo directoryInfo in ENJPAFGLKIP)
		{
			string lJOKKHADJFE = "Assets" + directoryInfo.FullName.Replace("\\", "/").Replace(Application.dataPath, "");
			if (!HBJIJMAOPHB(directoryInfo))
			{
				continue;
			}
			if (num <= 0)
			{
				if (!EMFMFOMDKCK(lJOKKHADJFE))
				{
					EHMFOKJHELD.Add(new KHCMKKHEIFD(lJOKKHADJFE));
				}
			}
			else
			{
				AFDOMNHAAEH(directoryInfo.GetDirectories(), num, EHMFOKJHELD);
			}
		}
	}

	public static List<AssetBundleBuildInfo> IIEFKHCOEIP()
	{
		List<string> jJJENKKEEBA = EMBLHPCMAOG(PICKACMEKEJ: true);
		List<AssetBundleBuildInfo> list = new List<AssetBundleBuildInfo>();
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		LJFCDKBPJPA(jJJENKKEEBA);
		Dictionary<string, BAAHGBBPNLA> hBIPCHACFPH = HBIPCHACFPH;
		new Dictionary<string, BAAHGBBPNLA>();
		foreach (KeyValuePair<string, BAAHGBBPNLA> item in hBIPCHACFPH)
		{
			string empty = string.Empty;
			BAAHGBBPNLA value = item.Value;
			AssetBundleBuildInfo assetBundleBuildInfo = new AssetBundleBuildInfo();
			if (Path.GetExtension(value.OGJIJAEAKOI).Equals(".unity"))
			{
				List<string> list2 = new List<string>();
				string text = value.OGJIJAEAKOI.Replace("\\", "/").Replace(Application.dataPath, "");
				if (!dictionary2.ContainsKey(text))
				{
					list2.Add(text);
					dictionary2.Add(text, text);
				}
				assetBundleBuildInfo.assetBundleName = empty + value.HLFNFBEGEGE;
				assetBundleBuildInfo.assetNames = list2.ToArray();
			}
			else
			{
				if (GLADHHIACBA(value.OGJIJAEAKOI))
				{
					continue;
				}
				FileInfo[] files = new DirectoryInfo(Application.dataPath.Replace("/Assets", "/") + value.OGJIJAEAKOI).GetFiles(item.Value.LNDCBAJNKFI, SearchOption.AllDirectories);
				List<string> list3 = new List<string>();
				FileInfo[] array = files;
				foreach (FileInfo fileInfo in array)
				{
					if (!Path.GetExtension(fileInfo.FullName).Equals(".meta") && !Path.GetExtension(fileInfo.FullName).Equals(".cs") && !Path.GetExtension(fileInfo.FullName).Equals(".unity") && !Path.GetExtension(fileInfo.FullName).ToLower().Equals(".hlsl") && !fileInfo.FullName.Contains("_EDIT") && (!fileInfo.FullName.Contains("_GFMB") || !EHOHPEIGEMI()) && (!fileInfo.FullName.Contains("_GFPC") || EHOHPEIGEMI()))
					{
						string text2 = "Assets" + fileInfo.FullName.Replace("\\", "/").Replace(Application.dataPath, "");
						if (!dictionary2.ContainsKey(text2) && !Path.GetExtension(fileInfo.FullName).Equals(".png"))
						{
							list3.Add(text2);
							dictionary2.Add(text2, text2);
						}
					}
				}
				if (list3.Count > 0)
				{
					assetBundleBuildInfo.assetBundleName = empty + value.HLFNFBEGEGE;
					assetBundleBuildInfo.assetNames = list3.ToArray();
				}
			}
			if (assetBundleBuildInfo.assetNames != null && assetBundleBuildInfo.assetNames.Length != 0)
			{
				list.Add(assetBundleBuildInfo);
			}
		}
		foreach (KeyValuePair<string, List<string>> item2 in dictionary)
		{
			AssetBundleBuildInfo assetBundleBuildInfo2 = new AssetBundleBuildInfo();
			assetBundleBuildInfo2.assetBundleName = item2.Key;
			assetBundleBuildInfo2.assetNames = item2.Value.ToArray();
			list.Add(assetBundleBuildInfo2);
		}
		return list;
	}

	private static bool GLADHHIACBA(string EJPGHAJGCPP)
	{
		string[] kMNHKNCIDFC = KMNHKNCIDFC;
		for (int i = 0; i < kMNHKNCIDFC.Length; i++)
		{
			if (kMNHKNCIDFC[i].Equals(EJPGHAJGCPP))
			{
				return true;
			}
		}
		return false;
	}

	private static void LJFCDKBPJPA(List<string> JJJENKKEEBA)
	{
		HBIPCHACFPH.Clear();
		foreach (string item in JJJENKKEEBA)
		{
			string text = item;
			string text2 = text.Replace("/", "-");
			string text3 = ".*";
			foreach (KeyValuePair<string, string> item2 in BGPKEBHEIDF)
			{
				if (item.Contains(item2.Key))
				{
					text3 = item2.Value;
				}
			}
			BAAHGBBPNLA bAAHGBBPNLA = new BAAHGBBPNLA();
			bAAHGBBPNLA.OGJIJAEAKOI = text;
			bAAHGBBPNLA.HLFNFBEGEGE = text2 + ".ab";
			bAAHGBBPNLA.HLFNFBEGEGE = bAAHGBBPNLA.HLFNFBEGEGE.ToLower();
			bAAHGBBPNLA.LNDCBAJNKFI = "*" + text3;
			if (!HBIPCHACFPH.ContainsKey(bAAHGBBPNLA.HLFNFBEGEGE))
			{
				HBIPCHACFPH.Add(bAAHGBBPNLA.HLFNFBEGEGE, bAAHGBBPNLA);
			}
		}
	}
}
