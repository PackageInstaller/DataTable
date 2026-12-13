using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyItemGrowUp : TianDiJourneyUIDetailItemBase
{
	private TianDiJourneyMilestoneItem_Collect m_collectData;

	private int m_itemId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./TextGroup/TextTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Tag/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countTxt;

	[AutoBind("./Item/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./FrameItem/FrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameDummy;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./LittleItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_littleItemGroup;

	[AutoBind("./LittleItem/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_littleItemImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.OnClick.AddListener(OnBtnClick);
	}

	public override void UpdateView(TianDiJourneyMilestoneItem _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = _1 as TianDiJourneyMilestoneItem_Collect;
		if (m_collectData != tianDiJourneyMilestoneItem_Collect)
		{
			m_itemId = 0;
		}
		m_collectData = tianDiJourneyMilestoneItem_Collect;
		if (tianDiJourneyMilestoneItem_Collect == null)
		{
			Debug.LogError("TianDiJourneyItemGrowUp collectData is null");
			return;
		}
		UpdateTimeText(_1, m_timeTxt);
		m_countTxt.text = tianDiJourneyMilestoneItem_Collect.CollectCount.ToString() ?? "";
		m_stateCtrl.SetToUIStateExtra((tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_HeadFrame) ? "Headframe" : "Other");
		m_starGroup.SetActiveSafely(tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_Star6);
		m_littleItemGroup.SetActiveSafely(tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin || tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_DivineWeaponEnhance);
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)tianDiJourneyMilestoneItem_Collect.MilestoneItemType);
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(tianDiJourneyMilestoneItem_Collect.KeyId);
		if (configDataTianDiJourneyMilestoneTypeInfo == null)
		{
			Debug.LogError("TianDiJourneyItemGrowUp cnf is null " + tianDiJourneyMilestoneItem_Collect.MilestoneItemType);
			return;
		}
		if (tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_FirstGain || tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_Star6)
		{
			if (staticActor == null)
			{
				Debug.LogError("TianDiJourneyItemGrowUp staticActor is null " + tianDiJourneyMilestoneItem_Collect.KeyId);
				return;
			}
			m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(tianDiJourneyMilestoneItem_Collect.KeyId));
			m_nameTxt.text = string.Format(ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), ConfigDataUtils._0024MGb(staticActor._0024Old().NameStrKey));
		}
		if (tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Pet)
		{
			ConfigDataPetInfo configDataPetInfo = ConfigDataLoader.Instance.GetConfigDataPetInfo(tianDiJourneyMilestoneItem_Collect.KeyId);
			if (configDataPetInfo == null)
			{
				Debug.LogError("TianDiJourneyItemGrowUp petCnf is null " + tianDiJourneyMilestoneItem_Collect.KeyId);
				return;
			}
			m_iconImage.sprite = AssetUtility.GetSprite(configDataPetInfo.Icon);
			m_nameTxt.text = string.Format(ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), ConfigDataUtils._0024MGb(configDataPetInfo.NameStrKey));
		}
		if (tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Jewelry)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(tianDiJourneyMilestoneItem_Collect.KeyId);
			if (configDataEnchantmentScrollInfo == null)
			{
				Debug.LogError("TianDiJourneyItemGrowUp jewelry is null " + tianDiJourneyMilestoneItem_Collect.KeyId);
				return;
			}
			m_iconImage.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
			m_nameTxt.text = string.Format(ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), ConfigDataUtils._0024MGb(configDataEnchantmentScrollInfo.NameStrKey));
		}
		if (tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin)
		{
			ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(tianDiJourneyMilestoneItem_Collect.KeyId);
			if (configDataCharacterSkinInfo == null)
			{
				Debug.LogError("TianDiJourneyItemGrowUp skin is null " + tianDiJourneyMilestoneItem_Collect.KeyId);
				return;
			}
			m_iconImage.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(configDataCharacterSkinInfo.OwnCharShowInfo.OwnerCharId, tianDiJourneyMilestoneItem_Collect.KeyId));
			m_nameTxt.text = string.Format(ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), ConfigDataUtils._0024MGb(configDataCharacterSkinInfo.NameStrKey));
			m_littleItemImage.sprite = AssetUtility.GetSprite(LittlePngPath());
		}
		if (tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_DivineWeaponEnhance)
		{
			if (staticActor == null || staticActor._0024uld() == null)
			{
				Debug.LogError("TianDiJourneyItemGrowUp staticActor or staticActor.GetDivineWeaponConf() is null " + tianDiJourneyMilestoneItem_Collect.KeyId);
				return;
			}
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = ConfigDataLoader.Instance.GetConfigDataWeaponGradeInfo(staticActor._0024uld().ID);
			if (configDataWeaponGradeInfo == null)
			{
				Debug.LogError("TianDiJourneyItemGrowUp weapon is null " + staticActor._0024uld().ID);
				return;
			}
			m_iconImage.sprite = AssetUtility.GetSprite(configDataWeaponGradeInfo.Icon);
			m_nameTxt.text = string.Format(ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), ConfigDataUtils._0024MGb(configDataWeaponGradeInfo.NameStrKey));
			m_littleItemImage.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(tianDiJourneyMilestoneItem_Collect.KeyId));
		}
		if (tianDiJourneyMilestoneItem_Collect.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_HeadFrame)
		{
			ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(tianDiJourneyMilestoneItem_Collect.KeyId);
			if (configDataHeadFrameInfo == null)
			{
				Debug.LogError("TianDiJourneyItemGrowUp headframe is null " + tianDiJourneyMilestoneItem_Collect.KeyId);
				return;
			}
			UIUtility.SetPlayerHeadFrame(m_frameDummy, configDataHeadFrameInfo.ID, "Normal", _1: true);
			m_nameTxt.text = string.Format(ConfigDataUtils._0024MGb(configDataTianDiJourneyMilestoneTypeInfo.ShowTextStrKey), ConfigDataUtils._0024MGb(configDataHeadFrameInfo.NameStrKey));
		}
	}

	private string LittlePngPath()
	{
		return "Assets/GameProject/RuntimeAssets/UI/UIImage/BadgeImage_ABS/Licheng_18.png@Licheng_18";
	}

	private void OnBtnClick()
	{
		if (m_collectData == null)
		{
			return;
		}
		ItemType itemType = ItemType.ItemType_Item;
		switch (m_collectData.MilestoneItemType)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Jewelry:
			itemType = ItemType.ItemType_EnchantmentScroll;
			m_itemId = m_collectData.KeyId;
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin:
			itemType = ItemType.ItemType_CharacterSkin;
			if (m_itemId == 0)
			{
				m_itemId = ConfigDataLoader.Instance.GetAllConfigDataItemInfo().Values.FirstOrDefault((ConfigDataItemInfo configDataItemInfo) => configDataItemInfo.FunType == ItemFunType.ItemFunType_AddCharacterSkin && configDataItemInfo.FunParams.Count > 0 && configDataItemInfo.FunParams.get_Item(0) == m_collectData.KeyId)?.ID ?? (-1);
			}
			break;
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_HeadFrame:
			itemType = ItemType.ItemType_Item;
			if (m_itemId == 0)
			{
				m_itemId = ConfigDataLoader.Instance.GetAllConfigDataItemInfo().Values.FirstOrDefault((ConfigDataItemInfo configDataItemInfo) => configDataItemInfo.FunType == ItemFunType.ItemFunType_AddFrame && configDataItemInfo.FunParams.Count > 0 && configDataItemInfo.FunParams.get_Item(0) == m_collectData.KeyId)?.ID ?? (-1);
			}
			break;
		}
		if (m_itemId > 0)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(itemType, m_itemId, gameObject);
		}
	}
}
