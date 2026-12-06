using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_activityDungeonEntranceList : MonoBehaviour
{
	public Transform uiTrans_addTo;

	public UIPanel uiPanel_list;

	public Transform uiTrans_top;

	public Transform uiTrans_bot;

	[Header("HoldUp")]
	public GameObject uiObj_holdUpTop;

	public GameObject uiObj_holdUpTopRotate;

	public GameObject uiObj_holdUpBot;

	public GameObject uiObj_holdUpBotRotate;

	private List<UIComponent_dungeonEntrance> _listComponent = new List<UIComponent_dungeonEntrance>();

	private List<UIComponent_actDungeonEntrance> _listActComponent = new List<UIComponent_actDungeonEntrance>();

	public List<UIComponent_dungeonEntrance> ListComponent => _listComponent;

	public List<UIComponent_actDungeonEntrance> ListActComponent => _listActComponent;

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
		for (int j = 0; j < _listActComponent.Count; j++)
		{
			GLMisc.ReleaseUIComponent(_listActComponent.get_Item(j));
		}
		_listActComponent.Clear();
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel_list);
	}

	public void RefreshData(List<GameData_DungeonDramaActivity> listDrama, int chapterId, bool isSup)
	{
		ClearComponent();
		if (listDrama != null)
		{
			UpdateUI(listDrama, chapterId, isSup);
		}
	}

	public void FocusOnDungeon(GameData_DungeonDramaActivity drama, bool latest, bool isSup)
	{
		if (drama == null)
		{
			return;
		}
		if (isSup)
		{
			UIComponent_actDungeonEntrance comp = null;
			for (int i = 0; i < _listActComponent.Count; i++)
			{
				if (_listActComponent.get_Item(i).ActDrama == drama && _listActComponent.get_Item(i).Visible)
				{
					comp = _listActComponent.get_Item(i);
				}
				else
				{
					_listActComponent.get_Item(i).RefreshSelect(select: false);
				}
			}
			if (!(comp != null))
			{
				return;
			}
			float num = comp.transform.localPosition.y + uiTrans_addTo.localPosition.y;
			Vector3 vector = uiTrans_addTo.InverseTransformPoint(uiTrans_top.position);
			Vector3 vector2 = uiTrans_addTo.InverseTransformPoint(uiTrans_bot.position);
			SpringPanel springPanel = null;
			if (num > vector.y)
			{
				springPanel = SpringPanel.Begin(uiPanel_list.gameObject, new Vector3(uiPanel_list.transform.localPosition.x, vector.y - num, uiPanel_list.transform.localPosition.z), 8f);
			}
			else if (num < vector2.y)
			{
				springPanel = SpringPanel.Begin(uiPanel_list.gameObject, new Vector3(uiPanel_list.transform.localPosition.x, vector2.y - num, uiPanel_list.transform.localPosition.z), 8f);
			}
			if (springPanel != null)
			{
				GameTimer.Create(0.33f, null, () =>
				{
					if (comp != null)
					{
						comp.RefreshSelect(latest);
					}
				});
			}
			else
			{
				comp.RefreshSelect(latest);
			}
			return;
		}
		UIComponent_dungeonEntrance comp2 = null;
		for (int num2 = 0; num2 < _listComponent.Count; num2++)
		{
			if (_listComponent.get_Item(num2).ActDrama == drama && _listComponent.get_Item(num2).Visible)
			{
				comp2 = _listComponent.get_Item(num2);
			}
			else
			{
				_listComponent.get_Item(num2).RefreshSelect(select: false);
			}
		}
		if (!(comp2 != null))
		{
			return;
		}
		float num3 = comp2.transform.localPosition.y + uiTrans_addTo.localPosition.y;
		Vector3 vector3 = uiTrans_addTo.InverseTransformPoint(uiTrans_top.position);
		Vector3 vector4 = uiTrans_addTo.InverseTransformPoint(uiTrans_bot.position);
		SpringPanel springPanel2 = null;
		if (num3 > vector3.y)
		{
			springPanel2 = SpringPanel.Begin(uiPanel_list.gameObject, new Vector3(uiPanel_list.transform.localPosition.x, vector3.y - num3, uiPanel_list.transform.localPosition.z), 8f);
		}
		else if (num3 < vector4.y)
		{
			springPanel2 = SpringPanel.Begin(uiPanel_list.gameObject, new Vector3(uiPanel_list.transform.localPosition.x, vector4.y - num3, uiPanel_list.transform.localPosition.z), 8f);
		}
		if (springPanel2 != null)
		{
			GameTimer.Create(0.33f, null, () =>
			{
				if (comp2 != null)
				{
					comp2.RefreshSelect(latest);
				}
			});
		}
		else
		{
			comp2.RefreshSelect(latest);
		}
	}

	private void UpdateUI(List<GameData_DungeonDramaActivity> listDrama, int chapterId, bool isSup)
	{
		for (int i = 0; i < listDrama.Count; i++)
		{
			CreateComponent(listDrama.get_Item(i), chapterId, i, isSup);
		}
		if (isSup)
		{
			for (int j = 0; j < _listActComponent.Count; j++)
			{
				string[] array = _listActComponent.get_Item(j).ActDrama.preLevel.Split('|');
				for (int k = 0; k < array.Length; k++)
				{
					if (!int.TryParse(array[k], out var result))
					{
						continue;
					}
					for (int l = 0; l < _listActComponent.Count; l++)
					{
						if (_listActComponent.get_Item(l).ActDrama.ID == result && _listActComponent.get_Item(l).Visible)
						{
							Vector3 localPosition = _listActComponent.get_Item(l).gameObject.transform.localPosition;
							_listActComponent.get_Item(j).RefreshLine(localPosition);
							break;
						}
					}
				}
			}
			return;
		}
		for (int m = 0; m < _listComponent.Count; m++)
		{
			string[] array2 = _listComponent.get_Item(m).ActDrama.preLevel.Split('|');
			for (int n = 0; n < array2.Length; n++)
			{
				if (!int.TryParse(array2[n], out var result2))
				{
					continue;
				}
				for (int num = 0; num < _listComponent.Count; num++)
				{
					if (_listComponent.get_Item(num).ActDrama.ID == result2 && _listComponent.get_Item(num).Visible)
					{
						Vector3 localPosition2 = _listComponent.get_Item(num).gameObject.transform.localPosition;
						_listComponent.get_Item(m).RefreshLine(localPosition2);
						break;
					}
				}
			}
		}
	}

	private void CreateComponent(GameData_DungeonDramaActivity dramaData, int chapterId, int order, bool isSup)
	{
		if (dramaData == null)
		{
			return;
		}
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dramaData.ID);
		if (data == null)
		{
			return;
		}
		if (isSup)
		{
			UIComponent_actDungeonEntrance uIComponent = GLMisc.GetUIComponent<UIComponent_actDungeonEntrance>(Name_UIComponent.UIComponent_actDungeonEntrance, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.gameObject.name = Name_UIComponent.UIComponent_actDungeonEntrance + dramaData.ID;
				_listActComponent.Add(uIComponent);
				uIComponent.Init(data, dramaData, chapterId, order + 1, uiPanel_list);
			}
		}
		else
		{
			UIComponent_dungeonEntrance uIComponent2 = GLMisc.GetUIComponent<UIComponent_dungeonEntrance>(Name_UIComponent.UIComponent_dungeonEntrance, uiTrans_addTo);
			if (!(uIComponent2 == null))
			{
				uIComponent2.gameObject.name = Name_UIComponent.UIComponent_dungeonEntrance + dramaData.ID;
				_listComponent.Add(uIComponent2);
				uIComponent2.Init(data, dramaData, chapterId, order + 1, uiPanel_list);
			}
		}
	}
}
