using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleHistoryHeroItemUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshView(PassLevelRecordCharInfo p1)
	{
		if (p1 == null)
		{
			m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
			return;
		}
		m_rootStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		if (configDataCharacterInfo != null)
		{
			Rarity rarity = p1.Rarity;
			if (rarity == Rarity.Rarity_None)
			{
				rarity = configDataCharacterInfo.Rarity;
			}
			m_qualityImg.sprite = AssetUtility.GetSprite(UIUtility.GetItemFrame(rarity));
			m_heroImg.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath(p1.SkinId));
			m_levelTxt.text = p1.Level.ToString();
			ActorSignCareerCtrl.SetInfo(p1.CharId, m_propertyDummy);
		}
	}
}
