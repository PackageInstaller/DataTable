using UnityEngine;

[ExecuteAlways]
public class ImageGlitchController : MonoBehaviour
{
	[Header("Material Reference")]
	[SerializeField]
	private Material glitchMaterial;

	[SerializeField]
	private Animation glitchAnimation;

	[Header("RGB Split")]
	[SerializeField]
	[Range(0f, 0.1f)]
	private float rgbSplit = 0.01f;

	[SerializeField]
	[Range(0f, 10f)]
	private float rgbSplitSpeed = 1f;

	[Header("Scanlines")]
	[SerializeField]
	[Range(0f, 1f)]
	private float scanlineIntensity = 0.1f;

	[SerializeField]
	[Range(0f, 10f)]
	private float scanlineSpeed = 2f;

	[SerializeField]
	[Range(10f, 100f)]
	private int scanlineCount = 50;

	[Header("Screen Tear")]
	[SerializeField]
	[Range(0f, 0.1f)]
	private float tearIntensity = 0.01f;

	[SerializeField]
	[Range(0f, 10f)]
	private float tearSpeed = 1f;

	[Header("Scanline Jitter")]
	[SerializeField]
	[Range(0f, 0.1f)]
	private float jitterAmount = 0.01f;

	[SerializeField]
	[Range(0f, 1f)]
	private float jitterThreshold = 0.1f;

	[SerializeField]
	[Range(0.1f, 10f)]
	private float jitterGridSizeX = 1f;

	[SerializeField]
	[Range(0.1f, 10f)]
	private float jitterGridSizeY = 1f;

	[SerializeField]
	[Range(0f, 10f)]
	private float jitterSpeed = 1f;

	[Header("Line Block")]
	[SerializeField]
	[Range(0f, 10f)]
	private float lineBlockFrequency = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float lineBlockAmount = 0.1f;

	[SerializeField]
	private Vector2 lineBlockForward = new Vector2(0f, 1f);

	[SerializeField]
	[Range(0f, 1f)]
	private float lineBlockOffset = 0.1f;

	[SerializeField]
	[Range(0.1f, 5f)]
	private float lineBlockLinesWidth = 1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float lineBlockAlpha;

	[Header("Image Block")]
	[SerializeField]
	[Range(0f, 1f)]
	private float imageBlockOffset = 0.1f;

	[SerializeField]
	[Range(0f, 1f)]
	private float imageBlockFade = 0.1f;

	[SerializeField]
	[Range(1f, 100f)]
	private int blockLayer1U = 20;

	[SerializeField]
	[Range(1f, 100f)]
	private int blockLayer1V = 20;

	[SerializeField]
	[Range(1f, 100f)]
	private int blockLayer2U = 15;

	[SerializeField]
	[Range(1f, 100f)]
	private int blockLayer2V = 15;

	[SerializeField]
	[Range(0f, 1f)]
	private float rgbSplitIndensity = 0.1f;

	[SerializeField]
	[Range(0f, 10f)]
	private float blockLayer1Indensity = 1f;

	[SerializeField]
	[Range(0f, 10f)]
	private float blockLayer2Indensity = 1f;

	[Header("Color Shift")]
	[SerializeField]
	[Range(-1f, 1f)]
	private float saturationShift;

	[SerializeField]
	[Range(-1f, 1f)]
	private float brightnessShift;

	[Header("Time Control")]
	[SerializeField]
	private bool enableTimeControl = true;

	private readonly int TimeControlID = Shader.PropertyToID("_TIME_CONTROL");

	private readonly int RGBSplitID = Shader.PropertyToID("_RGBSplit");

	private readonly int RGBSplitSpeedID = Shader.PropertyToID("_RGBSplitSpeed");

	private readonly int LineBlockAlphaID = Shader.PropertyToID("_LineBlockAlpha");

	private readonly int ScanlineIntensityID = Shader.PropertyToID("_ScanlineIntensity");

	private readonly int ScanlineSpeedID = Shader.PropertyToID("_ScanlineSpeed");

	private readonly int ScanlineCountID = Shader.PropertyToID("_ScanlineCount");

	private readonly int TearIntensityID = Shader.PropertyToID("_TearIntensity");

	private readonly int TearSpeedID = Shader.PropertyToID("_TearSpeed");

	private readonly int JitterAmountID = Shader.PropertyToID("_JitterAmount");

	private readonly int JitterThresholdID = Shader.PropertyToID("_JitterThreshold");

	private readonly int JitterGridSizeXID = Shader.PropertyToID("_JitterGridSizeX");

	private readonly int JitterGridSizeYID = Shader.PropertyToID("_JitterGridSizeY");

	private readonly int JitterSpeedID = Shader.PropertyToID("_JitterSpeed");

	private readonly int LineBlockFrequencyID = Shader.PropertyToID("_LineBlockFrequency");

	private readonly int LineBlockAmountID = Shader.PropertyToID("_LineBlockAmount");

	private readonly int LineBlockForwardID = Shader.PropertyToID("_LineBlockForward");

