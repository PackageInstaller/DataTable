using System.Collections.Generic;
using BProto.V;
using BProto.V.Combat;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.Operation;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using UnityEngine;
using behaviac;

public class DCombatFramePlayer : MonoBehaviour
{
	public static readonly string BUFF_ALIAS_DISABLE_SKILL_OUGI = "OugiSkillButton_Cloaking";

	public static readonly string BUFF_ALIAS_DISABLE_SKILL_CLASS = "SkillButton_Cloaking";

	public static readonly string BUFF_ALIAS_DISABLE_SKILL_SWITCH = "SwitchSkillButton_Cloaking";

	private bool _played;

	private bool _enableInput;

	private bool _pause;

	private bool _step;

	private bool _connect;

	private float _timeScale = 1f;

	private float _timeScaleTimeLeft;

	private uint _clientFrame;

	private uint _serverFrame;

	private bool _behaviacControl;

	private bool _serverFrameControl;

	private uint _serverFrameReceived;

	private float _lastManualTime;

	private int _connectFlag;

	private long _gameId;

	private Dictionary<uint, FrameInfo> _serverFrameInfoPool = new Dictionary<uint, FrameInfo>();

	private DCombatDefine.FrameWatch _watch = new DCombatDefine.FrameWatch();

	private List<DCombatDefine.IFrameUpdator> _updators = new List<DCombatDefine.IFrameUpdator>();

	private List<DCombatCmd> _submitCmds = new List<DCombatCmd>(50);

	private List<DCombatCmd> _localExecCmds = new List<DCombatCmd>(50);

	private List<CombatAction> _sendActions = new List<CombatAction>(50);

	private BATTLE_CS_Actions _actionsBody = new BATTLE_CS_Actions();

	private DCombatTimeScale _combatTimeScale = new DCombatTimeScale();

	public float DisableTimeOugiSkill;

	public float DisableTimeOugiSkillMax;

	public float DisableTimeClassSkill;

	public float DisableTimeClassSkillMax;

	public float DisableTimeSwitchSkill;

	public float DisableTimeSwitchSkillMax;

	private CombatTimer _combatTimer = new CombatTimer();

	private static long _stepId;

