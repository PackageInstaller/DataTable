using System;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleSearchReportUIController : UIControllerBase
{
	private PeakArenaBattleReport m_report;

	private PeakArenaBattleReportPlaybackSource m_source;

	[AutoBind("./NoneGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_noneTransform;

	[AutoBind("./InfoScrollView1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_infoTransform;

	[AutoBind("./CheckGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_text;

	[AutoBind("./CheckGroup/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_queryBtn;

	[AutoBind("./InfoScrollView1/Viewport/Content/BattleReportBoardItem/PlayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playBtn;

	[AutoBind("./InfoScrollView1/Viewport/Content/BattleReportBoardItem/SelfState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_attackStateCtrl;

	[AutoBind("./InfoScrollView1/Viewport/Content/BattleReportBoardItem/EnemyState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_defendStateCtrl;

	[AutoBind("./InfoScrollView1/Viewport/Content/BattleReportBoardItem/PlayerGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_attackCharacterGroup;

	[AutoBind("./InfoScrollView1/Viewport/Content/BattleReportBoardItem/PlayerGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_defendCharacterGroup;

	[AutoBind("./InfoScrollView1/Viewport/Content/BattleReportBoardItem/TextGroup/NameText ", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackNameText;

	[AutoBind("./InfoScrollView1/Viewport/Content/BattleReportBoardItem/TextGroup/NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_defendNameText;

	[AutoBind("./InfoScrollView1/Viewport/Content/BattleReportBoardItem/TextGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dateTxt;

	[AutoBind("./InfoScrollView1/Viewport/Content/BattleReportBoardItem/TextGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	public event Action<ulong> OnEventPlay;

	public event Action<ulong> OnEventQuery;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_queryBtn.OnClick.AddListener(OnQueryBtnClick);
		m_playBtn.OnClick.AddListener(OnPlayBtnClick);
	}

	public void Reset()
	{
		m_report = null;
	}

	public void UpdateView(PeakArenaBattleReportPlaybackSource p1 = PeakArenaBattleReportPlaybackSource.ReportPanelSearch, ulong p2 = 0uL)
	{
		m_source = p1;
		if (m_report != null)
		{
			UpdateView(m_report);
		}
		else if (p2 == 0L)
		{
			UpdateView(null);
		}
		else
		{
			QueryReport(p2, p2: false);
		}
	}

	private void UpdateView(PeakArenaBattleReport p1 = null)
	{
		m_report = p1;
		m_noneTransform.SetActiveSafely(p1 == null);
		m_infoTransform.SetActiveSafely(p1 != null);
		m_text.text = ((p1 != null) ? string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaSearchCopyPattern), p1.ReportInfo.InstanceId) : string.Empty);
		if (p1 == null)
		{
			return;
		}
		PeakArenaUtils.ModifyPlayerInfo(p1);
		PeakArenaPlayerSimpleInfo attackerInfo = p1.ReportInfo.AttackerInfo;
		PeakArenaPlayerSimpleInfo defenderInfo = p1.ReportInfo.DefenderInfo;
		bool flag = p1.BattleRecord._0024hfb(attackerInfo.UserId);
		m_attackStateCtrl.SetToUIStateExtra(flag ? "Win" : "Lose");
		m_defendStateCtrl.SetToUIStateExtra((!flag) ? "Win" : "Lose");
		m_attackNameText.text = attackerInfo.Name;
		m_defendNameText.text = defenderInfo.Name;
		DateTime dateTime = new DateTime(p1.ReportInfo.CreateTime);
		m_dateTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), dateTime.Month, dateTime.Day);
		m_timeTxt.text = $"{dateTime.Hour:D2}:{dateTime.Minute:D2}";
		PlayerTeamBattleFormationInfo p2 = null;
		PlayerTeamBattleFormationInfo p3 = null;
		foreach (PlayerTeamBattleFormationInfo playerFormation in p1.BattleRecord.m_playerFormationList)
		{
			if (playerFormation.m_playerInfo.UserId == attackerInfo.UserId)
			{
				p2 = playerFormation;
			}
			else if (playerFormation.m_playerInfo.UserId == defenderInfo.UserId)
			{
				p3 = playerFormation;
			}
		}
		SetBattleCharsInfo(m_attackCharacterGroup, p2);
		SetBattleCharsInfo(m_defendCharacterGroup, p3);
	}

	private void OnQueryBtnClick()
	{
		ulong result = 0uL;
		string pattern = "\\d+";
		Match match = Regex.Match(m_text.text.Trim(), pattern);
		if (!ulong.TryParse((match != null) ? match.Value : string.Empty, out result))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchIdError);
		}
		else if (m_report == null || m_report.ReportInfo.InstanceId != result)
		{
			QueryReport(result, p2: true);
		}
	}

	private void QueryReport(ulong p1, bool p2)
	{
		PeakArenaUtils.QueryBattleReport(p1, (PeakArenaBattleReport peakArenaBattleReport) =>
		{
			if (peakArenaBattleReport == null)
			{
				if (p2)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchNone);
				}
				UpdateView(m_report);
			}
			else
			{
				UpdateView(peakArenaBattleReport);
			}
		});
	}

	private void OnPlayBtnClick()
	{
		if (m_report == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchNone);
		}
		else
		{
			PeakArenaUtils.PlayBackReport(m_report, m_source);
		}
	}

	private void SetBattleCharsInfo(Transform p1, PlayerTeamBattleFormationInfo p2)
	{
		if (!(null == p1) && p2 != null)
		{
			for (int i = 0; i < p2.m_members.Count && i < p1.childCount; i++)
			{
				Image component = p1.GetChild(i).GetComponent<Image>();
				Image component2 = p1.GetChild(i).GetChild(0).GetComponent<Image>();
				int p3 = ((p2.m_members.get_Item(i).m_charIntanceInfo != null) ? p2.m_members.get_Item(i).m_charIntanceInfo.GetCharacterId() : 0);
				UIUtility.SetSmallHeadIcon(component2, component, p3, p4: false);
			}
			for (int j = p2.m_members.Count; j < p1.childCount; j++)
			{
				Image component3 = p1.GetChild(j).GetComponent<Image>();
				Image component4 = p1.GetChild(j).GetChild(0).GetComponent<Image>();
				component3.sprite = null;
				component4.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Pattern/Pattern_31.png@Pattern_31");
			}
		}
	}
}
