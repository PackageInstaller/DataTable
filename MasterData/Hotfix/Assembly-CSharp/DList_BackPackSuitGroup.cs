using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class DList_BackPackSuitGroup : DynamicListBase
{
	private List<CompSuitGroupData> _suitGroupDatas;

	public void PreInitData(List<CompSuitGroupData> suitGroupDatas)
	{
		_suitGroupDatas = suitGroupDatas;
	}

	public override void InitList()
	{
		if (_suitGroupDatas != null)
		{
			InitList(_suitGroupDatas.Count);
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_suitGroup uIComponent_suitGroup = gameObject.GetComponent<UIComponent_suitGroup>();
			if (uIComponent_suitGroup == null)
			{
				uIComponent_suitGroup = gameObject.AddComponent<UIComponent_suitGroup>();
			}
			int num = startData + i;
			if (num >= 0 && num < _suitGroupDatas.Count)
			{
				CompSuitGroupData comData = _suitGroupDatas.get_Item(startData + i);
				GLMisc.SetActive(gameObject, in_enable: true);
				uIComponent_suitGroup.RefreshData(comData, ClickEvent);
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}

	private void ClickEvent(GameObject c)
	{
		GetDataIndex(c);
	}
}
