using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RecCombineItemUIController : UIControllerBase
{
	[AutoBind("./EmptyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_emptyImg;

	[AutoBind("./PatternImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rareImg;

	[AutoBind("./PatternImage/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImg;

	[AutoBind("./BattleImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_battleAssistImg;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./HaveImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_haveImg;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroName;

	public void UpdateItem(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		bool flag = configDataCharacterInfo != null;
		m_emptyImg.SetActiveSafely(!flag);
		m_rareImg.SetActiveSafely(flag);
		m_battleAssistImg.SetActiveSafely(flag);
		m_propertyDummy.SetActiveSafely(flag);
		m_haveImg.SetActiveSafely(flag);
		m_heroName.SetActiveSafely(flag);
		if (!flag)
		{
			return;
		}
		m_heroName.SetTextSafely(ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey));
		UIUtility.SetCircleRarityImgByCharId(_1, configDataCharacterInfo.Rarity, m_rareImg);
		UIUtility.SetHeadIcon(m_headImg, _1);
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		m_haveImg.SetActiveSafely(staticActor != null);
		int battleAssistByCharId = CharacterUtil.GetBattleAssistByCharId(_1);
		bool flag2 = battleAssistByCharId != 0;
		m_battleAssistImg.SetActiveSafely(flag2);
		if (flag2)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(battleAssistByCharId);
			if (!string.IsNullOrEmpty(configDataBattleAssistInfo.Icon))
			{
				m_battleAssistImg.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			}
		}
	}
}
