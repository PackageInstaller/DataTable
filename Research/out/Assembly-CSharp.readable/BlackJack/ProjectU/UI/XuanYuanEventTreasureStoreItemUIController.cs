using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Base.ClimbTower;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventTreasureStoreItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemName;

	[AutoBind("./ValueIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moneyIcon;

	[AutoBind("./ItemValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moneyTxt;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	public int m_treasureId { get; private set; }

	public int m_towerId { get; private set; }

	public int m_eventId { get; private set; }

	public void UpdateItem(int p1, int p2, int p3)
	{
		m_treasureId = p3;
		m_towerId = p1;
		m_eventId = p2;
		ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(m_treasureId);
		ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ((configDataClimbTowerTreasureCardItemInfo != null) ? ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(configDataClimbTowerTreasureCardItemInfo.TreasureCardId) : null);
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(p1) : null);
		if (configDataClimbTowerTreasureCardItemInfo != null && configDataClimbTowerTreasureCardInfo != null && climbTowerGame != null)
		{
			m_itemName.text = ConfigDataUtils._0024Shb(configDataClimbTowerTreasureCardInfo.NameStrKey);
			m_itemIcon.sprite = AssetUtility.GetSprite(configDataClimbTowerTreasureCardInfo.Icon);
			m_moneyTxt.text = ClimbTowerDifficultyHelper._0024Rhb(climbTowerGame.GetDifficulty(), p2, configDataClimbTowerTreasureCardItemInfo.NormalPrice).ToString();
			UIUtility.SetItemIcon(m_moneyIcon, (int)configDataClimbTowerTreasureCardItemInfo.CurrencyType, ItemType.ItemType_Currency);
			if (configDataClimbTowerTreasureCardInfo.Rarity > 0 && configDataClimbTowerTreasureCardInfo.Rarity <= ConstDefine.StoreItemRarityBg.Length - 1)
			{
				m_qualityImage.SetActiveSafely(p2: true);
				m_qualityImage.SetSpriteSafely(AssetUtility.GetSprite(ConstDefine.StoreItemRarityBg[configDataClimbTowerTreasureCardInfo.Rarity]));
			}
			if (XuanYuanSwordTowerEvents.IsTreasureSeldout(p1, p2, configDataClimbTowerTreasureCardItemInfo.ID))
			{
				m_stateCtrl.SetToUIStateExtra("Seldout");
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra("Normal");
			}
		}
	}
}
