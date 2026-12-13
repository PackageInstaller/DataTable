using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapPathPointUIController : UIControllerBase
{
	private int m_nextLevelId;

	protected int m_entryId;

	protected float m_clockTime = 0.001f;

	private JianghuStoryMapPathPointParam m_param;

	private Button m_button;

	[AutoBind("./Path/PlayerDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerDummy;

	[AutoBind("./Path", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_pathStateCtrl;

	public CommonUIStateController m_signStateCtrl;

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

	public virtual bool IsDialogueEvent => false;

	public int ConfigId
	{
		get
		{
			if (m_param == null)
			{
				return 0;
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

	protected virtual bool IsBigPoint => false;

	protected virtual bool IsUnlock => GDTribulationMainUtil.IsLevelTimeUnlock(m_entryId, ConfigId);

	protected bool IsTimeLock { get; set; }

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public virtual void Init(int _1, JianghuStoryMapPathPointParam _1, GameObject _1, Vector3 _1)
	{
		m_param = _1;
		m_param.NormalBattleId = _1;
		m_button = gameObject.GetComponent<ButtonEx>();
		if (m_button == null)
		{
			gameObject.AddComponent<EmptyImage>();
			m_button = gameObject.AddComponent<Button>();
		}
		m_button.onClick.AddListener(OnButtonClick);
		m_signStateCtrl = _1.GetComponent<CommonUIStateController>();
		m_signStateCtrl.gameObject.transform.localPosition = gameObject.transform.localPosition;
		gameObject.transform.localPosition = _1;
		_1.gameObject.transform.localPosition = _1;
		foreach (GameObject child in _1.GetChildren())
		{
			child.SetActiveSafely(_1: false);
		}
		foreach (GameObject child2 in m_pathStateCtrl.gameObject.GetChildren())
		{
			child2.SetActiveSafely(_1: false);
		}
		m_playerDummy.SetActiveSafely(_1: false);
		InitScale();
	}

	private void Update()
	{
		OnTick();
	}

	protected virtual void OnTick()
	{
		m_clockTime += Time.deltaTime;
		if (IsTimeLock && m_clockTime >= 0.5f)
		{
			m_clockTime = 0.001f;
			UpdatePathPointState();
		}
	}

	public void UpdateItem(int _1, int _1)
	{
		m_entryId = _1;
		IsTimeLock = false;
		m_nextLevelId = _1;
		m_clockTime = 0.001f;
		UpdatePathPointState();
	}

	protected void InitScale()
	{
		if (!IsEmptyPoint)
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(ConfigId);
			GameObject gameObject = ((m_button != null) ? m_button.targetGraphic.gameObject : null);
			if (!(gameObject == null) && configDataGDTribulationLevelInfo != null && configDataGDTribulationLevelInfo.ScaleParam != null)
			{
				Vector3 localScale = gameObject.transform.localScale;
				localScale.x *= ((configDataGDTribulationLevelInfo.ScaleParam.Count > 0) ? ((float)configDataGDTribulationLevelInfo.ScaleParam.get_Item(0) * 1f / 10f) : 1f);
				localScale.y *= ((configDataGDTribulationLevelInfo.ScaleParam.Count > 1) ? ((float)configDataGDTribulationLevelInfo.ScaleParam.get_Item(1) * 1f / 10f) : 1f);
				gameObject.transform.localScale = localScale;
			}
		}
	}

	protected virtual void UpdatePathPointState()
	{
		gameObject.SetActiveSafely(!IsEmptyPoint);
		m_signStateCtrl.gameObject.SetActiveSafely(!IsEmptyPoint);
		if (IsEmptyPoint)
		{
			return;
		}
		bool isUnlock = IsUnlock;
		bool isBigPoint = IsBigPoint;
		bool flag = IsPathPointPass();
		gameObject.SetActiveSafely(isUnlock);
		if (isUnlock)
		{
			CommonUIStateController pathStateCtrl = m_pathStateCtrl;
			string text;
			if (flag)
			{
				text = (isBigPoint ? "BigActive" : "SmallActive");
			}
			else
			{
				text = (isBigPoint ? "BigInactive" : "SmallInactive");
			}
			pathStateCtrl.SetToUIStateExtra(text);
		}
		m_signStateCtrl.SetToUIStateExtra("None");
	}

	public Vector3 GetPlayerDummyPos()
	{
		if (IsEmptyPoint)
		{
			return gameObject.transform.localPosition;
		}
		return gameObject.transform.localPosition + m_playerDummy.transform.localPosition;
	}

	public bool IsContainLevel(int _1)
	{
		if (m_param == null)
		{
			return false;
		}
		if (_1 == 0)
		{
			return false;
		}
		if (m_param.NormalEventId == _1 || m_param.NormalBattleId == _1)
		{
			return true;
		}
		return false;
	}

	public bool IsPathPointPass()
	{
		if (GDTribulationMainUtil.IsLevelPass(m_entryId, m_param.NormalBattleId))
		{
			return true;
		}
		return false;
	}

	protected virtual void OnButtonClick()
	{
		if (!IsEmptyPoint && EventOnButtonClick != null)
		{
			EventOnButtonClick(ConfigId);
		}
	}
}
