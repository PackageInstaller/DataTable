using System.Collections.Generic;
using DG.Tweening;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class DList_TaskList : DynamicListBase
{
	private List<TaskData> _taskDatas = new List<TaskData>();

	private List<int> _completeList = new List<int>();

	private int _dayIndex;

	public List<int> CompleteList => _completeList;

	public override void InitList()
	{
		_completeList.Clear();
		SortTasks();
		for (int i = 0; i < _taskDatas.Count && _taskDatas.get_Item(i).ShowStatus == 1; i++)
		{
			_completeList.Add(_taskDatas.get_Item(i).TaskId);
		}
		InitList(_taskDatas.Count);
		ShowAnim();
	}

	public void SetTaskData(List<TaskData> tasks)
	{
		_taskDatas.Clear();
		if (tasks != null && tasks.Count != 0)
		{
			for (int i = 0; i < tasks.Count; i++)
			{
				DataMisc.PreDealData(tasks.get_Item(i));
			}
			_taskDatas = tasks;
		}
	}

	private void SortTasks()
	{
		List<TaskData>[] array = new List<TaskData>[4];
		for (int i = 0; i < 4; i++)
		{
			array[i] = new List<TaskData>();
		}
		for (int j = 0; j < _taskDatas.Count; j++)
		{
			if (_taskDatas.get_Item(j).ShowStatus == 1)
			{
				array[0].Add(_taskDatas.get_Item(j));
			}
			else if (_taskDatas.get_Item(j).ShowStatus == 2)
			{
				array[1].Add(_taskDatas.get_Item(j));
			}
			else if (_taskDatas.get_Item(j).ShowStatus == 0)
			{
				array[2].Add(_taskDatas.get_Item(j));
			}
			else
			{
				array[3].Add(_taskDatas.get_Item(j));
			}
		}
		_taskDatas = new List<TaskData>();
		_taskDatas.AddRange(array[0]);
		_taskDatas.AddRange(array[1]);
		_taskDatas.AddRange(array[2]);
		_taskDatas.AddRange(array[3]);
	}

	private void ShowAnim()
	{
		_dayIndex = 0;
		foreach (GameObject item in componentPool)
		{
			item.GetComponent<UIWidget>().alpha = 0f;
		}
		DoAppearFade();
	}

	private void DoAppearFade()
	{
		if (_dayIndex != componentPool.Count)
		{
			UIWidget midData = componentPool.get_Item(_dayIndex).GetComponent<UIWidget>();
			DOTween.To(() => midData.alpha, (float a) =>
			{
				midData.alpha = a;
			}, 1f, 0.15f);
			_dayIndex++;
			Invoke("DoAppearFade", 0.1f);
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			int index = startComponent + i;
			int num = startData + i;
			GameObject gameObject = componentPool.get_Item(index);
			TaskData taskData = ((num >= 0 && num <= _taskDatas.Count - 1) ? _taskDatas.get_Item(num) : null);
			gameObject.name = Name_UIComponent.UIComponent_Task + num;
			UIComponent_Task component = gameObject.GetComponent<UIComponent_Task>();
			if (taskData == null)
			{
				GLMisc.SetActive(gameObject, in_enable: false);
				continue;
			}
			GLMisc.SetActive(gameObject, in_enable: true);
			component.RefreshData(taskData);
		}
	}
}
