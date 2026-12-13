using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameChampionsPlayerInfoUIController : UIControllerBase
{
	private BotGameChampionRedisInfo m_playerInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollCtrl;

	[AutoBind("./BossInfo", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playerButton;

	[AutoBind("./FormationButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_formationButton;

	[AutoBind("./BossInfo/BossImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossImage;

	[AutoBind("./BossInfo/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossName;

	[AutoBind("./CharHeadState/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharHeadState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./CharHeadState/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrameDummy;

	[AutoBind("./LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameTagDunmmy;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TitText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titText;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxDmgText;

	[AutoBind("./ConsecutiveTagImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_consecutiveTag;

	public int ItemIndex => m_scrollCtrl.m_itemIndex;

	public event Action<int> EventOnPlayerCharBtnClick;

	public event Action<BotGameChampionRedisInfo> EventOnFormationBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateItem(BotGameChampionRedisInfo _1, int _1 = 0)
	{
		m_playerInfo = _1;
		ClearConsecutiveTag();
		if (_1 == null)
		{
			m_uiState.SetToUIStateExtra("Empty");
			m_formationButton.SetActiveSafely(_1: false);
			return;
		}
		m_uiState.SetToUIStateExtra("Normal");
		m_formationButton.SetActiveSafely(_1: true);
		m_nameText.SetTextSafely(_1.Name);
		UIUtility.SetPlayerHeadIcon(_1.HeadIcon, m_charImage, m_rarityImage, m_headFrameDummy);
		UIUtility.SetPlayerNameplate(m_nameTagDunmmy, _1.EquipTitleId);
		m_levelText.SetTextSafely(_1.Level);
		m_maxDmgText.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_1.Score));
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(m_playerInfo.EntryId);
		if (configDataBotGameEntryInfo == null)
		{
			Debug.LogError("BotGameChampionsPlayerInfoUIController entryConf is null " + m_playerInfo.EntryId);
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataBotGameEntryInfo.BossId);
		m_bossName.SetTextSafely(configDataCharacterInfo.Name);
		m_bossImage.sprite = AssetUtility.GetSprite(configDataBotGameEntryInfo.BossIconPath);
		int num = ((configDataBotGameEntryInfo.DisplaySeasonId > 0) ? configDataBotGameEntryInfo.DisplaySeasonId : _1.EntryId);
		m_titText.SetTextSafely(string.Format(StringTableId.StringTableId_BotGameSeason.GetString(), UIUtility.GetChineseNumbers(num)));
		UpdateConsecutiveTag(_1);
	}

	private void UpdateConsecutiveTag(int _1)
	{
		if (m_consecutiveTag == null)
		{
			return;
		}
		m_consecutiveTag.SetActiveSafely(_1: false);
		if (_1 >= 2)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>($"Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/ChampionTagPrefab/{_1}TimesChampion.prefab");
			if (!(asset == null))
			{
				m_consecutiveTag.SetActiveSafely(_1: true);
				GameObjectInstanteUtil.Instantiate(asset, m_consecutiveTag);
			}
		}
	}

	private void ClearConsecutiveTag()
	{
		if (!(m_consecutiveTag == null))
		{
			for (int num = m_consecutiveTag.childCount - 1; num >= 0; num--)
			{
				GameObject gameObject = m_consecutiveTag.GetChild(num).gameObject;
				gameObject.SetActiveSafely(_1: false);
				UnityEngine.Object.Destroy(gameObject);
			}
			m_consecutiveTag.SetActiveSafely(_1: false);
		}
	}

	public virtual void Init()
	{
		m_scrollCtrl.Init(this, _1: false);
		m_playerButton.onClick.RemoveListener(OnPlayerCharClickCb);
		m_playerButton.onClick.AddListener(OnPlayerCharClickCb);
		m_formationButton.onClick.RemoveListener(OnFormationBtnClickCb);
		m_formationButton.onClick.AddListener(OnFormationBtnClickCb);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollCtrl = m_scrollCtrl;
		scrollCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollCtrl.EventOnUIItemNeedFill, _1);
	}

	protected void OnPlayerCharClickCb()
	{
		if (m_playerInfo != null)
		{
			ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(m_playerInfo.EntryId);
			if (EventOnPlayerCharBtnClick != null)
			{
				EventOnPlayerCharBtnClick(configDataBotGameEntryInfo.KillEffectId);
			}
		}
	}

	protected void OnFormationBtnClickCb()
	{
		if (m_playerInfo != null)
		{
			EventOnFormationBtnClick?.Invoke(m_playerInfo);
		}
	}
}
