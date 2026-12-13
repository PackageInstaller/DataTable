using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace UnityStandardAssets.ImageEffects;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PostEffectsBase : MonoBehaviour
{
	protected bool m_supportHdrTextures = true;

	protected bool m_supportDx11;

	protected bool m_isSupported = true;

	private readonly List<Material> m_createdMaterials = new List<Material>();

	protected PostProcessLayer m_postProcessLayer;

	protected Material CheckShaderAndCreateMaterial(Shader _1, Material _1)
	{
		if (!_1)
		{
			Debug.LogError("Missing shader in " + ToString());
			enabled = false;
			return null;
		}
		if (_1.isSupported && (bool)_1 && _1.shader == _1)
		{
			return _1;
		}
		if (!_1.isSupported)
		{
			NotSupported();
			Debug.LogError("The shader " + _1?.ToString() + " on effect " + ToString() + " is not supported on this platform!");
			return null;
		}
		_1 = new Material(_1);
		m_createdMaterials.Add(_1);
		_1.hideFlags = HideFlags.DontSave;
		return _1;
	}

	protected Material CreateMaterial(Shader _1, Material _1)
	{
		if (!_1)
		{
			Debug.Log("Missing shader in " + ToString());
			return null;
		}
		if ((bool)_1 && _1.shader == _1 && _1.isSupported)
		{
			return _1;
		}
		if (!_1.isSupported)
		{
			return null;
		}
		_1 = new Material(_1);
		m_createdMaterials.Add(_1);
		_1.hideFlags = HideFlags.DontSave;
		return _1;
	}

	protected void OnEnable()
	{
		m_isSupported = true;
		if (m_postProcessLayer == null)
		{
			m_postProcessLayer = gameObject.GetComponent<PostProcessLayer>();
		}
		if (m_postProcessLayer != null)
		{
			m_postProcessLayer.NoDirectToBackBuffer++;
		}
	}

	public virtual void OnDisable()
	{
		if (m_postProcessLayer != null)
		{
			m_postProcessLayer.NoDirectToBackBuffer--;
		}
	}

	protected virtual void OnDestroy()
	{
		RemoveCreatedMaterials();
	}

	private void RemoveCreatedMaterials()
	{
		while (m_createdMaterials.Count > 0)
		{
			Material obj = m_createdMaterials.get_Item(0);
			m_createdMaterials.RemoveAt(0);
			Object.Destroy(obj);
		}
	}

	protected bool CheckSupport()
	{
		return CheckSupport(_1: false);
	}

	public virtual bool CheckResources()
	{
		Debug.LogWarning("CheckResources () for " + ToString() + " should be overwritten.");
		return m_isSupported;
	}

	protected void Start()
	{
		CheckResources();
	}

	protected bool CheckSupport(bool _1)
	{
		m_isSupported = true;
		m_supportHdrTextures = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf);
		m_supportDx11 = SystemInfo.graphicsShaderLevel >= 50 && SystemInfo.supportsComputeShaders;
		if (!SystemInfo.supportsImageEffects)
		{
			NotSupported();
			return false;
		}
		if (_1 && !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth))
		{
			NotSupported();
			return false;
		}
		if (_1)
		{
			GetComponent<Camera>().depthTextureMode |= DepthTextureMode.Depth;
		}
		return true;
	}

	protected bool CheckSupport(bool _1, bool _1)
	{
		if (!CheckSupport(_1))
		{
			return false;
		}
		if (_1 && !m_supportHdrTextures)
		{
			NotSupported();
			return false;
		}
		return true;
	}

	public bool Dx11Support()
	{
		return m_supportDx11;
	}

	protected void ReportAutoDisable()
	{
		Debug.LogWarning("The image effect " + ToString() + " has been disabled as it's not supported on the current platform.");
	}

	public bool CheckShader(Shader _1)
	{
		Debug.Log("The shader " + _1?.ToString() + " on effect " + ToString() + " is not part of the Unity 3.2+ effects suite anymore. For best performance and quality, please ensure you are using the latest Standard Assets Image Effects (Pro only) package.");
		if (!_1.isSupported)
		{
			NotSupported();
			return false;
		}
		return false;
	}

	protected void NotSupported()
	{
		Debug.LogError("Is NotSupported" + ToString());
		enabled = false;
		m_isSupported = false;
	}

	protected Object GetObject(string _1)
	{
		if (ResourceManager.Instance != null)
		{
			return ResourceManager.Instance.LoadAssetSync<Object>(_1);
		}
		return null;
	}

	protected void DrawBorder(RenderTexture _1, Material _1)
	{
		RenderTexture.active = _1;
		bool flag = true;
		GL.PushMatrix();
		GL.LoadOrtho();
		for (int i = 0; i < _1.passCount; i++)
		{
			_1.SetPass(i);
			float y;
			float y2;
			if (flag)
			{
				y = 1f;
				y2 = 0f;
			}
			else
			{
				y = 0f;
				y2 = 1f;
			}
			float x = 0f + 1f / ((float)_1.width * 1f);
			float y3 = 0f;
			float y4 = 1f;
			GL.Begin(7);
			GL.TexCoord2(0f, y);
			GL.Vertex3(0f, y3, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(x, y3, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(x, y4, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(0f, y4, 0.1f);
			float x2 = 1f - 1f / ((float)_1.width * 1f);
			x = 1f;
			y3 = 0f;
			y4 = 1f;
			GL.TexCoord2(0f, y);
			GL.Vertex3(x2, y3, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(x, y3, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(x, y4, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(x2, y4, 0.1f);
			x = 1f;
			y3 = 0f;
			y4 = 0f + 1f / ((float)_1.height * 1f);
			GL.TexCoord2(0f, y);
			GL.Vertex3(0f, y3, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(x, y3, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(x, y4, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(0f, y4, 0.1f);
			x = 1f;
			y3 = 1f - 1f / ((float)_1.height * 1f);
			y4 = 1f;
			GL.TexCoord2(0f, y);
			GL.Vertex3(0f, y3, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(x, y3, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(x, y4, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(0f, y4, 0.1f);
			GL.End();
		}
		GL.PopMatrix();
	}
}
