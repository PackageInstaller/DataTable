using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class LerpMoveEngine : ItemMoveEngine
{
	private float m_Duration;

	private float m_CurTime;

	private EEaseInOutType m_LerpStyle;

	protected override void Reset()
	{
		m_Duration = 0f;
		m_CurTime = 0f;
		m_LerpStyle = EEaseInOutType.EaseInOut;
	}

	public override void Init(MoveEngineInitData data)
	{
		LerpMoveEngineInitData lerpMoveEngineInitData = data as LerpMoveEngineInitData;
		m_Duration = lerpMoveEngineInitData.LerpTime;
		m_CurTime = 0f;
		m_LerpStyle = lerpMoveEngineInitData.LerpStyle;
	}

	protected override void OnUpdate(float dTime)
	{
		m_CurTime += dTime;
	}

	public override Vector3 GetMoveVector(ItemMoveNavigator navigator)
	{
		float num = 0f;
		num = ((m_Duration != 0f) ? GameplayMathUtil.GetAlpha(m_CurTime, m_Duration, m_LerpStyle) : 1f);
		return navigator.GetSamplePosition(num) - navigator.GpsInfo.CurrentPos;
	}

	public override bool IsCompleted(ItemMoveNavigator navigator)
	{
		return m_CurTime >= m_Duration;
	}
}
