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
		m_scrollItemCtrl.Init(this, _1: false);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public void UpdateItem(RelicBattleEntryInfo _1)
	{
		m_titleText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_RelicBattleSeasonTip), UIUtility.GetChineseNumbers(Index + 1)));
		int relicIdByDifficulty = RelicBattleMainUtil.GetRelicIdByDifficulty(_1.Id, _1.Config.Difficuties.LastOrDefault());
		ConfigDataRelicBattleRelicInfo configDataRelicBattleRelicInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(relicIdByDifficulty);
		m_relicNameText.SetTextSafely(configDataRelicBattleRelicInfo.Name);
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo(44);
		ConfigDataRankingListInfo configDataRankingListInfo2 = ConfigDataLoader.Instance.GetConfigDataRankingListInfo(45);
		ConfigDataRankingListInfo configDataRankingListInfo3 = ConfigDataLoader.Instance.GetConfigDataRankingListInfo(46);
		m_rank1NameText.SetTextSafely(configDataRankingListInfo.Name);
		m_rank2NameText.SetTextSafely(configDataRankingListInfo2.Name);
		m_rank3NameText.SetTextSafely(configDataRankingListInfo3.Name);
		m_rank1NumText.SetTextSafely(_1.HisTotalDamageRank);
		m_rank2NumText.SetTextSafely(_1.HisDamageRank);
		m_rank3NumText.SetTextSafely(_1.HisSkillRank);
		m_rank1ScoreText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(_1._0024FKb(_1.Config.RankDifficulty)));
		m_rank2ScoreText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(_1._0024gKb(_1.Config.RankDifficulty)));
		m_rank3ScoreText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(_1._0024GKb(_1.Config.RankDifficulty)));
		m_rank1StateCtrl.SetToUIStateExtra((_1.HisTotalDamageRank > 0) ? "Normal" : "Empty");
		m_rank2StateCtrl.SetToUIStateExtra((_1.HisDamageRank > 0) ? "Normal" : "Empty");
		m_rank3StateCtrl.SetToUIStateExtra((_1.HisSkillRank > 0) ? "Normal" : "Empty");
		Sprite headIconWithSkin = UIUtility.GetHeadIconWithSkin(_1.HisDamageRankCharId, _1: false);
		if (headIconWithSkin != null)
		{
			m_rank2HeroIcon.sprite = headIconWithSkin;
			m_rank2HeroIcon.SetActiveSafely(_1: true);
			m_rank2HeroGrayIcon.SetActiveSafely(_1: false);
		}
		else
		{
			m_rank2HeroIcon.SetActiveSafely(_1: false);
			m_rank2HeroGrayIcon.SetActiveSafely(_1: true);
		}
		headIconWithSkin = UIUtility.GetHeadIconWithSkin(_1.HisSkillRankCharId, _1: false);
		if (headIconWithSkin != null)
		{
			m_rank3HeroIcon.sprite = headIconWithSkin;
			m_rank3HeroIcon.SetActiveSafely(_1: true);
			m_rank3HeroGrayIcon.SetActiveSafely(_1: false);
		}
		else
		{
			m_rank3HeroIcon.SetActiveSafely(_1: false);
			m_rank3HeroGrayIcon.SetActiveSafely(_1: true);
		}
		if (_1.StartTime != DateTime.MinValue)
		{
			string timeStr = GetTimeStr(_1.StartTime);
			string timeStr2 = GetTimeStr(_1.EndTime);
			m_timeText.SetActiveSafely(_1: true);
			m_timeText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityTime), timeStr, timeStr2));
		}
		else
		{
			m_timeText.SetActiveSafely(_1: false);
		}
	}

	private string GetTimeStr(DateTime _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XFormat_X_Year), _1.Year);
		stringBuilder.AppendFormat(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), _1.Month, _1.Day);
		return stringBuilder.ToString();
	}
}
