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

	public UIProcess CreateShowPanelState(int p1, Rarity p2, bool p3 = false)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess CreateStarUIProcess(int p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_starCtrlState, p1.ToString(), p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess CreateRaraProcess(Rarity p1, bool p2 = false)
	{
		string p3 = "N";
		if (p2)
		{
			p3 = p1 switch
			{
				Rarity.Rarity_R => "NtoR", 
				Rarity.Rarity_SR => "RtoSR", 
				Rarity.Rarity_SSR => "SRtoSSR", 
				_ => "NtoR", 
			};
		}
		else
		{
			switch (p1)
			{
			case Rarity.Rarity_None:
			case Rarity.Rarity_N:
				p3 = "N";
				break;
			case Rarity.Rarity_R:
				p3 = "R";
				break;
			case Rarity.Rarity_SR:
				p3 = "SR";
				break;
			case Rarity.Rarity_SSR:
				p3 = "SSR";
				break;
			}
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_levelCtrlState, p3, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(BlackJack.ProjectU.Common.CharacterInfo p1, int p2, List<PropertyShow> p3)
	{
		StaticActor staticActor = m_playerContext.GamePlayer._0024snD(p1.CharId) as StaticActor;
		int p4 = p1.CharId;
		if (staticActor != null)
		{
			p4 = staticActor._0024JJC();
		}
		m_heroWrap.SetActor(p4, EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow);
		m_showState.SetToUIStateExtra("Gift");
		UpdateTalentInfo(p1, p2);
		UpdateProperty(p1, p3);
		m_dialogUICtrl.InitDialog(p4, CharacterDialogUIController.DialogShowState.Break, m_heroWrap);
	}

	private void UpdateTalentInfo(BlackJack.ProjectU.Common.CharacterInfo p1, int p2)
	{
		int talentSkillId = p1.TalentSkillId;
		if (talentSkillId != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(talentSkillId);
			m_nameText.text = ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.NameStrKey);
			m_iconImage.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
			m_aftScrollRect.normalizedPosition = Vector2.one;
			m_afterText.SetContentText(ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.DescStrKey));
		}
		m_beforeText.SetContentText("");
		if (p2 != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p2);
			m_beforeText.SetContentText(ConfigDataUtils._0024Shb(configDataPassiveSkillInfo2.DescStrKey));
			m_befScrollRect.normalizedPosition = Vector2.one;
		}
	}

	public void UpdateDialog(FlatActorWrap p1 = null)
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

	public void UpdateProperty(BlackJack.ProjectU.Common.CharacterInfo p1, List<PropertyShow> p2)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		GameObject[] array = new GameObject[6] { m_propertyHpObj, m_propertyAtObj, m_propertyDfObj, m_propertyMgObj, m_propertyMdObj, m_propertyCrObj };
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024snD(p1.CharId);
		int[] array2 = new int[6]
		{
			(int)(long)staticActor._0024XOC(),
			(int)(long)staticActor._0024yOC(),
			(int)(long)staticActor._0024YOC(),
			(int)(long)staticActor._0024zOC(),
			(int)(long)staticActor._0024ZOC(),
			(int)(long)staticActor._0024apC()
		};
		for (int i = 0; i < array.Length; i++)
		{
			UpdateSinleProp(array[i], array2[i], (int)(long)p2.get_Item(i).m_propertyValue, p2.get_Item(i).m_propertyId);
		}
	}

	private void UpdateSinleProp(GameObject p1, int p2, int p3, PropertiesId p4)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p4);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  CharacterAttributeUIController , get conf error !");
			return;
		}
		Text component = p1.transform.Find("ValueText").GetComponent<Text>();
		Text component2 = p1.transform.Find("AddValueText").GetComponent<Text>();
		p1.transform.Find("TitleText").GetComponent<Text>().text = ConfigDataUtils._0024Shb(configDataPropertiesInfo.NameStrKey);
		if (p4 == PropertiesId.PropertiesId_CriticalRate_F)
		{
			int num = p3 / 10;
			component.text = $"{num}";
			component2.text = ((p2 - p3) / 10).ToString();
		}
		else
		{
			component.text = p3.ToString();
			component2.text = (p2 - p3).ToString();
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
