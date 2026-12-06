using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[VolumeComponentMenu("Custom Post-processing/CenterWaveVolumeComponent")]
public class CenterWaveVolumeComponent : CustomVolumeComponent
{
	public FloatParameter MoveSpeed = new FloatParameter(0.8f);

	[Header("MaxMoveDistance/MoveSpeed=波纹持续时间")]
	public FloatParameter MaxMoveDistance = new FloatParameter(0.3f);

	public FloatParameter WaveStrength = new FloatParameter(1f);

	public FloatParameter WaveWidth = new FloatParameter(3f);

	public FloatParameter WaveNum = new FloatParameter(80f);

	[Header("波纹半径")]
	public FloatParameter WaveRadius = new FloatParameter(0.3f);

	public FloatParameter Attenuation = new FloatParameter(0.3f);

	[Header("分辨率1920/1080")]
	public Vector2Parameter Ratios = new Vector2Parameter(new Vector2(1.77777f, 1f));

	[HideInInspector]
	public FloatParameter MoveDistance = new FloatParameter(0f);

	[HideInInspector]
	public Vector2Parameter CenterPos = new Vector2Parameter(new Vector2(0f, 0f));

	private Shader shader;

	private Material material;

	private const string shaderName = "MiniGames/Hocold/CenterWave.shader";

	public override bool IsActive()
	{
		if (material != null)
		{
			return isActive.value;
		}
		return false;
	}

	public override bool Render(CommandBuffer FJIJPJEHALB, ref RenderingData GJCEDKMLBNI, RenderTargetIdentifier IMJEPJKHLDA, RenderTargetIdentifier DCPJCKFKKAP)
	{
		if (material == null)
		{
			return false;
		}
		material.SetVector("_Center", CenterPos.value);
		material.SetFloat("_WaveRadius", MaxMoveDistance.value);
		material.SetFloat("_WaveMoveDistance", MoveDistance.value);
		material.SetFloat("_WaveStrength", WaveStrength.value);
		material.SetFloat("_WaveWidth", WaveWidth.value);
		material.SetFloat("_WaveNum", WaveNum.value);
		material.SetFloat("_WaveRadius", WaveRadius.value);
		material.SetFloat("_WaveRatios", WaveStrength.value);
		material.SetFloat("_Attenuation", Attenuation.value);
		material.SetVector("_Ratios", Ratios.value);
		FJIJPJEHALB.Blit(IMJEPJKHLDA, DCPJCKFKKAP, material);
		return true;
	}

	public override void Setup()
	{
		if (shader == null && material == null)
		{
			shader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/MiniGames/Hocold/CenterWave.shader");
		}
		if (material == null)
		{
			material = new Material(shader);
		}
	}

	public override void Dispose(bool IHBJCAIGINM)
	{
		if (material != null)
		{
			CoreUtils.Destroy(material);
			material = null;
		}
		if (shader != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(shader);
			shader = null;
		}
		base.Dispose(IHBJCAIGINM);
	}
}
