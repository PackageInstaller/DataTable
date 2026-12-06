using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UICtrl_CommonList : MonoBehaviour
{
	public Transform uiTrans_addTo;

	private List<UIComponent_item> _listItem = new List<UIComponent_item>();

	[Header("通用模块")]
	public bool UseBase;

	public UIComponentBase UIComponentBase;

	private List<UIComponentBase> _listBases = new List<UIComponentBase>();

	public List<UIComponent_item> ListItem => _listItem;

	public void RefreshData(int itemNum)
	{
		ClearCommonComponent();
		ClearBaseComponent();
		CreateComponent(itemNum);
	}

	private void ClearCommonComponent()
	{
		for (int i = 0; i < _listItem.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listItem.get_Item(i));
		}
		_listItem.Clear();
	}

	private void ClearBaseComponent()
	{
		for (int i = 0; i < _listBases.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listBases.get_Item(i));
		}
		_listBases.Clear();
	}

	private void CreateComponent(int inNum)
	{
		if (UseBase)
		{
			for (int i = 0; i < inNum; i++)
			{
				UIComponentBase uIComponent = GLMisc.GetUIComponent<UIComponentBase>(UIComponentBase.name, uiTrans_addTo);
				uIComponent.gameObject.name = UIComponentBase.name + "_" + i;
				_listBases.Add(uIComponent);
			}
		}
		else
		{
			for (int j = 0; j < inNum; j++)
			{
				UIComponent_item uIComponent2 = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, uiTrans_addTo);
				uIComponent2.gameObject.name = Name_UIComponent.UIComponent_item + "_" + j;
				_listItem.Add(uIComponent2);
			}
		}
	}

	public void SetComponent(int inRows, float inX, float XDis, float inY, float YDis, Vector3 inScale, List<Vector4> inListDatas)
	{
		SetCommonComponent(inRows, inX, XDis, inY, YDis, inScale, inListDatas);
	}

	public void SetComponent(int inRows, float inX, float XDis, float inY, float YDis, Vector3 inScale, List<List<int>> inListDatas)
	{
		SetBaseComponent(inRows, inX, XDis, inY, YDis, inScale, inListDatas);
	}

	private void SetCommonComponent(int inRows, float inX, float XDis, float inY, float YDis, Vector3 inScale, List<Vector4> inListDatas)
	{
		int count = _listItem.Count;
		int num = count / inRows;
		if (count % inRows > 0)
		{
			num++;
		}
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < inRows; j++)
			{
				int num2 = inRows * i + j;
				if (num2 >= _listItem.Count)
				{
					break;
				}
				_listItem.get_Item(num2).transform.localScale = inScale;
				_listItem.get_Item(num2).transform.localPosition = new Vector3(inX + (float)j * XDis, inY - (float)i * YDis, 0f);
			}
		}
		if (inListDatas == null)
		{
			return;
		}
		for (int k = 0; k < inListDatas.Count; k++)
		{
			_listItem.get_Item(k).RefreshCount((int)inListDatas.get_Item(k).y);
			int itemRare = DataMisc.GetItemRare((int)inListDatas.get_Item(k).x);
			_listItem.get_Item(k).RefreshRarity(itemRare);
			GameData_Item gameDataItem = Singleton<DataHub>.Get().GetData<GameData_Item>((int)inListDatas.get_Item(k).x);
			_listItem.get_Item(k).SetItemIcon(gameDataItem);
			_listItem.get_Item(k).SetFunc((GameObject c) =>
			{
				CommonUI.ShowCommonItemTips(gameDataItem);
			});
		}
	}

	private void SetBaseComponent(int inRows, float inX, float XDis, float inY, float YDis, Vector3 inScale, List<List<int>> inListDatas)
	{
		int count = _listBases.Count;
		int num = count / inRows;
		if (count % inRows > 0)
		{
			num++;
		}
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < inRows; j++)
			{
				int num2 = inRows * i + j;
				if (num2 >= _listBases.Count)
				{
					break;
				}
				_listBases.get_Item(num2).transform.localScale = inScale;
				_listBases.get_Item(num2).transform.localPosition = new Vector3(inX + (float)j * XDis, inY - (float)i * YDis, 0f);
			}
		}
		if (inListDatas != null && inListDatas.Count != 0 && UIComponentBase.name == Name_UIComponent.UIComponent_dungeonInfo)
		{
			for (int k = 0; k < _listBases.Count; k++)
			{
			}
		}
	}
}
