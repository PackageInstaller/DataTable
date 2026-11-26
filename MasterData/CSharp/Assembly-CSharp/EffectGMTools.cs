using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

[ExecuteAlways]
public class EffectGMTools : MonoBehaviour
{
	public enum EffectGraphicsQuality
	{
		Low,
		Medium,
		High,
		Ultra
	}

	public static EffectGraphicsQuality m_effectGraphicsQuality;

	private EffectLODTool m_EffectLodTool;

	private EffectLODTool.LodPrefab _lodPrefab;

	public static bool onlyLowLod = false;

	public static bool SceneEffectLodShowOnlyLow = false;

	public static bool EffectQualitySettings_Mid = true;

	public static bool EffectQualitySettings_High = true;

	public static bool EffectQualitySettings_Mid_Destroy = true;

	public static bool EffectQualitySettings_High_Destroy = true;

	public static bool EffectQualitySettings_Perfect = true;

	public static bool ShowAllSkillEffectLod = false;

	public static bool m_SkillLevelVisibility = false;

	public bool toggle = true;

	public static EffectGraphicsQuality SceneEffectMaxGrade => m_effectGraphicsQuality;

	private void Start()
	{
	}
}
