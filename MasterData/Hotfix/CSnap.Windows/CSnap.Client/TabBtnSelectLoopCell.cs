using System.Collections;
using UnityEngine;

namespace CSnap.Client;

public class TabBtnSelectLoopCell : AUISelectLoopCell
{
	public CommonTabData tabData;

	public override void OnInitCell()
	{
		base.OnInitCell();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		tabData = (CommonTabData)dataList.get_Item(index);
		if (_ResetItemName)
		{
			transform.name = "cell" + tabData.cfgId;
		}
		SetLineShow(index != 0);
		RefreshTitle(LocalizationManager.Instance.GetLanguage(tabData.titleTxt));
		if (tabData.iconId > 0)
		{
			RefreshIcon(tabData.iconId);
		}
		if (!string.IsNullOrEmpty(tabData.iconPath))
		{
			RefreshIcon(tabData.iconPath);
		}
		RefreshRedDotBinding();
		RefreshByCustom(tabData, index);
		OnSelected(IsSelect);
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		UnbindRedDotitem();
		if (m_btn.animator != null)
		{
			AnimatorClipInfo[] currentAnimatorClipInfo = m_btn.animator.GetCurrentAnimatorClipInfo(0);
			if (currentAnimatorClipInfo.Length != 0)
			{
				m_btn.animator.Update(currentAnimatorClipInfo[0].clip.length);
			}
		}
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		if (tabData != null && tabData.clickCbFunc != null)
		{
			tabData.clickCbFunc(tabData.index, IsSelect);
		}
		RefreshTabSelectStatus(isSelect);
		if (tabData != null && string.IsNullOrEmpty(tabData.redDot))
		{
			RefreshCustomRedDot();
		}
	}

	public virtual void RefreshTitle(string str)
	{
	}

	public virtual void SetLineShow(bool isShow)
	{
	}

	public virtual void SetShowRedDot(bool isShow)
	{
	}

	public virtual void UnbindRedDotitem()
	{
	}

	public virtual void BindRedDotItem()
	{
	}

	public virtual void RefreshIcon(int id)
	{
	}

	public virtual void RefreshIcon(string path)
	{
	}

	public virtual void RefreshByCustom(CommonTabData data, int index)
	{
	}

	public override bool ClickCheck()
	{
		if (tabData.checkClickFunc != null)
		{
			return tabData.checkClickFunc();
		}
		return true;
	}

	public void RefreshTabSelectStatus(bool isSelect)
	{
		m_btn.interactable = !isSelect;
	}

	private void RefreshCustomRedDot()
	{
		bool showRedDot = false;
		if (tabData.refreshRedDotFunc != null)
		{
			showRedDot = tabData.refreshRedDotFunc();
		}
		SetShowRedDot(showRedDot);
	}

	public void RefreshRedDotBinding()
	{
		if (string.IsNullOrEmpty(tabData.redDot))
		{
			UnbindRedDotitem();
			tabData.RefreshCustomRedDotFunc = RefreshCustomRedDot;
		}
		else
		{
			BindRedDotItem();
		}
	}
}
