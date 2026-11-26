using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.RenderPipeline.GPUParticles;

[Serializable]
public class Normal : BaseSetting
{
	[FormerlySerializedAs("renderMod")]
	[Space(4f)]
	[SerializeField]
	private RenderMode renderMode;

	[Header("Base")]
	[SerializeField]
	private Vector2 startSize = Vector2.one;

	[SerializeField]
	[Range(0f, 1f)]
	private float alphaClip = 0.5f;

	public int renderQueue = 3000;

	[Header("Anim")]
	[SerializeField]
	[Range(-10f, 10f)]
	private float rotate;

	[SerializeField]
	[Range(0f, 1f)]
	private float noise;

	[Space(4f)]
	[SerializeField]
	private Vector3 gravity = Vector3.zero;

	[SerializeField]
	[Range(0f, 5f)]
	private float windStrength;

	[Header("Rendering")]
	[SerializeField]
	private Texture2D texture;

	[SerializeField]
	private Vector2Int tiles = Vector2Int.one;

	[SerializeField]
	[ColorUsage(true, true)]
	public Color color = Color.white;

	[Header("Over Life Time")]
	[SerializeField]
	[Min(0.001f)]
	public Vector2 lifetime = new Vector2(1f, 1f);

	[Header("Time Switch")]
	public TimeSwitchType timeSwitchType;

	public float fadeMinIntensity;

	public override int TypeIndex => 0;

	public override string Name => "Normal";

	private int _Color { get; } = Shader.PropertyToID("_Color");

	private int _MainTex { get; } = Shader.PropertyToID("_MainTex");

	private int _Tiles { get; } = Shader.PropertyToID("_Tiles");

	private int _AlphaClip { get; } = Shader.PropertyToID("_AlphaClip");

	private int _Gravity { get; } = Shader.PropertyToID("_Gravity");

	private int _TimeSwitch { get; } = Shader.PropertyToID("_TimeSwitch");

	private int _FadeMinIntensity { get; } = Shader.PropertyToID("_FadeMinIntensity");

	public override Mesh GetDefaultMesh()
	{
		return null;
	}

	public override Shader GetDefaultShader(int litType = 0)
	{
		return null;
	}

	public override Vector4 GetPos(Bounds bound)
	{
		Vector3 pointInBounds = Math.GetPointInBounds(bound);
		float w = UnityEngine.Random.Range(startSize.x, startSize.y);
		return new Vector4(pointInBounds.x, pointInBounds.y, pointInBounds.z, w);
	}

	public override float GetLifetime()
	{
		return UnityEngine.Random.Range(lifetime.x, lifetime.y);
	}

	public override void UpdateProperty(Material mat)
	{
		UpdateRenderMode(mat, renderMode);
		mat.SetColor(_Color, color);
		mat.SetTexture(_MainTex, texture);
		mat.SetVector(_Tiles, new Vector4(tiles.x, tiles.y, rotate, windStrength));
		mat.SetFloat(_AlphaClip, alphaClip);
		mat.SetVector(_Gravity, new Vector4(gravity.x, gravity.y, gravity.z, noise));
		mat.SetFloat(_TimeSwitch, (float)timeSwitchType);
		mat.SetFloat(_FadeMinIntensity, fadeMinIntensity);
		mat.renderQueue = renderQueue;
		if (timeSwitchType == TimeSwitchType.Off)
		{
			mat.DisableKeyword("_TIME_SWITCH");
			mat.DisableKeyword("_TIME_SWITCH_FADE");
		}
		else if (timeSwitchType == TimeSwitchType.GroupOnOff)
		{
			mat.EnableKeyword("_TIME_SWITCH");
			mat.DisableKeyword("_TIME_SWITCH_FADE");
		}
		else if (timeSwitchType == TimeSwitchType.FadeOnOff)
		{
			mat.DisableKeyword("_TIME_SWITCH");
			mat.EnableKeyword("_TIME_SWITCH_FADE");
		}
	}
}
