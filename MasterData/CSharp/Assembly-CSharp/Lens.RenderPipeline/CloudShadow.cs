using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.RenderPipeline;

[ExecuteAlways]
public class CloudShadow : MonoBehaviour
{
	public int index;

	public float size = 50f;

	public Vector3 velocity;

	private new Transform transform;

	private Material m_Material;

	protected void Start()
	{
		transform = gameObject.transform;
		if (Application.isPlaying)
		{
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshFilter.mesh = CloudShadowMgr.GetInstance().mesh;
			meshRenderer.material = (m_Material = GenerateMaterial());
			transform.localScale = Vector3.one * size;
			transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		}
	}

	protected void OnDestroy()
	{
		if (m_Material != null)
		{
			AssetManager.Instance.DestroyNewAsset(m_Material);
		}
	}

	protected void Update()
	{
		if (Application.isPlaying && velocity != Vector3.zero)
		{
			Vector3 position = transform.position + velocity * Random.Range(0.8f, 1.2f);
			Bounds bounds = CloudShadowMgr.GetBounds();
			Vector3 max = bounds.max;
			Vector3 min = bounds.min;
			float num = size;
			if (position.x > max.x + num)
			{
				position.x = min.x - num;
			}
			else if (position.x < min.x - num)
			{
				position.x = max.x + num;
			}
			if (position.z > max.z + num)
			{
				position.z = min.z - num;
			}
			else if (position.z < min.z - num)
			{
				position.z = max.z + num;
			}
			transform.position = position;
		}
	}

	protected void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(transform.position, new Vector3(size, 0f, size));
	}

	private Material GenerateMaterial()
	{
		CloudShadowMgr instance = CloudShadowMgr.GetInstance();
		if (!instance.shader)
		{
			return null;
		}
		Material material = AssetManager.Instance.NewMaterial("CloudShadow", instance.shader);
		material.SetTexture("_MainTex", instance.texture);
		material.SetTextureScale("_MainTex", Vector2.one / instance.indexSize);
		float x = (float)(index % instance.indexSize.x) / (float)instance.indexSize.x;
		float y = (float)(index / instance.indexSize.y) / (float)instance.indexSize.y;
		material.SetTextureOffset("_MainTex", new Vector2(x, y));
		return material;
	}
}
