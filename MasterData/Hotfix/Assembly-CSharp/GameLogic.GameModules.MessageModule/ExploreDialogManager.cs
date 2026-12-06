using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.GameModules.MessageModule;

public class ExploreDialogManager : IDisposable
{
	private class ExploreDialogPlayer
	{
		private Dictionary<int, ExploreDialogProcess> _dictProcess = new Dictionary<int, ExploreDialogProcess>();

		private ExploreDialogProcess _current;

		private int _startId;

		private int _processId;

		private bool _play;

		private float _timer;

		private float _startTime;

		private bool _waitNext;

		private bool _waitSelect;

		private bool _auto;

		private List<GameData_ExploreDialog> _listRecord = new List<GameData_ExploreDialog>();

		public List<GameData_ExploreDialog> Record => _listRecord;

		public ExploreDialogProcess Current => _current;

		public ExploreDialogPlayer()
		{
			_play = false;
		}

		public void Load(List<GameData_ExploreDialog> listDialog)
		{
			_dictProcess.Clear();
			if (listDialog == null)
			{
				return;
			}
			_startId = 0;
			for (int i = 0; i < listDialog.Count; i++)
			{
				if (_startId > 0)
				{
					Mathf.Min(_startId, listDialog.get_Item(i).ID);
				}
				else
				{
					_startId = listDialog.get_Item(i).ID;
				}
				if (_dictProcess.ContainsKey(listDialog.get_Item(i).ID))
				{
					_dictProcess.set_Item(listDialog.get_Item(i).ID, new ExploreDialogProcess(listDialog.get_Item(i)));
				}
				else
				{
					_dictProcess.Add(listDialog.get_Item(i).ID, new ExploreDialogProcess(listDialog.get_Item(i)));
				}
			}
		}

		public void Restart()
		{
			_listRecord.Clear();
			_processId = _startId;
			_play = true;
			_waitNext = false;
			_waitSelect = false;
			_timer = 0f;
			_auto = false;
			_startTime = Time.time;
			_current = default;
		}

		public void Play()
		{
			_play = true;
		}

		public void Pause()
		{
			_play = false;
		}

		public void Update()
		{
			if (!_play || (_timer > 0f && Time.time - _startTime < _timer) || _waitSelect)
			{
				return;
			}
			if (_waitNext)
			{
				if (!_auto || _current.Data == null)
				{
					return;
				}
				_waitNext = false;
				_processId = _current.Data.next;
			}
			if (_dictProcess != null && _dictProcess.ContainsKey(_processId))
			{
				_current = _dictProcess.get_Item(_processId);
				if (_current.Data != null)
				{
					_listRecord.Add(_current.Data);
					_startTime = Time.time;
					if (_current.Selects != null && _current.Selects.Count > 0)
					{
						_waitSelect = true;
						_timer = DIALOG_DURATION + SELECT_DURATION;
					}
					else
					{
						_waitNext = true;
						_timer = DIALOG_DURATION;
					}
					_current.Excute();
				}
			}
			else
			{
				_play = false;
			}
		}

		public void VoiceResetNowWait(float voiceLength)
		{
			if (_auto)
			{
				if (_timer > DIALOG_DURATION)
				{
					_timer = Mathf.Max(DIALOG_DURATION, voiceLength) + SELECT_DURATION;
				}
				else
				{
					_timer = Mathf.Max(DIALOG_DURATION, voiceLength);
				}
			}
		}

		public bool TrySelect(int index)
		{
			if (_timer > 0f && Time.time - _startTime < _timer)
			{
				return _play;
			}
			if (_current.Data == null)
			{
				_play = false;
			}
			else if (_current.Selects != null && _current.Selects.Count > 0)
			{
				if (index < _current.Selects.Count && _dictProcess.ContainsKey(_current.Selects.get_Item(index).y))
				{
					_processId = _current.Selects.get_Item(index).y;
					_waitSelect = false;
				}
				else
				{
					_play = false;
				}
			}
			return _play;
		}

		public bool TryNext()
		{
			if (_timer > DIALOG_DURATION + SELECT_DURATION)
			{
				_timer = DIALOG_DURATION + SELECT_DURATION;
			}
			if (_timer > 0f && Time.time - _startTime < _timer)
			{
				return _play;
			}
			if (_current.Data == null)
			{
				_play = false;
			}
			else
			{
				if (_current.Selects != null && _current.Selects.Count > 0)
				{
					return _play;
				}
				if (_dictProcess.ContainsKey(_current.Data.next))
				{
					_processId = _current.Data.next;
					_waitNext = false;
				}
				else
				{
					_play = false;
				}
			}
			return _play;
		}

