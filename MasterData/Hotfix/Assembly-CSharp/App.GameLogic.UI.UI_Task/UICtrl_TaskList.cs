using System.Collections.Generic;
using DG.Tweening;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace App.GameLogic.UI.UI_Task;

public class UICtrl_TaskList : MonoBehaviour
{
	private static readonly float Y_DIS = 250f;

	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	public UIComponent_Task uiObj_task;

	private List<UIComponent_Task> _listItem = new List<UIComponent_Task>();

	private int _dayIndex;

	[Header("整理模块")]
	public TaskItemAddTo TaskItemAddTo;

	public List<UIComponent_Task> ListItem => _listItem;

	public void RefreshData(int itemNum, bool isDay = true)
	{
		ClearComponent();
		CreateComponent(itemNum);
		if (TaskItemAddTo != null)
		{
			TaskItemAddTo.ShowAnim(isDay);
		}
		uiPanel.clipOffset = Vector2.zero;
		transform.localPosition = Vector3.zero;
		ShowAnim();
	}

	public List<int> GetCompleteTask()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < ListItem.Count; i++)
		{
			if (ListItem.get_Item(i).TaskData.ShowStatus == 1)
			{
				list.Add(ListItem.get_Item(i).TaskData.TaskId);
			}
		}
		return list;
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listItem.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listItem.get_Item(i));
		}
		_listItem.Clear();
	}

	private void CreateComponent(int inNum)
	{
		for (int i = 0; i < inNum; i++)
		{
			UIComponent_Task uIComponent = GLMisc.GetUIComponent<UIComponent_Task>(Name_UIComponent.UIComponent_Task, uiTrans_addTo);
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_Task + "_" + i;
			uIComponent.transform.localPosition = new Vector3(0f, (float)(-i) * Y_DIS);
			_listItem.Add(uIComponent);
		}
	}

	public void SetListDatas(List<TaskData> listTaskDatas)
	{
		if (listTaskDatas == null || listTaskDatas.Count == 0)
		{
			return;
		}
		for (int i = 0; i < listTaskDatas.Count; i++)
		{
			if (_listItem.get_Item(i) != null)
			{
				DataMisc.PreDealData(listTaskDatas.get_Item(i));
			}
		}
		List<TaskData> list = new List<TaskData>();
		List<TaskData> list2 = new List<TaskData>();
		List<TaskData> list3 = new List<TaskData>();
		for (int j = 0; j < listTaskDatas.Count; j++)
		{
			TaskData taskData = listTaskDatas.get_Item(j);
			if (taskData.ShowStatus == 1)
			{
				list.Add(taskData);
			}
			else if (taskData.ShowStatus == 3)
			{
				list3.Add(taskData);
			}
			else
			{
				list2.Add(taskData);
			}
		}
		list2.AddRange(list3);
		list.AddRange(list2);
		for (int k = 0; k < list.Count; k++)
		{
			if (_listItem.get_Item(k) != null)
			{
				_listItem.get_Item(k).RefreshData(list.get_Item(k));
			}
		}
	}

	private void ShowAnim()
	{
		_dayIndex = 0;
		foreach (UIComponent_Task item in _listItem)
		{
			item.GetComponent<UIWidget>().alpha = 0f;
		}
		DoAppearFade();
	}

	private void DoAppearFade()
	{
		if (_dayIndex != _listItem.Count)
		{
			UIWidget midData = _listItem.get_Item(_dayIndex).GetComponent<UIWidget>();
			DOTween.To(() => midData.alpha, (float a) =>
			{
				midData.alpha = a;
			}, 1f, 0.15f);
			_dayIndex++;
			Invoke("DoAppearFade", 0.1f);
		}
	}
}
