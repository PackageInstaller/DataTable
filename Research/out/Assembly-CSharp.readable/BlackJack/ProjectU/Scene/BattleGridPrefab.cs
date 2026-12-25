using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleGridPrefab : BattleGridBase, ITickable
{
	protected MeshRenderer m_decalMeshRenderer;

	protected MeshFilter m_decalMeshFilter;

	protected GameObject m_gameObject;

	private int m_vertexCount;

	private List<Color> m_colors;

	public MeshRenderer DecalMeshRenderer
	{
		get
		{
			if (m_decalMeshRenderer == null)
			{
				m_decalMeshRenderer = m_gameObject.GetComponent<MeshRenderer>();
			}
			return m_decalMeshRenderer;
		}
	}

	public MeshFilter DecalMeshFilter
	{
		get
		{
			if (m_decalMeshFilter == null)
			{
				m_decalMeshFilter = m_gameObject.GetComponent<MeshFilter>();
			}
			return m_decalMeshFilter;
		}
	}

	public bool Enable { get; set; }

	public Vector3 Position => m_position;

	public Transform GoTransform
	{
		get
		{
			if (m_gameObject == null)
			{
				return null;
			}
			return m_gameObject.transform;
		}
	}

	public BattleGridPrefab(GameObject p1)
	{
		m_gameObject = p1;
		m_position = m_gameObject.transform.position;
	}

	public void UpdateGridPosition(Vector3 p1)
	{
		m_gameObject.transform.position = p1 + Offset;
	}

	public void SetParent(Transform p1)
	{
		if (m_gameObject.transform.parent != p1)
		{
			m_gameObject.transform.SetParent(p1, worldPositionStays: false);
		}
	}

	protected virtual void UpdateVertexColor(Color p1)
	{
		if (DecalMeshFilter.mesh.vertexCount != m_vertexCount)
		{
			m_vertexCount = DecalMeshFilter.mesh.vertexCount;
			if (m_colors == null)
			{
				m_colors = new List<Color>(m_vertexCount);
			}
			else
			{
				m_colors.Clear();
			}
			for (int i = 0; i < m_vertexCount; i++)
			{
				m_colors.Add(p1);
			}
		}
		else
		{
			for (int j = 0; j < m_vertexCount; j++)
			{
				m_colors.set_Item(j, p1);
			}
		}
		DecalMeshFilter.mesh.SetColors(m_colors);
	}

	public override void Show()
	{
		if (!Enable)
		{
			DecalMeshRenderer.enabled = true;
			Enable = true;
		}
	}

	public override void Hide()
	{
		if (Enable)
		{
			DecalMeshRenderer.enabled = false;
			Enable = false;
		}
	}

	public virtual void Tick()
	{
	}
}