		public void SetAuto(bool auto)
		{
			_auto = auto;
		}

		public bool GetAuto()
		{
			return _auto;
		}

		public void CleanUp()
		{
			_current = default;
			foreach (KeyValuePair<int, ExploreDialogProcess> item in _dictProcess)
			{
				item.Value.Dispose();
			}
			_dictProcess.Clear();
			_listRecord.Clear();
			_processId = 0;
		}
	}

	public static readonly float DIALOG_DURATION = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_EXPLORE_DIALOG_DURATION).ToFloat10000();

	public static readonly float SELECT_DURATION = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_EXPLORE_DIALOG_SELECT_DURATION).ToFloat10000();

	private ExploreDialogPlayer _player;

	private int _currentGroupId;

	private Dictionary<int, List<GameData_ExploreDialog>> _dictDialog;

	public MessageProcess Current { get; private set; }

	private ExploreDialogManager()
	{
	}

	public void Init()
	{
		_player = new ExploreDialogPlayer();
		_dictDialog = new Dictionary<int, List<GameData_ExploreDialog>>();
		_currentGroupId = 0;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ExploreDialog> dataList);
		if (dataList != null)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				int key = dataList.get_Item(i).group;
				if (_dictDialog.ContainsKey(key))
				{
					if (_dictDialog.get_Item(key) == null)
					{
						_dictDialog.set_Item(key, new List<GameData_ExploreDialog>());
					}
				}
				else
				{
					_dictDialog.Add(key, new List<GameData_ExploreDialog>());
				}
				_dictDialog.get_Item(key).Add(dataList.get_Item(i));
			}
		}
		Singleton<SignalManager>.Get().Subscribe<Signal_ExploreDialog_LoadDialogGroup>(CallBack_LoadGroup);
	}

	public void Update()
	{
		_player?.Update();
	}

	public void VoiceResetNowWait(float voiceLength)
	{
		_player?.VoiceResetNowWait(voiceLength);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ExploreDialog_LoadDialogGroup>(CallBack_LoadGroup);
		_player?.CleanUp();
		_player = null;
		_dictDialog?.Clear();
		_dictDialog = null;
	}

	private void CallBack_LoadGroup(int group)
	{
		if (_dictDialog != null && _dictDialog.ContainsKey(group))
		{
			Singleton<SignalManager>.Get().Find<Signal_FLush_SwitchControlMode>()?.Invoke(ControlMode.Dialog);
			_currentGroupId = group;
			_player?.Load(_dictDialog.get_Item(group));
			Start();
		}
	}

	public void Start()
	{
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater != null && validCombater.BindChar != null && validCombater.Alive && validCombater.State != DCombatDefine.State.Null && validCombater.State != DCombatDefine.State.Think)
		{
			validCombater.SetState(DCombatDefine.State.Move);
			validCombater.BindChar.Stop();
		}
		Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(enable: false);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ExploreDialog });
		_player?.Restart();
	}

	public void Finish()
	{
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater != null && validCombater.BindChar != null && validCombater.Alive)
		{
			validCombater.SetState(DCombatDefine.State.Move);
			validCombater.BindChar.Stop();
		}
		Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(enable: true);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_ExploreDialog });
		_player?.CleanUp();
		Singleton<SignalManager>.Get().Find<Signal_FLush_SwitchControlMode>()?.Invoke(ControlMode.Explore);
		Singleton<SignalManager>.Get().Find<Signal_Explore__exploreDialogEnd>()?.Invoke(_currentGroupId);
	}

	public void Play()
	{
		_player?.Play();
	}

	public void Pause()
	{
		_player?.Pause();
	}

	public void Select(int index)
	{
		if (_player == null || !_player.TrySelect(index))
		{
			Finish();
		}
	}

	public void Next()
	{
		if (_player == null || !_player.TryNext())
		{
			Finish();
		}
	}

	public bool GetAuto()
	{
		if (_player != null)
		{
			return _player.GetAuto();
		}
		return false;
	}

	public void SetAuto(bool auto)
	{
		_player?.SetAuto(auto);
	}

	public void Skip()
	{
		Pause();
		Finish();
	}

	public List<GameData_ExploreDialog> GetRecord()
	{
		if (_player == null)
		{
			return null;
		}
		return _player.Record;
	}
}
