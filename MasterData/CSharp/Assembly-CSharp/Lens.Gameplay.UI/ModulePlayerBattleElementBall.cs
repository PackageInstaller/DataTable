using System;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModulePlayerBattleElementBall : UIModule
{
	private const string ACTIVE_BALL = "active_ball";

	private GameObjectBinderWrapBool m_activeBall;

	private const string TRAN_BALL = "tran_ball";

	private const string ANIMATOR = "animator";

	private const string LAYOUT_ELENEMT = "layoutElenemt";

	private RectTransform m_tranBall;

	private Animator m_animator;

	private LayoutElement m_layoutElenemt;

	private TimerComponent m_TimerComponent;

	private Action m_callback;

	private bool m_shouldDeactive;

	public Vector2 m_ballAnchoredPosition
	{
		get
		{
			return m_tranBall.anchoredPosition;
		}
		set
		{
			m_tranBall.anchoredPosition = value;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranBall = bind.GetComponent<RectTransform>("tran_ball");
		m_animator = bind.GetComponent<Animator>("animator");
		m_layoutElenemt = bind.GetComponent<LayoutElement>("layoutElenemt");
		m_activeBall = new GameObjectBinderWrapBool("active_ball", bind);
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		m_activeBall.Value = true;
		m_layoutElenemt.preferredWidth = 40f;
		IgnoreLayout(ignore: false);
	}

	public override void OnClose()
	{
		m_TimerComponent.ClearTimer();
	}

	public override void OnHide()
	{
		m_TimerComponent.ClearTimer();
	}

	private void PlayAnimImmediate(string anim)
	{
		m_animator.Play(anim, 0, 0f);
		if (m_animator.isActiveAndEnabled)
		{
			m_animator.Update(0f);
		}
	}

	public void ShowBall()
	{
		if (m_shouldDeactive || m_callback != null || !m_activeBall.Value)
		{
			OnAnimEnd(-1f);
			SetActiveBall(active: true);
			PlayAnimImmediate("VFX_ball_into");
		}
	}

	public void PlayBallInAnim(Action callback)
	{
		OnAnimEnd(-1f);
		SetActiveBall(active: true);
		PlayAnimInternal("VFX_ball_in", callback, 0.5f, shouldDeactive: false);
	}

	public void PlayBallBoutAnim(Action callback, bool isBurst = false)
	{
		OnAnimEnd(-1f);
		string anim = (isBurst ? "VFX_ball_Bhide" : "VFX_ball_Bout");
		float time = (isBurst ? 0.165f : 0.5f);
		PlayAnimInternal(anim, callback, time, shouldDeactive: true);
	}

	public void PlayBallSoutAnim(Action callback, bool isBurst = false)
	{
		OnAnimEnd(-1f);
		string anim = (isBurst ? "VFX_ball_Sout" : "VFX_ball_Shide");
		float time = (isBurst ? 0.5f : 0.165f);
		PlayAnimInternal(anim, callback, time, shouldDeactive: true);
	}

	public void PlayBallUpAnim(Action callback)
	{
		OnAnimEnd(-1f);
		SetActiveBall(active: true);
		PlayAnimInternal("VFX_ball_up", callback, 0.4f, shouldDeactive: false);
	}

	public void PlayBallUpGotoAnim(Action callback)
	{
		OnAnimEnd(-1f);
		PlayAnimInternal("VFX_ball_up_goto", callback, 0.165f, shouldDeactive: true);
	}

	public void PlayBallBintoAnim(Action callback)
	{
		OnAnimEnd(-1f);
		SetActiveBall(active: true);
		PlayAnimImmediate("VFX_ball_Binto");
		callback?.Invoke();
	}

	private void PlayAnimInternal(string anim, Action callback, float time, bool shouldDeactive)
	{
		PlayAnimImmediate(anim);
		m_shouldDeactive = shouldDeactive;
		m_callback = callback;
		if (m_TimerComponent.FindTimer("PlayBallAnim"))
		{
			m_TimerComponent.RemoveTimer("PlayBallAnim");
		}
		if ((callback != null) | shouldDeactive)
		{
			m_TimerComponent.AddTimerOnce("PlayBallAnim", OnAnimEnd, time);
		}
	}

	private void OnAnimEnd(float interval)
	{
		if (m_shouldDeactive)
		{
			SetActiveBall(active: false);
		}
		Action callback = m_callback;
		m_shouldDeactive = false;
		m_callback = null;
		if (interval < 0f)
		{
			m_TimerComponent.RemoveTimer("PlayBallAnim");
		}
		else
		{
			callback?.Invoke();
		}
	}

	public void IgnoreLayout(bool ignore)
	{
		m_layoutElenemt.ignoreLayout = ignore;
	}

	public void SetActiveBall(bool active)
	{
		m_activeBall.Value = active;
	}
}
