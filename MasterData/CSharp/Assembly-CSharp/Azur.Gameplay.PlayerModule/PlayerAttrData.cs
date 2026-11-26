using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerAttrData : IStoreData<PlayerAttrInfo>
{
	private List<int> m_AttrIdList = new List<int>();

	private Dictionary<int, AttrInfo> m_AttrInfoDict = new Dictionary<int, AttrInfo>();

	private Dictionary<int, Dictionary<int, AttrInfo>> m_ActAttrInfoDict = new Dictionary<int, Dictionary<int, AttrInfo>>();

	public IReadOnlyList<int> GetAttrIdList()
	{
		return m_AttrIdList;
	}

	public AttrInfo GetAttrValue(int attrId)
	{
		if (m_AttrInfoDict.ContainsKey(attrId))
		{
			return m_AttrInfoDict.get_Item(attrId);
		}
		return default;
	}

	public AttrInfo GetActAttrValue(int actId, int attrId)
	{
		if (m_ActAttrInfoDict.TryGetValue(actId, out var value) && value.ContainsKey(attrId))
		{
			return value.get_Item(attrId);
		}
		return default;
	}

	public void Populate(PlayerAttrInfo basicInfo)
	{
		if (basicInfo == null)
		{
			return;
		}
		if (basicInfo.attrs != null && basicInfo.attrs.Count > 0)
		{
			for (int i = 0; i < basicInfo.attrs.Count; i++)
			{
				Protocal.Cs.AttrInfo attrInfo = basicInfo.attrs.get_Item(i);
				int attrId = (int)attrInfo.attrId;
				if (!m_AttrIdList.Contains(attrId))
				{
					m_AttrIdList.Add(attrId);
				}
				if (!m_AttrInfoDict.ContainsKey(attrId))
				{
					AttrInfo value = new AttrInfo
					{
						id = attrId,
						attrValue = (long)attrInfo.attrVal,
						deadTime = (int)attrInfo.deadtime,
						extraLimit = (int)attrInfo.extraLimit
					};
					m_AttrInfoDict.set_Item(attrId, value);
					continue;
				}
				AttrInfo value2 = m_AttrInfoDict.get_Item(attrId);
				value2.id = attrId;
				if (attrInfo.ShouldSerializeAttrVal())
				{
					value2.attrValue = (long)attrInfo.attrVal;
				}
				if (attrInfo.ShouldSerializeDeadtime())
				{
					value2.deadTime = (int)attrInfo.deadtime;
				}
				if (attrInfo.ShouldSerializeExtraLimit())
				{
					value2.extraLimit = (int)attrInfo.extraLimit;
				}
				m_AttrInfoDict.set_Item(attrId, value2);
			}
		}
		if (basicInfo.actAttrs == null || basicInfo.actAttrs.Count <= 0)
		{
			return;
		}
		for (int j = 0; j < basicInfo.actAttrs.Count; j++)
		{
			ActivityAttrInfo activityAttrInfo = basicInfo.actAttrs.get_Item(j);
			int eventId = (int)activityAttrInfo.eventId;
			if (!m_ActAttrInfoDict.TryGetValue(eventId, out var value3))
			{
				value3 = new Dictionary<int, AttrInfo>();
				m_ActAttrInfoDict.set_Item(eventId, value3);
			}
			Protocal.Cs.AttrInfo attr = activityAttrInfo.attr;
			int attrId2 = (int)attr.attrId;
			if (!value3.ContainsKey(attrId2))
			{
				AttrInfo value4 = new AttrInfo
				{
					id = attrId2,
					attrValue = (long)attr.attrVal,
					deadTime = (int)attr.deadtime,
					extraLimit = (int)attr.extraLimit
				};
				value3.set_Item(attrId2, value4);
				continue;
			}
			AttrInfo value5 = value3.get_Item(attrId2);
			value5.id = attrId2;
			if (attr.ShouldSerializeAttrVal())
			{
				value5.attrValue = (long)attr.attrVal;
			}
			if (attr.ShouldSerializeDeadtime())
			{
				value5.deadTime = (int)attr.deadtime;
			}
			if (attr.ShouldSerializeExtraLimit())
			{
				value5.extraLimit = (int)attr.extraLimit;
			}
			value3.set_Item(attrId2, value5);
		}
	}

	public void Clear()
	{
		m_AttrIdList.Clear();
		m_AttrInfoDict.Clear();
		m_ActAttrInfoDict.Clear();
	}
}
