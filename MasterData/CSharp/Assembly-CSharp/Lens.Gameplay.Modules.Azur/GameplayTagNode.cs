using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class GameplayTagNode : IClass
{
	private string m_tagName;

	private string m_completeTag;

	private int m_hashCode;

	private HashSet<int> m_parentHashCodes = new HashSet<int>();

	private int m_uniqueParentHashCode;

	private GameplayTagNode m_parent;

	private Dictionary<string, GameplayTagNode> m_tagName2ChildDict = new Dictionary<string, GameplayTagNode>();

	private GameplayTag m_gameplayTag;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public HashSet<int> ParentHashCodes => m_parentHashCodes;

	public GameplayTag GameplayTag => m_gameplayTag;

	public int TagHashCode => m_hashCode;

	public string Tag => m_completeTag;

	public string TagName => m_tagName;

	public int UniqueParentHashCode => m_uniqueParentHashCode;

	public void OnReset()
	{
		foreach (GameplayTagNode value in m_tagName2ChildDict.Values)
		{
			ClassManager.Free(value);
		}
		m_tagName2ChildDict.Clear();
		m_parentHashCodes.Clear();
		m_tagName = null;
		m_completeTag = null;
		m_parent = null;
		m_uniqueParentHashCode = 0;
	}

	public void Init(string tagName, GameplayTagNode parentTagNode)
	{
		m_tagName = tagName;
		m_completeTag = ((parentTagNode.Tag == null) ? tagName : StringTool.Format("{0}.{1}", parentTagNode.Tag, tagName));
		m_gameplayTag = new GameplayTag(m_completeTag);
		m_hashCode = m_gameplayTag.HashCode;
		m_parent = parentTagNode;
		foreach (int parentHashCode in parentTagNode.ParentHashCodes)
		{
			m_parentHashCodes.Add(parentHashCode);
		}
		m_parentHashCodes.Add(parentTagNode.TagHashCode);
	}

	public GameplayTagNode GenChildNode(string tagName)
	{
		if (!m_tagName2ChildDict.TryGetValue(tagName, out var value))
		{
			value = ClassManager.Get<GameplayTagNode>();
			value.Init(tagName, this);
			m_tagName2ChildDict.set_Item(tagName, value);
		}
		return value;
	}

	public bool HasTag(int tagHashCode)
	{
		if (m_hashCode == tagHashCode)
		{
			return true;
		}
		return m_parentHashCodes.Contains(tagHashCode);
	}

	public bool HasTagExact(int tagHashCode)
	{
		return m_hashCode == tagHashCode;
	}

	public void FillAllTags(List<GameplayTag> tags)
	{
		if (m_completeTag != null)
		{
			tags.Add(new GameplayTag(m_completeTag));
		}
		foreach (GameplayTagNode value in m_tagName2ChildDict.Values)
		{
			value.FillAllTags(tags);
		}
	}

	public void RefreshUniqueParentHashCode(int uniqueHashCode)
	{
		if (m_parentHashCodes.Contains(uniqueHashCode))
		{
			m_uniqueParentHashCode = uniqueHashCode;
		}
	}
}
