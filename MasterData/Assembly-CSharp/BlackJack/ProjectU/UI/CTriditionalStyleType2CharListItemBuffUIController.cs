using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2CharListItemBuffUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
	}

	public void Init()
	{
		m_itemCtrl = m_itemDummy.GetComponentInChildren<CommonItemIconUIController>();
		m_itemCtrl.RegisterDefaultItemClick();
	}

	public void UpdateBuf(int _1, string _1)
	{
		m_titleText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SpecialTreasureTip));
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(_1);
		if (configDataCTriditionalStyleBufInfo != null)
		{
			m_descText.SetTextSafely(_1);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCTriditionalStyleBufInfo.ItemId);
			if (configDataItemInfo != null && m_itemCtrl != null)
			{
				m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID);
			}
			m_itemDummy.SetActiveSafely(configDataItemInfo != null);
		}
	}

	public void UpdateBattleAssist(int _1)
	{
		m_titleText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_HeroStrengtheningTip));
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo != null)
		{
			m_descText.SetTextSafely(configDataBattleAssistInfo.AssistDesc);
			m_itemDummy.SetActiveSafely(_1: false);
		}
	}
}
