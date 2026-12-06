using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgress_buffCreate : TaskProgress
{
	private string _charAlias = "";

	private string _buffAlias = "";

	public string BuffAlias
	{
		get
		{
			if (_buffAlias.IsNullOrEmpty())
			{
				string[] array = _trait.y.Split("$");
				if (array.Length >= 1)
				{
					_buffAlias = array[0];
				}
				if (array.Length >= 2)
				{
					_charAlias = array[1];
				}
			}
			return _buffAlias;
		}
	}

	public TaskProgress_buffCreate()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(sig_Flush_Buff_Start);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(sig_Flush_Buff_Start);
	}

	private void sig_Flush_Buff_Start(DCombater dc, int id, GameData_Buff buff)
	{
		if (dc == null || dc.BindChar == null || dc.BindChar.Data == null || buff == null || !buff.buffAlias.Contains(BuffAlias) || (!_charAlias.IsNullOrEmpty() && !dc.BindChar.Data.alias.Contains(_charAlias)))
		{
			return;
		}
		foreach (KeyValuePair<int, tpInfo> item in _dictInfo)
		{
			tpInfo value = item.Value;
			if (value.Progress < value.Goal)
			{
				value.Progress++;
				proto_Task_updateProgress(item.Key, value.Progress);
			}
		}
	}
}
