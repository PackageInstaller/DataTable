using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_CommonTitle : UIComponentBase
{
	[Header("标题")]
	public UILabel uiLabel_titleName;

	public UILabel uiLabel_titleNameEn;

	public UILabel uiLabel_titleNameEnLow;

	[Header("详情")]
	public GameObject uiObj_detail;

	public UILabel uiLabel_detail;

	[Header("装饰")]
	public GameObject uiObj_tips;

	public override void Reset()
	{
	}

	public void CB_ShowDetail()
	{
		GLMisc.SetActive(uiObj_detail, in_enable: true);
	}

	public void CB_CloseDetail()
	{
		GLMisc.SetActive(uiObj_detail, in_enable: false);
	}

	public void Init(int depth, string name)
	{
		base.name = name;
		UIPanel uIPanel = gameObject.GetComponent<UIPanel>();
		if (uIPanel == null)
		{
			uIPanel = gameObject.AddComponent<UIPanel>();
		}
		uIPanel.depth = depth + 10;
		uIPanel.sortingLayerName = CustomSortingLayer.Default.ToString();
		uIPanel.useSortingOrder = true;
		uIPanel.sortingOrder = 0;
	}

	public void SetData(string titleName, string titleNameEn, string detail, bool isSecondView = false)
	{
		uiLabel_titleName.text = titleName;
		uiLabel_titleNameEn.text = titleNameEn;
		uiLabel_titleNameEnLow.text = titleNameEn;
		GLMisc.SetActive(uiLabel_titleNameEn, !isSecondView);
		GLMisc.SetActive(uiLabel_titleNameEnLow, isSecondView);
		uiLabel_detail.text = detail;
	}
}
