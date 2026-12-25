using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonDataEliteItemUIController : UIControllerBase
{
	private List<BagItem> m_rewardItems = new List<BagItem>();

	private int m_bloodTitleId;

	private bool m_canGet;

	private bool m_isUnlock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_decorateBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_decorateState;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_decorateImg;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_decorateValue;

	public Action<int> ActionOnUnlockReq { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_decorateBtn.AddClickListener(OnDecorateBtnClick);
	}

	public void FillInfo(ConfigDataPeakArenaBloodTitleInfo p1, int p2, bool p3)
	{
		m_bloodTitleId = p1.ID;
		m_isUnlock = p3;
		m_decorateValue.SetTextSafely(p1.NeedElitePoints);
		m_canGet = p2 >= p1.NeedElitePoints;
		CommonUIStateController decorateState = m_decorateState;
		string p4;
		if (p3)
		{
			p4 = "Got";
		}
		else
		{
			p4 = (m_canGet ? "CanGot" : "Normal");
		}
		decorateState.SetToUIStateExtra(p4);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ItemId);
		if (configDataItemInfo != null)
		{
			m_decorateImg.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			m_rewardItems.Clear();
			m_rewardItems.Add(new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, 1));
		}
	}

	private void OnDecorateBtnClick()
	{
		if (m_isUnlock || !m_canGet)
		{
			PreviewRewardUITask.StartUITask(null, m_rewardItems);
		}
		else
		{
			ActionOnUnlockReq(m_bloodTitleId);
		}
	}
}
