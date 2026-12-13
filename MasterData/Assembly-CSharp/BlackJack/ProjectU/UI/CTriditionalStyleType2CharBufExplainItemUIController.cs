using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2CharBufExplainItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Description", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockText;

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

	public void UpdateItem(int _1, int _1)
	{
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(_1);
		if (configDataCTriditionalStyleBufInfo != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCTriditionalStyleBufInfo.ItemId);
			if (configDataItemInfo != null && m_itemCtrl != null)
			{
				m_nameText.SetTextSafely(configDataItemInfo.ItemName);
				m_itemCtrl.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID);
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null)
			{
				m_unlockText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CTriditionalStyleCharBufUnlockTip), configDataCharacterInfo.Name));
			}
			else
			{
				m_unlockText.SetTextSafely(string.Empty);
			}
		}
	}
}
