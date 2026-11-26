using Azur.Core.MMap;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

internal sealed class BattleQTETimeScaleScope
{
	private int m_TimeScaleIndex = -1;

	public void Start(ConfigBattleQTEBehaviorData data)
	{
		Stop();
		float timeScale = GetTimeScale(data);
		if (!(timeScale <= 0f) && !AzurWorld.Instance.IsMulitPlayerOnlineMode && !BattleManager.IsInKiBoBattle())
		{
			m_TimeScaleIndex = TimeScaleManager.SetGlobalTimeScaleForever(timeScale, data.timeScalePriority);
		}
	}

	public void Stop()
	{
		if (m_TimeScaleIndex != -1)
		{
			TimeScaleManager.RemoveGlobalTimeScale(m_TimeScaleIndex);
			TimeScaleManager.WorldTimeScaleUpdate();
			m_TimeScaleIndex = -1;
		}
	}

	internal static float GetTimeScale(ConfigBattleQTEBehaviorData data)
	{
		switch (data.timeScaleMode)
		{
		case BattleQTETimeScaleMode.AutoTimeScale:
		{
			float num = ((data.qteDuration > 0f) ? data.qteDuration : 1f);
			float num2 = Mathf.Max(0f, (float)data.frameCount / 60f);
			if (!(num2 > 0f))
			{
				return 0f;
			}
			return num2 / num;
		}
		case BattleQTETimeScaleMode.Manual:
			return data.qteTimeScale;
		default:
			if (!data.enableTimeScale)
			{
				return 0f;
			}
			return data.qteTimeScale;
		}
	}
}
