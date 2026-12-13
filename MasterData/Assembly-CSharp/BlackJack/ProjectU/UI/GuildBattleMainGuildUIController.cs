using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainGuildUIController : MonoBehaviour
{
	private Action<bool, GuildBattleStage, int> m_itemClickCb;

	private GuildBattleStage m_stage;

	private int m_defendRank;

	private List<string> m_stateStr = new List<string> { "Normal", "Broken", "BrokenWithSmoke", "BrokenWithBurn" };

	public CommonUIStateController m_stateCtrl;

	public CommonUIStateController m_rankCtrl;

	public Transform m_reachTargetFxParent;

	public Text m_scoreTxt;

	public Text m_selfTxt;

	public Text m_nameTxt;

	public SpineActor m_animatorCtrl;

	public int guildScore
	{
		get
		{
			GuildBattleMainUITest battleMainUITest = GuildBattleMainUIUtil.GetBattleMainUITest();
			if (!GuildBattleMainUIUtil.IsClientGM())
			{
				if (!GuildBattleMainUIUtil.IsInGuild(_1: false))
				{
					return 0;
				}
				if (!GuildBattleMainUIUtil.isInOrAfterBattle())
				{
					return 0;
				}
				ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
				if (isMy)
				{
					int distance = projectUPlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo().ScoreInfo.Distance;
					return Mathf.Min(GuildBattleMainUIUtil.GetBattleGroupMaxScore(), distance);
				}
				GuildBattleEntityGroupInfo.EntitySummary otherGuildSummaryByIdx = GuildBattleMainUIUtil.GetOtherGuildSummaryByIdx(otherGuildIdx);
				return Mathf.Min(GuildBattleMainUIUtil.GetBattleGroupMaxScore(), otherGuildSummaryByIdx?.Distance ?? 0);
			}
			if (null == battleMainUITest)
			{
				return 0;
			}
			int siblingIndex = transform.GetSiblingIndex();
			if (siblingIndex >= battleMainUITest.m_guildScores.Length)
			{
				return 0;
			}
			return battleMainUITest.m_guildScores[siblingIndex];
		}
	}

	public string guildName
	{
		get
		{
			GuildBattleMainUIUtil.GetBattleMainUITest();
			if (!GuildBattleMainUIUtil.IsClientGM())
			{
				if (!GuildBattleMainUIUtil.IsInGuild(_1: false))
				{
					return string.Empty;
				}
				ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
				if (isMy)
				{
					return projectUPlayerContext.GamePlayer._0024HSd()._0024AWc();
				}
				GuildBattleEntityGroupInfo.EntitySummary otherGuildSummaryByIdx = GuildBattleMainUIUtil.GetOtherGuildSummaryByIdx(otherGuildIdx);
				string text = ((otherGuildSummaryByIdx != null && otherGuildSummaryByIdx.GuildInfo != null) ? otherGuildSummaryByIdx.GuildInfo.GuildName : string.Empty);
				return string.IsNullOrEmpty(text) ? ("机器人公会：" + transform.GetSiblingIndex()) : text;
			}
			return "公会公会公会：" + transform.GetSiblingIndex();
		}
	}

	public ulong guildId
	{
		get
		{
			ulong num = 0uL;
			if (isMy)
			{
				return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024HSd()._0024IXc().GuildId;
			}
			return GuildBattleMainUIUtil.GetOtherGuildSummaryByIdx(otherGuildIdx)?.GuildInfo.GuildId ?? 0;
		}
	}

	public int otherGuildIdx => transform.GetSiblingIndex() - 1;

	public bool isMy { get; private set; }

	private void Awake()
	{
		m_animatorCtrl = base.transform.Find("SpineChar0").GetComponentInChildren<SpineActor>();
		m_animatorCtrl.Init();
		m_stateCtrl = gameObject.GetComponent<CommonUIStateController>();
		m_reachTargetFxParent = base.transform.Find("FX_Dummy");
		m_nameTxt = base.transform.Find("NameText").GetComponent<Text>();
		m_rankCtrl = base.transform.Find("ProcessGroup").GetComponent<CommonUIStateController>();
		m_scoreTxt = base.transform.Find("ProcessGroup/ValueText").GetComponent<Text>();
		gameObject.GetComponent<ButtonEx>().OnClick.AddListener(OnItemClick);
		Transform transform = base.transform.Find("ConstructGroup/ConstructBtn");
		if (null != transform)
		{
			transform.GetComponent<ButtonEx>().OnClick.AddListener(OnItemClick);
		}
	}

	public void UpdateView(GuildBattleStage _1, bool _1, Action<bool, GuildBattleStage, int> _1)
	{
		m_stage = _1;
		isMy = _1;
		m_nameTxt.SetActiveSafely(_1: true);
		m_scoreTxt.text = guildScore.ToString();
		m_nameTxt.text = guildName;
		m_itemClickCb = _1;
	}

	public void UpdateState(int _1)
	{
		if (GuildBattleMainUIUtil.isBeforeBattle())
		{
			_1 = 0;
		}
		m_defendRank = _1;
		PlayIdleAnimation();
		PlayRankState();
		RectTransform component = m_nameTxt.GetComponent<RectTransform>();
		if (guildScore <= 0)
		{
			m_scoreTxt.transform.parent.SetActiveSafely(_1: false);
			if (component.anchoredPosition.y + 42f != float.Epsilon)
			{
				component.anchoredPosition = new Vector2(-1.5f, -42f);
			}
		}
		else
		{
			m_scoreTxt.transform.parent.SetActiveSafely(_1: true);
			if (component.anchoredPosition.y + 82f != float.Epsilon)
			{
				component.anchoredPosition = new Vector2(-1.5f, -82f);
			}
		}
	}

	public void UpdateRankState(GuildBattleStage _1, int _1, int _1)
	{
		bool num = _1 > GuildBattleStage.Battle_4 || _1 >= GuildBattleMainUIUtil.GetBattleGroupMaxScore();
		string text = "Normal";
		if (num)
		{
			if (_1 == 0)
			{
				text = "Rank1";
			}
			if (_1 == 1)
			{
				text = "Rank2";
			}
			if (_1 == 2)
			{
				text = "Rank3";
			}
			if (_1 == 3)
			{
				text = "Rank4";
			}
			if (_1 == 4)
			{
				text = "Rank5";
			}
		}
		m_rankCtrl.SetToUIStateExtra(text, false, false);
	}

	public void PlayFirstReachTargetFx()
	{
		if (null != m_reachTargetFxParent && m_reachTargetFxParent.childCount < 1)
		{
			GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/FX_Gonghuizhan_zhongdian_01.prefab"), m_reachTargetFxParent).GetComponent<CommonUIStateController>().SetToUIStateExtra("Show");
		}
	}

	public void PlayIdleAnimation()
	{
		string text = "fine_blue_idle";
		if (m_defendRank <= 0)
		{
			text = ((!isMy) ? "fine_red_idle" : "fine_blue_idle");
		}
		else
		{
			text = ((!isMy) ? "bad_red_idle" : "bad_blue_idle");
		}
		Color color = ((GuildBattleMainUIUtil.isDeploy() && !isMy) ? new Color(0.639216f, 0.639216f, 0.639216f) : Color.white);
		m_animatorCtrl.SetColor(color);
		m_animatorCtrl.PlayInternal(text, true, 0, 0f, true);
	}

	public void PlayWalkAnimation()
	{
		string text = "fine_blue_walk";
		if (m_defendRank <= 0)
		{
			text = ((!isMy) ? "fine_red_walk" : "fine_blue_walk");
		}
		else
		{
			text = ((!isMy) ? "bad_red_walk" : "bad_blue_walk");
		}
		m_animatorCtrl.SetColor(Color.white);
		m_animatorCtrl.PlayInternal(text, true, 0, 0f, true);
	}

	private void PlayRankState()
	{
		if (m_defendRank > 1 && m_defendRank < 4)
		{
			m_stateCtrl.SetToUIStateExtra(m_stateStr.get_Item(m_defendRank), false, false);
		}
		else if (GuildBattleMainUIUtil.isDeploy() && isMy)
		{
			m_stateCtrl.SetToUIStateExtra("Construction", false, false);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra(m_stateStr.get_Item(0), false, false);
		}
	}

	private void OnItemClick()
	{
		if (m_itemClickCb != null)
		{
			m_itemClickCb(isMy, m_stage, otherGuildIdx);
		}
	}
}
