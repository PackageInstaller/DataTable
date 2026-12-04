using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using CriWare;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MusicLibraryModule : Singleton<MusicLibraryModule>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendSetFavorMusic_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int musicCid;

		public bool isFavour;

		private UniTask<NetProtocol.Client.CNetPlayer.SetFavorMusicResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<NetProtocol.Client.CNetPlayer.SetFavorMusicResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = PlayerModule.NetCore.CS_setFavorMusic(musicCid, isFavour).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (awaiter.GetResult().IsSuccess)
				{
					List<int> favorMusics = GameDataCenter.PlayerData.favorMusics;
					if (isFavour)
					{
						favorMusics.Add(musicCid);
					}
					else
					{
						favorMusics.Remove(musicCid);
					}
					MsgDispatcher.Broadcast(MsgEventType.FavourMusicChanged);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendSetFavorMusicSort_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int musicCid;

		public int index;

		private UniTask<NetProtocol.Client.CNetPlayer.SetFavorMusicSortResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<NetProtocol.Client.CNetPlayer.SetFavorMusicSortResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = PlayerModule.NetCore.CS_setFavorMusicSort(musicCid, index).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (awaiter.GetResult().IsSuccess)
				{
					List<int> favorMusics = GameDataCenter.PlayerData.favorMusics;
					favorMusics.Remove(musicCid);
					favorMusics.Insert(index, musicCid);
					MsgDispatcher.Broadcast(MsgEventType.FavourMusicChanged);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public static readonly Type mainMusicPlayerUIType = typeof(UIMain2D);

	public static readonly Type musicSettingUIType = typeof(UIMain2DBgm);

	private List<int> _allUnlockMusics = new List<int>();

	private int _playingMusic;

	private AudioPlayback _playback;

	private int _instanceIdOfLastBgm;

	private int _playingTotalMillisec;

	private float _checkNextPlaylistMusicTimer;

	private List<int> _noFavourAlternativeLib = new List<int>(1);

	private Stack<int> _prevMusicStackOfPlaylist = new Stack<int>();

	private bool _playingPlaylist;

	private int _playlistMusicBeforeStop;

	private int _playTimeOnStop;

	private MusicPlaylistNextMode _nextMusicMode;

	private List<int> _randomTempLib = new List<int>();

	public List<int> defaultUnlockMusics { get; private set; }

	public bool isMainMusicPlayerUIActive { get; private set; }

	public int playingMusic => _playingMusic;

	public MusicPlaylistNextMode playlistLoopMode => _nextMusicMode;

	public bool isPlaylistMode => _playingPlaylist;

	public int curMusicTotalTime => _playingTotalMillisec;

	private MusicLibraryModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.unlockMusics = playerPOD.unlockMusics;
		GameDataCenter.PlayerData.favorMusics = playerPOD.favorMusics;
		if (defaultUnlockMusics == null)
		{
			List<int> list = (defaultUnlockMusics = new List<int>());
		}
		foreach (CfgMusic data in TableCenter.music.DataList)
		{
			if (data.IsUnlock)
			{
				defaultUnlockMusics.Add(data.Id);
			}
		}
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
		MsgDispatcher.AddListener<Type, IUICreateConfig, bool, int>(MsgEventType.UIShowHide, OnUIShowHide);
		ManagerCenter.Audio.onBgmChanged += OnBgmChange;
		ManagerCenter.UI.onCloseAll += OnCloseAllWindow;
	}

	private void OnUpdate(float deltaTime, float realDeltaTime)
	{
		if (_playingMusic <= 0 || _playingTotalMillisec <= 0)
		{
			return;
		}
		_checkNextPlaylistMusicTimer += realDeltaTime;
		if (!(_checkNextPlaylistMusicTimer > 1f))
		{
			return;
		}
		_checkNextPlaylistMusicTimer = 0f;
		if (GetPlayedMilliSec() >= _playingTotalMillisec)
		{
			if (_playingPlaylist)
			{
				ToNextPlaylistMusic();
			}
			else if (_playlistMusicBeforeStop != 0)
			{
				PlayFromLib2List();
			}
		}
	}

	public void ClearModule()
	{
		StopMusic();
		MsgDispatcher.RemoveListener<Type, IUICreateConfig, bool, int>(MsgEventType.UIShowHide, OnUIShowHide);
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		ManagerCenter.Audio.onBgmChanged -= OnBgmChange;
		ManagerCenter.UI.onCloseAll -= OnCloseAllWindow;
		defaultUnlockMusics.Clear();
		_allUnlockMusics.Clear();
		_prevMusicStackOfPlaylist.Clear();
		_playingMusic = 0;
		_playback = null;
		_instanceIdOfLastBgm = 0;
		_playingTotalMillisec = 0;
		_playlistMusicBeforeStop = 0;
		_nextMusicMode = MusicPlaylistNextMode.Sequence;
		_playingPlaylist = false;
		_playTimeOnStop = 0;
		_randomTempLib.Clear();
	}

	private void OnBgmChange(int stopInsId, long playTimeOfStop, int nextInsId, int nextCid, AudioPlayback nextPlayback)
	{
		if (_instanceIdOfLastBgm == 0)
		{
			return;
		}
		if (_playingMusic > 0)
		{
			if (_instanceIdOfLastBgm == stopInsId)
			{
				_playingMusic = 0;
				_playTimeOnStop = (int)playTimeOfStop;
				_playback = null;
				_playingTotalMillisec = 0;
			}
		}
		else if (_instanceIdOfLastBgm == nextInsId)
		{
			_playback = nextPlayback;
			SetPlayingTotalTime(_playback);
			_playingMusic = (TableCenter.music.sound2Music.TryGetValue(nextCid, out var value) ? value : 0);
		}
	}

	private void OnUIShowHide(Type windowType, IUICreateConfig createConfig, bool isShow, int curVisualFullScreenCount)
	{
		if (windowType == mainMusicPlayerUIType)
		{
			isMainMusicPlayerUIActive = isShow;
			if (!isMainMusicPlayerUIActive)
			{
				StopPlaylistMusic();
			}
		}
		else if (windowType == musicSettingUIType && !isMainMusicPlayerUIActive && !isShow)
		{
			StopPlaylistMusic();
		}
	}

	public void OnCloseAllWindow()
	{
		isMainMusicPlayerUIActive = false;
		StopPlaylistMusic();
	}

	public List<int> GetAllUnlockMusics()
	{
		_allUnlockMusics.Clear();
		_allUnlockMusics.AddRange(defaultUnlockMusics);
		_allUnlockMusics.AddRange(GameDataCenter.PlayerData.unlockMusics);
		return _allUnlockMusics;
	}

	public bool IsMusicUnlock(int musicCid)
	{
		int num = defaultUnlockMusics.IndexOf(musicCid);
		if (num == -1)
		{
			num = GameDataCenter.PlayerData.unlockMusics.IndexOf(musicCid);
		}
		return num != -1;
	}

	public bool IsFavour(int musicCid)
	{
		return GameDataCenter.PlayerData.favorMusics.Contains(musicCid);
	}

	private void PlayMusic(int musicCid, int startTimeMilliSec = 0)
	{
		if (_instanceIdOfLastBgm != 0 && _playingMusic == 0)
		{
			LogGame.LogError("播放错误，音乐库音乐正被其他系统占用");
		}
		else
		{
			if (_playingMusic == musicCid)
			{
				return;
			}
			int num = _playingMusic;
			_playingMusic = musicCid;
			CfgMusic cfgMusic = TableCenter.music.Get(_playingMusic);
			CfgAudio cfgAudio = TableCenter.audio.Get(cfgMusic.AudioID);
			if (cfgAudio.Type != 1)
			{
				LogGame.LogError($"播放错误，Music.Id: {musicCid}不是BGM类型");
				return;
			}
			if (!string.IsNullOrEmpty(cfgAudio.Selector) && !string.IsNullOrEmpty(cfgAudio.Label))
			{
				LogGame.LogError($"播放错误，Music.Id: {musicCid} 在Selector和Label均不为空的情况下，由于底层代码限制，不能作为音乐库音乐。");
				return;
			}
			if (num != 0)
			{
				CfgMusic cfgMusic2 = TableCenter.music.Get(num);
				ManagerCenter.Audio.RemoveBgm(cfgMusic2.AudioID);
			}
			_playback = ManagerCenter.Audio.AddBgm(cfgMusic.AudioID, out _instanceIdOfLastBgm, startTimeMilliSec, ignoreSameBgm: false);
			if (_playback == null)
			{
				LogGame.LogError("播放错误");
			}
			else
			{
				SetPlayingTotalTime(_playback);
			}
		}
	}

	private void SetPlayingTotalTime(AudioPlayback playback)
	{
		float num = -1f;
		if (playback != null)
		{
			num = playback.GetTotalTime(onlyPeriod: true);
		}
		if (num == -1f)
		{
			LogGame.LogError("获取播放音乐总长度失败");
			num = 120f;
		}
		_playingTotalMillisec = (int)(num * 1000f);
	}

	private void StopMusic()
	{
		if (_playingMusic != 0)
		{
			int key = _playingMusic;
			_playingMusic = 0;
			CfgMusic cfgMusic = TableCenter.music.Get(key);
			ManagerCenter.Audio.RemoveBgm(cfgMusic.AudioID);
		}
		_playingTotalMillisec = 0;
		_playback = null;
		_instanceIdOfLastBgm = 0;
	}

	private void PassPlayingInPlaylist()
	{
		if (_playingMusic != 0 && (_prevMusicStackOfPlaylist.Count == 0 || _prevMusicStackOfPlaylist.Peek() != _playingMusic))
		{
			_prevMusicStackOfPlaylist.Push(_playingMusic);
		}
		StopMusic();
	}

	public void ToPrevPlaylistMusic()
	{
		if (_prevMusicStackOfPlaylist.Count > 0)
		{
			PlayMusicInList(_prevMusicStackOfPlaylist.Pop());
		}
	}

	private void PlayMusicInList(int musicCid, int startTimeMillisec = 0)
	{
		PlayMusic(musicCid, startTimeMillisec);
		MsgDispatcher.Broadcast(MsgEventType.PlayingLibMusicChanged, arg1: true);
	}

	public void SwitchNextMode()
	{
		SetNextMode(_nextMusicMode switch
		{
			MusicPlaylistNextMode.Sequence => MusicPlaylistNextMode.SingleLoop, 
			MusicPlaylistNextMode.SingleLoop => MusicPlaylistNextMode.Random, 
			MusicPlaylistNextMode.Random => MusicPlaylistNextMode.Sequence, 
			_ => MusicPlaylistNextMode.Sequence, 
		});
	}

	public void SetNextMode(MusicPlaylistNextMode mode)
	{
		_nextMusicMode = mode;
		switch (mode)
		{
		case MusicPlaylistNextMode.Sequence:
			NoticeModule.ShowNotice(20149);
			break;
		case MusicPlaylistNextMode.SingleLoop:
			NoticeModule.ShowNotice(20147);
			break;
		case MusicPlaylistNextMode.Random:
			NoticeModule.ShowNotice(20148);
			break;
		}
		MsgDispatcher.Broadcast(MsgEventType.MusicPlaylistNextModeChanged, mode);
	}

	public void ToNextPlaylistMusic(bool savePrev = true)
	{
		_playingPlaylist = true;
		int startTimeMillisec = 0;
		int num;
		if (_playlistMusicBeforeStop > 0)
		{
			num = _playlistMusicBeforeStop;
			_playlistMusicBeforeStop = 0;
			startTimeMillisec = _playTimeOnStop;
			_playTimeOnStop = 0;
		}
		else
		{
			List<int> playlistLib = GetPlaylistLib();
			switch (_nextMusicMode)
			{
			case MusicPlaylistNextMode.SingleLoop:
				num = _playingMusic;
				if (num == 0)
				{
					num = playlistLib.get_Item(0);
				}
				break;
			case MusicPlaylistNextMode.Random:
			{
				_randomTempLib.Clear();
				_randomTempLib.AddRange(playlistLib);
				if (_randomTempLib.Count > 1)
				{
					_randomTempLib.Remove(_playingMusic);
				}
				int index = UnityEngine.Random.Range(0, _randomTempLib.Count);
				num = _randomTempLib.get_Item(index);
				break;
			}
			default:
			{
				int num2 = playlistLib.IndexOf(_playingMusic) + 1;
				if (num2 >= playlistLib.Count)
				{
					num2 = 0;
				}
				num = playlistLib.get_Item(num2);
				break;
			}
			}
		}
		if (savePrev)
		{
			PassPlayingInPlaylist();
		}
		PlayMusicInList(num, startTimeMillisec);
	}

	private List<int> GetPlaylistLib()
	{
		if (GameDataCenter.PlayerData.favorMusics.Count > 0)
		{
			return GameDataCenter.PlayerData.favorMusics;
		}
		_noFavourAlternativeLib.Clear();
		List<int> allUnlockMusics = GetAllUnlockMusics();
		_noFavourAlternativeLib.Add(allUnlockMusics.get_Item(0));
		return _noFavourAlternativeLib;
	}

	public void PlayMusicInPlaylist(int musicCid, int startTimeMilliSec)
	{
		_playlistMusicBeforeStop = 0;
		PassPlayingInPlaylist();
		_playingPlaylist = true;
		PlayMusicInList(musicCid, startTimeMilliSec);
	}

	public void StopPlaylistMusic()
	{
		_playingPlaylist = false;
		_playlistMusicBeforeStop = _playingMusic;
		StopMusic();
	}

	public int GetPlayedMilliSec()
	{
		if (_playback == null)
		{
			return 0;
		}
		if (!_playback.isInit)
		{
			return 0;
		}
		if (_playback.status != CriAtomExPlayback.Status.Playing)
		{
			return 0;
		}
		return (int)_playback.GetPlayedTime();
	}

	public void PlayMusicInLib(int musicCid, int offset)
	{
		List<int> allUnlockMusics = GetAllUnlockMusics();
		int num = allUnlockMusics.IndexOf(musicCid);
		if (num == -1)
		{
			LogGame.LogError($"音乐:{musicCid}未解锁");
			return;
		}
		if (_playingPlaylist)
		{
			StopPlaylistMusic();
		}
		else
		{
			StopMusic();
		}
		int num2 = num + offset;
		if (num2 >= allUnlockMusics.Count)
		{
			num2 = 0;
		}
		else if (num2 < 0)
		{
			num2 = allUnlockMusics.Count - 1;
		}
		PlayMusic(allUnlockMusics.get_Item(num2));
		MsgDispatcher.Broadcast(MsgEventType.PlayingLibMusicChanged, arg1: false);
	}

	public void PlayFromLib2List()
	{
		if (_playlistMusicBeforeStop == 0)
		{
			LogGame.LogError("没有纪录任何播放列表的音乐，之前并不在库音乐试听模式");
		}
		else if (GameDataCenter.PlayerData.favorMusics.IndexOf(playingMusic) != -1)
		{
			_playlistMusicBeforeStop = 0;
			_playingPlaylist = true;
		}
		else
		{
			ToNextPlaylistMusic(savePrev: false);
		}
	}

	public void SetCurMusicStartTime(float ratio)
	{
		if (_playingMusic != 0)
		{
			int startTimeMilliSec = (int)((float)_playingTotalMillisec * ratio);
			int musicCid = _playingMusic;
			StopMusic();
			PlayMusic(musicCid, startTimeMilliSec);
		}
	}

	[AsyncStateMachine(typeof(_003CSendSetFavorMusic_003Ed__57))]
	public UniTask<bool> SendSetFavorMusic(int musicCid, bool isFavour)
	{
		_003CSendSetFavorMusic_003Ed__57 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.musicCid = musicCid;
		stateMachine.isFavour = isFavour;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendSetFavorMusicSort_003Ed__58))]
	public UniTask<bool> SendSetFavorMusicSort(int musicCid, int index)
	{
		_003CSendSetFavorMusicSort_003Ed__58 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.musicCid = musicCid;
		stateMachine.index = index;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void OnNotifyUnlockMusic(int cid)
	{
		GameDataCenter.PlayerData.unlockMusics.Add(cid);
	}
}
