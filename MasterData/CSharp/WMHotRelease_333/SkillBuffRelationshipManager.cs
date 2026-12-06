using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class SkillBuffRelationshipManager
{
	private Dictionary<BuffTag, Dictionary<BuffTag, int>> _immuneRelationshipDic = new Dictionary<BuffTag, Dictionary<BuffTag, int>>();

	private Dictionary<BuffTag, Dictionary<BuffTag, int>> _disperseRelationshipDic = new Dictionary<BuffTag, Dictionary<BuffTag, int>>();

	private Dictionary<BuffTag, Dictionary<BuffTag, int>> _ignoreChcekRelationshipDic = new Dictionary<BuffTag, Dictionary<BuffTag, int>>();

	public static SkillBuffRelationshipManager Inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.BuffRelationshipManager;
		}
	}

	public SkillBuffRelationshipManager()
	{
		foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item in LogicCache.DicSkillBuffRelationshipConfig)
		{
			BuffTag key = (BuffTag)int.Parse(item.Key);
			IReadOnlyDictionary<string, string> value = item.Value;
			_immuneRelationshipDic.Add(key, ParseData(value, "immune"));
			_disperseRelationshipDic.Add(key, ParseData(value, "disperse"));
			_ignoreChcekRelationshipDic.Add(key, ParseData(value, "ignore_check"));
		}
	}

	private Dictionary<BuffTag, int> ParseData(IReadOnlyDictionary<string, string> dic, string key)
	{
		Dictionary<BuffTag, int> dictionary = new Dictionary<BuffTag, int>();
		if (string.IsNullOrEmpty(dic.get_Item(key)))
		{
			return dictionary;
		}
		string[] array = dic.get_Item(key).Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			dictionary.Add((BuffTag)int.Parse(array[i]), 1);
		}
		return dictionary;
	}

	public bool CheckIsImmune(BaseSkillStatus addBuff, BaseSkillStatus targetBuff)
	{
		if (targetBuff.State == BuffState.Pause)
		{
			return false;
		}
		for (int i = 0; i < targetBuff.Tags.Count; i++)
		{
			for (int j = 0; j < addBuff.Tags.Count; j++)
			{
				if (_immuneRelationshipDic.ContainsKey(targetBuff.Tags.get_Item(i)) && _immuneRelationshipDic.get_Item(targetBuff.Tags.get_Item(i)).TryGetValue(addBuff.Tags.get_Item(j), out var _))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckIsImmune(List<BuffTag> addBuffTags, BaseSkillStatus targetBuff)
	{
		if (targetBuff.State == BuffState.Pause)
		{
			return false;
		}
		for (int i = 0; i < targetBuff.Tags.Count; i++)
		{
			for (int j = 0; j < addBuffTags.Count; j++)
			{
				if (_immuneRelationshipDic.ContainsKey(targetBuff.Tags.get_Item(i)) && _immuneRelationshipDic.get_Item(targetBuff.Tags.get_Item(i)).TryGetValue(addBuffTags.get_Item(j), out var _))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckIsImmune(BaseSkillStatus addBuff, BuffTag targetTag)
	{
		for (int i = 0; i < addBuff.Tags.Count; i++)
		{
			if (_immuneRelationshipDic.ContainsKey(targetTag) && _immuneRelationshipDic.get_Item(targetTag).ContainsKey(addBuff.Tags.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsImmune(List<BuffTag> addBuffTags, BuffTag targetTag)
	{
		for (int i = 0; i < addBuffTags.Count; i++)
		{
			if (_immuneRelationshipDic.ContainsKey(targetTag) && _immuneRelationshipDic.get_Item(targetTag).ContainsKey(addBuffTags.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsDisperse(List<BuffTag> addBuffTag, BaseSkillStatus targetBuff)
	{
		if (targetBuff.State == BuffState.Pause)
		{
			return false;
		}
		for (int i = 0; i < addBuffTag.Count; i++)
		{
			if (!_disperseRelationshipDic.ContainsKey(addBuffTag.get_Item(i)))
			{
				continue;
			}
			BuffTag key = addBuffTag.get_Item(i);
			Dictionary<BuffTag, int> dictionary = _disperseRelationshipDic.get_Item(key);
			for (int j = 0; j < targetBuff.Tags.Count; j++)
			{
				if (dictionary.TryGetValue(targetBuff.Tags.get_Item(j), out var _))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckIgnoreCheck(BaseSkillStatus addBuff, BaseSkillStatus hadBuff)
	{
		for (int i = 0; i < addBuff.Tags.Count; i++)
		{
			if (!_ignoreChcekRelationshipDic.ContainsKey(addBuff.Tags.get_Item(i)))
			{
				continue;
			}
			BuffTag key = addBuff.Tags.get_Item(i);
			Dictionary<BuffTag, int> dictionary = _ignoreChcekRelationshipDic.get_Item(key);
			for (int j = 0; j < hadBuff.Tags.Count; j++)
			{
				if (dictionary.ContainsKey(hadBuff.Tags.get_Item(j)))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void OnDestroy()
	{
		_immuneRelationshipDic.Clear();
		_disperseRelationshipDic.Clear();
	}
}
