using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleMainRankItemUIController : UIControllerBase
{
	private RankingListPlayerInfo m_playerInfo;

	private RankingListType m_rankType;

	private int m_param;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailButton;

	[AutoBind("./Item/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroButton;

	[AutoBind("./Item/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./Item/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./Item/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_frameImage;

	[AutoBind("./Item/CharImage/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Item/NameTextState/NameTextSelf", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Item/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Item/DamageValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./Item/DamageTitText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recordText;

	public RankingListType RankType => m_rankType;

	public int Param => m_param;

	public event Action<RankingListType, int> EventOnDetailButtonClick;

	public event Action<UserSummary> EventOnStrongCharBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_detailButton.onClick.RemoveListener(OnDetailButtonClick);
		m_detailButton.onClick.AddListener(OnDetailButtonClick);
		m_heroButton.onClick.RemoveListener(OnPlayerStrongCharClickCb);
		m_heroButton.onClick.AddListener(OnPlayerStrongCharClickCb);
	}

	public void InitItem(RankingListType _1, int _1)
	{
		m_rankType = _1;
		m_param = _1;
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		if (configDataRankingListInfo != null)
		{
			m_titleText.SetTextSafely(configDataRankingListInfo.Name);
		}
		m_stateCtrl.SetToUIStateExtra("Empty");
	}

	public void UpdateItem(RelicBattleCompletedInfo _1)
	{
		string text = RankingListHelper._0024vkb(m_rankType, m_param);
		RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024BUd(text);
		if (rankingListInfo == null || rankingListInfo.PlayerList == null || rankingListInfo.PlayerList.Count == 0)
		{
			m_playerInfo = null;
			m_stateCtrl.SetToUIStateExtra("Empty");
			return;
		}
		m_playerInfo = rankingListInfo.PlayerList.get_Item(0);
		m_stateCtrl.SetToUIStateExtra("Normal");
		UIUtility.SetPlayerHead(m_playerInfo.UserSummary, m_charImage, m_rarityImage, m_frameImage, _1: false);
		m_levelText.text = m_playerInfo.UserSummary.Level.ToString();
		m_nameText.text = m_playerInfo.UserSummary.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, m_playerInfo.UserSummary.EquipTitleId);
		m_scoreText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(m_playerInfo.Score));
		if (m_rankType == RankingListType.RankingListType_RelicBattleCharDamage)
		{
			if (_1 == null || _1.UserId != m_playerInfo.UserSummary.UserId || _1.RecordInfos == null || _1.RecordInfos.Count == 0)
			{
				m_stateCtrl.SetToUIStateExtra("Empty");
				return;
			}
			int relicCharId = _1.RecordInfos.get_Item(0).RelicCharId;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(relicCharId);
			m_recordText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_RelicBattleRankNameTip), configDataCharacterInfo?.Name));
		}
		else
		{
			if (m_rankType != RankingListType.RankingListType_RelicBattleSkillDamage)
			{
				return;
			}
			if (_1 == null || _1.RecordInfos == null || _1.RecordInfos.Count == 0)
			{
				m_stateCtrl.SetToUIStateExtra("Empty");
				return;
			}
			int skillId = _1.RecordInfos.get_Item(0).SkillId;
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(skillId);
			Text recordText = m_recordText;
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_RelicBattleRankNameTip);
			object arg;
			if (configDataSkillInfo == null)
			{
				arg = null;
			}
			else
			{
				arg = (configDataSkillInfo.IsCommonSkill ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_RelicBattleCommonSkillName) : configDataSkillInfo.Name);
			}
			recordText.SetTextSafely(string.Format(format, arg));
		}
	}

	private void OnDetailButtonClick()
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(m_rankType, m_param);
		}
	}

	private void OnPlayerStrongCharClickCb()
	{
		if (m_playerInfo != null && EventOnStrongCharBtnClick != null)
		{
			EventOnStrongCharBtnClick(m_playerInfo.UserSummary);
		}
	}
}
