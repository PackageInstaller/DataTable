using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline;

public class ToonMeshHandleObject
{
	public SkinnedMeshRenderer skinMeshRenderer;

	private GameObject tempGo;

	public MeshFilter meshFilter;

	public MeshFilter meshFilterOri;

	public Renderer renderer;

	public Renderer rendererOri;

	public ToonMeshHandleData data;

	public List<int>[] vertexConnections;

	public Vector3[] verts;

	public Vector3 GetPosition(int i)
	{
		return verts[i];
	}

	private void InitData(MeshFilter mf)
	{
		if (mf.gameObject.GetComponent<ToonMeshHandleData>() == null)
		{
			mf.gameObject.AddComponent<ToonMeshHandleData>();
		}
		data = mf.gameObject.GetComponent<ToonMeshHandleData>();
		if (mf.sharedMesh.colors.Length == mf.sharedMesh.vertexCount)
		{
			data.colors = mf.sharedMesh.colors;
			return;
		}
		data.colors = new Color[mf.sharedMesh.vertexCount];
		for (int i = 0; i < mf.sharedMesh.vertexCount; i++)
		{
			data.colors[i] = Color.white;
		}
		mf.sharedMesh.SetColors(data.colors);
	}

	public void ApplyTangents(bool isMeshFilter)
	{
		if (!isMeshFilter && meshFilter.sharedMesh.tangents != null)
		{
			skinMeshRenderer.sharedMesh.SetTangents(meshFilter.sharedMesh.tangents);
		}
	}

	public void ApplyColors(bool isMeshFilter)
	{
		if (data != null)
		{
			if (isMeshFilter)
			{
				meshFilter.sharedMesh.SetColors(data.colors);
			}
			else
			{
				skinMeshRenderer.sharedMesh.SetColors(data.colors);
			}
		}
	}

	public void InitMeshConnections()
	{
		int vertexCount = meshFilter.sharedMesh.vertexCount;
		vertexConnections = new List<int>[vertexCount];
		for (int i = 0; i < vertexConnections.Length; i++)
		{
			vertexConnections[i] = new List<int>();
		}
	}

	private Mesh CopyMesh(Mesh sourceMesh)
	{
		Mesh mesh = new Mesh();
		mesh.name = sourceMesh.name;
		mesh.vertices = sourceMesh.vertices;
		mesh.normals = sourceMesh.normals;
		mesh.tangents = sourceMesh.tangents;
		mesh.colors32 = sourceMesh.colors32;
		List<Vector4> uvs = new List<Vector4>();
		sourceMesh.GetUVs(0, uvs);
		mesh.SetUVs(0, uvs);
		sourceMesh.GetUVs(1, uvs);
		mesh.SetUVs(1, uvs);
		sourceMesh.GetUVs(2, uvs);
		mesh.SetUVs(2, uvs);
		sourceMesh.GetUVs(3, uvs);
		mesh.SetUVs(3, uvs);
		sourceMesh.GetUVs(7, uvs);
		mesh.SetUVs(7, uvs);
		mesh.subMeshCount = sourceMesh.subMeshCount;
		for (int i = 0; i < sourceMesh.subMeshCount; i++)
		{
			mesh.SetIndices(sourceMesh.GetIndices(i), sourceMesh.GetTopology(i), i);
		}
		return mesh;
	}

	public ToonMeshHandleObject(MeshFilter mf, Renderer r)
	{
		meshFilterOri = mf;
		skinMeshRenderer = null;
		rendererOri = r;
		r.enabled = false;
		tempGo = new GameObject(mf.gameObject.name, typeof(MeshRenderer), typeof(MeshFilter));
		tempGo.layer = mf.gameObject.layer;
		tempGo.hideFlags = HideFlags.HideAndDontSave;
		tempGo.transform.position = mf.transform.position;
		tempGo.transform.rotation = mf.transform.rotation;
		tempGo.transform.localScale = mf.transform.localScale;
		meshFilter = tempGo.GetComponent<MeshFilter>();
		renderer = tempGo.GetComponent<MeshRenderer>();
		Mesh sharedMesh = CopyMesh(mf.sharedMesh);
		meshFilter.sharedMesh = sharedMesh;
		renderer.sharedMaterials = r.sharedMaterials;
		verts = mf.sharedMesh.vertices;
		InitData(meshFilter);
		InitMeshConnections();
	}

	public ToonMeshHandleObject(SkinnedMeshRenderer skinMr)
	{
		meshFilterOri = null;
		skinMeshRenderer = skinMr;
		rendererOri = null;
		Mesh mesh = new Mesh
		{
			name = "ToonMeshHandleObject"
		};
		skinMr.BakeMesh(mesh);
		Mesh sharedMesh = CopyMesh(mesh);
		skinMr.enabled = false;
		tempGo = new GameObject(skinMr.gameObject.name, typeof(MeshRenderer), typeof(MeshFilter));
		tempGo.layer = skinMr.gameObject.layer;
		tempGo.hideFlags = HideFlags.HideAndDontSave;
		tempGo.transform.position = skinMr.transform.position;
		tempGo.transform.rotation = skinMr.transform.rotation;
		tempGo.transform.localScale = skinMr.transform.localScale;
		MeshRenderer component = tempGo.GetComponent<MeshRenderer>();
		MeshFilter component2 = tempGo.GetComponent<MeshFilter>();
		component.sharedMaterials = skinMr.sharedMaterials;
		component2.sharedMesh = sharedMesh;
		meshFilter = component2;
		renderer = component;
		verts = component2.sharedMesh.vertices;
		InitData(meshFilter);
		InitMeshConnections();
	}

	public void RevertMesh()
	{
		if (skinMeshRenderer != null)
		{
			skinMeshRenderer.enabled = true;
		}
		if (rendererOri != null)
		{
			rendererOri.enabled = true;
		}
		if (tempGo != null)
		{
			Object.DestroyImmediate(tempGo);
		}
	}
}
