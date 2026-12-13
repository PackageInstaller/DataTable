using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class HomeDailyUIController : UIControllerBase
{
	public enum HomeDiaryUIMode
	{
		Diary,
		Gift
	}

	private int m_preLevel;

	private float m_prePercent;

	private Coroutine m_coroutine;

	public HomeDiaryUIMode m_uiMode;

	private int m_charId;

	private StaticActor m_staticActor;

	private TravelHomeBuilding m_homeBuilding;

	private HomeGiftType m_giftType;

	public HomeDailyInternalUIController m_dailyCtrl;

	public HomeHeroGiftInternalUIController m_giftCtrl;

	public CharacterDialogUIController m_dialogCtrl;

	private StateToggleGroup m_sortToggle = new StateToggleGroup();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/ToggleGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_item1;

	[AutoBind("./Detail/ToggleGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_item2;

	[AutoBind("./Detail/Progress/ProgressBroup/ProgressBarBase", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_progressBarBase;

	[AutoBind("./Detail/Progress/ProgressBroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./Detail/Progress/TextNUM1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNUM1;

	[AutoBind("./Detail/Progress/TextNUM2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNUM2;

	[AutoBind("./Detail/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/Fun", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fun;

	[AutoBind("./Detail/Fun/Specialty1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_specialty1;

	[AutoBind("./Detail/Fun/Specialty2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_specialty2;

	[AutoBind("./Detail/ArrowGroup/ImageRight", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_imageRight;

	[AutoBind("./Detail/ArrowGroup/ImageLeft", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_imageLeft;

	[AutoBind("./CharDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_charDummy;

	[AutoBind("./CharDummy/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_charImg;

	[AutoBind("./Detail/Detail1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail1;

	[AutoBind("./Detail/Detail2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail2;

	[AutoBind("./Detail/None", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_none;

	[AutoBind("./Detail/Dialog", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dialog;

	[AutoBind("./Detail/Dialog/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dialogText;

	[AutoBind("./Detail/Dialog/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_redMark;

	[AutoBind("./Detail/Dialog2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialog2;

	public HomeTravelCharacterInfo HomeCharInfo { get; private set; }

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "ShowNone", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateCloseProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1, HomeDiaryUIMode _1 = HomeDiaryUIMode.Diary, HomeGiftType _1 = HomeGiftType.HomeGiftType_None)
	{
		m_charId = _1;
		m_staticActor = GameStaticVar.gamePlayer._0024ahD(_1) as StaticActor;
		m_homeBuilding = GameStaticVar.gamePlayer._0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeCharInfo = m_homeBuilding.GetCharacterInfo(m_charId);
		m_giftType = _1;
		m_giftCtrl.SetQuenchBtnUp();
		ShowActor();
		UpdateTitle();
		ChgUIMode(_1);
		UpdateToggle();
		UpdateDlg();
	}

	public void UpdateAftExpAdd()
	{
		UpdateBasicInfo();
		float curPercent = GetCurPercent();
		if (m_coroutine != null)
		{
			StopCoroutine(m_coroutine);
		}
		int num = HomeCharInfo.Level - m_preLevel;
		num = ((num < 5) ? num : 5);
		m_coroutine = StartCoroutine(UIUtility.AddProgressBar(m_progressBar, m_prePercent, curPercent, num, 0.15f, ShowLevelUpEff));
		m_prePercent = curPercent;
		m_preLevel = HomeCharInfo.Level;
		ChgUIMode(m_uiMode);
	}

	public void UpdateDialog(int _1)
	{
		int _2 = 0;
		if (!(m_dialogCtrl != null) || GameStaticVar.gamePlayer._0024zVD(m_charId, out _2) || !m_dialogCtrl.CanPlay)
		{
			return;
		}
		if (m_dialogCtrl != null && m_dialogCtrl.CanPlay)
		{
			ConfigDataHomeCharacterGiveGiftInfo configDataHomeCharacterGiveGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(m_charId);
			if (configDataHomeCharacterGiveGiftInfo != null)
			{
				CharacterDialogUIController.DialogShowState dialogShowState;
				if (configDataHomeCharacterGiveGiftInfo.LoveList.Contains(_1))
				{
					dialogShowState = CharacterDialogUIController.DialogShowState.HomeDailyLike;
				}
				else
				{
					dialogShowState = ((!configDataHomeCharacterGiveGiftInfo.DisagreeableList.Contains(_1)) ? CharacterDialogUIController.DialogShowState.HomeDailyNormal : CharacterDialogUIController.DialogShowState.HomeDailyDislike);
				}
				m_dialogCtrl.InitDialog(m_charId, dialogShowState, m_charDummy);
				float num = m_dialogCtrl.PlayOneRandomPerformance();
				Singleton<TimerManager>.Instance.Start(num, () =>
				{
					UpdateDlg();
				});
			}
		}
		else if (m_dialogCtrl == null || (m_dialogCtrl != null && m_dialogCtrl.CanPlay))
		{
			UpdateDlg();
		}
	}

	private void ShowLevelUpEff()
	{
		m_progressBarBase.SetActiveSafely(_1: true);
		Singleton<TimerManager>.Instance.Start(0.5f, () =>
		{
			m_progressBarBase.SetActiveSafely(_1: false);
		});
	}

	public void CleanCache()
	{
		m_uiMode = HomeDiaryUIMode.Diary;
		if (m_coroutine != null)
		{
			StopCoroutine(m_coroutine);
		}
		m_dailyCtrl.CleanCache();
		m_giftCtrl.CleanCache();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sortToggle.actionOnSelectionChanged = ActionOnModeChanged;
		m_sortToggle._0024qSb(m_item1);
		m_sortToggle._0024qSb(m_item2);
		m_charDummy.Init(m_charImg);
		m_dailyCtrl = GameObjectUtility.AddControllerToGameObject<HomeDailyInternalUIController>(m_detail1);
		m_giftCtrl = GameObjectUtility.AddControllerToGameObject<HomeHeroGiftInternalUIController>(m_detail2);
		m_dialogCtrl = GameObjectUtility.AddControllerToGameObject<CharacterDialogUIController>(m_dialog2);
	}

	private void ChgUIMode(HomeDiaryUIMode _1)
	{
		m_detail1.SetActiveSafely(_1: false);
		m_detail2.SetActiveSafely(_1: false);
		m_none.SetActiveSafely(_1: false);
		m_uiMode = _1;
		if (m_uiMode == HomeDiaryUIMode.Diary)
		{
			UpdateDailyMission();
		}
		else
		{
			UpdateGift();
		}
	}

	private void UpdateTitle()
	{
		UpdateBasicInfo();
		m_prePercent = GetCurPercent();
		m_progressBar.fillAmount = m_prePercent;
		m_preLevel = HomeCharInfo.Level;
		m_specialty1.SetActiveSafely(_1: false);
		m_specialty2.SetActiveSafely(_1: false);
		ConfigDataHomeTravelCharacterInfo configDataHomeTravelCharacterInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterInfo(m_charId);
		int num = 0;
		if (configDataHomeTravelCharacterInfo == null)
		{
			return;
		}
		foreach (HomeTravelCharacterTagType tag in configDataHomeTravelCharacterInfo.Tags)
		{
			ConfigDataHomeTravelCharacterTagTextInfo configDataHomeTravelCharacterTagTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterTagTextInfo((int)tag);
			if (configDataHomeTravelCharacterTagTextInfo != null && configDataHomeTravelCharacterTagTextInfo.Visibility)
			{
				if (num == 0)
				{
					SetFunSpecial(configDataHomeTravelCharacterTagTextInfo, m_specialty1.gameObject);
				}
				if (num == 1)
				{
					SetFunSpecial(configDataHomeTravelCharacterTagTextInfo, m_specialty2.gameObject);
				}
				num++;
			}
		}
	}

	private void UpdateBasicInfo()
	{
		m_nameText.text = ConfigDataUtils._0024kGb(m_staticActor._0024mGd().NameStrKey);
		m_textNUM1.text = HomeCharInfo.Level + "/" + ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCharacterLevelInfo().Count;
		m_textNUM2.text = HomeCharInfo.Exp + "/" + HomeCharInfo.GetNextLevelNeedExp();
	}

	private float GetCurPercent()
	{
		float num = 1f;
		if (HomeCharInfo.GetNextLevelNeedExp() == 0)
		{
			return 0f;
		}
		return (float)HomeCharInfo.Exp / (float)HomeCharInfo.GetNextLevelNeedExp();
	}

	private void SetFunSpecial(ConfigDataHomeTravelCharacterTagTextInfo _1, GameObject _1)
	{
		_1.SetActiveSafely(_1: true);
		UIUtility.FindChildComponent<Text>(_1, "Text", _1: false).text = _1.Text;
	}

	public void UpdateToggle()
	{
		m_sortToggle._0024OSb((m_uiMode == HomeDiaryUIMode.Diary) ? m_item1 : m_item2, true, false);
	}

	private void ShowActor()
	{
		m_charDummy.SetActor(m_staticActor._0024ReC(), EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow);
		m_charDummy.SetNormalColor();
		m_charDummy.Stop(0f);
	}

	private void UpdateDlg()
	{
		bool flag = GameStaticVar.gamePlayer._0024zVD(m_charId, out var _);
		m_dialog.SetActiveSafely(flag);
		m_dialogText.text = "";
		ConfigDataHomeCharacterGiveGiftInfo configDataHomeCharacterGiveGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(m_charId);
		if (configDataHomeCharacterGiveGiftInfo != null)
		{
			m_dialogText.text = configDataHomeCharacterGiveGiftInfo.LevelRewardsDesc;
		}
	}

	private void ActionOnModeChanged(ToggleStateBtnUIController _1)
	{
		HomeDiaryUIMode homeDiaryUIMode = HomeDiaryUIMode.Diary;
		if (_1 == m_item1)
		{
			homeDiaryUIMode = HomeDiaryUIMode.Diary;
		}
		else if (_1 == m_item2)
		{
			homeDiaryUIMode = HomeDiaryUIMode.Gift;
		}
		if (homeDiaryUIMode != m_uiMode)
		{
			ChgUIMode(homeDiaryUIMode);
		}
	}

	private void UpdateDailyMission()
	{
		int dailyMission = HomeCharInfo.DailyMission;
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = m_staticActor._0024Hgd(dailyMission);
		if (iLBStaticActorProcessingAchievement == null || (iLBStaticActorProcessingAchievement._0024cgd() && iLBStaticActorProcessingAchievement._0024Cgd()) || HomeUtility.GetHomeReputationLeftCount() <= 0)
		{
			m_none.SetActiveSafely(_1: true);
			return;
		}
		m_detail1.SetActiveSafely(_1: true);
		m_dailyCtrl.ShowView(m_staticActor, HomeCharInfo);
	}

	private void UpdateGift()
	{
		m_detail2.SetActiveSafely(_1: true);
		m_giftCtrl.ShowView(m_staticActor, HomeCharInfo, m_giftType);
		m_giftType = HomeGiftType.HomeGiftType_None;
	}
}
