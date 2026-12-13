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

	public void UpdateView(PeakArenaBattleReportPlaybackSource _1 = PeakArenaBattleReportPlaybackSource.ReportPanelSearch, ulong _1 = 0uL)
	{
		m_source = _1;
		if (m_report != null)
		{
			UpdateView(m_report);
		}
		else if (_1 == 0L)
		{
			UpdateView(null);
		}
		else
		{
			QueryReport(_1, _1: false);
		}
	}

	private void UpdateView(PeakArenaBattleReport _1 = null)
	{
		m_report = _1;
		m_noneTransform.SetActiveSafely(_1 == null);
		m_infoTransform.SetActiveSafely(_1 != null);
		m_text.text = ((_1 != null) ? string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaSearchCopyPattern), _1.ReportInfo.InstanceId) : string.Empty);
		if (_1 == null)
		{
			return;
		}
		PeakArenaUtils.ModifyPlayerInfo(_1);
		PeakArenaPlayerSimpleInfo attackerInfo = _1.ReportInfo.AttackerInfo;
		PeakArenaPlayerSimpleInfo defenderInfo = _1.ReportInfo.DefenderInfo;
		bool flag = _1.BattleRecord._0024bEb(attackerInfo.UserId);
		m_attackStateCtrl.SetToUIStateExtra(flag ? "Win" : "Lose");
		m_defendStateCtrl.SetToUIStateExtra((!flag) ? "Win" : "Lose");
		m_attackNameText.text = attackerInfo.Name;
		m_defendNameText.text = defenderInfo.Name;
		DateTime dateTime = new DateTime(_1.ReportInfo.CreateTime);
		m_dateTxt.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), dateTime.Month, dateTime.Day);
		m_timeTxt.text = $"{dateTime.Hour:D2}:{dateTime.Minute:D2}";
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = null;
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2 = null;
		foreach (PlayerTeamBattleFormationInfo playerFormation in _1.BattleRecord.m_playerFormationList)
		{
			if (playerFormation.m_playerInfo.UserId == attackerInfo.UserId)
			{
				playerTeamBattleFormationInfo = playerFormation;
			}
			else if (playerFormation.m_playerInfo.UserId == defenderInfo.UserId)
			{
				playerTeamBattleFormationInfo2 = playerFormation;
			}
		}
		SetBattleCharsInfo(m_attackCharacterGroup, playerTeamBattleFormationInfo);
		SetBattleCharsInfo(m_defendCharacterGroup, playerTeamBattleFormationInfo2);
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
			QueryReport(result, _1: true);
		}
	}

	private void QueryReport(ulong _1, bool _1)
	{
		PeakArenaUtils.QueryBattleReport(_1, (PeakArenaBattleReport peakArenaBattleReport) =>
		{
			if (peakArenaBattleReport == null)
			{
				if (_1)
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

	private void SetBattleCharsInfo(Transform _1, PlayerTeamBattleFormationInfo _1)
	{
		if (!(null == _1) && _1 != null)
		{
			for (int i = 0; i < _1.m_members.Count && i < _1.childCount; i++)
			{
				Image component = _1.GetChild(i).GetComponent<Image>();
				Image component2 = _1.GetChild(i).GetChild(0).GetComponent<Image>();
				int num = ((_1.m_members.get_Item(i).m_charIntanceInfo != null) ? _1.m_members.get_Item(i).m_charIntanceInfo.GetCharacterId() : 0);
				UIUtility.SetSmallHeadIcon(component2, component, num, false);
			}
			for (int j = _1.m_members.Count; j < _1.childCount; j++)
			{
				Image component3 = _1.GetChild(j).GetComponent<Image>();
				Image component4 = _1.GetChild(j).GetChild(0).GetComponent<Image>();
				component3.sprite = null;
				component4.sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Pattern/Pattern_31.png@Pattern_31");
			}
		}
	}
}
