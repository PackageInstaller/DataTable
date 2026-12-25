using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SmoothChangeSceneLightHandler : SmoothChangeHandlerBase
{
	public BattleSceneOverlay m_sceneOverlay;

	public Color m_fromLightColor;

	public Color m_toLightColor;

	public float m_fromLightIntensity;

	public float m_toLightIntensity;

	protected override void OnChangeProgress(float p1)
	{
		if (!(m_sceneOverlay == null))
		{
			m_sceneOverlay.mLightColor = Color.Lerp(m_fromLightColor, m_toLightColor, p1);
			m_sceneOverlay.mLightIntensity = Mathf.Lerp(m_fromLightIntensity, m_toLightIntensity, p1);
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
	}
}
