using System;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleHistoryItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./TitleGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_relicNameText;

	[AutoBind("./Rank1/Item/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rank1NameText;

	[AutoBind("./Rank2/Item/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rank2NameText;

	[AutoBind("./Rank3/Item/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rank3NameText;

	[AutoBind("./Rank1/Item/RankValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rank1NumText;

	[AutoBind("./Rank2/Item/RankValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rank2NumText;

	[AutoBind("./Rank3/Item/RankValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rank3NumText;

	[AutoBind("./Rank1/Item/DamageValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rank1ScoreText;

	[AutoBind("./Rank2/Item/DamageValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rank2ScoreText;

	[AutoBind("./Rank3/Item/DamageValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rank3ScoreText;

	[AutoBind("./Rank2/Item/Mask/HeroIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rank2HeroIcon;

	[AutoBind("./Rank3/Item/Mask/HeroIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rank3HeroIcon;

	[AutoBind("./Rank2/Item/Mask/GrayHeroIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rank2HeroGrayIcon;

	[AutoBind("./Rank3/Item/Mask/GrayHeroIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rank3HeroGrayIcon;

	[AutoBind("./Rank1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rank1StateCtrl;

	[AutoBind("./Rank2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rank2StateCtrl;

	[AutoBind("./Rank3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rank3StateCtrl;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	public int Index => m_scrollItemCtrl.ItemIndex;

	public void Init()
	{
		m_scrollItemCtrl.Init(this, p2: false);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public void UpdateItem(RelicBattleEntryInfo p1)
	{
		m_titleText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_RelicBattleSeasonTip), UIUtility.GetChineseNumbers(Index + 1)));
		int relicIdByDifficulty = RelicBattleMainUtil.GetRelicIdByDifficulty(p1.Id, p1.Config.Difficuties.LastOrDefault());
		ConfigDataRelicBattleRelicInfo configDataRelicBattleRelicInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(relicIdByDifficulty);
		m_relicNameText.SetTextSafely(configDataRelicBattleRelicInfo.Name);
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo(44);
		ConfigDataRankingListInfo configDataRankingListInfo2 = ConfigDataLoader.Instance.GetConfigDataRankingListInfo(45);
		ConfigDataRankingListInfo configDataRankingListInfo3 = ConfigDataLoader.Instance.GetConfigDataRankingListInfo(46);
		m_rank1NameText.SetTextSafely(configDataRankingListInfo.Name);
		m_rank2NameText.SetTextSafely(configDataRankingListInfo2.Name);
		m_rank3NameText.SetTextSafely(configDataRankingListInfo3.Name);
		m_rank1NumText.SetTextSafely(p1.HisTotalDamageRank);
		m_rank2NumText.SetTextSafely(p1.HisDamageRank);
		m_rank3NumText.SetTextSafely(p1.HisSkillRank);
		m_rank1ScoreText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(p1._0024plb(p1.Config.RankDifficulty)));
		m_rank2ScoreText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(p1._0024Plb(p1.Config.RankDifficulty)));
		m_rank3ScoreText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(p1._0024qlb(p1.Config.RankDifficulty)));
		m_rank1StateCtrl.SetToUIStateExtra((p1.HisTotalDamageRank > 0) ? "Normal" : "Empty");
		m_rank2StateCtrl.SetToUIStateExtra((p1.HisDamageRank > 0) ? "Normal" : "Empty");
		m_rank3StateCtrl.SetToUIStateExtra((p1.HisSkillRank > 0) ? "Normal" : "Empty");
		Sprite headIconWithSkin = UIUtility.GetHeadIconWithSkin(p1.HisDamageRankCharId, p2: false);
		if (headIconWithSkin != null)
		{
			m_rank2HeroIcon.sprite = headIconWithSkin;
			m_rank2HeroIcon.SetActiveSafely(p2: true);
			m_rank2HeroGrayIcon.SetActiveSafely(p2: false);
		}
		else
		{
			m_rank2HeroIcon.SetActiveSafely(p2: false);
			m_rank2HeroGrayIcon.SetActiveSafely(p2: true);
		}
		headIconWithSkin = UIUtility.GetHeadIconWithSkin(p1.HisSkillRankCharId, p2: false);
		if (headIconWithSkin != null)
		{
			m_rank3HeroIcon.sprite = headIconWithSkin;
			m_rank3HeroIcon.SetActiveSafely(p2: true);
			m_rank3HeroGrayIcon.SetActiveSafely(p2: false);
		}
		else
		{
			m_rank3HeroIcon.SetActiveSafely(p2: false);
			m_rank3HeroGrayIcon.SetActiveSafely(p2: true);
		}
		if (p1.StartTime != DateTime.MinValue)
		{
			string timeStr = GetTimeStr(p1.StartTime);
			string timeStr2 = GetTimeStr(p1.EndTime);
			m_timeText.SetActiveSafely(p2: true);
			m_timeText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTime), timeStr, timeStr2));
		}
		else
		{
			m_timeText.SetActiveSafely(p2: false);
		}
	}

	private string GetTimeStr(DateTime p1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(ConfigDataUtils._0024thb(StringTableId.StringTableId_XFormat_X_Year), p1.Year);
		stringBuilder.AppendFormat(ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), p1.Month, p1.Day);
		return stringBuilder.ToString();
	}
}
