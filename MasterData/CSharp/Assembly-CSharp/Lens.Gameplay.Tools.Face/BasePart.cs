using System;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Tools.Face;

[ExecuteInEditMode]
public class BasePart : MonoBehaviour
{
	protected static readonly int m_baseMap = Shader.PropertyToID("_BaseMap");

	protected static readonly int m_baseMap_ST = Shader.PropertyToID("_BaseMap_ST");

	protected string m_part;

	protected MeshRenderer m_renderer;

	[Header("贴图索引")]
	public int index = -1;

	public bool common;

	protected int m_lastIndex = -1;

	protected bool m_lastCommon;

	protected AssetOperation m_textureHandle;

	protected Material m_partMat;

	[NonSerialized]
	private FaceExpression m_ownerFace;

	public string Part
	{
		get
		{
			return m_part;
		}
		set
		{
			m_part = value;
		}
	}

	public MeshRenderer Renderer
	{
		get
		{
			return m_renderer;
		}
		set
		{
			m_renderer = value;
		}
	}

	protected FaceExpression OwnerFace
	{
		get
		{
			if (!m_ownerFace)
			{
				return m_ownerFace = GetComponentInParent<FaceExpression>();
			}
			return m_ownerFace;
		}
	}

	public virtual void OnEnable()
	{
		m_lastIndex = -1;
	}

	private void OnDestroy()
	{
		if (m_partMat != null)
		{
			m_partMat.DestroyRendererGet("Transform2dPart");
		}
	}

	public bool IsSetup()
	{
		if ((bool)m_renderer)
		{
			return !string.IsNullOrEmpty(m_part);
		}
		return false;
	}

	public virtual void UpdatePart(string genus, string subgenus, string character, int overrideIndex = int.MinValue, bool overrideCommon = false)
	{
		if (IsSetup())
		{
			if (overrideIndex == int.MinValue)
			{
				UpdateTexture(genus, subgenus, character, index, common);
			}
			else
			{
				UpdateTexture(genus, subgenus, character, overrideIndex, overrideCommon);
			}
		}
	}

	private void UpdateTexture(string genus, string subgenus, string character, int newIndex, bool newCommon)
	{
		if (newIndex == m_lastIndex && newCommon == m_lastCommon)
		{
			return;
		}
		m_lastIndex = newIndex;
		m_lastCommon = newCommon;
		if (newIndex < 0)
		{
			m_renderer.enabled = false;
			return;
		}
		string text = (newCommon ? "Common" : character);
		FaceTextureInfo info = FaceTextureConfig.Instance.GetInfo("Common", text, m_part, newIndex);
		Transform2dPart transform2dPart = this as Transform2dPart;
		Debug.Log($"<color=green>[Transform2dPart]</color> <color=grey>{OwnerFace?.name}</color> texInfo:({text},{m_part},{newIndex}) transparency:{transform2dPart?.transparency}");
		if (!info.IsValid())
		{
			m_renderer.enabled = false;
			return;
		}
		m_renderer.enabled = true;
		m_textureHandle.Dispose();
		m_textureHandle = AssetManager.Instance.LoadAssetSync<Texture>(info.Path, EAssetOperationModule.Render);
		m_partMat = m_renderer.MaterialGet("Transform2dPart");
		m_partMat.SetTexture(m_baseMap, m_textureHandle.GetAsset<Texture>());
		m_partMat.SetVector(m_baseMap_ST, info.st);
	}

	public void ReleaseTex()
	{
		m_textureHandle.Dispose();
	}
}
