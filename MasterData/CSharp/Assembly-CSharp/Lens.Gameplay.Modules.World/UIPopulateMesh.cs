using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.World;

public class UIPopulateMesh : MaskableGraphic
{
	[SerializeField]
	private Texture m_Texture;

	public Func<Texture> GetTexture;

	public Action<VertexHelper> PopulateMesh;

	public override Texture mainTexture
	{
		get
		{
			if (GetTexture != null)
			{
				return GetTexture();
			}
			if (m_Texture == null && material != null && material.mainTexture != null)
			{
				return material.mainTexture;
			}
			if (!(m_Texture == null))
			{
				return m_Texture;
			}
			return Graphic.WhiteTexture;
		}
	}

	public Texture texture
	{
		get
		{
			return m_Texture;
		}
		set
		{
			if (!(m_Texture == value))
			{
				m_Texture = value;
				SetVerticesDirty();
				SetMaterialDirty();
			}
		}
	}

	public void RefreshMap()
	{
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		if (PopulateMesh != null)
		{
			PopulateMesh(vh);
		}
	}
}
