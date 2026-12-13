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

	public void FillInfo(ConfigDataPeakArenaBloodTitleInfo _1, int _1, bool _1)
	{
		m_bloodTitleId = _1.ID;
		m_isUnlock = _1;
		m_decorateValue.SetTextSafely(_1.NeedElitePoints);
		m_canGet = _1 >= _1.NeedElitePoints;
		CommonUIStateController decorateState = m_decorateState;
		string text;
		if (_1)
		{
			text = "Got";
		}
		else
		{
			text = (m_canGet ? "CanGot" : "Normal");
		}
		decorateState.SetToUIStateExtra(text);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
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
