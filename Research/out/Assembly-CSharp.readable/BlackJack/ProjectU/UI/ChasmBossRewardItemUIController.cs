using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ChasmBossRewardItemUIController : ChasmIntelligenceItemUIController
{
	public void UpdateBossRewardNode(ConfigDataChasmNodeInfo p1, Action<ConfigDataChasmNodeInfo> p2, bool p3, bool p4)
	{
		m_eventOnConfirmBtnClick = p2;
		m_nodeConfig = p1;
		ChasmUIUtil.GetNodeInfo(p1?.ID ?? 0);
		ChasmUIUtil.GetChasm();
		m_stateCtrl.SetToUIStateExtra(p3 ? "Normal" : "Locked");
		m_confirmBtnStateCtrl.SetToUIStateExtra(p4 ? "Normal" : "Collect");
		m_descTxt.text = $"<color=#FFFFFF00>jayw</color>{ConfigDataUtils._0024Shb(p1.DescStrKey)}";
		m_titleTxt.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		m_titleTxt.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		if (null != m_lockTitleTxt)
		{
			m_lockTitleTxt.text = m_titleTxt.text;
		}
		m_lockTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmBossRewardHint);
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.DropId, out var p5);
		if (p5 != null && p5.Count > 0)
		{
			m_confirmBtnStateCtrl.SetActiveSafely(p2: true);
			m_icon.sprite = AssetUtility.GetSprite(p5.get_Item(0).ItemConfig.ItemIcon);
			m_numTxt.text = p5.get_Item(0).m_count.ToString();
		}
		else
		{
			m_confirmBtnStateCtrl.SetActiveSafely(p2: false);
		}
	}
}
