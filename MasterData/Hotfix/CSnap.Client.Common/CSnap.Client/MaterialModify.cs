using System;
using UnityEngine;

namespace CSnap.Client;

public struct MaterialModify : IDisposable
{
	private static MaterialPropertyBlock prop1 = new MaterialPropertyBlock();

	private static MaterialPropertyBlock prop2 = new MaterialPropertyBlock();

	private static MaterialPropertyBlock prop3 = new MaterialPropertyBlock();

	private Renderer _renderer;

	private bool _reset;

	private int m_MaterialIndex1;

	private int m_MaterialIndex2;

	private int m_MaterialIndex3;

	public MaterialModify(Renderer renderer, bool reset = false, int materialIndex1 = -1)
	{
		_renderer = renderer;
		_reset = reset;
		m_MaterialIndex1 = materialIndex1;
		m_MaterialIndex2 = (m_MaterialIndex3 = -1);
		if (renderer != null)
		{
			if (UnityUtil.GetMaterialCount(renderer) > materialIndex1)
			{
				renderer.GetPropertyBlock(prop1, materialIndex1);
			}
			if (_reset)
			{
				_ = 0;
			}
		}
	}

	public void SetColor(int propertyID, Color newColor)
	{
		if (m_MaterialIndex1 > -1)
		{
			prop1.SetColor(propertyID, newColor);
		}
		if (m_MaterialIndex2 > -1)
		{
			prop2.SetColor(propertyID, newColor);
		}
		if (m_MaterialIndex3 > -1)
		{
			prop3.SetColor(propertyID, newColor);
		}
	}

	public void Dispose()
	{
		if (_renderer == null)
		{
			return;
		}
		if (_reset)
		{
			if (m_MaterialIndex1 > -1)
			{
				_renderer.SetPropertyBlock(null, m_MaterialIndex1);
			}
			if (m_MaterialIndex2 > -1)
			{
				_renderer.SetPropertyBlock(null, m_MaterialIndex2);
			}
			if (m_MaterialIndex3 > -1)
			{
				_renderer.SetPropertyBlock(null, m_MaterialIndex3);
			}
		}
		else
		{
			if (m_MaterialIndex1 > -1)
			{
				_renderer.SetPropertyBlock(prop1, m_MaterialIndex1);
			}
			if (m_MaterialIndex2 > -1)
			{
				_renderer.SetPropertyBlock(prop2, m_MaterialIndex2);
			}
			if (m_MaterialIndex3 > -1)
			{
				_renderer.SetPropertyBlock(prop3, m_MaterialIndex3);
			}
		}
		_renderer = null;
	}
}
