using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_SuitMerge : DynamicListBase
{
	public GameObject uiObj_none;

	private SuitUpgradeModel _suitModel;

	public override void InitList()
	{
		_suitModel = Singleton<DataModelManager>.Get().ReferModel<SuitUpgradeModel>();
		if (_suitModel != null)
		{
			InitList(_suitModel.SuitList.Count);
			GLMisc.SetActive(uiObj_none, _suitModel.SuitList.Count == 0);
		}
	}

	public void ResetDList()
	{
		if (_suitModel != null)
		{
			ResetList(_suitModel.SuitList.Count);
			GLMisc.SetActive(uiObj_none, _suitModel.SuitList.Count == 0);
		}
	}

	public void RefreshLock(long itemId)
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_suitUpgrade component = componentPool.get_Item(i).GetComponent<UIComponent_suitUpgrade>();
			int dataIndex = GetDataIndex(componentPool.get_Item(i));
			IDynamicData dataByIndex = _suitModel.GetDataByIndex(dataIndex);
			if (dataByIndex != null && dataByIndex.Valid() && dataByIndex.GetDataType() == DyncDataType.Suit)
			{
				CompSuitData compSuitData = (CompSuitData)(object)dataByIndex;
				if (compSuitData.Valid() && compSuitData.Proto.itemId == itemId)
				{
					component.RefreshLock(compSuitData.Proto.locked == 1);
					component.RefreshSelected(_suitModel.GetSelectItemCount(compSuitData.Proto.itemId));
				}
			}
		}
	}

	public void RefreshSelect()
	{
		CompSuitData compSuitData = CompSuitData.Default;
		if (_suitModel.Select.Valid() && _suitModel.Select.GetDataType() == DyncDataType.Suit)
		{
			compSuitData = (CompSuitData)(object)_suitModel.Select;
		}
		CompSuitData mergeSuit = _suitModel.MergeSuit;
		bool flag = mergeSuit.Valid();
		if (compSuitData.Valid())
		{
			for (int i = 0; i < componentPool.Count; i++)
			{
				UIComponent_suitUpgrade component = componentPool.get_Item(i).GetComponent<UIComponent_suitUpgrade>();
				int dataIndex = GetDataIndex(componentPool.get_Item(i));
				IDynamicData dataByIndex = _suitModel.GetDataByIndex(dataIndex);
				if (dataByIndex != null && dataByIndex.Valid() && dataByIndex.GetDataType() == DyncDataType.Suit)
				{
					CompSuitData compSuitData2 = (CompSuitData)(object)dataByIndex;
					if (flag)
					{
						component.RefreshSelected((compSuitData2.Proto.itemId == mergeSuit.Proto.itemId) ? 1 : 0);
					}
					else
					{
						component.RefreshSelected(0);
					}
					component.RefreshCurrentSelect(compSuitData2.Proto.itemId == compSuitData.Proto.itemId);
				}
				else
				{
					component.RefreshSelected(0);
					component.RefreshCurrentSelect(select: false);
				}
			}
			return;
		}
		for (int j = 0; j < componentPool.Count; j++)
		{
			UIComponent_suitUpgrade component2 = componentPool.get_Item(j).GetComponent<UIComponent_suitUpgrade>();
			component2.RefreshCurrentSelect(select: false);
			if (!flag)
			{
				component2.RefreshSelected(0);
			}
		}
	}

	public void RefreshWear()
	{
		CompSuitData mergeSuit = _suitModel.MergeSuit;
		if (!mergeSuit.Valid())
		{
			return;
		}
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_suitUpgrade component = componentPool.get_Item(i).GetComponent<UIComponent_suitUpgrade>();
			int dataIndex = GetDataIndex(componentPool.get_Item(i));
			IDynamicData dataByIndex = _suitModel.GetDataByIndex(dataIndex);
			if (dataByIndex != null && dataByIndex.Valid() && dataByIndex.GetDataType() == DyncDataType.Suit && ((CompSuitData)(object)dataByIndex).Proto.itemId == mergeSuit.Proto.itemId)
			{
				component.RefreshWear(mergeSuit.Owner?.Avatar?.Data.icon);
				break;
			}
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_suitUpgrade uIComponent_suitUpgrade = gameObject.GetComponent<UIComponent_suitUpgrade>();
			if (uIComponent_suitUpgrade == null)
			{
				uIComponent_suitUpgrade = gameObject.AddComponent<UIComponent_suitUpgrade>();
			}
			IDynamicData dynamicData = null;
			int num = startData + i;
			if (num >= 0 && num < _suitModel.SuitList.Count)
			{
				dynamicData = _suitModel.SuitList.get_Item(startData + i);
			}
			if (dynamicData == null || dynamicData.GetDataType() != DyncDataType.Suit)
			{
				GLMisc.SetActive(gameObject, in_enable: false);
				continue;
			}
			CompSuitData suitData = (CompSuitData)(object)dynamicData;
			if (suitData.Valid())
			{
				GLMisc.SetActive(gameObject, in_enable: true);
				uIComponent_suitUpgrade.RefreshData(startData + i, suitData, (UIComponent_suitUpgrade c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_ClickItem>()?.Invoke(dataIndex);
						RefreshSelect();
					}
				}, (UIComponent_suitUpgrade c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__SuitMerge_ReduceSuit>()?.Invoke(dataIndex);
						RefreshSelect();
					}
				});
				uIComponent_suitUpgrade.RefreshWear(suitData.Owner?.Avatar?.Data.icon);
				CompSuitData mergeSuit = _suitModel.MergeSuit;
				if (mergeSuit.Valid())
				{
					uIComponent_suitUpgrade.RefreshSelected((suitData.Proto.itemId == mergeSuit.Proto.itemId) ? 1 : 0);
				}
				else
				{
					uIComponent_suitUpgrade.RefreshSelected(0);
				}
				if (_suitModel.Select.Valid() && _suitModel.Select.GetDataType() == DyncDataType.Item)
				{
					CompSuitData compSuitData = (CompSuitData)(object)_suitModel.Select;
					uIComponent_suitUpgrade.RefreshCurrentSelect(suitData.Proto.itemId == compSuitData.Proto.itemId);
				}
				else
				{
					uIComponent_suitUpgrade.RefreshCurrentSelect(select: false);
				}
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
