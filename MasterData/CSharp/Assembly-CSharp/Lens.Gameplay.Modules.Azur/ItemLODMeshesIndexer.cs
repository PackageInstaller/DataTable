using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class ItemLODMeshesIndexer : ItemLODMeshIndexerBase
{
	[SerializeField]
	private List<int> m_MeshPathIndexList = new List<int>();

	private Transform[] m_CachedBones;

	[SerializeField]
	private Renderer m_Renderer;

	private SkinnedMeshRenderer m_SkinnedMeshRenderer;

	private MeshFilter m_MeshFilter;

	private bool m_MeshFilterInited;

	public override void Init()
	{
		if (m_MeshFilterInited)
		{
			return;
		}
		if (!m_Renderer)
		{
			MJLog.LogError("ItemLODMeshIndexer: 没有指定Renderer, Name: {0}", gameObject.name, ELogModule.WorldItem);
			return;
		}
		m_MeshFilterInited = true;
		if (m_Renderer is SkinnedMeshRenderer skinnedMeshRenderer)
		{
			m_SkinnedMeshRenderer = skinnedMeshRenderer;
		}
		else if (m_Renderer is MeshRenderer)
		{
			m_MeshFilter = GetComponent<MeshFilter>();
		}
		else
		{
			MJLog.LogError("ItemLODMeshIndexer: Renderer 不支持寻找到Mesh, Name: {0}", gameObject.name, ELogModule.WorldItem);
		}
	}

	public override string GetMeshPath(int lodLevel, int worldItemId)
	{
		int meshPathIndex = GetMeshPathIndex(lodLevel);
		TDWorldItem data = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(worldItemId);
		if (data == null || data.meshPath == null)
		{
			return string.Empty;
		}
		if (meshPathIndex >= 0 && meshPathIndex < data.meshPath.Count)
		{
			List<string> list = data.meshPath.get_Item(meshPathIndex);
			if (list != null && list.Count > 0)
			{
				return list.get_Item(0);
			}
		}
		return string.Empty;
	}

	public override int GetMeshPathIndex(int lodLevel)
	{
		if (m_MeshPathIndexList == null || m_MeshPathIndexList.Count == 0)
		{
			return -1;
		}
		int index = Mathf.Clamp(lodLevel, 0, m_MeshPathIndexList.Count - 1);
		return m_MeshPathIndexList.get_Item(index);
	}

	public override void SetMesh(Mesh mesh)
	{
		if ((bool)m_SkinnedMeshRenderer)
		{
			bool flag = m_SkinnedMeshRenderer.enabled;
			m_SkinnedMeshRenderer.enabled = false;
			m_SkinnedMeshRenderer.sharedMesh = null;
			if ((bool)mesh)
			{
				m_SkinnedMeshRenderer.sharedMesh = mesh;
				m_SkinnedMeshRenderer.localBounds = mesh.bounds;
			}
			m_SkinnedMeshRenderer.enabled = flag;
		}
		else if ((bool)m_MeshFilter)
		{
			m_MeshFilter.sharedMesh = mesh;
		}
	}

	public override string GetGameObjectName()
	{
		if ((bool)this)
		{
			return name;
		}
		return string.Empty;
	}
}
