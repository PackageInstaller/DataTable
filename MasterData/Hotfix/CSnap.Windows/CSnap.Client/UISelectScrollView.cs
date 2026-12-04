using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace CSnap.Client;

public class UISelectScrollView : UIScrollView, ISelectScrollHandler
{
	public bool allowSwitchOff = true;

	public bool allowMultiSwitch;

	public bool showWholeCellIfSelect = true;

	private int m_selectIndex = -1;

	public List<int> selectList;

	protected Action<int, int> onSelectChange;

	protected Func<int, bool> onCheckSelectFunc;

	private TweenerCore<float, float, FloatOptions> moveTween;

	public int selectIndex
	{
		get
		{
			if (allowMultiSwitch)
			{
				return -1;
			}
			return m_selectIndex;
		}
	}

	public void SetSelect(int value)
	{
		OnSelect(value);
	}

	public bool CheckSelect(int value)
	{
		if (onCheckSelectFunc != null)
		{
			return onCheckSelectFunc(value);
		}
		return true;
	}

	public void ClearSelect()
	{
		if (!allowMultiSwitch)
		{
			m_selectIndex = -1;
		}
		else
		{
			selectList.Clear();
		}
	}

	public bool CheckIsSelect(int value)
	{
		if (!allowMultiSwitch)
		{
			return m_selectIndex == value;
		}
		if (selectList != null)
		{
			return selectList.Contains(value);
		}
		return false;
	}

	public virtual void SetCanSelectFunc(Func<int, bool> func)
	{
		onCheckSelectFunc = func;
	}

	public virtual void SetSelectChangeCallback(Action<int, int> func)
	{
		onSelectChange = func;
	}

	public override void UpdateScrollView(IList dataList, bool playUpdateAnim = true)
	{
		int num = -1;
		if (!allowSwitchOff)
		{
			if (!allowMultiSwitch)
			{
				num = selectIndex;
				if (num == -1)
				{
					num = 0;
				}
			}
			else
			{
				if (selectList == null)
				{
					selectList = CollectionPool<List<int>, int>.Get();
				}
				if (selectList.Count == 0)
				{
					num = 0;
				}
			}
		}
		UpdateScrollView(dataList, num, playUpdateAnim);
	}

	public void UpdateScrollView(IList dataList, int defIndex, bool playUpdateAnim = true)
	{
		_dataList = dataList;
		SetSelect(defIndex);
		UpdateData(progressiveShowTime < 0.01f, playUpdateAnim);
		if (progressiveShowTime < 0.01f)
		{
			InternalScrollTo(defIndex);
		}
	}

	public void UpdateScrollViewUnSelect(IList dataList, int defIndex, bool playUpdateAnim = true)
	{
		_dataList = dataList;
		UpdateData(progressiveShowTime < 0.01f, playUpdateAnim);
		if (progressiveShowTime < 0.01f)
		{
			InternalScrollTo(defIndex);
		}
	}

	private void OnSelect(int index)
	{
		if (_dataList == null || _dataList.Count == 0)
		{
			return;
		}
		if (index >= _dataList.Count)
		{
			Debug.LogError($"##### Invalid Index: {index}!!!");
			return;
		}
		if (!allowMultiSwitch)
		{
			if (index == -1 || selectIndex == index)
			{
				if (allowSwitchOff)
				{
					int num = selectIndex;
					m_selectIndex = -1;
					onSelectChange?.Invoke(num, -1);
					SetSelectItem(num, isSelect: false);
				}
				return;
			}
			int num2 = selectIndex;
			m_selectIndex = index;
			onSelectChange?.Invoke(num2, selectIndex);
			if (managedItems != null)
			{
				SetSelectItem(num2, isSelect: false);
				SetSelectItem(selectIndex, isSelect: true);
			}
			return;
		}
		if (selectList == null)
		{
			selectList = CollectionPool<List<int>, int>.Get();
		}
		if (index != -1)
		{
			if (!selectList.Contains(index))
			{
				selectList.Add(index);
				onSelectChange?.Invoke(-1, index);
				SetSelectItem(index, isSelect: true);
			}
			else if (selectList.Count > 0)
			{
				selectList.Remove(index);
				onSelectChange?.Invoke(index, -1);
				SetSelectItem(index, isSelect: false);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		ClearSelect();
		SetSelectChangeCallback(null);
	}

	private void SetSelectItem(int index, bool isSelect)
	{
		if (index > -1 && managedItems.Count > index && managedItems.get_Item(index).loopCell != null)
		{
			(managedItems.get_Item(index).loopCell as AUISelectLoopCell).OnSelected(isSelect);
			if (showWholeCellIfSelect & isSelect)
			{
				CheckWholeCellShow(index);
			}
		}
	}

	private void CheckWholeCellShow(int index)
	{
		if (allowMultiSwitch)
		{
			return;
		}
		if (moveTimerId != 0)
		{
			if (moveTween != null)
			{
				moveTween.Kill();
				moveTween = null;
			}
		}
		else
		{
			if (!CanItemSeen(index))
			{
				return;
			}
			Rect rect = new Rect(refRect.position - content.anchoredPosition, refRect.size);
			Rect rect2 = managedItems.get_Item(index).rect;
			AUILoopCell item = GetItem(index);
			if (item == null)
			{
				return;
			}
			item.GetComponent<RectTransform>();
			if (scrollView.horizontal)
			{
				bool flag = rect2.position.x - spacing.x < rect.x;
				bool flag2 = rect2.position.x + rect2.width + spacing.x > rect.x + rect.width;
				if (flag2 | flag)
				{
					float num = (flag ? (rect.x - rect2.x + spacing.x) : (rect2.position.x + rect2.width + spacing.x - rect.x - rect.width)) / (content.rect.width - scrollView.viewport.rect.width);
					float endValue = Mathf.Clamp01(flag ? (scrollView.horizontalNormalizedPosition - num) : (scrollView.horizontalNormalizedPosition + num));
					moveTween = DOTween.To(() => scrollView.horizontalNormalizedPosition, (float value) =>
					{
						scrollView.horizontalNormalizedPosition = value;
					}, endValue, 0.2f).SetEase(Ease.InOutSine);
				}
			}
			if (!scrollView.vertical)
			{
				return;
			}
			bool flag3 = rect2.position.y + rect2.height + spacing.y > rect.position.y + rect.height;
			bool flag4 = rect2.position.y - spacing.y < rect.position.y;
			if (flag4 | flag3)
			{
				float num2 = (flag3 ? (rect2.position.y + rect2.height + spacing.y - rect.position.y - rect.height) : (rect.position.y + spacing.y - rect2.position.y)) / (content.rect.height - scrollView.viewport.rect.height);
				float endValue2 = Mathf.Clamp01(flag4 ? (scrollView.verticalNormalizedPosition - num2) : (scrollView.verticalNormalizedPosition + num2));
				moveTween = DOTween.To(() => scrollView.verticalNormalizedPosition, (float value) =>
				{
					scrollView.verticalNormalizedPosition = value;
				}, endValue2, 0.2f).SetEase(Ease.InOutSine);
			}
		}
	}

	protected override AUILoopCell CreateCell()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(itemTemplate.gameObject);
		AUILoopCell aUILoopCell = gameObject.GetComponent<AUISelectLoopCell>();
		if (aUILoopCell == null)
		{
			aUILoopCell = gameObject.AddComponent<UISelectLoopCell>();
		}
		return aUILoopCell;
	}
}
