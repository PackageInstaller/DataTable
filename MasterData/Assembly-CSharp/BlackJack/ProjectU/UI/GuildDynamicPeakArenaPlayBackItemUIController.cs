using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildDynamicPeakArenaPlayBackItemUIController : GuildDynamicItemBaseUIController
{
	public Image m_player1HeadImg;

	public Text m_player1NameTxt;

	public Transform m_player1WinObj;

	public Transform m_player1LoseObj;

	public Image m_player2HeadImg;

	public Text m_player2NameTxt;

	public Transform m_player2WinObj;

	public Transform m_player2LoseObj;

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
	}

	public override void UpdateInfo(GuildMomentInfo _1, bool _1)
	{
		base.UpdateInfo(_1, _1);
		if (_1 is MomentOfSharedPeakArenaBattle momentOfSharedPeakArenaBattle)
		{
			bool flag = momentOfSharedPeakArenaBattle.ReportInfo.AttackerInfo.UserId == momentOfSharedPeakArenaBattle.ReportInfo.WinUserId;
			bool flag2 = momentOfSharedPeakArenaBattle.ReportInfo.DefenderInfo.UserId == momentOfSharedPeakArenaBattle.ReportInfo.WinUserId;
			m_player1NameTxt.text = momentOfSharedPeakArenaBattle.ReportInfo.AttackerInfo.Name;
			m_player1HeadImg.sprite = AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(momentOfSharedPeakArenaBattle.ReportInfo.AttackerInfo.HeadIcon));
			m_player1WinObj.SetActiveSafely(flag);
			m_player1LoseObj.SetActiveSafely(!flag);
			m_player2NameTxt.text = momentOfSharedPeakArenaBattle.ReportInfo.DefenderInfo.Name;
			m_player2HeadImg.sprite = AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(momentOfSharedPeakArenaBattle.ReportInfo.DefenderInfo.HeadIcon));
			m_player2WinObj.SetActiveSafely(flag2);
			m_player2LoseObj.SetActiveSafely(!flag2);
		}
	}
}
