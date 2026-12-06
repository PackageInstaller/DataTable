using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class DList_SuitUpgrade : DynamicListBase
{
	public GameObject uiObj_empty;

	private SuitUpgradeModel _model;

	public override void InitList()
	{
		_model = Singleton<DataModelManager>.Get().GetModel<SuitUpgradeModel>();
		InitList(_model.SuitList.Count);
		GLMisc.SetActive(uiObj_empty, _model.SuitList.Count == 0);
	}

	public void CB_HideWear()
	{
		_model.HideWear = !_model.HideWear;
		ResetDList();
	}

	public void ResetDList()
	{
		ResetList();
		GLMisc.SetActive(uiObj_empty, _model.SuitList.Count == 0);
	}

	public void RefreshLock(long itemId)
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_item component = componentPool.get_Item(i).GetComponent<UIComponent_item>();
			int dataIndex = GetDataIndex(componentPool.get_Item(i));
			IDynamicData dataByIndex = _model.GetDataByIndex(dataIndex);
			if (dataByIndex != null && dataByIndex.Valid() && dataByIndex.GetDataType() == DyncDataType.Suit)
			{
				CompSuitData compSuitData = (CompSuitData)(object)dataByIndex;
				if (compSuitData.Valid() && compSuitData.Proto.itemId == itemId)
				{
					component.RefreshLock(compSuitData.Proto.locked == 1);
					component.RefreshSelect(_model.GetSelectItemCount(compSuitData.Proto.itemId) > 0);
				}
			}
		}
	}

	public void RefreshDiscard(long itemId)
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_item component = componentPool.get_Item(i).GetComponent<UIComponent_item>();
			int dataIndex = GetDataIndex(componentPool.get_Item(i));
			IDynamicData dataByIndex = _model.GetDataByIndex(dataIndex);
			if (dataByIndex != null && dataByIndex.Valid() && dataByIndex.GetDataType() == DyncDataType.Suit)
			{
				CompSuitData compSuitData = (CompSuitData)(object)dataByIndex;
				if (compSuitData.Valid() && compSuitData.Proto.itemId == itemId)
				{
					component.RefreshDiscard(itemId);
					component.RefreshSelect(_model.GetSelectItemCount(compSuitData.Proto.itemId) > 0);
				}
			}
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = componentPool.get_Item(startComponent + i);
			UIComponent_item uiCom = gameObject.GetComponent<UIComponent_item>();
			if (uiCom == null)
			{
				uiCom = gameObject.AddComponent<UIComponent_item>();
			}
			IDynamicData dynamicData = null;
			int num = startData + i;
			if (num >= 0 && num < _model.SuitList.Count)
			{
				dynamicData = _model.SuitList.get_Item(num);
			}
			if (dynamicData != null && dynamicData.GetDataType() == DyncDataType.Suit)
			{
				GLMisc.SetActive(gameObject, in_enable: true);
				CompSuitData suitData = (CompSuitData)(object)dynamicData;
				uiCom.gameObject.name = Name_UIComponent.UIComponent_item + num;
				uiCom.RefreshData(suitData, (GameObject c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_ClickItem>()?.Invoke(dataIndex);
						if (_model.GetSelectItemCount(suitData.Proto.itemId) > 0)
						{
							uiCom.RefreshSelect(isSelected: true);
							uiCom.RefreshOwn();
						}
						else
						{
							uiCom.RefreshSelect(isSelected: false);
						}
					}
					RefreshCurrentSelect();
				}, (GameObject c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_ReduceSuit>()?.Invoke(dataIndex);
						if (_model.GetSelectItemCount(suitData.Proto.itemId) <= 0)
						{
							uiCom.RefreshSelect(isSelected: false);
						}
					}
				});
				uiCom.RefreshOwn(suitData.Owner);
				if (_model.GetSelectItemCount(suitData.Proto.itemId) > 0)
				{
					uiCom.RefreshSelect(isSelected: true);
				}
				else
				{
					uiCom.RefreshSelect(isSelected: false);
				}
				RefreshCurrentSelect();
			}
			else if (dynamicData != null && dynamicData.GetDataType() == DyncDataType.Item)
			{
				GLMisc.SetActive(gameObject, in_enable: true);
				CompItemData itemData = (CompItemData)(object)dynamicData;
				uiCom.gameObject.name = Name_UIComponent.UIComponent_item + num;
				itemData.Select = _model.GetSelectItemCount(itemData.Proto.itemId);
				uiCom.RefreshData(itemData, (GameObject c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_ClickItem>()?.Invoke(dataIndex);
						int selectItemCount = _model.GetSelectItemCount(itemData.Proto.itemId);
						if (selectItemCount > 0)
						{
							uiCom.RefreshSelect(isSelected: true);
							uiCom.RefreshStack(isStacking: true, selectItemCount);
						}
						else
						{
							uiCom.RefreshSelect(isSelected: false);
							uiCom.RefreshStack(isStacking: false, selectItemCount);
						}
					}
					RefreshCurrentSelect();
				}, (GameObject c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_ClickItem>()?.Invoke(dataIndex);
						int selectItemCount = _model.GetSelectItemCount(itemData.Proto.itemId);
						if (selectItemCount > 0)
						{
							uiCom.RefreshSelect(isSelected: true);
							uiCom.RefreshStack(isStacking: true, selectItemCount);
						}
						else
						{
							uiCom.RefreshSelect(isSelected: false);
							uiCom.RefreshStack(isStacking: false, selectItemCount);
						}
					}
					RefreshCurrentSelect();
				}, (GameObject c) =>
				{
					int dataIndex = GetDataIndex(c.gameObject);
					if (dataIndex > -1)
					{
						Singleton<SignalManager>.Get().Find<Signal_UI__SuitUpgrade_ReduceSuit>()?.Invoke(dataIndex);
						int selectItemCount = _model.GetSelectItemCount(itemData.Proto.itemId);
						if (selectItemCount > 0)
						{
							uiCom.RefreshSelect(isSelected: true);
							uiCom.RefreshStack(isStacking: true, selectItemCount);
						}
						else
						{
							uiCom.RefreshSelect(isSelected: false);
							uiCom.RefreshStack(isStacking: false, selectItemCount);
						}
					}
				});
				uiCom.RefreshOwn(itemData.Owner);
				if (_model.GetSelectItemCount(itemData.Proto.itemId) > 0)
				{
					uiCom.RefreshSelect(isSelected: true);
				}
				else
				{
					uiCom.RefreshSelect(isSelected: false);
				}
				RefreshCurrentSelect();
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}

	private void RefreshCurrentSelect()
	{
		long num = -1L;
		if (_model.Select.Valid())
		{
			if (_model.Select.GetDataType() == DyncDataType.Suit)
			{
				num = ((CompSuitData)(object)_model.Select).Proto.itemId;
			}
			else if (_model.Select.GetDataType() == DyncDataType.Item)
			{
				num = ((CompItemData)(object)_model.Select).Proto.itemId;
			}
		}
		for (int i = 0; i < componentPool.Count; i++)
		{
			UIComponent_item component = componentPool.get_Item(i).GetComponent<UIComponent_item>();
			int dataIndex = GetDataIndex(componentPool.get_Item(i));
			IDynamicData dataByIndex = _model.GetDataByIndex(dataIndex);
			if (dataByIndex != null && dataByIndex.Valid())
			{
				if (dataByIndex.GetDataType() == DyncDataType.Suit)
				{
					component.RefreshCurrent(((CompSuitData)(object)dataByIndex).Proto.itemId == num);
				}
				else if (dataByIndex.GetDataType() == DyncDataType.Item)
				{
					component.RefreshCurrent(((CompItemData)(object)dataByIndex).Proto.itemId == num);
				}
			}
			else
			{
				component.RefreshCurrent(isCurrent: false);
			}
		}
	}

	private bool CheckMaxLevel()
	{
		bool result = false;
		CompSuitData currentSuit = _model.CurrentSuit;
		if (currentSuit.Valid())
		{
			int num = 0;
			for (int i = 0; i < _model.SelectItemList.Count; i++)
			{
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(_model.SelectItemList.get_Item(i).x);
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(item.cItemId);
				if (data != null && data.itemType == 103)
				{
					GameData_EquipLevel equipLevelData = DataMisc.GetEquipLevelData(item.cItemId, item.level);
					if (equipLevelData != null)
					{
						num += equipLevelData.offerExp;
					}
				}
			}
			int suitMaxLevel = DataMisc.GetSuitMaxLevel(currentSuit.Item.rare);
			int suitNeedExp = DataMisc.GetSuitNeedExp(currentSuit.Item.rare, currentSuit.Proto.level, suitMaxLevel);
			if (currentSuit.Proto.curexp + num >= suitNeedExp)
			{
				result = true;
			}
		}
		else
		{
			result = true;
		}
		return result;
	}
}
