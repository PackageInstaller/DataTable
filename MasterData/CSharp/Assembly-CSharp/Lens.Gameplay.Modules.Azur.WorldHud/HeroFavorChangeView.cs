using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class HeroFavorChangeView : HudSysView
{
	private const float TIME_COUNT = 2f;

	private float m_timerCount;

	private HudHeroFavorComponent m_HeroFavorHudComponent => subHudComp as HudHeroFavorComponent;

	public override void OnReset()
	{
		m_timerCount = 0f;
		if (m_HeroFavorHudComponent != null)
		{
			m_HeroFavorHudComponent.HideFavor();
		}
		UpdateSource.RemoveIndependentUpdate(OnUpdate);
		base.OnReset();
	}

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		base.OnGameObjectLoadDone(gameObject);
		m_HeroFavorHudComponent.HideFavor();
		UpdateSource.RemoveIndependentUpdate(OnUpdate);
		UpdateSource.AddIndependentUpdate(OnUpdate, "FavorHud");
	}

	private void OnUpdate()
	{
		if (m_timerCount > 2f)
		{
			m_HeroFavorHudComponent.HideFavor();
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
		if (m_DataHandler.UserToken is EntityCommonToken)
		{
			m_timerCount = 0f;
			m_HeroFavorHudComponent.ShowFavor();
		}
	}
}
