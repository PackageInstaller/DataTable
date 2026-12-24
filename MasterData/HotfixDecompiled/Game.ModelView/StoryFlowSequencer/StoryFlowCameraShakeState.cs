namespace StoryFlowSequencer
{
	internal sealed class StoryFlowCameraShakeState
	{
		private readonly StoryFlowCameraBrainResolver _brainResolver;

		private NoiseSettings camShakeType;

		private float camShakeAmpli = 1657413863;

		private float camShakeFreq = 1908845755;

		private int camShakePriority = -1;

		private bool _brainMissingWarned;

		private static FieldInfo s_NoiseTimeField;

		private static FieldInfo s_NoiseOffsetsField;

		private static FieldInfo s_NoiseInitializedField;

		private static bool s_PerlinReflectionInited;

		public float CamShakeAmpli => camShakeAmpli;

		public StoryFlowCameraShakeState(StoryFlowCameraManager manager)
		{
			_brainResolver = new StoryFlowCameraBrainResolver(manager);
		}

		public void SetGlobalCameraShake(NoiseSettings noise, float ampli = 0.1f, float freq = 1f, int priority = 0)
		{
			int num = 6;
			CinemachineBrain cinemachineBrain = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					camShakeType = noise;
					camShakeAmpli = ampli;
					camShakeFreq = freq;
					camShakePriority = priority;
					cinemachineBrain = ((StoryFlowCameraBrainResolver)(_brainResolver)).ResolveCameraBrain((((byte)(1))) != 0);
					num = ((!(UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null)) ? 8 : 2);
					break;
				case 5:
					camShakePriority = -1;
					return;
				case 2:
					if (!_brainMissingWarned)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					_brainMissingWarned = (byte)(1) != 0;
					StoryFlowSequencerDebug.LogWarning((string)("StoryFlow 镜头抖动未生效：未解析到 CinemachineBrain（主相机缺失且无法自动挂载），恢复可用后自动重试"), (UnityEngine.Object)(null));
					return;
				case 7:
					((StoryFlowCameraShakeState)(this)).ResetCameraShake((CinemachineVirtualCameraBase)(((CinemachineBrain)(cinemachineBrain)).ActiveVirtualCamera as CinemachineVirtualCameraBase));
					goto IL_00d2;
				case 4:
					if ((UnityEngine.Object)(camShakeType) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				default:
					if (priority >= camShakePriority)
					{
						num = 1;
						break;
					}
					goto IL_00d2;
				case 8:
					_brainMissingWarned = (byte)(0) != 0;
					num = (((CinemachineBrain)(cinemachineBrain)).IsBlending ? 0 : 7);
					break;
				case 0:
					{
						((StoryFlowCameraShakeState)(this)).ResetCameraShake((CinemachineVirtualCameraBase)(((CinemachineBrain)(cinemachineBrain)).ActiveBlend.CamA as CinemachineVirtualCameraBase));
						((StoryFlowCameraShakeState)(this)).ResetCameraShake((CinemachineVirtualCameraBase)(((CinemachineBrain)(cinemachineBrain)).ActiveBlend.CamB as CinemachineVirtualCameraBase));
						goto IL_00d2;
					}
					IL_00d2:
					num = 4;
					break;
				}
			}
		}

		private void ResetCameraShake(CinemachineVirtualCameraBase vCam)
		{
			int num = 2;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin2 = default;
			CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = default;
			int num5 = default;
			int num3 = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
			while (true)
			{
				int num4;
				int num2;
				switch (num)
				{
				case 3:
				{
					Vector3 vector = StoryFlowCameraShakeState.ReadNoiseOffsets((CinemachineBasicMultiChannelPerlin)(cinemachineBasicMultiChannelPerlin2));
					StoryFlowCameraShakeState.WriteNoiseTime((CinemachineBasicMultiChannelPerlin)(cinemachineBasicMultiChannelPerlin), (StoryFlowCameraShakeState.ReadNoiseTime((CinemachineBasicMultiChannelPerlin)(cinemachineBasicMultiChannelPerlin2))));
					StoryFlowCameraShakeState.WriteNoiseOffsets((CinemachineBasicMultiChannelPerlin)(cinemachineBasicMultiChannelPerlin), (vector));
					if ((vector) != (Vector3.zero))
					{
						num = 7;
						break;
					}
					return;
				}
				case 4:
					if (num5 != 0)
					{
						num = 0;
						break;
					}
					return;
				case 8:
					num4 = num3;
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) != (UnityEngine.Object)(null))
					{
						num5 = num4;
						num = 6;
						break;
					}
					goto IL_021f;
				case 9:
					num2 = num3;
					cinemachineBasicMultiChannelPerlin = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
					goto IL_0203;
				case 0:
					cinemachineBasicMultiChannelPerlin2 = ((StoryFlowCameraShakeState)(this)).FindLiveSourceNoise((CinemachineVirtualCamera)(cinemachineVirtualCamera));
					if ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin2) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 5:
					StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>()));
					return;
				case 7:
					StoryFlowCameraShakeState.WriteNoiseInitialized((CinemachineBasicMultiChannelPerlin)(cinemachineBasicMultiChannelPerlin), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 6:
					num4 = num5;
					cinemachineBasicMultiChannelPerlin.m_NoiseProfile = camShakeType;
					cinemachineBasicMultiChannelPerlin.m_PivotOffset = new Vector3(1913848805, 1913848805, 1913848805);
					cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = camShakeAmpli;
					cinemachineBasicMultiChannelPerlin.m_FrequencyGain = camShakeFreq;
					goto IL_021f;
				default:
					cinemachineVirtualCamera = vCam as CinemachineVirtualCamera;
					if ((object)cinemachineVirtualCamera != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					num = ((UnityEngine.Object)(camShakeType) != (UnityEngine.Object)(null) ? 10 : 5);
					break;
				case 10:
					{
						cinemachineBasicMultiChannelPerlin = ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
						num2 = ((UnityEngine.Object)(cinemachineBasicMultiChannelPerlin) == (UnityEngine.Object)(null) ? 1 : 0);
						if (num2 != 0)
						{
							num3 = num2;
							num = 9;
							break;
						}
						goto IL_0203;
					}
					IL_0203:
					num3 = num2;
					num = 8;
					break;
					IL_021f:
					num5 = num4;
					num = 4;
					break;
				}
			}
		}

		private CinemachineBasicMultiChannelPerlin FindLiveSourceNoise(CinemachineVirtualCamera excludeVc)
		{
			CinemachineBrain cinemachineBrain = default;
			CinemachineVirtualCamera cinemachineVirtualCamera = default;
						goto __obf_state_140_default;
			__obf_state_140_4:
				if (((CinemachineBrain)(cinemachineBrain)).ActiveBlend != null)
				{
					goto __obf_state_140_2;
				}
				goto IL_011c;
			__obf_state_140_7:
				cinemachineVirtualCamera = ((CinemachineBrain)(cinemachineBrain)).ActiveVirtualCamera as CinemachineVirtualCamera;
				goto IL_0095;
			__obf_state_140_6:
				cinemachineVirtualCamera = null;
				if (((CinemachineBrain)(cinemachineBrain)).IsBlending)
				{
					goto __obf_state_140_4;
				}
				goto IL_011c;
			__obf_state_140_0:
				cinemachineVirtualCamera = ((CinemachineBrain)(cinemachineBrain)).ActiveBlend.CamA as CinemachineVirtualCamera;
				goto IL_0095;
			__obf_state_140_default:
				cinemachineBrain = ((StoryFlowCameraBrainResolver)(_brainResolver)).ResolveCameraBrain((((byte)(0))) != 0);
				if ((UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_140_6;
			__obf_state_140_2:
				cinemachineVirtualCamera = ((CinemachineBrain)(cinemachineBrain)).ActiveBlend.CamB as CinemachineVirtualCamera;
				if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_140_5;
				}
				goto IL_0150;
			__obf_state_140_1:
				if ((UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(excludeVc))
				{
					goto IL_00a0;
				}
				goto __obf_state_140_9;
			__obf_state_140_5:
				if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(excludeVc))
				{
					goto IL_0095;
				}
				goto IL_0150;
			__obf_state_140_8:
				if (!(UnityEngine.Object)(cinemachineVirtualCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_140_1;
				}
				goto IL_00a0;
			__obf_state_140_9:
				{
					return ((CinemachineVirtualCamera)(cinemachineVirtualCamera)).GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
				}
			IL_00a0:
				return null;
			IL_011c:
				goto __obf_state_140_7;
			IL_0150:
				goto __obf_state_140_0;
			IL_0095:
				goto __obf_state_140_8;


		}

		private static void InitPerlinReflection()
		{
			if (s_PerlinReflectionInited)
			{
				return;
			}
			int num = 6;
			FieldInfo fieldInfo2 = default;
			System.Type typeFromHandle = default;
			FieldInfo fieldInfo3 = default;
			FieldInfo fieldInfo = default;
			while (true)
			{
				FieldInfo field3;
				FieldInfo field;
				FieldInfo field2;
				switch (num)
				{
				case 3:
					s_NoiseTimeField = fieldInfo2;
					field3 = typeFromHandle.GetField("mNoiseOffsets", (BindingFlags)36);
					if ((object)field3 == null)
					{
						fieldInfo3 = field3;
						num = 0;
						break;
					}
					goto IL_011a;
				case 1:
					s_NoiseOffsetsField = fieldInfo3;
					field = typeFromHandle.GetField("mInitialized", (BindingFlags)36);
					if ((object)field == null)
					{
						fieldInfo = field;
						num = 4;
						break;
					}
					goto IL_0133;
				case 0:
					field3 = typeFromHandle.GetField("m_NoiseOffsets", (BindingFlags)36);
					goto IL_011a;
				default:
					s_PerlinReflectionInited = (byte)(1) != 0;
					typeFromHandle = typeof(CinemachineBasicMultiChannelPerlin);
					field2 = typeFromHandle.GetField("mNoiseTime", (BindingFlags)36);
					if ((object)field2 == null)
					{
						fieldInfo2 = field2;
						num = 5;
						break;
					}
					goto IL_0102;
				case 5:
					field2 = typeFromHandle.GetField("m_NoiseTime", (BindingFlags)36);
					goto IL_0102;
				case 4:
					field = typeFromHandle.GetField("m_Initialized", (BindingFlags)36);
					goto IL_0133;
				case 2:
					{
						s_NoiseInitializedField = fieldInfo;
						return;
					}
					IL_0102:
					fieldInfo2 = field2;
					num = 3;
					break;
					IL_011a:
					fieldInfo3 = field3;
					num = 1;
					break;
					IL_0133:
					fieldInfo = field;
					num = 2;
					break;
				}
			}
		}

		private static void WriteNoiseInitialized(CinemachineBasicMultiChannelPerlin noise, bool initialized)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!(s_NoiseInitializedField == null))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					s_NoiseInitializedField.SetValue(noise, initialized);
					return;
				}
				StoryFlowCameraShakeState.InitPerlinReflection();
				if (!(UnityEngine.Object)(noise) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private static float ReadNoiseTime(CinemachineBasicMultiChannelPerlin noise)
		{
			object value = default;
						goto __obf_state_141_default;
			__obf_state_141_1:
				if (s_NoiseTimeField == null)
				{
					goto IL_0084;
				}
				goto __obf_state_141_2;
			__obf_state_141_0:
				return (float)value;
			__obf_state_141_default:
				StoryFlowCameraShakeState.InitPerlinReflection();
				if (!(UnityEngine.Object)(noise) == (UnityEngine.Object)(null))
				{
					goto __obf_state_141_1;
				}
				goto IL_0084;
			__obf_state_141_2:
				{
					value = s_NoiseTimeField.GetValue(noise);
					if (!(value is float))
					{
						return 1913848805;
					}
					goto __obf_state_141_0;
				}
			IL_0084:
				return 1913848805;


		}

		private static void WriteNoiseTime(CinemachineBasicMultiChannelPerlin noise, float t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (s_NoiseTimeField == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					s_NoiseTimeField.SetValue(noise, t);
					return;
				}
				StoryFlowCameraShakeState.InitPerlinReflection();
				if ((UnityEngine.Object)(noise) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
			}
		}

		private static Vector3 ReadNoiseOffsets(CinemachineBasicMultiChannelPerlin noise)
		{
			int num = 0;
			object value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Vector3.zero;
				case 2:
					if (s_NoiseOffsetsField == null)
					{
						break;
					}
					num = 3;
					continue;
				case 3:
					value = s_NoiseOffsetsField.GetValue(noise);
					num = ((!(value is Vector3)) ? 1 : 5);
					continue;
				case 4:
					return Vector3.zero;
				case 5:
					return (Vector3)value;
				default:
					StoryFlowCameraShakeState.InitPerlinReflection();
					if (!(UnityEngine.Object)(noise) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				}
				num = 4;
			}
		}

		private static void WriteNoiseOffsets(CinemachineBasicMultiChannelPerlin noise, Vector3 v)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!(s_NoiseOffsetsField == null))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					s_NoiseOffsetsField.SetValue(noise, v);
					return;
				}
				StoryFlowCameraShakeState.InitPerlinReflection();
				if (!(UnityEngine.Object)(noise) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
