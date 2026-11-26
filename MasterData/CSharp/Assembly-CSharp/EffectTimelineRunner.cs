using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Tools.SkillEditor;
using UnityEngine;
using UnityEngine.Timeline;

public class EffectTimelineRunner : MonoBehaviour, ITimeControl
{
	public EffectBehaviorData effectBehaviorData;

	public Transform characterTransform;

	public float effectOffset;

	private GameObject m_effectObj;

	private EffectBehaviorControl m_effectBehaviorControl;

	public void SetTime(double time)
	{
	}

	public void OnControlTimeStart()
	{
	}

	public void OnControlTimeStop()
	{
		if ((bool)m_effectObj)
		{
			m_effectBehaviorControl?.Stop();
			Object.DestroyImmediate(m_effectBehaviorControl);
			m_effectBehaviorControl = null;
			Object.DestroyImmediate(m_effectObj);
			m_effectObj = null;
		}
	}
}
