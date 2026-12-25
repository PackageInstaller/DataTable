using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaKORewardItem : UIControllerBase
{
	public ConfigDataPeakArenaPlayOffRankingRewardInfo m_cfg;

	public UIItemList<PeakArenaKORewardBonusItem> m_BonusItemLst = new UIItemList<PeakArenaKORewardBonusItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClick;

	[AutoBind("./DetailState/GetTipsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGetClick;

	[AutoBind("./DetailState/GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getImgState;

	[AutoBind("./DetailState/IconGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goIconRoot;

	[AutoBind("./DetailState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemBonusState;

	[AutoBind("./DetailState/ItemScrollView/Viewport/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemBonusRoot;

	[AutoBind("./DetailState/ItemScrollView/Viewport/ItemGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemBonusProtype;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_BonusItemLst.Create(m_itemBonusRoot, m_itemBonusRoot.transform, m_itemBonusProtype, 5);
	}

	public void ClearItem()
	{
		m_BonusItemLst.ClearItem();
	}

	public void CreateItem()
	{
		ClearItem();
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(m_cfg.PeakArenaRankingRewardMailTemplateId);
		if (configDataMailInfo != null)
		{
			for (int i = 0; i < configDataMailInfo.Attachments.Count; i++)
			{
				PeakArenaKORewardBonusItem peakArenaKORewardBonusItem = m_BonusItemLst.CreateItem();
				peakArenaKORewardBonusItem.Create(configDataMailInfo.Attachments.get_Item(i));
				peakArenaKORewardBonusItem.Show(p1: false);
			}
		}
	}

	public void Create(ConfigDataPeakArenaPlayOffRankingRewardInfo p1)
	{
		this.SetActiveSafely(p2: true);
		m_cfg = p1;
	}

	public void SetNormal(bool p1)
	{
		if (p1)
		{
			m_panelState.SetToUIStateExtra("HighLight", p2: true);
		}
		else
		{
			m_panelState.SetToUIStateExtra("Normal", p2: true);
		}
		m_itemBonusState.SetToUIStateExtra("Normal");
		m_goIconRoot.SetActiveSafely(p2: false);
	}
}
