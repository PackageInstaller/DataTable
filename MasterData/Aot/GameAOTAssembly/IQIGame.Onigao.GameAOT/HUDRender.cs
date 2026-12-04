using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Onigao.GameAOT;

public class HUDRender
{
	private BetterList<HUDMesh> m_MeshList = new BetterList<HUDMesh>();

	private BetterList<HUDMesh> m_ValidList = new BetterList<HUDMesh>();

	private HUDMesh m_MeshFont;

	public bool m_bMeshDirty;

	public ResLoader resLoader;

	public void Initialize()
	{
		resLoader = ResLoader.Create();
	}

	public void Dispose()
	{
		if (this.resLoader != null)
		{
			ResLoader resLoader = this.resLoader;
			this.resLoader = null;
			resLoader.Put2Pool();
		}
	}

	public HUDMesh QueryMesh(Texture tex)
	{
		for (int num = m_ValidList.size - 1; num >= 0; num--)
		{
			if (m_ValidList[num].Texture == tex)
			{
				return m_ValidList[num];
			}
		}
		HUDMesh hUDMesh = null;
		for (int num2 = m_MeshList.size - 1; num2 >= 0; num2--)
		{
			if (m_MeshList[num2].Texture == tex)
			{
				m_ValidList.Add(m_MeshList[num2]);
				m_MeshList[num2].SetTexture(tex);
				m_bMeshDirty = true;
				return m_MeshList[num2];
			}
			if (hUDMesh == null && m_MeshList[num2].Texture == null)
			{
				hUDMesh = m_MeshList[num2];
			}
		}
		if (hUDMesh != null)
		{
			hUDMesh.SetTexture(tex);
			m_ValidList.Add(hUDMesh);
			m_bMeshDirty = true;
			return hUDMesh;
		}
		HUDMesh hUDMesh2 = new HUDMesh();
		hUDMesh2.SetTexture(tex);
		m_MeshList.Add(hUDMesh2);
		m_ValidList.Add(hUDMesh2);
		m_bMeshDirty = true;
		return hUDMesh2;
	}

	public void Release()
	{
		for (int i = 0; i < m_MeshList.size; i++)
		{
			m_MeshList[i].Release();
			m_MeshList[i] = null;
		}
		m_MeshFont = null;
		m_MeshList.Clear();
		m_ValidList.Clear();
	}

	public void FastClearVertex()
	{
		for (int num = m_ValidList.size - 1; num >= 0; num--)
		{
			m_ValidList[num].FastClearVertex();
		}
		m_ValidList.Clear();
	}

	public void FillMesh()
	{
		for (int num = m_ValidList.size - 1; num >= 0; num--)
		{
			HUDMesh hUDMesh = m_ValidList[num];
			if (hUDMesh.IsDirty())
			{
				int oldSpriteNumb = hUDMesh.OldSpriteNumb;
				hUDMesh.UpdateLogic();
				int spriteNumb = hUDMesh.SpriteNumb;
				if (oldSpriteNumb != 0 && spriteNumb == 0)
				{
					m_bMeshDirty = true;
				}
				else if (oldSpriteNumb == 0 && spriteNumb != 0)
				{
					m_bMeshDirty = true;
				}
				if (spriteNumb == 0)
				{
					m_ValidList.RemoveAt(num);
					if (m_MeshFont != hUDMesh)
					{
						hUDMesh.CleanAllVertex();
					}
				}
			}
		}
	}

	public void OnCacelRender()
	{
		m_bMeshDirty = false;
	}

	public void RenderTo(CommandBuffer cmdBuffer)
	{
		m_bMeshDirty = false;
		if (m_ValidList.size == 0)
		{
			return;
		}
		Matrix4x4 identity = Matrix4x4.identity;
		int i = 0;
		for (int size = m_ValidList.size; i < size; i++)
		{
			HUDMesh hUDMesh = m_ValidList[i];
			if (hUDMesh.SpriteNumb > 0 && hUDMesh.Texture != null)
			{
				cmdBuffer.DrawMesh(hUDMesh.m_Mesh, identity, hUDMesh.m_mat);
			}
		}
	}
}
