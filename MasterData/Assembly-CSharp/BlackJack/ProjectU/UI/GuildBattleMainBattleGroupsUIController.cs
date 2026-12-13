using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainBattleGroupsUIController : MonoBehaviour
{
	public Transform m_guildGroup;

	public Transform m_guildGroupInstruction;

	public Transform m_guildEndGroup;

	public Transform m_NPCGroup;

	public ScrollRect m_scroll;

	private int m_myGuildIdx;

	private int m_otherGuildStartIdx = 1;

	private GuildBattleStage m_stage;

	private float m_movingDuration = 1f;

	private float m_movingStartTime = float.MaxValue;

	private GuildBattleMainGuildPositionCalculator m_posCalculator;

	private List<Vector2> m_startPositons;

	private List<int> m_curDistances;

	private List<int> m_curRanks;

	private GuildBattleEntityGroupInfo.EntitySummary m_myEntity;

	private List<IGuildBattleBalanceUnit> m_entityLst;

	public List<int> CurDistances
	{
		get
		{
			if (m_curDistances == null)
			{
				m_curDistances = new List<int>(5);
			}
			m_curDistances.Clear();
			for (int i = 0; i < m_guildGroup.childCount; i++)
			{
				m_curDistances.Add(m_guildGroup.GetChild(i).GetComponent<GuildBattleMainGuildUIController>().guildScore);
			}
			return m_curDistances;
		}
	}

	private float MyGuildPosXToScrollPercent
	{
		get
		{
			float x = m_guildGroup.GetChild(m_myGuildIdx).GetComponent<RectTransform>().anchoredPosition.x;
			int battleGroupLeftPosx = GuildBattleMainUIUtil.GetBattleGroupLeftPosx();
			float battleGroupBoundWidth = GuildBattleMainUIUtil.GetBattleGroupBoundWidth();
			return Mathf.Clamp01((x - (float)battleGroupLeftPosx) / battleGroupBoundWidth);
		}
	}

	public event Action<bool, GuildBattleStage, int> EventOnGuildItemClick;

	public event Action<int, string> EventOnNPCItemClick;

	public event Action EventOnGuildMoveEnd;

	private void Awake()
	{
		m_guildGroup = transform.Find("Viewport/Content/GuildGroup");
		m_guildGroupInstruction = transform.Find("Viewport/Content/GuildGroupInstruction");
		m_NPCGroup = transform.Find("Viewport/Content/BattleSceneGroup");
		m_guildEndGroup = transform.Find("Viewport/Content/GuildGroupEnd");
		m_scroll = transform.GetComponent<ScrollRect>();
		for (int i = 0; i < m_guildGroup.childCount; i++)
		{
			m_guildGroup.GetChild(i).gameObject.AddComponent<GuildBattleMainGuildUIController>();
		}
		for (int j = 0; j < m_guildGroupInstruction.childCount; j++)
		{
			m_guildGroupInstruction.GetChild(j).gameObject.AddComponent<GuildBattleMainGuildInsUIController>();
		}
		for (int k = 0; k < m_NPCGroup.childCount; k++)
		{
			m_NPCGroup.GetChild(k).gameObject.AddComponent<GuildBattleMainNPCUIController>();
		}
		m_posCalculator = new GuildBattleMainGuildPositionCalculator();
		m_posCalculator.Init(m_NPCGroup, m_guildGroup, m_guildEndGroup);
	}

	private void Update()
	{
		if (m_movingStartTime < float.MaxValue)
		{
			MovingGuildsPos(m_startPositons, m_posCalculator.GetPositionResults());
		}
	}

	public void UpdateView(GuildBattleStage _1)
	{
		m_stage = _1;
		Transform child = m_guildGroup.GetChild(m_myGuildIdx);
		child.SetActiveSafely(_1: true);
		child.GetComponent<GuildBattleMainGuildUIController>().UpdateView(_1, _1: true, OnGuildItemClickCb);
		if (GuildBattleMainUIUtil.isAfterMatch())
		{
			int num = Mathf.Min(m_guildGroup.childCount, GuildBattleMainUIUtil.GetBattleGuildNum());
			for (int i = m_otherGuildStartIdx; i < num; i++)
			{
				m_guildGroup.GetChild(i).SetActiveSafely(_1: true);
			}
			for (int j = num; j < m_guildGroup.childCount; j++)
			{
				m_guildGroup.GetChild(j).SetActiveSafely(_1: false);
			}
			for (int k = m_otherGuildStartIdx; k < num; k++)
			{
				m_guildGroup.GetChild(k).GetComponent<GuildBattleMainGuildUIController>().UpdateView(_1, _1: false, OnGuildItemClickCb);
			}
		}
		else
		{
			for (int l = m_otherGuildStartIdx; l < m_guildGroup.childCount; l++)
			{
				m_guildGroup.GetChild(l).SetActiveSafely(_1: false);
			}
		}
		m_NPCGroup.SetActiveSafely(_1: false);
		UpdateGuildDefendStates();
	}

	public void UpdateGuildPositons(bool _1)
	{
		List<int> lastDistances = GuildBattleMainUIUtil.GetLastDistances();
		UpdateGuildsRank();
		if (_1 && lastDistances != null && lastDistances.Count > 0)
		{
			m_posCalculator.Calculate(lastDistances, null);
			UpdateGuildPos(_1: true, _1: true, m_posCalculator.GetPositionResults());
			m_posCalculator.Calculate(CurDistances, m_curRanks);
			UpdateStartPosition();
			UpdateGuildPos(_1: true, _1: true, m_startPositons);
		}
		else
		{
			m_posCalculator.Calculate(CurDistances, m_curRanks);
			List<Vector2> positionResults = m_posCalculator.GetPositionResults();
			if (GuildBattleMainUIUtil.isDeploy())
			{
				positionResults.set_Item(1, new Vector2(positionResults.get_Item(1).x, positionResults.get_Item(1).y + 100f));
			}
			UpdateGuildPos(_1: true, _1: true, positionResults);
			SetPVEItems();
		}
		UpdateGuildSRankState();
		UpdateScrollHorizontal(MyGuildPosXToScrollPercent);
	}

	public void GuildPositionAnimating(Action _1 = null)
	{
		EventOnGuildMoveEnd = _1;
		m_movingStartTime = Time.realtimeSinceStartup;
		List<Vector2> positionResults = m_posCalculator.GetPositionResults();
		int num = positionResults?.Count ?? 0;
		Debug.Log($"GuildBattle M GuildPositionAnimating {m_startPositons.Count} {num}");
		UpdateStartPosition();
		MovingGuildsPos(m_startPositons, positionResults);
		CheckAndPlayWalkAnimation(m_startPositons, positionResults);
	}

	public void SetPVEItems()
	{
		bool flag = !GuildBattleMainUIUtil.isInvalidStage() && !GuildBattleMainUIUtil.isMatch();
		m_NPCGroup.SetActiveSafely(flag);
		if (!flag)
		{
			return;
		}
		List<int> list = GuildBattleMainUIUtil.GetLastStagePVERandomStates();
		int num = list?.get_Item(0) ?? 0;
		if (num != (int)m_stage || num == 0)
		{
			int num2 = 5;
			list = new List<int>();
			list.Add((int)m_stage);
			int num3 = 0;
			int num4 = 0;
			num3 = UnityEngine.Random.Range(0, num2);
			num4 = UnityEngine.Random.Range(0, num2);
			if (num3 == num4)
			{
				num4 = ((num4 == 0) ? 1 : ((num4 == num2 - 1) ? (num2 - 2) : (num3 + 1)));
			}
			list.Add(num3);
			list.Add(num4);
			GuildBattleMainUIUtil.UpdateLastStagePVERandomStates(list);
		}
		float x = m_guildGroup.GetChild(m_myGuildIdx).GetComponent<RectTransform>().anchoredPosition.x;
		int num5 = 0;
		int num6 = 0;
		float num7 = float.MaxValue;
		float num8 = float.MaxValue;
		for (int i = 0; i < m_NPCGroup.childCount; i++)
		{
			GuildBattleMainNPCUIController component = m_NPCGroup.GetChild(i).GetComponent<GuildBattleMainNPCUIController>();
			float x2 = m_NPCGroup.GetChild(i).GetComponent<RectTransform>().anchoredPosition.x;
			if (component.LibraryId == 1 && Mathf.Abs(x - x2) < num7)
			{
				num5 = i;
				num7 = Mathf.Abs(x - x2);
			}
			if (component.LibraryId == 2 && Mathf.Abs(x - x2) < num8)
			{
				num6 = i;
				num8 = Mathf.Abs(x - x2);
			}
		}
		bool flag2 = false;
		for (int j = 0; j < m_NPCGroup.childCount; j++)
		{
			flag2 = j == num5 || j == num6;
			m_NPCGroup.GetChild(j).SetActiveSafely(flag2);
			if (flag2)
			{
				GuildBattleMainNPCUIController component2 = m_NPCGroup.GetChild(j).GetComponent<GuildBattleMainNPCUIController>();
				component2.UpdateView(OnNPCItemClickCb, (component2.LibraryId == 1) ? list.get_Item(1) : list.get_Item(2));
			}
		}
	}

	public void UpdateGuildDefendStates()
	{
		if (!GuildBattleMainUIUtil.isAfterMatch())
		{
			m_guildGroup.GetChild(m_myGuildIdx).GetComponent<GuildBattleMainGuildUIController>().UpdateState(0);
			return;
		}
		int num = Mathf.Min(m_guildGroup.childCount, GuildBattleMainUIUtil.GetBattleGuildNum());
		for (int i = 0; i < num; i++)
		{
			GuildBattleMainGuildUIController component = m_guildGroup.GetChild(i).GetComponent<GuildBattleMainGuildUIController>();
			int guildDefentRank = GuildBattleMainUIUtil.GetGuildDefentRank(component.guildId);
			guildDefentRank = ((guildDefentRank >= 0) ? guildDefentRank : 0);
			component.UpdateState(guildDefentRank);
		}
		for (int j = 0; j < num; j++)
		{
			m_guildGroupInstruction.GetChild(j).GetComponent<GuildBattleMainGuildInsUIController>().UpdateInstruction();
		}
	}

	private void OnGuildItemClickCb(bool _1, GuildBattleStage _1, int _1)
	{
		if (EventOnGuildItemClick != null)
		{
			EventOnGuildItemClick(_1, _1, _1);
		}
	}

	private void OnNPCItemClickCb(int _1, string _1)
	{
		if (EventOnNPCItemClick != null)
		{
			EventOnNPCItemClick(_1, _1);
		}
	}

	private void UpdateGuildPos(bool _1, bool _1, List<Vector2> _1)
	{
		m_guildGroup.GetChild(m_myGuildIdx);
		if (_1 != null)
		{
			int num = Mathf.Min(m_guildGroup.childCount, _1.Count);
			for (int i = 0; i < num; i++)
			{
				Vector2 anchoredPosition = m_guildGroup.GetChild(i).GetComponent<RectTransform>().anchoredPosition;
				float x = (_1 ? _1.get_Item(i).x : anchoredPosition.x);
				float y = (_1 ? _1.get_Item(i).y : anchoredPosition.y);
				m_guildGroup.GetChild(i).GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
				m_guildGroupInstruction.GetChild(i).GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
			}
		}
	}

	private void UpdateStartPosition()
	{
		if (m_startPositons == null)
		{
			m_startPositons = new List<Vector2>();
		}
		m_startPositons.Clear();
		List<Vector2> positionResults = m_posCalculator.GetPositionResults();
		int num = positionResults?.Count ?? 0;
		List<int> lastDistances = GuildBattleMainUIUtil.GetLastDistances();
		for (int i = 0; i < m_guildGroup.childCount && i < num; i++)
		{
			int num2 = ((lastDistances != null && lastDistances.Count > i) ? lastDistances.get_Item(i) : 0);
			m_startPositons.Add(positionResults.get_Item(i) - ((num2 < GuildBattleMainUIUtil.GetBattleGroupMaxScore()) ? new Vector2(500f, 0f) : Vector2.zero));
		}
	}

	private void UpdateScrollHorizontal(float _1)
	{
		m_scroll.horizontalNormalizedPosition = _1;
		GuildBattleMainUITest battleMainUITest = GuildBattleMainUIUtil.GetBattleMainUITest();
		if (null != battleMainUITest)
		{
			battleMainUITest.m_normalPos = m_scroll.horizontalNormalizedPosition;
		}
	}

	private void MovingGuildsPos(List<Vector2> _1, List<Vector2> _1)
	{
		if (_1 == null || _1 == null || _1.Count != _1.Count || _1.Count < 1)
		{
			MoveGuildPosEnd();
			return;
		}
		int a = _1?.Count ?? 0;
		a = Mathf.Min(a, m_guildGroup.childCount);
		float num = 1f;
		num = ((!(Time.realtimeSinceStartup < m_movingStartTime)) ? ((Time.realtimeSinceStartup - m_movingStartTime) / m_movingDuration) : 1.2f);
		for (int i = 0; i < a; i++)
		{
			Vector2 anchoredPosition = Vector2.Lerp(_1.get_Item(i), _1.get_Item(i), num);
			if (Mathf.Abs(anchoredPosition.x - _1.get_Item(i).x) <= (float)GuildBattleMainUIUtil.GetBattleRandomHalf())
			{
				anchoredPosition = _1.get_Item(i);
			}
			m_guildGroup.GetChild(i).GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
			m_guildGroupInstruction.GetChild(i).GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
		}
		UpdateScrollHorizontal(MyGuildPosXToScrollPercent);
		if (num > 1f)
		{
			MoveGuildPosEnd();
		}
	}

	private void MovingGuildsXPosOneByOne(List<Vector2> _1, List<GuildBattleScoreAndPostion> _1)
	{
		if (_1 == null || _1 == null || _1.Count != _1.Count || _1.Count < 1)
		{
			MoveGuildPosEnd();
			return;
		}
		int a = _1?.Count ?? 0;
		a = Mathf.Min(a, m_guildGroup.childCount);
		float num = Time.realtimeSinceStartup - m_movingStartTime;
		for (int i = 0; i < a; i++)
		{
			float num2 = (float)i * m_movingDuration;
			float num3 = (float)(i + 1) * m_movingDuration;
			int initIdx = _1.get_Item(i).m_initIdx;
			if (num < num2)
			{
				continue;
			}
			if (num >= num3)
			{
				m_guildGroup.GetChild(initIdx).GetComponent<RectTransform>().anchoredPosition = _1.get_Item(i).m_position;
				m_guildGroupInstruction.GetChild(initIdx).GetComponent<RectTransform>().anchoredPosition = _1.get_Item(i).m_position;
				continue;
			}
			float t = (num - num2) / m_movingDuration;
			float x = Mathf.Lerp(_1.get_Item(initIdx).x, _1.get_Item(i).m_position.x, t);
			m_guildGroup.GetChild(initIdx).GetComponent<RectTransform>().anchoredPosition = new Vector2(x, _1.get_Item(i).m_position.y);
			m_guildGroupInstruction.GetChild(initIdx).GetComponent<RectTransform>().anchoredPosition = new Vector2(x, _1.get_Item(i).m_position.y);
			if (initIdx == m_myGuildIdx)
			{
				UpdateScrollHorizontal(MyGuildPosXToScrollPercent);
			}
		}
		if (num > m_movingDuration * (float)a)
		{
			MoveGuildPosEnd();
		}
	}

	private void MoveGuildPosEnd()
	{
		Debug.Log("GuildBattle M MoveGuildPosEnd");
		m_movingStartTime = float.MaxValue;
		UpdateScrollHorizontal(MyGuildPosXToScrollPercent);
		PlayGuildIdleAnimation();
		ShowReachTargetFx();
		if (EventOnGuildMoveEnd != null)
		{
			EventOnGuildMoveEnd();
		}
	}

	private void UpdateGuildSRankState()
	{
		if (GuildBattleMainUIUtil.isInOrAfterBattle())
		{
			GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
			List<int> curDistances = CurDistances;
			for (int i = 0; i < m_guildGroup.childCount; i++)
			{
				GuildBattleMainGuildUIController component = m_guildGroup.GetChild(i).GetComponent<GuildBattleMainGuildUIController>();
				int num = ((m_curRanks != null && m_curRanks.Count > i) ? m_curRanks.get_Item(i) : i);
				component.UpdateRankState(stage, num, curDistances.get_Item(i));
			}
		}
	}

	private void ShowReachTargetFx()
	{
		if (!GuildBattleMainUIUtil.isInOrAfterBattle())
		{
			return;
		}
		List<int> curDistances = CurDistances;
		List<int> lastDistances = GuildBattleMainUIUtil.GetLastDistances();
		int battleGroupMaxScore = GuildBattleMainUIUtil.GetBattleGroupMaxScore();
		for (int i = 0; i < m_guildGroup.childCount; i++)
		{
			int num = ((lastDistances != null && lastDistances.Count > i) ? lastDistances.get_Item(i) : 0);
			int num2 = ((curDistances != null && curDistances.Count > i) ? curDistances.get_Item(i) : 0);
			if (num < battleGroupMaxScore && num2 >= battleGroupMaxScore)
			{
				m_guildGroup.GetChild(i).GetComponent<GuildBattleMainGuildUIController>().PlayFirstReachTargetFx();
			}
		}
	}

	private void SortSeasonRank()
	{
		if (m_myEntity == null)
		{
			m_myEntity = new GuildBattleEntityGroupInfo.EntitySummary();
		}
		if (m_entityLst == null)
		{
			m_entityLst = new List<IGuildBattleBalanceUnit>();
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = projectUPlayerContext.GamePlayer._0024mxd().GetGuildBattleEntityStaticInfo();
		GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = projectUPlayerContext.GamePlayer._0024mxd().GetGuildBattleEntityDynamicInfo();
		m_myEntity.GuildInfo = guildBattleEntityStaticInfo.BasicInfo.GuildInfo;
		m_myEntity.GradeScore = guildBattleEntityStaticInfo.BasicInfo.GradeScore;
		m_myEntity.Score = guildBattleEntityDynamicInfo.ScoreInfo.Score;
		m_myEntity.Distance = guildBattleEntityDynamicInfo.ScoreInfo.Distance;
		m_myEntity.LastScoreUpdateTime = guildBattleEntityDynamicInfo.ScoreInfo.LastScoreUpdateTime;
		m_myEntity.ReachDestinationTime = guildBattleEntityDynamicInfo.ScoreInfo.ReachDestinationTime;
		m_myEntity.SeasonTotalScore = guildBattleEntityDynamicInfo.ScoreInfo.SeasonTotalScore;
		m_entityLst.Clear();
		m_entityLst.Add(m_myEntity);
		for (int i = 0; i < projectUPlayerContext.GamePlayer._0024mxd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList.Count; i++)
		{
			m_entityLst.Add(projectUPlayerContext.GamePlayer._0024mxd().GetGuildBattleEntityDynamicInfo().GroupInfo.ClientEntityList.get_Item(i));
		}
		GuildBattleHelper._0024XIb(m_entityLst);
	}

	private void UpdateGuildsRank()
	{
		if (m_curRanks == null)
		{
			m_curRanks = new List<int>(5);
		}
		m_curRanks.Clear();
		if (GuildBattleMainUIUtil.GetStage() < GuildBattleStage.Battle_2)
		{
			return;
		}
		SortSeasonRank();
		for (int i = 0; i < m_guildGroup.childCount; i++)
		{
			GuildBattleMainGuildUIController ctrl = m_guildGroup.GetChild(i).GetComponent<GuildBattleMainGuildUIController>();
			int item = ((m_entityLst != null) ? m_entityLst.FindIndex((IGuildBattleBalanceUnit guildBattleBalanceUnit) => guildBattleBalanceUnit.GuildId == ctrl.guildId) : i);
			m_curRanks.Add(item);
		}
	}

	private void PlayGuildIdleAnimation()
	{
		for (int i = 0; i < m_guildGroup.childCount; i++)
		{
			m_guildGroup.GetChild(i).GetComponent<GuildBattleMainGuildUIController>().PlayIdleAnimation();
		}
	}

	private void CheckAndPlayWalkAnimation(List<Vector2> _1, List<Vector2> _1)
	{
		if (_1 == null || _1 == null || _1.Count != _1.Count || _1.Count < 1)
		{
			return;
		}
		for (int i = 0; i < m_guildGroup.childCount && i < _1.Count; i++)
		{
			if (_1.get_Item(i).x + 1f < _1.get_Item(i).x)
			{
				m_guildGroup.GetChild(i).GetComponent<GuildBattleMainGuildUIController>().PlayWalkAnimation();
			}
		}
	}
}
