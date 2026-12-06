using System;

namespace GameLogic.GameModules.CombatModule;

public class DCombatMiscManager : IDisposable, DCombatDefine.IFrameUpdator
{
	private Action<float> _timerUpdator;

	private Action<float> _followUpdator;

	protected DCombatMiscManager()
	{
		_timerUpdator = GameTimer.EnterOuterUpdate();
		_followUpdator = FollowTransform.EnterOuterUpdate();
	}

	public void Dispose()
	{
		GameTimer.ExitOuterUpdate();
		GameTimer.Clear(ignoreAction: false);
		_timerUpdator = null;
		SmoothUpdator.ExitOuterUpdate();
		FollowTransform.ExitOuterUpdate();
		_followUpdator = null;
	}

	public int GetTimeScale()
	{
		return 1;
	}

	public void Update(DCombatDefine.FrameWatch time)
	{
		_timerUpdator?.Invoke(time.deltaTime);
		_followUpdator?.Invoke(time.deltaTime);
	}

	public void Play()
	{
	}

	public void Stop()
	{
	}
}
