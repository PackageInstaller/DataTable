using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class HeroExpChangeView : HudSysView
{
	private const float TIME_COUNT = 1f;

	private HudHeroExpComponent m_ExpHudComponent;

	private int m_CurLevel;

	private int m_CurExp;

	private bool firstInit;

	private int m_waitExp;

	private float m_timerCount;

	public override void OnReset()
	{
		base.OnReset();
		m_CurLevel = 0;
		m_CurExp = 0;
		m_waitExp = 0;
		m_timerCount = 0f;
		if (m_ExpHudComponent != null)
		{
			m_ExpHudComponent.HideExp();
			m_ExpHudComponent = null;
		}
		firstInit = false;
		UpdateSource.RemoveIndependentUpdate(OnUpdate);
	}

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		base.OnGameObjectLoadDone(gameObject);
		m_ExpHudComponent = subHudComp as HudHeroExpComponent;
		UpdateSource.RemoveIndependentUpdate(OnUpdate);
		UpdateSource.AddIndependentUpdate(OnUpdate, "ExpHud");
	}

	private void OnUpdate()
	{
		if (m_waitExp > 0)
		{
			if (m_timerCount > 1f)
			{
				m_DataHandler.SetVisible(visble: true, WorldHudDefine.EHudHideReason.ExpAnimEnd);
				m_ExpHudComponent.ShowExp(m_waitExp);
				m_timerCount = 0f;
				m_waitExp = 0;
			}
		}
		else
		{
			if (m_ExpHudComponent.gameObject.activeSelf && !m_ExpHudComponent.anim.isPlaying)
			{
				m_DataHandler.SetVisible(visble: false, WorldHudDefine.EHudHideReason.ExpAnimEnd);
			}
			if (m_timerCount > 10f)
			{
				m_DataHandler.UnRegisterSelf();
			}
		}
		m_timerCount += Time.deltaTime;
	}

	public override void RefreshView()
	{
		base.RefreshView();
		if (m_DataHandler.UserToken is EntityCommonToken { floatValue: not (<=0f) } entityCommonToken)
		{
			int num = (int)entityCommonToken.floatValue;
			entityCommonToken.floatValue = 0f;
			if (m_timerCount < 0f)
			{
				m_timerCount = 0f;
				m_waitExp = 0;
			}
			m_waitExp += num;
		}
	}

	protected override void SetActive(bool active)
	{
		if (active != m_ExpHudComponent.gameObject.activeSelf)
		{
			base.SetActive(active);
			if (!active)
			{
				m_waitExp = 0;
				m_timerCount = -1f;
				m_ExpHudComponent.HideExp();
			}
		}
	}
}
