using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainDynamicUIController : MonoBehaviour
{
	public CommonUIStateController m_stateCtrl;

	public Transform m_battleReplayPop;

	public Text m_battleReplayText1;

	public Text m_battleReplayText2;

	private float m_showStartTime;

	private int m_showIdx;

	private bool m_isShowing;

	private void Awake()
	{
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_battleReplayPop = transform.Find("FeedInfoGroup");
		m_battleReplayText1 = m_battleReplayPop.Find("PassFeed/ValueText").GetComponent<Text>();
		m_battleReplayText2 = m_battleReplayPop.Find("PassFeed/ValueText/Panel/ValueText1").GetComponent<Text>();
	}

	private void Update()
	{
		if (m_isShowing)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			int num = 5;
			if (realtimeSinceStartup - m_showStartTime > (float)num)
			{
				RefreshBattleReplay(++m_showIdx);
			}
		}
	}

	private void OnDestroy()
	{
		UpdateToEnd();
	}

	private void OnDisable()
	{
		UpdateToEnd();
	}

	private void RefreshBattleReplay(int p1)
	{
		List<GuildBattleReportInfo> battleReplayLst = GetBattleReplayLst();
		if (battleReplayLst == null || p1 >= battleReplayLst.Count || p1 < 0)
		{
			UpdateToEnd();
			return;
		}
		GuildBattleMainUIUtil.UpdateLastBattleReplayIndex(p1);
		m_isShowing = true;
		m_showStartTime = Time.realtimeSinceStartup;
		GuildBattleReportInfo guildBattleReportInfo = battleReplayLst.get_Item(p1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(guildBattleReportInfo.BattleSceneId);
		m_battleReplayText1.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleReplayDynamicHint), guildBattleReportInfo.AttackerInfo.Name, (configDataBattleSceneInfo != null) ? ConfigDataUtils._0024Shb(configDataBattleSceneInfo.SceneNameStrKey) : guildBattleReportInfo.DefenderGuildName);
		m_battleReplayText2.text = guildBattleReportInfo.AttackerInfo.Score.ToString();
		m_stateCtrl.SetToUIStateExtra("FeedInfo", p2: false, p3: true, FeedInfoStateEnd);
	}

	private List<GuildBattleReportInfo> GetBattleReplayLst()
	{
		return ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?.GetAllBattleReports();
	}

	public void UpdateView()
	{
		int num = GetBattleReplayLst()?.Count ?? 0;
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		Debug.Log($"GuildBattle M ReportPop {m_isShowing} {GuildBattleMainUIUtil.GetLastBattleReplayIndex()} {num} {stage}");
		if (GuildBattleMainUIUtil.isInOrAfterBattle() && !m_isShowing)
		{
			m_showIdx = GuildBattleMainUIUtil.GetLastBattleReplayIndex();
			RefreshBattleReplay(m_showIdx);
		}
	}

	public void UpdateToEnd()
	{
		m_isShowing = false;
		if (null != m_battleReplayPop && m_battleReplayPop.gameObject.activeInHierarchy)
		{
			m_stateCtrl.SetToUIStateExtra("HideFeed", p2: false, p3: false);
		}
		if (GameManager.Instance != null && GuildBattleMainUIUtil.isInOrAfterBattle())
		{
			List<GuildBattleReportInfo> battleReplayLst = GetBattleReplayLst();
			m_showIdx = ((battleReplayLst != null && battleReplayLst.Count > 0) ? battleReplayLst.Count : m_showIdx);
			GuildBattleMainUIUtil.UpdateLastBattleReplayIndex(m_showIdx);
		}
	}

	private void FeedInfoStateEnd(bool p1)
	{
		if (p1)
		{
			TextGenerator cachedTextGenerator = m_battleReplayText1.cachedTextGenerator;
			if (cachedTextGenerator != null && cachedTextGenerator.verts.Count > 0)
			{
				float num = -8f;
				num = ((cachedTextGenerator.lineCount <= 1) ? cachedTextGenerator.verts.get_Item(0).position.x : cachedTextGenerator.verts.get_Item(cachedTextGenerator.verts.Count - 1).position.x);
				RectTransform component = m_battleReplayText2.transform.parent.GetComponent<RectTransform>();
				component.anchoredPosition = new Vector2(num, component.anchoredPosition.y);
			}
		}
	}
}
