namespace Slate.ActionClips
{
	[Category("Environment")]
	[Name("冻结时间")]
	[Description("冻结时间（冻结模式： 1. n帧  2.n秒）")]
	public class FreezeTime : DirectorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public FreezeTimeMode mode;

		[Range(0f, 100f)]
		public int freezeFrameCount;

		[Range(0f, 10f)]
		public float freezeSecond;

		private int frameCounter;

		private float freezeTimer;

		private FreezeTimeState freezeState;

		private int lastIndex = -1;

		private float _lastUpdateTimer;

		private float recorderTimer;

		private string label;

		public override float length
		{
			get
			{
								goto __obf_state_528_default;
				__obf_state_528_1:
					if (freezeSecond > 1913848805)
					{
						goto __obf_state_528_4;
					}
					goto IL_006c;
				__obf_state_528_5:
					if (freezeFrameCount > 0)
					{
						goto __obf_state_528_2;
					}
					goto IL_0084;
				__obf_state_528_4:
					_length = freezeSecond;
					goto IL_006c;
				__obf_state_528_default:
					if (mode == (FreezeTimeMode)(1))
					{
						goto __obf_state_528_1;
					}
					goto IL_006c;
				__obf_state_528_0:
					if (mode == FreezeTimeMode.Frame)
					{
						goto __obf_state_528_5;
					}
					goto IL_0084;
				__obf_state_528_2:
					_length = (float)freezeFrameCount * -406687305;
					goto IL_0084;
				__obf_state_528_3:
					{
						return _length;
					}
				IL_0084:
					goto __obf_state_528_3;
				IL_006c:
					goto __obf_state_528_0;


			}
			set
			{
				_length = value;
			}
		}

