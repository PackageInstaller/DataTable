using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_mailGiftList : MonoBehaviour
{
	private static readonly int _NUMBER_PER_LINE = 5;

	private static readonly int _STEP_X = 270;

	private static readonly int _STEP_Y = -254;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	public UI2DSprite uiSprite_MultipleLine;

	private List<UIComponent_item> _listComponent = new List<UIComponent_item>();

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_hori(component);
		}
	}

	public void RefreshData(ProtoData_Mail_Item[] in_listItem)
	{
		ClearComponent();
		updateUI(in_listItem);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void SetDisable(bool val)
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			_listComponent.get_Item(i).SetDisable();
		}
	}

	public UIComponent_item GetRarestItem()
	{
		return _listComponent.get_Item(_listComponent.Count - 1);
	}

	private void updateUI(ProtoData_Mail_Item[] in_listItem)
	{
		if (in_listItem != null)
		{
			ClearComponent();
			for (int i = 0; i < in_listItem.Length; i++)
			{
				createComponent(in_listItem[i]);
			}
			repositionComponent();
			if (in_listItem.Length > _NUMBER_PER_LINE)
			{
				GLMisc.SetActive(uiSprite_MultipleLine, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiSprite_MultipleLine, in_enable: false);
			}
		}
	}

	private void createComponent(ProtoData_Mail_Item in_item)
	{
		if (in_item == null)
		{
			return;
		}
		UIComponent_item uIComponent = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_item + "_" + _listComponent.Count + "(" + in_item.cItemId + ")";
			ProtoData_Item proto = new ProtoData_Item(in_item.cItemId, in_item.itemNum, in_item.star, in_item.level);
			CompItemData tmpData = new CompItemData(proto);
			uIComponent.RefreshData(tmpData, (GameObject c) =>
			{
				CommonUI.ShowCommonItemTips(tmpData.Proto, null, TipsType.RewardGet);
			});
			_listComponent.Add(uIComponent);
		}
	}

	private void repositionComponent()
	{
		sortComponent();
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			zero.z = _listComponent.get_Item(i).transform.localPosition.z;
			zero.x = i % _NUMBER_PER_LINE * _STEP_X;
			zero.y = 13 + i / _NUMBER_PER_LINE * _STEP_Y;
			if (_listComponent.get_Item(i).transform.localPosition != zero)
			{
				_listComponent.get_Item(i).transform.localPosition = zero;
			}
		}
	}

	private void sortComponent()
	{
		_listComponent.Sort((UIComponent_item a, UIComponent_item b) =>
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(a.ID);
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(b.ID);
			if (data.rare < data2.rare)
			{
				return -1;
			}
			return (data.rare > data2.rare) ? 1 : data.ID.CompareTo(data2.ID);
		});
	}
}