	private readonly int LineBlockOffsetID = Shader.PropertyToID("_LineBlockOffset");

	private readonly int LineBlockLinesWidthID = Shader.PropertyToID("_LineBlockLinesWidth");

	private readonly int ImageBlockOffsetID = Shader.PropertyToID("_ImageBlockOffset");

	private readonly int ImageBlockFadeID = Shader.PropertyToID("_ImageBlockFade");

	private readonly int BlockLayer1UID = Shader.PropertyToID("_BlockLayer1_U");

	private readonly int BlockLayer1VID = Shader.PropertyToID("_BlockLayer1_V");

	private readonly int BlockLayer2UID = Shader.PropertyToID("_BlockLayer2_U");

	private readonly int BlockLayer2VID = Shader.PropertyToID("_BlockLayer2_V");

	private readonly int RGBSplitIndensityID = Shader.PropertyToID("_RGBSplit_Indensity");

	private readonly int BlockLayer1IndensityID = Shader.PropertyToID("_BlockLayer1_Indensity");

	private readonly int BlockLayer2IndensityID = Shader.PropertyToID("_BlockLayer2_Indensity");

	private readonly int SaturationShiftID = Shader.PropertyToID("_SaturationShift");

	private readonly int BrightnessShiftID = Shader.PropertyToID("_BrightnessShift");

	private bool _cachedTimeControl;

	private float _cachedRGBSplit;

	private float _cachedRGBSplitSpeed;

	private float _cachedlineBlockAlpha;

	private float _cachedScanlineIntensity;

	private float _cachedScanlineSpeed;

	private int _cachedScanlineCount;

	private float _cachedTearIntensity;

	private float _cachedTearSpeed;

	private float _cachedJitterAmount;

	private float _cachedJitterThreshold;

	private float _cachedJitterGridSizeX;

	private float _cachedJitterGridSizeY;

	private float _cachedJitterSpeed;

	private float _cachedLineBlockFrequency;

	private float _cachedLineBlockAmount;

	private float _cachedLineBlockOffset;

	private float _cachedLineBlockLinesWidth;

	private Vector2 _cachedLineBlockForward;

	private float _cachedImageBlockOffset;

	private float _cachedImageBlockFade;

	private int _cachedBlockLayer1U;

	private int _cachedBlockLayer1V;

	private int _cachedBlockLayer2U;

	private int _cachedBlockLayer2V;

	private float _cachedRGBSplitIndensity;

	private float _cachedBlockLayer1Indensity;

	private float _cachedBlockLayer2Indensity;

	private float _cachedSaturationShift;

	private float _cachedBrightnessShift;

	[ContextMenu("Play Animation")]
	public void PlayAnimation()
	{
		if (glitchAnimation != null)
		{
			glitchAnimation.Play();
		}
	}

	private void Start()
	{
		if (glitchMaterial == null)
		{
			Debug.LogWarning("ImageGlitchController: No material assigned!");
			return;
		}
		CacheCurrentValues();
		ApplyAllParameters();
	}

	private void Update()
	{
		if (!(glitchMaterial == null) && HasParameterChanged())
		{
			ApplyAllParameters();
			CacheCurrentValues();
		}
	}

	private void CacheCurrentValues()
	{
		_cachedTimeControl = enableTimeControl;
		_cachedRGBSplit = rgbSplit;
		_cachedRGBSplitSpeed = rgbSplitSpeed;
		_cachedlineBlockAlpha = lineBlockAlpha;
		_cachedScanlineIntensity = scanlineIntensity;
		_cachedScanlineSpeed = scanlineSpeed;
		_cachedScanlineCount = scanlineCount;
		_cachedTearIntensity = tearIntensity;
		_cachedTearSpeed = tearSpeed;
		_cachedJitterAmount = jitterAmount;
		_cachedJitterThreshold = jitterThreshold;
		_cachedJitterGridSizeX = jitterGridSizeX;
		_cachedJitterGridSizeY = jitterGridSizeY;
		_cachedJitterSpeed = jitterSpeed;
		_cachedLineBlockFrequency = lineBlockFrequency;
		_cachedLineBlockAmount = lineBlockAmount;
		_cachedLineBlockOffset = lineBlockOffset;
		_cachedLineBlockLinesWidth = lineBlockLinesWidth;
		_cachedLineBlockForward = lineBlockForward;
		_cachedImageBlockOffset = imageBlockOffset;
		_cachedImageBlockFade = imageBlockFade;
		_cachedBlockLayer1U = blockLayer1U;
		_cachedBlockLayer1V = blockLayer1V;
		_cachedBlockLayer2U = blockLayer2U;
		_cachedBlockLayer2V = blockLayer2V;
		_cachedRGBSplitIndensity = rgbSplitIndensity;
		_cachedBlockLayer1Indensity = blockLayer1Indensity;
		_cachedBlockLayer2Indensity = blockLayer2Indensity;
		_cachedSaturationShift = saturationShift;
		_cachedBrightnessShift = brightnessShift;
	}

