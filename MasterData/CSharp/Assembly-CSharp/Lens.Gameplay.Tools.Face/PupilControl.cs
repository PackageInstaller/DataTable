using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools.Face;

[Serializable]
[ExecuteInEditMode]
public class PupilControl : MonoBehaviour
{
	protected static readonly int m_rotateAngle1 = Shader.PropertyToID("_RotateAngle1");

	protected static readonly int m_rotateAngle2 = Shader.PropertyToID("_RotateAngle2");

	private readonly List<string> m_eyeMeshList = new List<string> { "mesh_eye", "mesh_eyel", "mesh_eyer" };

	[Header("瞳孔高光旋转")]
	[Range(-180f, 180f)]
	public float rotateAngle1;

	[Range(-180f, 180f)]
	public float rotateAngle2;

	public SkinnedMeshRenderer[] m_rendererArray;

	private void OnEnable()
	{
		List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
		SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (m_eyeMeshList.Contains(skinnedMeshRenderer.name))
			{
				list.Add(skinnedMeshRenderer);
			}
		}
		m_rendererArray = list.ToArray();
	}

	private void Update()
	{
		UpdatePart();
	}

	public void UpdatePart()
	{
		SkinnedMeshRenderer[] rendererArray = m_rendererArray;
		for (int i = 0; i < rendererArray.Length; i++)
		{
			Material sharedMaterial = rendererArray[i].sharedMaterial;
			if ((bool)sharedMaterial)
			{
				sharedMaterial.SetFloat(m_rotateAngle1, 0f - rotateAngle1);
				sharedMaterial.SetFloat(m_rotateAngle2, 0f - rotateAngle2);
			}
		}
	}
}
