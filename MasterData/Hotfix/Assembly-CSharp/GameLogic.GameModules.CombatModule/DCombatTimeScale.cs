using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatTimeScale
{
	private Dictionary<DCombater, List<CombatScaleParam>> _dictCombater = new Dictionary<DCombater, List<CombatScaleParam>>();

	private List<CombatScaleParam> _listSceneScale = new List<CombatScaleParam>();

	private List<DCombater> _tmpRemoveCombaters = new List<DCombater>();

	public void Reset()
	{
		foreach (KeyValuePair<DCombater, List<CombatScaleParam>> item in _dictCombater)
		{
			item.Key.SetCombatScaleTime(1f);
		}
		MonoSingleton<EffectMgr>.Get().CombatScaleTime(1f);
		_dictCombater.Clear();
		_listSceneScale.Clear();
		_tmpRemoveCombaters.Clear();
	}

	public void Tick(float in_deltaTime)
	{
		if (_dictCombater.Count == 0 && _listSceneScale.Count == 0)
		{
			return;
		}
		_tmpRemoveCombaters.Clear();
		foreach (KeyValuePair<DCombater, List<CombatScaleParam>> item in _dictCombater)
		{
			float combatScaleTime = tickTimeScale(in_deltaTime, item.Value);
			item.Key.SetCombatScaleTime(combatScaleTime);
			if (item.Value.Count == 0)
			{
				_tmpRemoveCombaters.Add(item.Key);
			}
		}
		for (int i = 0; i < _tmpRemoveCombaters.Count; i++)
		{
			_dictCombater.Remove(_tmpRemoveCombaters.get_Item(i));
		}
		if (MonoSingleton<EffectMgr>.Valid() && _listSceneScale.Count > 0)
		{
			float scale = tickTimeScale(in_deltaTime, _listSceneScale);
			if (_listSceneScale.Count == 0)
			{
				MonoSingleton<EffectMgr>.Get().CombatScaleTime(1f);
			}
			else
			{
				MonoSingleton<EffectMgr>.Get().CombatScaleTime(scale);
			}
		}
	}

	public void AddCombaterScale(DCombater in_combater, float in_scale, float in_length, int in_prior)
	{
		if ((MonoSingleton<VGMain>.Get().InDevPlay || (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && !MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().IsRecordStopped)) && in_combater != null && in_length != 0f)
		{
			CombatScaleParam combatScaleParam = new CombatScaleParam();
			combatScaleParam.Scale = in_scale;
			combatScaleParam.Prior = in_prior;
			combatScaleParam.Length = in_length;
			combatScaleParam.TimeLeft = in_length;
			if (!_dictCombater.ContainsKey(in_combater))
			{
				_dictCombater.Add(in_combater, new List<CombatScaleParam> { combatScaleParam });
			}
			else
			{
				_dictCombater.get_Item(in_combater).Add(combatScaleParam);
			}
		}
	}

	public void RemoveCombaterScale(DCombater in_combater, float in_scale, float in_length, int in_prior)
	{
		if (in_combater == null || !_dictCombater.ContainsKey(in_combater))
		{
			return;
		}
		for (int i = 0; i < _dictCombater.get_Item(in_combater).Count; i++)
		{
			CombatScaleParam combatScaleParam = _dictCombater.get_Item(in_combater).get_Item(i);
			if (combatScaleParam.Prior == in_prior && combatScaleParam.Scale.AlmostSame(in_scale) && combatScaleParam.Length.AlmostSame(in_length))
			{
				_dictCombater.get_Item(in_combater).RemoveAt(i);
				if (_dictCombater.get_Item(in_combater).Count == 0)
				{
					in_combater.SetCombatScaleTime(1f);
				}
				break;
			}
		}
	}

	public void RemoveCombaterScale(DCombater in_combater)
	{
		if (in_combater != null)
		{
			in_combater.SetCombatScaleTime(1f);
			if (_dictCombater.ContainsKey(in_combater))
			{
				_dictCombater.Remove(in_combater);
			}
		}
	}

	public void AddSceneScale(float in_scale, float in_length, int in_prior)
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && !MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().IsRecordStopped)
		{
			CombatScaleParam combatScaleParam = new CombatScaleParam();
			combatScaleParam.Scale = in_scale;
			combatScaleParam.Prior = in_prior;
			combatScaleParam.Length = in_length;
			combatScaleParam.TimeLeft = in_length;
			_listSceneScale.Add(combatScaleParam);
		}
	}

	private float tickTimeScale(float in_deltaTime, List<CombatScaleParam> mo_list)
	{
		float result = 1f;
		if (mo_list != null)
		{
			int num = int.MinValue;
			for (int num2 = mo_list.Count - 1; num2 >= 0; num2--)
			{
				CombatScaleParam combatScaleParam = mo_list.get_Item(num2);
				if (combatScaleParam.Length.AlmostSame(-1f))
				{
					if (combatScaleParam.Prior > num)
					{
						num = combatScaleParam.Prior;
						result = combatScaleParam.Scale;
					}
				}
				else
				{
					combatScaleParam.TimeLeft -= in_deltaTime;
					if (combatScaleParam.TimeLeft < 0f)
					{
						mo_list.RemoveAt(num2);
					}
					else if (combatScaleParam.Prior > num)
					{
						num = combatScaleParam.Prior;
						result = combatScaleParam.Scale;
					}
				}
			}
		}
		return result;
	}
}
