using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.HitEffect;
using Lens.Gameplay.Modules.BigWorld.UIEffect;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CombatEffectProcessManager
{
	private List<CombatEffectBaseProcess> m_processes = new List<CombatEffectBaseProcess>(8);

	public float bullet_fixed_deltaTime { get; private set; }

	public void Initialize()
	{
		m_processes.Add(new CombatEffectHitProcess());
		m_processes.Add(new CombatShieldRefreshProcess());
		m_processes.Add(new SkillUIEventProcess());
		for (int i = 0; i < m_processes.Count; i++)
		{
			m_processes.get_Item(i).Initialize();
		}
		BattleConfigData data = BattleConfigManager.Data;
		DeviceGradingManager.EDeviceGrade deviceGrade = DeviceGradingManager.deviceGrade;
		int num = 30;
		switch (deviceGrade)
		{
		case DeviceGradingManager.EDeviceGrade.Low:
			num = Mathf.Min(data.bulletHitFrameForLow, 30);
			break;
		case DeviceGradingManager.EDeviceGrade.Medium:
			num = Mathf.Min(data.bulletHitFrameForMedium, 30);
			break;
		case DeviceGradingManager.EDeviceGrade.High:
			num = Mathf.Min(data.bulletHitFrameForHigh, 30);
			break;
		case DeviceGradingManager.EDeviceGrade.Ultra:
			num = Mathf.Min(data.bulletHitFrameForPerfect, 30);
			break;
		}
		bullet_fixed_deltaTime = 1f / (float)num;
	}

	public void Start()
	{
		for (int i = 0; i < m_processes.Count; i++)
		{
			m_processes.get_Item(i).Start();
		}
	}

	public void Update()
	{
		if (!TimeManager.pause)
		{
			for (int i = 0; i < m_processes.Count; i++)
			{
				m_processes.get_Item(i).Update();
			}
		}
	}

	public void LateUpdate()
	{
		if (!TimeManager.pause)
		{
			for (int i = 0; i < m_processes.Count; i++)
			{
				m_processes.get_Item(i).LateUpdate();
			}
		}
	}

	public void Clear()
	{
		for (int i = 0; i < m_processes.Count; i++)
		{
			m_processes.get_Item(i).Clear();
		}
	}

	public void Dispose()
	{
		for (int i = 0; i < m_processes.Count; i++)
		{
			m_processes.get_Item(i).Dispose();
		}
		m_processes.Clear();
	}
}
