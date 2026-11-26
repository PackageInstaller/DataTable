using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class SimulateMoveEngine : ItemMoveEngine
{
	private float m_Speed;

	public override void Init(MoveEngineInitData data)
	{
		m_Speed = 0f;
		if (data is SimulateMoveEngineInitData simulateMoveEngineInitData)
		{
			m_Speed = simulateMoveEngineInitData.speed;
		}
	}

	protected override void OnUpdate(float dTime)
	{
	}

	public override Vector3 GetMoveVector(ItemMoveNavigator navigator)
	{
		Vector3 expectWay = navigator.GetExpectWay();
		if (m_Speed > 0f && expectWay.sqrMagnitude > 0f)
		{
			return expectWay.normalized * m_Speed;
		}
		return expectWay;
	}

	protected override void Reset()
	{
		m_Speed = 0f;
	}
}
