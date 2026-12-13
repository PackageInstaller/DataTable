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

public sealed class CharacterEquipmentForgeItemUIController : UIControllerBase
{
	public CharacterEquipInfo m_characterEquipInfo;

	public CharacterEquipmentItemUIController m_equiptIemCtrl;

	public GameObjectPool<EquipmentPropItemUIController> m_propItemPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equiptBtn;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_equiptNameText;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_equiptLevelText;

	[AutoBind("./EquipItem/Image/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgType;

	[AutoBind("./EquipItem/EquipItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./EquipItem/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityCtrl;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemStarGroup;

	[AutoBind("./PropertyGroup/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyObj;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroupObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_equiptRedPointComponent;

	[AutoBind("./EnchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enchantingUIState;

	[AutoBind("./EnchGroup/Enchanting", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_enchantingImg;

	[AutoBind("./EnchGroup/Enchanting", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enchantingBtn;

	[AutoBind("./EnchGroup/EffectImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectImage;

	[AutoBind("./EnchGroup/FxLizi", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxLizi;

	[AutoBind("./EnchGroup/Fx", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_fx;

	[AutoBind("./EnchGroup/Fx/R", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_r;

	[AutoBind("./EnchGroup/Fx/SR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sR;

	[AutoBind("./EnchGroup/Fx/SSR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sSR;

	public CharacterEquipInfo EquipInfo => m_characterEquipInfo;

	public event Action<CharacterEquipmentForgeItemUIController> EventEquiptItemClick;

	public event Action<CharacterEquipmentForgeItemUIController> EventeEchantingCb;

	public void Initialize(CharacterEquipInfo _1, int _1)
	{
		if (_1 == null)
		{
			Debug.LogError("in CharacterEquipmentForgeItemUIController, info is null !");
			return;
		}
		m_characterEquipInfo = _1;
		UpdateInfo(_1);
	}

	public void ShowFrame(bool _1)
	{
		if (m_equiptIemCtrl != null)
		{
			m_equiptIemCtrl.ShowFrame(_1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_equiptBtn.onClick.AddListener(EquiptBtnCb);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_equiptItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_itemDummy.transform, worldPositionStays: false);
		m_equiptIemCtrl = gameObject.GetComponent<CharacterEquipmentItemUIController>();
		if (m_equiptIemCtrl == null)
		{
			m_equiptIemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentItemUIController>(gameObject);
		}
		m_equiptIemCtrl.EventOnEquiptIconClick += EquiptItemCb;
		m_enchantingBtn.onClick.AddListener(OnEnchantingBtnCb);
		m_propItemPool = new GameObjectPool<EquipmentPropItemUIController>();
		m_propItemPool.Setup(m_propertyObj, m_propertyGroupObj.gameObject);
		m_itemStarGroup.SetActiveSafely(_1: false);
	}

	public void UpdateRedCompoment()
	{
		m_equiptRedPointComponent._0024hpb(0, m_characterEquipInfo.CharId);
		m_equiptRedPointComponent._0024Fpb();
		string msTreeNodeName = m_equiptRedPointComponent.msTreeNodeName;
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int  = 0;
		bool flag = obj.GamePlayer._0024WMD(m_characterEquipInfo.CharId, m_characterEquipInfo.EquipType, out );
		UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EquipEnhance, _1: false);
		StaticActor staticActor = obj.GamePlayer._0024qmD(m_characterEquipInfo.CharId) as StaticActor;
		staticActor?._0024bFC();
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterGrowSetUp, _1: false))
		{
			if (CharacterUtil.IsCharGameFuncSel(staticActor, GameFunctionType.GameFunctionType_EquipEnhance))
			{
				Singleton<RedPointSystem>.Instance._0024ppb(msTreeNodeName, flag ? 1 : 0);
			}
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024ppb(msTreeNodeName, (flag && CharacterUtil.CanShowCharacterRedPoint(staticActor)) ? 1 : 0);
		}
		m_equiptRedPointComponent._0024Fpb();
	}

	private void UpdateInfo(int _1)
	{
		ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = CharacterUtil.GetConfEquipRarityInfo(m_characterEquipInfo);
		string text = "";
		if (m_characterEquipInfo.Section > 1)
		{
			text = UIUtility.ReplaceBreakingSpaceStr("+" + (m_characterEquipInfo.Section - 1));
		}
		m_equiptNameText.text = ConfigDataUtils._0024MGb(confEquipRarityInfo.NameStrKey);
		m_equiptLevelText.text = text;
		int curSectionByRaraty = CharacterUtil.GetCurSectionByRaraty(m_characterEquipInfo);
		m_characterEquipInfo._0024Qgb(out var _2);
		m_equiptIemCtrl.ShowInfo(confEquipRarityInfo, _2, curSectionByRaraty);
		m_qualityCtrl.SetActiveSafely(_1: false);
		m_equiptIemCtrl.ShowStarGroup(_1: false);
		ShowProp();
		UpdateRedCompoment();
		m_enchantingUIState.gameObject.SetActiveSafely(_1: false);
		InstanceBagItem instanceBagItem = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024JhD<InstanceBagItem>(EquipInfo.ScrollInstanceId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = null;
		if (instanceBagItem != null)
		{
			configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		}
		if (configDataEnchantmentScrollInfo != null)
		{
			m_enchantingUIState.SetToUIStateExtra("EnchOn");
			m_enchantingImg.SetActiveSafely(_1: true);
			m_enchantingImg.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
			m_fx.SetActiveSafely(_1: true);
			m_fxLizi.SetActiveSafely(_1: false);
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
		}
		else
		{
			m_enchantingUIState.SetToUIStateExtra("None");
			m_enchantingImg.SetActiveSafely(_1: false);
			m_fx.SetActiveSafely(_1: false);
		}
	}

	private void ShowProp()
	{
		m_propItemPool.Deactive();
		ConfigDataCharacterEquipEnhanceInfo confEquipEnhanceInfo = CharacterUtil.GetConfEquipEnhanceInfo(m_characterEquipInfo);
		if (confEquipEnhanceInfo == null)
		{
			Debug.LogError("in ShowProp, Get Conf error! ");
			return;
		}
		RepeatedField<CommonPropertyInfo> properties = confEquipEnhanceInfo.Properties;
		for (int i = 0; i < properties.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = properties.get_Item(i);
			EquipmentPropItemUIController equipmentPropItemUIController = m_propItemPool.Allocate(out var _);
			if (equipmentPropItemUIController != null)
			{
				equipmentPropItemUIController.ShowProp(commonPropertyInfo.Id, commonPropertyInfo.Value);
			}
		}
		m_propertyObj.gameObject.SetActiveSafely(_1: false);
	}

	private void ShowStarGroup(int _1, int _1 = 6)
	{
		m_itemStarGroup.SetActiveSafely(_1: true);
		int childCount = m_itemStarGroup.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			CommonUIStateController componentInChildren = m_itemStarGroup.transform.GetChild(i).gameObject.GetComponentInChildren<CommonUIStateController>();
			if (componentInChildren != null)
			{
				if (i < _1)
				{
					componentInChildren.SetToUIStateExtra("Light");
				}
				else if (i < _1)
				{
					componentInChildren.SetToUIStateExtra("Empty");
				}
				else
				{
					componentInChildren.SetToUIStateExtra("Grey");
				}
			}
		}
	}

	private void EquiptBtnCb()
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
