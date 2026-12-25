using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeHeroReputationItemUIController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_redMark;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redPointComponent;

	public ScrollItemBaseUIController ScrollItemCtrl
	{
		get
		{
			if (m_scrollItemCtrl == null)
			{
				m_scrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
				m_scrollItemCtrl.Init(this);
			}
			return m_scrollItemCtrl;
		}
	}

	public StaticActor Actor { get; private set; }

	public HomeTravelCharacterInfo HomeCharInfo { get; private set; }

	public event Action<HomeHeroReputationItemUIController> OnActionClick;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void ShowView(StaticActor p1, HomeTravelCharacterInfo p2)
	{
		Actor = p1;
		HomeCharInfo = p2;
		Rarity p3 = p1._0024aGC();
		m_charImage.sprite = AssetUtility.GetSprite(p1._0024Qmd().GetCharacterCircleHeadIconPath(p1._0024JJC()));
		UIUtility.SetCircleRarityImgByCharId(p1.GetCharacterId(), p3, m_rarityImage);
		m_valueText.text = p2.Level.ToString();
		int dailyMission = p2.DailyMission;
		ConfigDataHomeCharacterDailyMissionInfo configDataHomeCharacterDailyMissionInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(dailyMission);
		if (configDataHomeCharacterDailyMissionInfo == null)
		{
			m_panelState.SetToUIStateExtra("Normal");
			Debug.LogError("in HomeHeroReputationItemUIController, confDailyMissionInfo is null ,id is " + dailyMission);
			return;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = p1._0024mLd(configDataHomeCharacterDailyMissionInfo.ID);
		if (iLBStaticActorProcessingAchievement == null)
		{
			m_panelState.SetToUIStateExtra("Normal");
		}
		else
		{
			bool flag = iLBStaticActorProcessingAchievement._0024GLd();
			if (iLBStaticActorProcessingAchievement._0024hLd())
			{
				m_panelState.SetToUIStateExtra("Finish");
			}
			else if (flag && HomeUtility.GetHomeReputationLeftCount() > 0)
			{
				m_panelState.SetToUIStateExtra("CanGet");
			}
			else
			{
				m_panelState.SetToUIStateExtra("Normal");
			}
		}
		UpdateRedPoint();
	}

	private void UpdateRedPoint()
	{
		if (m_redPointComponent != null)
		{
			m_redPointComponent._0024oPb(0, HomeCharInfo.CharacterId.ToString());
			m_redPointComponent._0024nPb();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Button component = m_panelState.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(OnHeadClick);
		}
	}

	private void OnHeadClick()
	{
		if (OnActionClick != null)
		{
			OnActionClick(this);
		}
	}
}