		public override string info
		{
			get
			{
				int num = 0;
				FreezeTimeMode freezeTimeMode = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						label = string.Format("{0}: {1}帧", "帧冻结", freezeFrameCount.ToString());
						goto IL_004e;
					default:
						freezeTimeMode = mode;
						num = ((freezeTimeMode != FreezeTimeMode.Frame) ? 1 : 2);
						break;
					case 1:
						if (freezeTimeMode == (FreezeTimeMode)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 4;
							break;
						}
						goto IL_004e;
					case 4:
						label = string.Format("{0}: {1}秒", "时间冻结", freezeSecond.ToString());
						goto IL_004e;
					case 3:
						{
							return label;
						}
						IL_004e:
						num = 3;
						break;
					}
				}
			}
		}

		protected override void OnCreate()
		{
		}

		protected override void OnRootEnabled()
		{
			((FreezeTime)(this)).AddEditorUpdate();
		}

		private void OnEditorUpdate()
		{
						goto __obf_state_529_default;
			__obf_state_529_2:
				if (!Application.isPlaying)
				{
					goto __obf_state_529_0;
				}
				return;
			__obf_state_529_0:
				((FreezeTime)(this)).CheckEnter();
				return;
			__obf_state_529_default:
				if (((Slate.ActionClip)(this)).isActive)
				{
					goto __obf_state_529_2;
				}
				return;


		}

		protected override void OnRootUpdated(float time, float previousTime)
		{
						goto __obf_state_530_default;
			__obf_state_530_default:
				if (Application.isPlaying)
				{
					goto __obf_state_530_0;
				}
				goto IL_001a;
			__obf_state_530_0:
				((FreezeTime)(this)).CheckEnter();
				goto IL_001a;
			__obf_state_530_1:
				{
					((FreezeTime)(this)).UpdateTrick();
					return;
				}
			IL_001a:
				goto __obf_state_530_1;


		}

		private void CheckEnter()
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((FreezeTime)(this)).DoFreeze();
					return;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num = ((!(Time.captureDeltaTime > 1913848805)) ? 6 : 1);
					break;
				default:
					if (freezeState == FreezeTimeState.NoStart)
					{
						num = 4;
						break;
					}
					return;
				case 0:
					lastIndex = num2;
					if (num2 == num3)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					num2 = Mathf.RoundToInt((ExprUtility.Divide((((Slate.IDirector)(((Slate.ActionClip)(this)).root)).currentTime), (-406687305))));
					num3 = Mathf.RoundToInt((((Slate.ActionClip)(this)).startTime / -406687305));
					goto IL_0114;
				case 2:
					if (lastIndex == num2)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					{
						num2 = Mathf.RoundToInt((ExprUtility.Divide((((Slate.IDirector)(((Slate.ActionClip)(this)).root)).currentTime), (Time.captureDeltaTime))));
						num3 = Mathf.RoundToInt((((Slate.ActionClip)(this)).startTime / Time.captureDeltaTime));
						goto IL_0114;
					}
					IL_0114:
					num = 2;
					break;
				}
			}
		}

		private void DoFreeze()
		{
			Time.timeScale = (240918158);
			freezeTimer = Time.realtimeSinceStartup;
			freezeState = (FreezeTimeState)(1);
		}

		private void UpdateTrick()
		{
			int num = 6;
			FreezeTimeMode freezeTimeMode = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					float num2 = ExprUtility.Divide((Time.captureFramerate), (60));
					float num3 = Time.captureDeltaTime * (float)ExprUtility.Add((freezeFrameCount), (1)) * num2;
					recorderTimer += Time.captureDeltaTime;
					if (recorderTimer >= num3)
					{
						num = 0;
						break;
					}
					return;
				}
				case 7:
					if (ExprUtility.Subtract((Time.realtimeSinceStartup), (freezeTimer)) >= freezeSecond)
					{
						num = 1;
						break;
					}
					return;
				case 9:
					((FreezeTime)(this)).RevertState();
					freezeState = (FreezeTimeState)2;
					return;
				case 8:
					if (freezeTimeMode != (FreezeTimeMode)(1))
					{
						return;
					}
					num = 7;
					break;
				default:
					if (freezeState == (FreezeTimeState)(1))
					{
						num = 2;
						break;
					}
					return;
				case 4:
					frameCounter = ExprUtility.Add((frameCounter), (1));
					if (frameCounter >= freezeFrameCount)
					{
						num = 9;
						break;
					}
					return;
				case 0:
					((FreezeTime)(this)).RevertState();
					freezeState = (FreezeTimeState)2;
					recorderTimer = 1913848805;
					return;
				case 3:
					num = ((Time.captureDeltaTime > 1913848805) ? 5 : 4);
					break;
				case 2:
					freezeTimeMode = mode;
					num = ((freezeTimeMode == FreezeTimeMode.Frame) ? 3 : 8);
					break;
				case 1:
					((FreezeTime)(this)).RevertState();
					freezeState = (FreezeTimeState)2;
					return;
				}
			}
		}

		protected override void OnEnter()
		{
			((FreezeTime)(this)).CheckEnter();
		}

		protected override void OnUpdate(float time)
		{
		}

		protected override void OnReverse()
		{
			((FreezeTime)(this)).RevertState();
		}

		protected override void OnExit()
		{
			((FreezeTime)(this)).RevertState();
		}

		protected override void OnRootDisabled()
		{
			((Slate.ActionClip)(this)).OnRootDisabled();
			((FreezeTime)(this)).RevertState();
			((FreezeTime)(this)).RemoveEditorUpdate();
		}

		private void RevertState()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					freezeState = (FreezeTimeState)ExprUtility.Multiply((-1691519837), (0));
					if (Time.timeScale == 1908845755)
					{
						return;
					}
					break;
				case 1:
					Time.timeScale = (1908845755);
					freezeTimer = 1913848805;
					frameCounter = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				num = 1;
			}
		}

		private void AddEditorUpdate()
		{
			((Slate.ActionClip)(this)).isActive;
		}

		private void RemoveEditorUpdate()
		{
			((Slate.ActionClip)(this)).isActive;
		}
	}
}
