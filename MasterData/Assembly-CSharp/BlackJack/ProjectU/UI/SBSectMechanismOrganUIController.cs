using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganUIController : UIControllerBase
{
	private class RequestItemUICtrl : UIControllerBase
	{
		private ItemInfo m_itemInfo;

		[AutoBind("./Image2", AutoBindAttribute.InitState.NotInit, false)]
		public Image m_image;

		[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_valueText;

		[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
		public ButtonEx m_button;

		public event Action<int, GameObject> EventOnButtonClick;

		protected override void OnBindFiledsCompleted()
		{
			base.OnBindFiledsCompleted();
			SetButtonClickListener("m_button", OnButtonClick);
			EventOnButtonClick = null;
		}

		public void UpdateItem(ItemInfo _1)
		{
			m_itemInfo = _1;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
			m_image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			long num = ((_1.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024ajD((CurrencyType)_1.ItemId) : GameStaticVar.gamePlayer._0024Qtd(_1.ItemId, _1.ItemType));
			string format = ((num >= _1.Count) ? "<size=48>{0}</size>/{1}" : "<color=#FD4C4CFF><size=48>{0}</size></color>/{1}");
			m_valueText.text = string.Format(format, num, _1.Count);
		}

		private void OnButtonClick(UIControllerBase _1)
		{
			if (EventOnButtonClick != null)
			{
				EventOnButtonClick(m_itemInfo.ItemId, gameObject);
			}
		}
	}

	private class PropertyItemUICtrl : UIControllerBase
	{
		[AutoBind("./ValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_valueText;

		[AutoBind("./ValueGroup/AddText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_addValueText;

		[AutoBind("./ValueGroup/Symbol", AutoBindAttribute.InitState.NotInit, false)]
		public GameObject m_addSymbol;

		public void UpdateItem(ConfigDataCharPropertiesTemplate _1, PropertiesId _1)
		{
			gameObject.SetActiveSafely(_1: false);
			if (_1 == null)
			{
				return;
			}
			foreach (CommonPropertyInfo properties in _1.PropertiesList)
			{
				if (properties.Id == _1)
				{
					m_valueText.gameObject.SetActiveSafely(_1: true);
					m_addValueText.gameObject.SetActiveSafely(_1: false);
					m_addSymbol.gameObject.SetActiveSafely(_1: false);
					m_valueText.text = properties.Value.ToString();
					gameObject.SetActiveSafely(_1: true);
					break;
				}
			}
		}

		public void UpdateValue(int _1)
		{
			gameObject.SetActiveSafely(_1: false);
			m_valueText.text = _1.ToString();
			m_valueText.gameObject.SetActiveSafely(_1: true);
			m_addValueText.gameObject.SetActiveSafely(_1: false);
			m_addSymbol.gameObject.SetActiveSafely(_1: false);
		}
	}

	private class SkillItemUICtrl : UIControllerBase
	{
		private CharacterSkillItemUIController m_skillCtrl;

		[AutoBind("./SkillDummy", AutoBindAttribute.InitState.NotInit, false)]
		public GameObject m_skillDummy;

		[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_stateCtrl;

		[AutoBind("./LockGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_unlockText;

		public event Action<int, SkillTypeEnum> EventOnShowSkillDesc;

		protected override void OnBindFiledsCompleted()
		{
			base.OnBindFiledsCompleted();
			GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath), m_skillDummy.transform));
		}

		public void Init()
		{
			m_skillCtrl = m_skillDummy.GetComponentInChildren<CharacterSkillItemUIController>();
			m_skillCtrl.BindFields();
			m_skillCtrl.EventOnSkillItemClick += OnSkillItemClick;
		}

		public void UpdateItem(int _1, bool _1, int _1)
		{
			m_stateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Lock");
			m_skillCtrl.ShowSkillItemInfo(_1, SBSectMechanismUIUtil.GetSkillType(_1));
			if (!_1)
			{
				m_unlockText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectOrganSkillLockTip), UIUtility.GetChineseNumbers(_1));
			}
		}

		private void OnSkillItemClick(CharacterSkillItemUIController _1, IStaticActor _1)
		{
			if (_1.SkillId > 0 && EventOnShowSkillDesc != null)
			{
				EventOnShowSkillDesc(_1.SkillId, _1.SkillType);
			}
		}
	}

	private List<int> m_organIdList;

	private int m_selectedOrganId;

	private const string OrganItemPoolName = "OrganItem";

	private GameObjectPool<SkillItemUICtrl> m_skillItemPool = new GameObjectPool<SkillItemUICtrl>();

	private PropertyItemUICtrl m_hpPropCtrl;

	private PropertyItemUICtrl m_countPropCtrl;

	private PropertyItemUICtrl m_dfPropCtrl;

	private PropertyItemUICtrl m_atPropCtrl;

	private PropertyItemUICtrl m_mdPropCtrl;

	private PropertyItemUICtrl m_maPropCtrl;

	private RequestItemUICtrl m_requestItemCtrl1;

	private RequestItemUICtrl m_requestItemCtrl2;

	[AutoBind("./ListGroup/OrganScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./ListGroup/OrganScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopScrollRect m_scrollRect;

	[AutoBind("./Prefab/OrganItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organItemObj;

	[AutoBind("./ListGroup/OrganScrollView/Viewport/FrameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_frameRootRect;

	[AutoBind("./OrganDescPanel/Root/SkillGroup/StateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonGroupStateCtrl;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./OrganDescPanel/Root/DescGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_featureDescText;

	[AutoBind("./OrganDescPanel/Root/DescGroup/PreviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_featurePreviewButton;

	[AutoBind("./OrganDescPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/TypeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeIconStateCtrl;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/CostValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/RangeValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeText;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/AreaValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_areaText;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/PropertyGroup/Dur", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hpPropertyRoot;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/PropertyGroup/AT", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_physicAttackPropertyRoot;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/PropertyGroup/DF", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_physicDefendPropertyRoot;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/PropertyGroup/MG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_magicAttackPropertyRoot;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/PropertyGroup/MD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_magicDefendPropertyRoot;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/PropertyGroup/Count", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countPropertyRoot;

	[AutoBind("./OrganDescPanel/Root/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillGroupRoot;

	[AutoBind("./OrganDescPanel/Root/SkillGroup/SkillGorup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillRoot;

	[AutoBind("./OrganDescPanel/Root/SkillGroup/SkillGorup/SkillItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillObj;

	[AutoBind("./OrganDescPanel/Root/SkillGroup/StateGroup/UpgradeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelUpButton;

	[AutoBind("./OrganDescPanel/Root/SkillGroup/StateGroup/UpgradeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelUpButtonStateCtrl;

	[AutoBind("./OrganDescPanel/Root/SkillGroup/StateGroup/ResourcesGroup/ConditionGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_conditionText;

	[AutoBind("./OrganDescPanel/Root/SkillGroup/StateGroup/ResourcesGroup/ConditionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_conditionRoot;

	[AutoBind("./OrganDescPanel/Root/SkillGroup/StateGroup/ResourcesGroup/ResourcesItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_requestItemRoot1;

	[AutoBind("./OrganDescPanel/Root/SkillGroup/StateGroup/ResourcesGroup/ResourcesItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_requestItemRoot2;

	[AutoBind("./OrganDescPanel/Root/SkillGroup/StateGroup/LockGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	[AutoBind("./OrganDescPanel/Root/InfoGroup/LevelState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelStateCtrl;

	public event Action<int> EventOnOrganItemClick;

	public event Action<string, string> EventOnContentLinkTextClick;

	public event Action<int, SkillTypeEnum> EventOnOrganSkillItemClick;

	public event Action<int, GameObject> EventOnRequestItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_organItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_organItemObj);
		GameObjectUtility.AddControllerToGameObject<SBSectMechanismOrganItemUIController>(m_organItemObj);
		m_easyObjectPool.GetPoolInfoByName("OrganItem").prefab = m_organItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_scrollRect.onValueChanged.AddListener(OnScrollDrag);
		m_hpPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_hpPropertyRoot);
		m_countPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_countPropertyRoot);
		m_dfPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_physicDefendPropertyRoot);
		m_atPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_physicAttackPropertyRoot);
		m_mdPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_magicDefendPropertyRoot);
		m_maPropCtrl = GameObjectUtility.AddControllerToGameObject<PropertyItemUICtrl>(m_magicAttackPropertyRoot);
		m_requestItemCtrl1 = GameObjectUtility.AddControllerToGameObject<RequestItemUICtrl>(m_requestItemRoot1);
		m_requestItemCtrl2 = GameObjectUtility.AddControllerToGameObject<RequestItemUICtrl>(m_requestItemRoot2);
		m_requestItemCtrl1.EventOnButtonClick += OnRequestItemClick;
		m_requestItemCtrl2.EventOnButtonClick += OnRequestItemClick;
		GameObjectUtility.AddControllerToGameObject<SkillItemUICtrl>(m_skillObj);
		m_skillItemPool.Setup(m_skillObj, m_skillRoot);
		m_skillObj.SetActiveSafely(_1: false);
		m_featureDescText.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public override void Clear()
	{
		base.Clear();
		m_scrollRect.onValueChanged.RemoveListener(OnScrollDrag);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("OrganItem" != _1))
		{
			SBSectMechanismOrganItemUIController component = _1.GetComponent<SBSectMechanismOrganItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnclick += OnOrganItemClick;
		}
	}

	public void UpdatePanel(int _1, List<int> _1, bool _1, Dictionary<int, int> _1)
	{
		m_organIdList = _1;
		m_selectedOrganId = _1;
		m_scrollRect.totalCount = m_organIdList.Count;
		m_scrollRect.RefillCells((!_1) ? m_scrollRect.StartItemIndex : 0, _1);
		int num = GameStaticVar.gamePlayer._0024Hde(m_selectedOrganId);
		int organLevel = SBSectMechanismUIUtil.GetOrganLevel(_1);
		ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1);
		ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo = SelfBuildSectHelper._0024xlb(_1, (organLevel == 0) ? 1 : organLevel);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSelfBuildSectOrganLevelInfo.CharacterId);
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = ((configDataCharacterInfo != null) ? ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(configDataCharacterInfo.PropertiesTemplateGroupIds.get_Item(0)) : null);
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(configDataSelfBuildSectOrganLevelInfo.FacilitieId);
		bool flag = configDataCharacterInfo != null;
		m_typeStateCtrl.SetToUIStateExtra(flag ? "Organ" : "Trap");
		SBSectMechanismUIUtil.SetOrganTypeState(m_typeIconStateCtrl, configDataSelfBuildSectOrganInfo.Type);
		m_nameText.text = ConfigDataUtils._0024MGb(configDataSelfBuildSectOrganLevelInfo.NameStrKey);
		m_levelText.text = $"<size=54>{organLevel}</size>/{num}";
		m_rangeText.text = configDataSelfBuildSectOrganInfo.Range.ToString();
		m_costText.text = configDataSelfBuildSectOrganInfo.Cost.ToString();
		Text areaText = m_areaText;
		string text;
		if (configDataCharacterInfo == null)
		{
			text = $"{configDataFacilitieInfo.SizeX}x{configDataFacilitieInfo.SizeY}";
		}
		else
		{
			text = (configDataSelfBuildSectOrganInfo.IsGiantism ? "3x3" : "1x1");
		}
		areaText.text = text;
		m_levelStateCtrl.SetToUIStateExtra((organLevel == 0) ? "Lock" : "Normal");
		if (flag)
		{
			m_hpPropCtrl.UpdateItem(configDataCharPropertiesTemplate, PropertiesId.PropertiesId_HpBaseMax);
			m_countPropCtrl.UpdateValue(GameStaticVar.gamePlayer._0024ide(m_selectedOrganId));
			m_dfPropCtrl.UpdateItem(configDataCharPropertiesTemplate, PropertiesId.PropertiesId_PhysicDefendBase);
			m_atPropCtrl.UpdateItem(configDataCharPropertiesTemplate, PropertiesId.PropertiesId_AttackBase);
			m_mdPropCtrl.UpdateItem(configDataCharPropertiesTemplate, PropertiesId.PropertiesId_MagicDefendBase);
			m_maPropCtrl.UpdateItem(configDataCharPropertiesTemplate, PropertiesId.PropertiesId_SpiritBase);
		}
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(configDataSelfBuildSectOrganLevelInfo.Feature);
		if (configDataPassiveSkillInfo != null)
		{
			m_featureDescText.SetContentText(ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.DescStrKey));
		}
		List<int> organMaxLevelSkill = SBSectMechanismUIUtil.GetOrganMaxLevelSkill(_1);
		bool flag2 = flag && organMaxLevelSkill != null && organMaxLevelSkill.Count > 0;
		m_skillGroupRoot.SetToUIStateExtra(flag2 ? "Normal" : "NoSkill");
		if (flag2)
		{
			m_skillItemPool.Deactive();
			foreach (int item in organMaxLevelSkill)
			{
				SkillItemUICtrl skillItemUICtrl = m_skillItemPool.Allocate(out var _2);
				if (_2)
				{
					skillItemUICtrl.Init();
					skillItemUICtrl.EventOnShowSkillDesc += OnSkillItemClick;
				}
				if (_1.ContainsKey(item))
				{
					skillItemUICtrl.UpdateItem(item, _1.get_Item(item) <= organLevel, _1.get_Item(item));
					continue;
				}
				Debug.LogErrorFormat("OrganSkillUnlockInfo do not contain skillId : {0}", item);
			}
		}
		if (organLevel == num)
		{
			m_buttonGroupStateCtrl.SetToUIStateExtra("Max");
			return;
		}
		if (!SBSectMechanismUIUtil.IsOrganUnlock(m_selectedOrganId))
		{
			m_buttonGroupStateCtrl.SetToUIStateExtra("Lock");
			ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(configDataSelfBuildSectOrganInfo.UnlockConditions.get_Item(0).P1);
			m_lockText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectOrganLockTip), ConfigDataUtils._0024MGb(configDataSelfBuildSectOrganSurgeryInfo.NameStrKey));
			return;
		}
		m_buttonGroupStateCtrl.SetToUIStateExtra("Upgrade");
		int _3 = 0;
		bool flag3 = GameStaticVar.gamePlayer._0024aPD(configDataSelfBuildSectOrganLevelInfo.UpgradationConditions, out _3);
		m_levelUpButtonStateCtrl.SetToUIStateExtra(GameStaticVar.gamePlayer._0024Gde(m_selectedOrganId, out _3) ? "Normal" : "Gray");
		m_requestItemCtrl1.SetActiveSafely(_1: false);
		m_requestItemCtrl2.SetActiveSafely(_1: false);
		if (configDataSelfBuildSectOrganLevelInfo.UpgradationCost.Count > 0)
		{
			m_requestItemCtrl1.SetActiveSafely(_1: true);
			m_requestItemCtrl1.UpdateItem(configDataSelfBuildSectOrganLevelInfo.UpgradationCost.get_Item(0));
		}
		if (configDataSelfBuildSectOrganLevelInfo.UpgradationCost.Count > 1)
		{
			m_requestItemCtrl2.SetActiveSafely(_1: true);
			m_requestItemCtrl2.UpdateItem(configDataSelfBuildSectOrganLevelInfo.UpgradationCost.get_Item(1));
		}
		m_conditionRoot.SetActiveSafely(_1: false);
		if (!flag3)
		{
			m_conditionRoot.SetActiveSafely(_1: true);
			ConfigDataSelfBuildSectOrganSurgeryInfo configDataSelfBuildSectOrganSurgeryInfo2 = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryInfo(configDataSelfBuildSectOrganLevelInfo.UpgradationConditions.get_Item(0).P1);
			m_conditionText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SBSectOrganUpgradeConditionTip), ConfigDataUtils._0024MGb(configDataSelfBuildSectOrganSurgeryInfo2.NameStrKey));
		}
	}

	private void OnScrollDrag(Vector2 _1)
	{
		RectTransform component = m_scrollRect.content.GetComponent<RectTransform>();
		m_frameRootRect.anchoredPosition = component.anchoredPosition;
	}

	private void OnRewardItemFill(UIControllerBase _1)
	{
		SBSectMechanismOrganItemUIController sBSectMechanismOrganItemUIController = _1 as SBSectMechanismOrganItemUIController;
		if (!(sBSectMechanismOrganItemUIController == null) && m_organIdList.IsIndexValid(sBSectMechanismOrganItemUIController.Index))
		{
			sBSectMechanismOrganItemUIController.UpdateItem(m_organIdList.get_Item(sBSectMechanismOrganItemUIController.Index), m_selectedOrganId);
		}
	}

	private void OnOrganItemClick(int _1)
	{
		if (EventOnOrganItemClick != null)
		{
			EventOnOrganItemClick(_1);
		}
	}

	private void OnSkillItemClick(int _1, SkillTypeEnum _1)
	{
		if (_1 > 0 && EventOnOrganSkillItemClick != null)
		{
			EventOnOrganSkillItemClick(_1, _1);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (EventOnContentLinkTextClick != null)
		{
			EventOnContentLinkTextClick(_1, _1);
		}
	}

	private void OnRequestItemClick(int _1, GameObject _1)
	{
		if (EventOnRequestItemClick != null)
		{
			EventOnRequestItemClick(_1, _1);
		}
	}
}
