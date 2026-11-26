using System.Collections.Generic;
using SoftMasking;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class LRendererMaskBridge : UIBehaviour, IClippable, IMaskable
{
	private const int kWarmupApplyFrames = 3;

	private static readonly int s_RectMaskEnabled = Shader.PropertyToID("_RendererRectMaskEnabled");

	private static readonly int s_RectMaskValid = Shader.PropertyToID("_RendererRectMaskValid");

	private static readonly int s_RectMaskRect = Shader.PropertyToID("_RendererClipRect");

	private static readonly int s_RectMaskSoftness = Shader.PropertyToID("_RendererClipSoftness");

	private static readonly int s_RectMaskWorldToCanvas = Shader.PropertyToID("_RendererWorldToCanvas");

	private static readonly int s_SoftMask0 = Shader.PropertyToID("_SoftMask0");

	private static readonly int s_SoftMask1 = Shader.PropertyToID("_SoftMask1");

	private static readonly int s_SoftMask2 = Shader.PropertyToID("_SoftMask2");

	private static readonly int s_SoftMask3 = Shader.PropertyToID("_SoftMask3");

	private static readonly int s_SoftMaskRects = Shader.PropertyToID("_SoftMask_Rects");

	private static readonly int s_SoftMaskUVRects = Shader.PropertyToID("_SoftMask_UVRects");

	private static readonly int s_SoftMaskWorldToMasks = Shader.PropertyToID("_SoftMask_WorldToMasks");

	private static readonly int s_SoftMaskSdfParams = Shader.PropertyToID("_SoftMask_SDFParams");

	private static readonly int s_SoftMaskDepth = Shader.PropertyToID("_SoftMask_Depth");

	private static readonly int s_SoftMaskEffect = Shader.PropertyToID("_SoftMask_Effect");

	private static readonly int s_SoftMaskUIST = Shader.PropertyToID("_SoftMask_UIST");

	private static MaterialPropertyBlock s_PropertyBlock;

	private static readonly List<Renderer> s_TempRenderers = new List<Renderer>();

	private static readonly List<SoftMask> s_TempSoftMasks = new List<SoftMask>();

	private static readonly List<Mask> s_TempMasks = new List<Mask>();

	private static readonly List<Material> s_TempReleaseMaterials = new List<Material>();

	private static readonly HashSet<Material> s_SeenMaterials = new HashSet<Material>();

	private readonly List<Renderer> m_Renderers = new List<Renderer>();

	private readonly HashSet<Material> m_KeywordMaterials = new HashSet<Material>();

	private readonly List<LRendererMaskStackCache.Candidate> m_TextureMaskCandidates = new List<LRendererMaskStackCache.Candidate>();

	private readonly List<LRendererMaskStackCache.Candidate> m_TempTextureMaskCandidates = new List<LRendererMaskStackCache.Candidate>();

	private RectMask2D m_ParentRectMask;

	private LRendererMaskStackCache.Entry m_MaskStackEntry;

	private Canvas m_RootCanvas;

	private Rect m_ClipRect;

	private Vector2 m_ClipSoftness;

	private bool m_ClipValid = true;

	private bool m_RenderersDirty = true;

	private bool m_MaskValuesApplied;

	private bool m_WillRenderSubscribed;

	private bool m_CombinedSignatureInitialized;

	private int m_LastCombinedSignature;

	private int m_PendingInitialApplyFrames;

	private static MaterialPropertyBlock PropertyBlock => s_PropertyBlock ?? (s_PropertyBlock = new MaterialPropertyBlock());

	public RectTransform rectTransform => transform as RectTransform;

	protected override void Awake()
	{
		base.Awake();
		SetRenderersDirty();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		SetRenderersDirty();
		m_PendingInitialApplyFrames = 3;
		m_ClipValid = true;
		RecalculateClipping();
		SeedRectMaskClip();
		RecalculateMasking();
		ApplyMaskValues(force: true);
		UpdateWillRenderSubscription();
	}

	protected override void OnDisable()
	{
		SetWillRenderSubscribed(subscribe: false);
		RectMask2D parentRectMask = m_ParentRectMask;
		m_ParentRectMask = null;
		if (parentRectMask != null)
		{
			parentRectMask.RemoveClippable(this);
		}
		ReleaseMaskStackEntry();
		ClearMaskPropertyBlocksOnDisable();
		base.OnDisable();
	}

	protected override void OnDestroy()
	{
		if (m_MaskValuesApplied)
		{
			DisableMaskKeysOnRenderers();
			m_MaskValuesApplied = false;
		}
		ReleaseSoftMaskKeywords();
		ReleaseMaskStackEntry();
		SetWillRenderSubscribed(subscribe: false);
		base.OnDestroy();
	}

	protected override void OnTransformParentChanged()
	{
		base.OnTransformParentChanged();
		InvalidateCanvasCache();
		m_PendingInitialApplyFrames = 3;
		RecalculateClipping();
		RecalculateMasking();
		ApplyMaskValues(force: true);
	}

	protected override void OnCanvasHierarchyChanged()
	{
		base.OnCanvasHierarchyChanged();
		InvalidateCanvasCache();
		m_PendingInitialApplyFrames = 3;
		RecalculateClipping();
		RecalculateMasking();
		ApplyMaskValues(force: true);
	}

	private void OnTransformChildrenChanged()
	{
		SetRenderersDirty();
		ApplyMaskValues(force: true);
	}

	public void RecalculateClipping()
	{
		RectMask2D rectMask2D = (isActiveAndEnabled ? MaskUtilities.GetRectMaskForClippable(this) : null);
		if (m_ParentRectMask == rectMask2D)
		{
			UpdateWillRenderSubscription();
			return;
		}
		RectMask2D parentRectMask = m_ParentRectMask;
		m_ParentRectMask = null;
		if (parentRectMask != null)
		{
			parentRectMask.RemoveClippable(this);
		}
		m_ParentRectMask = rectMask2D;
		if (m_ParentRectMask != null && m_ParentRectMask.IsActive())
		{
			m_ParentRectMask.AddClippable(this);
			SeedRectMaskClip();
		}
		else
		{
			m_ClipRect = new Rect(-32767f, -32767f, 65534f, 65534f);
			m_ClipSoftness = Vector2.zero;
			m_ClipValid = true;
		}
		InvalidateCombinedSignature();
		UpdateWillRenderSubscription();
	}

	public void RecalculateMasking()
	{
		RebuildTextureMaskCandidates();
		ReplaceMaskStackEntry();
		InvalidateCombinedSignature();
		ApplyMaskValues(force: true);
		UpdateWillRenderSubscription();
	}

	public void Cull(Rect clipRect, bool validRect)
	{
	}

	public void SetClipRect(Rect value, bool validRect)
	{
		m_ClipRect = value;
		m_ClipValid = validRect;
		InvalidateCombinedSignature();
		if (isActiveAndEnabled)
		{
			ApplyMaskValues(force: true);
		}
	}

	public void SetClipSoftness(Vector2 clipSoftness)
	{
		if (!(m_ClipSoftness == clipSoftness))
		{
			m_ClipSoftness = clipSoftness;
			InvalidateCombinedSignature();
			if (isActiveAndEnabled)
			{
				ApplyMaskValues(force: true);
			}
		}
	}

	public void SetRenderersDirty()
	{
		m_RenderersDirty = true;
		InvalidateCombinedSignature();
	}

	public void RefreshMaskParents()
	{
		RecalculateClipping();
		RecalculateMasking();
		ApplyMaskValues(force: true);
	}

	private void RebuildTextureMaskCandidates()
	{
		BuildTextureMaskCandidates(m_TextureMaskCandidates);
	}

	private void BuildTextureMaskCandidates(List<LRendererMaskStackCache.Candidate> candidates)
	{
		candidates.Clear();
		Transform transform = MaskUtilities.FindRootSortOverrideCanvas(base.transform);
		Transform parent = base.transform.parent;
		while (parent != null)
		{
			s_TempSoftMasks.Clear();
			parent.GetComponents(s_TempSoftMasks);
			SoftMask softMask = ((s_TempSoftMasks.Count > 0) ? s_TempSoftMasks.get_Item(0) : null);
			s_TempSoftMasks.Clear();
			if (softMask != null)
			{
				candidates.Add(new LRendererMaskStackCache.Candidate(softMask, parent.GetComponent<Graphic>(), hardMask: false));
			}
			else
			{
				s_TempMasks.Clear();
				parent.GetComponents(s_TempMasks);
				Mask mask = ((s_TempMasks.Count > 0) ? s_TempMasks.get_Item(0) : null);
				s_TempMasks.Clear();
				if (mask != null)
				{
					candidates.Add(new LRendererMaskStackCache.Candidate(mask, mask.graphic, hardMask: true));
				}
			}
			if (!(parent == transform))
			{
				parent = parent.parent;
				continue;
			}
			break;
		}
	}

	private void RefreshTextureMaskCandidatesIfChanged()
	{
		m_TempTextureMaskCandidates.Clear();
		BuildTextureMaskCandidates(m_TempTextureMaskCandidates);
		bool flag = m_TextureMaskCandidates.Count == m_TempTextureMaskCandidates.Count;
		if (flag)
		{
			for (int i = 0; i < m_TextureMaskCandidates.Count; i++)
			{
				LRendererMaskStackCache.Candidate candidate = m_TextureMaskCandidates.get_Item(i);
				LRendererMaskStackCache.Candidate candidate2 = m_TempTextureMaskCandidates.get_Item(i);
				if (candidate.Component != candidate2.Component || candidate.Graphic != candidate2.Graphic)
				{
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			m_TextureMaskCandidates.Clear();
			m_TextureMaskCandidates.AddRange(m_TempTextureMaskCandidates);
			ReplaceMaskStackEntry();
			InvalidateCombinedSignature();
			m_PendingInitialApplyFrames = 3;
		}
		m_TempTextureMaskCandidates.Clear();
	}

	private void ReplaceMaskStackEntry()
	{
		ReleaseMaskStackEntry();
		m_MaskStackEntry = LRendererMaskStackCache.Acquire(m_TextureMaskCandidates, GetRootCanvas());
	}

	private void ReleaseMaskStackEntry()
	{
		if (m_MaskStackEntry != null)
		{
			LRendererMaskStackCache.Release(m_MaskStackEntry);
			m_MaskStackEntry = null;
		}
	}

	private void OnWillRenderCanvases()
	{
		if (isActiveAndEnabled)
		{
			bool flag = m_PendingInitialApplyFrames > 0;
			RefreshTextureMaskCandidatesIfChanged();
			bool force = false;
			if (flag)
			{
				force = m_PendingInitialApplyFrames >= 3;
				m_PendingInitialApplyFrames--;
			}
			ApplyMaskValues(force);
			UpdateWillRenderSubscription();
		}
	}

	private void ApplyMaskValues(bool force)
	{
		if (!isActiveAndEnabled)
		{
			return;
		}
		m_MaskStackEntry?.Update();
		CollectRenderersIfNeeded();
		int num = CalculateCombinedSignature();
		if (!force && m_CombinedSignatureInitialized && num == m_LastCombinedSignature)
		{
			return;
		}
		m_LastCombinedSignature = num;
		m_CombinedSignatureInitialized = true;
		int num2 = ((m_MaskStackEntry != null) ? m_MaskStackEntry.ActiveDepth : (-1));
		bool flag = m_ParentRectMask != null;
		if (!flag && num2 < 0)
		{
			ClearMaskPropertyBlocks();
			return;
		}
		SyncSoftMaskKeywords(num2 >= 0);
		if (m_Renderers.Count == 0)
		{
			return;
		}
		Vector4 value = (flag ? GetCanvasClipRect() : new Vector4(-32767f, -32767f, 32767f, 32767f));
		Vector2 vector = (flag ? m_ClipSoftness : Vector2.zero);
		Matrix4x4 value2 = (flag ? GetRectMaskWorldToCanvasMatrix() : Matrix4x4.identity);
		for (int i = 0; i < m_Renderers.Count; i++)
		{
			Renderer renderer = m_Renderers.get_Item(i);
			if (renderer == null)
			{
				m_RenderersDirty = true;
				continue;
			}
			renderer.AZGetPropertyBlock("LRendererMaskBridge", PropertyBlock);
			PropertyBlock.SetFloat(s_RectMaskEnabled, flag ? 1f : 0f);
			PropertyBlock.SetFloat(s_RectMaskValid, m_ClipValid ? 1f : 0f);
			PropertyBlock.SetVector(s_RectMaskRect, value);
			PropertyBlock.SetVector(s_RectMaskSoftness, vector);
			PropertyBlock.SetMatrix(s_RectMaskWorldToCanvas, value2);
			PropertyBlock.SetFloat(s_SoftMaskDepth, num2);
			PropertyBlock.SetFloat(s_SoftMaskEffect, (num2 >= 0) ? 1f : 0f);
			if (m_MaskStackEntry != null)
			{
				PropertyBlock.SetVector(s_SoftMaskUIST, m_MaskStackEntry.RootCanvasST);
				PropertyBlock.SetTexture(s_SoftMask0, GetMaskTexture(0));
				PropertyBlock.SetTexture(s_SoftMask1, GetMaskTexture(1));
				PropertyBlock.SetTexture(s_SoftMask2, GetMaskTexture(2));
				PropertyBlock.SetTexture(s_SoftMask3, GetMaskTexture(3));
				PropertyBlock.SetVectorArray(s_SoftMaskRects, m_MaskStackEntry.Rects);
				PropertyBlock.SetVectorArray(s_SoftMaskUVRects, m_MaskStackEntry.UVRects);
				PropertyBlock.SetMatrixArray(s_SoftMaskWorldToMasks, m_MaskStackEntry.WorldToMasks);
				PropertyBlock.SetFloatArray(s_SoftMaskSdfParams, m_MaskStackEntry.SdfParams);
			}
			renderer.AZSetPropertyBlock("LRendererMaskBridge", PropertyBlock);
		}
		m_MaskValuesApplied = true;
	}

	private Texture GetMaskTexture(int index)
	{
		Texture texture = ((m_MaskStackEntry != null) ? m_MaskStackEntry.Textures[index] : null);
		if (!(texture != null))
		{
			return Texture2D.whiteTexture;
		}
		return texture;
	}

	private int CalculateCombinedSignature()
	{
		int num = 17;
		num = num * 31 + ((m_ParentRectMask != null) ? m_ParentRectMask.GetInstanceID() : 0);
		num = num * 31 + m_ClipRect.GetHashCode();
		num = num * 31 + m_ClipSoftness.GetHashCode();
		num = num * 31 + m_ClipValid.GetHashCode();
		num = num * 31 + ((m_MaskStackEntry != null) ? m_MaskStackEntry.Version : 0);
		Canvas rootCanvas = GetRootCanvas();
		num = num * 31 + ((rootCanvas != null) ? rootCanvas.transform.localToWorldMatrix.GetHashCode() : 0);
		num = num * 31 + ((rootCanvas != null) ? rootCanvas.pixelRect.GetHashCode() : 0);
		Canvas rectMaskCanvas = GetRectMaskCanvas();
		num = num * 31 + ((rectMaskCanvas != null) ? rectMaskCanvas.transform.worldToLocalMatrix.GetHashCode() : 0);
		for (int i = 0; i < m_Renderers.Count; i++)
		{
			Renderer renderer = m_Renderers.get_Item(i);
			Material material = ((renderer != null) ? renderer.sharedMaterial : null);
			num = num * 31 + ((material != null) ? material.GetInstanceID() : 0);
		}
		return num;
	}

	private void ClearMaskPropertyBlocks()
	{
		ReleaseSoftMaskKeywords();
		if (m_MaskValuesApplied)
		{
			DisableMaskKeysOnRenderers();
			m_MaskValuesApplied = false;
		}
	}

	private void ClearMaskPropertyBlocksOnDisable()
	{
		ReleaseSoftMaskKeywords();
		if (m_MaskValuesApplied && gameObject.activeInHierarchy)
		{
			DisableMaskKeysOnRenderers();
			m_MaskValuesApplied = false;
		}
	}

	public void ReapplyPropertyBlockValues()
	{
		if (m_MaskValuesApplied)
		{
			InvalidateCombinedSignature();
			ApplyMaskValues(force: true);
		}
	}

	private void SyncSoftMaskKeywords(bool textureMaskActive)
	{
		if (!textureMaskActive)
		{
			ReleaseSoftMaskKeywords();
			return;
		}
		s_SeenMaterials.Clear();
		for (int i = 0; i < m_Renderers.Count; i++)
		{
			Renderer renderer = m_Renderers.get_Item(i);
			Material material = ((renderer != null) ? renderer.sharedMaterial : null);
			if (!(material == null))
			{
				if (m_KeywordMaterials.Add(material))
				{
					LSoftMaskKeywordTracker.Acquire(material);
				}
				else
				{
					LSoftMaskKeywordTracker.EnsureEnabled(material);
				}
				s_SeenMaterials.Add(material);
			}
		}
		if (m_KeywordMaterials.Count > s_SeenMaterials.Count)
		{
			s_TempReleaseMaterials.Clear();
			foreach (Material keywordMaterial in m_KeywordMaterials)
			{
				if (keywordMaterial == null || !s_SeenMaterials.Contains(keywordMaterial))
				{
					s_TempReleaseMaterials.Add(keywordMaterial);
				}
			}
			for (int j = 0; j < s_TempReleaseMaterials.Count; j++)
			{
				Material material2 = s_TempReleaseMaterials.get_Item(j);
				if (m_KeywordMaterials.Remove(material2))
				{
					LSoftMaskKeywordTracker.Release(material2);
				}
			}
			s_TempReleaseMaterials.Clear();
		}
		s_SeenMaterials.Clear();
	}

	private void ReleaseSoftMaskKeywords()
	{
		foreach (Material keywordMaterial in m_KeywordMaterials)
		{
			LSoftMaskKeywordTracker.Release(keywordMaterial);
		}
		m_KeywordMaterials.Clear();
	}

	private void DisableMaskKeysOnRenderers()
	{
		for (int i = 0; i < m_Renderers.Count; i++)
		{
			Renderer renderer = m_Renderers.get_Item(i);
			if (!(renderer == null) && !(renderer.GetComponentInParent<LRendererMaskBridge>(includeInactive: true) != this))
			{
				renderer.AZGetPropertyBlock("LRendererMaskBridge", PropertyBlock);
				PropertyBlock.SetFloat(s_RectMaskEnabled, 0f);
				PropertyBlock.SetFloat(s_RectMaskValid, 1f);
				PropertyBlock.SetFloat(s_SoftMaskDepth, -1f);
				PropertyBlock.SetFloat(s_SoftMaskEffect, 0f);
				renderer.AZSetPropertyBlock("LRendererMaskBridge", PropertyBlock);
			}
		}
	}

	private void CollectRenderersIfNeeded()
	{
		if (!m_RenderersDirty)
		{
			return;
		}
		m_Renderers.Clear();
		GetComponentsInChildren(includeInactive: true, s_TempRenderers);
		for (int i = 0; i < s_TempRenderers.Count; i++)
		{
			Renderer renderer = s_TempRenderers.get_Item(i);
			if (!(renderer == null) && !(renderer.GetComponentInParent<LRendererMaskBridge>() != this))
			{
				m_Renderers.Add(renderer);
			}
		}
		s_TempRenderers.Clear();
		m_RenderersDirty = false;
	}

	private void UpdateWillRenderSubscription()
	{
		bool willRenderSubscribed = isActiveAndEnabled && (m_ParentRectMask != null || m_MaskStackEntry != null || m_PendingInitialApplyFrames > 0);
		SetWillRenderSubscribed(willRenderSubscribed);
	}

	private void SetWillRenderSubscribed(bool subscribe)
	{
		if (m_WillRenderSubscribed != subscribe)
		{
			m_WillRenderSubscribed = subscribe;
			if (subscribe)
			{
				Canvas.willRenderCanvases += OnWillRenderCanvases;
			}
			else
			{
				Canvas.willRenderCanvases -= OnWillRenderCanvases;
			}
		}
	}

	private void InvalidateCanvasCache()
	{
		m_RootCanvas = null;
		InvalidateCombinedSignature();
		m_MaskStackEntry?.Invalidate();
	}

	private void InvalidateCombinedSignature()
	{
		m_CombinedSignatureInitialized = false;
	}

	private void SeedRectMaskClip()
	{
		if (!(m_ParentRectMask == null) && m_ParentRectMask.IsActive())
		{
			m_ClipRect = m_ParentRectMask.canvasRect;
			m_ClipSoftness = m_ParentRectMask.softness;
			m_ClipValid = true;
			InvalidateCombinedSignature();
		}
	}

	private Vector4 GetCanvasClipRect()
	{
		if (!m_ClipValid)
		{
			return Vector4.zero;
		}
		return new Vector4(m_ClipRect.xMin, m_ClipRect.yMin, m_ClipRect.xMax, m_ClipRect.yMax);
	}

	private Canvas GetRectMaskCanvas()
	{
		Canvas canvas = ((m_ParentRectMask != null) ? m_ParentRectMask.GetComponentInParent<Canvas>() : null);
		if (!(canvas != null))
		{
			return null;
		}
		return canvas.rootCanvas;
	}

	private Matrix4x4 GetRectMaskWorldToCanvasMatrix()
	{
		Canvas rectMaskCanvas = GetRectMaskCanvas();
		if (!(rectMaskCanvas != null))
		{
			return Matrix4x4.identity;
		}
		return rectMaskCanvas.transform.worldToLocalMatrix;
	}

	private Canvas GetRootCanvas()
	{
		if (m_RootCanvas != null)
		{
			return m_RootCanvas;
		}
		Canvas componentInParent = GetComponentInParent<Canvas>();
		m_RootCanvas = ((componentInParent != null) ? componentInParent.rootCanvas : null);
		return m_RootCanvas;
	}
}
