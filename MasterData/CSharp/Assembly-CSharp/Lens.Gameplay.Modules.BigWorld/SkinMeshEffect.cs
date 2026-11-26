using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteInEditMode]
[RequireComponent(typeof(SkinnedMeshRenderer))]
public class SkinMeshEffect : MonoBehaviour, ISubEffect
{
	public bool isCloneMesh;

	[Header("预览时拖入下方")]
	public SkinnedMeshRenderer sourceSkinnedMeshRenderer;

	[Header("别动这个")]
	public SkinnedMeshRenderer m_meshRenderer;

	private Mesh m_copyMesh;

	private void OnEnable()
	{
	}

	private void CopySkinnedMeshRenderer()
	{
		if ((bool)m_copyMesh)
		{
			ExternalManager.Destroy(m_copyMesh);
		}
		if (sourceSkinnedMeshRenderer == null)
		{
			return;
		}
		if (isCloneMesh)
		{
			if (m_copyMesh == null)
			{
				m_copyMesh = AssetManager.Instance.NewMesh("skinMeshEffect-CopyMesh");
			}
			sourceSkinnedMeshRenderer.BakeMesh(m_copyMesh, useScale: true);
			m_meshRenderer.sharedMesh = m_copyMesh;
		}
		else
		{
			m_meshRenderer.sharedMesh = sourceSkinnedMeshRenderer.sharedMesh;
		}
		Transform[] bones = sourceSkinnedMeshRenderer.bones;
		m_meshRenderer.rootBone = sourceSkinnedMeshRenderer.rootBone;
		m_meshRenderer.bones = bones;
	}

	void ISubEffect.SetModel(IModel model)
	{
		sourceSkinnedMeshRenderer = model.Get<SkinnedMeshRenderer>();
		CopySkinnedMeshRenderer();
	}

	void ISubEffect.SetTarget(Transform target)
	{
		sourceSkinnedMeshRenderer = target.GetComponentInChildren<SkinnedMeshRenderer>();
		CopySkinnedMeshRenderer();
	}

	void ISubEffect.SetTime(float time)
	{
	}

	void ISubEffect.OnCreate()
	{
	}

	public void ToFree()
	{
	}

	void ISubEffect.OnFree()
	{
		if (m_meshRenderer != null)
		{
			if ((bool)m_copyMesh)
			{
				ExternalManager.Destroy(m_copyMesh);
			}
			m_meshRenderer.sharedMesh = null;
			m_meshRenderer.bones = null;
			m_meshRenderer.rootBone = null;
			sourceSkinnedMeshRenderer = null;
		}
	}

	void ISubEffect.OnUpdate(float deltaTime)
	{
	}

	void ISubEffect.OnLateUpdate()
	{
	}

	void ISubEffect.Play()
	{
	}

	void ISubEffect.Pause()
	{
	}

	void ISubEffect.Resume()
	{
	}

	void ISubEffect.Stop()
	{
	}

	void ISubEffect.StarLinkFxShow()
	{
	}

	void ISubEffect.StarLinkFxHidden()
	{
	}

	void ISubEffect.ChangePlaySpeed(float speed)
	{
	}
}
