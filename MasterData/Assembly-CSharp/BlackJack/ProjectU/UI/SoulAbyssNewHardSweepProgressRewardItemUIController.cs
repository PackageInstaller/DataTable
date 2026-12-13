using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardSweepProgressRewardItemUIController : UIControllerBase
{
	private int m_sweepTimes;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./ItemGroup/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./ItemGroup/Quailty", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemRarityImg;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepTimesText;

	[AutoBind("./TextLight", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepTimesLightText;

	[AutoBind("./NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	public Action<int> ActionOnRewardIconClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnItemBtnClick);
	}

	public void FillItemInfo(BagItem _1, int _1, int _1)
	{
		m_sweepTimes = _1;
		UIUtility.SetItemIcon(m_itemIcon, _1.m_itemId);
		UIUtility.SetItemRarityIcon(m_itemRarityImg, _1.m_itemId);
		m_itemCount.SetTextSafely(_1.m_count);
		m_sweepTimesText.SetTextSafely(_1.ToString());
		m_sweepTimesLightText.SetTextSafely(_1.ToString());
		CommonUIStateController itemState = m_itemState;
		string text;
		if (_1 != 0)
		{
			text = ((_1 > 0) ? "Open" : "Normal");
		}
		else
		{
			text = "CanOpen";
		}
		itemState.SetToUIStateExtra(text);
	}

	private void OnItemBtnClick()
	{
		if (ActionOnRewardIconClick != null)
		{
			ActionOnRewardIconClick(m_sweepTimes);
		}
	}
}
