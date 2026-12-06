using System;
using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UICtrl_DailyDungeonEntrance : MonoBehaviour
{
	public UIScrollView uIScrollView;

	public UIPanel uiPanel_list;

	public Transform[] listDungeonTrans = new Transform[5];

	public Transform uiTrans_addTo;

	private List<UIComponent_DailyDungeonEntrance> _listItem = new List<UIComponent_DailyDungeonEntrance>();

	private int _dungeonIndex;

	public List<UIComponent_DailyDungeonEntrance> ListDaily => _listItem;

	public void SetBossDungeonIndex(int dungeonIndex)
	{
		_dungeonIndex = dungeonIndex;
	}

	public void RefreshData(int itemNum, int type, bool isBoss = false)
	{
		ClearComponent();
		CreateComponent(itemNum, isBoss);
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listItem.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listItem.get_Item(i));
		}
		GLMisc.SetActive(listDungeonTrans, in_enable: false);
		_listItem.Clear();
	}

	private void CreateComponent(int inNum, bool isBoss = false)
	{
		for (int i = 0; i < inNum; i++)
		{
			UIComponent_DailyDungeonEntrance uIComponent = GLMisc.GetUIComponent<UIComponent_DailyDungeonEntrance>(Name_UIComponent.UIComponent_DailyDungeonEntrance, uiTrans_addTo);
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_DailyDungeonEntrance + "_" + i;
			_listItem.Add(uIComponent);
		}
	}

	public void SetDatas(List<GameData_Dungeon> listBaseData, List<GameData_DungeonGeneral> listDungeonData, int career)
	{
		int num = -1;
		for (int i = 0; i < _listItem.Count; i++)
		{
			if (i < listBaseData.Count && i < listDungeonData.Count)
			{
				_listItem.get_Item(i).InitData(listBaseData.get_Item(i), listDungeonData.get_Item(i), i, career);
				if (_listItem.get_Item(i).IsPass)
				{
					num = i;
				}
				_listItem.get_Item(i).transform.parent = GetParent(listDungeonData.get_Item(i));
				_listItem.get_Item(i).transform.localPosition = Vector3.zero;
			}
		}
		int num2 = 1;
		for (int j = 0; j < _listItem.Count; j++)
		{
			if (j < listBaseData.Count && j < listDungeonData.Count)
			{
				UIComponent_DailyDungeonEntrance item = _listItem.get_Item(j);
				GLMisc.SetActive(item, in_enable: false);
				float time = 0f;
				if (j >= num - 4)
				{
					time = 0.1f * (float)num2;
					num2++;
				}
				GameTimer.CreateOnce("UICtrl_DailyDungeonEntrance" + j, time, null, () =>
				{
					GLMisc.SetActive(item, in_enable: true);
					item?.PlayOpenAnim();
				});
			}
		}
	}

	public void RefreshDatas(List<GameData_Dungeon> listBaseData, List<GameData_DungeonGeneral> listDungeonData, int career)
	{
		for (int i = 0; i < _listItem.Count; i++)
		{
			if (i < listBaseData.Count && i < listDungeonData.Count)
			{
				_listItem.get_Item(i).InitData(listBaseData.get_Item(i), listDungeonData.get_Item(i), i, career);
			}
		}
	}

	private Transform GetParent(GameData_DungeonGeneral generalData)
	{
		int type = generalData.type;
		if (type - 1 < listDungeonTrans.Length)
		{
			Transform transform = listDungeonTrans[type - 1];
			GLMisc.SetActive(transform, in_enable: true);
			return GLMisc.GetChild(transform, generalData.iconPosition.ToString()) ?? transform;
		}
		return uiTrans_addTo;
	}

	public void FocusOnDungeon()
	{
		UIComponent_DailyDungeonEntrance uIComponent_DailyDungeonEntrance = null;
		UIComponent_DailyDungeonEntrance uIComponent_DailyDungeonEntrance2 = null;
		for (int i = 0; i < _listItem.Count; i++)
		{
			if (!_listItem.get_Item(i).IsPass)
			{
				uIComponent_DailyDungeonEntrance = _listItem.get_Item(i);
				break;
			}
			if (i == _listItem.Count - 1 && _listItem.get_Item(i).IsPass)
			{
				uIComponent_DailyDungeonEntrance2 = _listItem.get_Item(i);
			}
		}
		if (uIComponent_DailyDungeonEntrance == null && uIComponent_DailyDungeonEntrance2 != null)
		{
			uIComponent_DailyDungeonEntrance = uIComponent_DailyDungeonEntrance2;
		}
		if (uIComponent_DailyDungeonEntrance != null)
		{
			float num = Math.Abs(uIComponent_DailyDungeonEntrance.transform.parent.transform.localPosition.y) - 100f + 270f;
			float y = uiPanel_list.GetViewSize().y;
			if (num >= y)
			{
				uIScrollView.MoveRelative(new Vector3(uiPanel_list.transform.localPosition.x, num - y, uiPanel_list.transform.localPosition.z));
			}
		}
	}

	public void UpdateScorllViewSize(bool hasExtraDrop)
	{
		if (hasExtraDrop)
		{
			uiPanel_list.bottomAnchor.absolute = 192;
		}
		else
		{
			uiPanel_list.bottomAnchor.absolute = 132;
		}
	}
}
