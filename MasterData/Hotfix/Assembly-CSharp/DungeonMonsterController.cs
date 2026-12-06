using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;
using behaviac;

public class DungeonMonsterController : Agent
{
	public int CanAttMonCounter;

	public int CanAttMonInterval;

	public int CanAttMonNum;

	public float CanInvokeCounterAttackCD;

	public bool IsControllerInitial;

	private double _lastThink;

	private List<DCombater> _listWaitAttack = new List<DCombater>();

	private List<DCombater> _listWaitRemove = new List<DCombater>();

	private bool _canSetNextGroupTime = true;

	private float _nextGroupBeginTime;

	private bool _end;

	private List<DCombater> _listCharGroupList = new List<DCombater>();

	private List<int> _listMonsterIds = new List<int>();

	public int weakLevel;

	public int weakCount;

	private List<DCombater> _listWaitCanInvokeCounterAttack = new List<DCombater>();

	private List<DCombater> _listWaitCanInvokeCounterAttackRemove = new List<DCombater>();

	private bool _canSetNextCanInvokeCounterGroupTime = true;

	private float _nextGroupCanInvokeCounterBeginTime;

	public List<int> dungeonGenList => _listMonsterIds;

	public int GetDungeonCanAttMonInterval()
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
		{
			float canAttGroupInterval = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().CanAttGroupInterval;
			float num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_LEVELMONSTERCONTROLLER_SEARCHTIME).ToFloat10000();
			if (!(num > 0f))
			{
				return 0;
			}
			return (int)Math.Ceiling(canAttGroupInterval / num);
		}
		return 0;
	}

	public int GetDungeonCanAttMonNum()
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
		{
			int canAttMonNum = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().CanAttMonNum;
			if (canAttMonNum <= 0)
			{
				return 0;
			}
			return canAttMonNum;
		}
		return 0;
	}

	public void FindMonsterCanAttack()
	{
		for (int num = _listWaitAttack.Count - 1; num >= 0; num--)
		{
			if (_listWaitAttack.get_Item(num) == null)
			{
				_listWaitAttack.RemoveAt(num);
			}
		}
		for (int num2 = _listWaitRemove.Count - 1; num2 >= 0; num2--)
		{
			if (_listWaitRemove.get_Item(num2) == null)
			{
				_listWaitRemove.RemoveAt(num2);
			}
		}
		if (_listWaitAttack.Count == 0)
		{
			return;
		}
		int num3 = Mathf.Min(GetDungeonCanAttMonNum(), _listWaitAttack.Count);
		if (num3 == 0)
		{
			return;
		}
		int num4 = 0;
		for (int num5 = num3 - 1; num5 >= 0; num5--)
		{
			DCombater dCombater = _listWaitAttack.get_Item(num5);
			if ((!dCombater.Valid || !dCombater.Alive || dCombater.HasBuffOfAliasList(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_MONSTERCONTROLLER_REMOVELIST_BUFFALIAS)) || dCombater.State == DCombatDefine.State.Hit || dCombater.State == DCombatDefine.State.Status || dCombater.State == DCombatDefine.State.Fail) && !_listWaitRemove.Contains(dCombater))
			{
				_listWaitRemove.Add(dCombater);
				num4++;
			}
		}
		if (num4 == _listWaitRemove.Count)
		{
			_canSetNextGroupTime = false;
		}
		if (_listWaitRemove.Count >= num3)
		{
			if (_canSetNextGroupTime)
			{
				_nextGroupBeginTime = GLMisc.GetFrameTime();
			}
			for (int i = 0; i < _listWaitRemove.Count; i++)
			{
				_listWaitAttack.Remove(_listWaitRemove.get_Item(i));
			}
			_listWaitRemove.Clear();
		}
	}

	public void FindMonsterCanInvokeCounterAttack()
	{
		for (int num = _listWaitCanInvokeCounterAttack.Count - 1; num >= 0; num--)
		{
			if (_listWaitCanInvokeCounterAttack.get_Item(num) == null)
			{
				_listWaitCanInvokeCounterAttack.RemoveAt(num);
			}
		}
		for (int num2 = _listWaitCanInvokeCounterAttackRemove.Count - 1; num2 >= 0; num2--)
		{
			if (_listWaitCanInvokeCounterAttackRemove.get_Item(num2) == null)
			{
				_listWaitCanInvokeCounterAttackRemove.RemoveAt(num2);
			}
		}
		if (_listWaitCanInvokeCounterAttack.Count == 0)
		{
			return;
		}
		int num3 = 1;
		if (num3 == 0)
		{
			return;
		}
		float num4 = -1f;
		int num5 = 0;
		for (int num6 = num3 - 1; num6 >= 0; num6--)
		{
			DCombater dCombater = _listWaitCanInvokeCounterAttack.get_Item(num6);
			if ((!dCombater.Valid || !dCombater.Alive || dCombater.HasBuffOfAliasList(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_MONSTERCONTROLLER_REMOVELIST_BUFFALIAS)) || dCombater.State == DCombatDefine.State.Hit || dCombater.State == DCombatDefine.State.Status || dCombater.State == DCombatDefine.State.Fail) && !_listWaitCanInvokeCounterAttackRemove.Contains(dCombater))
			{
				_listWaitCanInvokeCounterAttackRemove.Add(dCombater);
				num5++;
				num4 = GLMisc.GetFrameTime();
			}
		}
		if (num5 == _listWaitCanInvokeCounterAttackRemove.Count)
		{
			_canSetNextCanInvokeCounterGroupTime = false;
		}
		if (_listWaitCanInvokeCounterAttackRemove.Count >= num3)
		{
			if (_canSetNextCanInvokeCounterGroupTime && num4 < 0f)
			{
				_nextGroupCanInvokeCounterBeginTime = GLMisc.GetFrameTime();
			}
			for (int i = 0; i < _listWaitCanInvokeCounterAttackRemove.Count; i++)
			{
				_listWaitCanInvokeCounterAttack.Remove(_listWaitCanInvokeCounterAttackRemove.get_Item(i));
			}
			_listWaitCanInvokeCounterAttackRemove.Clear();
		}
	}

	public bool CheckControllerLoop()
	{
		bool flag = false;
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			double num = GLMisc.GetFrameTime();
			float num2 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_LEVELMONSTERCONTROLLER_SEARCHTIME).ToFloat10000();
			flag = num - _lastThink >= (double)num2;
			if (flag)
			{
				_lastThink = num;
			}
		}
		return flag;
	}

	private void Awake()
	{
		Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat_AttackApply_request>(sig_AttackApply_request);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat_AttackApply_remove>(sig_AttackApply_remove);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat_CanInvokeCounterApply_request>(sig_CanInvokeCounterApply_request);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat_CanInvokeCounterApply_remove>(sig_CanInvokeCounterApply_remove);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat_ApplyCharGroupList_request>(sig_ApplyCharGroupList_request);
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null)
		{
			string dungeonControlBehavior = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.DungeonControlBehavior;
			if (!string.IsNullOrEmpty(dungeonControlBehavior) && MonoSingleton<BehaviacMgr>.Valid())
			{
				btsetcurrent(dungeonControlBehavior);
			}
		}
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat_AttackApply_request>(sig_AttackApply_request);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat_AttackApply_remove>(sig_AttackApply_remove);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat_CanInvokeCounterApply_request>(sig_CanInvokeCounterApply_request);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat_CanInvokeCounterApply_remove>(sig_CanInvokeCounterApply_remove);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat_ApplyCharGroupList_request>(sig_ApplyCharGroupList_request);
	}

	private void Update()
	{
		if (!_end && btexec() != EBTStatus.BT_RUNNING)
		{
			_end = true;
		}
	}

	public bool IsMeAllowToAttack(DCombater combater)
	{
		if (combater == null || combater.InvalidOrFail)
		{
			return false;
		}
		if (_listWaitRemove.Contains(combater))
		{
			return false;
		}
		if (!MonoSingleton<DungeonSwitchMgr>.Valid() || MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() == null || MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData == null)
		{
			return false;
		}
		float canAttGroupInterval = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().CanAttGroupInterval;
		if (GLMisc.GetFrameTime() - _nextGroupBeginTime < canAttGroupInterval)
		{
			return false;
		}
		int dungeonCanAttMonNum = GetDungeonCanAttMonNum();
		int num = _listWaitAttack.IndexOf(combater);
		if (num >= 0 && num < dungeonCanAttMonNum)
		{
			_canSetNextGroupTime = true;
			return true;
		}
		return false;
	}

	public bool isMeInListWaitAttack(DCombater combater)
	{
		if (combater != null && _listWaitAttack.Contains(combater))
		{
			return true;
		}
		return false;
	}

	public int getSelfIdxInListWaitAttack(DCombater combater)
	{
		int num = -1;
		if (combater != null && _listWaitAttack.Contains(combater))
		{
			num = _listWaitAttack.IndexOf(combater);
		}
		if (num < GetDungeonCanAttMonNum())
		{
			return num;
		}
		return -1;
	}

	public bool IsMeAllowToInvokeCounter(DCombater combater)
	{
		if (combater == null || combater.InvalidOrFail)
		{
			return false;
		}
		if (_listWaitCanInvokeCounterAttackRemove.Contains(combater))
		{
			return false;
		}
		if (!MonoSingleton<DungeonSwitchMgr>.Valid() || MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() == null || MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData == null)
		{
			return false;
		}
		float canInvokeCounterAttackMonInterval = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().CanInvokeCounterAttackMonInterval;
		if (GLMisc.GetFrameTime() - _nextGroupCanInvokeCounterBeginTime < canInvokeCounterAttackMonInterval)
		{
			return false;
		}
		int num = 1;
		int num2 = _listWaitCanInvokeCounterAttack.IndexOf(combater);
		if (num2 >= 0 && num2 < num)
		{
			_canSetNextCanInvokeCounterGroupTime = true;
			return true;
		}
		return false;
	}

	public bool isMeInListWaitInvokeCounter(DCombater combater)
	{
		if (combater != null && _listWaitCanInvokeCounterAttack.Contains(combater))
		{
			return true;
		}
		return false;
	}

	public void AddMonsterIds(List<int> ids)
	{
		_listMonsterIds.Clear();
		_listMonsterIds.AddRange(ids);
	}

	private void sig_AttackApply_request(DCombater combater)
	{
		if (combater != null && !_listWaitAttack.Contains(combater))
		{
			_listWaitAttack.Add(combater);
		}
	}

	private void sig_AttackApply_remove(DCombater combater)
	{
		if (combater != null && !_listWaitRemove.Contains(combater))
		{
			_listWaitRemove.Add(combater);
		}
	}

	private void sig_CanInvokeCounterApply_request(DCombater combater)
	{
		if (combater != null && !_listWaitCanInvokeCounterAttack.Contains(combater))
		{
			_listWaitCanInvokeCounterAttack.Add(combater);
		}
	}

	private void sig_CanInvokeCounterApply_remove(DCombater combater)
	{
		if (combater != null && !_listWaitCanInvokeCounterAttackRemove.Contains(combater))
		{
			_listWaitCanInvokeCounterAttackRemove.Add(combater);
		}
	}

	private void clearCharGroupList()
	{
		if (_listCharGroupList == null)
		{
			return;
		}
		for (int num = _listCharGroupList.Count - 1; num >= 0; num--)
		{
			if (!_listCharGroupList.get_Item(num).Valid || !_listCharGroupList.get_Item(num).Alive)
			{
				_listCharGroupList.RemoveAt(num);
			}
		}
	}

	private void sig_ApplyCharGroupList_request(string charAlias, int numLimit, bool isStackMode, DCombater combater)
	{
		if (combater == null)
		{
			return;
		}
		clearCharGroupList();
		if (_listCharGroupList.Contains(combater) || charAlias.IsNullOrEmpty() || !(combater.BindChar != null) || combater.BindChar.Data == null || combater.BindChar.Data.alias.IsNullOrEmpty() || !combater.BindChar.Data.alias.LineSpliteContain_or(charAlias))
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < _listCharGroupList.Count; i++)
		{
			if (_listCharGroupList.get_Item(i) != null && !_listCharGroupList.get_Item(i).InvalidOrFail && _listCharGroupList.get_Item(i).BindChar != null && _listCharGroupList.get_Item(i).BindChar.Data != null && !_listCharGroupList.get_Item(i).BindChar.Data.alias.IsNullOrEmpty() && _listCharGroupList.get_Item(i).BindChar.Data.alias.LineSpliteContain_or(charAlias))
			{
				num++;
			}
		}
		if (((num < numLimit) & isStackMode) || !isStackMode)
		{
			_listCharGroupList.Add(combater);
		}
	}

	public bool checkCombaterOverLimit(string charAlias, int numLimit, DCombater dcombater)
	{
		clearCharGroupList();
		bool result = false;
		if (!charAlias.IsNullOrEmpty() && _listCharGroupList.Contains(dcombater))
		{
			int num = 0;
			bool flag = false;
			for (int i = 0; i < _listCharGroupList.Count; i++)
			{
				if (_listCharGroupList.get_Item(i) != null && !_listCharGroupList.get_Item(i).InvalidOrFail && _listCharGroupList.get_Item(i).BindChar != null && _listCharGroupList.get_Item(i).BindChar.Data != null && !_listCharGroupList.get_Item(i).BindChar.Data.alias.IsNullOrEmpty() && _listCharGroupList.get_Item(i).BindChar.Data.alias.LineSpliteContain_or(charAlias))
				{
					if (num == 0 && _listCharGroupList.get_Item(i) == dcombater)
					{
						flag = true;
					}
					num++;
				}
			}
			if ((num > numLimit) & flag)
			{
				result = true;
			}
		}
		return result;
	}

	public int GetDungeonResistCountAchieve()
	{
		int result = 0;
		if (weakLevel > 0)
		{
			if (weakLevel == weakCount)
			{
				result = 4;
			}
			else if (weakLevel == 1)
			{
				result = ((weakCount == 2) ? 1 : 2);
			}
			else if (weakLevel == 2)
			{
				result = 3;
			}
		}
		return result;
	}

	public int getCombaterIdxInListByAlias(string charAlias, DCombater dcombater)
	{
		clearCharGroupList();
		int result = -1;
		if (!charAlias.IsNullOrEmpty() && _listCharGroupList.Contains(dcombater))
		{
			int num = 0;
			for (int i = 0; i < _listCharGroupList.Count; i++)
			{
				if (_listCharGroupList.get_Item(i) != null && !_listCharGroupList.get_Item(i).InvalidOrFail && _listCharGroupList.get_Item(i).BindChar != null && _listCharGroupList.get_Item(i).BindChar.Data != null && !_listCharGroupList.get_Item(i).BindChar.Data.alias.IsNullOrEmpty() && _listCharGroupList.get_Item(i).BindChar.Data.alias.LineSpliteContain_or(charAlias))
				{
					if (_listCharGroupList.get_Item(i) == dcombater)
					{
						result = num;
						break;
					}
					num++;
				}
			}
		}
		return result;
	}
}
