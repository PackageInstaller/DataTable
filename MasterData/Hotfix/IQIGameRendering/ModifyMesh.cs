using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class ModifyMesh : MonoBehaviour
{
	[SerializeField]
	[SerializedProperty("MeshData")]
	private ModifiedMeshData modified;

	private Mesh mesh;

	public ModifiedMeshData MeshData
	{
		get
		{
			return modified;
		}
		set
		{
			modified = value;
			if (value == null)
			{
				Mesh.SetColors(new List<Color>());
			}
			else
			{
				ApplyMesh();
			}
		}
	}

	private Mesh Mesh
	{
		get
		{
			if (mesh == null)
			{
				MeshFilter component = GetComponent<MeshFilter>();
				if (component != null)
				{
					mesh = component.sharedMesh;
				}
				else
				{
					SkinnedMeshRenderer component2 = GetComponent<SkinnedMeshRenderer>();
					mesh = ((component2 != null) ? component2.sharedMesh : null);
				}
			}
			if (mesh == null)
			{
				Debug.LogError($"法线统一失败，找不到Mesh ： {gameObject}");
			}
			return mesh;
		}
	}

	private void ApplyMesh()
	{
		if (!(Mesh == null) && !(MeshData == null))
		{
			Color[] array = new Color[Mesh.vertexCount];
			for (int i = 0; i < Mesh.vertexCount; i++)
			{
				array[i] = MeshData.Normal2Color(i);
				array[i].a = MeshData.ColorAlpha(i);
			}
			Mesh.MarkDynamic();
			Mesh.SetColors(array);
		}
	}

	private void Awake()
	{
		ApplyMesh();
	}

	private void OnDestroy()
	{
		if (Mesh != null)
		{
			Mesh.SetColors(new List<Color>());
		}
	}
}
