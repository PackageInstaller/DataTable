using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.RenderPipeline.GPUParticles;

[Serializable]
public class Butterfly : BaseSetting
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

	[Header("Anim")]
	public Texture2D splineTex;

	public float splineTexIndex;

	public int seed;

	public float flapSpeed = 1f;

	public float moveSpeed = 1f;

	public Vector3 randomOffset = Vector3.one;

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

	private Mesh instanceMesh;

	public override int TypeIndex => 2;

	public override string Name => "Butterfly";

	private int _Color { get; } = Shader.PropertyToID("_Color");

	private int _MainTex { get; } = Shader.PropertyToID("_MainTex");

	private int _Tiles { get; } = Shader.PropertyToID("_Tiles");

	private int _AlphaClip { get; } = Shader.PropertyToID("_AlphaClip");

	private int _FlapSpeed { get; } = Shader.PropertyToID("_FlapSpeed");

	private int _MoveSpeed { get; } = Shader.PropertyToID("_MoveSpeed");

	private int _RandomOffset { get; } = Shader.PropertyToID("_RandomOffset");

	private int _SplineTex { get; } = Shader.PropertyToID("_SplineTex");

	private int _SplineTexIndex { get; } = Shader.PropertyToID("_CurveTexIndex");

	private int _Seed { get; } = Shader.PropertyToID("_Seed");

	public override Mesh GetDefaultMesh()
	{
		if (null == instanceMesh)
		{
			instanceMesh = new Mesh
			{
				vertices = new Vector3[8]
				{
					new Vector3(-1f, -1f, 0f),
					new Vector3(-1f, 1f, 0f),
					new Vector3(0f, -1f, 0f),
					new Vector3(0f, 1f, 0f),
					new Vector3(0f, -1f, 0f),
					new Vector3(0f, 1f, 0f),
					new Vector3(1f, -1f, 0f),
					new Vector3(1f, 1f, 0f)
				},
				uv = new Vector2[8]
				{
					new Vector2(0f, 0f),
					new Vector2(0f, 1f),
					new Vector2(1f, 0f),
					new Vector2(1f, 1f),
					new Vector2(1f, 0f),
					new Vector2(1f, 1f),
					new Vector2(0f, 0f),
					new Vector2(0f, 1f)
				},
				triangles = new int[12]
				{
					0, 1, 2, 2, 1, 3, 4, 5, 6, 6,
					5, 7
				}
			};
		}
		return instanceMesh;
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
		mat.SetVector(_Tiles, new Vector4(tiles.x, tiles.y, 1f, 0f));
		mat.SetFloat(_AlphaClip, alphaClip);
		mat.SetFloat(_FlapSpeed, flapSpeed);
		mat.SetFloat(_MoveSpeed, moveSpeed);
		mat.SetVector(_RandomOffset, randomOffset);
		mat.SetTexture(_SplineTex, splineTex);
		mat.SetFloat(_SplineTexIndex, splineTexIndex);
		mat.SetFloat(_Seed, seed);
	}
}
