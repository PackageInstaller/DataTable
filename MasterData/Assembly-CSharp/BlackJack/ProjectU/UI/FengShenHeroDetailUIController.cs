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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(CharacterShowInfo _1)
	{
		m_panelStateController.SetToUIStateExtra("SelectHero");
		m_charMode = 0;
		UpdateHeroPanelImp(_1);
	}

	public void UpdatePanel(List<CharacterShowInfo> _1, bool _1)
	{
		m_panelStateController.SetToUIStateExtra("HeroDetail");
		m_charMode = 1;
		UpdateHeroList(_1);
		UpdateHeroPanelImp(_1 ? _1.get_Item(0) : ShowInfo);
		UpdateHeroListSelect();
	}

	private void UpdateHeroPanelImp(CharacterShowInfo _1)
	{
		if (_1 != null)
		{
			UpdateSpine(_1);
			UpdateName(_1);
			UpdateDialog(_1);
			UpdateDetail(_1);
			ShowInfo = _1;
		}
	}

	private void ShowSkillDesc(int _1, SkillTypeEnum _1)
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
		commonSkillDescUIControllder.ShowSkillDesc(_1, _1);
	}

	private void ShowBuf(int _1)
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
		commonSkillDescUIControllder.ShowSingleBufDesc(_1);
	}

	private void UpdateName(CharacterShowInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		Rarity rarity = _1.m_info._0024IbC();
		UIUtility.SetRareImg(m_qualityIcon, rarity, _1.m_confInfo.ID);
		UIUtility.SetGameObjectChildrenActive(m_starGroup.gameObject, _1.m_info._0024FbC());
		if (!string.IsNullOrEmpty(_1.m_confInfo.GetCharacterNameImgPath()) && (ShowInfo == null || ShowInfo.m_confInfo != _1.m_confInfo))
		{
			if (m_nameImage.transform.childCount > 0)
			{
				Object.Destroy(m_nameImage.transform.GetChild(0).gameObject);
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(_1.m_confInfo.GetCharacterNameImgPath());
			if ((bool)asset)
			{
				GameObjectInstanteUtil.Instantiate(asset).transform.SetParent(m_nameImage.transform, worldPositionStays: false);
			}
		}
	}

	private void UpdateSpine(CharacterShowInfo _1)
	{
		if (_1 != null)
		{
			bool flag = IsHero(_1);
			FlatActorWrap flatActorWrap = (flag ? m_heroWrap : m_soilderWrap);
			FlatActorWrap flatActorWrap2 = (flag ? m_soilderWrap : m_heroWrap);
			flatActorWrap.SetActor(_1.m_confInfo.CharacterShowId, EFlatActorRootType.FengShen, EFlatActorResourceType.CharacterShow);
			flatActorWrap.SetNormalColor();
			flatActorWrap.Stop(0f);
			flatActorWrap.SetParticleActive(_1: true);
			flatActorWrap2.SetEmpty();
		}
	}

	private bool IsHero(CharacterShowInfo _1)
	{
		if (m_charMode == 0)
		{
			return true;
		}
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null || _1 == null)
		{
			return false;
		}
		if (roundInfo.ChiefId != _1.m_confInfo.ID)
		{
			return roundInfo.AssistId == _1.m_confInfo.ID;
		}
		return true;
	}

	private void UpdateDialog(CharacterShowInfo _1)
	{
		if (_1 != null)
		{
			m_dialogUICtrl.StopPerformace();
			m_dialogUICtrl.InitDialog(_1.m_confInfo.CharacterShowId, CharacterDialogUIController.DialogShowState.OverView, m_heroWrap);
		}
	}

	public void UpdateDetail(CharacterShowInfo _1)
	{
		if (_1 != null)
		{
			m_detailCtrl.UpdateCharacterStatusInfo(_1, (m_charMode != 1) ? CharacterMode.ShowOther : CharacterMode.MyCharacter);
			OverrideLevelInfo(_1);
			ConfigDataFengShenAssistInfo configDataFengShenAssistInfo = ConfigDataLoader.Instance.GetConfigDataFengShenAssistInfo(_1.m_confInfo.ID);
			ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ((configDataFengShenAssistInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(configDataFengShenAssistInfo.TrainingSkill));
			bool flag = configDataFengShenAssistInfo != null;
			m_detailCtrl.m_toggleGroup.SetToUIStateExtra(flag ? "Both" : "Talent");
			m_detailCtrl.m_talentToggle.isOn = true;
			if (configDataFengShenEffectGroupInfo != null)
			{
				m_detailCtrl.m_assistNameText.text = ConfigDataUtils._0024kGb(configDataFengShenEffectGroupInfo.EffectNameStrKey);
				m_detailCtrl.m_assistDescText.text = ConfigDataUtils._0024kGb(configDataFengShenEffectGroupInfo.EffectDescStrKey);
			}
		}
	}

	private void OverrideLevelInfo(CharacterShowInfo _1)
	{
		string format = "{0}<size=30>/{1}</size>";
		int maxLevel = ConfigDataFengShenLevelInfo.GetMaxLevel();
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		int num = roundInfo?.Exp ?? 0;
		int num2 = roundInfo?.TeamLevel ?? maxLevel;
		int num3 = ConfigDataLoader.Instance.GetConfigDataFengShenLevelInfo(num2)?.Exp ?? 0;
		string text = num + " / " + num3;
		float fillAmount = ((num3 > num && num3 > 0) ? ((float)num * 1f / (float)num3) : 0f);
		format = string.Format(format, _1.m_info._0024fbC(), maxLevel);
		m_detailCtrl.m_statusLevel.text = format;
		m_detailCtrl.m_statusExpText.text = text;
		m_detailCtrl.m_statusExpBar.fillAmount = fillAmount;
	}

	private void UpdateHeroList(List<CharacterShowInfo> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			GameObject gameObject = i switch
			{
				1 => m_assistHero, 
				0 => m_initHero, 
				_ => m_soldiers, 
			};
			RefreshHeroHead(i, _1.get_Item(i), gameObject);
		}
		m_charHeadPool.DeactiveFrom(_1.Count);
	}

	private void RefreshHeroHead(int _1, CharacterShowInfo _1, GameObject _1)
	{
		FengShenHeroDetailHeadUIController fengShenHeroDetailHeadUIController = m_charHeadPool.Refresh(_1, out var _2, _1);
		if (_2)
		{
			fengShenHeroDetailHeadUIController.EventOnHeroClick = OnHeroHeadClick;
		}
		fengShenHeroDetailHeadUIController.SetHeroInfo(_1);
	}

	private void OnHeroHeadClick(CharacterShowInfo _1)
	{
		if (_1 != null)
		{
			UpdateHeroPanelImp(_1);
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

	private void OnActorClick(FlatActorWrap _1)
	{
		m_dialogUICtrl.PlayOneRandomPerformance();
	}
}
