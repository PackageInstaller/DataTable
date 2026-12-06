using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombaterStateThink : DCombaterState
{
	private float _timeAccumCheck;

	public override byte Priority => 1;

	public override DCombatDefine.State Type => DCombatDefine.State.Think;

	public override DCombatDefine.State Update(float deltaTime_ori, float deltaTime_scaled)
	{
		DCombatDefine.ThinkParams thinkParams = Core.thinkParams;
		if (!string.IsNullOrEmpty(thinkParams.watchOnScript) && !string.IsNullOrEmpty(thinkParams.watchOnFunc))
		{
			_timeAccumCheck += deltaTime_ori;
			if (_timeAccumCheck >= thinkParams.watchOnTimeInterval)
			{
				this.ExecuteScript(thinkParams.watchOnScript, thinkParams.watchOnFunc);
				_timeAccumCheck = 0f;
			}
			if (!Core.BindChar.ActiveModel.InReadyAction() && Core.IsCombaterValid(Core.SearchTarget))
			{
				Vector3 dir = Core.SearchTarget.BindChar.Position - Core.BindChar.Position;
				dir.y = 0f;
				Core.BindChar.Turn(dir, SmoothType.Slow);
			}
		}
		return Type;
	}

	protected override void Begin()
	{
		_timeAccumCheck = 3600f;
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__ThinkBegin>()?.Invoke(Core.Self);
		}
	}

	protected override void End()
	{
		Core.thinkParams.watchOnScript = null;
		Core.thinkParams.watchOnFunc = null;
		if (Core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__ThinkEnd>()?.Invoke(Core.Self);
		}
	}
}
