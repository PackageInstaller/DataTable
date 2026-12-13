using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WeaponManualItemDetailsCtrl : UIControllerBase
{
	private int m_showGrade;

	private ConfigDataWeaponGradeInfo m_curGradeInfo;

	private WeaponInfo m_weaponInfo;

	private List<ItemInfo> m_needMats = new List<ItemInfo>();

	private ProjectUPlayerContext m_playContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	private List<WeaponManualPropUIController> m_propCtrlList = new List<WeaponManualPropUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./LegendGroup", AutoBindAttribute.InitState.NotInit, true)]
	protected ButtonEx m_legendGroupBtn;

	[AutoBind("./RefiningGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_refiningGroupBtn;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_propertyScrollRect;

	[AutoBind("./LegendGroup/InfoScrollViewPanel/Viewport/Content/StoryText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_storyText;

	[AutoBind("./RefiningGroup/RefiningButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_refineButtton;

	[AutoBind("./RefiningGroup/RefiningButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_refineBtnState;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroupObj;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/PropertyGroup/InfoGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_infoText;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/PropertyGroup/Hp", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_hp;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/PropertyGroup/AT", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_aT;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/PropertyGroup/DF", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_dF;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/PropertyGroup/MG", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_mG;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/PropertyGroup/MD", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_mD;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/PropertyGroup/CR", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_cR;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/TitleGroup2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_titleGroup2;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/AttributesGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_attributesGroup;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/AttributesGroup/AttributesText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attTxt1;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/AttributesGroup/AttributesText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attTxt2;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/AttributesGroup/AttributesText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attTxt3;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/StoryGroup/StoryText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_descText;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/ItemGroup/Slot1/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/ItemGroup/Slot2/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/ItemGroup/Slot3/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./RefiningGroup/InfoScrollViewPanel/Viewport/Content/ItemGroup/Slot4/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./LegendGroup/GoToButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_goToButton;

	[AutoBind("./RefiningGroup/Text", AutoBindAttribute.InitState.Inactive, true)]
	public Text m_upgradeLevelTip;

	public WeaponInfo WeaponInfo => m_weaponInfo;

	public int ShowGrade => m_showGrade;

	public int NeedRecipeId { get; protected set; }

	public event Action<WeaponInfo, BagItem> EventOnRefine;

	public event Action<WeaponInfo> EventOnArtifactShow;

	public event Action<WeaponManualItemDetailsCtrl> EventOnClose;

	public event Action<ItemType, int, int> EventItemApproach;

	public void ShowView(ConfigDataWeaponGradeInfo _1, int _1, WeaponInfo _1, int _1)
	{
		gameObject.SetActive(value: true);
		m_showGrade = _1;
		m_weaponInfo = _1;
		NeedRecipeId = _1;
		m_curGradeInfo = _1.Config.GradeInfos.get_Item(_1.Grade);
		m_propertyScrollRect.normalizedPosition = Vector2.one;
		m_storyText.SetTextSafely(ConfigDataUtils._0024MGb(_1.StoryStrKey));
		m_descText.SetTextSafely(ConfigDataUtils._0024MGb(_1.DescStrKey));
		int enhanceLevel = WeaponInfo.EnhanceLevel;
		int count = ConfigDataLoader.Instance.GetAllConfigDataWeaponEnhanceInfo().Count;
		m_goToButton.SetActiveSafely(_1 == 4 && _1.Grade == 3 && enhanceLevel == count);
		UpdateAttribute(_1, _1, _1);
		UpdateProp(_1, _1, _1);
		bool materialEnough = UpdateMat();
		if (_1.Grade >= _1)
		{
			if ((bool)m_stateCtrl)
			{
				m_stateCtrl.SetToUIStateExtra("Have");
			}
		}
		else if (_1 <= 0)
		{
			int num = GameStaticVar.gamePlayer._0024qmD(_1.CharacterId)._0024bFC();
			m_refineBtnState.SetToUIStateExtra((materialEnough && num >= m_curGradeInfo.NeedCharLevel) ? "Normal" : "Grey");
		}
		else if (m_playContext.GamePlayer._0024Qtd(_1, ItemType.ItemType_WeaponRecipe) > 0)
		{
			if ((bool)m_stateCtrl)
			{
				m_stateCtrl.SetToUIStateExtra("NotHave", _1: false, _1: true, delegate
				{
					m_refineBtnState.SetToUIStateExtra(materialEnough ? "Normal" : "Grey");
				});
			}
		}
		else if ((bool)m_stateCtrl)
		{
			m_stateCtrl.SetToUIStateExtra("Legend");
		}
		if (m_upgradeLevelTip != null)
		{
			string text = string.Format(StringTableId.StringTableId_WeaponRefineUpgradeLevelTip.GetString(), m_curGradeInfo.NeedCharLevel);
			m_upgradeLevelTip.SetTextSafely(text);
			m_upgradeLevelTip.SetActiveSafely(_1.Grade < _1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject[] array = new GameObject[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
		for (int i = 0; i < array.Length; i++)
		{
			CommonItemIconUIController item = CommonItemIconUIController.CreateItemIcon(array[i].transform, null, _1: false);
			m_itemCtrlList.Add(item);
		}
		Transform[] array2 = new Transform[6] { m_hp, m_aT, m_dF, m_mG, m_mD, m_cR };
		for (int i = 0; i < array2.Length; i++)
		{
			WeaponManualPropUIController item2 = GameObjectUtility.AddControllerToGameObject<WeaponManualPropUIController>(array2[i].gameObject);
			m_propCtrlList.Add(item2);
		}
		m_refineButtton.AddClickListener(OnRefineBtnCb);
		m_legendGroupBtn.AddClickListener(OnBgBtnCb);
		m_refiningGroupBtn.onClick.AddListener(OnBgBtnCb);
		m_goToButton.AddClickListener(OnGotoCb);
	}

	private void UpdateProp(ConfigDataWeaponGradeInfo _1, int _1, WeaponInfo _1)
	{
		int enhanceLevel = _1.EnhanceLevel;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1.Config.GradeInfos.get_Item(_1.Grade);
		m_infoText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CharacterWeaponTip1), enhanceLevel);
		ConfigDataWeaponEnhanceInfo configDataWeaponEnhanceInfo = ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(enhanceLevel);
		int num = ((configDataWeaponEnhanceInfo.Properties.Count > 0) ? configDataWeaponEnhanceInfo.Properties.get_Item(0).Value : 0);
		bool flag = _1 != _1.Grade;
		int weaponHpMax = WeaponUtils.GetWeaponHpMax(_1.Porperties, num);
		int weaponHpMax2 = WeaponUtils.GetWeaponHpMax(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(0).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_HpBaseMax, weaponHpMax, weaponHpMax2, flag);
		weaponHpMax = WeaponUtils.GetWeaponPhyDef(_1.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponPhyDef(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(1).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_PhysicDefendWeapon_F, weaponHpMax, weaponHpMax2, flag);
		weaponHpMax = WeaponUtils.GetWeaponMagicDef(_1.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponMagicDef(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(2).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_MagicDefendWeapon_F, weaponHpMax, weaponHpMax2, flag);
		weaponHpMax = WeaponUtils.GetWeaponAttack(_1.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponAttack(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(3).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_Attack_F, weaponHpMax, weaponHpMax2, flag);
		weaponHpMax = WeaponUtils.GetWeaponSprite(_1.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetWeaponSprite(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(4).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_SpiritWeapon_F, weaponHpMax, weaponHpMax2, flag);
		weaponHpMax = WeaponUtils.GetCriticalRate(_1.Porperties, num);
		weaponHpMax2 = WeaponUtils.GetCriticalRate(configDataWeaponGradeInfo.Porperties, num);
		m_propCtrlList.get_Item(5).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_CriticalRateWeapon_F, weaponHpMax, weaponHpMax2, flag);
	}

	private void UpdateAttribute(ConfigDataWeaponGradeInfo _1, int _1, WeaponInfo _1)
	{
		int num = 0;
		int replaceSkillId = _1.ReplaceSkillId;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1.Config.GradeInfos.get_Item(_1.Grade);
		bool flag = false;
		Text[] array = new Text[3] { m_attTxt1, m_attTxt2, m_attTxt3 };
		if (replaceSkillId > 0)
		{
			SkillUIInfo skillUIInfo = new SkillUIInfo(replaceSkillId, _1.ReplaceIsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			num++;
			flag = true;
			string text = $"[{skillUIInfo.m_name}]";
			text += skillUIInfo.m_desc;
			UpdateSingleAttribute(m_attTxt1, _1: true, text, replaceSkillId != _1.Config.GradeInfos.get_Item(_1.Grade).ReplaceSkillId && _1 > _1.Grade);
		}
		for (int i = num; i < array.Length; i++)
		{
			Text text2 = array[i];
			int num2 = 0;
			string text3 = "";
			bool flag2 = false;
			if (i == num)
			{
				num2 = _1.ActorBuffId1;
				text3 = GetBufferStr(_1.ActorBuffId1, ConfigDataUtils._0024MGb(_1.BuffId1DesStrKey));
				flag2 = configDataWeaponGradeInfo.ActorBuffId1 != num2;
			}
			else if (i == num + 1)
			{
				num2 = _1.ActorBuffId2;
				text3 = GetBufferStr(_1.ActorBuffId2, ConfigDataUtils._0024MGb(_1.BuffId2DesStrKey));
				flag2 = configDataWeaponGradeInfo.ActorBuffId2 != num2;
			}
			else
			{
				num2 = _1.ActorBuffId3;
				text3 = GetBufferStr(_1.ActorBuffId3, ConfigDataUtils._0024MGb(_1.BuffId3DesStrKey));
				flag2 = configDataWeaponGradeInfo.ActorBuffId3 != num2;
			}
			if (num2 != 0)
			{
				flag = true;
			}
			UpdateSingleAttribute(text2, num2 != 0, text3, flag2);
		}
		m_titleGroup2.SetActiveSafely(flag);
		m_attributesGroup.SetActive(flag);
	}

	private string GetBufferStr(int _1, string _1)
	{
		return _1;
	}

	private void UpdateSingleAttribute(Text _1, bool _1, string _1, bool _1 = false)
	{
		if (_1)
		{
			_1.SetActiveSafely(_1: true);
			UIUtility.FindChildGameObject(_1.gameObject, "NewText").SetActiveSafely(_1);
			_1.text = _1;
		}
		else
		{
			_1.SetActiveSafely(_1: false);
		}
	}

	public bool UpdateMat()
	{
		m_needMats.Clear();
		bool result = true;
		if (NeedRecipeId <= 0)
		{
			m_needMats.AddRange(m_curGradeInfo.NeedItems);
		}
		else
		{
			ConfigDataWeaponGradeInfo weaponGradeInfoByItemId = CharacterUtil.GetWeaponGradeInfoByItemId(NeedRecipeId);
			if (weaponGradeInfoByItemId != null)
			{
				m_needMats.AddRange(weaponGradeInfoByItemId.NeedItems);
			}
		}
		for (int i = 0; i < m_itemCtrlList.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemCtrlList.get_Item(i);
			if (i < m_needMats.Count)
			{
				commonItemIconUIController.SetActiveSafely(_1: true);
				int num = m_playContext.GamePlayer._0024rtd(m_needMats.get_Item(i).ItemType, m_needMats.get_Item(i).ItemId);
				int needCount = m_needMats.get_Item(i).Count;
				if (num < needCount)
				{
					result = false;
				}
				ItemType itemType = m_needMats.get_Item(i).ItemType;
				int itemId = m_needMats.get_Item(i).ItemId;
				string numberStr = UIUtility.GetNumberStr(num, m_needMats.get_Item(i).Count);
				commonItemIconUIController.SetItemInfo(m_needMats.get_Item(i).ItemType, m_needMats.get_Item(i).ItemId, numberStr);
				commonItemIconUIController.Init();
				commonItemIconUIController.RegisterItemClickEvent(delegate
				{
					OnItemCb(itemType, itemId, needCount);
				});
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(_1: false);
			}
		}
		return result;
	}

	private void OnRefineBtnCb()
	{
		if (!m_playContext.GamePlayer._0024ShD(m_needMats))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_WeaponTips2));
			return;
		}
		BagItem arg = m_playContext.GamePlayer._0024jhD<BagItem>(ItemType.ItemType_WeaponRecipe, NeedRecipeId);
		if (EventOnRefine != null)
		{
			EventOnRefine(m_weaponInfo, arg);
		}
	}

	private void OnBgBtnCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose(this);
		}
	}

	private void OnItemCb(ItemType _1, int _1, int _1)
	{
		if (EventItemApproach != null)
		{
			EventItemApproach(_1, _1, _1);
		}
	}

	private void OnGotoCb()
	{
		if (EventOnArtifactShow != null)
		{
			EventOnArtifactShow(m_weaponInfo);
		}
	}
}
