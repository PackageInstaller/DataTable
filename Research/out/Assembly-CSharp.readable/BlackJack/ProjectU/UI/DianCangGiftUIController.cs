using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DianCangGiftUIController : UIControllerBase
{
	private int m_cardPoolId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImage;

	[AutoBind("./ImageIcon/TextNum", AutoBindAttribute.InitState.Inactive, false)]
	public Text m_itemCountText;

	[AutoBind("./TextTimes", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void UpdateItem(int p1)
	{
		m_cardPoolId = p1;
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024cyD(p1);
		if (cardPoolInfo.Config.TeXuanFengLiTriggerTimes == 0 || cardPoolInfo.Config.TeXuanFengLiId == 0)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		m_stateCtrl.SetToUIStateExtra("Normal");
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(cardPoolInfo.Config.TeXuanFengLiId, list);
		ConfigDataTeXuanFengLiGroupInfo configDataTeXuanFengLiGroupInfo = ConfigDataLoader.Instance.GetConfigDataTeXuanFengLiGroupInfo(cardPoolInfo.Config.TeXuanFengLiGroupId);
		if (list.Count <= 0 || configDataTeXuanFengLiGroupInfo == null)
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(list.get_Item(0).ItemId);
		m_itemImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		int num = 0;
		foreach (int cardPoolId in configDataTeXuanFengLiGroupInfo.CardPoolIds)
		{
			CardPoolInfo cardPoolInfo2 = GameStaticVar.gamePlayer._0024cyD(cardPoolId);
			num += cardPoolInfo2._0024Ulb();
		}
		m_leftTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SummonGiftDrawTimes), cardPoolInfo.Config.TeXuanFengLiTriggerTimes - num % cardPoolInfo.Config.TeXuanFengLiTriggerTimes));
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		CardPoolInfo cardPoolInfo = GameStaticVar.gamePlayer._0024cyD(m_cardPoolId);
		if (cardPoolInfo != null)
		{
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(cardPoolInfo.Config.TeXuanFengLiId, list);
			if (list.Count > 0)
			{
				CommonUITask.Instance.ShowItemDescView(list.get_Item(0).ItemType, list.get_Item(0).ItemId, gameObject);
			}
		}
	}
}
