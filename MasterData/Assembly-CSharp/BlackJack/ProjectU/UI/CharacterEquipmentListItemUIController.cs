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

	public void Initialize(CharacterEquipInfo _1, CharacterMode _1 = CharacterMode.MyCharacter)
	{
		if (_1 == null)
		{
			Debug.LogError("in CharacterEquipmentListItemUIController, info is null !");
			return;
		}
		m_characterEquipInfo = _1;
		m_characterMode = _1;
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
		m_equiptNameText.text = ConfigDataUtils._0024kGb(confEquipRarityInfo.NameStrKey);
		m_equiptLevelText.text = text;
		int curSectionByRaraty = CharacterUtil.GetCurSectionByRaraty(m_characterEquipInfo);
		m_characterEquipInfo._0024ogb(out var );
		m_equiptIemCtrl.ShowInfo(confEquipRarityInfo, , curSectionByRaraty);
		m_equiptIemCtrl.ShowStarGroup(_1: false);
		m_qualityCtrl.SetActiveSafely(_1: false);
		ShowProp();
		InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lcD<InstanceBagItem>(m_characterEquipInfo.ScrollInstanceId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = null;
		if (instanceBagItem != null)
		{
			configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		}
		m_setState.SetToUIStateExtra("None");
		if (configDataEnchantmentScrollInfo != null)
		{
			m_emptyButton.SetActiveSafely(_1: false);
			m_enchantingCtrl.SetToUIStateExtra("EnchOn");
			m_enchantingImg.SetActiveSafely(_1: true);
			m_enchantingImg.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
			m_fxLizi.SetActiveSafely(_1: false);
			m_fx.SetActiveSafely(_1: true);
			UIUtility.SetGameObjectChildrenActive(m_fx, 0);
			string text2 = "R";
			if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_SR)
			{
				text2 = "SR";
			}
			else if (configDataEnchantmentScrollInfo.Rarity == Rarity.Rarity_SSR)
			{
				text2 = "SSR";
				m_fxLizi.SetActiveSafely(_1: true);
				m_sSR.SetActiveSafely(_1: true);
			}
			m_effectImage.SetToUIStateExtra(text2);
			if (m_characterMode == CharacterMode.MyCharacter && m_playerContext.GamePlayer._0024ahD(m_characterEquipInfo.CharId) is StaticActor staticActor && instanceBagItem != null)
			{
				staticActor._0024Ghd(instanceBagItem.m_itemId, out var _2);
				m_setState.SetToUIStateExtra(_2 ? "Set" : "None");
			}
		}
		else
		{
			if (m_characterMode == CharacterMode.MyCharacter)
			{
				StaticActor staticActor2 = m_playerContext.GamePlayer._0024ahD(m_characterEquipInfo.CharId) as StaticActor;
				if (CharacterUtil.HasAvailableEnchantItem(m_characterEquipInfo, m_characterEquipInfo.EquipType) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterGrowSetUp, _1: false) && CharacterUtil.IsCharGameFuncSel(staticActor2, GameFunctionType.GameFunctionType_EquipEnhantment))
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
			m_enchantingImg.SetActiveSafely(_1: false);
			m_fx.SetActiveSafely(_1: false);
			m_emptyButton.SetActiveSafely(_1: true);
		}
		m_itemStarGroup.SetActiveSafely(_1: false);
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
		m_equiptRedPointComponent._0024Dpb(0, m_characterEquipInfo.CharId);
		m_equiptRedPointComponent._0024cpb();
		UpdateEnchantRedCompoment(m_characterEquipInfo.CharId);
	}

	public void UpdateEnchantRedCompoment(int _1)
	{
		RedPointComponent component = m_enchantingCtrl.GetComponent<RedPointComponent>();
		if (component != null)
		{
			component._0024Dpb(0, m_characterEquipInfo.CharId);
			component._0024cpb();
		}
	}

	private void EquiptBtnCb(UIControllerBase _1)
	{
		if (EventEquiptItemClick != null)
		{
			EventEquiptItemClick(this);
		}
	}

	private void EquiptItemCb(CharacterEquipmentItemUIController _1)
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
