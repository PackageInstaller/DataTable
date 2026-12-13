using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistCharacterInfoUIController : UIControllerBase
{
	private BotGameAssistUserInfo m_userInfo;

	private CharacterSingleDetailUIController m_heroDetailCtrl;

	private GameObjectPool<BotGameBetListBadgeSimpleItemUIController> m_badgeItemPool = new GameObjectPool<BotGameBetListBadgeSimpleItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./RightPanel", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroDetailRoot;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBgButton;

	[AutoBind("./LeftPanel/Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_userStateCtrl;

	[AutoBind("./LeftPanel/Item/Detail/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./LeftPanel/Item/HeadGroup/CharBgImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_rarityImage;

	[AutoBind("./LeftPanel/Item/Detail/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameImage;

	[AutoBind("./LeftPanel/Item/Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./LeftPanel/Item/Detail/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./LeftPanel/Item/Detail/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./LeftPanel/Item/Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badgeRoot;

	[AutoBind("./LeftPanel/Item/Detail/ScrollView/Viewport/Content/Badge", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badgeItem;

	[AutoBind("./LeftPanel/Item/Detail/ImageSaiji/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonText;

	[AutoBind("./LeftPanel/Item/Detail/NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_userRankStateCtrl;

	[AutoBind("./LeftPanel/Item/Detail/NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroDetailCtrl = CreateHeroDetail(m_heroDetailRoot);
		GameObjectUtility.AddControllerToGameObject<BotGameBetListBadgeSimpleItemUIController>(m_badgeItem);
		m_badgeItemPool.Setup(m_badgeItem, m_badgeRoot);
		m_badgeItem.SetActiveSafely(_1: false);
	}

	private CharacterSingleDetailUIController CreateHeroDetail(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/RankHeroDetailUIPrefab.prefab"), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		CharacterSingleDetailUIController characterSingleDetailUIController = GameObjectUtility.AddControllerToGameObject<CharacterSingleDetailUIController>(gameObject);
		TweenCGAlpha[] componentsInChildren = characterSingleDetailUIController.m_blackBGButton.GetComponentsInChildren<TweenCGAlpha>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].activeOnPlay = false;
		}
		characterSingleDetailUIController.m_blackBGButton.SetActiveSafely(_1: false);
		return characterSingleDetailUIController;
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
		if (m_heroDetailCtrl != null)
		{
			commonUIStateEffectProcess.AddChild(_1 ? m_heroDetailCtrl.CreateShowPanelState(_1: false) : m_heroDetailCtrl.CreateClosePanelState());
		}
		return commonUIStateEffectProcess;
	}

	public void UpdatePanel(int _1, BotGameAssistUserInfo _1, CharSimpleInfo _1)
	{
		UpdateUserInfo(_1, _1);
		if (_1 != null)
		{
			m_heroDetailCtrl.UpdateView(_1, _1.UserInfoRT.CharacterShowSwitchState, _1: false);
		}
	}

	private void UpdateUserInfo(int _1, BotGameAssistUserInfo _1)
	{
		m_userInfo = _1;
		UserSummary userInfoRT = m_userInfo.UserInfoRT;
		BotGameDisplayInfo displayInfo = m_userInfo.DisplayInfo;
		UIUtility.SetPlayerHead(userInfoRT, m_charImage, m_rarityImage, m_frameImage, _1: false);
		m_nameText.text = userInfoRT.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, userInfoRT.EquipTitleId);
		m_levelText.SetTextSafely(userInfoRT.Level);
		List<int> botGameDisPlayJoinModeSortIdList = BotGameUtility.GetBotGameDisPlayJoinModeSortIdList(displayInfo);
		m_badgeItemPool.Deactive();
		int num = 0;
		foreach (int item in botGameDisPlayJoinModeSortIdList)
		{
			ConfigDataLoader.Instance.GetConfigDataBotGameJoinModeInfo(item);
			List<int> botGameJoinModeInfoRankKeyList = BotGameUtility.GetBotGameJoinModeInfoRankKeyList(displayInfo.JoinModeInfos.get_Item(item));
			for (int i = 0; i < botGameJoinModeInfoRankKeyList.Count; i++)
			{
				if (num >= 16)
				{
					break;
				}
				int botGameJoinModeResId = BotGameUtility.GetBotGameJoinModeResId(item, botGameJoinModeInfoRankKeyList.get_Item(i));
				m_badgeItemPool.Allocate().UpdateItem(botGameJoinModeResId);
				num++;
			}
			if (num >= 16)
			{
				break;
			}
		}
		m_userStateCtrl.SetToUIStateExtra((num > 0) ? "Normal" : "None");
		if (GMManager.Instance != null && GMManager.Instance._0024ZNb())
		{
			BotGameBetListItemUIController.ShowJoinModeInfoToLog(m_userInfo.Rank - 1, userInfoRT, displayInfo);
		}
		m_seasonText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaSeasonNumber), UIUtility.GetChineseNumbers(_1)));
		CommonUIStateController userRankStateCtrl = m_userRankStateCtrl;
		string text;
		if (m_userInfo.Rank == 1)
		{
			text = "one";
		}
		else if (m_userInfo.Rank == 2)
		{
			text = "two";
		}
		else
		{
			text = ((m_userInfo.Rank == 3) ? "three" : "Num");
		}
		userRankStateCtrl.SetToUIStateExtra(text);
		m_rankText.SetTextSafely(m_userInfo.Rank);
	}
}
