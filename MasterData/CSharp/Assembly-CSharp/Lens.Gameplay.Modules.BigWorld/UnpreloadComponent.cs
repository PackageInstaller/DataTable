using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class UnpreloadComponent
{
	private static Dictionary<int, HashSet<long>> m_modelDics = new Dictionary<int, HashSet<long>>(128);

	private static Dictionary<int, HashSet<long>> m_animatorConfigDics = new Dictionary<int, HashSet<long>>(128);

	private static Dictionary<int, HashSet<long>> m_effectDics = new Dictionary<int, HashSet<long>>(128);

	private static Dictionary<int, HashSet<long>> m_graphDics = new Dictionary<int, HashSet<long>>(128);

	private static Dictionary<int, HashSet<long>> m_fsmDics = new Dictionary<int, HashSet<long>>(128);

	private static Dictionary<int, HashSet<long>> m_timelineDics = new Dictionary<int, HashSet<long>>(128);

	private static Dictionary<int, HashSet<long>> m_textureDics = new Dictionary<int, HashSet<long>>(128);

	private static Dictionary<int, HashSet<long>> m_mountControlDics = new Dictionary<int, HashSet<long>>(128);

	private static Dictionary<int, HashSet<long>> m_characterControlDics = new Dictionary<int, HashSet<long>>(128);

	private static Dictionary<int, HashSet<long>> m_bakeAnimationDics = new Dictionary<int, HashSet<long>>(128);

	private static Dictionary<int, HashSet<long>> m_animatorTimelineDics = new Dictionary<int, HashSet<long>>(128);

	private static HashSet<int> m_new_mark_ids = new HashSet<int>(16);

	private static void AddNewMarkId(int markIndex)
	{
		m_new_mark_ids.Add(markIndex);
	}

	public static void AddModelMark(long index, int markIndex)
	{
		if (!m_modelDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_modelDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void AddEffectMark(long index, int markIndex)
	{
		if (!m_effectDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_effectDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void AddFsmMark(long index, int markIndex)
	{
		if (!m_fsmDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_fsmDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void AddMountControlMark(long index, int markIndex)
	{
		if (!m_mountControlDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_mountControlDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void AddCharacterControlMark(long index, int markIndex)
	{
		if (!m_characterControlDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_characterControlDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void AddBakeAnimationMark(long index, int markIndex)
	{
		if (!m_bakeAnimationDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_bakeAnimationDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void AddGraphMark(long index, int markIndex)
	{
		if (!m_graphDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_graphDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void AddTimelineMark(long index, int markIndex)
	{
		if (!m_timelineDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_timelineDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void AddTextureMark(long index, int markIndex)
	{
		if (!m_textureDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_textureDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void AddAnimatorConfigMark(long index, int markIndex)
	{
		if (!m_animatorConfigDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_animatorConfigDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void AddAnimatorTimelineMark(long index, int markIndex)
	{
		if (!m_animatorTimelineDics.TryGetValue(markIndex, out var value))
		{
			value = new HashSet<long>();
			m_animatorTimelineDics.Add(markIndex, value);
		}
		value.Add(index);
		AddNewMarkId(markIndex);
	}

	public static void MarkAllReference()
	{
		foreach (int new_mark_id in m_new_mark_ids)
		{
			if (m_modelDics.TryGetValue(new_mark_id, out var value))
			{
				foreach (long item in value)
				{
					ModelManager.MarkReference(item, new_mark_id);
				}
			}
			if (m_effectDics.TryGetValue(new_mark_id, out value))
			{
				foreach (long item2 in value)
				{
					EffectManager.MarkReference(item2, new_mark_id);
				}
			}
			if (m_graphDics.TryGetValue(new_mark_id, out value))
			{
				foreach (long item3 in value)
				{
					GraphManager.MarkReference(item3, new_mark_id);
				}
			}
			if (m_timelineDics.TryGetValue(new_mark_id, out value))
			{
				foreach (long item4 in value)
				{
					TimelineManager.MarkReference(item4, new_mark_id);
				}
			}
			if (m_textureDics.TryGetValue(new_mark_id, out value))
			{
				foreach (long item5 in value)
				{
					TextureManager.MarkReference(item5, new_mark_id);
				}
			}
			if (m_fsmDics.TryGetValue(new_mark_id, out value))
			{
				foreach (long item6 in value)
				{
					FSMManager.MarkReference(item6, new_mark_id);
				}
			}
			if (m_animatorConfigDics.TryGetValue(new_mark_id, out value))
			{
				foreach (long item7 in value)
				{
					AnimatorControllerManager.MarkReference(item7, new_mark_id);
				}
			}
			if (m_animatorTimelineDics.TryGetValue(new_mark_id, out value))
			{
				foreach (long item8 in value)
				{
					AnimatorTimelineManager.MarkReference(item8, new_mark_id);
				}
			}
			if (m_mountControlDics.TryGetValue(new_mark_id, out value))
			{
				foreach (long item9 in value)
				{
					MountControlConfigManager.MarkReference(item9, new_mark_id);
				}
			}
			if (m_characterControlDics.TryGetValue(new_mark_id, out value))
			{
				foreach (long item10 in value)
				{
					CharacterControlConfigManager.MarkReference(item10, new_mark_id);
				}
			}
			if (!m_bakeAnimationDics.TryGetValue(new_mark_id, out value))
			{
				continue;
			}
			foreach (long item11 in value)
			{
				BakeAnimationConfigManager.MarkReference(item11, new_mark_id);
			}
		}
		m_new_mark_ids.Clear();
	}

	public static void UnmarkReference(int markIndex)
	{
		HashSet<long> value = null;
		if (m_modelDics.TryGetValue(markIndex, out value))
		{
			foreach (long item in value)
			{
				ModelManager.UnmarkReference(item, markIndex);
			}
			m_modelDics.Remove(markIndex);
		}
		if (m_effectDics.TryGetValue(markIndex, out value))
		{
			foreach (long item2 in value)
			{
				EffectManager.UnmarkReference(item2, markIndex);
			}
			m_effectDics.Remove(markIndex);
		}
		if (m_graphDics.TryGetValue(markIndex, out value))
		{
			foreach (long item3 in value)
			{
				GraphManager.UnmarkReference(item3, markIndex);
			}
			m_graphDics.Remove(markIndex);
		}
		if (m_timelineDics.TryGetValue(markIndex, out value))
		{
			foreach (long item4 in value)
			{
				TimelineManager.UnmarkReference(item4, markIndex);
			}
			m_timelineDics.Remove(markIndex);
		}
		if (m_textureDics.TryGetValue(markIndex, out value))
		{
			foreach (long item5 in value)
			{
				TextureManager.UnmarkReference(item5, markIndex);
			}
			m_textureDics.Remove(markIndex);
		}
		if (m_fsmDics.TryGetValue(markIndex, out value))
		{
			foreach (long item6 in value)
			{
				FSMManager.UnmarkReference(item6, markIndex);
			}
			m_fsmDics.Remove(markIndex);
		}
		if (m_animatorConfigDics.TryGetValue(markIndex, out value))
		{
			foreach (long item7 in value)
			{
				AnimatorControllerManager.UnmarkReference(item7, markIndex);
			}
			m_animatorConfigDics.Remove(markIndex);
		}
		if (m_animatorTimelineDics.TryGetValue(markIndex, out value))
		{
			foreach (long item8 in value)
			{
				AnimatorTimelineManager.UnMarkReference(item8, markIndex);
			}
			m_animatorTimelineDics.Remove(markIndex);
		}
		if (m_mountControlDics.TryGetValue(markIndex, out value))
		{
			foreach (long item9 in value)
			{
				MountControlConfigManager.UnmarkReference(item9, markIndex);
			}
			m_mountControlDics.Remove(markIndex);
		}
		if (m_characterControlDics.TryGetValue(markIndex, out value))
		{
			foreach (long item10 in value)
			{
				CharacterControlConfigManager.UnmarkReference(item10, markIndex);
			}
			m_characterControlDics.Remove(markIndex);
		}
		if (m_bakeAnimationDics.TryGetValue(markIndex, out value))
		{
			foreach (long item11 in value)
			{
				BakeAnimationConfigManager.UnmarkReference(item11, markIndex);
			}
			m_bakeAnimationDics.Remove(markIndex);
		}
		SkillConfigManager.UnmarkSkillReference(markIndex);
		SkillConfigManager.UnmarkBulletReference(markIndex);
		SkillConfigManager.UnmarkElementReference(markIndex);
	}

	public static void UnloadEffect(int markIndex)
	{
		if (!m_effectDics.TryGetValue(markIndex, out var value))
		{
			return;
		}
		foreach (long item in value)
		{
			EffectManager.UnloadEffect(item);
		}
	}

	public static void UnloadTimeline(int markIndex)
	{
		if (!m_timelineDics.TryGetValue(markIndex, out var value))
		{
			return;
		}
		foreach (long item in value)
		{
			TimelineManager.UnmarkReference(item, markIndex);
		}
	}
}
