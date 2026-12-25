using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEquipmentListItemUIController : UIControllerBase
{
	private CharacterEquipInfo m_characterEquipInfo;

	private CharacterEquipmentItemUIController m_equiptIemCtrl;

	private CharacterMode m_characterMode;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equiptBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_equiptRedPointComponent;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_equiptNameText;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_equiptLevelText;

	[AutoBind("./EquipItem/EquipItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./EquipItem/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityCtrl;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroupObj;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemStarGroup;

	[AutoBind("./EnchGroup/Empty/Button", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_emptyButton;

	[AutoBind("./EnchGroup/EffectImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectImage;

	[AutoBind("./EnchGroup/FxLizi", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxLizi;

	[AutoBind("./EnchGroup/Enchanting", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_enchantingImg;

	[AutoBind("./EnchGroup/SetState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_setState;

	[AutoBind("./EnchGroup/Enchanting", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_enchantingBtn;

	[AutoBind("./EnchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enchantingCtrl;

	[AutoBind("./EnchGroup/Fx", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_fx;

	[AutoBind("./EnchGroup/Fx/R", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_r;

	[AutoBind("./EnchGroup/Fx/SR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sR;

	[AutoBind("./EnchGroup/Fx/SSR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sSR;

	[AutoBind("./EnchGroup/AddImage", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_addImage;

	public CharacterEquipInfo EquipInfo => m_characterEquipInfo;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<CharacterEquipmentListItemUIController> EventEquiptItemClick;

	public event Action<CharacterEquipmentListItemUIController> EventeEchantingCb;

	public void Initialize(CharacterEquipInfo p1, CharacterMode p2 = CharacterMode.MyCharacter)
	{
		if (p1 == null)
		{
			Debug.LogError("in CharacterEquipmentListItemUIController, info is null !");
			return;
		}
		m_characterEquipInfo = p1;
		m_characterMode = p2;
		UpdateInfo();
		UpdateRedCompoment();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_equiptBtn", EquiptBtnCb);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_equiptItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_itemDummy.transform, worldPositionStays: false);
		m_enchantingBtn.onClick.AddListener(OnEnchantingBtnCb);
		m_emptyButton.onClick.AddListener(OnEnchantingBtnCb);
		m_addImage.onClick.AddListener(OnEnchantingBtnCb);
		m_equiptIemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentItemUIController>(gameObject);
		m_equiptIemCtrl.EventOnEquiptIconClick += EquiptItemCb;
	}

	private void UpdateInfo()
	{
		ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = CharacterUtil.GetConfEquipRarityInfo(m_characterEquipInfo);
		string text = "";
		if (m_characterEquipInfo.Section > 1)
		{
			text = UIUtility.ReplaceBreakingSpaceStr("+" + (m_characterEquipInfo.Section - 1));
		}
		m_equiptNameText.text = ConfigDataUtils._0024Shb(confEquipRarityInfo.NameStrKey);
		m_equiptLevelText.text = text;
		int curSectionByRaraty = CharacterUtil.GetCurSectionByRaraty(m_characterEquipInfo);
		m_characterEquipInfo._0024WGb(out var p);
		m_equiptIemCtrl.ShowInfo(confEquipRarityInfo, p, curSectionByRaraty);
		m_equiptIemCtrl.ShowStarGroup(p1: false);
		m_qualityCtrl.SetActiveSafely(p2: false);
		ShowProp();
		InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LiD<InstanceBagItem>(m_characterEquipInfo.ScrollInstanceId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = null;
		if (instanceBagItem != null)
		{
			configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		}
		m_setState.SetToUIStateExtra("None");
		if (configDataEnchantmentScrollInfo != null)
		{
			m_emptyButton.SetActiveSafely(p2: false);
			m_enchantingCtrl.SetToUIStateExtra("EnchOn");
			m_enchantingImg.SetActiveSafely(p2: true);
			m_enchantingImg.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
			m_fxLizi.SetActiveSafely(p2: false);
			m_fx.SetActiveSafely(p2: true);
			UIUtility.SetGameObjectChildrenActive(m_fx, 0);
			string p2 = "R";
			if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_SR)
			{
				p2 = "SR";
			}
			else if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_SSR)
			{
				p2 = "SSR";
				m_fxLizi.SetActiveSafely(p2: true);
				m_sSR.SetActiveSafely(p2: true);
			}
			m_effectImage.SetToUIStateExtra(p2);
			if (m_characterMode == CharacterMode.MyCharacter && m_playerContext.GamePlayer._0024snD(m_characterEquipInfo.CharId) is StaticActor staticActor && instanceBagItem != null)
			{
				staticActor._0024lMd(instanceBagItem.m_itemId, out var p3);
				m_setState.SetToUIStateExtra(p3 ? "Set" : "None");
			}
		}
		else
		{
			if (m_characterMode == CharacterMode.MyCharacter)
			{
				StaticActor p4 = m_playerContext.GamePlayer._0024snD(m_characterEquipInfo.CharId) as StaticActor;
				if (CharacterUtil.HasAvailableEnchantItem(m_characterEquipInfo, m_characterEquipInfo.EquipType) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterGrowSetUp, p2: false) && CharacterUtil.IsCharGameFuncSel(p4, GameFunctionType.GameFunctionType_EquipEnhantment))
				{
					m_enchantingCtrl.SetToUIStateExtra("Add");
				}
				else
				{
					m_enchantingCtrl.SetToUIStateExtra("None");
				}
			}
			else
			{
				m_enchantingCtrl.SetToUIStateExtra("None");
			}
			m_enchantingImg.SetActiveSafely(p2: false);
			m_fx.SetActiveSafely(p2: false);
			m_emptyButton.SetActiveSafely(p2: true);
		}
		m_itemStarGroup.SetActiveSafely(p2: false);
	}

	private void ShowProp()
	{
		ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfo = CharacterUtil.GetConfEquipEnhanceInfo(m_characterEquipInfo);
		if (confEquipEnhanceInfo == null)
		{
			Debug.LogError("in ShowProp, Get Conf error! ");
			return;
		}
		RepeatedField<CommonPropertyInfo> properties = confEquipEnhanceInfo.Properties;
		CharacterUtil.ShowPropertyGroup(m_propertyGroupObj, properties);
	}

	public void UpdateRedCompoment()
	{
		m_equiptRedPointComponent._0024OPb(0, m_characterEquipInfo.CharId);
		m_equiptRedPointComponent._0024nPb();
		UpdateEnchantRedCompoment(m_characterEquipInfo.CharId);
	}

	public void UpdateEnchantRedCompoment(int p1)
	{
		RedPointComponent component = m_enchantingCtrl.GetComponent<RedPointComponent>();
		if (component != null)
		{
			component._0024OPb(0, m_characterEquipInfo.CharId);
			component._0024nPb();
		}
	}

	private void EquiptBtnCb(UIControllerBase p1)
	{
		if (EventEquiptItemClick != null)
		{
			EventEquiptItemClick(this);
		}
	}

	private void EquiptItemCb(CharacterEquipmentItemUIController p1)
	{
		if (EventEquiptItemClick != null)
		{
			EventEquiptItemClick(this);
		}
	}

	private void OnEnchantingBtnCb()
	{
		if (EventeEchantingCb != null)
		{
			EventeEchantingCb(this);
		}
	}
}
