using System;
using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Framework.Animancer;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessDynaPropControl : MonoBehaviour
{
	public enum ENoActiveClipAction
	{
		Hide,
		Destroy
	}

	public bool BindPlayer = true;

	public GameObject Target;

	public GameObject DynaProp;

	public ENoActiveClipAction NoActiveClipAction;

	[NonSerialized]
	public GameObject DynaPropSource;

	[NonSerialized]
	public DormProcessDynaPropApplyData PreviewData;

	public AnimancerComponent PlayableAnimancer;

	[NonSerialized]
	private AnimationClip m_CurrentAnimClip;

	public void OnDestroy()
	{
		DestroyDynaProp();
	}

	public bool TryApplyConfig(DormProcessDynaPropApplyData data, bool setAnim = true)
	{
		if (data == null || !data.IsValid())
		{
			return false;
		}
		PreviewData = data;
		EnsureDynaProp(data.ItemPrefab);
		if (DynaProp == null)
		{
			return false;
		}
		if (Target == null && BindPlayer && Application.isPlaying)
		{
			List<DormProcessCharacterActor> characterActors = AzurWorld.DormProcessMgr.Section.layout.characterActors;
			if (characterActors != null && characterActors.Count > 0)
			{
				Target = AzurWorld.DormProcessMgr.Section.layout.characterActors.get_Item(0).GetEntityGo;
			}
		}
		Transform transform = ResolveBindTarget(data);
		DynaProp.transform.SetParent(transform ?? base.transform, worldPositionStays: false);
		if (data.AnimClip != null)
		{
			DynaProp.transform.localPosition = Vector3.zero;
			DynaProp.transform.localEulerAngles = Vector3.zero;
			if (setAnim)
			{
				PlayAnimation(data.AnimClip);
			}
		}
		else
		{
			if (setAnim)
			{
				StopAnimation();
			}
			DynaProp.transform.localPosition = data.PositionOffset;
			DynaProp.transform.localEulerAngles = data.RotationOffset;
		}
		if (!DynaProp.activeSelf)
		{
			DynaProp.SetActive(value: true);
		}
		return true;
	}

	public void RefreshPreviewInEditor(DormProcessDynaPropApplyData data)
	{
		if (!Application.isPlaying)
		{
			PreviewData = data;
			RefreshPreviewInEditor();
		}
	}

	public void RefreshPreviewInEditor()
	{
		if (Application.isPlaying)
		{
			return;
		}
		if (Target == null && BindPlayer)
		{
			DormProcessCharacterActor componentInChildren = transform.parent.parent.GetComponentInChildren<DormProcessCharacterActor>();
			if (componentInChildren != null)
			{
				Target = componentInChildren.GetEntityGo;
			}
		}
		if (PreviewData == null || !PreviewData.IsValid() || Target == null)
		{
			DestroyDynaProp();
		}
		else
		{
			TryApplyConfig(PreviewData);
		}
	}

	public void HandleNoActiveClip()
	{
		StopAnimation();
		if (!(DynaProp == null))
		{
			if (NoActiveClipAction == ENoActiveClipAction.Destroy)
			{
				DestroyDynaProp();
			}
			else if (DynaProp.activeSelf)
			{
				DynaProp.SetActive(value: false);
			}
		}
	}

	public void DestroyDynaProp()
	{
		if (DynaProp == null)
		{
			DynaPropSource = null;
			return;
		}
		OnDynamicRenderer(DynaProp, AddRenderer: false);
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(DynaProp);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(DynaProp);
		}
		DynaProp = null;
		DynaPropSource = null;
		PlayableAnimancer = null;
		m_CurrentAnimClip = null;
	}

	private void EnsureDynaProp(GameObject itemPrefab)
	{
		if (!(itemPrefab == null) && (!(DynaProp != null) || !(DynaPropSource == itemPrefab)))
		{
			DestroyDynaProp();
			GameObject gameObject = UnityEngine.Object.Instantiate(itemPrefab);
			gameObject.name = itemPrefab.name;
			gameObject.SetActive(value: false);
			DynaProp = gameObject;
			DynaPropSource = itemPrefab;
			Animator orAddComponentInChildren = DynaProp.GetOrAddComponentInChildren<Animator>();
			PlayableAnimancer = DynaProp.GetOrAddComponentInChildren<AnimancerComponent>();
			PlayableAnimancer.Animator = orAddComponentInChildren;
			PlayableAnimancer.ActionOnDisable = AnimancerComponent.DisableAction.Pause;
			OnDynamicRenderer(DynaProp, AddRenderer: true);
		}
	}

	private void OnDynamicRenderer(GameObject target, bool AddRenderer)
	{
		if (!Application.isPlaying)
		{
			return;
		}
		HomeDormRole homeDormRole = AzurWorld.HomeDormMgr.OnGetDormRole();
		if (homeDormRole == null || homeDormRole.Entity == null || !(homeDormRole.Entity.entity is AliveEntity aliveEntity))
		{
			return;
		}
		RenderBevAgent renderBevAgent = aliveEntity.model.agentProxy.Get<RenderBevAgent>();
		if (renderBevAgent == null)
		{
			return;
		}
		Renderer[] componentsInChildren = target.transform.GetComponentsInChildren<Renderer>();
		foreach (Renderer r in componentsInChildren)
		{
			if (AddRenderer)
			{
				renderBevAgent.AddDynamicRenderer(r);
			}
			else
			{
				renderBevAgent.RemoveDynamicRenderer(r);
			}
		}
	}

	private void PlayAnimation(AnimationClip clip)
	{
		if (!(clip == null) && !(PlayableAnimancer == null))
		{
			AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(0);
			AnimancerState orCreate = PlayableAnimancer.States.GetOrCreate(clip);
			if (animancerLayer.CurrentState != orCreate || !(m_CurrentAnimClip == clip))
			{
				orCreate.Speed = 1f;
				orCreate.NormalizedTime = 0f;
				PlayableAnimancer.Play(orCreate, 0f);
				PlayableAnimancer.Evaluate();
				m_CurrentAnimClip = clip;
			}
		}
	}

	public void Play(AnimationClip clip, float fadeTime = 0.25f, float startTimeNormalized = 0f, float speed = 1f)
	{
		if (clip == null || PlayableAnimancer == null)
		{
			return;
		}
		AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(0);
		AnimancerState orCreate = PlayableAnimancer.States.GetOrCreate(clip);
		bool flag = animancerLayer.CurrentState == orCreate;
		if (flag && fadeTime == 0f && orCreate.FadeSpeed > 0f)
		{
			orCreate.Stop();
			flag = false;
		}
		if (!flag)
		{
			orCreate.Speed = speed;
			orCreate.NormalizedTime = startTimeNormalized;
			DestroyNonPlayingState(orCreate);
			PlayableAnimancer.Play(orCreate, fadeTime);
			if (startTimeNormalized == 0f)
			{
				PlayableAnimancer.Evaluate();
			}
		}
	}

	private void DestroyNonPlayingState(AnimancerState exceptState = null)
	{
		AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(0);
		for (int num = animancerLayer.ChildCount - 1; num >= 0; num--)
		{
			AnimancerState child = animancerLayer.GetChild(num);
			if (child != null && child != exceptState && !child.IsPlaying)
			{
				child.Destroy();
			}
		}
	}

	private void StopAnimation()
	{
		m_CurrentAnimClip = null;
		if (!(PlayableAnimancer == null))
		{
			PlayableAnimancer.Stop();
		}
	}

	private Transform ResolveBindTarget(DormProcessDynaPropApplyData data)
	{
		if (Target == null)
		{
			return null;
		}
		Transform transform = Target.transform;
		if (!data.BindTargetChild || string.IsNullOrEmpty(data.BindNodePath))
		{
			return transform;
		}
		Transform transform2 = transform.Find(data.BindNodePath);
		if (!(transform2 != null))
		{
			return transform;
		}
		return transform2;
	}

	public void CheckActorLoaded()
	{
	}
}
