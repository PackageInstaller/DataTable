using System;
using UnityEngine;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
[RequireComponent(typeof(Light))]
public class LightQualityController : MonoBehaviour
{
	[Flags]
	public enum PDHPGECMCHI
	{
		None = 0,
		All = -1,
		SuperHigh = 1,
		High = 2,
		Medium = 4,
		Low = 8,
		VeryLow = 0x10
	}

	[FormerlySerializedAs("setLevel")]
	public PDHPGECMCHI enabledQualityLevels = PDHPGECMCHI.All;

	[Tooltip("已完成Bake的Baked Light在Runtime关闭，不影响Mixed Light和已烘焙的Lightmap/Light Probe。")]
	public bool disableBakedLightAtRuntime;

	[Tooltip("参与草地 Light Color + Directional 的 Editor Bake；当前不改变 Runtime 灯光行为。")]
	public bool UseBakeLightColorDirectional;

	[JDIMOFDFJIA]
	[SerializeField]
	private MBHDLHCPHHN.HMKGEBEPHCC _qualitySettingsLevel;

	private Light JMAPHJBKHPE;

	private bool OJEPKFIPIAC;

	private void Awake()
	{
		JMAPHJBKHPE = GetComponent<Light>();
		OJEPKFIPIAC = JMAPHJBKHPE != null && JMAPHJBKHPE.enabled;
	}

	private void OnDisable()
	{
		MBHDLHCPHHN.BDEIBBJGCDE -= FJIBBCHMMND;
	}

	private void OnEnable()
	{
		MBHDLHCPHHN.BDEIBBJGCDE += FJIBBCHMMND;
		FJIBBCHMMND();
	}

	private void FJIBBCHMMND()
	{
		if (!(JMAPHJBKHPE == null))
		{
			_qualitySettingsLevel = MBHDLHCPHHN.BMCLCCNMKFE();
			JMAPHJBKHPE.enabled = OJEPKFIPIAC && HDCGIOPFIPO(_qualitySettingsLevel);
		}
	}

	public bool HDCGIOPFIPO(MBHDLHCPHHN.HMKGEBEPHCC JJDBINEHHEK)
	{
		Light component = GetComponent<Light>();
		if (component == null)
		{
			return false;
		}
		LightBakingOutput bakingOutput = component.bakingOutput;
		if (!disableBakedLightAtRuntime || !bakingOutput.isBaked || bakingOutput.lightmapBakeType != LightmapBakeType.Baked)
		{
			return ((uint)enabledQualityLevels & (uint)(1 << (int)JJDBINEHHEK)) != 0;
		}
		return false;
	}
}
