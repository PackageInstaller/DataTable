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

public class DormProcessDynaItemControl : MonoBehaviour
{
	public enum ENoActiveClipAction
	{
		Hide,
		Destroy
	}

	public bool BindPlayer = true;

	public GameObject Target;

	public GameObject DynaItem;

	public ENoActiveClipAction NoActiveClipAction;

	[NonSerialized]
	public GameObject DynaItemSource;

	[NonSerialized]
	public DormProcessDynaItemApplyData PreviewData;

	public AnimancerComponent PlayableAnimancer;

	[NonSerialized]
	private AnimationClip m_CurrentAnimClip;

	private WeaponDissolveControl WeaponDissolveCtl;

	public void OnDestroy()
	{
		DestroyDynaItem();
	}

	public bool TryApplyConfig(DormProcessDynaItemApplyData data, bool setAnim = true)
	{
		if (data == null || !data.IsValid())
		{
			return false;
		}
		PreviewData = data;
		EnsureDynaItem(data.ItemPrefab);
		if (DynaItem == null)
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
		DynaItem.transform.SetParent(transform ?? base.transform, worldPositionStays: false);
		if (data.AnimClip != null)
		{
			DynaItem.transform.localPosition = Vector3.zero;
			DynaItem.transform.localEulerAngles = Vector3.zero;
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
			DynaItem.transform.localPosition = data.PositionOffset;
			DynaItem.transform.localEulerAngles = data.RotationOffset;
		}
		if (!DynaItem.activeSelf)
		{
			DynaItem.SetActive(value: true);
		}
		return true;
	}

	public void RefreshPreviewInEditor(DormProcessDynaItemApplyData data)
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
			DestroyDynaItem();
		}
		else
		{
			TryApplyConfig(PreviewData);
		}
	}

	public void HandleNoActiveClip()
	{
		StopAnimation();
		if (!(DynaItem == null))
		{
			if (NoActiveClipAction == ENoActiveClipAction.Destroy)
			{
				DestroyDynaItem();
			}
			else if (WeaponDissolveCtl != null)
			{
				WeaponDissolveCtl.StartToDisappear();
			}
			else if (DynaItem.activeSelf)
			{
				DynaItem.SetActive(value: false);
			}
		}
	}

	public void DestroyDynaItem()
	{
		if (DynaItem == null)
		{
			DynaItemSource = null;
			return;
		}
		OnDynamicRenderer(DynaItem, AddRenderer: false);
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(DynaItem);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(DynaItem);
		}
		DynaItem = null;
		DynaItemSource = null;
		PlayableAnimancer = null;
		m_CurrentAnimClip = null;
		WeaponDissolveCtl = null;
	}

	private void EnsureDynaItem(GameObject itemPrefab)
	{
		if (!(itemPrefab == null) && (!(DynaItem != null) || !(DynaItemSource == itemPrefab)))
		{
			DestroyDynaItem();
			GameObject gameObject = UnityEngine.Object.Instantiate(itemPrefab);
			gameObject.name = itemPrefab.name;
			gameObject.SetActive(value: false);
			DynaItem = gameObject;
			DynaItemSource = itemPrefab;
			WeaponDissolveCtl = DynaItem.GetComponentInChildren<WeaponDissolveControl>(includeInactive: true);
			Animator orAddComponentInChildren = DynaItem.GetOrAddComponentInChildren<Animator>();
			PlayableAnimancer = DynaItem.GetOrAddComponentInChildren<AnimancerComponent>();
			PlayableAnimancer.Animator = orAddComponentInChildren;
			PlayableAnimancer.ActionOnDisable = AnimancerComponent.DisableAction.Pause;
			OnDynamicRenderer(DynaItem, AddRenderer: true);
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
		if (WeaponDissolveCtl != null)
		{
			WeaponDissolveCtl.weapon?.SetActive(value: true);
		}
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

	private Transform ResolveBindTarget(DormProcessDynaItemApplyData data)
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
