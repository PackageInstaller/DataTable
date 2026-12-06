using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class DList_Gift : DynamicListBase
{
	private LikeModel _model;

	private List<int> _listLoveGift;

	private int _oriCount;

	public override void InitList()
	{
		_model = Singleton<DataModelManager>.Get().GetModel<LikeModel>();
		if (_model != null)
		{
			_listLoveGift = _model.CurrentBuddy.Archive.LoveGifts;
			_oriCount = _model.GiftList.Count;
			InitList(_model.GiftList.Count);
		}
	}

	public void ResetDList()
	{
		if (_model != null)
		{
			if (_model.GiftList.Count < _oriCount)
			{
				ResetList();
			}
			else
			{
				ResetList(_model.GiftList.Count, resetPanel: false);
			}
			_oriCount = _model.GiftList.Count;
		}
	}

	public void RefreshSelect(int current)
	{
		List<(CompLikeGift, int)> list = _model.Select;
		if (list != null)
		{
			for (int i = 0; i < componentPool.Count; i++)
			{
				UIComponent_item component = componentPool.get_Item(i).GetComponent<UIComponent_item>();
				int num = 0;
				for (int j = 0; j < list.Count; j++)
				{
					if (list.get_Item(j).Item1.Valid() && component.ID == list.get_Item(j).Item1.Item.ID)
					{
						num = list.get_Item(j).Item2;
						break;
					}
				}
				component.RefreshStack(num > 0, num);
				component.RefreshSelect(num > 0);
				component.RefreshCurrent(component.ID == current);
			}
		}
		else
		{
			for (int k = 0; k < componentPool.Count; k++)
			{
				UIComponent_item component2 = componentPool.get_Item(k).GetComponent<UIComponent_item>();
				component2.RefreshSelect(isSelected: false);
				component2.RefreshCurrent(isCurrent: false);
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
			if (num >= 0 && num < _model.GiftList.Count)
			{
				CompLikeGift compLikeGift = _model.GiftList.get_Item(startData + i);
				if (!compLikeGift.Valid())
				{
					continue;
				}
				bool love = _listLoveGift.Contains(compLikeGift.Item.ID);
				uIComponent_item.RefreshData(compLikeGift.Proto, love, (GameObject obj) =>
				{
					UIComponent_item component = obj.GetComponent<UIComponent_item>();
					Singleton<SignalManager>.Get().Find<Signal_Flush_LikeUpgrade_ClickItem>()?.Invoke(component.ID, 1);
					RefreshSelect(component.ID);
				}, (GameObject obj) =>
				{
					UIComponent_item component = obj.GetComponent<UIComponent_item>();
					Singleton<SignalManager>.Get().Find<Signal_Flush_LikeUpgrade_ClickItem>()?.Invoke(component.ID, 1);
					RefreshSelect(component.ID);
				}, (GameObject obj) =>
				{
					UIComponent_item component = obj.GetComponent<UIComponent_item>();
					Singleton<SignalManager>.Get().Find<Signal_Flush_LikeUpgrade_ClickItem>()?.Invoke(component.ID, -1);
					RefreshSelect(component.ID);
				});
				List<(CompLikeGift, int)> list = _model.Select;
				int num2 = 0;
				for (int num3 = 0; num3 < list.Count; num3++)
				{
					if (list.get_Item(num3).Item1.Valid() && uIComponent_item.ID == list.get_Item(num3).Item1.Item.ID)
					{
						num2 = list.get_Item(num3).Item2;
						break;
					}
				}
				uIComponent_item.RefreshStack(num2 > 0, num2);
				uIComponent_item.RefreshSelect(num2 > 0);
				GLMisc.SetActive(gameObject, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(gameObject, in_enable: false);
			}
		}
	}
}
