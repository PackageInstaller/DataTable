using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleAssistConditionBaseItemUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_root;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIStateController;

	[AutoBind("./GrayMat", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_grayMat;

	[AutoBind("./EmptyImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_emptyImage;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_rarityImage;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_headImage;

	[AutoBind("./GenderOrJobBGImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_genderOrJobBGImage;

	[AutoBind("./GenderOrJobBGImage/GenderOrJobIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_genderOrJobIcon;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_propertyImage;

	protected Material GrayMaterial => m_grayMat.material;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Gray(_1: false);
	}

	public void UpdateInfo(ConfigDataBattleAssistActiveCondInfo _1)
	{
		switch (_1.ActiveCondType)
		{
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Career:
		{
			m_mainUIStateController.SetToUIStateExtra("GenderOrJob");
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo(_1.CondParam1);
			m_genderOrJobIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCareerInfo.NormalIconPath);
			m_rarityImage.SetActiveSafely(_1: false);
			break;
		}
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Gender:
		{
			m_mainUIStateController.SetToUIStateExtra("GenderOrJob");
			ConfigDataActorGenderInfo configDataActorGenderInfo = ConfigDataLoader.Instance.GetConfigDataActorGenderInfo(_1.CondParam1);
			m_genderOrJobIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataActorGenderInfo.IconPath);
			m_rarityImage.SetActiveSafely(_1: false);
			break;
		}
		case BattleAssistActiveCondType.BattleAssistActiveCondType_Sign:
		{
			m_mainUIStateController.SetToUIStateExtra("Property");
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo(_1.CondParam1);
			m_propertyImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataActorSignInfo.NormalSignIconPath);
			ColorWeaknessComp component = m_propertyImage.GetComponent<ColorWeaknessComp>();
			if (component != null)
			{
				component.ChangeSprite();
			}
			m_rarityImage.SetActiveSafely(_1: false);
			break;
		}
		case BattleAssistActiveCondType.BattleAssistActiveCondType_SpecifiedCharacter:
		{
			m_mainUIStateController.SetToUIStateExtra("Hero");
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CondParam1);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			if (m_rarityImage != null)
			{
				m_rarityImage.SetActiveSafely(_1: true);
				m_rarityImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCharacterInfo.GetSmallHeadRarityPath());
			}
			if (m_headImage != null)
			{
				m_headImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCharacterShowInfo.CircleHead);
			}
			break;
		}
		case BattleAssistActiveCondType.BattleAssistActiveCondType_EyeCharacter:
			m_mainUIStateController.SetToUIStateExtra("GenderOrJob");
			m_genderOrJobIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>("Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Property_ABS/EyeCharacter.png@EyeCharacter");
			m_rarityImage.SetActiveSafely(_1: false);
			break;
		case BattleAssistActiveCondType.BattleAssistActiveCondType_CombineOr:
			m_mainUIStateController.SetToUIStateExtra("GenderOrJob");
			m_genderOrJobIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(_1.Icon);
			m_rarityImage.SetActiveSafely(_1: false);
			break;
		}
	}

	public void UpdateInfo(int _1)
	{
		m_mainUIStateController.SetToUIStateExtra("Hero");
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
		if (m_rarityImage != null)
		{
			m_rarityImage.SetActiveSafely(_1: true);
			m_rarityImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCharacterInfo.GetSmallHeadRarityPath());
		}
		if (m_headImage != null)
		{
			m_headImage.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(configDataCharacterShowInfo.CircleHead);
		}
	}

	public virtual void Gray(bool _1)
	{
		m_emptyImage.material = (_1 ? GrayMaterial : null);
		m_headImage.material = (_1 ? GrayMaterial : null);
		m_rarityImage.material = (_1 ? GrayMaterial : null);
		m_genderOrJobBGImage.material = (_1 ? GrayMaterial : null);
		m_genderOrJobIcon.material = (_1 ? GrayMaterial : null);
		m_propertyImage.material = (_1 ? GrayMaterial : null);
	}

	public void Hide()
	{
		m_root.SetActive(value: false);
	}
}
