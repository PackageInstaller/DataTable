using System;
using System.Collections.Generic;

namespace GameLogic.GameModules.PlayerModule;

public class PlayerManager : IDisposable
{
	private class PlayerAsyncParam
	{
		public Player player;

		public Action<Player> callback;
	}

	public const int DefaultRequestFlagMask = 1;

	public const int MaxPlayerCache = 500;

	private Dictionary<int, Player> _playerPool = new Dictionary<int, Player>();

	private Dictionary<int, PlayerAsyncParam> _playerAsync = new Dictionary<int, PlayerAsyncParam>();

	private List<Player> _playerRanks = new List<Player>();

	public MasterPlayer Master { get; } = new MasterPlayer();

	public void Dispose()
	{
		foreach (KeyValuePair<int, Player> item in _playerPool)
		{
			item.Value.Dispose();
		}
		_playerPool.Clear();
	}

	public bool IsMasterMale()
	{
		return Master.Sex == 1;
	}

	public void GetPlayerAsync(int userId, Action<Player> callback, int requestMask = 1, bool force = false)
	{
		PlayerAsyncParam value;
		if (Master.UserID == userId)
		{
			callback?.Invoke(Master);
		}
		else if (!_playerAsync.TryGetValue(userId, out value))
		{
			if (!_playerPool.TryGetValue(userId, out var player))
			{
				player = new Player
				{
					UserID = userId
				};
			}
			PlayerAsyncParam param = new PlayerAsyncParam
			{
				player = player,
				callback = callback
			};
			_playerAsync.set_Item(userId, param);
			player.AsyncRefresh(requestMask, force, (Player p) =>
			{
				_playerAsync.Remove(userId);
				_playerPool.set_Item(userId, player);
				_playerRanks.Add(player);
				if (_playerRanks.Count > 500)
				{
					int num = -1;
					for (int i = 0; i < _playerRanks.Count; i++)
					{
						if (!_playerAsync.ContainsKey(_playerRanks.get_Item(i).UserID))
						{
							num = i;
							break;
						}
					}
					if (num != -1)
					{
						RemovePlayer(_playerRanks.get_Item(num).UserID);
						_playerRanks.RemoveAt(num);
					}
				}
				param.callback?.Invoke(p);
			});
		}
		else
		{
			PlayerAsyncParam playerAsyncParam = value;
			playerAsyncParam.callback = (Action<Player>)Delegate.Combine(playerAsyncParam.callback, callback);
		}
	}

	private PlayerManager()
	{
	}

	private void RemovePlayer(int userId)
	{
		if (_playerPool.TryGetValue(userId, out var value))
		{
			value.Dispose();
			_playerPool.Remove(userId);
		}
	}
}
