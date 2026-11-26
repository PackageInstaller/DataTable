using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("ModuleScenarioAttrRadar")]
public class ModuleScenarioAttrRadar : UIModule
{
	private const string GO_ATTR_INFOS = "go_attrInfos";

	private const string LIST_ATTR = "list_attr";

	private GameObjectBinderWrapBool m_goAttrInfos;

	private LListBinderModuleWrap<CellScenarioRadarAttribute> m_listAttr;

	private const string RADAR = "radar";

	private LRadarChart m_radar;

	private List<int> _attributes = new List<int>();

	private List<int> _attributeIds = new List<int>();

	private float[] _radarValues;

	public override void BindComponent()
	{
		base.BindComponent();
		m_radar = bind.GetComponent<LRadarChart>("radar");
		m_goAttrInfos = new GameObjectBinderWrapBool("go_attrInfos", bind);
		m_listAttr = new LListBinderModuleWrap<CellScenarioRadarAttribute>("list_attr", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAttr.Dispose();
	}

	public override void Created()
	{
		m_listAttr.SetOnAddAction(ListHandle_Attr);
		InitData();
		InitView();
	}

	private void InitData()
	{
		TDGameEventsCulAttrTable instance = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance();
		int num = 0;
		foreach (KeyValuePair<int, TDGameEventsCulAttr> item in instance)
		{
			if (item.Value.systemId == AzurWorld.scenarioManager.RuntimeData.ActivityID)
			{
				int key = item.Key;
				if (AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(key, out var value))
				{
					_attributeIds.Add(key);
					_attributes.Add(value);
					num = ((num < value) ? value : num);
				}
				else
				{
					MJLog.LogError("未从运行时数据中获取到属性数据，ID:{0}", key);
				}
			}
		}
		_radarValues = new float[_attributes.Count];
		for (int i = 0; i < _attributes.Count; i++)
		{
			_radarValues[i] = ((num > 0) ? ((float)_attributes.get_Item(i) / (float)num) : 0f);
		}
	}

	private void InitView()
	{
		m_listAttr.Count = _attributes.Count;
		m_radar.SetValues(_radarValues);
	}

	private void ListHandle_Attr(GameObject go, int index, bool isReload, CellScenarioRadarAttribute cell)
	{
		if (index >= 0 && index < _attributes.Count)
		{
			cell.Init(_attributeIds.get_Item(index));
		}
	}
}
