using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleXiYouRelicBagItemUI : UIControllerBase
{
	public XiyouRelicInfo m_relicInfo;

	public Image m_icon;

	public ButtonEx m_btn;

	public Text m_relicNumText;

	public event Action<XiyouRelicInfo> m_eventOnRelicItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.OnClick.AddListener(() =>
		{
			if (m_eventOnRelicItemClick != null)
			{
				m_eventOnRelicItemClick(m_relicInfo);
			}
		});
	}

	public void RefreshUI(XiyouRelicInfo _1)
	{
		m_relicInfo = _1;
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = m_relicInfo._0024onb();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
		m_icon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_relicNumText.text = XiYouRogueUIUtil.GetPlayerRelicCount(m_relicInfo.m_id).ToString();
	}
}
