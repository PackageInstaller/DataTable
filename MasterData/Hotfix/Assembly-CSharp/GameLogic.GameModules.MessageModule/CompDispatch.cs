using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;

namespace GameLogic.GameModules.MessageModule;

public struct CompDispatch : IDynamicData
{
	private GameData_Dispatch _dispatch;

	private GameData_DispatchCharacter _dispatchCharacter;

	private GameData_DispatchSeat _dispatchSeat = null;

	private List<Buddy> _team = new List<Buddy>();

	private long _time;

	private int _reduceTime = 0;

	private int _total = 0;

	private int[] _conds;

	private List<(int type, int cItemId, int count)> _listExtReward = new List<(int, int, int)>();

	private string _id = "";

	public static CompDispatch Default => new CompDispatch(null);

	public string ID => _id;

	public GameData_Dispatch Dispatch => _dispatch;

	public GameData_DispatchCharacter DispatchCharacter => _dispatchCharacter;

	public GameData_DispatchSeat Seat => _dispatchSeat;

	public List<Buddy> Team => _team;

	public int DispatchId
	{
		get
		{
			if (!Valid())
			{
				return 0;
			}
			if (_dispatch == null)
			{
				return _dispatchCharacter.ID;
			}
			return _dispatch.ID;
		}
	}

	public long Rest => (long)Mathf.Max(0f, _total * 60 - _reduceTime - (Singleton<GameOnlineManager>.Get().ApiServerTimeSec - _time));

	public int[] Conds => _conds;

	public List<(int type, int cItemId, int count)> ExtRewards => _listExtReward;

	public CompDispatch(ProtoData_Dispatch_fullData proto)
	{
		if (proto != null)
		{
			_id = proto.id;
			_time = proto.startAt;
			if (proto.conds != null)
			{
				_conds = new int[proto.conds.Length];
				for (int i = 0; i < proto.conds.Length; i++)
				{
					_conds[i] = proto.conds[i];
				}
			}
			else
			{
				_conds = null;
			}
			if (proto.listExtReward != null)
			{
				for (int j = 0; j < proto.listExtReward.Count; j++)
				{
					_listExtReward.Add(proto.listExtReward.get_Item(j));
				}
			}
			if (proto.seat == 0)
			{
				_dispatch = null;
				_dispatchCharacter = Singleton<DataHub>.Get().GetData<GameData_DispatchCharacter>(proto.dispatchId);
				if (_dispatchCharacter != null)
				{
					_dispatchSeat = Singleton<DispatchManager>.Get().GetEntrySeat(_dispatchCharacter.map, proto.seat);
					_total = _dispatchCharacter.time;
				}
			}
			else
			{
				_dispatchCharacter = null;
				_dispatch = Singleton<DataHub>.Get().GetData<GameData_Dispatch>(proto.dispatchId);
				if (_dispatch != null)
				{
					_dispatchSeat = Singleton<DispatchManager>.Get().GetEntrySeat(_dispatch.map, proto.seat);
					_total = _dispatch.time;
				}
			}
			if (proto.team == null)
			{
				return;
			}
			BuddySystem buddySubSystem = Singleton<PlayerManager>.Get().Master.BuddySubSystem;
			for (int k = 0; k < proto.team.Length; k++)
			{
				Buddy buddy = buddySubSystem.GetBuddy(proto.team[k]);
				if (buddy != null)
				{
					_team.Add(buddy);
				}
			}
			if (_dispatch == null || _conds == null)
			{
				return;
			}
			for (int l = 0; l < _listExtReward.Count; l++)
			{
				if (_listExtReward.get_Item(l).Item1 == 2 && l < _conds.Length)
				{
					GameData_DispatchCondition data = Singleton<DataHub>.Get().GetData<GameData_DispatchCondition>(_conds[l]);
					if (data != null && Singleton<DispatchManager>.Get().CheckDispatchCond((DispatchCondType)data.type, data.key, data.value, _team))
					{
						_reduceTime += _listExtReward.get_Item(l).Item3 * 60;
					}
				}
			}
		}
		else
		{
			_time = 0L;
			_dispatch = null;
			_dispatchCharacter = null;
			_conds = null;
		}
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Dispatch;
	}

	public bool Valid()
	{
		if (_dispatch != null || _dispatchCharacter != null)
		{
			return _dispatchSeat != null;
		}
		return false;
	}

	public void Dispose()
	{
		_dispatch = null;
		_dispatchCharacter = null;
		_dispatchSeat = null;
		_team.Clear();
		_team = null;
		_listExtReward.Clear();
		_listExtReward = null;
		_conds = null;
		_time = 0L;
	}
}
