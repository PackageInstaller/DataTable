using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[VolumeComponentMenu("Custom Post-processing/CircleVolumeComponent")]
public class CircleVolumeComponent : CustomVolumeComponent
{
	public FloatParameter Radius = new FloatParameter(1f);

	public Vector2Parameter Center = new Vector2Parameter(new Vector2(500f, 500f));

	private Material material;

	private Shader shader;

	private const string shaderName = "MiniGames/Hocold/Circle.shader";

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
		material.SetFloat("_Radius", Radius.value);
		material.SetFloat("_CenterX", ((Vector2)Center).x);
		material.SetFloat("_CenterY", ((Vector2)Center).y);
		FJIJPJEHALB.Blit(IMJEPJKHLDA, DCPJCKFKKAP, material);
		return true;
	}

	public override void Setup()
	{
		if (shader == null && material == null)
		{
			shader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/MiniGames/Hocold/Circle.shader");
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
