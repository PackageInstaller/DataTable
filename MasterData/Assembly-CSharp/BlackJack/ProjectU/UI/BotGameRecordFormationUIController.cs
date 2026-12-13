using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameRecordFormationUIController : UIControllerBase
{
	private UserSummary m_userSummary;

	private BotGameDisplayInfo m_displayInfo;

	private RankingListPlayerInfo m_rankInfo;

	private List<KeyValuePair<int, int>> m_joinModeIdList;

	private BotGameFormationNameGroupUIController m_nameGroupCtrl;

	private const string ItemPoolName = "ItemPool";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/GuanKanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recordViewButton;

	[AutoBind("./Root/GuanKanButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_recordViewStateCtrl;

	[AutoBind("./Root/DataButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dataButton;

	[AutoBind("./Root/LowerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_joinModeStateCtrl;

	[AutoBind("./Root/LowerGroup/HeroHead/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./HeadGroup/CharBgImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_rarityImage;

	[AutoBind("./Root/LowerGroup/HeroHead/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameImage;

	[AutoBind("./Root/LowerGroup/HeroHead/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Root/LowerGroup/HeroHead/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Root/LowerGroup/HeroHead/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./Root/LowerGroup/HeroHead/Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_botText;

	[AutoBind("./Root/LowerGroup/HeroHead/Force", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_botRoot;

	[AutoBind("./Root/LowerGroup/HeroHead/TotalCombatPower/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_damageText;

	[AutoBind("./Root/LowerGroup/DownGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_scrollView;

	[AutoBind("./Root/LowerGroup/DownGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Root/LowerGroup/DownGroup/ScrollView/Viewport/Prefab/Badge", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_badgeItemObj;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameRoot;

	[AutoBind("./Root/LowerGroup/PaiMing/NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankStateCtrl;

	[AutoBind("./Root/LowerGroup/PaiMing/NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_nameGroupCtrl = BotGameFormationNameGroupUIController.CreatePrefab(m_nameRoot.transform);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_badgeItemObj);
		GameObjectUtility.AddControllerToGameObject<BotGameBetListBadgeItemUIController>(m_badgeItemObj);
		m_easyObjectPool.GetPoolInfoByName("ItemPool").prefab = m_badgeItemObj;
		m_badgeItemObj.SetActiveSafely(_1: false);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("ItemPool" != _1))
		{
			BotGameBetListBadgeItemUIController component = _1.GetComponent<BotGameBetListBadgeItemUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemNeedFill);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, UserSummary _1, BotGameDisplayInfo _1, RankingListPlayerInfo _1, List<KeyValuePair<int, int>> _1, int _1, BotGameSeasonStage _1, BotGameRecordFormationUITask.UIMode _1, bool _1)
	{
		m_userSummary = _1;
		m_displayInfo = _1;
		m_rankInfo = _1;
		m_joinModeIdList = _1;
		UIUtility.SetPlayerHead(_1, m_charImage, m_rarityImage, m_frameImage, _1: false);
		m_nameText.text = _1.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, _1.EquipTitleId);
		m_levelText.SetTextSafely(_1.Level);
		m_botRoot.SetActiveSafely(_1 > 0);
		m_botText.SetTextSafely(_1);
		m_nameGroupCtrl.UpdatePanel(_1.FormationPosInfos);
		m_scrollView.totalCount = m_joinModeIdList.Count;
		m_scrollView.RefillCells();
		m_joinModeStateCtrl.SetToUIStateExtra((m_joinModeIdList.Count == 0) ? "Empty" : "Normal");
		CommonUIStateController rankStateCtrl = m_rankStateCtrl;
		string text;
		if (_1 != 0)
		{
			if (_1 == 1)
			{
				text = "two";
			}
			else if (_1 == 2)
			{
				text = "three";
			}
			else
			{
				text = ((_1 > 0) ? "Num" : "selfnothing");
			}
		}
		else
		{
			text = "one";
		}
		rankStateCtrl.SetToUIStateExtra(text);
		m_rankText.SetTextSafely(_1 + 1);
		m_damageText.SetTextSafely((m_rankInfo != null) ? SoulAbyssUtility.GetFormatDamageNum(m_rankInfo.Score) : "--");
		m_recordViewStateCtrl.SetToUIStateExtra((_1 >= BotGameSeasonStage.RewardStage) ? "Normal" : "Gray");
		m_recordViewButton.SetActiveSafely(_1 == BotGameRecordFormationUITask.UIMode.Normal);
		m_dataButton.SetActiveSafely(_1);
	}

	protected virtual void OnItemNeedFill(UIControllerBase _1)
	{
		BotGameBetListBadgeItemUIController botGameBetListBadgeItemUIController = _1 as BotGameBetListBadgeItemUIController;
		if (!(botGameBetListBadgeItemUIController == null))
		{
			KeyValuePair<int, int> keyValuePair = m_joinModeIdList.get_Item(botGameBetListBadgeItemUIController.ItemIndex);
			int num = m_displayInfo.JoinModeInfos.get_Item(keyValuePair.Key).P0Rank.get_Item(keyValuePair.Value);
			botGameBetListBadgeItemUIController.UpdateItem(keyValuePair.Key, keyValuePair.Value, num, BotGameUtility.GetBotGameJoinModeResId(keyValuePair.Key, keyValuePair.Value));
		}
	}
}
