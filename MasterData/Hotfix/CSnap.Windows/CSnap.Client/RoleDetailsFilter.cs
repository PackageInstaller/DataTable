using System.Collections.Generic;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class RoleDetailsFilter : AUIItemView
{
	private MonoRoleDetailsFilter monoData;

	public int m_value;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleDetailsFilter>();
		}
		monoData.btnType.onClick.AddListener(OnButtonSiftClick);
		monoData.btnFilterClear.onClick.AddListener(OnButtonClearSiftClick);
		monoData.btnFilterConfirm.onClick.AddListener(OnButtonConfirmClick);
		monoData.transFilter.gameObject.SetActive(value: false);
		m_value = int.MaxValue;
	}

	protected override void OnClear()
	{
		monoData.btnType?.onClick.RemoveListener(OnButtonSiftClick);
		monoData.btnFilterClear.onClick.RemoveListener(OnButtonClearSiftClick);
		monoData.btnFilterConfirm.onClick.RemoveListener(OnButtonConfirmClick);
	}

	public void SetCurFilter(int filter)
	{
		m_value = filter;
		RefreshFilterUI();
	}

	private void RefreshSift(int filter = int.MaxValue)
	{
		List<RoleType> dataList = PbConfigManager.GetTables().TbRoleType.DataList;
		monoData.listFilter.RemoveAll();
		int i = 0;
		for (int count = dataList.Count; i < count; i++)
		{
			RoleType roleType = dataList.get_Item(i);
			GameObject gameObject = monoData.listFilter.AddListItem();
			MonoEditTeamFilterItem component = gameObject.GetComponent<MonoEditTeamFilterItem>();
			if (component != null)
			{
				component.txtItemType.SetText((ulong)roleType.Type);
				UIUtils.SetImageAsync(roleType.TypeIcon, component.imgToggle);
				component.transItemCheckmarkSingle.gameObject.SetActive(value: false);
				component.transItemCheckmark.gameObject.SetActive(value: true);
				int iValue = i;
				Toggle component2 = gameObject.GetComponent<Toggle>();
				component2.onValueChanged.RemoveAllListeners();
				component2.onValueChanged.AddListener((bool bValue) =>
				{
					monoData.listFilter.GetItemByIndex(iValue).GetComponent<MonoEditTeamFilterItem>().imgFilterSelect.gameObject.SetActive(bValue);
				});
				component2.SetIsOnWithoutNotify(filter != int.MaxValue && (filter & (1 << i)) > 0);
				component.imgFilterSelect.gameObject.SetActive(component2.isOn);
			}
		}
	}

	private void RefreshFilterUI()
	{
		bool activeSelf = monoData.transFilter.gameObject.activeSelf;
		monoData.imgUpType.gameObject.SetActive(activeSelf);
		monoData.imgArrowType.gameObject.SetActive(!activeSelf);
	}

	private void OnButtonSiftClick()
	{
		bool activeSelf = monoData.transFilter.gameObject.activeSelf;
		monoData.transFilter.gameObject.SetActive(!activeSelf);
		if (activeSelf)
		{
			m_value = int.MaxValue;
			List<RoleType> dataList = PbConfigManager.GetTables().TbRoleType.DataList;
			bool flag = false;
			int i = 0;
			for (int count = dataList.Count; i < count; i++)
			{
				if (monoData.listFilter.GetItemByIndex(i).GetComponent<Toggle>().isOn)
				{
					m_value |= 1 << i;
					flag = true;
				}
				else
				{
					m_value ^= 1 << i;
				}
			}
			if (!flag)
			{
				m_value = int.MaxValue;
			}
			monoData.transFilter.GetComponent<UIPopMaskBlocker>().ClearMaskBlocker();
			Finished(m_value);
		}
		else
		{
			UIPopMaskBlocker component = monoData.transFilter.GetComponent<UIPopMaskBlocker>();
			component.CreateMaskBlocker();
			component.SetOnClickFunc(OnFilterCloseClick);
			RefreshSift(m_value);
		}
		monoData.imgArrowType.gameObject.SetActive(activeSelf);
		monoData.imgUpType.gameObject.SetActive(!activeSelf);
	}

	private void OnButtonClearSiftClick()
	{
		RefreshSift();
	}

	private void OnButtonConfirmClick()
	{
		OnButtonSiftClick();
	}

	private void OnFilterCloseClick()
	{
		bool activeSelf = monoData.transFilter.gameObject.activeSelf;
		monoData.transFilter.GetComponent<UIPopMaskBlocker>().ClearMaskBlocker();
		monoData.transFilter.gameObject.SetActive(!activeSelf);
		monoData.imgArrowType.gameObject.SetActive(activeSelf);
		monoData.imgUpType.gameObject.SetActive(!activeSelf);
	}

	private void Finished(int filterResult)
	{
		m_value = filterResult;
		Signals.Get<RoleListFilterChanged>().Dispatch();
		RefreshFilterUI();
	}
}
