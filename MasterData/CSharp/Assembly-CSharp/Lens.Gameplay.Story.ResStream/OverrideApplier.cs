using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Gameplay.Story.Identity;
using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

public class OverrideApplier
{
	private readonly AddedComponentRestorer m_Restorer = new AddedComponentRestorer();

	public void Apply(in OverrideRestoreData data, Transform instanceRoot)
	{
		List<Component> list = AzurCollectionPool<List<Component>, Component>.Get();
		List<Transform> list2 = AzurCollectionPool<List<Transform>, Transform>.Get();
		List<Component> list3 = AzurCollectionPool<List<Component>, Component>.Get();
		List<Transform> list4 = AzurCollectionPool<List<Transform>, Transform>.Get();
		ResolveRemovedComponents(in data, instanceRoot, list);
		ResolveChildNodes(in data, instanceRoot, list2);
		ResolveEnabledComponents(in data, instanceRoot, list3);
		ResolveAddedNodes(in data, instanceRoot, list4);
		ApplyRemovedComponents(list);
		ApplyChildStates(in data, list2);
		ApplyEnabledStates(in data, list3);
		ApplyAddedComponents(in data, list4);
		AzurCollectionPool<List<Component>, Component>.Release(list);
		AzurCollectionPool<List<Transform>, Transform>.Release(list2);
		AzurCollectionPool<List<Component>, Component>.Release(list3);
		AzurCollectionPool<List<Transform>, Transform>.Release(list4);
	}

	private void ResolveRemovedComponents(in OverrideRestoreData data, Transform instanceRoot, List<Component> outComps)
	{
		if (data.removedComponents == null)
		{
			return;
		}
		RemovedComponentRecord[] removedComponents = data.removedComponents;
		for (int i = 0; i < removedComponents.Length; i++)
		{
			RemovedComponentRecord removedComponentRecord = removedComponents[i];
			Transform transform = PathResolver.ResolveTransform(instanceRoot, removedComponentRecord.nodePath, instanceRoot);
			if (transform == null)
			{
				outComps.Add(null);
				continue;
			}
			Component component = FindNthComponentOfType(transform, removedComponentRecord.componentType, removedComponentRecord.nthComp);
			if (component == null)
			{
				LogMissing("删组件", removedComponentRecord.componentType, transform);
			}
			outComps.Add(component);
		}
	}

	private void ResolveChildNodes(in OverrideRestoreData data, Transform instanceRoot, List<Transform> outNodes)
	{
		if (data.childStates != null)
		{
			ChildStateRecord[] childStates = data.childStates;
			for (int i = 0; i < childStates.Length; i++)
			{
				ChildStateRecord childStateRecord = childStates[i];
				outNodes.Add(PathResolver.ResolveTransform(instanceRoot, childStateRecord.childPath, instanceRoot));
			}
		}
	}

	private void ResolveEnabledComponents(in OverrideRestoreData data, Transform instanceRoot, List<Component> outComps)
	{
		if (data.enabledStates == null)
		{
			return;
		}
		EnabledStateRecord[] enabledStates = data.enabledStates;
		for (int i = 0; i < enabledStates.Length; i++)
		{
			EnabledStateRecord enabledStateRecord = enabledStates[i];
			Transform transform = PathResolver.ResolveTransform(instanceRoot, enabledStateRecord.componentPath, instanceRoot);
			if (transform == null)
			{
				outComps.Add(null);
				continue;
			}
			Component component = FindNthComponentOfType(transform, enabledStateRecord.componentType, enabledStateRecord.nthComp);
			if (component == null)
			{
				LogMissing("组件开关", enabledStateRecord.componentType, transform);
			}
			outComps.Add(component);
		}
	}

	private void ResolveAddedNodes(in OverrideRestoreData data, Transform instanceRoot, List<Transform> outNodes)
	{
		if (data.addedComponents != null)
		{
			AddedComponentRecord[] addedComponents = data.addedComponents;
			for (int i = 0; i < addedComponents.Length; i++)
			{
				AddedComponentRecord addedComponentRecord = addedComponents[i];
				outNodes.Add(PathResolver.ResolveTransform(instanceRoot, addedComponentRecord.nodePath, instanceRoot));
			}
		}
		if (data.addedFollowTargets != null)
		{
			AddedFollowTargetRecord[] addedFollowTargets = data.addedFollowTargets;
			for (int i = 0; i < addedFollowTargets.Length; i++)
			{
				AddedFollowTargetRecord addedFollowTargetRecord = addedFollowTargets[i];
				outNodes.Add(PathResolver.ResolveTransform(instanceRoot, addedFollowTargetRecord.nodePath, instanceRoot));
			}
		}
		if (data.addedStoryActorFollowTargets != null)
		{
			AddedStoryActorFollowTargetRecord[] addedStoryActorFollowTargets = data.addedStoryActorFollowTargets;
			for (int i = 0; i < addedStoryActorFollowTargets.Length; i++)
			{
				AddedStoryActorFollowTargetRecord addedStoryActorFollowTargetRecord = addedStoryActorFollowTargets[i];
				outNodes.Add(PathResolver.ResolveTransform(instanceRoot, addedStoryActorFollowTargetRecord.nodePath, instanceRoot));
			}
		}
		if (data.addedFollowTargetLists != null)
		{
			AddedFollowTargetListRecord[] addedFollowTargetLists = data.addedFollowTargetLists;
			for (int i = 0; i < addedFollowTargetLists.Length; i++)
			{
				AddedFollowTargetListRecord addedFollowTargetListRecord = addedFollowTargetLists[i];
				outNodes.Add(PathResolver.ResolveTransform(instanceRoot, addedFollowTargetListRecord.nodePath, instanceRoot));
			}
		}
	}

