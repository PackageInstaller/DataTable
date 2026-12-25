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

	public void FillItemInfo(BagItem p1, int p2, int p3)
	{
		m_sweepTimes = p2;
		UIUtility.SetItemIcon(m_itemIcon, p1.m_itemId);
		UIUtility.SetItemRarityIcon(m_itemRarityImg, p1.m_itemId);
		m_itemCount.SetTextSafely(p1.m_count);
		m_sweepTimesText.SetTextSafely(p2.ToString());
		m_sweepTimesLightText.SetTextSafely(p2.ToString());
		CommonUIStateController itemState = m_itemState;
		string p4;
		if (p3 != 0)
		{
			p4 = ((p3 > 0) ? "Open" : "Normal");
		}
		else
		{
			p4 = "CanOpen";
		}
		itemState.SetToUIStateExtra(p4);
	}

	private void OnItemBtnClick()
	{
		if (ActionOnRewardIconClick != null)
		{
			ActionOnRewardIconClick(m_sweepTimes);
		}
	}
}
