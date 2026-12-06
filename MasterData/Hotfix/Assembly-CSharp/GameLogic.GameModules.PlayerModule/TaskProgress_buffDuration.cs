using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_buffDuration : TaskProgress
{
	private Dictionary<uint, float> _dictBuffDuration = new Dictionary<uint, float>();

	public TaskProgress_buffDuration()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(sig_Flush_BuffDuration_Start);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__FinishBuff>(sig_Flush_BuffDuration_Finish);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__StartBuff>(sig_Flush_BuffDuration_Start);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__FinishBuff>(sig_Flush_BuffDuration_Finish);
	}

	private void sig_Flush_BuffDuration_Start(DCombater dc, int id, GameData_Buff buff)
	{
		if (dc != null && !(dc.BindChar == null) && dc.Camp != Camp.Red && dc.Valid && buff != null && buff.buffAlias.LineSpliteContain_and(_trait.y))
		{
			float frameTime = GLMisc.GetFrameTime();
			if (!_dictBuffDuration.ContainsKey(dc.BindChar.RemoteSerial))
			{
				_dictBuffDuration.Add(dc.BindChar.RemoteSerial, frameTime);
			}
		}
	}

	private void sig_Flush_BuffDuration_Finish(DCombater dc, int id, GameData_Buff buff)
	{
		if (dc != null && !(dc.BindChar == null) && dc.Camp != Camp.Red && dc.Valid && buff != null && _dictBuffDuration.ContainsKey(dc.BindChar.RemoteSerial) && buff.buffAlias.LineSpliteContain_and(_trait.y))
		{
			float duration = GLMisc.GetFrameTime() - _dictBuffDuration.get_Item(dc.BindChar.RemoteSerial);
			CheckUpdateProgress(duration);
			List<DCombatBuff> buffOfAlias = dc.GetBuffOfAlias(_trait.y);
			if (buffOfAlias == null || buffOfAlias.Count <= 0)
			{
				_dictBuffDuration.Remove(dc.BindChar.RemoteSerial);
			}
		}
	}

	private void CheckUpdateProgress(float duration)
	{
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal && duration >= (float)value.Goal)
			{
				proto_Task_updateProgress(item.Key, value.Goal);
			}
		}
	}
}
