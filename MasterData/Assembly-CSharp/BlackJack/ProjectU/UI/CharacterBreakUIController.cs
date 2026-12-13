using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterBreakUIController : UIControllerBase
{
	private CharacterDialogUIController m_dialogUICtrl;

	[AutoBind("./GiftAndPropertyPanel/GiftPanel/AfterGiftInfo/TextScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_afterText;

	[AutoBind("./GiftAndPropertyPanel/GiftPanel/AfterGiftInfo/TextScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_aftScrollRect;

	[AutoBind("./GiftAndPropertyPanel/GiftPanel/BeforeGiftInfo/TextScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_beforeText;

	[AutoBind("./GiftAndPropertyPanel/GiftPanel/BeforeGiftInfo/TextScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_befScrollRect;

	[AutoBind("./GiftAndPropertyPanel/GiftPanel/GiftGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./GiftAndPropertyPanel/GiftPanel/GiftGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Dialog/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dialogText;

	[AutoBind("./Dialog", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dialogButton;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./GiftAndPropertyPanel/PropertyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyObj;

	[AutoBind("./GiftAndPropertyPanel/PropertyPanel/PropertyGroup/AT", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyAtObj;

	[AutoBind("./GiftAndPropertyPanel/PropertyPanel/PropertyGroup/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyHpObj;

	[AutoBind("./GiftAndPropertyPanel/PropertyPanel/PropertyGroup/MG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyMgObj;

	[AutoBind("./GiftAndPropertyPanel/PropertyPanel/PropertyGroup/CR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyCrObj;

	[AutoBind("./GiftAndPropertyPanel/PropertyPanel/PropertyGroup/MD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyMdObj;

	[AutoBind("./GiftAndPropertyPanel/PropertyPanel/PropertyGroup/DF", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyDfObj;

	[AutoBind("./GiftAndPropertyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_showState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./StarControl", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_starCtrlState;

	[AutoBind("./QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_qualityGroup;

	[AutoBind("./QualityGroup/LevelUpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelCtrlState;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public UIProcess CreateShowPanelState(int _1, Rarity _1, bool _1 = false)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess CreateStarUIProcess(int _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_starCtrlState, _1.ToString(), false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess CreateRaraProcess(Rarity _1, bool _1 = false)
	{
		string text = "N";
		if (_1)
		{
			text = _1 switch
			{
				Rarity.Rarity_R => "NtoR", 
				Rarity.Rarity_SR => "RtoSR", 
				Rarity.Rarity_SSR => "SRtoSSR", 
				_ => "NtoR", 
			};
		}
		else
		{
			switch (_1)
			{
			case Rarity.Rarity_None:
			case Rarity.Rarity_N:
				text = "N";
				break;
			case Rarity.Rarity_R:
				text = "R";
				break;
			case Rarity.Rarity_SR:
				text = "SR";
				break;
			case Rarity.Rarity_SSR:
				text = "SSR";
				break;
			}
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_levelCtrlState, text, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(BlackJack.ProjectU.Common.CharacterInfo _1, int _1, List<PropertyShow> _1)
	{
		StaticActor staticActor = m_playerContext.GamePlayer._0024qmD(_1.CharId) as StaticActor;
		int num = _1.CharId;
		if (staticActor != null)
		{
			num = staticActor._0024NIC();
		}
		m_heroWrap.SetActor(num, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow);
		m_showState.SetToUIStateExtra("Gift");
		UpdateTalentInfo(_1, _1);
		UpdateProperty(_1, _1);
		m_dialogUICtrl.InitDialog(num, CharacterDialogUIController.DialogShowState.Break, m_heroWrap);
	}

	private void UpdateTalentInfo(BlackJack.ProjectU.Common.CharacterInfo _1, int _1)
	{
		int talentSkillId = _1.TalentSkillId;
		if (talentSkillId != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(talentSkillId);
			m_nameText.text = ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.NameStrKey);
			m_iconImage.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			m_aftScrollRect.normalizedPosition = Vector2.one;
			m_afterText.SetContentText(ConfigDataUtils._0024MGb(configDataPassiveSkillInfo.DescStrKey));
		}
		m_beforeText.SetContentText("");
		if (_1 != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			m_beforeText.SetContentText(ConfigDataUtils._0024MGb(configDataPassiveSkillInfo2.DescStrKey));
			m_befScrollRect.normalizedPosition = Vector2.one;
		}
	}

	public void UpdateDialog(FlatActorWrap _1 = null)
	{
		m_dialogUICtrl.PlayOneRandomPerformance();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroWrap.Init(m_staticHeroWrap);
		m_heroWrap.actionOnClick = UpdateDialog;
		m_clickButton.onClick.AddListener(OnCloseCb);
		m_dialogUICtrl = GameObjectUtility.AddControllerToGameObject<CharacterDialogUIController>(m_dialogButton.gameObject);
	}

	public void UpdateProperty(BlackJack.ProjectU.Common.CharacterInfo _1, List<PropertyShow> _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		GameObject[] array = new GameObject[6] { m_propertyHpObj, m_propertyAtObj, m_propertyDfObj, m_propertyMgObj, m_propertyMdObj, m_propertyCrObj };
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(_1.CharId);
		int[] array2 = new int[6]
		{
			(int)(long)staticActor._0024zNC(),
			(int)(long)staticActor._0024ZNC(),
			(int)(long)staticActor._0024aoC(),
			(int)(long)staticActor._0024AoC(),
			(int)(long)staticActor._0024boC(),
			(int)(long)staticActor._0024BoC()
		};
		for (int i = 0; i < array.Length; i++)
		{
			UpdateSinleProp(array[i], array2[i], (int)(long)_1.get_Item(i).m_propertyValue, _1.get_Item(i).m_propertyId);
		}
	}

	private void UpdateSinleProp(GameObject _1, int _1, int _1, PropertiesId _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterAttributeUIController , get conf error !");
			return;
		}
		Text component = _1.transform.Find("ValueText").GetComponent<Text>();
		Text component2 = _1.transform.Find("AddValueText").GetComponent<Text>();
		_1.transform.Find("TitleText").GetComponent<Text>().text = ConfigDataUtils._0024MGb(configDataPropertiesInfo.NameStrKey);
		if (_1 == PropertiesId.PropertiesId_CriticalRate_F)
		{
			int num = _1 / 10;
			component.text = $"{num}";
			component2.text = ((_1 - _1) / 10).ToString();
		}
		else
		{
			component.text = _1.ToString();
			component2.text = (_1 - _1).ToString();
		}
	}

	private void OnCloseCb()
	{
		if (m_showState.GetCurrentUIState() != null && m_showState.GetCurrentUIState().StateName == "Gift")
		{
			m_showState.SetToUIStateExtra("Property");
		}
		else if (EventOnClose != null)
		{
			EventOnClose();
		}
	}
}
