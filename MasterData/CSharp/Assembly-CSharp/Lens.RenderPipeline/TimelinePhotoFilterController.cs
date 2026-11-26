using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.RenderPipeline;

[ExecuteAlways]
public class TimelinePhotoFilterController : MonoBehaviour
{
	public enum PreFilter
	{
		BlackAndWhite,
		HighSatContr,
		LowSatContr,
		YellowingBlackWhite,
		YellowingPaper
	}

	public enum PreVignette
	{
		Preset1,
		Preset2
	}

	public enum FilterColor
	{
		Black,
		White
	}

	[SerializeField]
	public PostProcess2DFeatureSetting ppFilterSetting;

	public TimelineFilterProfile filterProfile;

	public bool filterEnable;

	public bool useFilterPreset = true;

	public PreFilter preFilter = PreFilter.YellowingPaper;

	[Range(0f, 1f)]
	public float preFilterIntensity = 1f;

	[Range(-1f, 1f)]
	public float temperature;

	[Range(-1f, 1f)]
	public float whitebalancetint;

	public bool vignetteEnable;

	public bool useVignettePreset = true;

	public int vignettePreset;

	[Range(0f, 1f)]
	public float vignetteIntensity;

	[Range(0f, 1f)]
	public float vignetteSmoothness = 0.5f;

	[Range(0f, 1f)]
	public float vignetteThreshold = 0.5f;

	public FilterColor vignetteColor;

	public bool scratchEnable;

	public bool useScratchPreset;

	public int scratchPreset;

	public FilterColor scratchColor;

	[Range(0f, 1f)]
	public float lineDensity = 0.07f;

	[Range(0f, 360f)]
	public float lineRotation;

	[Range(0f, 1f)]
	public float pointDensity = 0.01f;

	[Range(0f, 1f)]
	public float size = 0.01f;

	[Range(0f, 5f)]
	public float speed = 1.5f;

	[Range(0f, 1f)]
	public float strength = 0.7f;

	private void Start()
	{
		if (ppFilterSetting == null && TryGetComponent<FeatureSettings>(out var component))
		{
			foreach (FeatureSetting setting in component.runtimeProfile.settings)
			{
				if (setting as PostProcess2DFeatureSetting != null)
				{
					ppFilterSetting = setting as PostProcess2DFeatureSetting;
				}
			}
		}
		ResetProfile();
	}

	private void OnEnable()
	{
		if (!(ppFilterSetting == null) || !TryGetComponent<FeatureSettings>(out var component))
		{
			return;
		}
		foreach (FeatureSetting setting in component.runtimeProfile.settings)
		{
			if (setting as PostProcess2DFeatureSetting != null)
			{
				ppFilterSetting = setting as PostProcess2DFeatureSetting;
			}
		}
	}

	private void Update()
	{
		if (!ppFilterSetting)
		{
			return;
		}
		if (filterEnable)
		{
			if (useFilterPreset)
			{
				ppFilterSetting.temperature = 0f;
				ppFilterSetting.whiteBalanceTint = 0f;
				SetFilter((int)preFilter, preFilterIntensity);
			}
			else
			{
				ResetFilter();
				ppFilterSetting.temperature = temperature * 100f;
				ppFilterSetting.whiteBalanceTint = whitebalancetint * 100f;
			}
		}
		else
		{
			ResetFilter();
			ppFilterSetting.temperature = 0f;
			ppFilterSetting.whiteBalanceTint = 0f;
		}
		if (vignetteEnable)
		{
			if (vignetteColor == FilterColor.Black)
			{
				ppFilterSetting.vignetteColor = Color.black;
			}
			else
			{
				ppFilterSetting.vignetteColor = Color.white;
			}
			if (useVignettePreset)
			{
				SetVignette(vignettePreset);
			}
			else
			{
				ppFilterSetting.vignetteIntensity = vignetteIntensity;
				ppFilterSetting.vignetteSmoothness = vignetteSmoothness;
				ppFilterSetting.vignetteThreshold = vignetteThreshold;
			}
		}
		else
		{
			ppFilterSetting.vignetteIntensity = 0f;
		}
		if (scratchEnable)
		{
			ppFilterSetting.enableScratchNoise = true;
			if (scratchColor == FilterColor.Black)
			{
				ppFilterSetting.noiseColor = Color.black;
			}
			else
			{
				ppFilterSetting.noiseColor = Color.white;
			}
			if (useScratchPreset)
			{
				SetScratch(scratchPreset);
				return;
			}
			ppFilterSetting.density1 = lineDensity;
			ppFilterSetting.rotation = lineRotation;
			ppFilterSetting.density2 = pointDensity;
			ppFilterSetting.size = size;
			ppFilterSetting.speed = speed;
			ppFilterSetting.strength = strength;
		}
		else
		{
			ppFilterSetting.enableScratchNoise = false;
		}
	}

	public void SetVignette(int id)
	{
		if (id < filterProfile.vignetteOptions.Count)
		{
			VignetteOption vignetteOption = filterProfile.vignetteOptions.get_Item(id);
			ppFilterSetting.vignetteIntensity = vignetteOption.intensity;
			ppFilterSetting.vignetteSmoothness = vignetteOption.smoothness;
			ppFilterSetting.vignetteThreshold = vignetteOption.threshold;
		}
	}

	public void SetScratch(int id)
	{
		if (id < filterProfile.scratchOptions.Count)
		{
			ScratchOption scratchOption = filterProfile.scratchOptions.get_Item(id);
			ppFilterSetting.cellSizeX1 = scratchOption.cellSizeX1;
			ppFilterSetting.cellSizeY1 = scratchOption.cellSizeY1;
			ppFilterSetting.cellSizeX2 = scratchOption.cellSizeX2;
			ppFilterSetting.cellSizeY2 = scratchOption.cellSizeY2;
			ppFilterSetting.density1 = scratchOption.lineDensity;
			ppFilterSetting.rotation = scratchOption.lineRotation;
			ppFilterSetting.density2 = scratchOption.pointDensity;
			ppFilterSetting.size = scratchOption.size;
			ppFilterSetting.speed = scratchOption.speed;
			ppFilterSetting.strength = scratchOption.strength;
		}
	}

	public void SetFilter(int id, float intensity)
	{
		if (id < filterProfile.filterOptions.Count)
		{
			TimelineFilterOption timelineFilterOption = filterProfile.filterOptions.get_Item(id);
			ppFilterSetting.colorLookupTexture = timelineFilterOption.lutTex;
			ppFilterSetting.colorLookupContribution = intensity;
		}
	}

	public void ResetFilter()
	{
		ppFilterSetting.colorLookupTexture = null;
		ppFilterSetting.colorLookupContribution = 1f;
	}

	public void ResetProfile()
	{
		if ((bool)ppFilterSetting)
		{
			ppFilterSetting.temperature = 0f;
			ppFilterSetting.whiteBalanceTint = 0f;
			ppFilterSetting.vignetteIntensity = 0f;
			ppFilterSetting.vignetteColor = Color.black;
			ppFilterSetting.vignetteThreshold = 0.5f;
			ppFilterSetting.vignetteSmoothness = 0.2f;
			ppFilterSetting.colorLookupTexture = null;
		}
	}
}
