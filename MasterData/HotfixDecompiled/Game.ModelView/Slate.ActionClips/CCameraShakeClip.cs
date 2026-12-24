namespace Slate.ActionClips
{
	[Name("开启镜头抖动")]
	public class CCameraShakeClip : DirectorActionClip
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<NoiseSettings, ValueDropdownItem> <>9__1_0;

			internal ValueDropdownItem <camShakeTypeConfig>b__1_0(NoiseSettings x)
			{
				int num = 0;
				object text = default;
				while (true)
				{
					string text2;
					switch (num)
					{
					case 2:
						text2 = "";
						goto IL_0044;
					default:
						text2 = ((UnityEngine.Object)(x)).name;
						if (text2 == null)
						{
							text = text2;
							num = 2;
							break;
						}
						goto IL_0044;
					case 1:
						{
							return new ValueDropdownItem((string)text, x);
						}
						IL_0044:
						text = text2;
						num = 1;
						break;
					}
				}
			}
		}

		[SerializeField]
		public NoiseSettings camShakeType;

		[SerializeField]
		public float camShakeAmpli = 1657413863;

		[SerializeField]
		public float camShakeFreq = 1908845755;

		[SerializeField]
		public float belndInTime = 645235676;

		[SerializeField]
		public float belndOutTime = 645235676;

		[SerializeField]
		public bool bStopOnExit;

		private float enterShakeAmpli;

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override string info => "开启镜头抖动";

		private IEnumerable camShakeTypeConfig()
		{
			int num = 0;
			Func<NoiseSettings, ValueDropdownItem> func = default;
			List<NoiseSettings> list = default;
			while (true)
			{
				List<NoiseSettings> list2;
				Func<NoiseSettings, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = new List<NoiseSettings>();
					func2 = <>c.<>9__1_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0056;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__1_0 = (NoiseSettings x) =>
					{
						int num2 = 0;
						object text = default;
						while (true)
						{
							string text2;
							switch (num2)
							{
							case 2:
								text2 = "";
								goto IL_0044;
							default:
								text2 = ((UnityEngine.Object)(x)).name;
								if (text2 == null)
								{
									text = text2;
									num2 = 2;
									break;
								}
								goto IL_0044;
							case 1:
								{
									return new ValueDropdownItem((string)text, x);
								}
								IL_0044:
								text = text2;
								num2 = 1;
								break;
							}
						}
					});
					goto IL_0056;
				case 1:
					{
						return ((IEnumerable<NoiseSettings>)(list)).Select((Func<NoiseSettings, ValueDropdownItem>)(func));
					}
					IL_0056:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		protected override void OnEnter()
		{
			enterShakeAmpli = ((CameraSwitchSystem)(StoryFlowSys.MonoSingleton<StorySceneManager>.instance.cameraSwitchSystem)).CamShakeAmpli;
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((CameraSwitchSystem)(StoryFlowSys.MonoSingleton<StorySceneManager>.instance.cameraSwitchSystem)).SetGlobalCameraShake((NoiseSettings)(camShakeType), (Mathf.Lerp((enterShakeAmpli), (camShakeAmpli), (ExprUtility.Divide((time), (belndInTime))))), (camShakeFreq), (1));
					return;
				default:
					num = ((!(((Slate.ActionClip)(this)).length - time < belndOutTime)) ? 0 : 1);
					break;
				case 0:
					num = ((time < belndInTime) ? 2 : 4);
					break;
				case 1:
					((CameraSwitchSystem)(StoryFlowSys.MonoSingleton<StorySceneManager>.instance.cameraSwitchSystem)).SetGlobalCameraShake((NoiseSettings)(camShakeType), (ExprUtility.Multiply((camShakeAmpli), (((Slate.ActionClip)(this)).length - time)) / belndOutTime), (camShakeFreq), (1));
					return;
				case 4:
					((CameraSwitchSystem)(StoryFlowSys.MonoSingleton<StorySceneManager>.instance.cameraSwitchSystem)).SetGlobalCameraShake((NoiseSettings)(camShakeType), (camShakeAmpli), (camShakeFreq), (1));
					return;
				}
			}
		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (bStopOnExit)
					{
						break;
					}
					return;
				case 1:
					((CameraSwitchSystem)(StoryFlowSys.MonoSingleton<StorySceneManager>.instance.cameraSwitchSystem)).SetGlobalCameraShake((NoiseSettings)(null), (1913848805), (1913848805), (1));
					return;
				}
				num = 1;
			}
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
		}

		protected override void OnRootDestroyed()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (bStopOnExit)
					{
						break;
					}
					return;
				case 0:
					((CameraSwitchSystem)(StoryFlowSys.MonoSingleton<StorySceneManager>.instance.cameraSwitchSystem)).SetGlobalCameraShake((NoiseSettings)(null), (1913848805), (1913848805), (ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
				num = 0;
			}
		}
	}
}
