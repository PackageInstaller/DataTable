using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class AttrInfoCollectionData
{
	private List<Lens.Gameplay.Modules.BigWorld.AttrInfo> m_list = new List<Lens.Gameplay.Modules.BigWorld.AttrInfo>();

	public Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> attrDic { get; private set; } = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();

	public void SetAttrInfoes(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> list)
	{
		attrDic.Clear();
		foreach (KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> item in list)
		{
			attrDic.set_Item(item.Key, item.Value);
		}
	}

	public void RefreshAttrInfo(Lens.Gameplay.Modules.BigWorld.AttrInfo info)
	{
		attrDic.set_Item(info.id, info);
	}

	public void Clear()
	{
		attrDic.Clear();
	}

	public List<Lens.Gameplay.Modules.BigWorld.AttrInfo> ToList()
	{
		m_list.Clear();
		foreach (KeyValuePair<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> item in attrDic)
		{
			m_list.Add(item.Value);
		}
		return m_list;
	}
}
