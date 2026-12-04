using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.SoulGreetPrefs)]
public class UniAnimGreetPlayerPrefs : SerializeCustomConfig
{
	public int time;

	public List<int> playerBirthday = new List<int>();

	public List<int> soulBirthday = new List<int>();

	public List<int> Holiday = new List<int>();

	public bool isFirstLogin;

	private static PlayerPreferenceString _pref;

	private static UniAnimGreetPlayerPrefs _instance;

	private static long _playerId;

	private static int _roleCid;

	public static UniAnimGreetPlayerPrefs Instance
	{
		get
		{
			PlayerData playerData = GameDataCenter.PlayerData;
			if (_instance == null || _playerId != playerData.pid || _roleCid != playerData.roleCid)
			{
				_playerId = playerData.pid;
				_roleCid = playerData.roleCid;
				_pref = new PlayerPreferenceString(string.Format("{0}_{1}_{2}", "Game_SoulGreet", _playerId, _roleCid), string.Empty);
				_instance = null;
				if (!string.IsNullOrEmpty(_pref.Value))
				{
					byte[] bytes = Convert.FromBase64String(_pref.Value);
					ByteBuf byteBuf = ThreadLocalTemporalByteBufPool.Alloc(0);
					try
					{
						byteBuf.Replace(bytes);
						_instance = byteBuf.DeSerializeObject<UniAnimGreetPlayerPrefs>();
					}
					finally
					{
						ThreadLocalTemporalByteBufPool.Free(byteBuf);
					}
				}
				else
				{
					_instance = new UniAnimGreetPlayerPrefs
					{
						time = Singleton<GameServerModule>.Instance.ServerTimestampSec,
						isFirstLogin = true
					};
				}
			}
			if (Singleton<GameServerModule>.Instance.GetDateTime(_instance.time.SecToMilliTimestamp()).Date != Singleton<GameServerModule>.Instance.ServerTime.Date)
			{
				_instance.time = Singleton<GameServerModule>.Instance.ServerTimestampSec;
				_instance.soulBirthday.Clear();
				_instance.playerBirthday.Clear();
				_instance.Holiday.Clear();
				_instance.isFirstLogin = true;
				_instance.Save();
			}
			return _instance;
		}
	}

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(time);
		_buf.SerializeListInt(playerBirthday);
		_buf.SerializeListInt(soulBirthday);
		_buf.SerializeListInt(Holiday);
		_buf.WriteBool(isFirstLogin);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		time = _buf.ReadInt();
		playerBirthday = _buf.DeSerializeListInt();
		soulBirthday = _buf.DeSerializeListInt();
		Holiday = _buf.DeSerializeListInt();
		isFirstLogin = _buf.ReadBool();
		OnDeSerialize(_buf);
	}

	public void Save()
	{
		ByteBuf byteBuf = ThreadLocalTemporalByteBufPool.Alloc(64);
		try
		{
			byteBuf.SerializeObject(this);
			_pref.Value = Convert.ToBase64String(byteBuf.Bytes);
		}
		finally
		{
			ThreadLocalTemporalByteBufPool.Free(byteBuf);
		}
	}
}
