using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class GachaDataManager : IDisposable
{
	private bool _isNotice;

	private long _minRecoverTime = long.MaxValue;

	private float _freeRecoverStartTime;

	private List<ProtoData_Gacha__getPoolList> _listPool = new List<ProtoData_Gacha__getPoolList>();

	public float PassedTime => Time.realtimeSinceStartup - _freeRecoverStartTime;

	public bool HintGacha => PassedTime >= (float)_minRecoverTime;

	public List<ProtoData_Gacha__getPoolList> Pool => _listPool;

	private GachaDataManager()
	{
	}

	public void Dispose()
	{
	}

	public void Update()
	{
		updateMinRecoverTime();
	}

	public static void Proto_GetGachaPoolList(Action finish, bool in_fromLogin = false)
	{
		string url = Proto_Gacha__getPoolList.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Gacha__getPoolList proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				finish?.Invoke();
			}
			else if (!in_fromLogin)
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
			}
		});
	}

	public void RefreshPoolInfo(ProtoData_Gacha__getPoolList[] in_pools)
	{
		_freeRecoverStartTime = Time.realtimeSinceStartup;
		_listPool.Clear();
		if (in_pools != null)
		{
			for (int i = 0; i < in_pools.Length; i++)
			{
				if (in_pools[i] != null && in_pools[i].type != 1)
				{
					_listPool.Add(in_pools[i]);
				}
			}
		}
		if (_listPool != null || _listPool.Count > 0)
		{
			_listPool.Sort((ProtoData_Gacha__getPoolList x, ProtoData_Gacha__getPoolList y) => (x.poolpriority <= y.poolpriority) ? 1 : (-1));
		}
		getMinRecoverTime();
	}

	private void getMinRecoverTime()
	{
		_minRecoverTime = 2147483647L;
		_isNotice = false;
		if (_listPool != null && _listPool.Count > 0)
		{
			for (int i = 0; i < _listPool.Count; i++)
			{
				if (_listPool.get_Item(i).freeflag == 1 && _listPool.get_Item(i).freeLessTime <= _minRecoverTime)
				{
					_minRecoverTime = _listPool.get_Item(i).freeLessTime;
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Player__HintInstigateAll>()?.Invoke();
	}

	private void updateMinRecoverTime()
	{
		if (HintGacha && !_isNotice)
		{
			_isNotice = true;
			Singleton<SignalManager>.Get().Find<Signal_Gacha__freeRecover>()?.Invoke();
		}
	}
}
