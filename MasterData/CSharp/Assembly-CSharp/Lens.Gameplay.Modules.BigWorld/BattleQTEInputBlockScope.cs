using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

internal sealed class BattleQTEInputBlockScope
{
	private readonly PlayerInputIgnoreHandle m_Handle = new PlayerInputIgnoreHandle();

	private bool m_Started;

	public void Start(ConfigBattleQTEBehaviorData data)
	{
		if (!m_Started)
		{
			if (data.blockMove)
			{
				(EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.data.SetPlayerMoveAxis(Vector2.zero);
				m_Handle.IgnoreInput(EPlayerInputType.ignoreMove);
			}
			if (data.blockAttack)
			{
				m_Handle.IgnoreInput(EPlayerInputType.ignoreAttack);
			}
			if (data.blockEvade)
			{
				m_Handle.IgnoreInput(EPlayerInputType.ignoreEvade);
			}
			if (data.blockSkill)
			{
				m_Handle.IgnoreInput(EPlayerInputType.ignoreSkill);
			}
			if (data.blockCountermeasures)
			{
				m_Handle.IgnoreInput(EPlayerInputType.ignoreCountermeasures);
			}
			m_Started = true;
		}
	}

	public void Stop()
	{
		if (m_Started)
		{
			m_Handle.OnReset();
			m_Started = false;
		}
	}
}
