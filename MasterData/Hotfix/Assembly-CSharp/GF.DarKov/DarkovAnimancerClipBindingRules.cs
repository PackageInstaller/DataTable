using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Serialization;

namespace GF.DarKov;

[CreateAssetMenu(fileName = "animancer_clip_binding_rules", menuName = "ScriptableObject/暗区/Animancer/动画片段绑定规则")]
public sealed class DarkovAnimancerClipBindingRules : ScriptableObject
{
	[Serializable]
	public sealed class ClipSuffixRule
	{
		[FormerlySerializedAs("Tag")]
		[DOKOAAAIIAJ("动画标签")]
		[Tooltip("Animancer 配置中的动画标签。")]
		public string tag;

		[FormerlySerializedAs("Suffix")]
		[DOKOAAAIIAJ("动画片段后缀")]
		[Tooltip("会填入动画片段命名格式的 {Suffix}。")]
		public string suffix;

		public ClipSuffixRule(string LCHEENAAGGA, string NGKJKFEJOLI)
		{
			tag = LCHEENAAGGA;
			suffix = NGKJKFEJOLI;
		}
	}

	[Serializable]
	public sealed class IndexedClipSuffixRule
	{
		[Tooltip("Animancer 配置中的动画标签。")]
		[DOKOAAAIIAJ("动画标签")]
		[FormerlySerializedAs("Tag")]
		public string tag;

		[FormerlySerializedAs("Index")]
		[Tooltip("_Animations 或 _Others 中的元素索引，从 0 开始。")]
		[DOKOAAAIIAJ("动画片段索引")]
		public int index;

		[FormerlySerializedAs("Suffix")]
		[DOKOAAAIIAJ("动画片段后缀")]
		[Tooltip("会填入动画片段命名格式的 {Suffix}。")]
		public string suffix;

		public IndexedClipSuffixRule(string LCHEENAAGGA, int JFDBEBMJNEE, string NGKJKFEJOLI)
		{
			tag = LCHEENAAGGA;
			index = JFDBEBMJNEE;
			suffix = NGKJKFEJOLI;
		}
	}

	[Serializable]
	public sealed class ClipAliasRule
	{
		[FormerlySerializedAs("Mode")]
		[DOKOAAAIIAJ("匹配模式")]
		[Tooltip("决定匹配内容如何匹配原始动画片段名。")]
		public DKMLDLNLAFN mode;

		[Tooltip("用于匹配原始动画片段名的字符串或正则表达式。")]
		[DOKOAAAIIAJ("匹配内容")]
		[FormerlySerializedAs("Pattern")]
		public string pattern;

		[Tooltip("匹配成功后替换成的内容。允许为空，例如去掉 c_ 前缀。")]
		[DOKOAAAIIAJ("替换内容")]
		[FormerlySerializedAs("Replacement")]
		public string replacement;

		public ClipAliasRule(DKMLDLNLAFN GDOKHMHOCKH, string DMIMCAFFDKF, string ONOAFDMOCJJ)
		{
			mode = GDOKHMHOCKH;
			pattern = DMIMCAFFDKF;
			replacement = ONOAFDMOCJJ;
		}

		public string KHHAIAPMDAF(string MCIGEDGMPKK)
		{
			if (string.IsNullOrEmpty(MCIGEDGMPKK) || string.IsNullOrEmpty(pattern))
			{
				return string.Empty;
			}
			string text = replacement ?? string.Empty;
			switch (mode)
			{
			case DKMLDLNLAFN.StartsWith:
				if (!MCIGEDGMPKK.StartsWith(pattern, StringComparison.Ordinal))
				{
					return string.Empty;
				}
				return text + MCIGEDGMPKK.Substring(pattern.Length);
			case DKMLDLNLAFN.EndsWith:
				if (!MCIGEDGMPKK.EndsWith(pattern, StringComparison.Ordinal))
				{
					return string.Empty;
				}
				return MCIGEDGMPKK.Substring(0, MCIGEDGMPKK.Length - pattern.Length) + text;
			case DKMLDLNLAFN.Contains:
				if (!MCIGEDGMPKK.Contains(pattern))
				{
					return string.Empty;
				}
				return MCIGEDGMPKK.Replace(pattern, text);
			case DKMLDLNLAFN.Regex:
				if (!Regex.IsMatch(MCIGEDGMPKK, pattern))
				{
					return string.Empty;
				}
				return Regex.Replace(MCIGEDGMPKK, pattern, text);
			default:
				return string.Empty;
			}
		}
	}

