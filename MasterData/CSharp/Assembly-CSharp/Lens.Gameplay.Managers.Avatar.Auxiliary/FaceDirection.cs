using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.Auxiliary;

[ExecuteInEditMode]
public class FaceDirection : MonoBehaviour
{
	[Serializable]
	public class RendererData
	{
		public SkinnedMeshRenderer renderer;

		private List<int> m_faceMatIndexs;

		private List<MaterialPropertyBlock> m_faceMatBlocks;

		public bool SetRenderer(SkinnedMeshRenderer renderer)
		{
			this.renderer = renderer;
			bool result = false;
			m_faceMatIndexs = new List<int>();
			m_faceMatBlocks = new List<MaterialPropertyBlock>();
			for (int i = 0; i < renderer.sharedMaterials.Length; i++)
			{
				if (renderer.sharedMaterials[i] != null && renderer.sharedMaterials[i].HasProperty("_UseScripDir"))
				{
					if (renderer.sharedMaterials[i].GetFloat("_UseScripDir") != 1f)
					{
						renderer.sharedMaterials[i].SetFloat("_UseScripDir", 1f);
					}
					MaterialPropertyBlock item = new MaterialPropertyBlock();
					m_faceMatIndexs.Add(i);
					m_faceMatBlocks.Add(item);
					result = true;
				}
			}
			return result;
		}

		public void SetData(Vector3 forwardWS, Vector3 leftWS)
		{
			for (int i = 0; i < m_faceMatIndexs.Count; i++)
			{
				EffectUtility.SetFaceDirection(m_faceMatBlocks.get_Item(i), forwardWS, leftWS);
				renderer.AZSetPropertyBlock("FaceDirection", m_faceMatBlocks.get_Item(i), m_faceMatIndexs.get_Item(i));
			}
		}
	}

	public List<RendererData> rendererDatas;

	public Transform headBone;

	public bool isPreview;

	private IModel control;

	private Vector3 m_ForwardWS;

	private Vector3 m_LeftWS;

	private bool m_IsChange;

	public void CharacterUpdated(AvatarData avatarData)
	{
		InitBone();
		InitRenderer();
	}

	public void BiologyBoneDataUpdated(BiologyAvatar biologyData)
	{
		InitBone();
	}

	public void BiologyRendererUpdated(BiologyAvatar avatar)
	{
		rendererDatas.Clear();
		foreach (SkinnedMeshRenderer value in avatar.skinRenderer.rendererMap.Values)
		{
			SetRenderers(value);
		}
	}

	private void Start()
	{
		TryGetComponent<IModel>(out control);
		InitBone();
		InitRenderer();
	}

	public void SetRenderers(List<SkinnedMeshRenderer> renderers)
	{
		for (int i = 0; i < renderers.Count; i++)
		{
			RendererData rendererData = new RendererData();
			if (rendererData.SetRenderer(renderers.get_Item(i)))
			{
				rendererDatas.Add(rendererData);
			}
		}
	}

	public void SetRenderers(params SkinnedMeshRenderer[] renderers)
	{
		for (int i = 0; i < renderers.Length; i++)
		{
			RendererData rendererData = new RendererData();
			if (rendererData.SetRenderer(renderers[i]))
			{
				rendererDatas.Add(rendererData);
			}
		}
	}

	public void InitBone()
	{
		if (control != null)
		{
			headBone = control.Get("Head");
		}
		else
		{
			headBone = FindTran("Head", transform);
		}
		if (headBone == null)
		{
			headBone = transform;
		}
		m_IsChange = true;
	}

	public void InitRenderer()
	{
		if (control != null)
		{
			rendererDatas = new List<RendererData>();
			List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
			control.Gets(ref list);
			SetRenderers(list);
			BiologyAvatar biologyAvatar = control.Get<BiologyAvatar>();
			if (biologyAvatar != null)
			{
				foreach (SkinnedMeshRenderer value in biologyAvatar.skinRenderer.rendererMap.Values)
				{
					SetRenderers(value);
				}
			}
		}
		else
		{
			rendererDatas = new List<RendererData>();
			SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>();
			SetRenderers(componentsInChildren);
		}
		m_IsChange = true;
	}

	private Transform FindTran(string tranName, Transform parent)
	{
		if (parent.name == tranName)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform transform = FindTran(tranName, parent.GetChild(i));
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private void Update()
	{
		if (rendererDatas == null || headBone == null)
		{
			return;
		}
		if (isPreview)
		{
			if (Vector3.Distance(headBone.forward, m_ForwardWS) > 0f || Vector3.Distance(-headBone.right, m_LeftWS) > 0f)
			{
				m_IsChange = true;
				m_ForwardWS = headBone.forward;
				m_LeftWS = -headBone.right;
			}
		}
		else if (Vector3.Distance(headBone.up, m_ForwardWS) > 0f || Vector3.Distance(headBone.forward, m_LeftWS) > 0f)
		{
			m_IsChange = true;
			m_ForwardWS = headBone.up;
			m_LeftWS = headBone.forward;
		}
		if (m_IsChange)
		{
			m_IsChange = false;
			for (int i = 0; i < rendererDatas.Count; i++)
			{
				rendererDatas.get_Item(i).SetData(m_ForwardWS, m_LeftWS);
			}
		}
	}
}
