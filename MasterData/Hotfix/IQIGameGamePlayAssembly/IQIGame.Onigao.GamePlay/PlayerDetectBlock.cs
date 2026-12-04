using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PlayerDetectBlock : MonoBehaviour
{
	private const int MaxLimit = 10;

	[Header("检测对象Layer")]
	public LayerMask targetLayer = 128;

	[Header("应用类型")]
	public PlayerDetectBlockType type;

	[Header("应用类型对应配置id")]
	public int cid;

	[Header("冷却")]
	public float cooldownTime = 2f;

	private static Dictionary<int, float> _lastTriggerTimeMap;

	private static readonly Dictionary<(PlayerDetectBlockType type, int cid), PlayerDetectBlock> _enteredBlocks = new Dictionary<(PlayerDetectBlockType, int), PlayerDetectBlock>();

	private static object _player;

	private static bool _isLocked;

	private static uint _playerVersion;

	private Collider _collider;

	private void Awake()
	{
		_collider = GetComponent<Collider>();
		if (_collider == null)
		{
			LogGame.LogError("PlayerDetectBlock 配置错误，同节点上没有绑定任何Collider");
		}
		else
		{
			_collider.isTrigger = true;
		}
		(PlayerDetectBlockType, int) key = (type, cid);
		if (_enteredBlocks.ContainsKey(key))
		{
			_enteredBlocks.set_Item(key, this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (_player == null || _isLocked || ((1 << other.gameObject.layer) & (int)targetLayer) == 0)
		{
			return;
		}
		(PlayerDetectBlockType, int) key = (type, cid);
		if (_enteredBlocks.ContainsKey(key))
		{
			_enteredBlocks.set_Item(key, this);
			return;
		}
		_enteredBlocks.Add(key, this);
		float num = ((_lastTriggerTimeMap != null && _lastTriggerTimeMap.TryGetValue(cid, out var value)) ? value : (-100f));
		if (Time.time >= num + cooldownTime)
		{
			if (_lastTriggerTimeMap == null)
			{
				_lastTriggerTimeMap = new Dictionary<int, float>();
			}
			_lastTriggerTimeMap.set_Item(cid, Time.time);
			MsgDispatcher.Broadcast(MsgEventType.PlayerDetectBlockIn, type, cid);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (_player != null && !_isLocked && ((1 << other.gameObject.layer) & (int)targetLayer) != 0)
		{
			(PlayerDetectBlockType, int) key = (type, cid);
			if (_enteredBlocks.TryGetValue(key, out var value) && (object)value == this)
			{
				_enteredBlocks.Remove(key);
				MsgDispatcher.Broadcast(MsgEventType.PlayerDetectBlockOut, type, cid);
			}
		}
	}

	private void OnDisable()
	{
		if (!_isLocked)
		{
			ReleaseBlockState();
		}
	}

	private void OnDestroy()
	{
		ReleaseBlockState();
	}

	public static void SetPlayer(object player)
	{
		ClearPlayerState();
		_player = player;
	}

	public static uint GetPlayerVersion()
	{
		return _playerVersion;
	}

	public static bool IsCurrentPlayer(object player, uint version)
	{
		if (_player == player)
		{
			return _playerVersion == version;
		}
		return false;
	}

	public static void LockPlayer(object player)
	{
		if (_player == player)
		{
			_playerVersion++;
			_isLocked = true;
		}
	}

	public static void UnlockPlayer(object player, uint version)
	{
		if (IsCurrentPlayer(player, version))
		{
			_isLocked = false;
		}
	}

	public static void ClearPlayer(object player)
	{
		if (_player == player)
		{
			ClearPlayerState();
		}
	}

	public static void ClearPlayerState()
	{
		_playerVersion++;
		_player = null;
		_isLocked = false;
		_enteredBlocks.Clear();
		_lastTriggerTimeMap?.Clear();
	}

	private void ReleaseBlockState()
	{
		(PlayerDetectBlockType, int) key = (type, cid);
		if (_enteredBlocks.TryGetValue(key, out var value) && (object)value == this)
		{
			if (_isLocked)
			{
				_enteredBlocks.set_Item(key, (PlayerDetectBlock)null);
			}
			else
			{
				_enteredBlocks.Remove(key);
			}
		}
	}
}