	public enum DKMLDLNLAFN
	{
		[DOKOAAAIIAJ("包含匹配")]
		Contains,
		[DOKOAAAIIAJ("开头匹配")]
		StartsWith,
		[DOKOAAAIIAJ("结尾匹配")]
		EndsWith,
		[DOKOAAAIIAJ("正则匹配")]
		Regex
	}

	[FormerlySerializedAs("_clipNameFormat")]
	[Tooltip("用于把角色名和动画片段后缀拼成最终动画片段名。可用占位符：{Name}、{Suffix}。")]
	[DOKOAAAIIAJ("动画片段命名格式")]
	[SerializeField]
	private string clipNameFormat = "c_{Name}_DZ_{Suffix}";

	[Tooltip("目标动画片段和所有别名都找不到时，是否回退绑定到待机动画片段。")]
	[SerializeField]
	[FormerlySerializedAs("_enableIdleFallback")]
	[DOKOAAAIIAJ("启用待机兜底")]
	private bool enableIdleFallback = true;

	[FormerlySerializedAs("_idleSuffix")]
	[SerializeField]
	[Tooltip("待机兜底使用的动画片段后缀，会通过动画片段命名格式生成完整动画片段名。")]
	[DOKOAAAIIAJ("待机后缀")]
	private string idleSuffix = "Idle";

	[FormerlySerializedAs("_enableEnemyLegacyNameAlias")]
	[DOKOAAAIIAJ("启用敌人旧命名别名")]
	[SerializeField]
	[Tooltip("启用后会额外尝试敌人旧命名格式，例如 c_FB_xxx_DZ_Idle -> FB_xxx_Idle。")]
	private bool enableEnemyLegacyNameAlias;

	[FormerlySerializedAs("_clipRules")]
	[DOKOAAAIIAJ("单动画片段规则")]
	[Tooltip("用于 _Clip 字段：动画标签 -> 动画片段后缀。")]
	[Header("单动画片段绑定规则")]
	[SerializeField]
	private List<ClipSuffixRule> clipRules = new List<ClipSuffixRule>();

	[DOKOAAAIIAJ("索引动画片段规则")]
	[FormerlySerializedAs("_indexedClipRules")]
	[Header("多动画片段 / 混合树绑定规则")]
	[SerializeField]
	[Tooltip("用于 _Animations 或 _Others：动画标签 + 索引 -> 动画片段后缀。")]
	private List<IndexedClipSuffixRule> indexedClipRules = new List<IndexedClipSuffixRule>();

	[SerializeField]
	[FormerlySerializedAs("_aliasRules")]
	[Header("动画片段别名规则")]
	[Tooltip("目标动画片段不存在时，按这些规则生成候选别名继续查找。")]
	[DOKOAAAIIAJ("别名规则")]
	private List<ClipAliasRule> aliasRules = new List<ClipAliasRule>();

	public bool EnableIdleFallback => enableIdleFallback;

