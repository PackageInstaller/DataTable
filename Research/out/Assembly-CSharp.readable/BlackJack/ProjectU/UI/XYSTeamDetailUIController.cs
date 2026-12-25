using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XYSTeamDetailUIController : UIControllerBase
{
	public XYSTreasureDescUIController m_treasureDescUIController;

	public CommonSkillDescUIControllder m_skillDescUIControllder;

	public GameObjectPool m_treasureItemPool;

	public List<XYSHeroItemUIController> m_heroItemUIControllers = new List<XYSHeroItemUIController>();

	public List<CharacterSkillItemUIController> m_skillItemUIControllers = new List<CharacterSkillItemUIController>();

	public XYSHeroItemUIController m_currentSelectHeroItemUIController;

	[AutoBind("./Margin/HeroList/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroScrollViewContent;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_explainButton;

	[AutoBind("./Margin/DetailPanel/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_toggleGroup;

	[AutoBind("./Margin/DetailPanel/ToggleGroup/RefineToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_heroDetailToggle;

	[AutoBind("./Margin/DetailPanel/ToggleGroup/EnchantmentToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_heroTreasureToggle;

	[AutoBind("./Margin/DetailPanel/StatePanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroDetailPanel;

	[AutoBind("./Margin/DetailPanel/ItemGroupPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_treasurePanel;

	[AutoBind("./Margin/DetailPanel/ItemGroupPanel/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_treasureScrollContent;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/Hp/IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_hpLevelText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/Hp/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_hpBaseValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/Hp/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_hpAddValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/MG/IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_mgLeveltext;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/MG/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_mgBaseValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/MG/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_mgAddValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/AT/IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_atLevelText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/AT/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_atBaseValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/AT/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_atAddValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/MD/IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_mdLevelText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/MD/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_mdBaseValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/MD/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_mdAddValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/DF/IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_dfLevelText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/DF/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_dfBaseValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/DF/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_dfAddValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/CR/IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_crLevelText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/CR/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_crBaseValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/CR/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_crAddValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/SkillGroup/ToggleGroup/TalentToggle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_talentToggle;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/SkillGroup/GiftImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_talentIconImage;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/SkillGroup/GiftDescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_talentDesText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/SkillGroup/GiftNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_talentNameText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/TypeGroup/AttackTypeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_attackTypeText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/TypeGroup/RangeValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rangeValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/TypeGroup/MoveValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_moveValueText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/TypeGroup/JobText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_jobText;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/TypeGroup/JobIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_jobIconImage;

	[AutoBind("./Margin/DetailPanel/StatePanel/SkillGroup/CostGroup/Image1", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_costImage1;

	[AutoBind("./Margin/DetailPanel/StatePanel/SkillGroup/CostGroup/Image2", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_costImage2;

	[AutoBind("./Margin/DetailPanel/StatePanel/SkillGroup/CostGroup/Image3", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_costImage3;

	[AutoBind("./Margin/DetailPanel/StatePanel/SkillGroup/CostGroup/Image4", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_costImage4;

	[AutoBind("./Margin/DetailPanel/StatePanel/SkillGroup/CostGroup/Image5", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_costImage5;

	[AutoBind("./Margin/DetailPanel/StatePanel/SkillGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_skillGroup;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/Hp/Symbol", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_hpSymbol;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/MG/Symbol", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_MgSymbol;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/AT/Symbol", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_AtSymbol;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/MD/Symbol", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_MdSymbol;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/DF/Symbol", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_DfSymbol;

	[AutoBind("./Margin/DetailPanel/StatePanel/InfoGroup/PropertyGroup/CR/Symbol", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_CrSymbol;

	[AutoBind("./Margin/DetailPanel/ItemGroupPanel/EmptyGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_treasureEmptyGroup;

	[AutoBind("./Margin/DetailPanel/ItemGroupPanel/ItemListScrollView/ItemRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_treasyreItemRoot;

	[AutoBind("./Margin/SkillDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_skillDescDummy;

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_margin;

	[AutoBind("./Margin/DetailPanel/ItemGroupPanel/ItemListScrollView/Viewport/PointList", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_pointList;

	[AutoBind("./Margin/DetailPanel/ItemGroupPanel/ItemListScrollView/Viewport/LeftPatternList", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftPatternList;

	[AutoBind("./Margin/DetailPanel/ItemGroupPanel/ItemListScrollView/Viewport/RightPatternList", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightPatternList;

	[AutoBind("./Margin/DetailPanel/ItemGroupPanel/ItemListScrollView/ItemRoot/PiontImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_piontImage;

	[AutoBind("./Margin/DetailPanel/ItemGroupPanel/ItemListScrollView/PatternRoot/PatternImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_patternImage;

	[AutoBind("./Margin/DetailPanel/StatePanel/SkillGroup/BGImages/CostBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_costBGGroup;

	[AutoBind("./Margin/DetailPanel/StatePanel/SkillGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_costGroup;

	[AutoBind("./Margin/DetailPanel/StatePanel/SkillGroup/CostSpendText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_costSpendText;

	public event Action<BaseHeroItemUIController> EventOnHeroItemClick;

	public event Action<CharacterSkillItemUIController> EventOnSkillItemClick;

	public event Action<UIControllerBase> EventOnTreasureItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitHeroItemUI();
		InitSkillGroupUI();
		InitSkillDescUI();
		InitTreasureItemPool();
		InitTreasureDesTipsUI();
		InitScrollPattern();
	}

	public void UpdateCharacterScrollView(List<XYSHeroInfo> p1)
	{
		foreach (XYSHeroItemUIController heroItemUIController in m_heroItemUIControllers)
		{
			heroItemUIController.SetSelect(p1: false);
			heroItemUIController.m_frontSelectImage.SetActiveSafely(p2: false);
			heroItemUIController.SetActiveSafely(p2: false);
		}
		for (int i = 0; i < p1.Count; i++)
		{
			m_heroItemUIControllers.get_Item(i).SetActiveSafely(p2: true);
			m_heroItemUIControllers.get_Item(i).m_watchButton.SetActiveSafely(p2: false);
			m_heroItemUIControllers.get_Item(i).InitByHeroInfo(p1.get_Item(i));
			m_heroItemUIControllers.get_Item(i).EventOnHeroItemClick += EventOnHeroItemClick;
		}
	}

	public void SetSelectHero(XYSHeroItemUIController p1)
	{
		if (m_currentSelectHeroItemUIController != null)
		{
			if (p1 == m_currentSelectHeroItemUIController)
			{
				return;
			}
			m_currentSelectHeroItemUIController.SetSelect(p1: false);
			m_currentSelectHeroItemUIController.m_selectImage.SetActiveSafely(p2: false);
		}
		m_currentSelectHeroItemUIController = p1;
		p1.SetSelect(p1: true);
		m_currentSelectHeroItemUIController.m_selectImage.SetActiveSafely(p2: true);
	}

	public void UpdateCharacterDetailView(bool p1)
	{
		SetHeroDetailDataUI(p1);
		SetSkillGroupUI();
	}

	public void UpdateCharacterTreasureScrollView(Dictionary<int, int> p1)
	{
		if (p1.Count == 0)
		{
			m_treasureItemPool.ReleaseAll();
			m_treasureEmptyGroup.SetActiveSafely(p2: true);
		}
		else
		{
			m_treasureEmptyGroup.SetActiveSafely(p2: false);
			FillTreasureScrollView(p1);
		}
	}

	private void SetCharacterDetailTopUI(Sprite p1, string p2, string p3, string p4, int p5)
	{
		m_jobIconImage.sprite = p1;
		m_jobText.text = p2;
		m_attackTypeText.text = p3;
		m_rangeValueText.text = p4;
		m_moveValueText.text = p5.ToString();
	}

	private void SetPropertyUI(string p1, int p2, int p3, Text p4, Text p5, Text p6, Text p7)
	{
		p4.text = p1;
		p5.text = p2.ToString();
		if (p3 == 0)
		{
			p7.SetActiveSafely(p2: false);
			p6.SetActiveSafely(p2: false);
		}
		else
		{
			p7.SetActiveSafely(p2: true);
			p6.SetActiveSafely(p2: true);
			p6.text = p3.ToString();
		}
	}

	private void SetHPUI(string p1, int p2, int p3 = 0)
	{
		SetPropertyUI(p1, p2, p3, m_hpLevelText, m_hpBaseValueText, m_hpAddValueText, m_hpSymbol);
	}

	private void SetMGUI(string p1, int p2, int p3 = 0)
	{
		SetPropertyUI(p1, p2, p3, m_mgLeveltext, m_mgBaseValueText, m_mgAddValueText, m_MgSymbol);
	}

	private void SetATUI(string p1, int p2, int p3 = 0)
	{
		SetPropertyUI(p1, p2, p3, m_atLevelText, m_atBaseValueText, m_atAddValueText, m_AtSymbol);
	}

	private void SetMDUI(string p1, int p2, int p3 = 0)
	{
		SetPropertyUI(p1, p2, p3, m_mdLevelText, m_mdBaseValueText, m_mdAddValueText, m_MdSymbol);
	}

	private void SetDFUI(string p1, int p2, int p3 = 0)
	{
		SetPropertyUI(p1, p2, p3, m_dfLevelText, m_dfBaseValueText, m_dfAddValueText, m_DfSymbol);
	}

	private void SetCRUI(string p1, int p2, int p3 = 0)
	{
		SetPropertyUI(p1, p2, p3, m_crLevelText, m_crBaseValueText, m_crAddValueText, m_CrSymbol);
	}

	private void SetTalentUI(Sprite p1, string p2, string p3)
	{
		m_talentIconImage.sprite = p1;
		m_talentNameText.text = p2;
		m_talentDesText.text = p3;
	}

	private void SetSkillCostUI(int p1)
	{
		m_costImage1.SetActiveSafely(p1 > 0);
		m_costImage2.SetActiveSafely(p1 > 1);
		m_costImage3.SetActiveSafely(p1 > 2);
		m_costImage4.SetActiveSafely(p1 > 3);
		m_costImage5.SetActiveSafely(p1 > 4);
	}

	private void ShowSkillCostUI(bool p1)
	{
		m_costGroup.SetActiveSafely(p1);
		m_costBGGroup.SetActiveSafely(p1);
		m_costSpendText.SetActiveSafely(p1);
	}

	private void SetHeroDetailDataUI(bool p1)
	{
		if (m_currentSelectHeroItemUIController.m_heroItemInfo is XYSHeroInfo xYSHeroInfo)
		{
			if (p1)
			{
				SetCharacterDetailTopUI(xYSHeroInfo.JobIcon, xYSHeroInfo.Job, xYSHeroInfo.AttackType, xYSHeroInfo.AttackRangeValue, xYSHeroInfo.MoveValue);
				SetHPUI(xYSHeroInfo.HpLevel, xYSHeroInfo.HpBaseValue, xYSHeroInfo.HpAddValue);
				SetATUI(xYSHeroInfo.AtLevel, xYSHeroInfo.AtBaseValue, xYSHeroInfo.AtAddValue);
				SetDFUI(xYSHeroInfo.DfLevel, xYSHeroInfo.DfBaseValue, xYSHeroInfo.DfAddValue);
				SetMDUI(xYSHeroInfo.MdLevel, xYSHeroInfo.MdBaseValue, xYSHeroInfo.MdAddValue);
				SetMGUI(xYSHeroInfo.MgLevel, xYSHeroInfo.MgBaseValue, xYSHeroInfo.MgAddValue);
				SetCRUI(xYSHeroInfo.CrLevel, xYSHeroInfo.CrBaseValue, xYSHeroInfo.CrAddValue);
			}
			else
			{
				SetCharacterDetailTopUI(xYSHeroInfo.JobIcon, xYSHeroInfo.Job, xYSHeroInfo.AttackType, xYSHeroInfo.AttackRangeValue, xYSHeroInfo.BaseMoveValue);
				SetHPUI(xYSHeroInfo.HpLevel, xYSHeroInfo.HpBaseValue);
				SetATUI(xYSHeroInfo.AtLevel, xYSHeroInfo.AtBaseValue);
				SetDFUI(xYSHeroInfo.DfLevel, xYSHeroInfo.DfBaseValue);
				SetMDUI(xYSHeroInfo.MdLevel, xYSHeroInfo.MdBaseValue);
				SetMGUI(xYSHeroInfo.MgLevel, xYSHeroInfo.MgBaseValue);
				SetCRUI(xYSHeroInfo.CrLevel, xYSHeroInfo.CrBaseValue);
			}
			SetTalentUI(xYSHeroInfo.TalentIcon, xYSHeroInfo.TalentName, xYSHeroInfo.TalentDes);
		}
	}

	private void SetSkillGroupUI()
	{
		foreach (CharacterSkillItemUIController skillItemUIController in m_skillItemUIControllers)
		{
			skillItemUIController.ShowSkillItemInfo(0, SkillTypeEnum.PositiveSkill);
		}
		ShowSkillCostUI(p1: false);
		if (!(m_currentSelectHeroItemUIController.m_heroItemInfo is XYSHeroInfo xYSHeroInfo) || !xYSHeroInfo.SelectedSkillIds.Any())
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (int selectedSkillId in xYSHeroInfo.SelectedSkillIds)
		{
			m_skillItemUIControllers.get_Item(num).ShowSkillItemInfo(selectedSkillId, SkillTypeEnum.PositiveSkill);
			num2 += m_skillItemUIControllers.get_Item(num).SkillCost;
			Debug.Log("填充主动技能：" + selectedSkillId);
			num++;
		}
		foreach (int selectedPassiveSkillId in xYSHeroInfo.SelectedPassiveSkillIds)
		{
			m_skillItemUIControllers.get_Item(num).ShowSkillItemInfo(selectedPassiveSkillId, SkillTypeEnum.PassiveSkill);
			num2 += m_skillItemUIControllers.get_Item(num).SkillCost;
			Debug.Log("填充被动技能：" + selectedPassiveSkillId);
			num++;
		}
	}

	private void InitHeroItemUI()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanSwordHeroItemUIPrefab.prefab"), m_heroScrollViewContent.transform);
		gameObject.SetActiveSafely(p2: true);
		XYSHeroItemUIController xYSHeroItemUIController = GameObjectUtility.AddControllerToGameObject<XYSHeroItemUIController>(gameObject);
		m_heroItemUIControllers.Add(xYSHeroItemUIController);
		xYSHeroItemUIController.SetActiveSafely(p2: false);
		int actorPool = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(XuanYuanSwordTowerClimbData.Instance.TowerId).ActorPool;
		int count = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(actorPool).FilterParams.Count;
		for (int i = 0; i < count - 1; i++)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, m_heroScrollViewContent.transform);
			m_heroItemUIControllers.Add(gameObject2.GetComponent<XYSHeroItemUIController>());
		}
	}

	private void InitSkillGroupUI()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_skillItemResPath), m_skillGroup.transform);
		CharacterSkillItemUIController item = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(gameObject);
		m_skillItemUIControllers.Add(item);
		for (int i = 0; i < 2; i++)
		{
			CharacterSkillItemUIController component = UnityEngine.Object.Instantiate(gameObject, m_skillGroup.transform).GetComponent<CharacterSkillItemUIController>();
			m_skillItemUIControllers.Add(component);
		}
		foreach (CharacterSkillItemUIController skillItemUI in m_skillItemUIControllers)
		{
			skillItemUI.m_skillButtonEx.onClick.AddListener(() =>
			{
				if (EventOnSkillItemClick != null)
				{
					EventOnSkillItemClick(skillItemUI);
				}
			});
		}
	}

	private void InitSkillDescUI()
	{
		GameObject p = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(ConstDefine.m_skillDescResPath), m_skillDescDummy.transform);
		m_skillDescUIControllder = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(p);
		m_skillDescUIControllder.SetActiveSafely(p2: false);
	}

	private void InitTreasureItemPool()
	{
		m_treasureItemPool = gameObject.AddComponent<GameObjectPool>();
		GameObject p = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/MagicItemIconUIPrefab.prefab"), m_treasyreItemRoot.transform);
		GameObjectUtility.AddControllerToGameObject<XYSTreasureCardItemUIController>(p).Init();
		m_treasureItemPool.Init(p);
	}

	private void FillTreasureScrollView(Dictionary<int, int> p1)
	{
		m_treasureItemPool.ReleaseAll();
		foreach (KeyValuePair<int, int> item in p1)
		{
			XYSTreasureItem treasureInfo = new XYSTreasureItem(item.Key, p2: true, item.Value);
			GameObject obj = m_treasureItemPool.Fetch().obj;
			obj.SetParent(m_treasureScrollContent);
			XYSTreasureCardItemUIController treasureUIController = obj.GetComponent<XYSTreasureCardItemUIController>();
			treasureUIController.SetTreasureInfo(treasureInfo);
			treasureUIController.m_treasureIconBtn.OnClick.RemoveAllListeners();
			treasureUIController.m_treasureIconBtn.OnClick.AddListener(() =>
			{
				if (EventOnTreasureItemClick != null)
				{
					EventOnTreasureItemClick(treasureUIController);
				}
			});
		}
		int num = p1.Count;
		int num2 = 20;
		if (p1.Count >= num2)
		{
			int num3 = num % 4;
			if (num3 != 0)
			{
				num2 = num - num3 + 4;
			}
		}
		for (; num < num2; num++)
		{
			GameObject obj2 = m_treasureItemPool.Fetch().obj;
			obj2.SetParent(m_treasureScrollContent);
			obj2.GetComponent<XYSTreasureCardItemUIController>().SetEmptyItem();
		}
	}

	private void InitTreasureDesTipsUI()
	{
		GameObject p = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/TreasureDescUIPrefab.prefab"), m_margin.transform);
		m_treasureDescUIController = GameObjectUtility.AddControllerToGameObject<XYSTreasureDescUIController>(p);
		m_treasureDescUIController.SetActiveSafely(p2: false);
	}

	private void InitScrollPattern()
	{
		for (int i = 0; i < 8; i++)
		{
			UnityEngine.Object.Instantiate(m_patternImage, m_leftPatternList.transform);
			UnityEngine.Object.Instantiate(m_patternImage, m_rightPatternList.transform);
		}
		for (int j = 0; j < 27; j++)
		{
			UnityEngine.Object.Instantiate(m_piontImage, m_pointList.transform);
		}
	}
}
