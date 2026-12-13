using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBuildHeroEquipPartUIController : UIControllerBase
{
	private CharacterEquipInfo m_equipInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buttonEx;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityImageUIStateController;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectedImage;

	public void ShowEquipment(CharacterEquipInfo _1, StaticActor _1)
	{
		m_equipInfo = _1;
		if (_1 != null)
		{
			ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = CharacterUtil.GetConfEquipRarityInfo(_1);
			m_iconImage.sprite = ((confEquipRarityInfo != null) ? AssetUtility.GetSprite(confEquipRarityInfo.Icon) : null);
			m_commonUIStateController.SetToUIStateExtra("Equip", true, false);
			SetQuality(Rarity.Rarity_N);
		}
		else
		{
			SetQuality(Rarity.Rarity_N);
			m_commonUIStateController.SetToUIStateExtra("Empty", true, false);
		}
	}

	public void ShowOrnament(CharacterEquipInfo _1, StaticActor _1)
	{
		m_equipInfo = _1;
		if (_1 != null)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.ScrollId);
			if (configDataEnchantmentScrollInfo != null)
			{
				m_iconImage.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
				m_commonUIStateController.SetToUIStateExtra("Equip", true, false);
				SetQuality(configDataEnchantmentScrollInfo.Rarity);
			}
			else
			{
				SetQuality(Rarity.Rarity_N);
				m_commonUIStateController.SetToUIStateExtra("Empty", true, false);
			}
		}
		else
		{
			SetQuality(Rarity.Rarity_N);
			m_commonUIStateController.SetToUIStateExtra("Empty", true, false);
		}
	}

	private void SetQuality(Rarity _1)
	{
		switch (_1)
		{
		case Rarity.Rarity_N:
			m_qualityImageUIStateController.SetToUIStateExtra("N", true, false);
			break;
		case Rarity.Rarity_R:
			m_qualityImageUIStateController.SetToUIStateExtra("R", true, false);
			break;
		case Rarity.Rarity_SR:
			m_qualityImageUIStateController.SetToUIStateExtra("SR", true, false);
			break;
		case Rarity.Rarity_SSR:
			m_qualityImageUIStateController.SetToUIStateExtra("SSR", true, false);
			break;
		default:
			m_qualityImageUIStateController.SetToUIStateExtra("N", true, false);
			break;
		}
	}
}
