namespace VGame.Battle.Model.Audio
{
	public class VGameSndInstance
	{
		public static ISoundInstanceRegistry Registry;

		public const uint PlayCallbackFlags = 1048585u;

		private uint _sndEvtId;

		private uint _playingid;

		private ulong _instanceID;

		private bool _isInited;

		private int _fadeoutTime = -1;

		private int _fadeoutCurveId = -1;

		private bool _isProtected;

		private bool _stopping;

		private int _totalDuration;

		private bool _isStateGroupInstance;

		private string _cachedEvtName;

		public Action sndplayerror;

		public Action sndplaycomplete;

		private GameObject _parent;

		private int _bindid;

		private int _cachedid;

		private SoundType _type;

		private bool _reachedEnd;

		private Action<VGameSndInstance> _onPlay;

		private Action<VGameSndInstance> _onBreak;

		private Action<VGameSndInstance> _onDispose;

		public bool SendOssLog = (byte)(1) != 0;

		private AkCallbackManager.EventCallback callback;

		public int totalDuration => _totalDuration;

		public bool IsStateGroupInstance => _isStateGroupInstance;

		public bool IsProtected
		{
			get
			{
				return _isProtected;
			}
			set
			{
				_isProtected = value;
			}
		}

		public bool IsValid => _isInited;

		public string cachedEvtName => _cachedEvtName;

		public GameObject Parent => _parent;

		public int cachedid => _cachedid;

		public SoundType type => _type;

		public uint sndEvtId => _sndEvtId;

		public ulong instanceID => _instanceID;

		public bool IsPaused { get; private set; }

		public void MarkAsStateGroupInstance()
		{
			_isStateGroupInstance = (byte)(1) != 0;
		}

		public VGameSndInstance()
		{
			callback = EventCallBack;
		}

		public void setInstanceId(ulong instanceID)
		{
			_instanceID = instanceID;
		}

