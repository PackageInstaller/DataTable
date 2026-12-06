using System.Collections.Generic;

public class BaseBuffContainer
{
	protected List<BaseSkillStatus> _buffList = new List<BaseSkillStatus>();

	private Dictionary<BuffTag, int> _passiveTag = new Dictionary<BuffTag, int>();

	public void OnlyAddBuff(BaseSkillStatus buff)
	{
		_buffList.Add(buff);
		buff.RemoveTag = false;
	}

	public void OnlyRemoveBuff(int dynamicId)
	{
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).GetBuffUniqueId() == dynamicId)
			{
				_buffList.get_Item(i).RemoveTag = true;
				_buffList.RemoveAt(i);
				break;
			}
		}
	}

	public List<BaseSkillStatus> GetByTag(BuffTag tag)
	{
		List<BaseSkillStatus> list = new List<BaseSkillStatus>();
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).Tags.Contains(tag))
			{
				list.Add(_buffList.get_Item(i));
			}
		}
		return list;
	}

	public void AddPassiveTag(BuffTag tag)
	{
		if (_passiveTag.ContainsKey(tag))
		{
			_passiveTag.get_Item(tag)++;
		}
		else
		{
			_passiveTag.Add(tag, 1);
		}
	}

	public void RemovePassiveTag(BuffTag tag)
	{
		if (_passiveTag.ContainsKey(tag))
		{
			_passiveTag.get_Item(tag)--;
			if (_passiveTag.get_Item(tag) <= 0)
			{
				_passiveTag.Remove(tag);
			}
		}
	}

	public bool CheckImmuneBuff(List<BuffTag> tags)
	{
		if (_passiveTag.Count > 0)
		{
			foreach (KeyValuePair<BuffTag, int> item in _passiveTag)
			{
				if (item.Value <= 0 || !SkillBuffRelationshipManager.Inst.CheckIsImmune(tags, item.Key))
				{
					continue;
				}
				return true;
			}
		}
		if (tags.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).State != BuffState.Pause && SkillBuffRelationshipManager.Inst.CheckIsImmune(tags, _buffList.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public void CheckDisperseBuff(PerformData performData, BaseUnitCtrl target, MapGridItemCtrl gridTarget, List<BuffTag> tags)
	{
		if (tags.Count == 0)
		{
			return;
		}
		for (int i = 0; i < _buffList.Count; i++)
		{
			BaseSkillStatus baseSkillStatus = _buffList.get_Item(i);
			if (baseSkillStatus.State != BuffState.Pause && SkillBuffRelationshipManager.Inst.CheckIsDisperse(tags, baseSkillStatus))
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, target, gridTarget, baseSkillStatus.StatusId);
			}
		}
	}

	public void RemoveBuffByDynamicId(int uniqueId, bool isPreviewCancel)
	{
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).GetBuffUniqueId() == uniqueId)
			{
				if (isPreviewCancel)
				{
					_buffList.get_Item(i).RemoveUndo();
				}
				_buffList.get_Item(i).Destroy();
				_buffList.RemoveAt(i);
				break;
			}
		}
	}

	public bool CheckHadBuffTag(BuffTag tag)
	{
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).Tags.Contains(tag))
			{
				return true;
			}
		}
		if (_passiveTag.Count > 0)
		{
			return _passiveTag.ContainsKey(tag);
		}
		return false;
	}

	public bool CheckHadBuff(int id)
	{
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).StatusId == id)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHadBuff(List<int> idList)
	{
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (idList.Contains(_buffList.get_Item(i).StatusId))
			{
				return true;
			}
		}
		return false;
	}

	public int GetBuffCount()
	{
		return _buffList.Count;
	}

	public List<BaseSkillStatus> GetHadTagBuff(BuffTag tag)
	{
		List<BaseSkillStatus> list = new List<BaseSkillStatus>();
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).Tags.Contains(tag))
			{
				list.Add(_buffList.get_Item(i));
			}
		}
		return list;
	}

	public BaseSkillStatus GetStatus(int id)
	{
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).StatusId == id)
			{
				return _buffList.get_Item(i);
			}
		}
		return null;
	}

	public BaseSkillStatus GetStatusByDynamicId(int id)
	{
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).StatusId != -1)
			{
				BaseSkillStatus baseSkillStatus = _buffList.get_Item(i);
				if (baseSkillStatus.GetBuffUniqueId() == id)
				{
					return baseSkillStatus;
				}
			}
		}
		return null;
	}

	public List<BaseSkillStatus> GetAllStatus()
	{
		List<BaseSkillStatus> list = new List<BaseSkillStatus>();
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).StatusId != -1)
			{
				list.Add(_buffList.get_Item(i));
			}
		}
		if (list.Count > 1)
		{
			list.Sort((BaseSkillStatus a, BaseSkillStatus b) =>
			{
				if (a.StatusId > b.StatusId)
				{
					return 1;
				}
				return (a.StatusId < b.StatusId) ? (-1) : 0;
			});
		}
		return list;
	}

	public List<BaseSkillStatus> GetIsPositiveStatus(bool isPositive)
	{
		List<BaseSkillStatus> list = new List<BaseSkillStatus>();
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).GetIsPositive() == isPositive && _buffList.get_Item(i).StatusId != -1)
			{
				list.Add(_buffList.get_Item(i));
			}
		}
		return list;
	}

	public List<BaseSkillStatus> GetCanDisperseStatus(bool isPositive)
	{
		List<BaseSkillStatus> list = new List<BaseSkillStatus>();
		for (int i = 0; i < _buffList.Count; i++)
		{
			if (_buffList.get_Item(i).GetIsPositive() == isPositive && _buffList.get_Item(i).GetStatusInfo().CanDisperse && _buffList.get_Item(i).StatusId != -1)
			{
				list.Add(_buffList.get_Item(i));
			}
		}
		return list;
	}

	public void OnDead(PerformData performData, BaseUnitCtrl target, MapGridItemCtrl gridTarget)
	{
		ClearBuff(performData, target, gridTarget);
	}

	public void ClearBuff(PerformData performData, BaseUnitCtrl target, MapGridItemCtrl gridTarget)
	{
		for (int num = _buffList.Count - 1; num >= 0; num--)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, target, gridTarget, _buffList.get_Item(num).StatusId);
		}
		_buffList.Clear();
	}

	public void ClearBuffCanBeCovered(PerformData performData, BaseUnitCtrl target, MapGridItemCtrl gridTarget)
	{
		for (int num = _buffList.Count - 1; num >= 0; num--)
		{
			BaseSkillStatus baseSkillStatus = _buffList.get_Item(num);
			if (baseSkillStatus.Tags.Contains(BuffTag.CanBeCovered))
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, target, gridTarget, _buffList.get_Item(num).StatusId);
				_buffList.RemoveAt(num);
			}
		}
	}

	public virtual void OnDestroy()
	{
		_buffList.Clear();
	}
}
