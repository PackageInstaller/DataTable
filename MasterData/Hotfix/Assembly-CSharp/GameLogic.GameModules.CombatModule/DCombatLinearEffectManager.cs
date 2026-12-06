using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.CombatModule;

public class DCombatLinearEffectManager : IDisposable, DCombatDefine.IFrameUpdator
{
	private Dictionary<uint, DCombatLinearEffect_star> _dictStar = new Dictionary<uint, DCombatLinearEffect_star>();

	private Dictionary<int, DCombatLinearEffect_line> _dictLineLoop = new Dictionary<int, DCombatLinearEffect_line>();

	private Dictionary<int, DCombatLinearEffect_line> _dictLineNotLoop = new Dictionary<int, DCombatLinearEffect_line>();

	private List<uint> _tempRemoveKey_star = new List<uint>();

	private List<int> _tempRemoveKey_line = new List<int>();

	private DCombatLinearEffectManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__LinearBuffAdd>(sig_Combat__LinearBuffAdd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__LinearBuffRemove>(sig_Combat__LinearBuffRemove);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectDestroyOnTimeEnd>(sig_EffectDestroyOnTimeEnd);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__LinearBuffAdd>(sig_Combat__LinearBuffAdd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__LinearBuffRemove>(sig_Combat__LinearBuffRemove);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectDestroyOnTimeEnd>(sig_EffectDestroyOnTimeEnd);
	}

	public int GetTimeScale()
	{
		return 1;
	}

	public void Update(DCombatDefine.FrameWatch time)
	{
		_tempRemoveKey_star.Clear();
		foreach (KeyValuePair<uint, DCombatLinearEffect_star> item in _dictStar)
		{
			if (!item.Value.UpdateMe())
			{
				item.Value.Term();
				_tempRemoveKey_star.Add(item.Key);
			}
		}
		for (int i = 0; i < _tempRemoveKey_star.Count; i++)
		{
			_dictStar.Remove(_tempRemoveKey_star.get_Item(i));
		}
		_tempRemoveKey_line.Clear();
		foreach (KeyValuePair<int, DCombatLinearEffect_line> item2 in _dictLineNotLoop)
		{
			if (!item2.Value.UpdateMe(in_loop: false))
			{
				item2.Value.Term();
				_tempRemoveKey_line.Add(item2.Key);
			}
		}
		for (int j = 0; j < _tempRemoveKey_line.Count; j++)
		{
			_dictLineNotLoop.Remove(_tempRemoveKey_line.get_Item(j));
		}
		_tempRemoveKey_line.Clear();
		foreach (KeyValuePair<int, DCombatLinearEffect_line> item3 in _dictLineLoop)
		{
			if (!item3.Value.UpdateMe(in_loop: true))
			{
				item3.Value.Term();
				_tempRemoveKey_line.Add(item3.Key);
			}
		}
		for (int k = 0; k < _tempRemoveKey_line.Count; k++)
		{
			_dictLineLoop.Remove(_tempRemoveKey_line.get_Item(k));
		}
	}

	public void Play()
	{
	}

	public void Stop()
	{
	}

	private void sig_Combat__LinearBuffAdd(string in_effectName, int in_type, int in_buffId, uint in_charRemoteSerial, uint in_rootRemoteSerial, string in_charBindPoint, string in_rootBindPoint, bool in_loop)
	{
		if (in_effectName.IsNullOrEmpty() || in_charRemoteSerial == 0 || in_charBindPoint.IsNullOrEmpty())
		{
			return;
		}
		switch (in_type)
		{
		case 1:
			if (in_rootRemoteSerial != 0 && !in_rootBindPoint.IsNullOrEmpty())
			{
				if (_dictStar.ContainsKey(in_rootRemoteSerial))
				{
					_dictStar.get_Item(in_rootRemoteSerial).AddCharId(in_charRemoteSerial, in_rootRemoteSerial, in_charBindPoint, in_rootBindPoint, ActionEvent_bullet.EFF_SRC_PATH + in_effectName);
					break;
				}
				DCombatLinearEffect_star dCombatLinearEffect_star = new DCombatLinearEffect_star();
				dCombatLinearEffect_star.AddCharId(in_charRemoteSerial, in_rootRemoteSerial, in_charBindPoint, in_rootBindPoint, ActionEvent_bullet.EFF_SRC_PATH + in_effectName);
				_dictStar.Add(in_rootRemoteSerial, dCombatLinearEffect_star);
			}
			break;
		case 2:
		{
			Dictionary<int, DCombatLinearEffect_line> dictionary = (in_loop ? _dictLineLoop : _dictLineNotLoop);
			if (dictionary.ContainsKey(in_buffId))
			{
				dictionary.get_Item(in_buffId).AddCharId(in_charRemoteSerial, in_charBindPoint, ActionEvent_bullet.EFF_SRC_PATH + in_effectName);
				break;
			}
			DCombatLinearEffect_line dCombatLinearEffect_line = new DCombatLinearEffect_line();
			dCombatLinearEffect_line.AddCharId(in_charRemoteSerial, in_charBindPoint, ActionEvent_bullet.EFF_SRC_PATH + in_effectName);
			dictionary.Add(in_buffId, dCombatLinearEffect_line);
			break;
		}
		}
	}

	private void sig_Combat__LinearBuffRemove(int in_type, int in_buffId, uint in_charRemoteSerial, uint in_rootRemoteSerial)
	{
		if (in_charRemoteSerial == 0 || in_rootRemoteSerial == 0)
		{
			return;
		}
		switch (in_type)
		{
		case 1:
			if (_dictStar.ContainsKey(in_rootRemoteSerial))
			{
				_dictStar.get_Item(in_rootRemoteSerial).RemoveCharId(in_charRemoteSerial);
			}
			break;
		case 2:
			if (_dictLineNotLoop.ContainsKey(in_buffId))
			{
				_dictLineNotLoop.get_Item(in_buffId).RemoveCharId(in_charRemoteSerial);
			}
			if (_dictLineLoop.ContainsKey(in_buffId))
			{
				_dictLineLoop.get_Item(in_buffId).RemoveCharId(in_charRemoteSerial);
			}
			break;
		}
	}

	private void sig_EffectDestroyOnTimeEnd(CommonEffect in_effect)
	{
		if (in_effect == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, DCombatLinearEffect_star> item in _dictStar)
		{
			item.Value.EffectDestroyed(in_effect);
		}
		foreach (KeyValuePair<int, DCombatLinearEffect_line> item2 in _dictLineLoop)
		{
			item2.Value.EffectDestroyed(in_effect);
		}
		foreach (KeyValuePair<int, DCombatLinearEffect_line> item3 in _dictLineNotLoop)
		{
			item3.Value.EffectDestroyed(in_effect);
		}
	}
}
