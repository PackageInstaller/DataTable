using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers.Avatar;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class AniClipTemplate : ScriptableObject
{
	[Serializable]
	public class StateTemplate
	{
		public string stateName;

		[SerializeReference]
		public MotionTemplate motionTemplate;
	}

	[SerializeReference]
	public List<StateTemplate> states = new List<StateTemplate>();

	private List<AssetOperation> m_tempHandles;

	private Dictionary<long, ReferenceClip> m_tempReferenceClipDict = new Dictionary<long, ReferenceClip>();

	private Dictionary<long, long> m_oldTempReferenceIdMap = new Dictionary<long, long>();

	public static Dictionary<string, string> overrideLayerMap = new Dictionary<string, string> { { "cloth", "OverrideClothLayer" } };

	public void ConvertAnimatorController(AnimatorController animatorController, List<string> partNames, List<string> layerNames, List<AssetOperation> handles)
	{
		m_tempHandles = handles;
		for (int i = 0; i < partNames.Count; i++)
		{
			string partName = partNames.get_Item(i);
			AnimatorControllerLayer layer = animatorController.GetLayer(layerNames.get_Item(i));
			if (layer.syncedLayerIndex != -1)
			{
				foreach (StateTemplate state in states)
				{
					if (animatorController.GetLayer(layer.syncedLayerIndex).TryGetState(state.stateName, out var outState))
					{
						if (outState.motion is ClipMotion clipMotion)
						{
							ChildMotionTemplate childMotionTemplate = state.motionTemplate as ChildMotionTemplate;
							ClipMotion clipMotion2 = clipMotion.Copy();
							SetClipMotion(childMotionTemplate, clipMotion2, partName);
							layer.SetOverrideMotion(outState, clipMotion2);
						}
						else if (outState.motion is BlendTree blendTree)
						{
							BlendTreeTemplate blendTreeTemplate = state.motionTemplate as BlendTreeTemplate;
							BlendTree blendTree2 = blendTree.Copy();
							SetBlendTree(blendTreeTemplate, blendTree2, partName);
							layer.SetOverrideMotion(outState, blendTree2);
						}
					}
				}
			}
			if (!overrideLayerMap.TryGetValue(layerNames.get_Item(i), out var value))
			{
				continue;
			}
			AnimatorControllerLayer layer2 = animatorController.GetLayer(value);
			if (layer2.syncedLayerIndex == -1)
			{
				continue;
			}
			foreach (StateTemplate state2 in states)
			{
				if (animatorController.GetLayer(layer2.syncedLayerIndex).TryGetState(state2.stateName, out var outState2))
				{
					if (outState2.motion is ClipMotion clipMotion3)
					{
						ChildMotionTemplate childMotionTemplate2 = state2.motionTemplate as ChildMotionTemplate;
						ClipMotion clipMotion4 = clipMotion3.Copy();
						SetClipMotion(childMotionTemplate2, clipMotion4, partName);
						layer2.SetOverrideMotion(outState2, clipMotion4);
					}
					else if (outState2.motion is BlendTree blendTree3)
					{
						BlendTreeTemplate blendTreeTemplate2 = state2.motionTemplate as BlendTreeTemplate;
						BlendTree blendTree4 = blendTree3.Copy();
						SetBlendTree(blendTreeTemplate2, blendTree4, partName);
						layer2.SetOverrideMotion(outState2, blendTree4);
					}
				}
			}
		}
		m_tempHandles = null;
	}

	public void ReplaceReferenceId(AnimatorController animatorController)
	{
		if (animatorController == null)
		{
			return;
		}
		foreach (AnimatorControllerLayer layer in animatorController.layers)
		{
			if (layer.syncedLayerIndex != -1)
			{
				for (int i = 0; i < layer.overrideMotions.Count; i++)
				{
					StateMotionPair value = layer.overrideMotions.get_Item(i);
					if (value.motion is ClipMotion clipMotion)
					{
						ReplaceReferenceId(clipMotion);
					}
					else if (value.motion is BlendTree blendTree)
					{
						ReplaceReferenceId(blendTree);
					}
					layer.overrideMotions.set_Item(i, value);
				}
			}
			else
			{
				ReplaceReferenceId(layer.stateMachine);
			}
		}
	}

	public void ReplaceReferenceId(StateMotionPair stateMotionPair)
	{
		if (stateMotionPair.motion != null)
		{
			if (stateMotionPair.motion is ClipMotion clipMotion)
			{
				ReplaceReferenceId(clipMotion);
			}
			else if (stateMotionPair.motion is BlendTree blendTree)
			{
				ReplaceReferenceId(blendTree);
			}
		}
	}

	public void ReplaceReferenceId(StateMachine stateMachine)
	{
		if (stateMachine == null)
		{
			return;
		}
		foreach (State state in stateMachine.states)
		{
			ReplaceReferenceId(state);
		}
		foreach (StateMachine subStateMachine in stateMachine.subStateMachines)
		{
			ReplaceReferenceId(subStateMachine);
		}
	}

	public void ReplaceReferenceId(State state)
	{
		if (state != null)
		{
			if (state.motion is ClipMotion clipMotion)
			{
				ReplaceReferenceId(clipMotion);
			}
			else if (state.motion is BlendTree blendTree)
			{
				ReplaceReferenceId(blendTree);
			}
		}
	}

	public void ReplaceReferenceId(ClipMotion clipMotion)
	{
		if (clipMotion != null)
		{
			if (clipMotion.hasReferenceClipGroup)
			{
				clipMotion.referenceClipGroup.referenceId = m_oldTempReferenceIdMap.get_Item(clipMotion.referenceClipGroup.referenceId);
			}
			OverrideClipMotion[] overrideClipMotions = clipMotion.overrideClipMotions;
			foreach (OverrideClipMotion overrideClipMotion in overrideClipMotions)
			{
				ReplaceReferenceId(overrideClipMotion.clipMotion);
			}
		}
	}

	public void ReplaceReferenceId(BlendTree blendTree)
	{
		if (blendTree == null)
		{
			return;
		}
		for (int i = 0; i < blendTree.childMotions.Count; i++)
		{
			if (blendTree.childMotions.get_Item(i) is ClipMotion clipMotion)
			{
				ReplaceReferenceId(clipMotion);
			}
			else if (blendTree.childMotions.get_Item(i) is BlendTree blendTree2)
			{
				ReplaceReferenceId(blendTree2);
			}
		}
	}

	public void ConvertAnimatorControllerReferenceClip(AnimatorController animatorController, List<string> partNames, List<string> layerNames, List<AssetOperation> handles)
	{
		m_tempHandles = handles;
		int count = animatorController.referenceClips.Count;
		for (int i = 0; i < count; i++)
		{
			ReferenceClip referenceClip = new ReferenceClip
			{
				clipPaths = new List<string>(animatorController.referenceClips.get_Item(i).clipPaths),
				overrideTypeId = animatorController.referenceClips.get_Item(i).overrideTypeId
			};
			referenceClip.referenceId = referenceClip.GetHashCode();
			m_tempReferenceClipDict.Add(referenceClip.referenceId, referenceClip);
			m_oldTempReferenceIdMap.Add(animatorController.referenceClips.get_Item(i).referenceId, referenceClip.referenceId);
		}
		ReplaceReferenceId(animatorController);
		for (int j = 0; j < partNames.Count; j++)
		{
			string partName = partNames.get_Item(j);
			AnimatorControllerLayer layer = animatorController.GetLayer(layerNames.get_Item(j));
			if (layer.syncedLayerIndex == -1)
			{
				continue;
			}
			foreach (StateTemplate state in states)
			{
				if (!animatorController.GetLayer(layer.syncedLayerIndex).TryGetState(state.stateName, out var outState))
				{
					continue;
				}
				if (outState.motion is ClipMotion clipMotion)
				{
					ChildMotionTemplate childMotionTemplate = state.motionTemplate as ChildMotionTemplate;
					ClipMotion clipMotion2 = clipMotion.Copy();
					if (clipMotion.hasReferenceClipGroup)
					{
						clipMotion2.hasReferenceClipGroup = true;
						clipMotion2.referenceClipGroup = new ReferenceClipGroup
						{
							referenceId = clipMotion.referenceClipGroup.referenceId
						};
					}
					SetClipMotionReferenceClip(childMotionTemplate, clipMotion2, partName);
					layer.SetOverrideMotion(outState, clipMotion2);
				}
				else if (outState.motion is BlendTree blendTree)
				{
					BlendTreeTemplate blendTreeTemplate = state.motionTemplate as BlendTreeTemplate;
					BlendTree blendTree2 = blendTree.Copy();
					SetBlendTreeReferenceClip(blendTreeTemplate, blendTree2, partName);
					layer.SetOverrideMotion(outState, blendTree2);
				}
			}
		}
		animatorController.referenceClips = new List<ReferenceClip>(m_tempReferenceClipDict.Count);
		foreach (ReferenceClip value in m_tempReferenceClipDict.Values)
		{
			animatorController.referenceClips.Add(value);
		}
		m_oldTempReferenceIdMap.Clear();
		m_tempReferenceClipDict.Clear();
		m_tempHandles = null;
	}

	private void SetClipMotionReferenceClip(ChildMotionTemplate childMotionTemplate, ClipMotion clipMotion, string partName)
	{
		ReferenceClip referenceClip = null;
		if (clipMotion.hasReferenceClipGroup)
		{
			referenceClip = m_tempReferenceClipDict.get_Item(clipMotion.referenceClipGroup.referenceId);
		}
		string aniClipPath = CustomAniIndexerSOData.Instance.GetAniClipPath(partName, childMotionTemplate.matchNum, childMotionTemplate.aniName);
		if (!string.IsNullOrEmpty(aniClipPath))
		{
			if (referenceClip != null)
			{
				clipMotion.referenceClipGroup.clipIndex = referenceClip.clipPaths.Count;
				clipMotion.referenceClipGroup.referenceId = referenceClip.referenceId;
				referenceClip.clipPaths.Add(aniClipPath);
			}
			else
			{
				AssetOperation item = AssetManager.Instance.LoadAssetSync<AnimationClip>(aniClipPath, EAssetOperationModule.Battle);
				m_tempHandles.Add(item);
				clipMotion.clip = item.GetAsset<AnimationClip>();
			}
		}
		OverrideClipMotion[] array = new OverrideClipMotion[childMotionTemplate.overrideClipMotions.Count];
		for (int i = 0; i < childMotionTemplate.overrideClipMotions.Count; i++)
		{
			array[i] = new OverrideClipMotion();
			array[i].overrideTypeId = childMotionTemplate.overrideClipMotions.get_Item(i).overrideTypeId;
			string aniClipPath2 = CustomAniIndexerSOData.Instance.GetAniClipPath(partName, childMotionTemplate.matchNum, childMotionTemplate.aniName);
			if (string.IsNullOrEmpty(aniClipPath2))
			{
				continue;
			}
			ClipMotion clipMotion2 = new ClipMotion();
			clipMotion2.hasReferenceClipGroup = clipMotion.hasReferenceClipGroup;
			if (clipMotion2.hasReferenceClipGroup)
			{
				if (referenceClip != null)
				{
					clipMotion2.referenceClipGroup = new ReferenceClipGroup
					{
						referenceId = referenceClip.referenceId,
						clipIndex = referenceClip.clipPaths.Count
					};
					referenceClip.clipPaths.Add(aniClipPath);
				}
				else
				{
					AssetOperation item2 = AssetManager.Instance.LoadAssetSync<AnimationClip>(aniClipPath2, EAssetOperationModule.Battle);
					m_tempHandles.Add(item2);
					AnimationClip asset = item2.GetAsset<AnimationClip>();
					if (asset != null)
					{
						clipMotion2.clip = asset;
						array[i].clipMotion = clipMotion2;
					}
				}
			}
			array[i].clipMotion = clipMotion2;
		}
		clipMotion.overrideClipMotions = array;
	}

	private void SetBlendTreeReferenceClip(BlendTreeTemplate blendTreeTemplate, BlendTree blendTree, string partName)
	{
		int count = blendTree.childMotions.Count;
		for (int i = 0; i < count; i++)
		{
			if (blendTreeTemplate.childMotions[i] != null)
			{
				if (blendTree.childMotions.get_Item(i) is ClipMotion clipMotion)
				{
					SetClipMotionReferenceClip(blendTreeTemplate.childMotions[i] as ChildMotionTemplate, clipMotion, partName);
				}
				else if (blendTree.childMotions.get_Item(i) is BlendTree blendTree2)
				{
					SetBlendTreeReferenceClip(blendTreeTemplate.childMotions[i] as BlendTreeTemplate, blendTree2, partName);
				}
			}
		}
	}

	private void SetClipMotion(ChildMotionTemplate childMotionTemplate, ClipMotion clipMotion, string partName)
	{
		string aniClipPath = CustomAniIndexerSOData.Instance.GetAniClipPath(partName, childMotionTemplate.matchNum, childMotionTemplate.aniName);
		if (!string.IsNullOrEmpty(aniClipPath))
		{
			AssetOperation item = AssetManager.Instance.LoadAssetSync<AnimationClip>(aniClipPath, EAssetOperationModule.Battle);
			m_tempHandles.Add(item);
			clipMotion.clip = item.GetAsset<AnimationClip>();
		}
		OverrideClipMotion[] array = new OverrideClipMotion[childMotionTemplate.overrideClipMotions.Count];
		for (int i = 0; i < childMotionTemplate.overrideClipMotions.Count; i++)
		{
			array[i] = new OverrideClipMotion();
			array[i].overrideTypeId = childMotionTemplate.overrideClipMotions.get_Item(i).overrideTypeId;
			string aniClipPath2 = CustomAniIndexerSOData.Instance.GetAniClipPath(partName, childMotionTemplate.matchNum, childMotionTemplate.aniName);
			if (!string.IsNullOrEmpty(aniClipPath2))
			{
				AssetOperation item2 = AssetManager.Instance.LoadAssetSync<AnimationClip>(aniClipPath2, EAssetOperationModule.Battle);
				m_tempHandles.Add(item2);
				AnimationClip asset = item2.GetAsset<AnimationClip>();
				if (asset != null)
				{
					ClipMotion clipMotion2 = new ClipMotion();
					clipMotion2.clip = asset;
					array[i].clipMotion = clipMotion2;
				}
			}
		}
		clipMotion.overrideClipMotions = array;
	}

	private void SetBlendTree(BlendTreeTemplate blendTreeTemplate, BlendTree blendTree, string partName)
	{
		int count = blendTree.childMotions.Count;
		for (int i = 0; i < count; i++)
		{
			if (blendTreeTemplate.childMotions[i] != null)
			{
				if (blendTree.childMotions.get_Item(i) is ClipMotion clipMotion)
				{
					SetClipMotion(blendTreeTemplate.childMotions[i] as ChildMotionTemplate, clipMotion, partName);
				}
				else if (blendTree.childMotions.get_Item(i) is BlendTree blendTree2)
				{
					SetBlendTree(blendTreeTemplate.childMotions[i] as BlendTreeTemplate, blendTree2, partName);
				}
			}
		}
	}
}
