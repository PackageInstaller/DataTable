using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_Suit : DynamicListBase
{
	public GameObject uiObj_empty;

	private SuitStorageModel _suitStorageModel;

	public override void InitList()
	{
		_suitStorageModel = Singleton<DataModelManager>.Get().ReferModel<SuitStorageModel>();
		if (_suitStorageModel != null)
		{
			GLMisc.SetActive(uiObj_empty, _suitStorageModel.SuitDataList.Count == 0);
			InitList(_suitStorageModel.SuitDataList.Count);
		}
	}

	public void ResetDList()
	{
		if (_suitStorageModel != null)
		{
			GLMisc.SetActive(uiObj_empty, _suitStorageModel.SuitDataList.Count == 0);
			ResetList(_suitStorageModel.SuitDataList.Count);
		}
	}

	public void RefreshSelect()
	{
		CompSuitData currentSelect = _suitStorageModel.CurrentSelect;
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_item component = componentPool.get_Item(i).GetComponent<UIComponent_item>();
			int dataIndex = GetDataIndex(componentPool.get_Item(i));
			CompSuitData dataByIndex = _suitStorageModel.GetDataByIndex(dataIndex);
			if (dataByIndex.Valid() && currentSelect.Valid())
			{
				bool flag = dataByIndex.Proto.itemId == currentSelect.Proto.itemId;
				component.RefreshCurrent(flag);
				component.RefreshSelect(flag);
				component.RefreshReduce(isReduce: false);
			}
			else
			{
				component.RefreshCurrent(isCurrent: false);
				component.RefreshSelect(isSelected: false);
				component.RefreshReduce(isReduce: false);
			}
		}
	}

	public void RefreshLock(long itemId)
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_item component = componentPool.get_Item(i).GetComponent<UIComponent_item>();
			int dataIndex = GetDataIndex(componentPool.get_Item(i));
			CompSuitData dataByIndex = _suitStorageModel.GetDataByIndex(dataIndex);
			if (dataByIndex.Valid() && dataByIndex.Proto.itemId == itemId)
			{
				component.RefreshLock(dataByIndex.Proto.locked == 1);
			}
		}
	}

	public void RefreshDiscard(long itemId)
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_item component = componentPool.get_Item(i).GetComponent<UIComponent_item>();
			int dataIndex = GetDataIndex(componentPool.get_Item(i));
			CompSuitData dataByIndex = _suitStorageModel.GetDataByIndex(dataIndex);
			if (dataByIndex.Valid() && dataByIndex.Proto.itemId == itemId)
			{
				component.RefreshDiscard(itemId);
			}
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_item uIComponent_item = gameObject.GetComponent<UIComponent_item>();
			if (uIComponent_item == null)
			{
				uIComponent_item = gameObject.AddComponent<UIComponent_item>();
			}
			int num = startData + i;
			if (num >= 0 && num < _suitStorageModel.SuitDataList.Count)
			{
				CompSuitData comp = _suitStorageModel.SuitDataList.get_Item(startData + i);
				GLMisc.SetActive(gameObject, in_enable: true);
				uIComponent_item.RefreshData(comp, (GameObject c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__SuitStorage_ClickSuitItem>()?.Invoke(dataIndex);
						RefreshSelect();
					}
				});
				if (comp.Owner != null && comp.Owner == _suitStorageModel.CurrentBuddy?.BindChar)
				{
					uIComponent_item.RefreshOwn();
				}
				else
				{
					uIComponent_item.RefreshOwn(comp.Owner);
				}
				CompSuitData currentSelect = _suitStorageModel.CurrentSelect;
				if (comp.Valid() && currentSelect.Valid())
				{
					uIComponent_item.RefreshCurrent(comp.Proto.itemId == currentSelect.Proto.itemId);
					uIComponent_item.RefreshSelect(comp.Proto.itemId == currentSelect.Proto.itemId);
					uIComponent_item.RefreshReduce(isReduce: false);
				}
				else
				{
					uIComponent_item.RefreshCurrent(isCurrent: false);
					uIComponent_item.RefreshSelect(isSelected: false);
					uIComponent_item.RefreshReduce(isReduce: false);
				}
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