	private void ApplyRemovedComponents(List<Component> comps)
	{
		for (int i = 0; i < comps.Count; i++)
		{
			if (!(comps.get_Item(i) == null))
			{
				DestroyInstanceObject(comps.get_Item(i));
			}
		}
	}

	private void ApplyChildStates(in OverrideRestoreData data, List<Transform> nodes)
	{
		for (int i = 0; i < nodes.Count; i++)
		{
			Transform transform = nodes.get_Item(i);
			if (!(transform == null))
			{
				ChildStateRecord childStateRecord = data.childStates[i];
				if (childStateRecord.isDestroy)
				{
					DestroyInstanceObject(transform.gameObject);
				}
				else
				{
					transform.gameObject.SetActive(childStateRecord.isActive);
				}
			}
		}
	}

	private void ApplyEnabledStates(in OverrideRestoreData data, List<Component> comps)
	{
		for (int i = 0; i < comps.Count; i++)
		{
			Component component = comps.get_Item(i);
			if (component == null)
			{
				continue;
			}
			EnabledStateRecord enabledStateRecord = data.enabledStates[i];
			if (!(component is Behaviour behaviour))
			{
				if (!(component is Renderer renderer))
				{
					if (component is Collider collider)
					{
						collider.enabled = enabledStateRecord.isEnabled;
					}
					else
					{
						MJLog.LogError("[StoryProject][f{0}]:【流式加载】重放组件开关类型不支持 type={1}", Time.frameCount, enabledStateRecord.componentType, ELogModule.Story);
					}
				}
				else
				{
					renderer.enabled = enabledStateRecord.isEnabled;
				}
			}
			else
			{
				behaviour.enabled = enabledStateRecord.isEnabled;
			}
		}
	}

	private void ApplyAddedComponents(in OverrideRestoreData data, List<Transform> nodes)
	{
		int num = 0;
		if (data.addedComponents != null)
		{
			AddedComponentRecord[] addedComponents = data.addedComponents;
			for (int i = 0; i < addedComponents.Length; i++)
			{
				AddedComponentRecord rec = addedComponents[i];
				Transform transform = nodes.get_Item(num++);
				if (!(transform == null))
				{
					m_Restorer.Restore(transform.gameObject, in rec);
				}
			}
		}
		if (data.addedFollowTargets != null)
		{
			AddedFollowTargetRecord[] addedFollowTargets = data.addedFollowTargets;
			for (int i = 0; i < addedFollowTargets.Length; i++)
			{
				AddedFollowTargetRecord rec2 = addedFollowTargets[i];
				Transform transform2 = nodes.get_Item(num++);
				if (!(transform2 == null))
				{
					m_Restorer.Restore(transform2.gameObject, in rec2);
				}
			}
		}
		if (data.addedStoryActorFollowTargets != null)
		{
			AddedStoryActorFollowTargetRecord[] addedStoryActorFollowTargets = data.addedStoryActorFollowTargets;
			for (int i = 0; i < addedStoryActorFollowTargets.Length; i++)
			{
				AddedStoryActorFollowTargetRecord rec3 = addedStoryActorFollowTargets[i];
				Transform transform3 = nodes.get_Item(num++);
				if (!(transform3 == null))
				{
					m_Restorer.Restore(transform3.gameObject, in rec3);
				}
			}
		}
		if (data.addedFollowTargetLists == null)
		{
			return;
		}
		AddedFollowTargetListRecord[] addedFollowTargetLists = data.addedFollowTargetLists;
		for (int i = 0; i < addedFollowTargetLists.Length; i++)
		{
			AddedFollowTargetListRecord rec4 = addedFollowTargetLists[i];
			Transform transform4 = nodes.get_Item(num++);
			if (!(transform4 == null))
			{
				m_Restorer.Restore(transform4.gameObject, in rec4);
			}
		}
	}

	private static Component FindNthComponentOfType(Transform node, string componentType, int nthComp)
	{
		List<Component> list = AzurCollectionPool<List<Component>, Component>.Get();
		node.GetComponents(list);
		Component result = null;
		int num = 0;
		foreach (Component item in list)
		{
			if (!(item == null) && item.GetType().Name.MEquals(componentType))
			{
				if (num == nthComp)
				{
					result = item;
					break;
				}
				num++;
			}
		}
		AzurCollectionPool<List<Component>, Component>.Release(list);
		return result;
	}

	private static void DestroyInstanceObject(Object target)
	{
		Object.Destroy(target);
	}

	private static void LogMissing(string what, string componentType, Transform node)
	{
		MJLog.LogError("[StoryProject][f{0}]:【流式加载】重放{1}未找到目标 type={2} node={3}", Time.frameCount, what, componentType, node.name, ELogModule.Story);
	}
}