		public void SetBindObject(GameObject parent)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_bindid != 0)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					((ISoundInstanceRegistry)(Registry)).RemoveBindParent((_bindid), (VGameSndInstance)(this));
					_bindid = 0;
					return;
				case 2:
					_bindid = ((UnityEngine.Object)(parent)).GetInstanceID();
					((ISoundInstanceRegistry)(Registry)).AddBindParent((_bindid), (VGameSndInstance)(this));
					((VGameSndInstance)(this)).Update();
					return;
				default:
					_parent = parent;
					num = ((UnityEngine.Object)(parent) != (UnityEngine.Object)(null) ? 2 : 3);
					break;
				}
			}
		}

		public void AddCached(int v)
		{
			_cachedid = v;
			((ISoundInstanceRegistry)(Registry)).AddCached((v), (VGameSndInstance)(this));
		}

		public void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VGameSndInstance)(this)).setParam((Transform)(((GameObject)(_parent)).transform));
					return;
				}
				if ((UnityEngine.Object)(_parent) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void setParam(Vector3 pos, float FrontX = 0f, float FrontY = 0f, float FrontZ = 0f, float TopX = 0f, float TopY = 0f, float TopZ = 0f)
		{
			Vector3 vector = default;
			Vector3 vector2 = default;
						goto __obf_state_859_default;
			__obf_state_859_5:
				if (TopY == 1913848805)
				{
					goto __obf_state_859_8;
				}
				goto IL_0050;
			__obf_state_859_3:
				if (FrontY == 1913848805)
				{
					goto __obf_state_859_4;
				}
				goto IL_0070;
			__obf_state_859_default:
				vector = new Vector3(FrontX, FrontY, FrontZ);
				if (FrontX == 1913848805)
				{
					goto __obf_state_859_3;
				}
				goto IL_0070;
			__obf_state_859_2:
				vector2 = new Vector3(TopX, TopY, TopZ);
				if (TopX == 1913848805)
				{
					goto __obf_state_859_5;
				}
				goto IL_0050;
			__obf_state_859_4:
				if (FrontZ == 1913848805)
				{
					goto __obf_state_859_6;
				}
				goto IL_0070;
			__obf_state_859_0:
				vector2 = Vector3.up;
				goto IL_0050;
			__obf_state_859_8:
				if (TopZ == 1913848805)
				{
					goto __obf_state_859_0;
				}
				goto IL_0050;
			__obf_state_859_6:
				vector = Vector3.forward;
				goto IL_0070;
			__obf_state_859_7:
				{
					VGameSoundEngine.SetObjectPosition((_instanceID), (pos), (vector), (vector2));
					return;
				}
			IL_0050:
				goto __obf_state_859_7;
			IL_0070:
				goto __obf_state_859_2;


		}

		public void setParam(Transform trans)
		{
			VGameSoundEngine.SetObjectPosition((_instanceID), (((Transform)(trans)).position), (((Transform)(trans)).forward), (((Transform)(trans)).up));
		}

		public bool Play(SoundType type, uint sndevtid)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 2:
					_sndEvtId = sndevtid;
					_type = type;
					_playingid = VGameSoundEngine.PostEvent((_sndEvtId), (_instanceID), ((uint)(1048585)), (AkCallbackManager.EventCallback)(callback), (sndevtid));
					AudioUtils.AudioLogInfo((string)(ZString.Concat((string)("[VGameSndInstance "), (((VGameSndInstance)(this)).instanceID), (string)("] Play id="), (sndevtid), (string)(", _playingid="), (_playingid))), (((byte)(0))) != 0);
					((VGameSndInstance)(this)).IsPaused = (((byte)(0))) != 0;
					num = ((_playingid == 0) ? 0 : 1);
					break;
				default:
					num = ((!_isInited) ? 5 : 2);
					break;
				case 5:
					AudioUtils.AudioLogWarning((string)(ZString.Concat((string)("[VGameSndInstance "), (string)(((VGameSndInstance)(this)).instanceID.ToString()), (string)("] 未初始化!"))), (((byte)(1))) != 0, (((byte)(0))) != 0);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					AudioUtils.AudioLogWarning((string)(ZString.Concat((string)("[VGameSndInstance "), (string)(((VGameSndInstance)(this)).instanceID.ToString()), (string)("] Error id="), (string)(sndevtid.ToString()))), (((byte)(0))) != 0, (((byte)(0))) != 0);
					if (sndplayerror != null)
					{
						num = 4;
						break;
					}
					goto IL_01c1;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					sndplayerror();
					goto IL_01c1;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_01c1:
					num = 3;
					break;
				}
			}
		}

		public bool Play(SoundType type, string eventName)
		{
			int num = 7;
			Action<VGameSndInstance> action = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((_playingid == 0) ? 10 : 8);
					break;
				case 4:
					AudioUtils.AudioLogWarning((string)(ZString.Concat((string)("eventName="), (string)(eventName), (string)("[VGameSndInstance "), (string)(((VGameSndInstance)(this)).instanceID.ToString()), (string)("] Play null"))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 1:
					num = 11;
					break;
				case 5:
					action(this);
					goto case 1;
				case 9:
					num = ((!string.IsNullOrEmpty(eventName)) ? 3 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
				{
					_cachedEvtName = eventName;
					_type = type;
					_playingid = VGameSoundEngine.PostEvent((string)(eventName), (_instanceID), ((uint)ExprUtility.Multiply((1051080371), (-2065388461))), (AkCallbackManager.EventCallback)(callback), (eventName));
					AudioUtils.AudioLogInfo((string)(ZString.Concat((string)("[VGameSndInstance "), (((VGameSndInstance)(this)).instanceID), (string)("] Play event="), (string)(eventName), (string)(", _playingid="), (_playingid))), (((byte)(0))) != 0);
					_reachedEnd = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((VGameSndInstance)(this)).IsPaused = (((byte)(0))) != 0;
					Action<VGameSndInstance> onPlay = _onPlay;
					if (onPlay == null)
					{
						action = onPlay;
						num = 1;
					}
					else
					{
						action = onPlay;
						num = 5;
					}
					break;
				}
				case 2:
					AudioUtils.AudioLogWarning((string)(ZString.Concat((string)("eventName="), (string)(eventName), (string)("[VGameSndInstance "), (string)(((VGameSndInstance)(this)).instanceID.ToString()), (string)("] 未初始化!"))), (((byte)(1))) != 0, (((byte)(0))) != 0);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					AudioUtils.AudioLogWarning((string)(ZString.Concat((string)("[VGameSndInstance "), (string)(((VGameSndInstance)(this)).instanceID.ToString()), (string)("] Error event="), (string)(eventName))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (sndplayerror != null)
					{
						num = 6;
						break;
					}
					goto IL_00fe;
				default:
					num = ((!_isInited) ? 2 : 9);
					break;
				case 6:
					sndplayerror();
					goto IL_00fe;
				case 8:
					{
						return (byte)(1) != 0;
					}
					IL_00fe:
					num = 0;
					break;
				}
			}
		}

		public void setFadeOut(int fadeoutTime, int fadeoutCurveId)
		{
			_fadeoutTime = fadeoutTime;
			_fadeoutCurveId = fadeoutCurveId;
		}

		public void Stop()
		{
			int num = 12;
			Action<VGameSndInstance> action = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num = 0;
					break;
				case 3:
					if (_stopping)
					{
						return;
					}
					num = 14;
					break;
				case 1:
					VGameSoundEngine.StopPlayingID((_playingid), (_fadeoutTime), (AkCurveInterpolation)(_fadeoutCurveId));
					return;
				case 14:
					if (_playingid != 0)
					{
						num = 6;
						break;
					}
					goto IL_00ae;
				case 2:
					action(this);
					goto case 13;
				case 10:
					num = ((_fadeoutTime >= 0) ? 9 : 5);
					break;
				case 5:
					VGameSoundEngine.StopPlayingID((_playingid));
					return;
				case 0:
					if (_fadeoutTime >= 0)
					{
						num = 11;
						break;
					}
					goto IL_008b;
				case 4:
				{
					Action<VGameSndInstance> onBreak = _onBreak;
					if (onBreak == null)
					{
						action = onBreak;
						num = 13;
					}
					else
					{
						action = onBreak;
						num = 2;
					}
					break;
				}
				case 9:
					VGameSoundEngine.StopPlayingID((_playingid), (_fadeoutTime));
					return;
				case 6:
					if (_playingid != 0)
					{
						num = 7;
						break;
					}
					goto IL_00ae;
				case 11:
					if (_fadeoutCurveId >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_008b;
				default:
					if (!_isInited)
					{
						return;
					}
					num = 3;
					break;
				case 7:
					_stopping = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					AudioUtils.AudioLogInfo((string)(ZString.Concat((string)("[VGameSndInstance "), (((VGameSndInstance)(this)).instanceID), (string)("] Stop request, waiting AK_EndOfEvent to Dispose. playingid="), (_playingid), (string)(", event="), (string)(_cachedEvtName))), (((byte)(0))) != 0);
					if (!_reachedEnd)
					{
						num = 4;
						break;
					}
					goto case 13;
				case 8:
					{
						((VGameSndInstance)(this)).Dispose();
						return;
					}
					IL_00ae:
					num = 8;
					break;
					IL_008b:
					num = 10;
					break;
				}
			}
		}

		public unsafe bool GetSourcePlayPosition(out int positionMs, bool extrapolate = true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_playingid != 0)
					{
						num = 4;
						break;
					}
					goto IL_009d;
				case 4:
					if (_playingid == 0)
					{
						goto IL_009d;
					}
					num = 5;
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					positionMs = 0;
					num = (_isInited ? 0 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					{
						return VGameSoundEngine.GetSourcePlayPosition((_playingid), out positionMs, ((extrapolate ? ((byte)1) : ((byte)0))) != 0);
					}
					IL_009d:
					num = 1;
					break;
				}
			}
		}

		public bool Pause(int fadeout = 0)
		{
			int num = 0;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_sndEvtId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00d6;
				case 1:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Pause InstanceID({0}) called, event:{1}, success:{2}"), (_instanceID), (string)(((VGameSndInstance)(this)).cachedEvtName), ((flag ? ((byte)1) : ((byte)0))) != 0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (flag)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					((VGameSndInstance)(this)).IsPaused = (((byte)(1))) != 0;
					break;
				case 3:
					flag = VGameSoundEngine.PauseEvent((string)(_cachedEvtName), (_instanceID), (fadeout));
					goto IL_00d6;
				case 2:
					flag = VGameSoundEngine.PauseEvent((_sndEvtId), (_instanceID), (fadeout));
					goto IL_00d6;
				default:
					{
						flag = (byte)(0) != 0;
						num = ((!string.IsNullOrEmpty(_cachedEvtName)) ? 3 : 5);
						continue;
					}
					IL_00d6:
					num = 1;
					continue;
				}
				break;
			}
			return flag;
		}

		public void Resume(int fadeout = 0)
		{
			int num = 3;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					flag = VGameSoundEngine.ResumeEvent((string)(_cachedEvtName), (_instanceID), (fadeout));
					goto IL_0085;
				case 5:
					flag = VGameSoundEngine.ResumeEvent((_sndEvtId), (_instanceID), (fadeout));
					goto IL_0085;
				case 1:
					((VGameSndInstance)(this)).IsPaused = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					goto IL_005b;
				case 2:
					if (_sndEvtId != 0)
					{
						num = 5;
						break;
					}
					goto IL_0085;
				default:
					flag = (byte)(0) != 0;
					num = (string.IsNullOrEmpty(_cachedEvtName) ? 2 : 0);
					break;
				case 4:
					{
						AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Resume InstanceID({0}) called, event:{1}, success:{2}"), (_instanceID), (string)(((VGameSndInstance)(this)).cachedEvtName), ((flag ? ((byte)1) : ((byte)0))) != 0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0085:
					if (flag)
					{
						num = 1;
						break;
					}
					goto IL_005b;
					IL_005b:
					num = 4;
					break;
				}
			}
		}

		private void EventCallBack(object in_cookie, AkCallbackType in_type, object in_info)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Action action = sndplaycomplete;
					sndplaycomplete = null;
					action();
					return;
				}
				case 0:
				{
					AkDurationCallbackInfo akDurationCallbackInfo = (AkDurationCallbackInfo)in_info;
					_totalDuration = (int)((AkDurationCallbackInfo)(akDurationCallbackInfo)).fDuration;
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("[VGameSndInstance {0}, eventName {1} 音频时长 {2} ms"), (((VGameSndInstance)(this)).instanceID), (string)(((VGameSndInstance)(this)).cachedEvtName), (((VGameSndInstance)(this)).totalDuration))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				case 1:
					if (in_type == (AkCallbackType)8)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					_reachedEnd = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((VGameSndInstance)(this)).Dispose();
					if (sndplaycomplete != null)
					{
						num = 2;
						break;
					}
					return;
				default:
					AudioUtils.AudioLogInfo((string)(ZString.Concat((string)("[VGameSndInstance "), (((VGameSndInstance)(this)).instanceID), (string)("] AkCallbackType "), (AkCallbackType)((int)in_type), (string)("  event="), (string)(_cachedEvtName))), (((byte)(0))) != 0);
					num = ((in_type == (AkCallbackType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 1);
					break;
				}
			}
		}

		public void Dispose()
		{
			int num = 2;
			Action<VGameSndInstance> action2 = default;
			Action<VGameSndInstance> action = default;
			string text = default;
			bool stopping = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = 11;
					break;
				case 9:
					num = ((_fadeoutTime >= 0) ? 13 : 0);
					break;
				case 12:
				{
					Action<VGameSndInstance> onBreak = _onBreak;
					if (onBreak == null)
					{
						action2 = onBreak;
						num = 5;
					}
					else
					{
						action2 = onBreak;
						num = 15;
					}
					break;
				}
				case 3:
				{
					Action<VGameSndInstance> onDispose = _onDispose;
					if (onDispose == null)
					{
						action = onDispose;
						num = 16;
					}
					else
					{
						action = onDispose;
						num = 6;
					}
					break;
				}
				case 6:
					action(this);
					goto case 16;
				case 10:
					AudioUtils.AudioLogInfo((string)(ZString.Concat((string)("[VGameSndInstance "), (((VGameSndInstance)(this)).instanceID), (string)("] StopPlayingID "), (_playingid), (string)(", event="), (string)(text), (string)(", reachedEnd "), ((_reachedEnd ? ((byte)1) : ((byte)0))) != 0, (string)(", stoppedByRequest "), ((stopping ? ((byte)1) : ((byte)0))) != 0)), (((byte)(0))) != 0);
					if (!stopping)
					{
						num = 14;
						break;
					}
					goto IL_008b;
				case 8:
					if (_fadeoutCurveId >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_007e;
				case 16:
					num = 7;
					break;
				case 1:
					VGameSoundEngine.StopPlayingID((_playingid), (_fadeoutTime), (AkCurveInterpolation)(_fadeoutCurveId));
					goto IL_008b;
				case 11:
					if (_fadeoutTime >= 0)
					{
						num = 8;
						break;
					}
					goto IL_007e;
				default:
					if (!_isInited)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					VGameSoundEngine.StopPlayingID((_playingid));
					goto IL_008b;
				case 13:
					VGameSoundEngine.StopPlayingID((_playingid), (_fadeoutTime));
					goto IL_008b;
				case 15:
					action2(this);
					goto case 5;
				case 7:
					text = _cachedEvtName;
					((ISoundInstanceRegistry)(Registry)).Remove((VGameSndInstance)(this));
					_isInited = (byte)(0) != 0;
					_isStateGroupInstance = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					stopping = _stopping;
					_stopping = (byte)(0) != 0;
					((VGameSndInstance)(this)).SetBindObject((GameObject)(null));
					_parent = null;
					_bindid = 0;
					((VGameSndInstanceManager)(VGameSndInstanceManager.Instance)).ReturnSndInstance((VGameSndInstance)(this));
					if (_playingid != 0)
					{
						num = 10;
						break;
					}
					goto IL_008b;
				case 14:
					if (!_reachedEnd)
					{
						num = 12;
						break;
					}
					goto IL_008b;
				case 4:
					{
						_cachedEvtName = null;
						_sndEvtId = (uint)ExprUtility.Multiply((-1691519837), (0));
						_type = (SoundType)(0);
						_playingid = (uint)(0);
						_instanceID = (ulong)ExprUtility.Multiply((-1691519837), (0));
						SendOssLog = (byte)(1) != 0;
						((VGameSndInstance)(this)).IsPaused = (((byte)(0))) != 0;
						return;
					}
					IL_007e:
					num = 9;
					break;
					IL_008b:
					num = 4;
					break;
				}
			}
		}

		public void TriggerOnBreak()
		{
			int num = 1;
			Action<VGameSndInstance> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					action(this);
					goto case 0;
				case 0:
					num = 2;
					continue;
				case 2:
					_onBreak = null;
					return;
				}
				Action<VGameSndInstance> onBreak = _onBreak;
				if (onBreak == null)
				{
					action = onBreak;
					num = 0;
				}
				else
				{
					action = onBreak;
					num = 3;
				}
			}
		}

		public void setVolume(float volume, ulong listener = ulong.MaxValue)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_isInited)
					{
						return;
					}
					break;
				case 0:
					AudioUtils.AudioLogInfo((string)(ZString.Concat((string)("[VGameSndInstance "), (((VGameSndInstance)(this)).instanceID), (string)("] setVolume "), (volume), (string)("  event="), (string)(_cachedEvtName))), (((byte)(0))) != 0);
					VGameSoundEngine.SetGameObjectOutputBusVolume((((VGameSndInstance)(this)).instanceID), (listener), (volume));
					return;
				}
				num = 0;
			}
		}

		public void setVolumeDb(float db)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_isInited)
					{
						return;
					}
					break;
				case 0:
					AudioUtils.AudioLogInfo((string)(ZString.Concat((string)("[VGameSndInstance "), (((VGameSndInstance)(this)).instanceID), (string)("] setVolumeDb "), (db), (string)("  event="), (string)(_cachedEvtName))), (((byte)(0))) != 0);
					VGameSoundEngine.SetRtpcValue((string)("Realtime_Volume"), (db), (_instanceID));
					return;
				}
				num = 0;
			}
		}

		public void setPan(float pan)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_isInited)
					{
						return;
					}
					break;
				case 1:
					pan = Mathf.Clamp((pan), (-1716304675), (-1148162845));
					AudioUtils.AudioLogInfo((string)(ZString.Concat((string)("[VGameSndInstance "), (((VGameSndInstance)(this)).instanceID), (string)("] setPan "), (pan), (string)("  event="), (string)(_cachedEvtName))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					VGameSoundEngine.SetRtpcValue((string)("Realtime_Pan"), (pan), (_instanceID));
					return;
				}
				num = 1;
			}
		}

		public void init()
		{
						goto __obf_state_860_default;
			__obf_state_860_0:
				AudioUtils.AudioLogError((string)("[VGameSndInstance] 已经被占用!"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_860_4:
				if (!_isInited)
				{
					goto __obf_state_860_1;
				}
				goto IL_0066;
			__obf_state_860_2:
				if (_playingid == 0)
				{
					goto __obf_state_860_4;
				}
				goto IL_0066;
			__obf_state_860_default:
				if (_sndEvtId == 0)
				{
					goto __obf_state_860_2;
				}
				goto IL_0066;
			__obf_state_860_1:
				{
					_reachedEnd = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_stopping = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_totalDuration = ExprUtility.Multiply((-1691519837), (0));
					((VGameSndInstance)(this)).IsPaused = (((byte)(0))) != 0;
					_isInited = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
			IL_0066:
				goto __obf_state_860_0;


		}

		public static VGameSndInstance cInstance(ulong instanceid = 0uL, Action<VGameSndInstance> onPlayCb = null, Action<VGameSndInstance> onBreakCb = null, Action<VGameSndInstance> onDisposeCb = null)
		{
			VGameSndInstance vGameSndInstance = ((VGameSndInstanceManager)(VGameSndInstanceManager.Instance)).BorrowSndInstance((instanceid));
			((VGameSndInstance)(vGameSndInstance)).init();
			vGameSndInstance._onPlay = onPlayCb;
			vGameSndInstance._onBreak = onBreakCb;
			vGameSndInstance._onDispose = onDisposeCb;
			return vGameSndInstance;
		}

		public void SeekToPercent(float percent)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_isInited)
					{
						return;
					}
					break;
				case 0:
					VGameSoundEngine.SeekToPercent((string)(((VGameSndInstance)(this)).cachedEvtName), (((VGameSndInstance)(this)).instanceID), (percent), (_playingid));
					return;
				}
				num = 0;
			}
		}

		public void SeekToMs(int ms)
		{
						goto __obf_state_861_default;
			__obf_state_861_default:
				if (!_isInited)
				{
					return;
				}
				goto __obf_state_861_0;
			__obf_state_861_0:
				if (_totalDuration > 0)
				{
					goto __obf_state_861_1;
				}
				goto IL_0028;
			__obf_state_861_1:
				if (ms >= _totalDuration)
				{
					return;
				}
				goto IL_0028;
			__obf_state_861_3:
				{
					AudioUtils.AudioLogInfo((string)(ZString.Concat((string)("[VGameSndInstance "), (((VGameSndInstance)(this)).instanceID), (string)("] SeekToMs "), (ms), (string)("  event="), (string)(_cachedEvtName))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					VGameSoundEngine.SeekToMs((string)(((VGameSndInstance)(this)).cachedEvtName), (((VGameSndInstance)(this)).instanceID), (ms), (_playingid));
					return;
				}
			IL_0028:
				goto __obf_state_861_3;


		}
	}
}
