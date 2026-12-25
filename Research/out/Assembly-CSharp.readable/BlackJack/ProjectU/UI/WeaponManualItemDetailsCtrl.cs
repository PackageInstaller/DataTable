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

	public void ShowView(ConfigDataWeaponGradeInfo p1, int p2, WeaponInfo p3, int p4)
	{
		gameObject.SetActive(value: true);
		m_showGrade = p2;
		m_weaponInfo = p3;
		NeedRecipeId = p4;
		m_curGradeInfo = p3.Config.GradeInfos.get_Item(p3.Grade);
		m_propertyScrollRect.normalizedPosition = Vector2.one;
		m_storyText.SetTextSafely(ConfigDataUtils._0024Shb(p1.StoryStrKey));
		m_descText.SetTextSafely(ConfigDataUtils._0024Shb(p1.DescStrKey));
		int enhanceLevel = WeaponInfo.EnhanceLevel;
		int count = ConfigDataLoader.Instance.GetAllConfigDataWeaponEnhanceInfo().Count;
		m_goToButton.SetActiveSafely(p2 == 4 && p3.Grade == 3 && enhanceLevel == count);
		UpdateAttribute(p1, p2, p3);
		UpdateProp(p1, p2, p3);
		bool materialEnough = UpdateMat();
		if (p3.Grade >= p2)
		{
			if ((bool)m_stateCtrl)
			{
				m_stateCtrl.SetToUIStateExtra("Have");
			}
		}
		else if (p4 <= 0)
		{
			int num = GameStaticVar.gamePlayer._0024snD(p3.CharacterId)._0024WgC();
			m_refineBtnState.SetToUIStateExtra((materialEnough && num >= m_curGradeInfo.NeedCharLevel) ? "Normal" : "Grey");
		}
		else if (m_playContext.GamePlayer._0024Sud(p4, ItemType.ItemType_WeaponRecipe) > 0)
		{
			if ((bool)m_stateCtrl)
			{
				m_stateCtrl.SetToUIStateExtra("NotHave", p2: false, p3: true, (bool flag) =>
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
			string p5 = string.Format(StringTableId.StringTableId_WeaponRefineUpgradeLevelTip.GetString(), m_curGradeInfo.NeedCharLevel);
			m_upgradeLevelTip.SetTextSafely(p5);
			m_upgradeLevelTip.SetActiveSafely(p3.Grade < p2);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject[] array = new GameObject[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
		for (int i = 0; i < array.Length; i++)
		{
			CommonItemIconUIController item = CommonItemIconUIController.CreateItemIcon(array[i].transform, null, p3: false);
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

	private void UpdateProp(ConfigDataWeaponGradeInfo p1, int p2, WeaponInfo p3)
	{
		int enhanceLevel = p3.EnhanceLevel;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p3.Config.GradeInfos.get_Item(p3.Grade);
		m_infoText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterWeaponTip1), enhanceLevel);
		ConfigDataWeaponEnhanceInfo configDataWeaponEnhanceInfo = ConfigDataLoader.Instance.GetConfigDataWeaponEnhanceInfo(enhanceLevel);
		int p4 = ((configDataWeaponEnhanceInfo.Properties.Count > 0) ? configDataWeaponEnhanceInfo.Properties.get_Item(0).Value : 0);
		bool p5 = p2 != p3.Grade;
		int weaponHpMax = WeaponUtils.GetWeaponHpMax(p1.Porperties, p4);
		int weaponHpMax2 = WeaponUtils.GetWeaponHpMax(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(0).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_HpBaseMax, weaponHpMax, weaponHpMax2, p5);
		weaponHpMax = WeaponUtils.GetWeaponPhyDef(p1.Porperties, p4);
		weaponHpMax2 = WeaponUtils.GetWeaponPhyDef(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(1).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_PhysicDefendWeapon_F, weaponHpMax, weaponHpMax2, p5);
		weaponHpMax = WeaponUtils.GetWeaponMagicDef(p1.Porperties, p4);
		weaponHpMax2 = WeaponUtils.GetWeaponMagicDef(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(2).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_MagicDefendWeapon_F, weaponHpMax, weaponHpMax2, p5);
		weaponHpMax = WeaponUtils.GetWeaponAttack(p1.Porperties, p4);
		weaponHpMax2 = WeaponUtils.GetWeaponAttack(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(3).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_Attack_F, weaponHpMax, weaponHpMax2, p5);
		weaponHpMax = WeaponUtils.GetWeaponSprite(p1.Porperties, p4);
		weaponHpMax2 = WeaponUtils.GetWeaponSprite(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(4).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_SpiritWeapon_F, weaponHpMax, weaponHpMax2, p5);
		weaponHpMax = WeaponUtils.GetCriticalRate(p1.Porperties, p4);
		weaponHpMax2 = WeaponUtils.GetCriticalRate(configDataWeaponGradeInfo.Porperties, p4);
		m_propCtrlList.get_Item(5).ShowProp(weaponHpMax != 0 && weaponHpMax2 != 0, PropertiesId.PropertiesId_CriticalRateWeapon_F, weaponHpMax, weaponHpMax2, p5);
	}

	private void UpdateAttribute(ConfigDataWeaponGradeInfo p1, int p2, WeaponInfo p3)
	{
		int num = 0;
		int replaceSkillId = p1.ReplaceSkillId;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p3.Config.GradeInfos.get_Item(p3.Grade);
		bool flag = false;
		Text[] array = new Text[3] { m_attTxt1, m_attTxt2, m_attTxt3 };
		if (replaceSkillId > 0)
		{
			SkillUIInfo skillUIInfo = new SkillUIInfo(replaceSkillId, p1.ReplaceIsActive ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			num++;
			flag = true;
			string text = $"[{skillUIInfo.m_name}]";
			text += skillUIInfo.m_desc;
			UpdateSingleAttribute(m_attTxt1, p2: true, text, replaceSkillId != p3.Config.GradeInfos.get_Item(p3.Grade).ReplaceSkillId && p2 > p3.Grade);
		}
		for (int i = num; i < array.Length; i++)
		{
			Text p4 = array[i];
			int num2 = 0;
			string text2 = "";
			bool flag2 = false;
			if (i == num)
			{
				num2 = p1.ActorBuffId1;
				text2 = GetBufferStr(p1.ActorBuffId1, ConfigDataUtils._0024Shb(p1.BuffId1DesStrKey));
				flag2 = configDataWeaponGradeInfo.ActorBuffId1 != num2;
			}
			else if (i == num + 1)
			{
				num2 = p1.ActorBuffId2;
				text2 = GetBufferStr(p1.ActorBuffId2, ConfigDataUtils._0024Shb(p1.BuffId2DesStrKey));
				flag2 = configDataWeaponGradeInfo.ActorBuffId2 != num2;
			}
			else
			{
				num2 = p1.ActorBuffId3;
				text2 = GetBufferStr(p1.ActorBuffId3, ConfigDataUtils._0024Shb(p1.BuffId3DesStrKey));
				flag2 = configDataWeaponGradeInfo.ActorBuffId3 != num2;
			}
			if (num2 != 0)
			{
				flag = true;
			}
			UpdateSingleAttribute(p4, num2 != 0, text2, flag2);
		}
		m_titleGroup2.SetActiveSafely(flag);
		m_attributesGroup.SetActive(flag);
	}

	private string GetBufferStr(int p1, string p2)
	{
		return p2;
	}

	private void UpdateSingleAttribute(Text p1, bool p2, string p3, bool p4 = false)
	{
		if (p2)
		{
			p1.SetActiveSafely(p2: true);
			UIUtility.FindChildGameObject(p1.gameObject, "NewText").SetActiveSafely(p4);
			p1.text = p3;
		}
		else
		{
			p1.SetActiveSafely(p2: false);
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
				commonItemIconUIController.SetActiveSafely(p2: true);
				int num = m_playContext.GamePlayer._0024tud(m_needMats.get_Item(i).ItemType, m_needMats.get_Item(i).ItemId);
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
				commonItemIconUIController.RegisterItemClickEvent((UIControllerBase p1) =>
				{
					OnItemCb(itemType, itemId, needCount);
				});
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(p2: false);
			}
		}
		return result;
	}

	private void OnRefineBtnCb()
	{
		if (!m_playContext.GamePlayer._0024UiD(m_needMats))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_WeaponTips2));
			return;
		}
		BagItem arg = m_playContext.GamePlayer._0024liD<BagItem>(ItemType.ItemType_WeaponRecipe, NeedRecipeId);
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

	private void OnItemCb(ItemType p1, int p2, int p3)
	{
		if (EventItemApproach != null)
		{
			EventItemApproach(p1, p2, p3);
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
