using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleEliteCell : UIModule
{
	private const string GO_ELITE_WEAK = "goEliteWeak";

	private GameObjectBinderWrapBool m_goEliteWeak;

	private const string ROOT = "Root";

	private RectTransform m_root;

	private bool m_canUse = true;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_root = bind.GetComponent<RectTransform>("Root");
		m_goEliteWeak = new GameObjectBinderWrapBool("goEliteWeak", bind);
	}

	public override void Created()
	{
		m_goEliteWeak.Value = false;
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_goEliteWeak.Value = false;
		m_canUse = true;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_canUse = false;
		m_goEliteWeak.Value = false;
		m_timer.ClearTimer();
	}

	public void ShowEffect(float x, float y, RectTransform parentBreakRoot = null)
	{
		if (!(parentBreakRoot == null))
		{
			m_goEliteWeak.Value = true;
			m_canUse = false;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(parentBreakRoot, new Vector2(x, y), CameraManager.uiCamera, out var localPoint);
			m_root.anchoredPosition = localPoint;
			ResetEliteWeakTimer();
			m_timer.AddTimerOnce("EliteWeakTimer", (float deltaTime) =>
			{
				m_goEliteWeak.Value = false;
				m_canUse = true;
			}, 3f);
		}
	}

	public bool GetCanUse()
	{
		return m_canUse;
	}

	private void ResetEliteWeakTimer()
	{
		if (m_timer.FindTimer("EliteWeakTimer"))
		{
			m_timer.RemoveTimer("EliteWeakTimer");
		}
	}
}