	private float _longPressMarkThreshold = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_ATTACKTIP_THRESHOLD);

	private float _longPressMarkAngle = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LONGPRESS_MARK_ANGLE);

	private float _longPressMarkRange = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LONGPRESS_MARK_RANGE);

	private DCombater _lastTarget;

	private DCombater _lastPlayer;

	public static UnityEngine.Vector3? SLIDE_DIR = null;

	private DCombater _markTarget;

	private Collider _hitBody;

	private DCombater _forceTarget;

	private List<uint> _dictTempLock = new List<uint>();

	public float FrameTime => _watch.time;

	public uint ServerFrame => _serverFrame;

	public uint ServerFrameReceived => _serverFrameReceived;

	public uint ClientFrame => _clientFrame;

	public bool Paused => _pause;

	public int ManualTimeInterval => (int)(Mathf.Max(0f, FrameTime - _lastManualTime) * 1000f);

	public CombatTimer CombatTimer => _combatTimer;

	public DCombater MarkTarget => _markTarget;

	public Collider HitBody => _hitBody;

	public static DCombatFramePlayer Init()
	{
		_stepId = 0L;
		Singleton<DCombatSetting>.Get().Init();
		DCombatFramePlayer dCombatFramePlayer = new GameObject("CombatPlayer").AddComponent<DCombatFramePlayer>();
		Object.DontDestroyOnLoad(dCombatFramePlayer.gameObject);
		MonoSingleton<DCombatFramePlayer>.Set(dCombatFramePlayer);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__RStickMove>(dCombatFramePlayer.Callback_RStickMove);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLStickMove>(dCombatFramePlayer.Callback_CombatLStickMove);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatKeyPress>(dCombatFramePlayer.Callback_CombatKeyPress);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatKeyRelease>(dCombatFramePlayer.Callback_CombatKeyRelease);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLStickSlide>(dCombatFramePlayer.Callback_CombatLStickSlide);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatClick>(dCombatFramePlayer.Callback_CombatClick);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLongPress>(dCombatFramePlayer.Callback_CombatLongPress);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLongKeep>(dCombatFramePlayer.Callback_CombatLongKeep);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLongRelease>(dCombatFramePlayer.Callback_CombatLongRelease);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_clearMarkTarget>(dCombatFramePlayer.sig_clearMarkTarget);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterDying>(dCombatFramePlayer.sig_Combat__CombaterDying);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_restoreSelfAssetTimeScale>(dCombatFramePlayer.sig_restoreSelfAssetTimeScale);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_ForceLockTarget>(dCombatFramePlayer.sig_forceLockTarget);
		dCombatFramePlayer._updators.Add(Singleton<DCombatActionManager>.Get());
		dCombatFramePlayer._updators.Add(Singleton<DCombatManager>.Get());
		dCombatFramePlayer._updators.Add(Singleton<DCombatGroupManager>.Get());
		dCombatFramePlayer._updators.Add(Singleton<DCombatEffectManager>.Get());
		dCombatFramePlayer._updators.Add(Singleton<DCombatPhysicsManager>.Get());
		dCombatFramePlayer._updators.Add(Singleton<DCombatCameraManager>.Get());
		dCombatFramePlayer._updators.Add(Singleton<DCombatMiscManager>.Get());
		dCombatFramePlayer._updators.Add(Singleton<DCombatLinearEffectManager>.Get());
		dCombatFramePlayer._watch.startTime = (long)(Time.realtimeSinceStartup * 1000000f);
		dCombatFramePlayer._watch.time = 0f;
		dCombatFramePlayer._watch.deltaTime = 0f;
		dCombatFramePlayer._watch.timeUnityTime = 0f;
		dCombatFramePlayer._watch.deltaTimeUnityTime = 0f;
		dCombatFramePlayer._watch.serverControl = false;
		dCombatFramePlayer._gameId = 0L;
		Time.fixedDeltaTime = 0.033333f;
		Singleton<DCombatManager>.Get().LevelID = 0;
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null)
			{
				Singleton<DCombatManager>.Get().LevelID = dungeonContext.DungeonId;
			}
		}
		dCombatFramePlayer._combatTimeScale.Reset();
		return dCombatFramePlayer;
	}

	public static void Term()
	{
		DCombatFramePlayer dCombatFramePlayer = MonoSingleton<DCombatFramePlayer>.Get();
		if (dCombatFramePlayer != null)
		{
			dCombatFramePlayer.Pause(pause: true);
			dCombatFramePlayer._serverFrameInfoPool.Clear();
			dCombatFramePlayer._updators.Clear();
			dCombatFramePlayer._submitCmds.Clear();
			dCombatFramePlayer._localExecCmds.Clear();
			dCombatFramePlayer._sendActions.Clear();
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__RStickMove>(dCombatFramePlayer.Callback_RStickMove);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLStickMove>(dCombatFramePlayer.Callback_CombatLStickMove);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatKeyPress>(dCombatFramePlayer.Callback_CombatKeyPress);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatKeyRelease>(dCombatFramePlayer.Callback_CombatKeyRelease);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLStickSlide>(dCombatFramePlayer.Callback_CombatLStickSlide);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatClick>(dCombatFramePlayer.Callback_CombatClick);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLongPress>(dCombatFramePlayer.Callback_CombatLongPress);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLongKeep>(dCombatFramePlayer.Callback_CombatLongKeep);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLongRelease>(dCombatFramePlayer.Callback_CombatLongRelease);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_clearMarkTarget>(dCombatFramePlayer.sig_clearMarkTarget);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterDying>(dCombatFramePlayer.sig_Combat__CombaterDying);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_restoreSelfAssetTimeScale>(dCombatFramePlayer.sig_restoreSelfAssetTimeScale);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_ForceLockTarget>(dCombatFramePlayer.sig_forceLockTarget);
			Singleton<DCombatActionManager>.Destroy();
			Singleton<DCombatManager>.Destroy();
			Singleton<DCombatGroupManager>.Destroy();
			Singleton<DCombatEffectManager>.Destroy();
			Singleton<DCombatPhysicsManager>.Destroy();
			Singleton<DCombatCameraManager>.Destroy();
			Singleton<DCombatMiscManager>.Destroy();
			Singleton<DCombatLinearEffectManager>.Destroy();
			ObjectCache<DCombatBuff>.Clear();
			ObjectCache<DCombatCmd>.Clear();
			ObjectCache<DCombaterState>.Clear();
			Object.DestroyImmediate(dCombatFramePlayer.gameObject);
			Singleton<DCombatSetting>.Get().Term();
			dCombatFramePlayer._combatTimer.Term();
			Workspace.Instance.DoubleValueSinceStartup = -1.0;
		}
	}

	public void Play()
	{
		_played = true;
		_watch.played = true;
		_clientFrame = 0u;
		ScaleTime(1f);
		EnableInput(value: true);
		DCombatBulletSkill.Enabled = true;
		for (int i = 0; i < _updators.Count; i++)
		{
			_updators.get_Item(i).Play();
		}
	}

	public void Stop()
	{
		_played = false;
		_watch.played = false;
		EnableInput(value: false);
		DCombatBulletSkill.Enabled = false;
		for (int i = 0; i < _updators.Count; i++)
		{
			_updators.get_Item(i).Stop();
		}
	}

	public void Pause(bool pause)
	{
		_pause = pause;
	}

	public void EnableInput(bool value)
	{
		_enableInput = value;
	}

	public void ScaleTime(float scale, float time)
	{
		_timeScale = scale;
		_timeScaleTimeLeft = time;
	}

	public void ScaleTime(float scale)
	{
		if (scale == 1f)
		{
			_timeScaleTimeLeft = 0f;
			return;
		}
		_timeScale = scale;
		_timeScaleTimeLeft = float.MaxValue;
	}

	public void SetGameID(long gameId)
	{
		_gameId = gameId;
	}

	public void SetStartTime(long time)
	{
		_watch.startTime = time;
		if (_behaviacControl)
		{
			_watch.phase = 0;
			Workspace.Instance.DoubleValueSinceStartup = _watch.startTime;
		}
	}

	public void SetBehaviacControl(bool control)
	{
		_behaviacControl = control;
	}

	public void SetStepID(long stepId)
	{
		_stepId = stepId;
	}

	public void SetServerFrameControl(bool value)
	{
		_serverFrameControl = value;
	}

	public void SubmitCmd(DCombatCmd cmd)
	{
		bool flag = true;
		for (int i = 0; i < _submitCmds.Count; i++)
		{
			if (_submitCmds.get_Item(i).Core == cmd.Core)
			{
				if (_submitCmds.get_Item(i).ComparePriority(cmd))
				{
					flag = false;
					continue;
				}
				_submitCmds.get_Item(i).Dispose();
				_submitCmds.RemoveAt(i);
			}
		}
		if (flag)
		{
			_submitCmds.Add(cmd);
		}
		else
		{
			cmd.Dispose();
		}
	}

	public void ClearAttackCmd(DCombater combater)
	{
		for (int num = _submitCmds.Count - 1; num >= 0; num--)
		{
			if (_submitCmds.get_Item(num).Type == DCombatDefine.Cmd.Attack && _submitCmds.get_Item(num).Core == combater?.Core)
			{
				_submitCmds.RemoveAt(num);
			}
		}
	}

	public void SubmitServerFrameInfo(FrameInfo frame)
	{
		frame.FrameTime /= 1000L;
		frame.FrameTime -= _watch.startTime;
		_serverFrameReceived = frame.FrameId;
		_serverFrameInfoPool.set_Item(_serverFrameReceived, frame);
		if (frame.FrameId == 1)
		{
			Play();
			_connect = true;
			_connectFlag = 0;
			_serverFrameControl = true;
			_watch.serverControl = true;
			SetStartTime(0L);
		}
	}

	public void ResetCombaterScale()
	{
		_combatTimeScale.Reset();
	}

	public void AddCombaterScale(DCombater in_combater, float in_scale, float in_length, int in_prior)
	{
		_combatTimeScale.AddCombaterScale(in_combater, in_scale, in_length, in_prior);
	}

	public void RemoveCombaterScale(DCombater in_combater, float in_scale, float in_length, int in_prior)
	{
		_combatTimeScale.RemoveCombaterScale(in_combater, in_scale, in_length, in_prior);
	}

	public void AddSceneScale(float in_scale, float in_length, int in_prior)
	{
		_combatTimeScale.AddSceneScale(in_scale, in_length, in_prior);
	}

	private void Update()
	{
		if (!_serverFrameControl)
		{
			uint updateFrameCount = GetUpdateFrameCount();
			for (uint num = 0u; num < updateFrameCount; num++)
			{
				UpdateFrame(_pause ? Time.fixedDeltaTime : Time.deltaTime);
			}
			_ = 1;
			if (Paused)
			{
				Singleton<ScenarioManager>.Get().UpdateEffectWhilePause();
			}
		}
		updateTargetMark();
		updateSkillDisable();
	}

	private void FixedUpdate()
	{
		if (_serverFrameControl)
		{
			uint updateFrameCount = GetUpdateFrameCount();
			for (uint num = 0u; num < updateFrameCount; num++)
			{
				_connectFlag = 0;
				UpdateFrame(Time.deltaTime);
			}
			CanConnected();
			_ = 1;
			if (Paused)
			{
				Singleton<ScenarioManager>.Get().UpdateEffectWhilePause();
			}
		}
	}

	private uint GetUpdateFrameCount()
	{
		bool flag = false;
		if (_step)
		{
			flag = true;
			_step = false;
		}
		else if (_pause)
		{
			return 0u;
		}
		long num = 1L;
		if (_serverFrameControl)
		{
			num = (GetServerFrameTime(_serverFrameReceived) - GetClientFrameTime(_clientFrame)) / 33333;
		}
		if (num > 0)
		{
			if (flag)
			{
				num = 1L;
			}
			else if (num > 1)
			{
				num /= 2;
			}
			return (uint)num;
		}
		return 0u;
	}

	private long GetClientFrameTime(uint frame)
	{
		return (long)frame * 33333L;
	}

	private long GetServerFrameTime(uint frame)
	{
		return (long)frame * 66666L;
	}

	private void UpdateFrame(float deltaTime)
	{
		float num = deltaTime;
		if (_timeScaleTimeLeft > 0f)
		{
			num *= _timeScale;
			_timeScaleTimeLeft -= deltaTime;
		}
		DispatchFrame();
		if (_behaviacControl && _serverFrameControl)
		{
			Workspace.Instance.DoubleValueSinceStartup += num * 1000f;
		}
		if (num > 0f)
		{
			_combatTimer.Tick(num);
			_watch.phase = (_watch.phase + 1) % 4;
			_watch.time += _watch.deltaTime;
			_watch.timeUnityTime += _watch.deltaTimeUnityTime;
			_watch.inputTargeting = MonoSingleton<WorldTargetInput>.Get().GetPlayerTarget(0) != null;
			for (int i = 0; i < _updators.Count; i++)
			{
				int timeScale = _updators.get_Item(i).GetTimeScale();
				if (timeScale > 0)
				{
					_watch.deltaTime = num * (float)timeScale;
					_watch.deltaTimeUnityTime = deltaTime;
					_updators.get_Item(i).Update(_watch);
				}
			}
		}
		if (_submitCmds.Count > 0)
		{
			for (int j = 0; j < _submitCmds.Count; j++)
			{
				DCombatCmd dCombatCmd = _submitCmds.get_Item(j);
				if (_serverFrameControl && dCombatCmd.CanSync)
				{
					dCombatCmd.FrameNumber = _serverFrame;
					dCombatCmd.State = DCombatDefine.CmdState.Sync;
					_sendActions.Add(dCombatCmd.Produce());
					dCombatCmd.Dispose();
				}
				else
				{
					_localExecCmds.Add(dCombatCmd);
				}
			}
			_submitCmds.Clear();
		}
		if (_serverFrameControl && _sendActions.Count > 0)
		{
			_actionsBody.CombatActions.Clear();
			_actionsBody.StepId = _stepId;
			_actionsBody.GameId = _gameId;
			_stepId++;
			_actionsBody.CombatActions.AddRange(_sendActions);
			Singleton<GameOnlineManager>.Get().SendMsg(Cmd.BattleCsActions, _actionsBody);
			_sendActions.Clear();
		}
		_combatTimeScale.Tick(num);
	}

	private void DispatchFrame()
	{
		_clientFrame++;
		if (_serverFrameControl)
		{
			uint num = _serverFrame + 1;
			if (num <= _serverFrameReceived && _serverFrameInfoPool.TryGetValue(num, out var value) && GetServerFrameTime(value.FrameId) <= GetClientFrameTime(_clientFrame))
			{
				foreach (CombatAction combatAction in value.CombatActions)
				{
					DCombatDefine.Cmd cmdType = (DCombatDefine.Cmd)combatAction.CmdType;
					DCombatCmd dCombatCmd = Singleton<DCombatManager>.Get().CreateRemoteCmd(combatAction.RemoteSerial, cmdType);
					if (dCombatCmd != null)
					{
						dCombatCmd.Parse(combatAction);
						dCombatCmd.Exec();
						dCombatCmd.Dispose();
					}
				}
				_serverFrameInfoPool.Remove(num);
				_serverFrame = num;
			}
		}
		if (_localExecCmds.Count > 0)
		{
			for (int i = 0; i < _localExecCmds.Count; i++)
			{
				DCombatCmd dCombatCmd2 = _localExecCmds.get_Item(i);
				dCombatCmd2.Exec();
				dCombatCmd2.Dispose();
			}
			_localExecCmds.Clear();
		}
	}

	private DCombater GetManualCombater(int index)
	{
		Character playerTarget = MonoSingleton<WorldTargetInput>.Get().GetPlayerTarget(index);
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(playerTarget);
		if (validCombater == null || !validCombater.InManual)
		{
			return null;
		}
		return validCombater;
	}

	private bool CanInput()
	{
		if (_played && _enableInput)
		{
			return _serverFrameInfoPool.Count < 3;
		}
		return false;
	}

	private void CanConnected()
	{
		if (_serverFrameControl && _connectFlag >= 16 && _connect && !_pause)
		{
			_connect = false;
			EnableInput(value: false);
			MonoSingleton<WaitNetShowMgr>.Get().SetActive(in_show: true);
		}
		if (_serverFrameControl && _connectFlag == 0 && !_connect)
		{
			_connect = true;
			EnableInput(value: true);
			MonoSingleton<WaitNetShowMgr>.Get().SetActive(in_show: false);
		}
		if (_serverFrameControl && !_connect && _connectFlag >= 450)
		{
			MonoSingleton<VGMain>.Get()?.Restart();
		}
		_connectFlag++;
	}

	private void Callback_CombatKeyPress(int index, int key)
	{
		SLIDE_DIR = null;
		doCombatKey(index, (ControlButton)key, in_press: true);
	}

	private void Callback_CombatKeyRelease(int index, int key)
	{
		doCombatKey(index, (ControlButton)key, in_press: false);
	}

	private void Callback_CombatLStickMove(int index, ControlAxisDegree circle, Vector2 axis, Vector2 startPos, Vector2 nowPos)
	{
		if (!CanInput())
		{
			return;
		}
		DCombater manualCombater = GetManualCombater(index);
		if (manualCombater != null && manualCombater.Alive)
		{
			manualCombater.SetSearchTarget(null);
			switch (circle)
			{
			case ControlAxisDegree.Circle1:
				Singleton<DCombatManager>.Get().ManualStop(manualCombater);
				break;
			case ControlAxisDegree.Circle2:
			{
				UnityEngine.Vector3 dir2 = MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(axis);
				Singleton<DCombatManager>.Get().ManualTurn(manualCombater, dir2);
				break;
			}
			default:
			{
				_lastManualTime = FrameTime;
				UnityEngine.Vector3 dir = MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(axis);
				Singleton<DCombatManager>.Get().ManualMove(manualCombater, dir, runSpeed: true);
				break;
			}
			}
		}
	}

	private void Callback_RStickMove(int index, Vector2 dir)
	{
		if (CanInput())
		{
			float num = Singleton<GameSettingManager>.Get().CameraManualRotFactor + 1f;
			MonoSingleton<WorldCameraCradle>.Get().ChangeManualRotation(new Vector2
			{
				x = dir.y * num,
				y = dir.x * num
			});
		}
	}

	private void Callback_CombatLStickSlide(int index, Vector2 axis, Vector2 startPos, Vector2 nowPos)
	{
		if (CanInput())
		{
			DCombater manualCombater = GetManualCombater(index);
			if (manualCombater != null && manualCombater.BindChar != null && manualCombater.BindChar.ActiveModel != null)
			{
				SLIDE_DIR = MonoSingleton<WorldCameraCradle>.Get().AxisToDirInWorld(axis).normalized;
				doCombatKey(index, ControlButton.RB, in_press: true);
			}
		}
	}

	private void Callback_CombatClick(int index, Vector2 startPos, Vector2 nowPos)
	{
		doCombatKey(index, ControlButton.A, in_press: true);
	}

	private void Callback_CombatLongPress(int index, Vector2 startPos, Vector2 nowPos)
	{
		doCombatKey(index, ControlButton.B, in_press: true);
	}

	private void Callback_CombatLongKeep(int index, Vector2 startPos, Vector2 nowPos)
	{
		_lastManualTime = FrameTime;
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater != null && validCombater.State == DCombatDefine.State.Attack && validCombater.CurState is DCombaterStateAttack { AttackType: not 10 })
		{
			doCombatKey(index, ControlButton.B, in_press: true);
		}
	}

	private void Callback_CombatLongRelease(int index)
	{
		doCombatKey(index, ControlButton.B, in_press: false);
	}

	private void doCombatKey(int index, ControlButton in_key, bool in_press)
	{
		_lastManualTime = FrameTime;
		if (Singleton<TutorialManager>.Get().IsControlDisable((int)in_key) || !CanInput())
		{
			return;
		}
		DCombater manualCombater = GetManualCombater(index);
		if (manualCombater == null || in_key > ControlButton.RS)
		{
			return;
		}
		if ((DisableTimeOugiSkill != 0f || DisableTimeClassSkill != 0f || DisableTimeSwitchSkill != 0f) && manualCombater == Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target) && manualCombater.BindChar != null)
		{
			Skill selectSkillByKey = manualCombater.BindChar.SkillSystem.GetSelectSkillByKey(in_key, manualCombater);
			if (selectSkillByKey != null && selectSkillByKey.Data != null && ((selectSkillByKey.Data.type == 5 && DisableTimeOugiSkill != 0f) || (selectSkillByKey.Data.type == 0 && selectSkillByKey.Data.alias.LineSpliteContain_and("ClassSkill") && DisableTimeClassSkill != 0f) || (selectSkillByKey.Data.type == 4 && DisableTimeSwitchSkill != 0f)))
			{
				return;
			}
		}
		if (Singleton<DCombatManager>.Get().ManualAttack(manualCombater, in_key, in_press) && in_key == ControlButton.B && !in_press)
		{
			SSReport.ssReportDungeon.longPress_manual++;
		}
	}

	private void updateSkillDisable()
	{
		DisableTimeOugiSkill = 0f;
		DisableTimeClassSkill = 0f;
		DisableTimeSwitchSkill = 0f;
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater != null && validCombater.Alive)
		{
			DCombatBuff oneBuffOfAlias = validCombater.GetOneBuffOfAlias(BUFF_ALIAS_DISABLE_SKILL_OUGI);
			if (oneBuffOfAlias != null)
			{
				DisableTimeOugiSkill = ((oneBuffOfAlias.MaxLife == float.PositiveInfinity) ? (-1f) : oneBuffOfAlias.Life);
				DisableTimeOugiSkillMax = oneBuffOfAlias.MaxLife;
			}
			oneBuffOfAlias = validCombater.GetOneBuffOfAlias(BUFF_ALIAS_DISABLE_SKILL_CLASS);
			if (oneBuffOfAlias != null)
			{
				DisableTimeClassSkill = ((oneBuffOfAlias.MaxLife == float.PositiveInfinity) ? (-1f) : oneBuffOfAlias.Life);
				DisableTimeClassSkillMax = oneBuffOfAlias.MaxLife;
			}
			oneBuffOfAlias = validCombater.GetOneBuffOfAlias(BUFF_ALIAS_DISABLE_SKILL_SWITCH);
			if (oneBuffOfAlias != null)
			{
				DisableTimeSwitchSkill = ((oneBuffOfAlias.MaxLife == float.PositiveInfinity) ? (-1f) : oneBuffOfAlias.Life);
				DisableTimeSwitchSkillMax = oneBuffOfAlias.MaxLife;
			}
		}
	}

	private void sig_clearMarkTarget(ActionData in_data)
	{
		ClearMarkTarget();
	}

	private void sig_Combat__CombaterDying(DCombater in_combater, DCombater sourceCombater)
	{
		if (in_combater != null)
		{
			_combatTimeScale.RemoveCombaterScale(in_combater);
		}
	}

	private void sig_restoreSelfAssetTimeScale(ActionData in_data)
	{
		if (in_data != null)
		{
			in_data.IgnoreByCombatTimeScale = false;
		}
	}

	private void sig_forceLockTarget(bool isLongPress)
	{
		DCombater me;
		(List<DCombater> targets, List<Collider> hitbodys) markTargets;
		if (isLongPress)
		{
			_forceTarget = null;
		}
		else if (IsValidTarget(_forceTarget))
		{
			me = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			if (me != null && me.Alive && !(me.BindChar == null) && me.BindChar.Data != null)
			{
				markTargets = FindMarkTargets();
				if (markTargets.targets != null && markTargets.targets.Count > 0 && markTargets.hitbodys != null && markTargets.hitbodys.Count > 0 && !FindForceLockTarget())
				{
					_dictTempLock.Clear();
					FindForceLockTarget();
				}
			}
		}
		else if (IsValidTarget(_markTarget))
		{
			_forceTarget = _markTarget;
		}
		else
		{
			_markTarget = FindMarkTarget();
			_forceTarget = _markTarget;
		}
		bool FindForceLockTarget()
		{
			float num = float.MaxValue;
			DCombater dCombater = null;
			Collider collider = null;
			for (int i = 0; i < markTargets.targets.Count; i++)
			{
				if (!(markTargets.targets.get_Item(i).BindChar == null) && !_dictTempLock.Contains(markTargets.targets.get_Item(i).BindChar.RemoteSerial))
				{
					bool flag = markTargets.targets.get_Item(i).BindChar.Trait.Check(TagEnum.Object);
					float distanceToCollider = me.BindChar.GetDistanceToCollider(markTargets.hitbodys.get_Item(i));
					if (distanceToCollider < num)
					{
						num = distanceToCollider;
						dCombater = markTargets.targets.get_Item(i);
						collider = markTargets.hitbodys.get_Item(i);
					}
				}
			}
			if (dCombater != null && collider != null)
			{
				_markTarget = dCombater;
				_forceTarget = _markTarget;
				_hitBody = collider;
				_dictTempLock.Add(dCombater.BindChar.RemoteSerial);
				return true;
			}
			return false;
		}
	}

	public void ClearMarkTarget()
	{
		_markTarget = null;
		_lastTarget = null;
		_forceTarget = null;
	}

	public void SetMarkTarget(DCombater in_dc)
	{
		_markTarget = in_dc;
		_lastTarget = in_dc;
		_forceTarget = in_dc;
	}

	private void updateTargetMark()
	{
		if (!MonoSingleton<VGMain>.Valid() || MonoSingleton<VGMain>.Get().BootMode == VGMain.Mode.Dev_ActorPreview)
		{
			ClearMarkTarget();
			return;
		}
		if (_markTarget != null && (!_markTarget.Alive || _markTarget.Cloaking))
		{
			ClearMarkTarget();
		}
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater == null || !validCombater.Alive || validCombater.BindChar == null || validCombater.BindChar.Data == null)
		{
			ClearMarkTarget();
			return;
		}
		if (IsValidTarget(_forceTarget))
		{
			_lastPlayer = validCombater;
			_lastTarget = _forceTarget;
			Singleton<SignalManager>.Get().Find<Signal_Combat__SwitchAttackTip>()?.Invoke(isForce: true);
			Singleton<SignalManager>.Get().Find<Signal_Combat__FindTarget>()?.Invoke(validCombater, _forceTarget, _hitBody);
			return;
		}
		if (_lastPlayer == validCombater && ((validCombater.State != DCombatDefine.State.Hit && validCombater.State != DCombatDefine.State.Attack) || validCombater.GetNowActiveSkillType() == 2))
		{
			ClearMarkTarget();
		}
		if (Singleton<AuxOperationManager>.Get().InOpration || (validCombater.State == DCombatDefine.State.Attack && validCombater.GetNowActiveSkillType() == 10))
		{
			SkillAction skillAction = validCombater.Core?.attackParams?.activeSkillAction?.Owner?.EntryAction;
			float range;
			float angle;
			if (skillAction == null || skillAction.Data == null)
			{
				range = _longPressMarkRange;
				angle = _longPressMarkAngle;
			}
			else
			{
				range = skillAction.Data.targetRange;
				angle = skillAction.Data.attackAngle;
			}
			DCombater dCombater = validCombater.FindLongPressSkillTarget(range, angle, out var hitBody);
			if (_markTarget != null)
			{
				if (_markTarget != dCombater && Mathf.Abs(UnityEngine.Vector3.SignedAngle(validCombater.BindChar.Rotation * UnityEngine.Vector3.forward, _markTarget.BindChar.ActiveModel.transform.position - validCombater.BindChar.ActiveModel.transform.position, UnityEngine.Vector3.up)) > _longPressMarkThreshold)
				{
					_markTarget = dCombater;
					_hitBody = hitBody;
				}
			}
			else
			{
				_markTarget = dCombater;
				_hitBody = hitBody;
			}
		}
		else if (validCombater.State == DCombatDefine.State.Attack && validCombater.GetNowActiveSkillType() == 2)
		{
			SkillAction skillAction2 = validCombater.Core?.attackParams?.activeSkillAction;
			if (skillAction2 != null && skillAction2.Data != null)
			{
				float targetPriorRange = skillAction2.Data.targetPriorRange;
				float targetPriorRangeAngle = skillAction2.Data.targetPriorRangeAngle;
				float targetRange = skillAction2.Data.targetRange;
				float angle2 = skillAction2.Data.attackAngle;
				_markTarget = validCombater.FindManualSkillTarget(targetRange, angle2, targetPriorRange, targetPriorRangeAngle, out _hitBody, considerObject: true);
			}
		}
		else if (validCombater.State == DCombatDefine.State.Attack && validCombater.SkillTarget != null && !validCombater.SkillTarget.InManual && validCombater.SkillTarget.Alive && validCombater.SkillTarget.BindChar != null && _markTarget == null)
		{
			_markTarget = validCombater.SkillTarget;
			_hitBody = validCombater.TargetHitBody;
		}
		else if (_markTarget == null)
		{
			_markTarget = FindMarkTarget();
		}
		if (_markTarget != null && (!_markTarget.Alive || _markTarget.Cloaking))
		{
			ClearMarkTarget();
		}
		_lastPlayer = validCombater;
		_lastTarget = _markTarget;
		Singleton<SignalManager>.Get().Find<Signal_Combat__SwitchAttackTip>()?.Invoke(isForce: false);
		Singleton<SignalManager>.Get().Find<Signal_Combat__FindTarget>()?.Invoke(validCombater, _markTarget, _hitBody);
	}

	private bool IsValidTarget(DCombater dCombater)
	{
		return dCombater?.Alive ?? false;
	}

	private DCombater FindMarkTarget()
	{
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater == null || !validCombater.Alive || validCombater.BindChar == null || validCombater.BindChar.Data == null)
		{
			return null;
		}
		float markPriorRange = validCombater.BindChar.Data.markPriorRange;
		float priorAngle = validCombater.BindChar.Data.markPriorAngle;
		float markRange = validCombater.BindChar.Data.markRange;
		float angle = validCombater.BindChar.Data.markAngle;
		return validCombater.FindManualSkillTarget(markRange, angle, markPriorRange, priorAngle, out _hitBody, considerObject: true);
	}

	private (List<DCombater> targets, List<Collider> hitbodys) FindMarkTargets()
	{
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater == null || !validCombater.Alive || validCombater.BindChar == null || validCombater.BindChar.Data == null)
		{
			return (targets: null, hitbodys: null);
		}
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_BATTLE_LOCK_PARAM);
		num = ((num == 0) ? 9 : num);
		return validCombater.FindManualSkillTargets(num, 360f, 0f, 360f);
	}
}
