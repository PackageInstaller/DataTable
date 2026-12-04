#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class GamePlayTag
{
	private HashSet<int> _ancestorCache;

	public int TagID { get; private set; }

	public GamePlayTag? ParentTag { get; private set; }

	public GamePlayTag(int tagID, Dictionary<int, GamePlayTag> tagRegistry, int? parentTagID = null)
	{
		TagID = tagID;
		_ancestorCache = new HashSet<int>();
		if (!tagRegistry.ContainsKey(TagID))
		{
			tagRegistry[tagID] = this;
		}
		if (parentTagID.HasValue)
		{
			SetGamePlayTagParent(parentTagID, tagRegistry);
		}
	}

	public void SetGamePlayTagParent(int? parentTagID, Dictionary<int, GamePlayTag> tagRegistry)
	{
		if (ParentTag != null)
		{
			Log.Error($"[GamePlayTag]Tag层级错误，尝试给已经存在父级的Tag添加新父级,请检查表格配置：TagID{TagID},ParentTagID{ParentTag.TagID},WrongTagID{parentTagID}");
			return;
		}
		if (parentTagID.HasValue && tagRegistry.TryGetValue(parentTagID.Value, out GamePlayTag value))
		{
			ParentTag = value;
		}
		if (ParentTag != null)
		{
			CacheAncestors();
		}
	}

	private void CacheAncestors()
	{
		GamePlayTag gamePlayTag = this;
		int num = 4;
		int num2 = 0;
		while (gamePlayTag != null && num2 < num)
		{
			_ancestorCache.Add(gamePlayTag.TagID);
			gamePlayTag = gamePlayTag.ParentTag;
			num2++;
		}
		_ = 4;
	}

	public bool IsChildOf(GamePlayTag parent)
	{
		return _ancestorCache.Contains(parent.TagID);
	}

	public bool IsChildOf(int parentTagId)
	{
		return _ancestorCache.Contains(parentTagId);
	}

	public bool EqualsTag(GamePlayTag other)
	{
		return TagID == other.TagID;
	}
}
