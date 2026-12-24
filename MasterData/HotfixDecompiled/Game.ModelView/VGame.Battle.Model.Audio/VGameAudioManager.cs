namespace VGame.Battle.Model.Audio
{
	public class VGameAudioManager : ISoundInstanceRegistry
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Play>d__113 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public AudioPlayInfo audio;

			public VGameAudioManager <>4__this;

			public GameObject followEntity;

			public SoundType type;

			public ulong instanceId;

			public bool noCondition;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGameAudioManager vGameAudioManager = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 13 : 7);
					int num4 = default;
					ETTask eTTask = default;
					string text = default;
					string text2 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 12:
							num3 = num4;
							((VGameAudioManager)(vGameAudioManager)).CheckAndTriggerStateGroup((string)(((AudioPlayInfo)(audio)).StateGroupEvent));
							goto IL_0365;
						case 1:
							if (!string.IsNullOrEmpty(text2))
							{
								num2 = 16;
								continue;
							}
							goto IL_029a;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a9;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							((VGameAudioManager)(vGameAudioManager)).SetState((string)(((AudioPlayInfo)(audio)).StateGroupName), (string)(((AudioPlayInfo)(audio)).StateName));
							goto IL_01ff;
						case 15:
							followEntity = null;
							goto IL_02b2;
						case 16:
							((VGameAudioManager)(vGameAudioManager)).Play((SoundType)((int)type), (string)(text2), (instanceId), ((noCondition ? ((byte)1) : ((byte)0))) != 0, (null), (-1), (-1), (GameObject)(followEntity), (string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_029a;
						case 11:
							instanceId = (ulong)ExprUtility.Multiply((1831489523), (-734349424));
							goto IL_028e;
						case 6:
							if (!string.IsNullOrEmpty(((AudioPlayInfo)(audio)).StateGroupName))
							{
								num2 = 2;
								continue;
							}
							goto IL_01ff;
						case 2:
							if (!string.IsNullOrEmpty(((AudioPlayInfo)(audio)).StateName))
							{
								num2 = 10;
								continue;
							}
							goto IL_01ff;
						default:
							if (audio == null)
							{
								break;
							}
							num2 = 14;
							continue;
						case 0:
							if (num4 == 0)
							{
								num2 = 15;
								continue;
							}
							goto IL_02b2;
						case 4:
							if (type == (SoundType)(1))
							{
								num2 = 8;
								continue;
							}
							goto IL_028e;
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00a9;
						case 14:
							text = null;
							text2 = null;
							num3 = 0;
							text = ((AudioPlayInfo)(audio)).BankName;
							text2 = ((AudioPlayInfo)(audio)).EventName;
							if (((AudioPlayInfo)(audio)).StateGroupCheck)
							{
								num4 = num3;
								num2 = 12;
								continue;
							}
							goto IL_0365;
						case 8:
							if (instanceId == 0L)
							{
								num2 = 11;
								continue;
							}
							goto IL_028e;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01ff:
							num2 = 5;
							continue;
							IL_00a9:
							num2 = 3;
							continue;
							IL_0365:
							num4 = num3;
							num2 = 0;
							continue;
							IL_029a:
							num2 = 6;
							continue;
							IL_028e:
							num2 = 1;
							continue;
							IL_02b2:
							num2 = 4;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static VGameAudioManager _instance = null;

		public static float ThirdPlayerVolume = -300083321;

		private bool adaptiveVolume;

		private Dictionary<SoundType, GameSettingProperty> prop_volume;

		private Dictionary<SoundType, GameSettingProperty> prop_mute;

		private Dictionary<SoundType, GameSettingProperty> prop_volume_default;

		private Dictionary<SoundType, GameSettingProperty> prop_mute_default;

		private List<string> GlobalBank;

		private List<string> CommonFightBank;

		private Dictionary<string, string> replacedSound;

		private List<VGameSndInstance> m_current;

		private Dictionary<ulong, List<VGameSndInstance>> m_currentByInstanceId;

		public HashSet<string> nohave_sound;

		private HashSet<string> addPath;

		private Dictionary<string, uint> loadedFilePackages;

		private VGameAudioManagerNew AudioNew;

		private bool isPause;

		private bool _waitForClearBgm;

		private VGameAudioBizService _bizService;

		private bool Init;

		public VGameAudioEventManager EventManager;

		public bool isopenNewModel;

		public static bool AllowUnloadPackage = (byte)(1) != 0;

		public int MaxInstance;

		private bool enable;

		private const string INIT_BANK_FILE = "Init.bnk";

		private static bool s_initBankReloadTried;

		private static System.Type s_akGameObjType;

		private static MethodInfo s_akGameObjUnregister;

		private static System.Type s_akListenerType;

		private static FieldInfo s_akListenerIsDefault;

		private const string INIT_AUDIO_BANK = "init_audio";

		private const string INIT_AUDIO_BNK_FILE = "init_audio.bnk";

		private const string INIT_AUDIO_PCK_FILE = "init_audio.pck";

		private const int INIT_AUDIO_MAX_UNLOAD = 4;

		private static bool s_initAudioReloadTried;

		public static string AudioLanguage = "Chinese";

		private HashSet<string> localizedBanks;

		private string localizedBanksLanguage;

		private float localizedBanksNextTryTime;

		private const float LOCALIZED_BANKS_RETRY_INTERVAL = 3f;

		private static readonly char[] s_dirSeparators;

		private string lastevtbgm;

		[CompilerGenerated]
		private Action<string> m_SoundRemoved;

		private int LOADING_BGM_ID;

		public List<AudioBindNode> _bindNodeList;

		public static Vector3 _position;

		public static Vector3 _front;

		private Dictionary<int, List<VGameSndInstance>> dicCachedSnd;

		public static VGameAudioManager Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new VGameAudioManager();
				}
				return _instance;
			}
		}

		public static bool AudioLog
		{
			get
			{
				return AudioUtils.AudioLog;
			}
			set
			{
				AudioUtils.AudioLog = value;
			}
		}

		bool ISoundInstanceRegistry.AudioLog => VGameAudioManager.AudioLog;

		public int InstanceCount => m_current.Count;

		public bool Enable
		{
			get
			{
				return enable;
			}
			set
			{
								goto __obf_state_836_default;
				__obf_state_836_1:
					enable = value;
					if (!enable)
					{
						goto __obf_state_836_2;
					}
					return;
				__obf_state_836_2:
					((VGameAudioManager)(this)).StopAll();
					return;
				__obf_state_836_default:
					if (enable != value)
					{
						goto __obf_state_836_1;
					}
					return;


			}
		}

		public IReadOnlyList<VGameSndInstance> AliveInstances => m_current;

		public bool AdaptiveVolume
		{
			get
			{
				return adaptiveVolume;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (adaptiveVolume != value)
						{
							break;
						}
						return;
					case 1:
						AudioUtils.AudioLogInfo((string)(ZString.Concat((string)("AdaptiveVolume="), (string)(value.ToString()))), (((byte)(0))) != 0);
						adaptiveVolume = value;
						((VGameAudioManager)(this)).UpdateAllVolume();
						return;
					}
					num = 1;
				}
			}
		}

		public Transform ListenerFollowTarget { get; set; }

		public event Action<string> SoundRemoved
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<string> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_SoundRemoved;
						break;
					case 1:
					{
						Action<string> action = action2;
						Action<string> value2 = (Action<string>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_SoundRemoved, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<string> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_SoundRemoved;
						break;
					case 0:
					{
						Action<string> action = action2;
						Action<string> value2 = (Action<string>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_SoundRemoved, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public void Mute(bool value)
		{
			switch (value ? 0 : 1)
			{
			default:
				((VGameAudioManager)(this)).Play((SoundType)(0), (string)("Play_voice_open"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
				break;
			case 1:
				((VGameAudioManager)(this)).Play((SoundType)(0), (string)("Play_voice_close"), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
				break;
			}
		}

		private VGameAudioManager()
		{
			switch (0)
			{
			}
			prop_volume = new Dictionary<SoundType, GameSettingProperty>(new SoundTypeComparer());
			prop_mute = new Dictionary<SoundType, GameSettingProperty>(new SoundTypeComparer());
			prop_volume_default = new Dictionary<SoundType, GameSettingProperty>(new SoundTypeComparer());
			prop_mute_default = new Dictionary<SoundType, GameSettingProperty>(new SoundTypeComparer());
			GlobalBank = new List<string>();
			CommonFightBank = new List<string>
			{
				"char_baishenyao_90010001.bnk", "char_common_hurt.bnk", "char_common_jinchang.bnk", "char_common_pofang.bnk", "char_common_xianshen.bnk", "char_dongaili_90008001.bnk", "char_nalulu_90007001.bnk", "char_nalulu_yaxian_70007001.bnk", "char_qihai_90004001.bnk", "char_shanbao_90005001.bnk",
				"char_tafei_90009001.bnk", "char_tiandou_90006001.bnk", "char_xingtong_90003001.bnk", "vo_battle_baishenyao_90010001.bnk", "vo_battle_dongaili_90008001.bnk", "vo_battle_nalulu_90007001.bnk", "vo_battle_qihai_90004001.bnk", "vo_battle_shanbao_90005001.bnk", "vo_battle_tafei_90009001.bnk", "vo_battle_tiandou_90006001.bnk",
				"vo_battle_xingtong_90003001.bnk"
			};
			replacedSound = new Dictionary<string, string>();
			m_current = new List<VGameSndInstance>();
			m_currentByInstanceId = new Dictionary<ulong, List<VGameSndInstance>>();
			nohave_sound = new HashSet<string>();
			addPath = new HashSet<string>();
			loadedFilePackages = new Dictionary<string, uint>();
			EventManager = new VGameAudioEventManager();
			isopenNewModel = (byte)(1) != 0;
			MaxInstance = ExprUtility.Add((-2060908889), (2060908989));
			enable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			lastevtbgm = "";
			LOADING_BGM_ID = 1;
			_bindNodeList = new List<AudioBindNode>();
			dicCachedSnd = new Dictionary<int, List<VGameSndInstance>>();
			base..ctor();
			((VGameAudioManager)(this)).Enable = (((byte)(1))) != 0;
			VGameSndInstance.Registry = this;
			_bizService = new VGameAudioBizService(this);
			((HashSet<string>)(addPath)).Clear();
			IEnumerator enumerator = Enum.GetValues(typeof(SoundType)).GetEnumerator();
			try
			{
				while (true)
				{
					IL_0469:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_027a;
							}
							num = 0;
							continue;
						}
						SoundType key = (SoundType)enumerator.Current;
						GameSettingProperty gameSettingProperty = GameSettingProperty.Create((string)(ZString.Concat((string)(key.ToString()), (string)(".VolumeCur"))), (1908845755), (((byte)(1))) != 0);
						((GameSettingProperty)(gameSettingProperty)).Updated += (Action<GameSettingProperty>)(new Action<GameSettingProperty>(UpdateProp));
						prop_volume[key] = gameSettingProperty;
						GameSettingProperty gameSettingProperty2 = GameSettingProperty.Create((string)(ZString.Concat((string)(key.ToString()), (string)(".MuteDefaultCur"))), (1), (((byte)(1))) != 0);
						((GameSettingProperty)(gameSettingProperty2)).Updated += (Action<GameSettingProperty>)(new Action<GameSettingProperty>(UpdateProp));
						prop_mute[key] = gameSettingProperty2;
						GameSettingProperty gameSettingProperty3 = GameSettingProperty.Create((string)(ZString.Concat((string)(key.ToString()), (string)(".Volume"))), (1908845755), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((GameSettingProperty)(gameSettingProperty3)).Updated += (Action<GameSettingProperty>)(new Action<GameSettingProperty>(UpdateProp));
						prop_volume_default[key] = gameSettingProperty3;
						GameSettingProperty gameSettingProperty4 = GameSettingProperty.Create((string)(ZString.Concat((string)(key.ToString()), (string)(".Mute"))), (1), (((byte)(1))) != 0);
						((GameSettingProperty)(gameSettingProperty4)).Updated += (Action<GameSettingProperty>)(new Action<GameSettingProperty>(UpdateProp));
						prop_mute_default[key] = gameSettingProperty4;
						((GameSettingProperty)(gameSettingProperty)).Value = (((GameSettingProperty)(gameSettingProperty3)).Value);
						((GameSettingProperty)(gameSettingProperty2)).Value = (((GameSettingProperty)(gameSettingProperty4)).Value);
						goto IL_0469;
						continue;
						end_IL_027a:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
					break;
				}
			}
			switch (0)
			{
			}
			((VGameAudioManager)(this)).UpdateAllVolume();
			AkBankManager.OnLoadBank = OnLoadBank;
			AkBankManager.OnUnloadBank = OnUnloadBank;
			AkBankManager.BankLoadNameResolver = GetLanguagedBankName;
		}

		public void InitAuido()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameAudioManager)(this)).TryReloadPatchedInitAudio();
					goto IL_007a;
				case 3:
					s_initAudioReloadTried = (byte)(1) != 0;
					goto IL_007a;
				case 0:
					{
						((VGameAudioManager)(this)).LoadGlobalBank((((byte)(1))) != 0);
						return;
					}
					IL_007a:
					num = 0;
					continue;
				}
				((VGameAudioManager)(this)).UpdateAllVolume();
				Init = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				((VGameAudioManager)(this)).InitPath();
				num = (((VGameAudioManager)(this)).TryReloadPatchedInitBank() ? 3 : 1);
			}
		}

		public void DisposeAudio()
		{
			Init = (byte)(0) != 0;
			((VGameAudioManager)(this)).LoadGlobalBank((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((VGameAudioManager)(this)).Clear();
			((VGameAudioManager)(this)).LoadCommonFightBank((((byte)(0))) != 0);
			((VGameAudioManager)(this)).StopAll();
		}

		public void PreLoadBattleBnk()
		{
			((VGameAudioManager)(this)).LoadCommonFightBank((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void DisposeBattleAudio()
		{
			((VGameAudioManager)(this)).LoadCommonFightBank((((byte)(0))) != 0);
		}

		private void UpdateProp(GameSettingProperty gm)
		{
			switch (0)
			{
			}
			SoundType soundType = (SoundType)3;
			bool flag = (byte)(0) != 0;
			IEnumerator enumerator = Enum.GetValues(typeof(SoundType)).GetEnumerator();
			int num;
			try
			{
				SoundType soundType2 = default;
				while (true)
				{
					IL_00c0:
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							soundType = soundType2;
							flag = (byte)(1) != 0;
							goto end_IL_004d;
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_004d;
							}
							num = 2;
							continue;
						}
						soundType2 = (SoundType)enumerator.Current;
						if (((GameSettingProperty)(gm)).Name.Contains(soundType2.ToString()))
						{
							num = 1;
							continue;
						}
						goto IL_00c0;
						continue;
						end_IL_004d:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
					break;
				}
			}
			if (!flag)
			{
				return;
			}
			num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((VGameAudioManager)(this)).UpdateVolume((SoundType)((int)soundType));
					return;
				default:
					num = (((GameSettingProperty)(gm)).Name.Contains("Cur") ? 2 : 0);
					break;
				case 0:
					((VGameAudioManager)(this)).UpdateDefaultVolume((SoundType)((int)soundType));
					return;
				}
			}
		}

		public void InitPath()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Init)
					{
						break;
					}
					return;
				case 1:
				{
					string defaultBasePath = AkBasePathGetter.DefaultBasePath;
					string path = AkBasePathGetter.GetPlatformName();
					string path2 = System.IO.Path.Combine(defaultBasePath, path);
					string text = System.IO.Path.Combine(PatchPathLayout.PufferPlatformRoot, path2);
					string text2 = System.IO.Path.Combine(PatchPathLayout.HotUpdatePlatformRoot, path2);
					using (IEnumerator<string> enumerator = WwisePatchBasePath.RegisteredPaths.GetEnumerator())
					{
						while (true)
						{
							IL_00af:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_008a;
								}
								string current = enumerator.Current;
								((HashSet<string>)(addPath)).Add((string)(current));
								goto IL_00af;
								continue;
								end_IL_008a:
								break;
							}
							break;
						}
					}
					switch (0)
					{
					}
					bool flag = ((VGameAudioManager)(this)).TryAddBasePath((string)(text2), (((byte)(0))) != 0);
					((VGameAudioManager)(this)).TryAddBasePath((string)(text), ((flag ? ((byte)1) : ((byte)0))) != 0);
					Init = (byte)(1) != 0;
					return;
				}
				}
				num = 1;
			}
		}

		public void AddErrorEvent(string sound)
		{
		}

		public void AddReplaced(string sound, string replaced)
		{
			replacedSound[sound] = replaced;
		}

		public void RemoveReplaced(string sound)
		{
			replacedSound.Remove(sound);
		}

		public void ClearReplaced()
		{
			replacedSound.Clear();
		}

		public void AddBasePath(string audioPath)
		{
			((VGameAudioManager)(this)).TryAddBasePath((string)(audioPath), (((byte)(0))) != 0);
		}

		private bool TryAddBasePath(string audioPath, bool force)
		{
			int num;
			if (!force)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00b1;
			IL_00b1:
			num = 0;
			goto IL_000b;
			IL_000b:
			AKRESULT aKRESULT = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((HashSet<string>)(addPath)).Add((string)(audioPath));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					aKRESULT = AkSoundEngine.AddBasePath((string)(audioPath));
					WwiseLogger.Log((string)("AddBasePath"), (string)(ZString.Format((string)("path={0}, result={1}, force={2}"), (string)(audioPath), (AKRESULT)((int)aKRESULT), ((force ? ((byte)1) : ((byte)0))) != 0)));
					num = ((aKRESULT != (AKRESULT)(1)) ? 3 : 4);
					continue;
				case 1:
					return (byte)(0) != 0;
				case 3:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("AddBasePath 未生效: {0}, {1}"), (string)(audioPath), (AKRESULT)((int)aKRESULT))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (byte)(0) != 0;
				}
				if (!((HashSet<string>)(addPath)).Contains((string)(audioPath)))
				{
					break;
				}
				num = 1;
			}
			goto IL_00b1;
		}

		private bool TryReloadPatchedInitBank()
		{
			int num;
			if (!s_initBankReloadTried)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0043;
			IL_0043:
			num = 7;
			goto IL_000b;
			IL_000b:
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 8:
					s_initBankReloadTried = (byte)(1) != 0;
					num = (WwisePatchBasePath.IsUnchangedSinceEngineInit((string)("Init.bnk")) ? 4 : 5);
					continue;
				case 4:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Init.bnk 引擎初始化时已加载热更版本，跳过重载: {0}"), (string)(text))), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 1:
					text = VGameAudioManager.FindPatchedSoundBankFile((string)("Init.bnk"));
					num = (string.IsNullOrEmpty(text) ? 3 : 8);
					continue;
				case 5:
					num = (VGameAudioManager.InitAkReflection() ? 6 : 2);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 6:
				{
					AudioUtils.AudioLogWarning((string)(ZString.Format((string)("检测到热更 Init.bnk，开始重载: {0}"), (string)(text))), (((byte)(1))) != 0, (((byte)(0))) != 0);
					VideoBackground[] array = VGameAudioManager.ReleaseVideoBgAudio();
					((VGameAudioManager)(this)).ReloadInitBank();
					VGameAudioManager.ReplayVideoBgAudio((array));
					return (byte)(1) != 0;
				}
				}
				if (AkSoundEngine.IsInitialized())
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_0043;
		}

		private static string FindPatchedSoundBankFile(string fileName)
		{
			return PatchPathLayout.GetReadPath((string)(System.IO.Path.Combine(AkBasePathGetter.DefaultBasePath, AkBasePathGetter.GetPlatformName(), fileName)), (((byte)(0))) != 0, (((byte)(0))) != 0);
		}

		private static VideoBackground[] ReleaseVideoBgAudio()
		{
			VideoBackground[] array = default;
			int num2 = default;
			VideoBackground[] array2 = default;
						goto __obf_state_837_default;
			__obf_state_837_0:
				((VideoBackground)(array[num2])).ReleaseAudio();
				num2 += 1;
				goto IL_002a;
			__obf_state_837_default:
				array2 = UnityEngine.Object.FindObjectsByType<VideoBackground>((FindObjectsInactive)(1), (FindObjectsSortMode)(ExprUtility.Multiply((-1691519837), (0))));
				array = array2;
				num2 = 0;
				goto IL_002a;
			__obf_state_837_1:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_837_0;
					}
					return array2;
				}
			IL_002a:
				goto __obf_state_837_1;


		}

		private static void ReplayVideoBgAudio(VideoBackground[] bgs)
		{
			int num = 0;
			VideoBackground videoBackground = default;
			VideoBackground[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					videoBackground = array[num2];
					if ((UnityEngine.Object)(videoBackground) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0060;
				default:
					array = bgs;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0060;
				case 1:
					if (num2 < array.Length)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					{
						((VideoBackground)(videoBackground)).ReplayAudio();
						break;
					}
					IL_0060:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		private unsafe void ReloadInitBank()
		{
			int num = 15;
			Behaviour behaviour2 = default;
			UnityEngine.Object[] array = default;
			int num2 = default;
			Behaviour behaviour = default;
			AKRESULT aKRESULT = default;
			uint num3 = default;
			UnityEngine.Object[] array2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					behaviour2 = array[num2] as Behaviour;
					if ((object)behaviour2 != null)
					{
						num = 9;
						break;
					}
					goto IL_0109;
				case 5:
					if ((bool)s_akListenerIsDefault.GetValue(behaviour2))
					{
						num = 2;
						break;
					}
					goto IL_0109;
				case 16:
					((Behaviour)(behaviour)).enabled = (((byte)(0))) != 0;
					((Behaviour)(behaviour)).enabled = (((byte)(1))) != 0;
					goto IL_02f2;
				case 6:
					AudioUtils.AudioLogError((string)(ZString.Format((string)("ReloadInitBank 加载 {0} 失败: {1}"), (string)("Init.bnk"), (AKRESULT)((int)aKRESULT))), (((byte)(0))) != 0);
					goto IL_0197;
				case 9:
					if (((Behaviour)(behaviour2)).isActiveAndEnabled)
					{
						num = 5;
						break;
					}
					goto IL_0109;
				case 1:
					num = ((num2 < array.Length) ? 12 : 18);
					break;
				case 11:
					num = ((num2 < array.Length) ? 4 : 0);
					break;
				case 3:
					num = ((num2 < array.Length) ? 13 : 14);
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0238;
				case 14:
					array = UnityEngine.Object.FindObjectsByType((System.Type)(s_akListenerType), (FindObjectsInactive)(0), (FindObjectsSortMode)(0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_018b;
				case 0:
					AkSoundEngine.UnregisterAllGameObjects();
					VGameSoundEngine.ClearRegisteredGameObjects();
					AkSoundEngine.RenderAudio();
					AkBankManager.UnloadAllBanks((HashSet<string>)(null));
					AkBankManager.DoUnloadBanks();
					AkSoundEngine.ClearBanks();
					aKRESULT = AkSoundEngine.LoadBank((string)("Init.bnk"), out *(uint*)((UIntPtr)(&num3)));
					num = ((aKRESULT == (AKRESULT)ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 6);
					break;
				case 8:
					AudioUtils.AudioLogWarning((string)(ZString.Format((string)("ReloadInitBank 成功, bankID={0}"), (num3))), (((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_0197;
				default:
					((VGameAudioManager)(this)).StopAll();
					array2 = UnityEngine.Object.FindObjectsByType((System.Type)(s_akGameObjType), (FindObjectsInactive)(1), (FindObjectsSortMode)(ExprUtility.Multiply((-1691519837), (0))));
					array = array2;
					num2 = 0;
					goto IL_0214;
				case 2:
					AkSoundEngine.AddDefaultListener((GameObject)(((UnityEngine.Component)(behaviour2)).gameObject));
					goto IL_0109;
				case 10:
					if (((Behaviour)(behaviour)).isActiveAndEnabled)
					{
						num = 16;
						break;
					}
					goto IL_02f2;
				case 17:
					array = array2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0238;
				case 19:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_018b;
				case 13:
					behaviour = array[num2] as Behaviour;
					if ((object)behaviour != null)
					{
						num = 10;
						break;
					}
					goto IL_02f2;
				case 4:
				{
					UnityEngine.Object obj = array[num2];
					s_akGameObjUnregister.Invoke(obj, null);
					num2 += 1;
					goto IL_0214;
				}
				case 18:
					{
						VGameSoundEngine.ReapplyCachedGlobalValues();
						return;
					}
					IL_0109:
					num = 19;
					break;
					IL_0214:
					num = 11;
					break;
					IL_018b:
					num = 1;
					break;
					IL_0238:
					num = 3;
					break;
					IL_0197:
					num = 17;
					break;
					IL_02f2:
					num = 7;
					break;
				}
			}
		}

		private static bool InitAkReflection()
		{
			int num = 9;
			System.Type type5 = default;
			object obj2 = default;
			object obj4 = default;
			int num2 = default;
			int num4 = default;
			System.Type type2 = default;
			while (true)
			{
				object obj3;
				object obj;
				int num5;
				int num3;
				switch (num)
				{
				case 8:
					obj3 = type5.GetField("isDefaultListener", (BindingFlags)(20));
					goto IL_01a2;
				case 7:
					obj = null;
					goto IL_017e;
				case 0:
				{
					s_akGameObjUnregister = (MethodInfo)obj2;
					s_akListenerType = System.Type.GetType("AkAudioListener, AK.Wwise.Unity.MonoBehaviour");
					System.Type type4 = s_akListenerType;
					if ((object)type4 == null)
					{
						type5 = type4;
						num = 11;
					}
					else
					{
						type5 = type4;
						num = 8;
					}
					break;
				}
				case 1:
					s_akListenerIsDefault = (FieldInfo)obj4;
					num = ((s_akGameObjUnregister != null) ? 10 : 6);
					break;
				case 11:
					obj3 = null;
					goto IL_01a2;
				case 4:
					num5 = num2;
					AudioUtils.AudioLogError((string)("ReloadInitBank: 反射 AkGameObj.Unregister / AkAudioListener.isDefaultListener 失败，跳过重载"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01c9;
				case 2:
					num5 = num4;
					if (num5 == 0)
					{
						num2 = num5;
						num = 4;
						break;
					}
					goto IL_01c9;
				default:
				{
					s_akGameObjType = System.Type.GetType("AkGameObj, AK.Wwise.Unity.MonoBehaviour");
					System.Type type3 = s_akGameObjType;
					if ((object)type3 == null)
					{
						type2 = type3;
						num = 7;
					}
					else
					{
						type2 = type3;
						num = 3;
					}
					break;
				}
				case 10:
					num3 = ((s_akListenerIsDefault != null) ? 1 : 0);
					goto IL_01af;
				case 6:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01af;
				case 3:
					obj = type2.GetMethod("Unregister", (BindingFlags)ExprUtility.Multiply((-875938825), (1760768908)), null, System.Type.EmptyTypes, null);
					goto IL_017e;
				case 5:
					{
						return (byte)num2 != 0;
					}
					IL_01af:
					num4 = num3;
					num = 2;
					break;
					IL_01a2:
					obj4 = obj3;
					num = 1;
					break;
					IL_01c9:
					num2 = num5;
					num = 5;
					break;
					IL_017e:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		private void TryReloadPatchedInitAudio()
		{
			if (s_initAudioReloadTried)
			{
				return;
			}
			int num2 = default;
			string text = default;
			VideoBackground[] array = default;
						goto __obf_state_838_default;
			__obf_state_838_9:
				if (num2 >= 4)
				{
					goto IL_008b;
				}
				goto __obf_state_838_1;
			__obf_state_838_5:
				s_initAudioReloadTried = (byte)(1) != 0;
				if (WwisePatchBasePath.IsUnchangedSinceEngineInit((string)("init_audio.bnk")))
				{
					goto __obf_state_838_2;
				}
				goto IL_0182;
			__obf_state_838_6:
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				goto __obf_state_838_5;
			__obf_state_838_7:
				AudioUtils.AudioLogWarning((string)(ZString.Format((string)("检测到热更 init_audio，开始重载: {0}"), (string)(text))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
				array = VGameAudioManager.ReleaseVideoBgAudio();
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_018d;
			__obf_state_838_0:
				AudioUtils.AudioLogInfo((string)(ZString.Format((string)("init_audio 闪屏时已加载热更版本，跳过重载: {0}"), (string)(text))), (((byte)(0))) != 0);
				return;
			__obf_state_838_1:
				num2 += 1;
				if (AkSoundEngine.UnloadBank((string)("init_audio"), (IntPtr.Zero)) != (AKRESULT)(1))
				{
					goto IL_008b;
				}
				goto IL_018d;
			__obf_state_838_4:
				text = VGameAudioManager.FindPatchedSoundBankFile((string)("init_audio.pck"));
				goto IL_01ab;
			__obf_state_838_2:
				if (WwisePatchBasePath.IsUnchangedSinceEngineInit((string)("init_audio.pck")))
				{
					goto __obf_state_838_0;
				}
				goto IL_0182;
			__obf_state_838_default:
				if (AkSoundEngine.IsInitialized())
				{
					goto __obf_state_838_10;
				}
				return;
			__obf_state_838_10:
				text = VGameAudioManager.FindPatchedSoundBankFile((string)("init_audio.bnk"));
				if (string.IsNullOrEmpty(text))
				{
					goto __obf_state_838_4;
				}
				goto IL_01ab;
			__obf_state_838_8:
				{
					AudioUtils.AudioLogWarning((string)(ZString.Format((string)("ReloadInitAudio: UnloadBank 调用 {0} 次"), (num2))), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					VGameAudioManager.ReplayVideoBgAudio((array));
					return;
				}
			IL_008b:
				goto __obf_state_838_8;
			IL_0182:
				goto __obf_state_838_7;
			IL_01ab:
				goto __obf_state_838_6;
			IL_018d:
				goto __obf_state_838_9;


		}

		public void LoadGlobalBank(bool isload)
		{
			int num = 3;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text = GlobalBank[num2];
					if (!string.IsNullOrEmpty(text))
					{
						num = ((!isload) ? 4 : 2);
						break;
					}
					goto IL_006c;
				case 2:
					((VGameAudioManager)(this)).LoadBank((string)(text), (((byte)(0))) != 0, (((byte)(0))) != 0);
					goto IL_006c;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007c;
				case 4:
					((VGameAudioManager)(this)).UnLoadBank((string)(text), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_006c;
				case 0:
					if (num2 >= GlobalBank.Count)
					{
						if (!isload)
						{
							AkBankManager.DoUnloadBanks();
						}
						return;
					}
					num = 1;
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_007c;
					}
					IL_006c:
					num = 5;
					break;
					IL_007c:
					num = 0;
					break;
				}
			}
		}

		public void LoadCommonFightBank(bool isload)
		{
			int num = 0;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((VGameAudioManager)(this)).LoadBank((string)(text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					goto IL_00a8;
				case 5:
					num2 += 1;
					goto IL_0066;
				case 2:
					text = CommonFightBank[num2];
					if (!string.IsNullOrEmpty(text))
					{
						num = ((!isload) ? 4 : 3);
						break;
					}
					goto IL_00a8;
				case 1:
					if (num2 >= CommonFightBank.Count)
					{
						if (!isload)
						{
							AkBankManager.DoUnloadBanks();
						}
						return;
					}
					num = 2;
					break;
				case 4:
					((VGameAudioManager)(this)).UnLoadBank((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
					goto IL_00a8;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0066;
					}
					IL_00a8:
					num = 5;
					break;
					IL_0066:
					num = 1;
					break;
				}
			}
		}

		private HashSet<string> GetLocalizedBanks()
		{
						goto __obf_state_839_default;
			__obf_state_839_default:
				if (localizedBanks != null)
				{
					goto __obf_state_839_0;
				}
				goto IL_005c;
			__obf_state_839_0:
				if (!string.Equals(localizedBanksLanguage, AudioLanguage, (StringComparison)(4)))
				{
					goto IL_005c;
				}
				goto IL_0064;
			__obf_state_839_1:
				((VGameAudioManager)(this)).TryInitLocalizedBanks();
				goto IL_0064;
			__obf_state_839_3:
				{
					return localizedBanks;
				}
			IL_0064:
				goto __obf_state_839_3;
			IL_005c:
				goto __obf_state_839_1;


		}

		private void TryInitLocalizedBanks()
		{
			int num = 1;
			string audioLanguage = default;
			float num2 = default;
			string text2 = default;
			HashSet<string> hashSet = default;
			string fileNameWithoutExtension = default;
			List<string> list = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					audioLanguage = AudioLanguage;
					if (string.IsNullOrEmpty(audioLanguage))
					{
						return;
					}
					num = 0;
					break;
				case 0:
					num2 = Time.realtimeSinceStartup;
					if (num2 < localizedBanksNextTryTime)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					localizedBanksNextTryTime = num2 + -875652431;
					string text = System.IO.Path.Combine(AkBasePathGetter.DefaultBasePath, AkBasePathGetter.GetPlatformName(), audioLanguage);
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 7:
								AudioUtils.AudioLogInfo((string)(ZString.Format((string)("语言目录下暂无 .bnk，分语言 bank 集合延后初始化: {0}"), (string)(text))), (((byte)(0))) != 0);
								return;
							case 12:
								if (text2.EndsWith(".bnk", (StringComparison)5))
								{
									num = 5;
									break;
								}
								goto IL_016b;
							case 1:
								((HashSet<string>)(hashSet)).Add((string)(fileNameWithoutExtension));
								goto IL_016b;
							default:
								Log.Info((string)(ZString.Format((string)("{1}分语言 bank 集合初始化开始: language={0} time={2}"), (string)(audioLanguage), (string)("[VGameAudio]"), (Time.time))));
								list = PatchPathLayout.ListFiles((string)(text));
								if (list != null)
								{
									num = 4;
									break;
								}
								goto IL_0215;
							case 2:
								num = ((((HashSet<string>)(hashSet)).Count != 0) ? 6 : 7);
								break;
							case 8:
								hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
								num3 = 0;
								goto IL_0233;
							case 9:
								text2 = list[num3];
								if (!string.IsNullOrEmpty(text2))
								{
									num = 12;
									break;
								}
								goto IL_016b;
							case 10:
								num = ((num3 >= list.Count) ? 2 : 9);
								break;
							case 4:
								if (list.Count == 0)
								{
									goto IL_0215;
								}
								num = 8;
								break;
							case 11:
								num3 += 1;
								goto IL_0233;
							case 0:
								AudioUtils.AudioLogInfo((string)(ZString.Format((string)("语言目录尚未就绪，分语言 bank 集合延后初始化: {0}"), (string)(text))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								return;
							case 5:
								fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(text2);
								if (!string.IsNullOrEmpty(fileNameWithoutExtension))
								{
									num = 1;
									break;
								}
								goto IL_016b;
							case 6:
								{
									localizedBanks = hashSet;
									localizedBanksLanguage = audioLanguage;
									Log.Info((string)(ZString.Format((string)("{2}分语言 bank 集合初始化完成: language={0}, count={1}  time={3}"), (string)(audioLanguage), (((HashSet<string>)(hashSet)).Count), (string)("[VGameAudio]"), (Time.time))));
									return;
								}
								IL_016b:
								num = 11;
								break;
								IL_0215:
								num = 0;
								break;
								IL_0233:
								num = 10;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						AudioUtils.AudioLogError((string)(ZString.Format((string)("扫描语言目录失败: {0}, {1}"), (string)(text), (string)(ex2.Message))), (((byte)(0))) != 0);
						return;
					}
				}
				}
			}
		}

		public string GetLanguagedBankName(string bankName)
		{
			HashSet<string> hashSet = default;
			string text = default;
			string audioLanguage = default;
						goto __obf_state_840_default;
			__obf_state_840_2:
				if (!((HashSet<string>)(hashSet)).Contains((string)(text)))
				{
					goto IL_0026;
				}
				goto __obf_state_840_0;
			__obf_state_840_3:
				hashSet = ((VGameAudioManager)(this)).GetLocalizedBanks();
				if (hashSet != null)
				{
					goto __obf_state_840_2;
				}
				goto IL_0026;
			__obf_state_840_4:
				if (string.IsNullOrEmpty(audioLanguage))
				{
					goto IL_0030;
				}
				goto __obf_state_840_3;
			__obf_state_840_default:
				if (!string.IsNullOrEmpty(bankName))
				{
					goto __obf_state_840_5;
				}
				return bankName;
			__obf_state_840_5:
				text = VGameAudioManager.GetBankBaseName((string)(bankName));
				audioLanguage = AudioLanguage;
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_840_4;
				}
				goto IL_0030;
			__obf_state_840_0:
				{
					return ZString.Concat((string)(audioLanguage), (string)("/"), (string)(text));
				}
			IL_0026:
				return text;
			IL_0030:
				return text;


		}

		public void ClearLocalizedBankCache()
		{
			localizedBanks = null;
			localizedBanksLanguage = null;
			localizedBanksNextTryTime = 1913848805;
		}

		private unsafe void LoadFilePackageIfExists(string bankName)
		{
			int num = 4;
			string text2 = default;
			uint num2 = default;
			string text = default;
			AKRESULT aKRESULT = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					loadedFilePackages[text2] = num2;
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Loaded File Package: {0} (ID: {1})"), (string)(text), (num2))), (((byte)(0))) != 0);
					return;
				case 1:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("File Package [{0}] already loaded"), (string)(text2))), (((byte)(0))) != 0);
					return;
				case 6:
					num2 = (uint)(0);
					aKRESULT = AkSoundEngine.LoadFilePackage((string)(text), out *(uint*)((UIntPtr)(&num2)));
					WwiseLogger.Log((string)("LoadFilePackage"), (string)(ZString.Format((string)("fileName={0}, packageID={1}, result={2}"), (string)(text), (num2), (AKRESULT)((int)aKRESULT))));
					num = ((aKRESULT == (AKRESULT)(1)) ? 0 : 5);
					break;
				case 3:
				{
					text = ZString.Concat((string)(text2), (string)(".pck"));
					string path = AkBasePathGetter.GetPlatformName();
					num = ((!string.IsNullOrEmpty(PatchPathLayout.GetReadPath((string)(System.IO.Path.Combine(AkBasePathGetter.DefaultBasePath, path, text)), (((byte)(0))) != 0, (((byte)(0))) != 0))) ? 6 : 2);
					break;
				}
				case 2:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("File Package not found, skip loading: {0}"), (string)(text))), (((byte)(0))) != 0);
					return;
				default:
					text2 = ((VGameAudioManager)(this)).GetLanguagedBankName((string)(bankName));
					num = (loadedFilePackages.ContainsKey(text2) ? 1 : 3);
					break;
				case 5:
					AudioUtils.AudioLogError((string)(ZString.Format((string)("Failed to load File Package: {0}, Error: {1}"), (string)(text), (AKRESULT)((int)aKRESULT))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		private void UnloadFilePackageIfLoaded(string bankName)
		{
			if (!AllowUnloadPackage)
			{
				return;
			}
			int num = 1;
			string text = default;
			uint num2 = default;
			AKRESULT aKRESULT = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (AkBankManager.GetBankRefCount((string)(text)) > 0)
					{
						return;
					}
					num = 4;
					continue;
				case 0:
					loadedFilePackages.Remove(text);
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Unloaded File Package: {0} (ID: {1})"), (string)(text), (num2))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 4:
					num2 = loadedFilePackages[text];
					aKRESULT = AkSoundEngine.UnloadFilePackage((num2));
					WwiseLogger.Log((string)("UnloadFilePackage"), (string)(ZString.Format((string)("baseName={0}, packageID={1}, result={2}"), (string)(text), (num2), (AKRESULT)((int)aKRESULT))));
					num = ((aKRESULT != (AKRESULT)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 0);
					continue;
				case 3:
					AudioUtils.AudioLogError((string)(ZString.Format((string)("Failed to unload File Package: {0} (ID: {1}), Error: {2}"), (string)(text), (num2), (AKRESULT)((int)aKRESULT))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				text = ((VGameAudioManager)(this)).GetLanguagedBankName((string)(bankName));
				if (loadedFilePackages.ContainsKey(text))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public void LoadBank(string name, bool decodeBank = false, bool saveDecodedBank = false)
		{
			((VGameAudioManager)(this)).InitPath();
			AkBankManager.LoadBank((string)(name), ((decodeBank ? ((byte)1) : ((byte)0))) != 0, ((saveDecodedBank ? ((byte)1) : ((byte)0))) != 0);
		}

		public void UnLoadBank(string name, bool force = false, bool immediately = false)
		{
			AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Unload Bank: {0}"), (string)(name))), (((byte)(0))) != 0);
			AkBankManager.UnloadBank((string)(name), ((force ? ((byte)1) : ((byte)0))) != 0, ((immediately ? ((byte)1) : ((byte)0))) != 0);
		}

		public unsafe void UnloadAllBanks(HashSet<string> whitelist = null)
		{
			switch (0)
			{
			}
			List<string> list = AkBankManager.GetBankList();
			HashSet<string> hashSet = default;
			VGame.Core.Pool.PooledObject<HashSet<string>> pooledObject = VGame.Core.Pool.HashSetPool<string>.Get(out *(HashSet<string>*)((UIntPtr)(&hashSet)));
			try
			{
				switch (0)
				{
				}
				List<string>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					string current = default;
					while (true)
					{
						IL_00c9:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0062;
								}
								num = 2;
								continue;
							case 0:
								if (VGameAudioManager.IsBankInWhitelist((string)(current), (HashSet<string>)(whitelist)))
								{
									break;
								}
								goto IL_00d2;
							case 1:
								((VGameAudioManager)(this)).StopSoundInstanceByBank((string)(current));
								break;
							default:
								{
									current = enumerator.Current;
									if (whitelist != null)
									{
										num = 0;
										continue;
									}
									goto IL_00d2;
								}
								IL_00d2:
								num = 1;
								continue;
							}
							goto IL_00c9;
							continue;
							end_IL_0062:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				}
				AudioUtils.AudioLogInfo((string)(ZString.Format((string)("UnloadAllBanks: whitelist={0}"), (HashSet<string>)(whitelist))), (((byte)(0))) != 0);
				AkBankManager.UnloadAllBanks((HashSet<string>)(whitelist));
				((VGameAudioManager)(this)).UnloadAllFilePackages();
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
		}

		public unsafe int StopSoundInstanceByBank(string bank)
		{
			int num = 2;
			List<VGameSndInstance> list = default;
			int num3 = default;
			VGameSndInstance vGameSndInstance2 = default;
			int num2 = default;
			VGameSndInstance vGameSndInstance = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!string.IsNullOrEmpty(bank)) ? 1 : 0);
					break;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
				{
					string b = VGameAudioManager.GetBankBaseName((string)(bank));
					VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
					try
					{
						num = 5;
						while (true)
						{
							switch (num)
							{
							case 11:
								AudioUtils.AudioLogInfo((string)(ZString.Format((string)("StopSoundInstanceByBank: bank={0}, matchCount={1}"), (string)(bank), (list.Count))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								num3 = 0;
								goto IL_0145;
							case 13:
								vGameSndInstance2 = list[num3];
								if (vGameSndInstance2 != null)
								{
									num = 1;
									break;
								}
								goto IL_01c9;
							case 9:
								num3 += 1;
								goto IL_0145;
							case 2:
								return ExprUtility.Multiply((-1691519837), (0));
							case 1:
								((VGameSndInstance)(vGameSndInstance2)).Dispose();
								goto IL_01c9;
							case 0:
								num = ((num2 < m_current.Count) ? 7 : 3);
								break;
							case 3:
								num = ((list.Count == 0) ? 2 : 11);
								break;
							default:
								num2 = 0;
								goto IL_01a3;
							case 7:
								vGameSndInstance = m_current[num2];
								if (vGameSndInstance != null)
								{
									num = 10;
									break;
								}
								goto IL_0259;
							case 10:
								if (!string.IsNullOrEmpty(((VGameSndInstance)(vGameSndInstance)).cachedEvtName))
								{
									num = 14;
									break;
								}
								goto IL_0259;
							case 14:
								text = ((VGameAudioManager)(this)).getSoundEventBank((string)(((VGameSndInstance)(vGameSndInstance)).cachedEvtName));
								if (!string.IsNullOrEmpty(text))
								{
									num = 4;
									break;
								}
								goto IL_0259;
							case 6:
								num2 = ExprUtility.Add((num2), (1));
								goto IL_01a3;
							case 8:
								num = ((num3 >= list.Count) ? 12 : 13);
								break;
							case 15:
								list.Add(vGameSndInstance);
								goto IL_0259;
							case 4:
								if (string.Equals(VGameAudioManager.GetBankBaseName((string)(text)), b, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
								{
									num = 15;
									break;
								}
								goto IL_0259;
							case 12:
								{
									return list.Count;
								}
								IL_01c9:
								num = 9;
								break;
								IL_0259:
								num = 6;
								break;
								IL_01a3:
								num = 0;
								break;
								IL_0145:
								num = 8;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private unsafe static bool IsBankInWhitelist(string bank, HashSet<string> whitelist)
		{
			int num;
			if (whitelist != null)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_002c;
			IL_002c:
			num = 1;
			goto IL_0009;
			IL_0009:
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
				{
					string b = VGameAudioManager.GetBankBaseName((string)(bank));
					HashSet<string>.Enumerator enumerator = whitelist.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0118:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								case 0:
									if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										goto end_IL_0075;
									}
									num = 2;
									continue;
								default:
									text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
									if (!string.IsNullOrEmpty(text))
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									if (string.Equals(VGameAudioManager.GetBankBaseName((string)(text)), b, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
									{
										num = 1;
										continue;
									}
									break;
								}
								goto IL_0118;
								continue;
								end_IL_0075:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
				if (((HashSet<string>)(whitelist)).Count != 0)
				{
					num = 2;
					continue;
				}
				break;
			}
			goto IL_002c;
		}

		private static string GetBankBaseName(string bank)
		{
			string text = default;
			int num2 = default;
						goto __obf_state_841_default;
			__obf_state_841_default:
				if (!string.IsNullOrEmpty(bank))
				{
					goto __obf_state_841_2;
				}
				return bank;
			__obf_state_841_2:
				text = VGameAudioManager.NormalizeBankName((string)(bank));
				num2 = text.LastIndexOfAny(s_dirSeparators);
				if (num2 >= 0)
				{
					goto __obf_state_841_0;
				}
				return text;
			__obf_state_841_0:
				return text.Substring(num2 + ExprUtility.Xor((-2097817526), (-2097817525)));


		}

		private static string NormalizeBankName(string bank)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (bank.EndsWith(".bnk", (StringComparison)5))
					{
						num = 0;
						continue;
					}
					break;
				default:
					if (string.IsNullOrEmpty(bank))
					{
						return bank;
					}
					num = 3;
					continue;
				case 0:
					return bank.Substring(ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Subtract((bank.Length), (".bnk".Length)));
				case 3:
					if (bank.Length > ".bnk".Length)
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return bank;
		}

		public void Clear()
		{
			int num = 3;
			string item = default;
			int num2 = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (CommonFightBank.IndexOf(item) == -1)
					{
						num = 0;
						break;
					}
					goto IL_002a;
				case 1:
					num = ((num2 < list.Count) ? 4 : 6);
					break;
				case 4:
					item = list[num2];
					if (GlobalBank.IndexOf(item) == -1)
					{
						num = 5;
						break;
					}
					goto IL_002a;
				default:
					list = AkBankManager.GetBankList();
					num2 = 0;
					goto IL_005f;
				case 0:
					((VGameAudioManager)(this)).StopSoundInstanceByBank((string)(list[num2]));
					((VGameAudioManager)(this)).UnLoadBank((string)(list[num2]), (((byte)(1))) != 0, (((byte)(1))) != 0);
					goto IL_002a;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005f;
				case 6:
					{
						AkBankManager.DoUnloadBanks();
						((VGameAudioManager)(this)).UnloadAllFilePackages();
						return;
					}
					IL_005f:
					num = 1;
					break;
					IL_002a:
					num = 2;
					break;
				}
			}
		}

		private void UnloadAllFilePackages()
		{
			if (!AllowUnloadPackage)
			{
				return;
			}
			int num = 1;
			KeyValuePair<string, uint> current = default;
			AKRESULT aKRESULT = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (loadedFilePackages.Count == 0)
					{
						return;
					}
					break;
				case 0:
				{
					List<KeyValuePair<string, uint>>.Enumerator enumerator = new List<KeyValuePair<string, uint>>(loadedFilePackages).GetEnumerator();
					try
					{
						while (true)
						{
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 1:
									AudioUtils.AudioLogError((string)(ZString.Format((string)("Failed to unload File Package: {0} (ID: {1}), Error: {2}"), (string)(current.Key), (current.Value), (AKRESULT)((int)aKRESULT))), (((byte)(0))) != 0);
									goto IL_00f6;
								default:
									current = enumerator.Current;
									if (AkBankManager.GetBankRefCount((string)(current.Key)) <= ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 5;
										continue;
									}
									break;
								case 3:
									AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Unloaded File Package: {0} (ID: {1})"), (string)(current.Key), (current.Value))), (((byte)(0))) != 0);
									goto IL_00f6;
								case 2:
									loadedFilePackages.Remove(current.Key);
									break;
								case 5:
									aKRESULT = AkSoundEngine.UnloadFilePackage((current.Value));
									WwiseLogger.Log((string)("UnloadFilePackage"), (string)(ZString.Format((string)("baseName={0}, packageID={1}, result={2}"), (string)(current.Key), (current.Value), (AKRESULT)((int)aKRESULT))));
									num = ((aKRESULT == (AKRESULT)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 1);
									continue;
								case 4:
									{
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									IL_00f6:
									num = 2;
									continue;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public void PauseAll()
		{
						goto __obf_state_842_default;
			__obf_state_842_1:
				((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Pause_All"), ((ulong)(0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
				isPause = (byte)(1) != 0;
				return;
			__obf_state_842_0:
				AudioUtils.AudioLogInfo((string)(ZString.Format((string)(" PauseAll called\n{0}"), (string)(StackTraceUtility.ExtractStackTrace()))), (((byte)(0))) != 0);
				goto IL_001d;
			__obf_state_842_default:
				{
					if (!isPause)
					{
						if (AudioUtils.AudioLog)
						{
							goto __obf_state_842_0;
						}
						goto IL_001d;
					}
					return;
				}
			IL_001d:
				goto __obf_state_842_1;


		}

		public void ResumeAll()
		{
						goto __obf_state_843_default;
			__obf_state_843_1:
				AudioUtils.AudioLogInfo((string)(ZString.Format((string)("ResumeAll called\n{0}"), (string)(StackTraceUtility.ExtractStackTrace()))), (((byte)(0))) != 0);
				goto IL_0068;
			__obf_state_843_default:
				if (isPause)
				{
					if (AudioUtils.AudioLog)
					{
						goto __obf_state_843_1;
					}
					goto IL_0068;
				}
				return;
			__obf_state_843_2:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Resume_All"), ((ulong)(0)), (((byte)(1))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					isPause = (byte)(0) != 0;
					return;
				}
			IL_0068:
				goto __obf_state_843_2;


		}

		public void SetState(string state, string value)
		{
			if (!Index.Define.isEnableAudio)
			{
				return;
			}
			int num;
			if (AudioUtils.AudioLog)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0064;
			IL_0008:
			switch (num)
			{
			case 0:
				VGameSoundEngine.SetState((string)(state), (string)(value));
				return;
			}
			AudioUtils.AudioLogInfo((string)(ZString.Format((string)(" SetState: {0} value: {1})"), (string)(state), (string)(value))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			goto IL_0064;
			IL_0064:
			num = 0;
			goto IL_0008;
		}

		public void SetSwitch(string switchGroup, string switchState, ulong instanceId)
		{
			if (!Index.Define.isEnableAudio)
			{
				return;
			}
						goto __obf_state_844_default;
			__obf_state_844_3:
				AudioUtils.AudioLogError((string)(ZString.Format((string)("SetSwitch 参数为空: group={0}, value={1}"), (string)(switchGroup), (string)(switchState))), (((byte)(0))) != 0);
				return;
			__obf_state_844_default:
				if (!string.IsNullOrEmpty(switchGroup))
				{
					goto __obf_state_844_1;
				}
				goto IL_0059;
			__obf_state_844_1:
				if (!string.IsNullOrEmpty(switchState))
				{
					goto __obf_state_844_0;
				}
				goto IL_0059;
			__obf_state_844_0:
				{
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)(" SetSwitch: group={0}, value={1}, instanceId={2}"), (string)(switchGroup), (string)(switchState), (instanceId))), (((byte)(0))) != 0);
					VGameSoundEngine.SetSwitch((string)(switchGroup), (string)(switchState), (instanceId));
					return;
				}
			IL_0059:
				goto __obf_state_844_3;


		}

		public ulong PlayWithSwitch(SoundType type, string eventName, string switchGroup, string switchState, ulong instanceId = 0uL, bool noCondition = false, int fadeOutTime = -1, int fadeOutCurveId = -1, GameObject followEntity = null, string bank = null)
		{
			int num;
			if (!Index.Define.isEnableAudio)
			{
				num = 1;
			}
			else
			{
				if (instanceId != 0L)
				{
					goto IL_0042;
				}
				num = 0;
			}
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				break;
			default:
				return (ulong)(0);
			case 2:
				((VGameAudioManager)(this)).SetSwitch((string)(switchGroup), (string)(switchState), (instanceId));
				return ((VGameAudioManager)(this)).Play((SoundType)((int)type), (string)(eventName), (instanceId), ((noCondition ? ((byte)1) : ((byte)0))) != 0, (null), (fadeOutTime), (fadeOutCurveId), (GameObject)(followEntity), (string)(bank), (((byte)(1))) != 0);
			}
			instanceId = (ulong)(120000);
			goto IL_0042;
			IL_0042:
			num = 2;
			goto IL_0008;
		}

		public void SetRtpc(VolumeType type, float value)
		{
			int num = 3;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					VGameSoundEngine.SetRtpcValue((string)(text), (value));
					AkSoundEngine.RenderAudio();
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("SetRtpc: {0} = {1}"), (string)(text), (value))), (((byte)(0))) != 0);
					return;
				default:
					text = null;
					num = type switch
					{
						VolumeType.Sound => 0, 
						VolumeType.UI => 8, 
						VolumeType.Music => 5, 
						VolumeType.Dialog => 7, 
						VolumeType.Main => 4, 
						_ => 1, 
					};
					break;
				case 4:
					text = "Volume_Main";
					goto IL_00a5;
				case 1:
					AudioUtils.AudioLogError((string)(ZString.Concat((string)("Unknown VolumeType: "), (string)(type.ToString()))), (((byte)(0))) != 0);
					return;
				case 5:
					text = "Volume_Music";
					goto IL_00a5;
				case 0:
					text = "Volume_Sound";
					goto IL_00a5;
				case 2:
					if (!string.IsNullOrEmpty(text))
					{
						num = 6;
						break;
					}
					return;
				case 8:
					text = "Volume_UI";
					goto IL_00a5;
				case 7:
					{
						text = "Volume_Dialog";
						goto IL_00a5;
					}
					IL_00a5:
					num = 2;
					break;
				}
			}
		}

		public void SetRtpc(string name, float value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(name))
					{
						break;
					}
					return;
				case 0:
					VGameSoundEngine.SetRtpcValue((string)(name), (value));
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("SetRtpc: {0} = {1}"), (string)(name), (value))), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void ChangeBgm(string name)
		{
			int num;
			if (AudioUtils.AudioLog)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0085;
			IL_0085:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					lastevtbgm = ((VGameSndInstance)(m_current[num2])).cachedEvtName;
					goto IL_0058;
				case 0:
					if (((VGameSndInstance)(m_current[num2])).type == (SoundType)(1))
					{
						num = 2;
						continue;
					}
					goto IL_0058;
				case 4:
					num2 -= 1;
					goto IL_0114;
				case 3:
					lastevtbgm = "";
					num2 = m_current.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0114;
				case 6:
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 5 : 0);
					continue;
				case 5:
					{
						((VGameAudioManager)(this)).Play((SoundType)(1), (string)(name), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
						return;
					}
					IL_0058:
					num = 4;
					continue;
					IL_0114:
					num = 6;
					continue;
				}
				break;
			}
			AudioUtils.AudioLogInfo((string)(ZString.Format((string)("[VGameAudioManager] ChangeBgm({0}) called\n{1}"), (string)(name), (string)(StackTraceUtility.ExtractStackTrace()))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			goto IL_0085;
		}

		public void ChangeBgm(int musicId)
		{
			int num;
			if (AudioUtils.AudioLog)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0145;
			IL_0145:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((VGameSndInstance)(m_current[num2])).type == (SoundType)(1))
					{
						num = 4;
						continue;
					}
					goto IL_008f;
				case 1:
					lastevtbgm = "";
					num2 = m_current.Count - (1);
					goto IL_00f3;
				case 0:
					num = ((num2 < 0) ? 2 : 5);
					continue;
				case 4:
					lastevtbgm = ((VGameSndInstance)(m_current[num2])).cachedEvtName;
					goto IL_008f;
				case 6:
					num2 -= 1;
					goto IL_00f3;
				case 2:
					{
						((VGameAudioManager)(this)).Play((SoundType)(1), (musicId), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null));
						return;
					}
					IL_008f:
					num = 6;
					continue;
					IL_00f3:
					num = 0;
					continue;
				}
				break;
			}
			AudioUtils.AudioLogInfo((string)(ZString.Format((string)("ChangeBgm({0}) called\n{1}"), (musicId), (string)(StackTraceUtility.ExtractStackTrace()))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			goto IL_0145;
		}

		public void ResetLastBGM()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(lastevtbgm))
					{
						break;
					}
					return;
				case 1:
					((VGameAudioManager)(this)).Play((SoundType)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(lastevtbgm), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
					lastevtbgm = "";
					return;
				}
				num = 1;
			}
		}

		public void Stop(SoundType type)
		{
			int num;
			if (AudioUtils.AudioLog)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0156;
			IL_0156:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VGameSndInstance)(m_current[num2])).Stop();
					goto IL_0060;
				case 3:
					if (num2 < 0)
					{
						return;
					}
					num = 2;
					continue;
				case 6:
					num2 = ExprUtility.Subtract((m_current.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0068;
				case 4:
					if (!((VGameSndInstance)(m_current[num2])).IsProtected)
					{
						num = 0;
						continue;
					}
					goto IL_0060;
				case 1:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0068;
				case 2:
					{
						if (((VGameSndInstance)(m_current[num2])).type == type)
						{
							num = 4;
							continue;
						}
						goto IL_0060;
					}
					IL_0060:
					num = 1;
					continue;
					IL_0068:
					num = 3;
					continue;
				}
				break;
			}
			AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Stop({0}) called, count={1}\n{2}"), (SoundType)((int)type), (m_current.Count), (string)(StackTraceUtility.ExtractStackTrace()))), (((byte)(0))) != 0);
			goto IL_0156;
		}

		private VGameSndInstance FindStateGroupInstance(string eventName, ulong instanceId)
		{
			int num = 4;
			List<VGameSndInstance> value = default;
			int num2 = default;
			VGameSndInstance vGameSndInstance = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (m_currentByInstanceId.TryGetValue(instanceId, out value))
					{
						num = 0;
						continue;
					}
					break;
				default:
					if (string.IsNullOrEmpty(eventName))
					{
						return null;
					}
					if (instanceId != 0L)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 += 1;
					goto IL_0059;
				case 6:
					if (((VGameSndInstance)(vGameSndInstance)).IsValid)
					{
						num = 3;
						continue;
					}
					goto IL_0049;
				case 1:
					if (((VGameSndInstance)(vGameSndInstance)).cachedEvtName == eventName)
					{
						return vGameSndInstance;
					}
					goto IL_0049;
				case 3:
					if (((VGameSndInstance)(vGameSndInstance)).IsStateGroupInstance)
					{
						num = 1;
						continue;
					}
					goto IL_0049;
				case 7:
					if (num2 < value.Count)
					{
						num = 8;
						continue;
					}
					return null;
				case 0:
					num2 = 0;
					goto IL_0059;
				case 8:
					{
						vGameSndInstance = value[num2];
						if (vGameSndInstance != null)
						{
							num = 6;
							continue;
						}
						goto IL_0049;
					}
					IL_0049:
					num = 2;
					continue;
					IL_0059:
					num = 7;
					continue;
				}
				break;
			}
			return null;
		}

		public void Pause(SoundType type)
		{
			int num2 = default;
						goto __obf_state_845_default;
			__obf_state_845_0:
				if (((VGameSndInstance)(m_current[num2])).type == type)
				{
					goto __obf_state_845_3;
				}
				goto IL_004d;
			__obf_state_845_4:
				if (num2 >= m_current.Count)
				{
					return;
				}
				goto __obf_state_845_0;
			__obf_state_845_2:
				num2 += 1;
				goto IL_002a;
			__obf_state_845_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_002a;
			__obf_state_845_3:
				{
					((VGameSndInstance)(m_current[num2])).Pause((0));
					goto IL_004d;
				}
			IL_002a:
				goto __obf_state_845_4;
			IL_004d:
				goto __obf_state_845_2;


		}

		public unsafe void PauseByInstanceID(ulong instanceId, bool operateMusic = true)
		{
			switch (0)
			{
			default:
			{
				List<VGameSndInstance> list = default;
				VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
				try
				{
					int num = 1;
					VGameSndInstance current = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							AudioUtils.AudioLogInfo((string)(ZString.Format((string)("PauseByInstanceID({0}) Instance not found "), (instanceId))), (((byte)(0))) != 0);
							return;
						default:
							((VGameAudioManager)(this)).GetInstanceByInstanceID((instanceId), (List<VGameSndInstance>)(list));
							num = ((list.Count == 0) ? 2 : 0);
							break;
						case 0:
						{
							List<VGameSndInstance>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (((VGameSndInstance)(current)).IsStateGroupInstance)
											{
												break;
											}
											goto IL_00cb;
										case 0:
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											return;
										case 3:
											((VGameSndInstance)(current)).Pause((0));
											break;
										default:
											{
												current = enumerator.Current;
												if (!operateMusic)
												{
													num = 2;
													continue;
												}
												goto IL_00cb;
											}
											IL_00cb:
											num = 3;
											continue;
										}
										break;
									}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void Resume(SoundType type)
		{
			int num2 = default;
						goto __obf_state_846_default;
			__obf_state_846_4:
				num2 += 1;
				goto IL_009e;
			__obf_state_846_2:
				if (num2 >= m_current.Count)
				{
					return;
				}
				goto __obf_state_846_3;
			__obf_state_846_default:
				num2 = 0;
				goto IL_009e;
			__obf_state_846_3:
				if (((VGameSndInstance)(m_current[num2])).type == type)
				{
					goto __obf_state_846_1;
				}
				goto IL_0058;
			__obf_state_846_1:
				{
					((VGameSndInstance)(m_current[num2])).Resume((0));
					goto IL_0058;
				}
			IL_0058:
				goto __obf_state_846_4;
			IL_009e:
				goto __obf_state_846_2;


		}

		public unsafe void ResumeByInstanceID(ulong instanceId, bool operateMusic = true)
		{
			switch (0)
			{
			default:
			{
				List<VGameSndInstance> list = default;
				VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
				try
				{
					int num = 2;
					VGameSndInstance current = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							AudioUtils.AudioLogInfo((string)(ZString.Format((string)("ResumeByInstanceID({0}) Instance not found "), (instanceId))), (((byte)(0))) != 0);
							return;
						default:
							((VGameAudioManager)(this)).GetInstanceByInstanceID((instanceId), (List<VGameSndInstance>)(list));
							num = ((list.Count == 0) ? 1 : 0);
							break;
						case 0:
						{
							List<VGameSndInstance>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 0:
											((VGameSndInstance)(current)).Resume((ExprUtility.Multiply((-1691519837), (0))));
											break;
										default:
											current = enumerator.Current;
											if (!operateMusic)
											{
												num = 3;
												continue;
											}
											goto IL_0113;
										case 3:
											if (((VGameSndInstance)(current)).IsStateGroupInstance)
											{
												break;
											}
											goto IL_0113;
										case 1:
											{
												if (enumerator.MoveNext())
												{
													num = 2;
													continue;
												}
												return;
											}
											IL_0113:
											num = 0;
											continue;
										}
										break;
									}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void PlayBtnClick()
		{
			((VGameAudioManager)(this)).PlaySound((0x1F982504 ^ 530055727), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
		}

		internal void PlayBGM(AudioPlayInfo audio)
		{
			((ETTask)(((VGameAudioManager)(this)).Play((SoundType)(1), (AudioPlayInfo)(audio), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null)))).Coroutine();
		}

		public void PlayBGMList(List<AudioPlayInfo> audioList, HashSet<ulong> sndInsIds = null)
		{
			if (audioList == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<AudioPlayInfo>.Enumerator enumerator = audioList.GetEnumerator();
				try
				{
					AudioPlayInfo current = default;
					CTriggerStateGroup cTriggerStateGroup = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!string.IsNullOrEmpty(((AudioPlayInfo)(current)).StateGroupEvent))
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								if (((AudioPlayInfo)(current)).StateGroupCheck && sndInsIds != null)
								{
									num = 2;
									continue;
								}
								break;
							case 1:
							{
								ulong num2 = (ulong)((CTriggerStateGroup)(cTriggerStateGroup)).GameObjectID;
								((HashSet<ulong>)(sndInsIds)).Add((num2));
								break;
							}
							case 0:
								cTriggerStateGroup = ((TbTriggerStateGroup)(((Tables)(CfgManager.tables)).TbTriggerStateGroup)).GetOrDefault((string)(((AudioPlayInfo)(current)).StateGroupEvent));
								if (cTriggerStateGroup != null)
								{
									num = 6;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								((ETTask)(((VGameAudioManager)(this)).Play((SoundType)(1), (AudioPlayInfo)(current), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null)))).Coroutine();
								if (current != null)
								{
									num = 3;
									continue;
								}
								break;
							case 6:
								if (((CTriggerStateGroup)(cTriggerStateGroup)).GameObjectID != 0)
								{
									num = 1;
									continue;
								}
								break;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								return;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void CheckAndTriggerStateGroup(string stateGroupEvent)
		{
			int num = 1;
			ulong num2 = default;
			CTriggerStateGroup cTriggerStateGroup = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					AudioUtils.AudioLogError((string)(ZString.Format((string)("CheckAndTriggerStateGroup 未找到配置: {0}"), (string)(stateGroupEvent))), (((byte)(0))) != 0);
					return;
				case 2:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("CheckAndTriggerStateGroup 未找到实例，保底触发: {0} (GameObjectID={1})"), (string)(stateGroupEvent), (num2))), (((byte)(1))) != 0);
					((VGameAudioManager)(this)).Play((SoundType)(0), (string)(stateGroupEvent), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
					return;
				case 4:
					num2 = (ulong)((CTriggerStateGroup)(cTriggerStateGroup)).GameObjectID;
					if (!m_currentByInstanceId.ContainsKey(num2))
					{
						num = 2;
						break;
					}
					return;
				case 3:
					cTriggerStateGroup = ((TbTriggerStateGroup)(((Tables)(CfgManager.tables)).TbTriggerStateGroup)).GetOrDefault((string)(stateGroupEvent));
					num = ((cTriggerStateGroup == null) ? 0 : 4);
					break;
				default:
					if (string.IsNullOrEmpty(stateGroupEvent))
					{
						return;
					}
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Play>d__113))]
		private unsafe ETTask Play(SoundType type, AudioPlayInfo audio, ulong instanceId = 0uL, bool noCondition = false, GameObject followEntity = null)
		{
			<Play>d__113 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.type = type;
			obj.audio = audio;
			obj.instanceId = instanceId;
			obj.noCondition = noCondition;
			obj.followEntity = followEntity;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VGameAudioManager.<Play>d__113*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ulong Play(SoundType type, int soundId, ulong instanceId = 0uL, bool noCondition = false, GameObject followEntity = null)
		{
			int num = 0;
			CMusic cMusic = default;
			string text = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					AudioUtils.AudioLogError((string)(ZString.Concat((string)("SoundType: "), (string)(type.ToString()), (string)(" cannot use this func. please use PlaySound replace"))), (((byte)(0))) != 0);
					return (ulong)ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (ulong)(0);
				case 4:
					cMusic = ((TbMusic)(((Tables)(CfgManager.tables)).TbMusic)).GetOrDefault((soundId));
					num = ((cMusic == null) ? 2 : 5);
					break;
				case 5:
					text = ((CMusic)(cMusic)).Event;
					((CMusic)(cMusic)).Bank;
					num2 = ((CMusic)(cMusic)).StopFadeTime;
					num3 = ((CMusic)(cMusic)).StopFadeCurve;
					if (((CMusic)(cMusic)).FollowType != (EMusicFollowType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						followEntity = null;
					}
					num = 1;
					break;
				default:
				{
					text = null;
					num2 = -1;
					num3 = -1;
					bool flag = (byte)(0) != 0;
					num = ((type == (SoundType)(1)) ? 4 : 3);
					break;
				}
				case 1:
					return ((VGameAudioManager)(this)).Play((SoundType)((int)type), (string)(text), (instanceId), ((noCondition ? ((byte)1) : ((byte)0))) != 0, (null), (num2 = num2), (num3 = num3), (GameObject)(followEntity = followEntity), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				}
			}
		}

		public void PlaySound(int soundId, HashSet<ulong> sndInsIds = null, ulong instanceId = 0uL, bool noCondition = false, GameObject followEntity = null, int seekToMs = -1)
		{
			int num = 1;
			CSound cSound = default;
			ulong num2 = default;
			Sound current = default;
			while (true)
			{
				switch (num)
				{
				default:
					Log.Info((string)(ZString.Format((string)("[Audio] PlaySound soundId={0}"), (soundId))));
					cSound = ((TbSound)(((Tables)(CfgManager.tables)).TbSound)).GetOrDefault((soundId));
					if (cSound == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<Sound>.Enumerator enumerator = ((CSound)(cSound)).Sounds.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									((HashSet<ulong>)(sndInsIds)).Add((num2));
									goto IL_00bb;
								default:
									current = enumerator.Current;
									if (((Sound)(current)).FollowType != (cfg.sound.ESoundFollowType)(1))
									{
										followEntity = null;
									}
									num = 4;
									continue;
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								case 3:
									((VGameAudioManager)(this)).SeekToMs((num2), (seekToMs), (((byte)(1))) != 0);
									break;
								case 4:
								{
									int num3 = 0;
									string text = ((Sound)(current)).Event;
									bool flag = noCondition;
									string text2 = ((Sound)(current)).Bank;
									num2 = ((VGameAudioManager)(this)).Play((SoundType)(num3), (string)(text), (instanceId), ((flag ? ((byte)1) : ((byte)0))) != 0, (null), (((Sound)(current)).StopFadeTime), (((Sound)(current)).StopFadeCurve), (GameObject)(followEntity), (string)(text2), (((byte)(1))) != 0);
									if (sndInsIds != null && num2 != 0L)
									{
										num = 2;
										continue;
									}
									goto IL_00bb;
								}
								case 5:
									{
										if (seekToMs >= 0 && num2 != 0L)
										{
											num = 3;
											continue;
										}
										break;
									}
									IL_00bb:
									num = 5;
									continue;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public void PlayVTypeSound(int soundId, int vTypeId, HashSet<ulong> sndInsIds = null, ulong instanceId = 0uL, bool noCondition = false, GameObject followEntity = null)
		{
			int num = 1;
			CVTypeSound cVTypeSound = default;
			ulong num3 = default;
			Sound current = default;
			while (true)
			{
				switch (num)
				{
				default:
					cVTypeSound = ((TbVTypeSound)(((Tables)(CfgManager.tables)).TbVTypeSound)).Get((soundId), (vTypeId));
					if (cVTypeSound == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<Sound>.Enumerator enumerator = ((CVTypeSound)(cVTypeSound)).Sounds.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 1:
									((HashSet<ulong>)(sndInsIds)).Add((num3));
									break;
								case 2:
								{
									int num2 = ExprUtility.Multiply((-1691519837), (0));
									string text = ((Sound)(current)).Event;
									bool flag = noCondition;
									string text2 = ((Sound)(current)).Bank;
									num3 = ((VGameAudioManager)(this)).Play((SoundType)(num2), (string)(text), (instanceId), ((flag ? ((byte)1) : ((byte)0))) != 0, (null), (((Sound)(current)).StopFadeTime), (((Sound)(current)).StopFadeCurve), (GameObject)(followEntity), (string)(text2), (((byte)(1))) != 0);
									if (sndInsIds != null && num3 != 0L)
									{
										num = 1;
										continue;
									}
									break;
								}
								case 3:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								default:
									current = enumerator.Current;
									if (((Sound)(current)).FollowType != (cfg.sound.ESoundFollowType)(1))
									{
										followEntity = null;
									}
									num = 2;
									continue;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public void PlayVTypeHitSound(int soundId, int vTypeId, EVTypeWeaponType weaponType, HashSet<ulong> sndInsIds = null, ulong instanceId = 0uL, bool noCondition = false, GameObject followEntity = null)
		{
			int num = 4;
			CVTypeHitSound cVTypeHitSound3 = default;
			CVTypeHitSound cVTypeHitSound = default;
			Sound current = default;
			ulong num3 = default;
			while (true)
			{
				CVTypeHitSound cVTypeHitSound2;
				switch (num)
				{
				case 1:
					Log.Error((string)(ZString.Format((string)("TbVTypeHitSound缺少配置 soundId={0} weaponType={1}"), (soundId), (EVTypeWeaponType)((int)weaponType))));
					return;
				default:
					cVTypeHitSound2 = ((TbVTypeHitSound)(((Tables)(CfgManager.tables)).TbVTypeHitSound)).Get((soundId), (vTypeId), (EVTypeWeaponType)((int)weaponType));
					if (cVTypeHitSound2 == null)
					{
						cVTypeHitSound3 = cVTypeHitSound2;
						num = 3;
						break;
					}
					goto IL_00d0;
				case 2:
					cVTypeHitSound = cVTypeHitSound3;
					num = ((cVTypeHitSound == null) ? 1 : 0);
					break;
				case 3:
					cVTypeHitSound2 = ((TbVTypeHitSound)(((Tables)(CfgManager.tables)).TbVTypeHitSound)).Get((soundId), (0), (EVTypeWeaponType)((int)weaponType));
					goto IL_00d0;
				case 0:
					{
						List<Sound>.Enumerator enumerator = ((CVTypeHitSound)(cVTypeHitSound)).Sounds.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (((Sound)(current)).FollowType != (cfg.sound.ESoundFollowType)(1))
										{
											followEntity = null;
										}
										num = 3;
										continue;
									case 1:
										((HashSet<ulong>)(sndInsIds)).Add((num3));
										break;
									case 3:
									{
										int num2 = 0;
										string text = ((Sound)(current)).Event;
										bool flag = noCondition;
										string text2 = ((Sound)(current)).Bank;
										num3 = ((VGameAudioManager)(this)).Play((SoundType)(num2), (string)(text), (instanceId), ((flag ? ((byte)1) : ((byte)0))) != 0, (null), (((Sound)(current)).StopFadeTime), (((Sound)(current)).StopFadeCurve), (GameObject)(followEntity), (string)(text2), (((byte)(1))) != 0);
										if (sndInsIds != null && num3 != 0L)
										{
											num = 1;
											continue;
										}
										break;
									}
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00d0:
					cVTypeHitSound3 = cVTypeHitSound2;
					num = 2;
					break;
				}
			}
		}

		public ulong PlayVoice(string soundId, ulong instanceId = 0uL, bool noCondition = false, GameObject followEntity = null)
		{
			int num = 7;
			string text = default;
			int num5 = default;
			CVoice cVoice = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				default:
					text = null;
					num2 = -1;
					num3 = -1;
					num = ((!string.IsNullOrWhiteSpace(soundId)) ? 5 : 3);
					break;
				case 1:
					if (num5 == 0)
					{
						followEntity = null;
					}
					num = 6;
					break;
				case 0:
					AudioUtils.AudioLogError((string)(ZString.Format((string)("Failed to load Voice, sound info is null: {0}"), (string)(soundId))), (((byte)(0))) != 0);
					return (ulong)(0);
				case 3:
					return (ulong)(0);
				case 2:
					num4 = num5;
					instanceId = (ulong)140000;
					goto IL_0172;
				case 5:
					cVoice = ((TbVoiceCh)(((Tables)(CfgManager.tables)).TbVoiceCh)).GetOrDefault((string)(soundId));
					num = ((cVoice == null) ? 0 : 4);
					break;
				case 4:
					text = ((CVoice)(cVoice)).Event;
					((CVoice)(cVoice)).Bank;
					num2 = ((CVoice)(cVoice)).StopFadeTime;
					num3 = ((CVoice)(cVoice)).StopFadeCurve;
					num4 = ((((CVoice)(cVoice)).FollowType == (EVoiceFollowType)(1)) ? 1 : 0);
					if (instanceId == 0L)
					{
						num5 = num4;
						num = 2;
						break;
					}
					goto IL_0172;
				case 6:
					{
						return ((VGameAudioManager)(this)).Play((SoundType)(2), (string)(text), (instanceId), ((noCondition ? ((byte)1) : ((byte)0))) != 0, (null), (num2 = num2), (num3 = num3), (GameObject)(followEntity = followEntity), (string)(null), (((byte)(1))) != 0);
					}
					IL_0172:
					num5 = num4;
					num = 1;
					break;
				}
			}
		}

		public string getSoundEventBank(string eventName)
		{
			int num = 1;
			CEventInfo cEventInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					cEventInfo = ((TbSoundEvent)(((Tables)(CfgManager.tables)).TbSoundEvent)).GetOrDefault((string)(eventName));
					if (cEventInfo != null)
					{
						break;
					}
					return null;
				case 0:
					return ((CEventInfo)(cEventInfo)).Bank;
				}
				num = 0;
			}
		}

		public ulong Play(SoundType type, string eventName, ulong instanceId = 0uL, bool noCondition = false, Vector3[] posInfo = null, int fadeOutTime = -1, int fadeOutCurveId = -1, GameObject followEntity = null, string bank = null, bool sendOssLog = true)
		{
			int num = ((!Index.Define.isEnableAudio) ? 18 : 6);
			VGameSndInstance vGameSndInstance = default;
			CEventInfo cEventInfo = default;
			CTriggerStateGroup cTriggerStateGroup = default;
			bool flag = default;
			List<VGameSndInstance> value = default;
			VGameSndInstance vGameSndInstance2 = default;
			ulong num2 = default;
			while (true)
			{
				switch (num)
				{
				case 31:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("[Play] evtname is {0}, bank is null"), (string)(eventName))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (ulong)(0);
				case 13:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("nohave_sound  eventName={0}"), (string)(eventName))), (((byte)(0))) != 0);
					return (ulong)ExprUtility.Multiply((-1691519837), (0));
				case 14:
					((VGameSndInstance)(vGameSndInstance)).setParam((posInfo[ExprUtility.Multiply((-1691519837), (0))]), (posInfo[ExprUtility.Xor((-2097817526), (-2097817525))].x), (posInfo[1].y), (posInfo[1].z), (posInfo[2].x), (posInfo[2].y), (posInfo[2].z));
					goto IL_038e;
				case 24:
					if (MaxInstance > 0)
					{
						num = 30;
						break;
					}
					goto IL_0911;
				case 1:
					if (string.IsNullOrEmpty(((CEventInfo)(cEventInfo)).Replace))
					{
						num = 19;
						break;
					}
					goto IL_08c6;
				case 6:
					if (type == (SoundType)(1) && instanceId == 0L)
					{
						num = 9;
						break;
					}
					goto IL_0276;
				case 20:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Enter Play eventName={0}"), (string)(eventName))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (!noCondition)
					{
						num = 16;
						break;
					}
					goto IL_08f9;
				case 25:
					((VGameAudioManager)(this)).LoadBank((string)(bank), (((byte)(0))) != 0, (((byte)(0))) != 0);
					goto IL_0323;
				case 16:
					num = (((VGameAudioManager)(this)).Enable ? 24 : 38);
					break;
				case 37:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("[Play] evtname is {0}"), (string)(eventName))), (((byte)(0))) != 0);
					return (ulong)ExprUtility.Multiply((-1691519837), (0));
				case 0:
					if (((CTriggerStateGroup)(cTriggerStateGroup)).GameObjectID != 0)
					{
						num = 28;
						break;
					}
					goto IL_0560;
				case 17:
					((VGameSndInstance)(vGameSndInstance)).SetBindObject((GameObject)(followEntity));
					goto IL_040c;
				case 11:
					bank = ((VGameAudioManager)(this)).getSoundEventBank((string)(eventName));
					goto IL_07e7;
				case 7:
					((VGameSndInstance)(vGameSndInstance)).MarkAsStateGroupInstance();
					goto IL_0282;
				case 39:
					flag = (byte)(0) != 0;
					cTriggerStateGroup = ((TbTriggerStateGroup)(((Tables)(CfgManager.tables)).TbTriggerStateGroup)).GetOrDefault((string)(eventName));
					if (cTriggerStateGroup != null)
					{
						num = 0;
						break;
					}
					goto IL_0560;
				case 33:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("VGameAudioManager --> [Play] {0}   Instanceid= {1}"), (string)(eventName), (((VGameSndInstance)(vGameSndInstance)).instanceID))), (((byte)(0))) != 0);
					num = ((!((VGameSndInstance)(vGameSndInstance)).Play((SoundType)((int)type), (string)(eventName))) ? 23 : 8);
					break;
				case 10:
					value = new List<VGameSndInstance>();
					m_currentByInstanceId[((VGameSndInstance)(vGameSndInstance)).instanceID] = value;
					goto IL_079f;
				case 29:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Play 命中 TbTriggerStateGroup 的 event 已存在实例，复用: eventName={0}, instanceId={1}"), (string)(eventName), (((VGameSndInstance)(vGameSndInstance2)).instanceID))), (((byte)(0))) != 0);
					return ((VGameSndInstance)(vGameSndInstance2)).instanceID;
				case 22:
					_waitForClearBgm = (byte)(0) != 0;
					goto IL_07ab;
				case 5:
					if (!string.IsNullOrEmpty(bank))
					{
						num = 25;
						break;
					}
					goto IL_0323;
				case 28:
					num2 = (ulong)((CTriggerStateGroup)(cTriggerStateGroup)).GameObjectID;
					if (instanceId != num2)
					{
						num = 35;
						break;
					}
					goto IL_084f;
				case 42:
					if (_waitForClearBgm)
					{
						num = 34;
						break;
					}
					goto IL_07ab;
				case 4:
					num = (string.IsNullOrEmpty(bank) ? 31 : 2);
					break;
				case 32:
					if (string.IsNullOrEmpty(eventName))
					{
						num = 37;
						break;
					}
					if (bank == null)
					{
						num = 11;
						break;
					}
					goto IL_07e7;
				case 3:
					if (posInfo.Length > 2)
					{
						num = 14;
						break;
					}
					goto IL_038e;
				case 2:
					cEventInfo = ((TbSoundEvent)(((Tables)(CfgManager.tables)).TbSoundEvent)).GetOrDefault((string)(eventName));
					if (cEventInfo != null)
					{
						num = 1;
						break;
					}
					goto IL_08c6;
				case 40:
					vGameSndInstance = VGameSndInstance.cInstance((instanceId), (Action<VGameSndInstance>)(new Action<VGameSndInstance>(OnSoundInsPlay)), (Action<VGameSndInstance>)(new Action<VGameSndInstance>(OnSoundInsBreak)), (Action<VGameSndInstance>)(new Action<VGameSndInstance>(OnSoundInsDispose)));
					vGameSndInstance.SendOssLog = sendOssLog;
					if (flag)
					{
						num = 7;
						break;
					}
					goto IL_0282;
				case 15:
					if (replacedSound.ContainsKey(eventName))
					{
						num = 27;
						break;
					}
					goto IL_049b;
				case 9:
					instanceId = (ulong)ExprUtility.Multiply((1831489523), (-734349424));
					goto IL_0276;
				case 41:
					if (((HashSet<string>)(nohave_sound)).Contains((string)(eventName)))
					{
						num = 13;
						break;
					}
					goto IL_08f9;
				case 27:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("[Play] replace {0} -> {1}"), (string)(eventName), (string)(replacedSound[eventName]))), (((byte)(0))) != 0);
					eventName = replacedSound[eventName];
					goto IL_049b;
				case 35:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("Play 命中 TbTriggerStateGroup，指定 instanceId={0} (eventName={1})"), (num2), (string)(eventName))), (((byte)(0))) != 0);
					instanceId = num2;
					goto IL_084f;
				case 36:
					value.Add(vGameSndInstance);
					return ((VGameSndInstance)(vGameSndInstance)).instanceID;
				case 30:
					if (((VGameAudioManager)(this)).InstanceCount >= MaxInstance)
					{
						num = 12;
						break;
					}
					goto IL_0911;
				case 8:
					((VGameSndInstance)(vGameSndInstance)).setFadeOut((fadeOutTime), (fadeOutCurveId));
					if ((UnityEngine.Object)(followEntity) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_040c;
				case 26:
					flag = (byte)(1) != 0;
					vGameSndInstance2 = ((VGameAudioManager)(this)).FindStateGroupInstance((string)(eventName), (instanceId));
					if (vGameSndInstance2 != null)
					{
						num = 29;
						break;
					}
					goto IL_0560;
				case 21:
					m_current.Add(vGameSndInstance);
					if (!m_currentByInstanceId.TryGetValue(((VGameSndInstance)(vGameSndInstance)).instanceID, out value))
					{
						num = 10;
						break;
					}
					goto IL_079f;
				case 34:
					if (type == (SoundType)(1))
					{
						num = 22;
						break;
					}
					goto IL_07ab;
				case 12:
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("已经达到最大上限 eventName={0}"), (string)(eventName))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return (ulong)(0);
				case 38:
					AudioUtils.AudioLogInfo((string)("Audio Enable=false"), (((byte)(0))) != 0);
					return (ulong)ExprUtility.Multiply((-1691519837), (0));
				case 19:
					eventName = ((CEventInfo)(cEventInfo)).Event;
					goto IL_08c6;
				default:
					return (ulong)(0);
				case 23:
					{
						((VGameSndInstance)(vGameSndInstance)).Dispose();
						((VGameAudioManager)(this)).AddErrorEvent((string)(eventName));
						return (ulong)(0);
					}
					IL_07e7:
					num = 4;
					break;
					IL_040c:
					if (posInfo != null)
					{
						num = 3;
						break;
					}
					goto IL_038e;
					IL_08c6:
					num = 15;
					break;
					IL_0560:
					num = 20;
					break;
					IL_049b:
					num = 42;
					break;
					IL_0323:
					num = 40;
					break;
					IL_0911:
					num = 41;
					break;
					IL_08f9:
					num = 32;
					break;
					IL_084f:
					num = 26;
					break;
					IL_07ab:
					num = 5;
					break;
					IL_079f:
					num = 36;
					break;
					IL_038e:
					num = 21;
					break;
					IL_0276:
					num = 39;
					break;
					IL_0282:
					num = 33;
					break;
				}
			}
		}

		public ulong Play(SoundType type, string eventName, Vector3 pos, Vector3 front, Vector3 top)
		{
			long num = 0;
			int num2 = 0;
			Vector3[] array = new Vector3[3];
			array[0] = pos;
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = front;
			array[2] = top;
			return ((VGameAudioManager)(this)).Play((SoundType)((int)type), (string)(eventName), ((ulong)num), (((byte)num2)) != 0, (array), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
		}

		public void StopCur(ulong id, string evt)
		{
			int num = 1;
			List<VGameSndInstance> value = default;
			int num2 = default;
			VGameSndInstance vGameSndInstance = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((VGameSndInstance)(value[num2])).cachedEvtName == evt)
					{
						num = 6;
						continue;
					}
					goto IL_00a0;
				case 8:
					if (num2 >= value.Count)
					{
						goto IL_012c;
					}
					num = 4;
					continue;
				case 0:
					num2 += 1;
					goto IL_00f3;
				case 4:
					if (value[num2] != null)
					{
						num = 2;
						continue;
					}
					goto IL_00a0;
				case 5:
					num2 = 0;
					goto IL_00f3;
				case 3:
					((VGameAudioManager)(this)).StopSEF((VGameSndInstance)(vGameSndInstance), (((byte)(1))) != 0);
					return;
				case 2:
					if (((VGameSndInstance)(value[num2])).instanceID == id)
					{
						num = 7;
						continue;
					}
					goto IL_00a0;
				case 6:
					{
						vGameSndInstance = value[num2];
						goto IL_012c;
					}
					IL_012c:
					num = 3;
					continue;
					IL_00a0:
					num = 0;
					continue;
					IL_00f3:
					num = 8;
					continue;
				}
				vGameSndInstance = null;
				if (m_currentByInstanceId.TryGetValue(id, out value))
				{
					num = 5;
					continue;
				}
				return;
			}
		}

		private void StopSEF(VGameSndInstance snd, bool operateStateGroup = true)
		{
			int num;
			if (snd != null)
			{
				if (!operateStateGroup)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_00bb;
			}
			return;
			IL_00bb:
			if (AudioUtils.AudioLog)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00b0;
			IL_00b0:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					goto end_IL_0008;
				case 3:
					goto IL_0095;
				case 0:
					((VGameSndInstance)(snd)).Stop();
					return;
				}
				if (((VGameSndInstance)(snd)).IsStateGroupInstance)
				{
					num = 3;
					continue;
				}
				goto IL_00bb;
				IL_0095:
				if (!((VGameSndInstance)(snd)).IsPaused)
				{
					return;
				}
				goto IL_00bb;
				continue;
				end_IL_0008:
				break;
			}
			AudioUtils.AudioLogInfo((string)(ZString.Format((string)("StopSEF called for instance, type={0}, evt={1}\n{2}"), (SoundType)((int)((VGameSndInstance)(snd)).type), (string)(((VGameSndInstance)(snd)).cachedEvtName), (string)(StackTraceUtility.ExtractStackTrace()))), (((byte)(0))) != 0);
			goto IL_00b0;
		}

		public unsafe void StopSEF(ulong sndInstanceID, bool operateStateGroup = true)
		{
			switch (0)
			{
			default:
			{
				List<VGameSndInstance> list = default;
				VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						((VGameAudioManager)(this)).GetInstanceByInstanceID((sndInstanceID), (List<VGameSndInstance>)(list));
						List<VGameSndInstance>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							VGameSndInstance current = default;
							while (true)
							{
								int num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (((VGameSndInstance)(current)).instanceID == sndInstanceID)
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 2;
										continue;
									case 3:
										((VGameAudioManager)(this)).StopSEF((VGameSndInstance)(current), ((operateStateGroup ? ((byte)1) : ((byte)0))) != 0);
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void StopSEF(IEnumerable<ulong> sndInstanceIDs, bool operateStateGroup = true)
		{
			if (sndInstanceIDs == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<ulong> enumerator = sndInstanceIDs.GetEnumerator();
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							return;
						}
						break;
					}
					ulong current = enumerator.Current;
					((VGameAudioManager)(this)).StopSEF((current), ((operateStateGroup ? ((byte)1) : ((byte)0))) != 0);
				}
			}
			}
		}

		public void CollectPlayingBanks(ICollection<string> into)
		{
			string text = default;
			VGameSndInstance vGameSndInstance = default;
			int num2 = default;
						goto __obf_state_847_default;
			__obf_state_847_5:
				text = ((VGameAudioManager)(this)).getSoundEventBank((string)(((VGameSndInstance)(vGameSndInstance)).cachedEvtName));
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_847_1;
				}
				goto IL_0057;
			__obf_state_847_0:
				num2 += 1;
				goto IL_0026;
			__obf_state_847_default:
				num2 = 0;
				goto IL_0026;
			__obf_state_847_1:
				into.Add(text);
				goto IL_0057;
			__obf_state_847_4:
				if (num2 < m_current.Count)
				{
					goto __obf_state_847_3;
				}
				return;
			__obf_state_847_3:
				{
					vGameSndInstance = m_current[num2];
					if (vGameSndInstance != null)
					{
						goto __obf_state_847_5;
					}
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_847_0;
			IL_0026:
				goto __obf_state_847_4;


		}

		public void Remove(VGameSndInstance snd)
		{
			int num = 5;
			int num5 = default;
			List<VGameSndInstance> value = default;
			int num3 = default;
			while (true)
			{
				int num4;
				int num2;
				switch (num)
				{
				case 7:
					num4 = num5;
					m_currentByInstanceId.Remove(((VGameSndInstance)(snd)).instanceID);
					goto IL_0136;
				default:
					num4 = (m_current.Remove(snd) ? 1 : 0);
					if (m_currentByInstanceId.TryGetValue(((VGameSndInstance)(snd)).instanceID, out value))
					{
						num5 = num4;
						num = 4;
						break;
					}
					goto IL_0136;
				case 4:
					num4 = num5;
					value.Remove(snd);
					if (value.Count == 0)
					{
						num5 = num4;
						num = 7;
						break;
					}
					goto IL_0136;
				case 3:
					if (this.m_SoundRemoved != null)
					{
						num = 0;
						break;
					}
					return;
				case 1:
					num2 = num5;
					((VGameAudioManager)(this)).RemoveCached((((VGameSndInstance)(snd)).cachedid), (VGameSndInstance)(snd));
					if (AudioNew != null)
					{
						num3 = num2;
						num = 2;
						break;
					}
					goto IL_014e;
				case 6:
					if (num3 != 0)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					this.m_SoundRemoved(((VGameAudioManager)(this)).getSoundEventBank((string)(((VGameSndInstance)(snd)).cachedEvtName)));
					return;
				case 2:
					{
						num2 = num3;
						((VGameAudioManagerNew)(AudioNew)).Dispose((VGameSndInstance)(snd));
						goto IL_014e;
					}
					IL_014e:
					num3 = num2;
					num = 6;
					break;
					IL_0136:
					num5 = num4;
					num = 1;
					break;
				}
			}
		}

		public void GetInstanceByInstanceID(ulong instanceID, List<VGameSndInstance> instanceList)
		{
			int num = 0;
			List<VGameSndInstance> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!m_currentByInstanceId.TryGetValue(instanceID, out value))
					{
						return;
					}
					break;
				case 1:
				{
					List<VGameSndInstance>.Enumerator enumerator = value.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							VGameSndInstance current = enumerator.Current;
							instanceList.Add(current);
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		public GameSettingProperty GetCurVolume(SoundType type, bool ismute = false)
		{
			int num = 4;
			GameSettingProperty value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					prop_mute.TryGetValue(type, out value);
					goto IL_0092;
				case 3:
					if ((GameSettingProperty)(value) == (GameSettingProperty)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					prop_volume.TryGetValue(type, out value);
					goto IL_0092;
				default:
					value = null;
					num = ((!ismute) ? 1 : 2);
					continue;
				case 0:
					{
						AudioUtils.AudioLogError((string)(ZString.Concat((string)("Error NULL SoundType"), (SoundType)((int)type))), (((byte)(0))) != 0);
						break;
					}
					IL_0092:
					num = 3;
					continue;
				}
				break;
			}
			return value;
		}

		public void SetCurVolume(SoundType type, float value, bool ismute = false)
		{
			int num = 3;
			GameSettingProperty gameSettingProperty4 = default;
			GameSettingProperty gameSettingProperty2 = default;
			GameSettingProperty gameSettingProperty3 = default;
			float num3 = default;
			while (true)
			{
				GameSettingProperty gameSettingProperty;
				float num2;
				switch (num)
				{
				case 2:
				{
					GameSettingProperty gameSettingProperty5 = gameSettingProperty4;
					if (!float.IsNaN(value))
					{
						gameSettingProperty2 = gameSettingProperty5;
						num = 0;
					}
					else
					{
						gameSettingProperty2 = gameSettingProperty5;
						num = 1;
					}
					break;
				}
				case 0:
					gameSettingProperty = gameSettingProperty2;
					num2 = value;
					goto IL_00ad;
				default:
					gameSettingProperty4 = ((VGameAudioManager)(this)).GetCurVolume((SoundType)((int)type), ((ismute ? ((byte)1) : ((byte)0))) != 0);
					if (!(GameSettingProperty)(gameSettingProperty4) != (GameSettingProperty)(null))
					{
						return;
					}
					num = ((!ismute) ? 2 : 5);
					break;
				case 5:
					((GameSettingProperty)(gameSettingProperty4)).IntegerValue = ((int)value);
					return;
				case 4:
					((GameSettingProperty)(gameSettingProperty3)).FloatValue = (num3);
					return;
				case 1:
					{
						gameSettingProperty = gameSettingProperty2;
						num2 = 1913848805;
						goto IL_00ad;
					}
					IL_00ad:
					num3 = num2;
					gameSettingProperty3 = gameSettingProperty;
					num = 4;
					break;
				}
			}
		}

		public void ResetSettingVolume(SoundType type, bool ismute = false)
		{
			int num = 0;
			GameSettingProperty value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if ((GameSettingProperty)(value) != (GameSettingProperty)(null))
					{
						num = 1;
						continue;
					}
					return;
				default:
					value = null;
					num = (ismute ? 2 : 3);
					continue;
				case 1:
					((VGameAudioManager)(this)).SetCurVolume((SoundType)((int)type), (((GameSettingProperty)(value)).FloatValue), ((ismute ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 3:
					prop_volume_default.TryGetValue(type, out value);
					break;
				case 2:
					prop_mute_default.TryGetValue(type, out value);
					break;
				}
				num = 4;
			}
		}

		public float GetSettingVolume(SoundType type, bool ismute = false)
		{
			int num = 0;
			GameSettingProperty value = default;
			while (true)
			{
				switch (num)
				{
				default:
					value = null;
					num = ((!ismute) ? 1 : 3);
					break;
				case 3:
					prop_mute_default.TryGetValue(type, out value);
					goto IL_004e;
				case 1:
					prop_volume_default.TryGetValue(type, out value);
					goto IL_004e;
				case 2:
					{
						return ((GameSettingProperty)(value)).FloatValue;
					}
					IL_004e:
					num = 2;
					break;
				}
			}
		}

		private void UpdateAllVolume()
		{
			switch (0)
			{
			default:
			{
				Dictionary<SoundType, GameSettingProperty>.Enumerator enumerator = prop_volume.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((VGameAudioManager)(this)).SetVolume((SoundType)((int)enumerator.Current.Key), (((VGameAudioManager)(this)).GetActualVolume((SoundType)((int)enumerator.Current.Key))));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void UpdateDefaultVolume(SoundType type)
		{
			((VGameAudioManager)(this)).ResetSettingVolume((SoundType)((int)type), (((byte)(0))) != 0);
			((VGameAudioManager)(this)).ResetSettingVolume((SoundType)((int)type), (((byte)(1))) != 0);
			((VGameAudioManager)(this)).UpdateVolume((SoundType)((int)type));
		}

		private void UpdateVolume(SoundType type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((VGameAudioManager)(this)).UpdateAllVolume();
					return;
				default:
					num = ((type == (SoundType)3) ? 2 : 1);
					break;
				case 1:
					((VGameAudioManager)(this)).SetVolume((SoundType)((int)type), (((VGameAudioManager)(this)).GetActualVolume((SoundType)((int)type))));
					return;
				}
			}
		}

		private void SetVolume(SoundType type, float value)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					text = "music_bus_volume";
					goto IL_002e;
				case 2:
					VGameSoundEngine.SetRtpcValue((string)(text), (value));
					return;
				case 3:
					text = "sfx_bus_volume";
					goto IL_002e;
				default:
					{
						text = null;
						switch (type)
						{
						case SoundType.SFX:
							num = 3;
							goto end_IL_0007;
						case SoundType.Voice:
							text = "vo_bus_volume";
							break;
						case SoundType.BGM:
							num = 0;
							goto end_IL_0007;
						}
						goto IL_002e;
					}
					IL_002e:
					if (text != null)
					{
						num = 2;
						break;
					}
					return;
					end_IL_0007:
					break;
				}
			}
		}

		private float GetActualVolume(SoundType type)
		{
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = (GameSettingProperty)(((VGameAudioManager)(this)).GetCurVolume((SoundType)((int)type), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					num2 *= (GameSettingProperty)(((VGameAudioManager)(this)).GetCurVolume((SoundType)(3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					num2 *= (float)(GameSettingProperty)(((VGameAudioManager)(this)).GetCurVolume((SoundType)((int)type), (((byte)(1))) != 0));
					num2 *= (float)(GameSettingProperty)(((VGameAudioManager)(this)).GetCurVolume((SoundType)(3), (((byte)(1))) != 0));
					if (((VGameAudioManager)(this)).AdaptiveVolume)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 *= 1671585825;
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		public void StopAll()
		{
			int num;
			if (AudioUtils.AudioLog)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<VGameSndInstance>.Enumerator enumerator = m_current.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0085:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0075;
							}
							((VGameSndInstance)(enumerator.Current)).TriggerOnBreak();
							goto IL_0085;
							continue;
							end_IL_0075:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				num = 2;
								goto __obf_state_848_0;
				__obf_state_848_default:
					m_current.Clear();
					m_currentByInstanceId.Clear();
					if (this.m_SoundRemoved != null)
					{
						goto __obf_state_848_0;
					}
					goto IL_0121;
				__obf_state_848_0:
					this.m_SoundRemoved(null);
					goto IL_0121;
				__obf_state_848_1:
					{
						VGameSoundEngine.StopAll();
						return;
					}
				IL_0121:
					goto __obf_state_848_1;


			}
			}
			AudioUtils.AudioLogInfo((string)(ZString.Format((string)("StopAll called\n{0}"), (string)(StackTraceUtility.ExtractStackTrace()))), (((byte)(0))) != 0);
			goto IL_0021;
		}

		public void LoadingBeginFadeOutBGM()
		{
			int num;
			if (AudioUtils.AudioLog)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0032;
			IL_0032:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					((VGameAudioManager)(this)).ResumeAll();
					((VGameAudioManager)(this)).ResetSettingVolume((SoundType)(1), (((byte)(0))) != 0);
					((VGameAudioManager)(this)).ResetSettingVolume((SoundType)(2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((VGameAudioManager)(this)).ResetSettingVolume((SoundType)(3), (((byte)(0))) != 0);
					((VGameAudioManager)(this)).ResetSettingVolume((SoundType)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					AudioBindNode.Clear();
					if (AudioNew != null)
					{
						num = 2;
						continue;
					}
					goto IL_003a;
				case 3:
					if (_waitForClearBgm)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					((VGameAudioManagerNew)(AudioNew)).Release();
					goto IL_003a;
				case 1:
					{
						_waitForClearBgm = (byte)(0) != 0;
						((VGameAudioManager)(this)).Play((SoundType)(1), (LOADING_BGM_ID), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null));
						_waitForClearBgm = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_003a:
					num = 3;
					continue;
				}
				break;
			}
			AudioUtils.AudioLogInfo((string)(ZString.Format((string)("LoadingBeginFadeOutBGM called\n{0}"), (string)(StackTraceUtility.ExtractStackTrace()))), (((byte)(0))) != 0);
			goto IL_0032;
		}

		public void AddBindParent(int bindid, VGameSndInstance VGameSndInstance)
		{
			AudioBindNode audioBindNode = AudioBindNode.GetAudioBindNode();
			audioBindNode.bindid = bindid;
			audioBindNode.snd = VGameSndInstance;
			_bindNodeList.Add(audioBindNode);
		}

		public void RemoveBindParent(int bindid, VGameSndInstance VGameSndInstance)
		{
			int num2 = default;
			AudioBindNode audioBindNode = default;
						goto __obf_state_849_default;
			__obf_state_849_1:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0069;
			__obf_state_849_default:
				num2 = _bindNodeList.Count - (1);
				goto IL_0069;
			__obf_state_849_2:
				if (num2 < 0)
				{
					return;
				}
				goto __obf_state_849_0;
			__obf_state_849_3:
				if (audioBindNode.snd == VGameSndInstance)
				{
					goto __obf_state_849_5;
				}
				goto IL_0071;
			__obf_state_849_5:
				_bindNodeList.RemoveAt(num2);
				AudioBindNode.ReturnAudioBindNode((AudioBindNode)(audioBindNode));
				goto IL_0071;
			__obf_state_849_0:
				{
					audioBindNode = _bindNodeList[num2];
					if (audioBindNode.bindid == bindid)
					{
						goto __obf_state_849_3;
					}
					goto IL_0071;
				}
			IL_0071:
				goto __obf_state_849_1;
			IL_0069:
				goto __obf_state_849_2;


		}

		public void Update()
		{
			int num = 3;
			int num2 = default;
			AudioBindNode audioBindNode = default;
			int count = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0022;
				case 2:
					audioBindNode = _bindNodeList[num2];
					if (audioBindNode.snd != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					((VGameSndInstance)(audioBindNode.snd)).Update();
					break;
				case 1:
					if (num2 < count)
					{
						num = 2;
						continue;
					}
					return;
				default:
					{
						count = _bindNodeList.Count;
						num2 = 0;
						goto IL_0022;
					}
					IL_0022:
					num = 1;
					continue;
				}
				num = 4;
			}
		}

		public void AddCached(int v, VGameSndInstance snd)
		{
			List<VGameSndInstance> value = default;
						goto __obf_state_850_default;
			__obf_state_850_default:
				dicCachedSnd.TryGetValue(v, out value);
				if (value == null)
				{
					goto __obf_state_850_0;
				}
				goto IL_003e;
			__obf_state_850_0:
				value = new List<VGameSndInstance>();
				dicCachedSnd.Add(v, value);
				goto IL_003e;
			__obf_state_850_2:
				{
					value.Add(snd);
					return;
				}
			IL_003e:
				goto __obf_state_850_2;


		}

		private void RemoveCached(int v, VGameSndInstance snd)
		{
			int num = 1;
			List<VGameSndInstance> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					dicCachedSnd.TryGetValue(v, out value);
					if (value != null)
					{
						break;
					}
					return;
				case 0:
					value.Remove(snd);
					return;
				}
				num = 0;
			}
		}

		public void StopCached(int v)
		{
			VGameSndInstance vGameSndInstance = default;
			int num2 = default;
			List<VGameSndInstance> value = default;
						goto __obf_state_851_default;
			__obf_state_851_1:
				((VGameSndInstance)(vGameSndInstance)).Stop();
				goto IL_00e9;
			__obf_state_851_4:
				num2 = value.Count - (1);
				goto IL_0086;
			__obf_state_851_3:
				num2 -= 1;
				goto IL_0086;
			__obf_state_851_2:
				dicCachedSnd.Remove(v);
				return;
			__obf_state_851_5:
				if (num2 < 0)
				{
					value.Clear();
					goto IL_0049;
				}
				goto __obf_state_851_0;
			__obf_state_851_7:
				vGameSndInstance = value[num2];
				if (vGameSndInstance != null)
				{
					goto __obf_state_851_1;
				}
				goto IL_00e9;
			__obf_state_851_0:
				if (value.Count > num2)
				{
					goto __obf_state_851_7;
				}
				goto IL_00e9;
			__obf_state_851_default:
				{
					value = null;
					if (dicCachedSnd.TryGetValue(v, out value))
					{
						if (value != null)
						{
							goto __obf_state_851_4;
						}
						goto IL_0049;
					}
					return;
				}
			IL_0086:
				goto __obf_state_851_5;
			IL_0049:
				goto __obf_state_851_2;
			IL_00e9:
				goto __obf_state_851_3;


		}

		public void UnloadBankOnBattleLoading()
		{
			((VGameAudioBizService)(_bizService)).UnloadBankOnBattleLoading();
		}

		public void UnloadBankOnLobby()
		{
			((VGameAudioBizService)(_bizService)).UnloadBankOnLobby();
		}

		public void PlayVoiceByOrder(List<AudioSysPlayInfo> voiceListAudioSysList)
		{
			((VGameAudioBizService)(_bizService)).PlayVoiceByOrder((List<AudioSysPlayInfo>)(voiceListAudioSysList));
		}

		public void StopAllLoadingAudio()
		{
			((VGameAudioBizService)(_bizService)).StopAllLoadingAudio();
		}

		public void PauseSounds(List<VGameSndInstance> snds)
		{
			if (snds == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<VGameSndInstance>.Enumerator enumerator = snds.GetEnumerator();
				try
				{
					VGameSndInstance vGameSndInstance = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							default:
							{
								VGameSndInstance current = enumerator.Current;
								if (current == null)
								{
									vGameSndInstance = current;
									num = 3;
								}
								else
								{
									vGameSndInstance = current;
									num = 1;
								}
								continue;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							case 1:
								((VGameSndInstance)(vGameSndInstance)).Pause((0));
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void ResumeSounds(List<VGameSndInstance> snds)
		{
			if (snds == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<VGameSndInstance>.Enumerator enumerator = snds.GetEnumerator();
				try
				{
					VGameSndInstance vGameSndInstance = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								break;
							default:
							{
								VGameSndInstance current = enumerator.Current;
								if (current == null)
								{
									vGameSndInstance = current;
									num = 1;
								}
								else
								{
									vGameSndInstance = current;
									num = 3;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 3:
								((VGameSndInstance)(vGameSndInstance)).Resume((ExprUtility.Multiply((-1691519837), (0))));
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void PauseSounds(IEnumerable<ulong> instanceIds, bool operateMusic = true)
		{
			if (instanceIds == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<ulong> enumerator = instanceIds.GetEnumerator();
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						}
						break;
					}
					ulong current = enumerator.Current;
					((VGameAudioManager)(this)).PauseByInstanceID((current), ((operateMusic ? ((byte)1) : ((byte)0))) != 0);
				}
			}
			}
		}

		public void ResumeSounds(IEnumerable<ulong> instanceIds, bool operateMusic = true)
		{
			if (instanceIds == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<ulong> enumerator = instanceIds.GetEnumerator();
				while (true)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							return;
						}
						break;
					}
					ulong current = enumerator.Current;
					((VGameAudioManager)(this)).ResumeByInstanceID((current), ((operateMusic ? ((byte)1) : ((byte)0))) != 0);
				}
			}
			}
		}

		public unsafe void SetVolume(ulong instanceId, float volume, ulong listener = 0uL)
		{
			switch (0)
			{
			default:
			{
				List<VGameSndInstance> list = default;
				VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						((VGameAudioManager)(this)).GetInstanceByInstanceID((instanceId), (List<VGameSndInstance>)(list));
						List<VGameSndInstance>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							VGameSndInstance vGameSndInstance = default;
							while (true)
							{
								int num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 3;
										continue;
									case 1:
										break;
									default:
									{
										VGameSndInstance current = enumerator.Current;
										if (current == null)
										{
											vGameSndInstance = current;
											num = 1;
										}
										else
										{
											vGameSndInstance = current;
											num = 2;
										}
										continue;
									}
									case 2:
										((VGameSndInstance)(vGameSndInstance)).setVolume((volume), (listener));
										break;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public unsafe void SetVolumeDb(ulong instanceId, float db)
		{
			switch (0)
			{
			default:
			{
				List<VGameSndInstance> list = default;
				VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						((VGameAudioManager)(this)).GetInstanceByInstanceID((instanceId), (List<VGameSndInstance>)(list));
						List<VGameSndInstance>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							VGameSndInstance vGameSndInstance = default;
							while (true)
							{
								int num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
										((VGameSndInstance)(vGameSndInstance)).setVolumeDb((db));
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									default:
									{
										VGameSndInstance current = enumerator.Current;
										if (current == null)
										{
											vGameSndInstance = current;
											num = 1;
										}
										else
										{
											vGameSndInstance = current;
											num = 3;
										}
										continue;
									}
									case 1:
										break;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public unsafe void SetPan(ulong instanceId, float pan)
		{
			switch (0)
			{
			default:
			{
				List<VGameSndInstance> list = default;
				VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						((VGameAudioManager)(this)).GetInstanceByInstanceID((instanceId), (List<VGameSndInstance>)(list));
						List<VGameSndInstance>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							VGameSndInstance vGameSndInstance = default;
							while (true)
							{
								int num = 3;
								while (true)
								{
									switch (num)
									{
									default:
									{
										VGameSndInstance current = enumerator.Current;
										if (current == null)
										{
											vGameSndInstance = current;
											num = 2;
										}
										else
										{
											vGameSndInstance = current;
											num = 0;
										}
										continue;
									}
									case 2:
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									case 0:
										((VGameSndInstance)(vGameSndInstance)).setPan((pan));
										break;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public unsafe void RegisterCompleteCallback(ulong instanceId, Action cb)
		{
			if (cb == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<VGameSndInstance> list = default;
				VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						((VGameAudioManager)(this)).GetInstanceByInstanceID((instanceId), (List<VGameSndInstance>)(list));
						List<VGameSndInstance>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							VGameSndInstance current = default;
							while (true)
							{
								int num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return;
									case 0:
										current.sndplaycomplete = null;
										current.sndplaycomplete = cb;
										break;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public unsafe void UnregisterCompleteCallback(ulong instanceId)
		{
			switch (0)
			{
			default:
			{
				List<VGameSndInstance> list = default;
				VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						((VGameAudioManager)(this)).GetInstanceByInstanceID((instanceId), (List<VGameSndInstance>)(list));
						List<VGameSndInstance>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								int num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								enumerator.Current.sndplaycomplete = null;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public bool IsPlaying(ulong instanceId)
		{
			int num = 1;
			List<VGameSndInstance> value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return value.Count > ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (byte)(0) != 0;
				}
				num = (m_currentByInstanceId.TryGetValue(instanceId, out value) ? 2 : 0);
			}
		}

		public unsafe void SeekToMs(ulong instanceId, int ms, bool operateStateGroup = true)
		{
			switch (0)
			{
			default:
			{
				List<VGameSndInstance> list = default;
				VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						((VGameAudioManager)(this)).GetInstanceByInstanceID((instanceId), (List<VGameSndInstance>)(list));
						List<VGameSndInstance>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							VGameSndInstance current = default;
							while (true)
							{
								int num = 3;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!operateStateGroup)
										{
											num = 1;
											continue;
										}
										goto IL_00af;
									case 3:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									case 1:
										if (((VGameSndInstance)(current)).IsStateGroupInstance)
										{
											return;
										}
										goto IL_00af;
									case 2:
										{
											((VGameSndInstance)(current)).SeekToMs((ms));
											break;
										}
										IL_00af:
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void SeekToMs(IEnumerable<ulong> instanceIds, int ms, bool operateStateGroup = true)
		{
			if (instanceIds == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<ulong> enumerator = instanceIds.GetEnumerator();
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						}
						break;
					}
					ulong current = enumerator.Current;
					((VGameAudioManager)(this)).SeekToMs((current), (ms), ((operateStateGroup ? ((byte)1) : ((byte)0))) != 0);
				}
			}
			}
		}

		public bool AreAllInstancesAlive(IEnumerable<ulong> instanceIds)
		{
			switch ((instanceIds == null) ? 0 : 1)
			{
			default:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 1:
			{
				bool result = (byte)(0) != 0;
				using IEnumerator<ulong> enumerator = instanceIds.GetEnumerator();
				List<VGameSndInstance> value = default;
				int num2 = default;
				VGameSndInstance vGameSndInstance = default;
				bool flag = default;
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
						{
							ulong current = enumerator.Current;
							result = (byte)(1) != 0;
							num = (m_currentByInstanceId.TryGetValue(current, out value) ? 8 : 4);
							continue;
						}
						case 5:
							return (byte)(0) != 0;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							return result;
						case 6:
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_01d5;
						case 7:
							if (((VGameSndInstance)(vGameSndInstance)).IsValid)
							{
								num = 2;
								continue;
							}
							goto IL_012b;
						case 8:
							flag = (byte)(0) != 0;
							num2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01d5;
						case 9:
							if (num2 < value.Count)
							{
								num = 3;
								continue;
							}
							break;
						case 3:
							vGameSndInstance = value[num2];
							if (vGameSndInstance != null)
							{
								num = 7;
								continue;
							}
							goto IL_012b;
						case 2:
							flag = (byte)(1) != 0;
							break;
						case 4:
							{
								return (byte)(0) != 0;
							}
							IL_012b:
							num = 6;
							continue;
							IL_01d5:
							num = 9;
							continue;
						}
						if (flag)
						{
							break;
						}
						num = 5;
					}
				}
			}
			}
		}

		public unsafe bool IsValid(ulong instanceId)
		{
			switch (0)
			{
			default:
			{
				List<VGameSndInstance> list = default;
				VGame.Core.Pool.PooledObject<List<VGameSndInstance>> pooledObject = VGame.Core.Pool.ListPool<VGameSndInstance>.Get(out *(List<VGameSndInstance>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						((VGameAudioManager)(this)).GetInstanceByInstanceID((instanceId), (List<VGameSndInstance>)(list));
						List<VGameSndInstance>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							VGameSndInstance current = default;
							while (true)
							{
								IL_00c1:
								int num = 3;
								while (true)
								{
									switch (num)
									{
									case 1:
										return (byte)(1) != 0;
									case 0:
										if (((VGameSndInstance)(current)).IsValid)
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0064;
										}
										num = 2;
										continue;
									}
									goto IL_00c1;
									continue;
									end_IL_0064:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void PauseAllSounds(bool pause)
		{
			switch ((!pause) ? 1 : 0)
			{
			default:
				((VGameAudioManager)(this)).PlaySound((40001), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				((VGameAudioManager)(this)).PlaySound((0x6FFA38FC ^ 1878697151), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				break;
			case 1:
				((VGameAudioManager)(this)).PlaySound((40002), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				((VGameAudioManager)(this)).PlaySound((381853575 ^ 0x16C203C3), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
				break;
			}
		}

		public unsafe bool GetSourcePlayPosition(VGameSndInstance snd, out int positionMs, bool extrapolate = true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return ((VGameSndInstance)(snd)).GetSourcePlayPosition(out positionMs, ((extrapolate ? ((byte)1) : ((byte)0))) != 0);
				}
				positionMs = 0;
				num = ((snd == null) ? 1 : 0);
			}
		}

		public void OnLoadBank(string bankName)
		{
			((VGameAudioManager)(this)).LoadFilePackageIfExists((string)(bankName));
		}

		public void OnUnloadBank(string bankName)
		{
			((VGameAudioManager)(this)).StopSoundInstanceByBank((string)(bankName));
			((VGameAudioManager)(this)).UnloadFilePackageIfLoaded((string)(bankName));
		}

		public void OnSoundInsPlay(VGameSndInstance snd)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Threader.applicationIsPlaying)
					{
						return;
					}
					break;
				case 1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene scene = SceneUtil.FirstClientScene();
					Evt_PlayAudio evt_PlayAudio = new Evt_PlayAudio
					{
						soundInstance = snd
					};
					TraceRt.ViewEnter((211548350));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(scene), (evt_PlayAudio));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}

		public void OnSoundInsBreak(VGameSndInstance snd)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Threader.applicationIsPlaying)
					{
						return;
					}
					break;
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene scene = SceneUtil.FirstClientScene();
					Evt_BreakAudio evt_BreakAudio = new Evt_BreakAudio
					{
						soundInstance = snd
					};
					TraceRt.ViewEnter((ExprUtility.Xor((-1402814165), (-1543109277))));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(scene), (evt_BreakAudio));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		public void OnSoundInsDispose(VGameSndInstance snd)
		{
			int num = 1;
			CEventInfo cEventInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					cEventInfo = ((TbSoundEvent)(((Tables)(CfgManager.tables)).TbSoundEvent)).GetOrDefault((string)(((VGameSndInstance)(snd)).cachedEvtName));
					if (cEventInfo == null)
					{
						return;
					}
					break;
				case 0:
					((VGameAudioManager)(this)).UnLoadBank((string)(((CEventInfo)(cEventInfo)).Bank), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void PauseModule(ulong moduleId)
		{
			if (moduleId == 0L)
			{
				return;
			}
			int num2 = default;
						goto __obf_state_852_default;
			__obf_state_852_2:
				((VGameSndInstance)(m_current[num2])).Pause((0));
				goto IL_0058;
			__obf_state_852_1:
				if (m_current[num2] != null)
				{
					goto __obf_state_852_5;
				}
				goto IL_0058;
			__obf_state_852_0:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00bf;
			__obf_state_852_5:
				if (((VGameSndInstance)(m_current[num2])).instanceID == moduleId)
				{
					goto __obf_state_852_2;
				}
				goto IL_0058;
			__obf_state_852_3:
				if (num2 < m_current.Count)
				{
					goto __obf_state_852_1;
				}
				return;
			__obf_state_852_default:
				{
					num2 = 0;
					goto IL_00bf;
				}
			IL_0058:
				goto __obf_state_852_0;
			IL_00bf:
				goto __obf_state_852_3;


		}

		public void ResumeModule(ulong moduleId)
		{
			if (moduleId == 0L)
			{
				return;
			}
			List<VGameSndInstance> value = default;
			int num2 = default;
						goto __obf_state_853_default;
			__obf_state_853_6:
				if (value[num2] != null)
				{
					goto __obf_state_853_4;
				}
				goto IL_009e;
			__obf_state_853_2:
				((VGameSndInstance)(value[num2])).Resume((0));
				goto IL_009e;
			__obf_state_853_4:
				if (((VGameSndInstance)(value[num2])).instanceID == moduleId)
				{
					goto __obf_state_853_2;
				}
				goto IL_009e;
			__obf_state_853_5:
				if (num2 < value.Count)
				{
					goto __obf_state_853_6;
				}
				return;
			__obf_state_853_1:
				num2 += 1;
				goto IL_0072;
			__obf_state_853_3:
				num2 = 0;
				goto IL_0072;
			__obf_state_853_default:
				{
					if (m_currentByInstanceId.TryGetValue(moduleId, out value))
					{
						goto __obf_state_853_3;
					}
					return;
				}
			IL_0072:
				goto __obf_state_853_5;
			IL_009e:
				goto __obf_state_853_1;


		}

		public void StopModule(ulong moduleId)
		{
			if (moduleId != 0L)
			{
				switch (0)
				{
				}
				((VGameAudioManager)(this)).StopSEF((moduleId), (((byte)(1))) != 0);
			}
		}

		public int GetModulePlayingCount(ulong moduleId)
		{
			int num = ((moduleId != 0L) ? 6 : 0);
			int num2 = default;
			int num3 = default;
						goto __obf_state_854_default;
			__obf_state_854_2:
				if (num2 < m_current.Count)
				{
					goto __obf_state_854_3;
				}
				return num3;
			__obf_state_854_6:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0058;
			__obf_state_854_1:
				num3 += 1;
				goto IL_0048;
			__obf_state_854_5:
				num2 += 1;
				goto IL_0058;
			__obf_state_854_4:
				if (((VGameSndInstance)(m_current[num2])).instanceID == moduleId)
				{
					goto __obf_state_854_1;
				}
				goto IL_0048;
			__obf_state_854_default:
				return 0;
			__obf_state_854_3:
				{
					if (m_current[num2] != null)
					{
						goto __obf_state_854_4;
					}
					goto IL_0048;
				}
			IL_0058:
				goto __obf_state_854_2;
			IL_0048:
				goto __obf_state_854_5;


		}

		static VGameAudioManager()
		{
			char[] array = new char[2];
			array[0] = (char)47;
			array[1] = (char)(92);
			s_dirSeparators = array;
		}
	}
}
