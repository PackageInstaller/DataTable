using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneMoveLimitEfx
{
	private Action m_actionOnEnd;

	private BattleSceneMoveLimitEfxView m_view;

	private Grid2D m_curGridPos = Grid2D.Null;

	private Grid2D m_targetGridPos;

	private Vector2 m_efxSize;

	private int m_efxId;

	private float m_curTime;

	private bool m_isLerping;

	private long m_efxInstanceId;

	private bool m_isViewInited;

	public void Init(ConfigDataBattleSceneInfo _1)
	{
		if (_1.OnlyForwardBackward.GetValueSafely(0, 0) > 0)
		{
			m_efxId = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_OnlyForwardBackwardDefaultLimitEfxId);
			int valueSafely = _1.OnlyForwardBackward.GetValueSafely(2, 0);
			int valueSafely2 = _1.OnlyForwardBackward.GetValueSafely(3, 0);
			m_efxSize = new Vector2(valueSafely, valueSafely2);
		}
	}

	public void UnInit()
	{
		m_efxId = 0;
		UnInitView();
	}

	public void Reset()
	{
		UnInitView();
	}

	public void SetEfxActive(bool _1)
	{
		if (_1)
		{
			InitView();
		}
		m_view.SetActiveSafely(_1);
	}

	public void SetEfxPos(Vector3 _1)
	{
		InitView();
		if (m_view != null)
		{
			m_view.transform.position = _1;
		}
	}

	public void SetEfxPos(Grid2D _1)
	{
		SetEfxPos(Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1));
	}

	public void StartMove(Grid2D _1, bool _1, Action _1)
	{
		m_actionOnEnd = _1;
		if (Grid2D._0024ZEb(_1, Grid2D.Null))
		{
			SetEfxActive(_1: false);
			m_curGridPos = _1;
			m_isLerping = false;
			NotifyOnEnd();
		}
		else if (!_1 || Grid2D._0024ZEb(m_curGridPos, Grid2D.Null) || Grid2D._0024ZEb(m_curGridPos, _1))
		{
			SetEfxActive(_1: true);
			m_curGridPos = _1;
			m_isLerping = false;
			SetEfxPos(_1);
			NotifyOnEnd();
		}
		else
		{
			m_targetGridPos = _1;
			m_isLerping = true;
			m_curTime = 0f;
		}
	}

	private void InitView()
	{
		if (m_isViewInited)
		{
			return;
		}
		m_isViewInited = true;
		if (!(m_view != null) && m_efxId > 0)
		{
			m_efxInstanceId = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
			{
				EfxId = m_efxId,
				Offset = Vector3.zero,
				MapType = MapType.E_MAIN
			});
			Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(m_efxInstanceId);
			if (effect != null)
			{
				m_view = effect.gameObject.GetOrAddComponent<BattleSceneMoveLimitEfxView>();
			}
			if (m_view != null)
			{
				m_view.Init(m_efxSize);
			}
			Singleton<TickManager>.Instance.RegisterGlobalTick(OnTick);
		}
	}

	public void UnInitView()
	{
		if (m_isViewInited)
		{
			m_isViewInited = false;
			Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(m_efxInstanceId);
			Singleton<TickManager>.Instance.UnregisterGlobalTick(OnTick);
			m_efxInstanceId = 0L;
			m_view = null;
			m_curGridPos = Grid2D.Null;
			m_isLerping = false;
			m_actionOnEnd = null;
		}
	}

	private void OnTick(float _1)
	{
		if (m_isLerping)
		{
			bool flag = false;
			m_curTime += _1;
			float moveLimitEfxMoveTime = BattlePipelineTimeSetting.Instance.m_moveLimitEfxMoveTime;
			if (m_curTime >= moveLimitEfxMoveTime)
			{
				m_curTime = moveLimitEfxMoveTime;
				flag = true;
			}
			float t = 1f;
			if (moveLimitEfxMoveTime > float.Epsilon)
			{
				t = m_curTime / moveLimitEfxMoveTime;
			}
			Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(m_curGridPos);
			Vector3 posFollowGrid2D2 = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(m_targetGridPos);
			SetEfxPos(Vector3.Lerp(posFollowGrid2D, posFollowGrid2D2, t));
			if (flag)
			{
				m_isLerping = false;
				m_curGridPos = m_targetGridPos;
				NotifyOnEnd();
			}
		}
	}

	private void NotifyOnEnd()
	{
		if (m_actionOnEnd != null)
		{
			Action actionOnEnd = m_actionOnEnd;
			m_actionOnEnd = null;
			actionOnEnd();
		}
	}
}
