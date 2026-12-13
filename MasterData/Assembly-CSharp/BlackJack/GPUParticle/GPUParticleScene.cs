using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.GPUParticle;

[ExecuteInEditMode]
public class GPUParticleScene : MonoBehaviour
{
	protected bool m_apply;

	private void Start()
	{
		m_apply = true;
		_Apply();
	}

	private void Update()
	{
		_Apply();
	}

	private void _Apply()
	{
		if (m_apply)
		{
			gameObject.GetComponent<MeshFilter>().mesh = Bake();
			m_apply = false;
		}
	}

	public Mesh Bake()
	{
		Mesh mesh = new Mesh();
		List<Vector3> list = new List<Vector3>();
		List<Color32> list2 = new List<Color32>();
		List<Vector3> list3 = new List<Vector3>();
		List<Vector4> list4 = new List<Vector4>();
		List<Vector4> list5 = new List<Vector4>();
		List<Vector4> list6 = new List<Vector4>();
		List<Vector4> list7 = new List<Vector4>();
		List<Vector4> list8 = new List<Vector4>();
		List<int> list9 = new List<int>();
		GPUParticleEmitter[] componentsInChildren = gameObject.GetComponentsInChildren<GPUParticleEmitter>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			foreach (GPUParticle item in componentsInChildren[i].Generate())
			{
				item.FillMesh(out var , out var _2, out var _3, out var _4, out var _5, out var _6, out var _7, out var _8, out var _9);
				for (int j = 0; j < _2.Length; j++)
				{
					_2[j] += list.Count;
				}
				list.AddRange();
				list2.AddRange(_3);
				list9.AddRange(_2);
				list3.AddRange(_4);
				list4.AddRange(_5);
				if (_6 != null)
				{
					list5.AddRange(_6);
				}
				if (_7 != null)
				{
					list6.AddRange(_7);
				}
				if (_8 != null)
				{
					list7.AddRange(_8);
				}
				if (_9 != null)
				{
					list8.AddRange(_9);
				}
			}
		}
		mesh.SetVertices(list);
		mesh.SetTriangles(list9, 0);
		mesh.SetColors(list2);
		mesh.SetNormals(list3);
		mesh.SetTangents(list4);
		if (list5.Count > 0)
		{
			mesh.SetUVs(0, list5);
		}
		if (list6.Count > 0)
		{
			mesh.SetUVs(1, list6);
		}
		if (list7.Count > 0)
		{
			mesh.SetUVs(2, list7);
		}
		if (list8.Count > 0)
		{
			mesh.SetUVs(3, list8);
		}
		return mesh;
	}
}
