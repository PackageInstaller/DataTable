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
		m_skillObj.SetActiveSafely(_1: false);
		if (m_treasureDescText is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_treasureDescText).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, GDTribulationSPCharInfo _1)
	{
		m_spCharInfo = _1;
		StaticActor staticActor = GameStaticVar.gamePlayer._0024jUD(_1, m_spCharInfo.CharId) as StaticActor;
		UpdateCharacterInfo(staticActor);
		UpdateEnergyAndSpInfo(_1, staticActor);
		UpdateSkillInfo(_1, staticActor);
		UpdateTreasureInfo();
		m_chuanGongObj.SetActiveSafely(staticActor._0024oLD() == StaticActorSourceFromType.ESKongFu);
	}

	public void ShowEnergyUpgradeEffect(int _1, int _1)
	{
		int num = 0;
		foreach (GameObject child in m_energyRoot.GetChildren())
		{
			if (num >= _1 && num < _1)
			{
				child.SetActiveSafely(_1: true);
				Transform transform = child.transform.Find("EffectGroup1");
				if (transform != null)
				{
					ParticleSystem component = transform.GetComponent<ParticleSystem>();
					if (component != null)
					{
						component.SetActiveSafely(_1: true);
						component.Play(withChildren: true);
					}
				}
			}
			num++;
		}
	}

	private void UpdateCharacterInfo(StaticActor _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_spCharInfo.CharId);
		int num = configDataCharacterInfo.CharacterShowId;
		if (_1 != null)
		{
			num = _1._0024NIC();
		}
		m_heroWrap.SetActor(num, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow);
		m_heroWrap.SetNormalColor();
		m_heroWrap.Stop(0f);
		m_heroWrap.SetParticleActive(_1: true);
		int characterShowId = configDataCharacterInfo.CharacterShowId;
		characterShowId = _1?._0024NIC() ?? characterShowId;
		m_dialogUICtrl.InitDialog(characterShowId, CharacterDialogUIController.DialogShowState.All, m_heroWrap);
		if (_1 != null)
		{
			m_namePanelCtrl.ShowCharacter(_1);
		}
		else
		{
			m_namePanelCtrl.ShowCharacter(configDataCharacterInfo);
		}
	}

	private void UpdateEnergyAndSpInfo(int _1, StaticActor _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		Sprite spItemSprite = GDTribulationMainUtil.GetSpItemSprite(_1);
		m_spImage1.sprite = spItemSprite;
		m_spImage2.sprite = spItemSprite;
		m_spImage3.sprite = spItemSprite;
		m_spCountText.SetTextSafely(GDTribulationSpUtil.GetSpCount(_1));
		m_usedSpCountText.SetTextSafely(GDTribulationSpUtil.GetSPCharacterCostPoint(_1, m_spCharInfo.CharId));
		int num = configDataGDTribulationEntryInfo?.SPCharSetupCfg.SkillPointUpConsumes.Count ?? 0;
		int num2 = _1?._0024RhC() ?? 5;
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
				child.SetActiveSafely(_1: true);
				Transform transform = child.transform.Find("EffectGroup1");
				if (transform != null)
				{
					transform.SetActiveSafely(_1: false);
				}
			}
			else
			{
				child.SetActiveSafely(_1: false);
			}
			num4++;
		}
	}

	private void UpdateSkillInfo(int _1, StaticActor _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1)?.SPCharSetupCfg.Study3CNeedSp ?? 0;
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(m_spCharInfo.CharId);
		foreach (GDTribulationSPCharacterSkillItemUIController item in m_3cSkillItemList)
		{
			item.SetActiveSafely(_1: false);
		}
		int num2 = 0;
		foreach (int arcaneSkill in configDataInnerForceCharacterInfo.ArcaneSkills)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(m_spCharInfo.CharId, arcaneSkill);
			if (num2 < m_3cSkillItemList.Count)
			{
				GDTribulationSPCharacterSkillItemUIController gDTribulationSPCharacterSkillItemUIController = m_3cSkillItemList.get_Item(num2);
				gDTribulationSPCharacterSkillItemUIController.SetActiveSafely(_1: true);
				int skill = configDataInnerForceArcaneSkillInfo.Skill2;
				bool flag = (_1 != null && (_1._0024MhC().Contains(skill) || _1._0024QhC().Contains(skill))) || m_spCharInfo.Study3CActiveSkillIds.Contains(skill) || m_spCharInfo.Study3CPassiveSkillIds.Contains(skill);
				gDTribulationSPCharacterSkillItemUIController.UpdateItem(_1, skill, SBSectMechanismUIUtil.GetSkillType(skill), flag, num);
			}
			num2++;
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

	private void OnSkillItemClick(int _1, SkillTypeEnum _1)
	{
		if (EventOnSkillItemClick != null)
		{
			EventOnSkillItemClick(_1, _1);
		}
	}

	private void OnSkillBuyButtonClick(int _1, SkillTypeEnum _1)
	{
		if (EventOnSkillBuyButtonClick != null)
		{
			EventOnSkillBuyButtonClick(_1, _1);
		}
	}

	private void OnActorClick(FlatActorWrap _1)
	{
		m_dialogUICtrl.IsRight = false;
		m_dialogUICtrl.PlayOneRandomPerformance();
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		UIUtility.OnContentLinkTextClick(_1, _1, m_treasureDescText.gameObject);
	}
}
