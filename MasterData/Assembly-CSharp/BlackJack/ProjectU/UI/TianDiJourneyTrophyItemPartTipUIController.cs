using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyTrophyItemPartTipUIController : UIControllerBase
{
	private List<BagItem> m_temBagItems = new List<BagItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./NameBoardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameBoardDummy;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc;

	public void UpdateView(BadgeType _1, int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		m_temBagItems.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(configDataMissionInfo?.DropReward ?? 0, m_temBagItems);
		m_icon.SetActiveSafely(_1: false);
		m_nameBoardDummy.SetActiveSafely(_1: false);
		if (m_temBagItems.Count > 0)
		{
			if (m_temBagItems.get_Item(0).ItemConfig.FunType == ItemFunType.ItemFunType_AddTitle)
			{
				m_nameBoardDummy.SetActiveSafely(_1: true);
				ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(m_temBagItems.get_Item(0).ItemConfig.ID);
				if (configDataNameplateInfo == null)
				{
					Debug.LogError("TianDiJourneyItemMingpai cnf is null " + m_temBagItems.get_Item(0).ItemConfig.ID);
				}
				else
				{
					UIUtility.SetPlayerNameplate(m_nameBoardDummy, m_temBagItems.get_Item(0).ItemConfig.ID);
				}
			}
			else
			{
				m_icon.SetActiveSafely(_1: true);
				m_icon.sprite = AssetUtility.GetSprite(m_temBagItems.get_Item(0).ItemConfig.ItemIcon);
				m_icon.SetNativeSize();
			}
		}
		m_desc.text = ((configDataMissionInfo != null) ? ConfigDataUtils._0024MGb(configDataMissionInfo.DescStrKey) : string.Empty);
	}
}
