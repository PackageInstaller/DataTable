using System.Collections.Generic;

namespace Azur.Gameplay.FeatureControl;

public class FeatureGroup
{
	private Dictionary<FeatureControlTarget, int> m_TargetDic = new Dictionary<FeatureControlTarget, int>();

	public int disableId;

	public int disableAllCount;

	public List<FeatureControlTarget> disableStack = new List<FeatureControlTarget>();

	public int this[FeatureControlTarget target]
	{
		get
		{
			if (m_TargetDic != null && m_TargetDic.ContainsKey(target))
			{
				return m_TargetDic.get_Item(target);
			}
			return 0;
		}
	}

	public bool SetFeatureSystemTarget(FeatureControlTarget target)
	{
		if (m_TargetDic == null)
		{
			return false;
		}
		if (disableStack.Contains(target))
		{
			disableStack.Remove(target);
		}
		disableStack.Add(target);
		if (m_TargetDic.ContainsKey(target))
		{
			disableAllCount++;
			m_TargetDic.set_Item(target, m_TargetDic.get_Item(target) + 1);
			return true;
		}
		disableAllCount++;
		m_TargetDic.set_Item(target, 1);
		return true;
	}

	public bool RemoveFeatureSystemTarget(FeatureControlTarget target, bool isAll = false)
	{
		if (m_TargetDic == null)
		{
			return false;
		}
		if (m_TargetDic.ContainsKey(target) && m_TargetDic.get_Item(target) > 0)
		{
			if (isAll)
			{
				if (disableStack.Contains(target))
				{
					disableStack.Remove(target);
				}
				disableAllCount -= m_TargetDic.get_Item(target);
				m_TargetDic.set_Item(target, 0);
			}
			else
			{
				disableAllCount--;
				m_TargetDic.set_Item(target, m_TargetDic.get_Item(target) - 1);
				if (m_TargetDic.get_Item(target) <= 0 && disableStack.Contains(target))
				{
					disableStack.Remove(target);
				}
			}
		}
		return true;
	}

	public void Clear()
	{
		m_TargetDic.Clear();
	}
}