	private bool HasParameterChanged()
	{
		if (_cachedTimeControl == enableTimeControl && _cachedRGBSplit == rgbSplit && _cachedRGBSplitSpeed == rgbSplitSpeed && _cachedlineBlockAlpha == lineBlockAlpha && _cachedScanlineIntensity == scanlineIntensity && _cachedScanlineSpeed == scanlineSpeed && _cachedScanlineCount == scanlineCount && _cachedTearIntensity == tearIntensity && _cachedTearSpeed == tearSpeed && _cachedJitterAmount == jitterAmount && _cachedJitterThreshold == jitterThreshold && _cachedJitterGridSizeX == jitterGridSizeX && _cachedJitterGridSizeY == jitterGridSizeY && _cachedJitterSpeed == jitterSpeed && _cachedLineBlockFrequency == lineBlockFrequency && _cachedLineBlockAmount == lineBlockAmount && _cachedLineBlockOffset == lineBlockOffset && _cachedLineBlockLinesWidth == lineBlockLinesWidth && !(_cachedLineBlockForward != lineBlockForward) && _cachedImageBlockOffset == imageBlockOffset && _cachedImageBlockFade == imageBlockFade && _cachedBlockLayer1U == blockLayer1U && _cachedBlockLayer1V == blockLayer1V && _cachedBlockLayer2U == blockLayer2U && _cachedBlockLayer2V == blockLayer2V && _cachedRGBSplitIndensity == rgbSplitIndensity && _cachedBlockLayer1Indensity == blockLayer1Indensity && _cachedBlockLayer2Indensity == blockLayer2Indensity && _cachedSaturationShift == saturationShift)
		{
			return _cachedBrightnessShift != brightnessShift;
		}
		return true;
	}

	private void ApplyAllParameters()
	{
		if (enableTimeControl)
		{
			glitchMaterial.EnableKeyword("_TIME_CONTROL");
		}
		else
		{
			glitchMaterial.DisableKeyword("_TIME_CONTROL");
		}
		glitchMaterial.SetFloat(RGBSplitID, rgbSplit);
		glitchMaterial.SetFloat(RGBSplitSpeedID, rgbSplitSpeed);
		glitchMaterial.SetFloat(LineBlockAlphaID, lineBlockAlpha);
		glitchMaterial.SetFloat(ScanlineIntensityID, scanlineIntensity);
		glitchMaterial.SetFloat(ScanlineSpeedID, scanlineSpeed);
		glitchMaterial.SetInt(ScanlineCountID, scanlineCount);
		glitchMaterial.SetFloat(TearIntensityID, tearIntensity);
		glitchMaterial.SetFloat(TearSpeedID, tearSpeed);
		glitchMaterial.SetFloat(JitterAmountID, jitterAmount);
		glitchMaterial.SetFloat(JitterThresholdID, jitterThreshold);
		glitchMaterial.SetFloat(JitterGridSizeXID, jitterGridSizeX);
		glitchMaterial.SetFloat(JitterGridSizeYID, jitterGridSizeY);
		glitchMaterial.SetFloat(JitterSpeedID, jitterSpeed);
		glitchMaterial.SetFloat(LineBlockFrequencyID, lineBlockFrequency);
		glitchMaterial.SetFloat(LineBlockAmountID, lineBlockAmount);
		glitchMaterial.SetVector(LineBlockForwardID, lineBlockForward);
		glitchMaterial.SetFloat(LineBlockOffsetID, lineBlockOffset);
		glitchMaterial.SetFloat(LineBlockLinesWidthID, lineBlockLinesWidth);
		glitchMaterial.SetFloat(ImageBlockOffsetID, imageBlockOffset);
		glitchMaterial.SetFloat(ImageBlockFadeID, imageBlockFade);
		glitchMaterial.SetInt(BlockLayer1UID, blockLayer1U);
		glitchMaterial.SetInt(BlockLayer1VID, blockLayer1V);
		glitchMaterial.SetInt(BlockLayer2UID, blockLayer2U);
		glitchMaterial.SetInt(BlockLayer2VID, blockLayer2V);
		glitchMaterial.SetFloat(RGBSplitIndensityID, rgbSplitIndensity);
		glitchMaterial.SetFloat(BlockLayer1IndensityID, blockLayer1Indensity);
		glitchMaterial.SetFloat(BlockLayer2IndensityID, blockLayer2Indensity);
		glitchMaterial.SetFloat(SaturationShiftID, saturationShift);
		glitchMaterial.SetFloat(BrightnessShiftID, brightnessShift);
	}

	public void SetMaterial(Material material)
	{
		glitchMaterial = material;
		if (glitchMaterial != null)
		{
			CacheCurrentValues();
			ApplyAllParameters();
		}
	}

	public Material GetMaterial()
	{
		return glitchMaterial;
	}

	public void ForceUpdate()
	{
		if (glitchMaterial != null)
		{
			ApplyAllParameters();
		}
	}
}
