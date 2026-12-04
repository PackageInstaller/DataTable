using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIGirlMemoryTable : MonoBehaviour
{
	public List<UIGirlMemoryTableItem> items = new List<UIGirlMemoryTableItem>();

	private Action<int> _onItemClicked;

	private CanvasGroup _canvasGroup;

	private void Awake()
	{
		_canvasGroup = GetComponent<CanvasGroup>();
		foreach (UIGirlMemoryTableItem item in items)
		{
			item.RegisterOnClick(OnItemClicked);
		}
	}

	public void RegisterItemClicked(Action<int> onClicked)
	{
		_onItemClicked = (Action<int>)Delegate.Combine(_onItemClicked, onClicked);
	}

	public void UnRegisterItemClicked(Action<int> onClicked)
	{
		_onItemClicked = (Action<int>)Delegate.Remove(_onItemClicked, onClicked);
	}

	public void ShowTableList(IReadOnlyList<UIGirlMemory.ChapterData> chapters, int chapterCount)
	{
		foreach (UIGirlMemoryTableItem item in items)
		{
			bool flag = false;
			int num = chapters?.Count ?? 0;
			bool isLock = true;
			for (int i = 0; i < num && i < chapterCount; i++)
			{
				if (chapters.get_Item(i).cid == item.chapterId)
				{
					flag = true;
					isLock = chapters.get_Item(i).IsLock();
					break;
				}
			}
			item.gameObject.SetActive(flag);
			if (flag)
			{
				item.RefreshData(isLock);
				item.RefreshRedDot();
			}
		}
	}

	private void OnItemClicked(int chapterId)
	{
		_onItemClicked?.Invoke(chapterId);
	}

	public void SetAlpha(float alpha)
	{
		GetOrCreateCanvasGroup().alpha = alpha;
	}

	private CanvasGroup GetOrCreateCanvasGroup()
	{
		if (_canvasGroup == null)
		{
			_canvasGroup = GetComponent<CanvasGroup>();
			if (_canvasGroup == null)
			{
				_canvasGroup = gameObject.AddComponent<CanvasGroup>();
			}
		}
		return _canvasGroup;
	}
}
