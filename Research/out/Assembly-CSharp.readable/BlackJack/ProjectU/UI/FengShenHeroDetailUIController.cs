using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenHeroDetailUIController : UIControllerBase
{
	public CharacterDialogUIController m_dialogUICtrl;

	public CharacterDetailUIController m_detailCtrl;

	private List<CharacterShowInfo> m_showList;

	private int m_charMode;

	private GameObjectPool<FengShenHeroDetailHeadUIController> m_charHeadPool = new GameObjectPool<FengShenHeroDetailHeadUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./PanelState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharSoilder", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_soilderWrap;

	[AutoBind("./Dialog", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialog;

	[AutoBind("./SkillDetailPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDetailPanel;

	[AutoBind("./HeroGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_initHero;

	[AutoBind("./HeroGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_assistHero;

	[AutoBind("./HeroGroup/ItemScrollView/Viewport/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soldiers;

	[AutoBind("./Prefab/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headPrefab;

	[AutoBind("./Margin/HeroNamePanel/NameTextDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameImage;

	[AutoBind("./Margin/HeroNamePanel/QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityIcon;

	[AutoBind("./Margin/HeroNamePanel/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./Margin/HeroDetailPanel/StatePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailTrans;

	public CharacterShowInfo ShowInfo { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroWrap.Init(null);
		m_heroWrap.actionOnClick = OnActorClick;
		m_soilderWrap.Init(null);
		m_dialogUICtrl = GameObjectUtility.AddControllerToGameObject<CharacterDialogUIController>(m_dialog);
		m_detailCtrl = GameObjectUtility.AddControllerToGameObject<CharacterDetailUIController>(m_detailTrans);
		m_detailCtrl.EventOnBufLinkCb += ShowBuf;
		m_detailCtrl.EventOnShowSkillDesc += ShowSkillDesc;
		m_charHeadPool.Setup(m_headPrefab, m_initHero.transform.parent.gameObject);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(CharacterShowInfo p1)
	{
		m_panelStateController.SetToUIStateExtra("SelectHero");
		m_charMode = 0;
		UpdateHeroPanelImp(p1);
	}

	public void UpdatePanel(List<CharacterShowInfo> p1, bool p2)
	{
		m_panelStateController.SetToUIStateExtra("HeroDetail");
		m_charMode = 1;
		UpdateHeroList(p1);
		UpdateHeroPanelImp(p2 ? p1.get_Item(0) : ShowInfo);
		UpdateHeroListSelect();
	}

	private void UpdateHeroPanelImp(CharacterShowInfo p1)
	{
		if (p1 != null)
		{
			UpdateSpine(p1);
			UpdateName(p1);
			UpdateDialog(p1);
			UpdateDetail(p1);
			ShowInfo = p1;
		}
	}

	private void ShowSkillDesc(int p1, SkillTypeEnum p2)
	{
		CommonSkillDescUIControllder commonSkillDescUIControllder = null;
		for (int i = 0; i < m_skillDetailPanel.transform.childCount; i++)
		{
			commonSkillDescUIControllder = m_skillDetailPanel.transform.GetChild(i).GetComponent<CommonSkillDescUIControllder>();
			if (commonSkillDescUIControllder != null)
			{
				break;
			}
		}
		if (commonSkillDescUIControllder == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath));
			commonSkillDescUIControllder = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
			gameObject.transform.SetParent(m_skillDetailPanel.transform, worldPositionStays: false);
		}
		commonSkillDescUIControllder.ShowSkillDesc(p1, p2);
	}

	private void ShowBuf(int p1)
	{
		CommonSkillDescUIControllder commonSkillDescUIControllder = null;
		for (int i = 0; i < m_skillDetailPanel.transform.childCount; i++)
		{
			commonSkillDescUIControllder = m_skillDetailPanel.transform.GetChild(i).GetComponent<CommonSkillDescUIControllder>();
			if (commonSkillDescUIControllder != null)
			{
				break;
			}
		}
		if (commonSkillDescUIControllder == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath));
			commonSkillDescUIControllder = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
			gameObject.transform.SetParent(m_skillDetailPanel.transform, worldPositionStays: false);
		}
		commonSkillDescUIControllder.ShowSingleBufDesc(p1);
	}

	private void UpdateName(CharacterShowInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		Rarity p2 = p1.m_info._0024aGC();
		UIUtility.SetRareImg(m_qualityIcon, p2, p1.m_confInfo.ID);
		UIUtility.SetGameObjectChildrenActive(m_starGroup.gameObject, p1.m_info._0024xgC());
		if (!string.IsNullOrEmpty(p1.m_confInfo.GetCharacterNameImgPath()) && (ShowInfo == null || ShowInfo.m_confInfo != p1.m_confInfo))
		{
			if (m_nameImage.transform.childCount > 0)
			{
				Object.Destroy(m_nameImage.transform.GetChild(0).gameObject);
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(p1.m_confInfo.GetCharacterNameImgPath());
			if ((bool)asset)
			{
				GameObjectInstanteUtil.Instantiate(asset).transform.SetParent(m_nameImage.transform, worldPositionStays: false);
			}
		}
	}

	private void UpdateSpine(CharacterShowInfo p1)
	{
		if (p1 != null)
		{
			bool flag = IsHero(p1);
			FlatActorWrap flatActorWrap = (flag ? m_heroWrap : m_soilderWrap);
			FlatActorWrap flatActorWrap2 = (flag ? m_soilderWrap : m_heroWrap);
			flatActorWrap.SetActor(p1.m_confInfo.CharacterShowId, EFlatActorRootType.FengShen, EFlatActorResourceType.CharacterShow);
			flatActorWrap.SetNormalColor();
			flatActorWrap.Stop(0f);
			flatActorWrap.SetParticleActive(p1: true);
			flatActorWrap2.SetEmpty();
		}
	}

	private bool IsHero(CharacterShowInfo p1)
	{
		if (m_charMode == 0)
		{
			return true;
		}
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null || p1 == null)
		{
			return false;
		}
		if (roundInfo.ChiefId != p1.m_confInfo.ID)
		{
			return roundInfo.AssistId == p1.m_confInfo.ID;
		}
		return true;
	}

	private void UpdateDialog(CharacterShowInfo p1)
	{
		if (p1 != null)
		{
			m_dialogUICtrl.StopPerformace();
			m_dialogUICtrl.InitDialog(p1.m_confInfo.CharacterShowId, CharacterDialogUIController.DialogShowState.OverView, m_heroWrap);
		}
	}

	public void UpdateDetail(CharacterShowInfo p1)
	{
		if (p1 != null)
		{
			m_detailCtrl.UpdateCharacterStatusInfo(p1, (m_charMode != 1) ? CharacterMode.ShowOther : CharacterMode.MyCharacter);
			OverrideLevelInfo(p1);
			ConfigDataFengShenAssistInfo configDataFengShenAssistInfo = ConfigDataLoader.Instance.GetConfigDataFengShenAssistInfo(p1.m_confInfo.ID);
			ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ((configDataFengShenAssistInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(configDataFengShenAssistInfo.TrainingSkill));
			bool flag = configDataFengShenAssistInfo != null;
			m_detailCtrl.m_toggleGroup.SetToUIStateExtra(flag ? "Both" : "Talent");
			m_detailCtrl.m_talentToggle.isOn = true;
			if (configDataFengShenEffectGroupInfo != null)
			{
				m_detailCtrl.m_assistNameText.text = ConfigDataUtils._0024Shb(configDataFengShenEffectGroupInfo.EffectNameStrKey);
				m_detailCtrl.m_assistDescText.text = ConfigDataUtils._0024Shb(configDataFengShenEffectGroupInfo.EffectDescStrKey);
			}
		}
	}

	private void OverrideLevelInfo(CharacterShowInfo p1)
	{
		string format = "{0}<size=30>/{1}</size>";
		int maxLevel = ConfigDataFengShenLevelInfo.GetMaxLevel();
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		int num = roundInfo?.Exp ?? 0;
		int p2 = roundInfo?.TeamLevel ?? maxLevel;
		int num2 = ConfigDataLoader.Instance.GetConfigDataFengShenLevelInfo(p2)?.Exp ?? 0;
		string text = num + " / " + num2;
		float fillAmount = ((num2 > num && num2 > 0) ? ((float)num * 1f / (float)num2) : 0f);
		format = string.Format(format, p1.m_info._0024WgC(), maxLevel);
		m_detailCtrl.m_statusLevel.text = format;
		m_detailCtrl.m_statusExpText.text = text;
		m_detailCtrl.m_statusExpBar.fillAmount = fillAmount;
	}

	private void UpdateHeroList(List<CharacterShowInfo> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			GameObject p2 = i switch
			{
				1 => m_assistHero, 
				0 => m_initHero, 
				_ => m_soldiers, 
			};
			RefreshHeroHead(i, p1.get_Item(i), p2);
		}
		m_charHeadPool.DeactiveFrom(p1.Count);
	}

	private void RefreshHeroHead(int p1, CharacterShowInfo p2, GameObject p3)
	{
		FengShenHeroDetailHeadUIController fengShenHeroDetailHeadUIController = m_charHeadPool.Refresh(p1, out var p4, p3);
		if (p4)
		{
			fengShenHeroDetailHeadUIController.EventOnHeroClick = OnHeroHeadClick;
		}
		fengShenHeroDetailHeadUIController.SetHeroInfo(p2);
	}

	private void OnHeroHeadClick(CharacterShowInfo p1)
	{
		if (p1 != null)
		{
			UpdateHeroPanelImp(p1);
			UpdateHeroListSelect();
		}
	}

	private void UpdateHeroListSelect()
	{
		List<FengShenHeroDetailHeadUIController> list = m_charHeadPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).SelectHeroInfo(ShowInfo);
		}
	}

	private void OnActorClick(FlatActorWrap p1)
	{
		m_dialogUICtrl.PlayOneRandomPerformance();
	}
}
