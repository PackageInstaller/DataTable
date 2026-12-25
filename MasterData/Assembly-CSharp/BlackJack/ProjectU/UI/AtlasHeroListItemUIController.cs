using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AtlasHeroListItemUIController : ScrollItemBaseUIController
{
	private ConfigDataCharacterInfo m_heroInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityBgImage;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./HeroMask/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./PropertyFrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_3cSkillImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroName;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_battleAssistIconImage;

	public ConfigDataCharacterInfo HeroInfo => m_heroInfo;

	protected override void OnBindFiledsCompleted()
	{
	}

	public void RefreshView(ConfigDataCharacterInfo p1)
	{
		IGamePlayer gamePlayer = ControllerUtility.PlayerContext.GamePlayer;
		m_heroInfo = p1;
		IStaticActor staticActor = gamePlayer._0024snD(p1.ID);
		m_stateCtrl.SetToUIStateExtra((staticActor != null) ? "Normal" : "Unavailable");
		m_heroImage.sprite = AssetUtility.GetSprite(p1.GetCharacterHeadIconPath());
		m_heroName.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		UIUtility.SetCharacterRareBg(m_qualityBgImage, p1.GetRarity(6), p1.ID);
		if (staticActor != null)
		{
			ActorSignCareerCtrl.SetInfo(staticActor as StaticActor, m_propertyDummy);
		}
		else
		{
			ActorSignCareerCtrl.SetInfo(p1.ID, m_propertyDummy);
		}
		int battleAssistByCharId = CharacterUtil.GetBattleAssistByCharId(p1.ID);
		bool flag = battleAssistByCharId != 0;
		m_battleAssistIconImage.SetActiveSafely(flag);
		if (flag)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(battleAssistByCharId);
			if (!string.IsNullOrEmpty(configDataBattleAssistInfo.Icon))
			{
				m_battleAssistIconImage.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			}
		}
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1.ID);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
		{
			m_3cSkillImage.SetActiveSafely(p2: false);
			return;
		}
		m_3cSkillImage.SetActiveSafely(p2: true);
		AtlasUtils.SetAtlas3cSkillFrame(m_3cSkillImage, p1.ActorSign);
	}

	public void SetSelect(bool p1)
	{
		m_selectImage.SetActiveSafely(p1);
	}
}
