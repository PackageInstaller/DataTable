using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing-NPR/ScreenScan")]
public class ScreenScanItem : VolumeComponent, IPostProcessComponent
{
	[Tooltip("扫描模式")]
	public BoolParameter textureMode = new BoolParameter(value: false);

	[Tooltip("扫描带形状纹理")]
	public TextureParameter shapeTexture = new TextureParameter(null);

	[Tooltip("扫描贴图纹理mesh宽度")]
	public FloatParameter shapeMeshWidth = new FloatParameter(70f);

	[Tooltip("屏幕法线方向过度")]
	public ClampedFloatParameter smoothness = new ClampedFloatParameter(0.5f, 0f, 0.99f);

	[Tooltip("扫描起点世界坐标")]
	public Vector3Parameter center = new Vector3Parameter(new Vector3(0f, 0f, 0f));

	[Tooltip("扫描速度")]
	public ClampedFloatParameter scanSpeed = new ClampedFloatParameter(1f, 0f, 10f);

	[Tooltip("扫描範圍")]
	public FloatParameter scanRange = new FloatParameter(0f);

	[Tooltip("扫描宽度")]
	public FloatParameter scanRangeWidth = new FloatParameter(2f);

	[Tooltip("扫描宽度2")]
	public FloatParameter scanRangeWidth2 = new FloatParameter(1f);

	[Tooltip("扫描线间距")]
	public FloatParameter scanSpacing = new FloatParameter(0.48f);

	[Tooltip("扫描线宽度")]
	public FloatParameter scanWidth = new FloatParameter(0.02f);

	[Tooltip("扫描线X轴颜色")]
	public ColorParameter colorX = new ColorParameter(Color.red, hdr: true, showAlpha: false, showEyeDropper: true);

	[Tooltip("扫描线Y轴颜色")]
	public ColorParameter colorY = new ColorParameter(new Color(0f, 0.6603774f, 0.6603774f), hdr: true, showAlpha: false, showEyeDropper: true);

	[Tooltip("扫描线Z轴颜色")]
	public ColorParameter colorZ = new ColorParameter(new Color(0f, 0.6603774f, 0.6603774f), hdr: true, showAlpha: false, showEyeDropper: true);

	[Tooltip("扫描线边界颜色")]
	public ColorParameter colorEdge = new ColorParameter(new Color(0f, 0.6603774f, 0.6603774f), hdr: true, showAlpha: false, showEyeDropper: true);

	[Tooltip("扫描线描边颜色")]
	public ColorParameter colorOutline = new ColorParameter(new Color(0f, 5.317744f, 9.51876f), hdr: true, showAlpha: false, showEyeDropper: true);

	[Tooltip("扫描区外颜色")]
	public ColorParameter colorOuter = new ColorParameter(new Color(1f, 1f, 1f), hdr: true, showAlpha: false, showEyeDropper: true);

	[Tooltip("边缘采样半径")]
	public ClampedFloatParameter edgeSample = new ClampedFloatParameter(1f, 0f, 3f);

	[Tooltip("法线灵敏度")]
	public ClampedFloatParameter normalSensitivity = new ClampedFloatParameter(1f, 0f, 6f);

	[Tooltip("深度灵敏度")]
	public ClampedFloatParameter depthSensitivity = new ClampedFloatParameter(1f, 0f, 3f);

	public bool IsActive()
	{
		return scanRange.value > 0f;
	}

	public void SetRange(float value)
	{
		MinFloatParameter minFloatParameter = new MinFloatParameter(value, 0f);
		scanRange = minFloatParameter;
	}

	public void SetOuterColor(Color color)
	{
		colorOuter = new ColorParameter(color, hdr: true, showAlpha: false, showEyeDropper: true);
	}

	public void SetCenter(Vector3 center)
	{
		Vector3Parameter vector3Parameter = new Vector3Parameter(center);
		this.center = vector3Parameter;
	}

	public bool IsTileCompatible()
	{
		return false;
	}
}
