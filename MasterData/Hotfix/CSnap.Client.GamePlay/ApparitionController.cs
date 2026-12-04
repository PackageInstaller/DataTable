#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using UnityEngine;

public class ApparitionController : MonoBehaviour
{
	[ColorUsage(true, true)]
	public Color m_MainColor = new Color(2f, 2f, 2f, 1f);

	public float m_TimeInterval = 1f;

	public float m_TimeDisplay = 0.45f;

	public Material m_ApparitionMaterial;

	private Mesh[] m_ApparitionMesh;

	private List<SkinnedMeshRenderer> m_TargetRenderers;

	private GameObject m_RootObject;

	private float m_StartTime;

	private readonly int m_MainColorID = Shader.PropertyToID("_MainColor");

	private void OnEnable()
	{
		if (m_TargetRenderers != null)
		{
			m_TargetRenderers.Clear();
			m_TargetRenderers = null;
		}
		Shader shader = AssetFacade4Battle.LoadAsset<Shader>("Assets/GameRes/Shader/GF2URP/effect/EffectUniversal.shader");
		m_ApparitionMaterial = new Material(shader);
		m_ApparitionMaterial.SetColor(m_MainColorID, m_MainColor);
		m_TargetRenderers = new List<SkinnedMeshRenderer>(8);
		SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].gameObject.name.Contains("_lod4") && componentsInChildren[i].transform.parent == transform)
			{
				m_TargetRenderers.Add(componentsInChildren[i]);
			}
		}
		m_ApparitionMesh = new Mesh[m_TargetRenderers.Count];
		int[] array = new int[m_TargetRenderers.Count];
		for (int j = 0; j < m_TargetRenderers.Count; j++)
		{
			array[j] = m_TargetRenderers.get_Item(j).sharedMaterials.Length;
		}
		m_RootObject = new GameObject("ApparitionRoot");
		for (int k = 0; k < m_TargetRenderers.Count; k++)
		{
			GameObject gameObject = new GameObject($"ApparitionMesh_{k}");
			gameObject.transform.SetParent(m_RootObject.transform);
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			if (m_ApparitionMesh[k] == null)
			{
				m_ApparitionMesh[k] = new Mesh();
			}
			meshFilter.sharedMesh = m_ApparitionMesh[k];
			if (m_ApparitionMaterial != null)
			{
				Material[] array2 = new Material[array[k]];
				for (int l = 0; l < array[k]; l++)
				{
					array2[l] = m_ApparitionMaterial;
				}
				meshRenderer.sharedMaterials = array2;
			}
			else
			{
				Log.Error("m_ApparitionMaterial is null!");
			}
		}
		m_StartTime = Time.time;
	}

	private void OnDisable()
	{
		if (m_RootObject != null)
		{
			Object.Destroy(m_RootObject);
			m_RootObject = null;
		}
	}

	private void Update()
	{
		if (Time.time - m_StartTime > m_TimeInterval)
		{
			m_StartTime += m_TimeInterval;
			m_RootObject.transform.position = transform.position;
			m_RootObject.transform.rotation = transform.rotation;
			for (int i = 0; i < m_TargetRenderers.Count; i++)
			{
				m_TargetRenderers.get_Item(i).BakeMesh(m_ApparitionMesh[i], useScale: true);
			}
			m_ApparitionMaterial.SetColor(m_MainColorID, m_MainColor);
		}
		else
		{
			Color mainColor = m_MainColor;
			float f = Mathf.Max(0f, 1f - (Time.time - m_StartTime) / m_TimeDisplay);
			mainColor.a = Mathf.Pow(f, 0.9f);
			m_ApparitionMaterial.SetColor(m_MainColorID, mainColor);
		}
	}
}
