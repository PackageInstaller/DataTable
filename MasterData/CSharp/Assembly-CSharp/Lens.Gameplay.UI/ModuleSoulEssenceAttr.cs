using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSoulEssenceAttr : UIModule
{
	private const string ATT_LIST = "attList";

	private LListBinderModuleWrap<CellSoulEssemceAttrItem> m_attList;

	private readonly List<CellSoulEssemceAttrItemParams> m_attData = new List<CellSoulEssemceAttrItemParams>();

	private int m_soulEssenceGuid;

	private bool m_isPreview;

	private bool m_isInit = true;

	public override void BindComponent()
	{
		base.BindComponent();
		m_attList = new LListBinderModuleWrap<CellSoulEssemceAttrItem>("attList", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_attList.Dispose();
	}

	public override void Created()
	{
		m_attList.SetOnAddAction(OnPropertyItemAdd);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_attList.SetOnAddAction(null);
	}

	public void InitModule(int configId, int level, int rank)
	{
		Dictionary<int, int> configAttList = AzurWorld.SoulEssenceMgr.getConfigAttList(configId, level, rank);
		RefreshAttList(configAttList);
	}

	private void OnPropertyItemAdd(GameObject go, int index, bool isAnim, CellSoulEssemceAttrItem cell)
	{
		if (cell != null && index >= 0 && index < m_attData.Count)
		{
			cell.Refresh(m_attData.get_Item(index));
		}
	}

	private void RefreshAttList(Dictionary<int, int> propertyMap)
	{
		m_attData.Clear();
		if (propertyMap != null && propertyMap.Count > 0)
		{
			List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>(propertyMap);
			AzurWorld.SoulEssenceMgr.sortAttrId(list);
			for (int i = 0; i < list.Count; i++)
			{
				KeyValuePair<int, int> keyValuePair = list.get_Item(i);
				m_attData.Add(new CellSoulEssemceAttrItemParams
				{
					name = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(keyValuePair.Key).name.value,
					curValue = TDBattleInfoTable.getShowTxt(keyValuePair.Key, keyValuePair.Value),
					bShowUpValue = false
				});
			}
		}
		m_isInit = false;
		m_attList.Count = m_attData.Count;
	}

	public void setCompareLevel(int soulEssenceGuid, int afterLevel, int rank = 0)
	{
		m_soulEssenceGuid = soulEssenceGuid;
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(soulEssenceGuid);
		int rank2 = ((rank > 0) ? rank : soulessenceItem.rank);
		Dictionary<int, int> attListByGuid = AzurWorld.SoulEssenceMgr.getAttListByGuid(soulEssenceGuid);
		Dictionary<int, int> configAttList = AzurWorld.SoulEssenceMgr.getConfigAttList(soulessenceItem.soulEssenceId, afterLevel, rank2);
		RefreshAttListByCompare(attListByGuid, configAttList);
	}

	private void RefreshAttListByCompare(Dictionary<int, int> currPropertyList, Dictionary<int, int> afterPropertyList)
	{
		m_attData.Clear();
		if (afterPropertyList != null && afterPropertyList.Count > 0)
		{
			List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>(afterPropertyList);
			AzurWorld.SoulEssenceMgr.sortAttrId(list);
			for (int i = 0; i < list.Count; i++)
			{
				KeyValuePair<int, int> keyValuePair = list.get_Item(i);
				int value = 0;
				currPropertyList?.TryGetValue(keyValuePair.Key, out value);
				m_attData.Add(new CellSoulEssemceAttrItemParams
				{
					name = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(keyValuePair.Key).name.value,
					curValue = TDBattleInfoTable.getShowTxt(keyValuePair.Key, value),
					bShowUpValue = true,
					upValue = TDBattleInfoTable.getShowTxt(keyValuePair.Key, keyValuePair.Value)
				});
			}
		}
		m_isInit = false;
		m_attList.Count = m_attData.Count;
	}

	public void PlayAttLevelUpAnim()
	{
		if (m_attList.ModuleTable == null)
		{
			return;
		}
		for (int i = 0; i < m_attData.Count; i++)
		{
			if (m_attList.ModuleTable.TryGetCell(i, out var cell))
			{
				cell?.PlayAttAnim(i + 1);
			}
		}
	}
}
