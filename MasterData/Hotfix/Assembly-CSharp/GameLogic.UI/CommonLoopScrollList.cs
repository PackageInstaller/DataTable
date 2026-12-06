using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class CommonLoopScrollList : DynamicListBase
{
	public CommonItemRefersh refreshFunc;

	private void Awake()
	{
	}

	public void InitLoopList()
	{
		loop = true;
		uiPanel = transform.GetComponent<UIPanel>();
		uiWidget = GLMisc.GetChild(transform, "AddTo")?.GetComponent<UIWidget>();
		UIWidget component = uiComponent.transform.GetComponent<UIWidget>();
		if (component != null)
		{
			rowSpace = component.height;
			columnSpace = component.width;
		}
	}

	public void SetOffset(int row, int column)
	{
		rowOffset = ((rowOffset == 0f) ? ((float)row) : rowOffset);
		columnOffset = ((columnOffset == 0f) ? ((float)column) : columnOffset);
	}

	public override void InitList()
	{
	}

	public void RefreshList(int _dataCount)
	{
		if (IsInit)
		{
			ResetList(_dataCount);
		}
		else
		{
			InitList(_dataCount);
		}
	}

	private void RefreshAtIndex(int _dataIndex)
	{
		foreach (GameObject item in componentPool)
		{
			if (GetDataIndex(item) == _dataIndex)
			{
				UIComponentBase component = item.GetComponent<UIComponentBase>();
				refreshFunc?.Invoke(_dataIndex, component.transform);
			}
		}
	}

	protected override void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			UIComponentBase component = componentPool.get_Item(startComponent + i).GetComponent<UIComponentBase>();
			if (startData + i >= 0 && startData + i < Count)
			{
				GLMisc.SetActive(component, in_enable: true);
				refreshFunc?.Invoke(startData + i, component.transform);
			}
			else if (loop)
			{
				GLMisc.SetActive(component, in_enable: true);
				int num = startData + i;
				num %= Count;
				if (num < 0)
				{
					num += Count;
				}
				refreshFunc?.Invoke(num, component.transform);
			}
			else
			{
				GLMisc.SetActive(component, in_enable: false);
			}
		}
	}
}
