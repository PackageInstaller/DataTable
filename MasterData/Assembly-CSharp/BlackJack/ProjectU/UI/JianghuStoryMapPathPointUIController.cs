using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuStoryMapPathPointUIController : UIControllerBase
{
	private int m_nextLevlId;

	private float m_clockTime = 0.001f;

	private CliqueChallengeMode m_mode;

	private JianghuStoryMapPathPointParam m_param;

	private Button m_button;

	[AutoBind("./Path/PlayerDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerDummy;

	[AutoBind("./Path", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_pathStateCtrl;

	public CommonUIStateController m_signStateCtrl;

	public GameObject m_currentObj;

	public bool IsEmptyPoint
	{
		get
		{
			if (m_param == null)
			{
				return true;
			}
			return ConfigId == 0;
		}
	}

	public int ConfigId
	{
		get
		{
			if (m_param == null)
			{
				return 0;
			}
			if (m_mode == CliqueChallengeMode.CliqueChallengeMode_Challenge)
			{
				return m_param.ChallengeBattleId;
			}
			if (m_param.NormalEventId != 0 && !JianghuPracticeUtil.IsLevelPass(m_param.NormalEventId))
			{
				return m_param.NormalEventId;
			}
			if (m_param.NormalBattleId == 0)
			{
				return m_param.NormalEventId;
			}
			return m_param.NormalBattleId;
		}
	}

	public JianghuStoryMapPathPointParam.MoveType NextPointMoveType
	{
		get
		{
			if (!(m_param != null))
			{
				return JianghuStoryMapPathPointParam.MoveType.Move;
			}
			return m_param.NextPointMoveType;
		}
	}

	private bool IsTimeLock { get; set; }

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init(JianghuStoryMapPathPointParam p1)
	{
		m_param = p1;
		m_button = gameObject.GetComponent<ButtonEx>();
		if (m_button == null)
		{
			gameObject.AddComponent<EmptyImage>();
			m_button = gameObject.AddComponent<Button>();
		}
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void InitSign(GameObject p1)
	{
		m_signStateCtrl = p1.GetComponent<CommonUIStateController>();
		m_currentObj = p1.FindChild("CurrentImage");
		m_currentObj.SetActiveSafely(p2: false);
		GameObject gameObject = m_currentObj.FindChild("Text");
		if (gameObject != null)
		{
			ButtonEx component = gameObject.GetComponent<ButtonEx>();
			if (component != null)
			{
				component.onClick.AddListener(OnButtonClick);
			}
		}
		m_signStateCtrl.gameObject.transform.localPosition = base.gameObject.transform.localPosition;
	}

	private void Update()
	{
		m_clockTime += Time.deltaTime;
		if (IsTimeLock && m_clockTime >= 0.5f)
		{
			m_clockTime = 0.001f;
			UpdatePathPointState();
		}
	}

	public void UpdateItem(CliqueChallengeMode p1, int p2)
	{
		IsTimeLock = false;
		m_mode = p1;
		if (IsEmptyPoint)
		{
			gameObject.SetActiveSafely(p2: false);
			m_signStateCtrl.gameObject.SetActiveSafely(p2: false);
			return;
		}
		m_nextLevlId = p2;
		gameObject.SetActiveSafely(p2: true);
		m_signStateCtrl.gameObject.SetActiveSafely(p2: true);
		UpdatePathPointState();
		m_clockTime = 0.001f;
	}

	private void UpdatePathPointState()
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(ConfigId);
		IsTimeLock = GameStaticVar.playerContext.GetCurrServerTime() < configDataCliqueChallengeLevelInfo.StartTime;
		CommonUIStateController pathStateCtrl = m_pathStateCtrl;
		string arg = ((configDataCliqueChallengeLevelInfo.IsBossLevel || configDataCliqueChallengeLevelInfo.IsBigPathPoint) ? "Big" : "Small");
		string arg2;
		if (IsPathPointPass() || (IsContainLevel(m_nextLevlId) && !IsTimeLock))
		{
			arg2 = "Active";
		}
		else
		{
			arg2 = (IsTimeLock ? "Lock" : "Inactive");
		}
		pathStateCtrl.SetToUIStateExtra($"{arg}{arg2}", p2: false, p3: false);
		CommonUIStateController signStateCtrl = m_signStateCtrl;
		string p;
		if (configDataCliqueChallengeLevelInfo.IsBossLevel)
		{
			p = "Boss";
		}
		else
		{
			p = ((configDataCliqueChallengeLevelInfo.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent) ? "Event" : "None");
		}
		signStateCtrl.SetToUIStateExtra(p, p2: false, p3: false);
		m_currentObj.SetActiveSafely(IsContainLevel(m_nextLevlId));
	}

	public Vector3 GetPlayerDummyPos()
	{
		if (IsEmptyPoint)
		{
			return gameObject.transform.localPosition;
		}
		return gameObject.transform.localPosition + m_playerDummy.transform.localPosition;
	}

	public bool IsContainLevel(int p1)
	{
		if (m_param == null)
		{
			return false;
		}
		if (p1 == 0)
		{
			return false;
		}
		if (m_mode == CliqueChallengeMode.CliqueChallengeMode_Normal)
		{
			if (m_param.NormalEventId == p1 || m_param.NormalBattleId == p1)
			{
				return true;
			}
		}
		else if (m_mode == CliqueChallengeMode.CliqueChallengeMode_Challenge && m_param.ChallengeBattleId == p1)
		{
			return true;
		}
		return false;
	}

	public bool IsPathPointPass()
	{
		if (m_mode == CliqueChallengeMode.CliqueChallengeMode_Normal)
		{
			if (JianghuPracticeUtil.IsLevelPass(m_param.NormalEventId) && JianghuPracticeUtil.IsLevelPass(m_param.NormalBattleId))
			{
				return true;
			}
		}
		else if (m_mode == CliqueChallengeMode.CliqueChallengeMode_Challenge && JianghuPracticeUtil.IsLevelPass(m_param.ChallengeBattleId))
		{
			return true;
		}
		return false;
	}

	private void OnButtonClick()
	{
		if (!IsEmptyPoint && EventOnButtonClick != null)
		{
			EventOnButtonClick(ConfigId);
		}
	}
}