	public static DarkovAnimancerClipBindingRules EPBGECLOGCC(bool LMCLLHKLKJH, bool OKFBFPAAKIN)
	{
		DarkovAnimancerClipBindingRules darkovAnimancerClipBindingRules = ScriptableObject.CreateInstance<DarkovAnimancerClipBindingRules>();
		darkovAnimancerClipBindingRules.enableEnemyLegacyNameAlias = LMCLLHKLKJH;
		darkovAnimancerClipBindingRules.clipRules = new List<ClipSuffixRule>();
		darkovAnimancerClipBindingRules.indexedClipRules = new List<IndexedClipSuffixRule>();
		darkovAnimancerClipBindingRules.aliasRules = new List<ClipAliasRule>();
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Idle", "Idle");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Rotate", "Idle");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Aim", "Aim");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Fire", OKFBFPAAKIN ? "Attack" : "Fire");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Rolling", "Roll");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Roll2Idle", "RollToIdle");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Roll2Walk", "RollToWalk");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("RoleToWalkEx", "RollToWalk");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("RunStart", "Run_Start");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Running", "Run");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("RunStop", "Run_End");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("NormalWalk", "Walk_F");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("SlowlyWalk", OKFBFPAAKIN ? "Walk_F" : "Slowly_F");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("HipWalk", "WaistWalk_F");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("AimStart", "Aim_Start");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("AimStop", "Aim_End");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("FireLoop", "Fire_2");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Die", "Die");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Stun", "Stun");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Dodge", "Fly");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("DieFly", "Fly_Die");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("FlyStart", "Fly_Start");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("FlyLoop", "Fly_Loop");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("FlyStop", "Fly_End");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("ThrowStart", "Throw_Start");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("ThrowLoop", "Throw_Loop");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("ThrowStop", "Throw_End");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("ThrowCancel", "Cancel_End");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Reload", "Reload");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Magazine", "Reload");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("Skill", "NormalSkill");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("FallStart", "Fall_Start");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("FallLoop", "Fall_Loop");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("FallEnd", "Fall_End");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("EnergyStart", "Energy_Start");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("EnergyLoop", "Energy_Loop");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("EnergyStop", "Energy_End");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("HealStart", "Heal_Start");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("HealLoop", "Heal_Loop");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("HealStop", "Heal_End");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("InteractStart", "Interaction_Start");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("InteractLoop", "Interaction_Loop");
		darkovAnimancerClipBindingRules.AENNBOJDFPH("InteractStop", "Interaction_End");
		darkovAnimancerClipBindingRules.PCANGJPMGIN("Rotate", "TurnL_180", "TurnL_90", "Idle", "TurnR_90", "TurnR_180");
		darkovAnimancerClipBindingRules.PCANGJPMGIN("NormalWalk", (!OKFBFPAAKIN) ? new string[8] { "Walk_F", "Walk_B", "Walk_R", "Walk_L", "Walk_FR", "Walk_BR", "Walk_BL", "Walk_FL" } : new string[1] { "Walk_F" });
		darkovAnimancerClipBindingRules.PCANGJPMGIN("SlowlyWalk", (!OKFBFPAAKIN) ? new string[8] { "Slowly_F", "Slowly_B", "Slowly_R", "Slowly_L", "Slowly_FR", "Slowly_BR", "Slowly_BL", "Slowly_FL" } : new string[1] { "Walk_F" });
		darkovAnimancerClipBindingRules.PCANGJPMGIN("HipWalk", "WaistWalk_F", "WaistWalk_B", "WaistWalk_R", "WaistWalk_L", "WaistWalk_FR", "WaistWalk_BR", "WaistWalk_BL", "WaistWalk_FL");
		darkovAnimancerClipBindingRules.PCANGJPMGIN("Roll2Walk", "Walk_F");
		darkovAnimancerClipBindingRules.PCANGJPMGIN("RoleToWalkEx", "Walk_F");
		darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.Contains, "_Fly_Die", "_DieFly");
		darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.Contains, "_DieFly", "_Fly_Die");
		darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.Contains, "_Fly_Loop", "_Fly");
		darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.EndsWith, "_Fire_2", "_Fire_Long");
		if (LMCLLHKLKJH)
		{
			darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.StartsWith, "c_", string.Empty);
			darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.Contains, "_Aim_Start", "_AimStart");
			darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.Contains, "_Aim_End", "_AimStop");
			darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.Contains, "_Reload", "_Magazine");
			darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.Contains, "_Slowly_", "_SlowWalk_");
			darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.Regex, "_Turn[LR]_90$", "_Turn_90");
			darkovAnimancerClipBindingRules.OHNNGNAIFNF(DKMLDLNLAFN.Regex, "_Turn[LR]_180$", "_Turn_180");
		}
		return darkovAnimancerClipBindingRules;
	}

	public bool ALCCPFDEELC(string EEOJANDGDGI, out string MCIGEDGMPKK)
	{
		MCIGEDGMPKK = string.Empty;
		if (!enableIdleFallback || string.IsNullOrEmpty(idleSuffix))
		{
			return false;
		}
		MCIGEDGMPKK = PDOEPEAMKAC(EEOJANDGDGI, idleSuffix);
		return !string.IsNullOrEmpty(MCIGEDGMPKK);
	}

	private static string DAENBKCCPNH(string MCIGEDGMPKK, string EEOJANDGDGI)
	{
		if (string.IsNullOrEmpty(MCIGEDGMPKK) || string.IsNullOrEmpty(EEOJANDGDGI))
		{
			return string.Empty;
		}
		string text = "c_" + EEOJANDGDGI + "_DZ_";
		if (MCIGEDGMPKK.StartsWith(text, StringComparison.Ordinal))
		{
			return EEOJANDGDGI + "_" + MCIGEDGMPKK.Substring(text.Length);
		}
		text = EEOJANDGDGI + "_DZ_";
		if (MCIGEDGMPKK.StartsWith(text, StringComparison.Ordinal))
		{
			return EEOJANDGDGI + "_" + MCIGEDGMPKK.Substring(text.Length);
		}
		return string.Empty;
	}

	private string PDOEPEAMKAC(string EEOJANDGDGI, string NGKJKFEJOLI)
	{
		return (clipNameFormat ?? string.Empty).Replace("{Name}", EEOJANDGDGI ?? string.Empty).Replace("{Suffix}", NGKJKFEJOLI ?? string.Empty);
	}

	private bool DMBDNDEFBPO(string LCHEENAAGGA, int CIAMDKNHGMA, out string NGKJKFEJOLI)
	{
		NGKJKFEJOLI = string.Empty;
		if (CIAMDKNHGMA >= 0)
		{
			for (int i = 0; i < indexedClipRules.Count; i++)
			{
				IndexedClipSuffixRule indexedClipSuffixRule = indexedClipRules.get_Item(i);
				if (indexedClipSuffixRule.index == CIAMDKNHGMA && string.Equals(indexedClipSuffixRule.tag, LCHEENAAGGA, StringComparison.Ordinal))
				{
					NGKJKFEJOLI = indexedClipSuffixRule.suffix;
					return !string.IsNullOrEmpty(NGKJKFEJOLI);
				}
			}
			return false;
		}
		for (int j = 0; j < clipRules.Count; j++)
		{
			ClipSuffixRule clipSuffixRule = clipRules.get_Item(j);
			if (string.Equals(clipSuffixRule.tag, LCHEENAAGGA, StringComparison.Ordinal))
			{
				NGKJKFEJOLI = clipSuffixRule.suffix;
				return !string.IsNullOrEmpty(NGKJKFEJOLI);
			}
		}
		return false;
	}

	public List<string> HFGIANJAGCO(string MCIGEDGMPKK, string EEOJANDGDGI)
	{
		List<string> list = new List<string>();
		PBHJIBFCHCG(MCIGEDGMPKK, list);
		if (enableEnemyLegacyNameAlias)
		{
			string text = DAENBKCCPNH(MCIGEDGMPKK, EEOJANDGDGI);
			if (!string.IsNullOrEmpty(text))
			{
				OHNNGNAIFNF(list, text, MCIGEDGMPKK);
				PBHJIBFCHCG(text, list);
			}
		}
		return list;
	}

	public bool HINMDACJOMN(string LCHEENAAGGA, int CIAMDKNHGMA)
	{
		string NGKJKFEJOLI;
		return DMBDNDEFBPO(LCHEENAAGGA, CIAMDKNHGMA, out NGKJKFEJOLI);
	}

	public bool JAOOFHHADIH(string LCHEENAAGGA, int CIAMDKNHGMA, string EEOJANDGDGI, out string MCIGEDGMPKK)
	{
		MCIGEDGMPKK = string.Empty;
		if (!DMBDNDEFBPO(LCHEENAAGGA, CIAMDKNHGMA, out var NGKJKFEJOLI))
		{
			return false;
		}
		MCIGEDGMPKK = PDOEPEAMKAC(EEOJANDGDGI, NGKJKFEJOLI);
		return !string.IsNullOrEmpty(MCIGEDGMPKK);
	}

	private void PCANGJPMGIN(string LCHEENAAGGA, params string[] EBBGIKPPIGG)
	{
		for (int i = 0; i < EBBGIKPPIGG.Length; i++)
		{
			indexedClipRules.Add(new IndexedClipSuffixRule(LCHEENAAGGA, i, EBBGIKPPIGG[i]));
		}
	}

	public void EBFHKIPFMOF(string AIAFJJENNMK, List<string> DACMBFDOEOK)
	{
		if (string.IsNullOrEmpty(clipNameFormat) || !clipNameFormat.Contains("{Name}") || !clipNameFormat.Contains("{Suffix}"))
		{
			DACMBFDOEOK.Add("Clip 绑定规则格式无效，必须包含 {Name} 和 {Suffix}：" + AIAFJJENNMK);
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (ClipSuffixRule clipRule in clipRules)
		{
			if (string.IsNullOrEmpty(clipRule.tag) || string.IsNullOrEmpty(clipRule.suffix))
			{
				DACMBFDOEOK.Add("Clip 绑定规则存在空 Tag 或空 Suffix：" + AIAFJJENNMK);
			}
			else if (!hashSet.Add(clipRule.tag))
			{
				DACMBFDOEOK.Add("Clip 绑定规则 Tag 重复：" + clipRule.tag + " (" + AIAFJJENNMK + ")");
			}
		}
		hashSet.Clear();
		foreach (IndexedClipSuffixRule indexedClipRule in indexedClipRules)
		{
			if (string.IsNullOrEmpty(indexedClipRule.tag) || indexedClipRule.index < 0 || string.IsNullOrEmpty(indexedClipRule.suffix))
			{
				DACMBFDOEOK.Add("Indexed Clip 绑定规则存在空 Tag、非法 Index 或空 Suffix：" + AIAFJJENNMK);
				continue;
			}
			string item = indexedClipRule.tag + "#" + indexedClipRule.index;
			if (!hashSet.Add(item))
			{
				DACMBFDOEOK.Add($"Indexed Clip 绑定规则重复：{indexedClipRule.tag}[{indexedClipRule.index}] ({AIAFJJENNMK})");
			}
		}
		foreach (ClipAliasRule aliasRule in aliasRules)
		{
			if (string.IsNullOrEmpty(aliasRule.pattern))
			{
				DACMBFDOEOK.Add("Clip Alias 规则存在空 Pattern：" + AIAFJJENNMK);
			}
		}
	}

	private void OHNNGNAIFNF(DKMLDLNLAFN GDOKHMHOCKH, string DMIMCAFFDKF, string ONOAFDMOCJJ)
	{
		aliasRules.Add(new ClipAliasRule(GDOKHMHOCKH, DMIMCAFFDKF, ONOAFDMOCJJ));
	}

	public string CICOBBAKCML(string LCHEENAAGGA, int CIAMDKNHGMA)
	{
		if (CIAMDKNHGMA >= 0)
		{
			return $"{LCHEENAAGGA}[{CIAMDKNHGMA}]";
		}
		return LCHEENAAGGA;
	}

	private static void OHNNGNAIFNF(List<string> DAGGIPCAIAD, string MBIJMFNDGJF, string PBBABJCHNCF)
	{
		if (!string.IsNullOrEmpty(MBIJMFNDGJF) && !string.Equals(MBIJMFNDGJF, PBBABJCHNCF, StringComparison.Ordinal) && !DAGGIPCAIAD.Contains(MBIJMFNDGJF))
		{
			DAGGIPCAIAD.Add(MBIJMFNDGJF);
		}
	}

	private void PBHJIBFCHCG(string MCIGEDGMPKK, List<string> DAGGIPCAIAD)
	{
		foreach (ClipAliasRule aliasRule in aliasRules)
		{
			string mBIJMFNDGJF = aliasRule.KHHAIAPMDAF(MCIGEDGMPKK);
			OHNNGNAIFNF(DAGGIPCAIAD, mBIJMFNDGJF, MCIGEDGMPKK);
		}
	}

	private void AENNBOJDFPH(string LCHEENAAGGA, string NGKJKFEJOLI)
	{
		clipRules.Add(new ClipSuffixRule(LCHEENAAGGA, NGKJKFEJOLI));
	}
}
