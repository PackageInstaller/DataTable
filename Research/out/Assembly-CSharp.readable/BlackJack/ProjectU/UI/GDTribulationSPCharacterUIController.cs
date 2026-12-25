using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSPCharacterUIController : UIControllerBase
{
	private GDTribulationSPCharInfo m_spCharInfo;

	private CharacterDialogUIController m_dialogUICtrl;

	private CharacterNameGroupPanel m_namePanelCtrl;

	private List<GDTribulationSPCharacterSkillItemUIController> m_3cSkillItemList = new List<GDTribulationSPCharacterSkillItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./HeroNamePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameGroupObj;

	[AutoBind("./PlayerCurrency/Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spCountText;

	[AutoBind("./PlayerCurrency/Currency2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_usedSpCountText;

	[AutoBind("./PlayerCurrency/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_spButton1;

	[AutoBind("./PlayerCurrency/Currency2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_spButton2;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./PlayerCurrency/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_restButton;

	[AutoBind("./Detail/BaoWuGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeTreasureButton;

	[AutoBind("./Detail/BaoWuGroup/SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectTreasureButton;

	[AutoBind("./Detail/BaoWuGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_treasureNameText;

	[AutoBind("./Detail/BaoWuGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_treasureDescText;

	[AutoBind("./Detail/BaoWuGroup/BgImages/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_treasureImage;

	[AutoBind("./Detail/BaoWuGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_treasureStateCtrl;

	[AutoBind("./Detail/CarrySkillGroup/Currency/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyBuyCostSpText;

	[AutoBind("./Detail/CarrySkillGroup/Currency", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_energyBuyButton;

	[AutoBind("./Detail/CarrySkillGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_jueXueHuaShenButton;

	[AutoBind("./Detail/CarrySkillGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyRoot;

	[AutoBind("./Detail/CarrySkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillRoot;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./Dialog", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dialogObj;

	[AutoBind("./Prefab/SkillItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillObj;

	[AutoBind("./PlayerCurrency/Currency1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spImage1;

	[AutoBind("./PlayerCurrency/Currency2/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spImage2;

	[AutoBind("./Detail/CarrySkillGroup/Currency/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spImage3;

	[AutoBind("./AssembleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipButton;

	[AutoBind("./AssembleButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chuanGongObj;

	public event Action<int, SkillTypeEnum> EventOnSkillItemClick;

	public event Action<int, SkillTypeEnum> EventOnSkillBuyButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_namePanelCtrl = GameObjectUtility.AddControllerToGameObject<CharacterNameGroupPanel>(m_nameGroupObj);
		m_dialogUICtrl = GameObjectUtility.AddControllerToGameObject<CharacterDialogUIController>(m_dialogObj);
		m_heroWrap.Init(m_staticHeroWrap);
		m_heroWrap.actionOnClick = OnActorClick;
		m_3cSkillItemList.Clear();
		GameObjectUtility.AddControllerToGameObject<GDTribulationSPCharacterSkillItemUIController>(m_skillObj);
		foreach (GameObject child in m_skillRoot.GetChildren())
		{
			if (child.name.Contains("SkillDummy"))
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_skillObj, child.transform);
				gameObject.transform.localPosition = Vector3.zero;
				GDTribulationSPCharacterSkillItemUIController gDTribulationSPCharacterSkillItemUIController = GameObjectUtility.AddControllerToGameObject<GDTribulationSPCharacterSkillItemUIController>(gameObject);
				gDTribulationSPCharacterSkillItemUIController.Init();
				gDTribulationSPCharacterSkillItemUIController.EventOnBuyButtonClick += OnSkillBuyButtonClick;
				gDTribulationSPCharacterSkillItemUIController.EventOnSkillButtonClick += OnSkillItemClick;
				m_3cSkillItemList.Add(gDTribulationSPCharacterSkillItemUIController);
			}
		}
		m_skillObj.SetActiveSafely(p2: false);
		if (m_treasureDescText is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_treasureDescText).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1, GDTribulationSPCharInfo p2)
	{
		m_spCharInfo = p2;
		StaticActor staticActor = GameStaticVar.gamePlayer._0024lVD(p1, m_spCharInfo.CharId) as StaticActor;
		UpdateCharacterInfo(staticActor);
		UpdateEnergyAndSpInfo(p1, staticActor);
		UpdateSkillInfo(p1, staticActor);
		UpdateTreasureInfo();
		m_chuanGongObj.SetActiveSafely(staticActor._0024qMD() == StaticActorSourceFromType.ESKongFu);
	}

	public void ShowEnergyUpgradeEffect(int p1, int p2)
	{
		int num = 0;
		foreach (GameObject child in m_energyRoot.GetChildren())
		{
			if (num >= p1 && num < p2)
			{
				child.SetActiveSafely(p2: true);
				Transform transform = child.transform.Find("EffectGroup1");
				if (transform != null)
				{
					ParticleSystem component = transform.GetComponent<ParticleSystem>();
					if (component != null)
					{
						component.SetActiveSafely(p2: true);
						component.Play(withChildren: true);
					}
				}
			}
			num++;
		}
	}

	private void UpdateCharacterInfo(StaticActor p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_spCharInfo.CharId);
		int p2 = configDataCharacterInfo.CharacterShowId;
		if (p1 != null)
		{
			p2 = p1._0024JJC();
		}
		m_heroWrap.SetActor(p2, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow);
		m_heroWrap.SetNormalColor();
		m_heroWrap.Stop(0f);
		m_heroWrap.SetParticleActive(p1: true);
		int characterShowId = configDataCharacterInfo.CharacterShowId;
		characterShowId = p1?._0024JJC() ?? characterShowId;
		m_dialogUICtrl.InitDialog(characterShowId, CharacterDialogUIController.DialogShowState.All, m_heroWrap);
		if (p1 != null)
		{
			m_namePanelCtrl.ShowCharacter(p1);
		}
		else
		{
			m_namePanelCtrl.ShowCharacter(configDataCharacterInfo);
		}
	}

	private void UpdateEnergyAndSpInfo(int p1, StaticActor p2)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		Sprite spItemSprite = GDTribulationMainUtil.GetSpItemSprite(p1);
		m_spImage1.sprite = spItemSprite;
		m_spImage2.sprite = spItemSprite;
		m_spImage3.sprite = spItemSprite;
		m_spCountText.SetTextSafely(GDTribulationSpUtil.GetSpCount(p1));
		m_usedSpCountText.SetTextSafely(GDTribulationSpUtil.GetSPCharacterCostPoint(p1, m_spCharInfo.CharId));
		int num = configDataGDTribulationEntryInfo?.SPCharSetupCfg.SkillPointUpConsumes.Count ?? 0;
		int num2 = p2?._0024NiC() ?? 5;
		int num3 = m_energyRoot.GetChildren().Count();
		bool flag = m_spCharInfo.UpInnerCosts < num && configDataGDTribulationEntryInfo != null && num2 + m_spCharInfo.UpInnerCosts < num3;
		m_energyBuyButton.SetActiveSafely(flag);
		if (flag)
		{
			m_energyBuyCostSpText.SetTextSafely(configDataGDTribulationEntryInfo.SPCharSetupCfg.GetNeedSPPoints(m_spCharInfo.UpInnerCosts + 1));
		}
		int num4 = 0;
		foreach (GameObject child in m_energyRoot.GetChildren())
		{
			if (num4 < num2 + m_spCharInfo.UpInnerCosts)
			{
				child.SetActiveSafely(p2: true);
				Transform transform = child.transform.Find("EffectGroup1");
				if (transform != null)
				{
					transform.SetActiveSafely(p2: false);
				}
			}
			else
			{
				child.SetActiveSafely(p2: false);
			}
			num4++;
		}
	}

	private void UpdateSkillInfo(int p1, StaticActor p2)
	{
		int p3 = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1)?.SPCharSetupCfg.Study3CNeedSp ?? 0;
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(m_spCharInfo.CharId);
		foreach (GDTribulationSPCharacterSkillItemUIController item in m_3cSkillItemList)
		{
			item.SetActiveSafely(p2: false);
		}
		int num = 0;
		foreach (int arcaneSkill in configDataInnerForceCharacterInfo.ArcaneSkills)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(m_spCharInfo.CharId, arcaneSkill);
			if (num < m_3cSkillItemList.Count)
			{
				GDTribulationSPCharacterSkillItemUIController gDTribulationSPCharacterSkillItemUIController = m_3cSkillItemList.get_Item(num);
				gDTribulationSPCharacterSkillItemUIController.SetActiveSafely(p2: true);
				int skill = configDataInnerForceArcaneSkillInfo.Skill2;
				gDTribulationSPCharacterSkillItemUIController.UpdateItem(p4: (p2 != null && (p2._0024IiC().Contains(skill) || p2._0024MiC().Contains(skill))) || m_spCharInfo.Study3CActiveSkillIds.Contains(skill) || m_spCharInfo.Study3CPassiveSkillIds.Contains(skill), p1: p1, p2: skill, p3: SBSectMechanismUIUtil.GetSkillType(skill), p5: p3);
			}
			num++;
		}
	}

	private void UpdateTreasureInfo()
	{
		m_treasureStateCtrl.SetToUIStateExtra((m_spCharInfo.TreasureIdEquiped != 0) ? "Normal" : "None");
		if (m_spCharInfo.TreasureIdEquiped != 0)
		{
			ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(m_spCharInfo.TreasureIdEquiped);
			m_treasureImage.sprite = AssetUtility.GetSprite(configDataGDTribulationTreasureInfo.Icon);
			m_treasureNameText.SetTextSafely(configDataGDTribulationTreasureInfo.TreasureName);
			if (m_treasureDescText is UnderscoreLinkText)
			{
				((UnderscoreLinkText)m_treasureDescText).SetContentText(configDataGDTribulationTreasureInfo.TreasureDesc);
			}
			else
			{
				m_treasureDescText.text = UnderscoreLinkText.ReplaceLink(configDataGDTribulationTreasureInfo.TreasureDesc);
			}
		}
	}

	private void OnSkillItemClick(int p1, SkillTypeEnum p2)
	{
		if (EventOnSkillItemClick != null)
		{
			EventOnSkillItemClick(p1, p2);
		}
	}

	private void OnSkillBuyButtonClick(int p1, SkillTypeEnum p2)
	{
		if (EventOnSkillBuyButtonClick != null)
		{
			EventOnSkillBuyButtonClick(p1, p2);
		}
	}

	private void OnActorClick(FlatActorWrap p1)
	{
		m_dialogUICtrl.IsRight = false;
		m_dialogUICtrl.PlayOneRandomPerformance();
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		UIUtility.OnContentLinkTextClick(p1, p2, m_treasureDescText.gameObject);
	}
}
