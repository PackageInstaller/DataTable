using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameDetailDataUICtrl : UIControllerBase
{
	private const int BattleCharCount = 7;

	private readonly List<BotGameDetailDataActorItemUICtrl> m_itemCtrls = new List<BotGameDetailDataActorItemUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailStateCtrl;

	[AutoBind("./Detail/Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/Root/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemTemplate;

	[AutoBind("./Detail/Root/BGImages/BossInfo/BossImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossImage;

	[AutoBind("./Detail/Root/BGImages/BossInfo/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossNameText;

	[AutoBind("./Detail/Root/BGImages/WenDingGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonText;

	[AutoBind("./Detail/Root/BGImages/WinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_winIcon;

	[AutoBind("./Detail/Root/BGImages/LoseIcon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_loseIcon;

	[AutoBind("./Detail/Root/BGImages/WinImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_winImage;

	[AutoBind("./Detail/Root/BGImages/LoseImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_loseImage;

	[AutoBind("./Detail/Root/PlayerGroup/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerRarityImage;

	[AutoBind("./Detail/Root/PlayerGroup/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerCharImage;

	[AutoBind("./Detail/Root/PlayerGroup/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_playerHeadFrameDummy;

	[AutoBind("./Detail/Root/PlayerGroup/CharImage/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerLevelText;

	[AutoBind("./Detail/Root/PlayerGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./Detail/Root/PlayerGroup/CourseNameCardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_namePlateDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Transform parent = m_itemTemplate.transform.parent;
		for (int i = 0; i < 7; i++)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_itemTemplate, parent);
			m_itemCtrls.Add(gameObject.AddPrefabController<BotGameDetailDataActorItemUICtrl>());
		}
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(BotGameBattleResultContext _1)
	{
		if (_1 != null && _1.IsValid)
		{
			UpdateActorList(_1);
			UpdatePlayerInfo(_1);
			UpdateBossInfo(_1.EntryId);
			string format = StringTableId.StringTableId_PeakArenaSeasonNumber.GetString();
			ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_1.EntryId);
			int num = ((configDataBotGameEntryInfo != null && configDataBotGameEntryInfo.DisplaySeasonId > 0) ? configDataBotGameEntryInfo.DisplaySeasonId : _1.EntryId);
			m_seasonText.SetTextSafely(string.Format(format, UIUtility.GetChineseNumbers(num)));
			if (_1.HasBattleResult)
			{
				m_detailStateCtrl.SetToUIStateExtra(_1.IsWin ? "Win" : "Lose", true);
				return;
			}
			m_winIcon.SetActiveSafely(_1: false);
			m_loseIcon.SetActiveSafely(_1: false);
			m_winImage.SetActiveSafely(_1: false);
			m_loseImage.SetActiveSafely(_1: false);
		}
	}

	private void UpdateActorList(BotGameBattleResultContext _1)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (BotGameBattleResultRow sortedRow in _1.SortedRows)
		{
			num = Mathf.Max(num, sortedRow.DisplayInfo.Damage);
			num2 = Mathf.Max(num2, sortedRow.DisplayInfo.BeDamaged);
			num3 = Mathf.Max(num3, sortedRow.DisplayInfo.Heal);
		}
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			m_itemCtrls.get_Item(i).UpdateView((i < _1.SortedRows.Count) ? _1.SortedRows.get_Item(i) : null, num, num2, num3);
		}
	}

	private void UpdatePlayerInfo(BotGameBattleResultContext _1)
	{
		UserSummary userSummary = _1.UserSummary;
		UIUtility.SetPlayerHead(userSummary, m_playerCharImage, m_playerRarityImage, m_playerHeadFrameDummy, _1: false);
		UIUtility.SetPlayerNameplate(m_namePlateDummy, userSummary.EquipTitleId);
		m_playerLevelText.SetTextSafely(userSummary.Level);
		m_playerNameText.SetTextSafely(userSummary.Name);
	}

	private void UpdateBossInfo(int _1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_1);
		if (configDataBotGameEntryInfo != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataBotGameEntryInfo.BossId);
			m_bossNameText.SetTextSafely((configDataCharacterInfo != null) ? configDataCharacterInfo.Name : string.Empty);
			m_bossImage.sprite = AssetUtility.GetSprite(configDataBotGameEntryInfo.BossIconPath);
		}
	}
}
