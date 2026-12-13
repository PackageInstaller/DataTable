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

	public void RefreshView(TianDiZhanJiStoryReviewItemData _1)
	{
		m_data = _1;
		if (m_data != null)
		{
			m_rootStateCtrl.SetToUIStateExtra(_1.isLocked ? "Lock" : "Normal", true);
			if (!_1.isLocked)
			{
				m_contentTxt.text = _1.content;
			}
		}
	}

	private void OnReviewBtnClick(UIControllerBase _1)
	{
		if (EventOnReviewBtnClick != null)
		{
			EventOnReviewBtnClick(this);
		}
	}

	private void ScrollCellIndex(int _1)
	{
		m_itemIndex = _1;
		if (EventOnUIItemUpdate != null)
		{
			EventOnUIItemUpdate(this);
		}
	}
}
