using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Story.Identity;

public class StoryObjectRegistry
{
	private readonly Dictionary<long, StoryObjectMarker> m_Markers = new Dictionary<long, StoryObjectMarker>();

	public void BuildFrom(Transform storyRoot, Transform contentRoot)
	{
		m_Markers.Clear();
		List<StoryObjectMarker> list = AzurCollectionPool<List<StoryObjectMarker>, StoryObjectMarker>.Get();
		if (storyRoot != null)
		{
			storyRoot.GetComponentsInChildren(includeInactive: true, list);
			RegisterAll(list);
		}
		if (contentRoot != null && contentRoot != storyRoot)
		{
			contentRoot.GetComponentsInChildren(includeInactive: true, list);
			RegisterAll(list);
		}
		AzurCollectionPool<List<StoryObjectMarker>, StoryObjectMarker>.Release(list);
	}

	private void RegisterAll(List<StoryObjectMarker> markers)
	{
		for (int i = 0; i < markers.Count; i++)
		{
			Register(markers.get_Item(i));
		}
	}

	public void Register(StoryObjectMarker marker)
	{
		if (!(marker == null) && marker.id != 0L)
		{
			if (m_Markers.TryGetValue(marker.id, out var value) && value != null && value != marker)
			{
				MJLog.LogError("[StoryProject][f{0}]:【对象身份】id 重复 id={1} 已有={2} 新={3}", Time.frameCount, marker.id, value.name, marker.name, ELogModule.Story);
			}
			m_Markers.set_Item(marker.id, marker);
		}
	}

	public void Unregister(StoryObjectMarker marker)
	{
		if (!(marker == null) && marker.id != 0L && m_Markers.TryGetValue(marker.id, out var value) && value == marker)
		{
			m_Markers.Remove(marker.id);
		}
	}

	public StoryObjectMarker ResolveMarker(long id)
	{
		if (id == 0L)
		{
			return null;
		}
		if (!m_Markers.TryGetValue(id, out var value))
		{
			return null;
		}
		if (value == null)
		{
			m_Markers.Remove(id);
			return null;
		}
		return value;
	}

	public Transform Resolve(long id)
	{
		StoryObjectMarker storyObjectMarker = ResolveMarker(id);
		if (!(storyObjectMarker != null))
		{
			return null;
		}
		return storyObjectMarker.transform;
	}

	public Transform ResolveMounted(long id)
	{
		StoryObjectMarker storyObjectMarker = ResolveMarker(id);
		if (storyObjectMarker == null || storyObjectMarker.isStub)
		{
			return null;
		}
		return storyObjectMarker.transform;
	}

	public Transform ResolveRef(in StoryObjectRef reference)
	{
		Transform transform = ResolveMounted(reference.ownerId);
		if (transform == null)
		{
			return null;
		}
		return PathResolver.ResolveTransformSilent(transform, reference.localPath);
	}

	public void Clear()
	{
		m_Markers.Clear();
	}
}
