using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildDynamicPlayBackItemUIController : GuildDynamicItemBaseUIController
{
	public Image m_player1HeadImg;

	public Text m_player1NameTxt;

	public Transform m_player1WinObj;

	public Transform m_player1LoseObj;

	public Image m_player2HeadImg;

	public Text m_player2NameTxt;

	public Transform m_player2WinObj;

	public Transform m_player2LoseObj;

	public Text m_titleTxt;

	protected override void Init()
	{
		base.Init();
		m_player1HeadImg = transform.Find("Info/DetailGroup/HeroGroup/CharImage1").GetComponent<Image>();
		m_player1NameTxt = transform.Find("Info/DetailGroup/HeroGroup/Text").GetComponent<Text>();
		m_player1WinObj = transform.Find("Info/DetailGroup/HeroGroup/Winorlose/WinText");
		m_player1LoseObj = transform.Find("Info/DetailGroup/HeroGroup/Winorlose/LoseText");
		m_player2HeadImg = transform.Find("Info/DetailGroup/HeroGroup/CharImage2").GetComponent<Image>();
		m_player2NameTxt = transform.Find("Info/DetailGroup/HeroGroup/Text (1)").GetComponent<Text>();
		m_player2WinObj = transform.Find("Info/DetailGroup/HeroGroup/Winorlose2/WinText");
		m_player2LoseObj = transform.Find("Info/DetailGroup/HeroGroup/Winorlose2/LoseText");
		m_titleTxt = transform.Find("Info/DetailGroup/ImageGroup1/Text").GetComponent<Text>();
	}

	public override void UpdateInfo(GuildMomentInfo p1, bool p2)
	{
		base.UpdateInfo(p1, p2);
		MomentOfSharedArenaBattle momentOfSharedArenaBattle = p1 as MomentOfSharedArenaBattle;
		PlayerSimpleInfo playerSimpleInfo = null;
		PlayerSimpleInfo playerSimpleInfo2 = null;
		bool flag = false;
		bool flag2 = false;
		if (momentOfSharedArenaBattle != null)
		{
			playerSimpleInfo = momentOfSharedArenaBattle.ReportInfo.AttackerInfo;
			playerSimpleInfo2 = momentOfSharedArenaBattle.ReportInfo.DefenderInfo;
			flag = momentOfSharedArenaBattle.ReportInfo.AttackerInfo.GotArenaPoints > 0;
			flag2 = momentOfSharedArenaBattle.ReportInfo.AttackerInfo.GotArenaPoints <= 0;
			m_titleTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg2);
		}
		if (p1 is MomentOfSharedBattleReportCommon momentOfSharedBattleReportCommon)
		{
			playerSimpleInfo = momentOfSharedBattleReportCommon.ReportInfo.AttackerInfo;
			playerSimpleInfo2 = momentOfSharedBattleReportCommon.ReportInfo.DefenderInfo;
			flag = momentOfSharedBattleReportCommon.ReportInfo.WinnerUserId == momentOfSharedBattleReportCommon.ReportInfo.AttackerInfo.UserId;
			flag2 = momentOfSharedBattleReportCommon.ReportInfo.WinnerUserId == momentOfSharedBattleReportCommon.ReportInfo.DefenderInfo.UserId;
			m_titleTxt.text = GetCommonReportTip(momentOfSharedBattleReportCommon.ReportInfo.BattleType);
		}
		if (playerSimpleInfo != null && playerSimpleInfo2 != null)
		{
			m_player1NameTxt.text = playerSimpleInfo.Name;
			m_player1HeadImg.sprite = AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(playerSimpleInfo.HeadIcon));
			m_player1WinObj.SetActiveSafely(flag);
			m_player1LoseObj.SetActiveSafely(!flag);
			m_player2NameTxt.text = playerSimpleInfo2.Name;
			m_player2HeadImg.sprite = AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(playerSimpleInfo2.HeadIcon));
			m_player2WinObj.SetActiveSafely(flag2);
			m_player2LoseObj.SetActiveSafely(!flag2);
		}
	}

	private string GetCommonReportTip(BattleType p1)
	{
		return p1 switch
		{
			BattleType.BattleType_SelfBuildSect => ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectMsg3), 
			BattleType.BattleType_SouShenPVPFast => ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenPvpShareReportGuildTip), 
			_ => string.Empty, 
		};
	}
}
