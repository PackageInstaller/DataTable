using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using MarchingBytes;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiStoryReviewItemUIController : UIControllerBase
{
	public Action<TianDiZhanJiStoryReviewItemUIController> EventOnUIItemUpdate;

	public Action<TianDiZhanJiStoryReviewItemUIController> EventOnReviewBtnClick;

	private int m_itemIndex;

	private TianDiZhanJiStoryReviewItemData m_data;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reviewBtn;

	[AutoBind("./ScrollText/ViewPort/Content/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentTxt;

	public int ItemIndex => m_itemIndex;

	public TianDiZhanJiStoryReviewItemData Data => m_data;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_reviewBtn", OnReviewBtnClick);
		GetComponent<PoolObject>().EventOnScrollCellIndex += ScrollCellIndex;
	}

	public void RefreshView(TianDiZhanJiStoryReviewItemData p1)
	{
		m_data = p1;
		if (m_data != null)
		{
			m_rootStateCtrl.SetToUIStateExtra(p1.isLocked ? "Lock" : "Normal", p2: true);
			if (!p1.isLocked)
			{
				m_contentTxt.text = p1.content;
			}
		}
	}

	private void OnReviewBtnClick(UIControllerBase p1)
	{
		if (EventOnReviewBtnClick != null)
		{
			EventOnReviewBtnClick(this);
		}
	}

	private void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
		if (EventOnUIItemUpdate != null)
		{
			EventOnUIItemUpdate(this);
		}
	}
}
