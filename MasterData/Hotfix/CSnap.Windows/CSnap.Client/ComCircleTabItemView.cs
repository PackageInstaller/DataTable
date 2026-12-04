using System.Collections;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ComCircleTabItemView : AUISelectLoopCell
{
	public UIButton button;

	public Image imgSelectIcon;

	public Image imgNormalIcon;

	public GameObject goSelect;

	public GameObject goNormal;

	public RedDotItem redDotItem;

	public override void OnInitCell()
	{
		base.OnInitCell();
		button.interactable = true;
	}

	public override void OnSelected(bool isSelect)
	{
		button.interactable = !isSelect;
		goSelect.SetActive(isSelect);
		goNormal.SetActive(!isSelect);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (index >= 0 && index < dataList.Count && dataList.get_Item(index) is CommonTabData commonTabData)
		{
			UIUtils.SetImageAsync(commonTabData.iconId, imgSelectIcon);
			UIUtils.SetImageAsync(commonTabData.iconId, imgNormalIcon);
			OnSelected(IsSelect);
			redDotItem.BindRedDot(commonTabData.redDot, commonTabData.redParam);
		}
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		redDotItem.UnbindRedDot();
	}
}
