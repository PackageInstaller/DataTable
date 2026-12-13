using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ChasmBossRewardItemUIController : ChasmIntelligenceItemUIController
{
	public void UpdateBossRewardNode(ConfigDataChasmNodeInfo _1, Action<ConfigDataChasmNodeInfo> _1, bool _1, bool _1)
	{
		m_eventOnConfirmBtnClick = _1;
		m_nodeConfig = _1;
		ChasmUIUtil.GetNodeInfo(_1?.ID ?? 0);
		ChasmUIUtil.GetChasm();
		m_stateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Locked");
		m_confirmBtnStateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Collect");
		m_descTxt.text = $"<color=#FFFFFF00>jayw</color>{ConfigDataUtils._0024kGb(_1.DescStrKey)}";
		m_titleTxt.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		m_titleTxt.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		if (null != m_lockTitleTxt)
		{
			m_lockTitleTxt.text = m_titleTxt.text;
		}
		m_lockTxt.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ChasmBossRewardHint);
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.DropId, out var _2);
		if (_2 != null && _2.Count > 0)
		{
			m_confirmBtnStateCtrl.SetActiveSafely(_1: true);
			m_icon.sprite = AssetUtility.GetSprite(_2.get_Item(0).ItemConfig.ItemIcon);
			m_numTxt.text = _2.get_Item(0).m_count.ToString();
		}
		else
		{
			m_confirmBtnStateCtrl.SetActiveSafely(_1: false);
		}
	}
}
