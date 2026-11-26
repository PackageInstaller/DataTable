using System;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.RenderPipeline;

[ExecuteAlways]
public class CloudShadowMgr : MonoBehaviour
{
	private static CloudShadowMgr INSTANCE;

	public Texture2D texture;

	public Vector2Int indexSize = new Vector2Int(1, 1);

	public Vector3 scope = new Vector3(200f, 0f, 200f);

	public Shader shader;

	[NonSerialized]
	public Mesh mesh;

	public static Bounds GetBounds()
	{
		return new Bounds(INSTANCE.transform.position, INSTANCE.scope);
	}

	public static CloudShadowMgr GetInstance()
	{
		return INSTANCE;
	}

	protected void Awake()
	{
		INSTANCE = this;
		if (Application.isPlaying)
		{
			mesh = GenerateQuad();
		}
		else if (!shader)
		{
			shader = Shader.Find("Lens Render Pipeline/Scene/CloudShadow");
		}
	}

	protected void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawWireCube(transform.position, scope);
	}

	private Mesh GenerateQuad()
	{
		Mesh mesh = AssetManager.Instance.NewMesh("CloudShadowQuad");
		mesh.vertices = new Vector3[4]
		{
			new Vector3(-0.5f, -0.5f, 0f),
			new Vector3(0.5f, -0.5f, 0f),
			new Vector3(-0.5f, 0.5f, 0f),
			new Vector3(0.5f, 0.5f, 0f)
		};
		mesh.normals = new Vector3[4]
		{
			new Vector3(0f, 0f, -1f),
			new Vector3(0f, 0f, -1f),
			new Vector3(0f, 0f, -1f),
			new Vector3(0f, 0f, -1f)
		};
		mesh.uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		mesh.triangles = new int[6] { 0, 3, 1, 3, 0, 2 };
		mesh.RecalculateTangents();
		mesh.RecalculateBounds();
		return mesh;
	}

	private void OnDestroy()
	{
		AssetManager.Instance.DestroyNewAsset(mesh);
	}
}
