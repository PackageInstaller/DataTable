using System.Collections.Generic;
using GPUSkinInstancing;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
[RequireComponent(typeof(GPUSkinInstancingPreview))]
public class EffectInstancingAvatar : MonoBehaviour
{
	public GPUSkinInstancingPreview preview;

	public SimpleAnimStateMachine animStateMachine;

	public TextAsset bonePlayerBytes;

	public List<bool> rendererEnabledFrames;

	public List<float> dissolveRangeFrames;

	private BoneAnimPlayer m_bonePlayer;

	private MaterialPropertyBlock m_PropertyBlock;

	private int m_LastVatFrame = -1;

	private void OnValidate()
	{
		if ((object)preview == null)
		{
			preview = GetComponent<GPUSkinInstancingPreview>();
		}
	}

	private void OnEnable()
	{
		preview = GetComponent<GPUSkinInstancingPreview>();
		m_LastVatFrame = -1;
	}

	private void OnDisable()
	{
		preview = null;
	}

	private void Start()
	{
		Update();
		LateUpdate();
	}

	private void Update()
	{
		RefreshStateTransition();
	}

	private void LateUpdate()
	{
		RefreshBoneAnimation();
		ApplyVatFrameEffects();
	}

	private void RefreshStateTransition()
	{
		if (!animStateMachine)
		{
			return;
		}
		int currentAnimIndex = preview.CurrentAnimIndex;
		if (currentAnimIndex < 0 || currentAnimIndex >= animStateMachine.stateTransitions.Count)
		{
			return;
		}
		SimpleAnimState simpleAnimState = animStateMachine.stateTransitions.get_Item(currentAnimIndex);
		if (!string.IsNullOrEmpty(simpleAnimState.nextAnimName))
		{
			float animLength = simpleAnimState.animLength;
			if (preview.GetPlayTimeOffset() >= animLength * 0.9f)
			{
				preview.PlayAnimation(simpleAnimState.nextAnimName);
			}
		}
	}

	private void RefreshBoneAnimation()
	{
		if (m_bonePlayer == null)
		{
			if (!bonePlayerBytes)
			{
				return;
			}
			m_bonePlayer = new BoneAnimPlayer();
			m_bonePlayer.Initialize(bonePlayerBytes, transform);
			m_bonePlayer.Deserialize();
		}
		int currentAnimIndex = preview.CurrentAnimIndex;
		float currentFrameTime = preview.GetCurrentFrameTime();
		m_bonePlayer.RefreshAllBonesInterpolated(currentAnimIndex, currentFrameTime);
	}

	private void ApplyVatFrameEffects()
	{
		if (Application.isPlaying && !(preview == null) && TryGetVatFrame(out var vatFrame) && vatFrame != m_LastVatFrame)
		{
			m_LastVatFrame = vatFrame;
			RefreshRendererEnabled(vatFrame);
			RefreshDissolveRange(vatFrame);
		}
	}

	private bool TryGetVatFrame(out int vatFrame)
	{
		vatFrame = 0;
		int totalFrameCount = preview.TotalFrameCount;
		if (totalFrameCount <= 0)
		{
			return false;
		}
		IReadOnlyList<AnimInfo> animInfos = preview.AnimInfos;
		int currentAnimIndex = preview.CurrentAnimIndex;
		if (animInfos != null && currentAnimIndex >= 0 && currentAnimIndex < animInfos.Count)
		{
			vatFrame = animInfos.get_Item(currentAnimIndex).frameRange.x + Mathf.FloorToInt(preview.GetCurrentFrameTime());
		}
		else
		{
			int frameRate = preview.FrameRate;
			if (frameRate <= 0)
			{
				return false;
			}
			vatFrame = Mathf.FloorToInt(preview.GetPlayTimeOffset() * (float)frameRate);
		}
		if (vatFrame < 0)
		{
			vatFrame = 0;
		}
		if (vatFrame >= totalFrameCount)
		{
			vatFrame = totalFrameCount - 1;
		}
		return true;
	}

	private void RefreshRendererEnabled(int vatFrame)
	{
		if (rendererEnabledFrames == null || rendererEnabledFrames.Count == 0)
		{
			return;
		}
		IReadOnlyList<MeshRenderer> meshRenderers = preview.MeshRenderers;
		if (meshRenderers == null || meshRenderers.Count == 0)
		{
			return;
		}
		int totalFrameCount = preview.TotalFrameCount;
		int count = meshRenderers.Count;
		for (int i = 0; i < count; i++)
		{
			int num = i * totalFrameCount + vatFrame;
			if (num < 0 || num >= rendererEnabledFrames.Count)
			{
				continue;
			}
			MeshRenderer meshRenderer = meshRenderers.get_Item(i);
			if (!(meshRenderer == null))
			{
				bool flag = rendererEnabledFrames.get_Item(num);
				if (meshRenderer.enabled != flag)
				{
					meshRenderer.enabled = flag;
				}
			}
		}
	}

	private void RefreshDissolveRange(int _vatFrame)
	{
		if (dissolveRangeFrames == null || dissolveRangeFrames.Count == 0)
		{
			return;
		}
		IReadOnlyList<MeshRenderer> meshRenderers = preview.MeshRenderers;
		if (meshRenderers == null || meshRenderers.Count == 0)
		{
			return;
		}
		int totalFrameCount = preview.TotalFrameCount;
		if (m_PropertyBlock == null)
		{
			m_PropertyBlock = new MaterialPropertyBlock();
		}
		for (int i = 0; i < meshRenderers.Count; i++)
		{
			int num = i * totalFrameCount + _vatFrame;
			if (num >= 0 && num < dissolveRangeFrames.Count)
			{
				MeshRenderer meshRenderer = meshRenderers.get_Item(i);
				if (!(meshRenderer == null))
				{
					m_PropertyBlock.Clear();
					meshRenderer.GetPropertyBlock(m_PropertyBlock);
					m_PropertyBlock.SetFloat(MaterialPropId.DissolveRange, dissolveRangeFrames.get_Item(num));
					meshRenderer.SetPropertyBlock(m_PropertyBlock);
				}
			}
		}
		preview.MarkAnimationInfoDirty();
	}
}
