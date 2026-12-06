using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__safeTime : DungeonContext_battleStatisticListener
{
	private float _safeTime = -1f;

	private float _lastPlayedVoiceTime;

	public DungeonContext_battleStatisticListener__safeTime()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__UpdateSafeTime>(callBack_Signal_Combat__UpdateSafeTime);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__UpdateSafeTime>(callBack_Signal_Combat__UpdateSafeTime);
	}

	public override int GetValue()
	{
		return (int)_safeTime;
	}

	private void callBack_Signal_Combat__UpdateSafeTime(DCombater in_combater, float safeTime)
	{
		if (in_combater.Valid && in_combater.Alive && in_combater.InManual)
		{
			if (_safeTime < 0f)
			{
				_lastPlayedVoiceTime = safeTime;
			}
			_safeTime = safeTime;
			if (_safeTime - _lastPlayedVoiceTime > 15f)
			{
				in_combater.BindChar.PlaySfxVoice("Prefab/SkillSound/swicth_run_vo");
			}
		}
	}
}
