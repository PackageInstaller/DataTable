#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CSnap.UIFramework;

namespace CSnap.Client;

public class CarouselIndicatorItem : AUIItemView
{
	private MonoCarouselIndicatorItem _monoData;

	private int _lastIndex = -1;

	private int _lastNum;

	private int _selIndex = -1;

	private List<CarouselIndicatorCell> _items = new List<CarouselIndicatorCell>();

	private int _maxCount = 999;

	protected override void OnClose()
	{
		base.OnClose();
		ClearItem();
	}

	private void BindUI()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoCarouselIndicatorItem>();
		}
	}

	public void SetMaxCount(int MaxCount)
	{
		_maxCount = MaxCount;
	}

	public void SetData(int curIndex, int totalCount, bool isOneShow = false)
	{
		if (totalCount <= 0)
		{
			CSnapLogInstance.Error("参数 无效");
			ClearItem();
			return;
		}
		if (curIndex > totalCount - 1)
		{
			CSnapLogInstance.Error("索引越界了！！！");
			ClearItem();
			return;
		}
		if (!isOneShow && totalCount <= 1)
		{
			ClearItem();
			return;
		}
		BindUI();
		int num = math.clamp(totalCount, 0, _maxCount) - _items.Count;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				CarouselIndicatorCell component = _monoData.listCarouselIndicator.AddListItem().GetComponent<CarouselIndicatorCell>();
				UIUtils.SetActive(component.HL, flag: false);
				_items.Add(component);
			}
		}
		else if (num < 0)
		{
			num = -num;
			for (int j = 0; j < num; j++)
			{
				CarouselIndicatorCell carouselIndicatorCell = _items.get_Item(_items.Count - 1);
				_items.RemoveAt(_items.Count - 1);
				UIUtils.SetActive(carouselIndicatorCell.HL, flag: false);
				_monoData.listCarouselIndicator.IdleItem(carouselIndicatorCell.gameObject);
			}
		}
		if (_lastNum == 0)
		{
			_lastNum = totalCount;
		}
		if (_lastNum != totalCount)
		{
			_lastIndex += totalCount - _lastNum;
			_lastNum = totalCount;
		}
		int num2 = 0;
		if (_lastIndex > 0)
		{
			int num3 = curIndex - _lastIndex;
			num2 = math.clamp(_selIndex + num3, 0, _maxCount - 1);
		}
		else
		{
			num2 = math.clamp(curIndex, 0, _maxCount - 1);
		}
		_lastIndex = curIndex;
		num2 = math.clamp(num2, 0, _items.Count - 1);
		if (_selIndex != num2)
		{
			if (_selIndex >= 0 && _selIndex < _items.Count)
			{
				UIUtils.SetActive(_items.get_Item(_selIndex).HL, flag: false);
			}
			_selIndex = num2;
			UIUtils.SetActive(_items.get_Item(_selIndex).HL, flag: true);
		}
	}

	public void ClearItem()
	{
		BindUI();
		_items.Clear();
		_monoData.listCarouselIndicator.IdleAll();
		_lastIndex = -1;
		_selIndex = -1;
		_lastNum = 0;
	}
}
