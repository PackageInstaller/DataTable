namespace StoryFlowSequencer
{
	internal sealed class StoryFlowCameraBrainResolver
	{
		private readonly StoryFlowCameraManager _manager;

		private string _lastResolvedSource = "None";

		public string lastResolvedSource => _lastResolvedSource;

		public StoryFlowCameraBrainResolver(StoryFlowCameraManager manager)
		{
			_manager = manager;
		}

		public CinemachineBrain EnsureCameraBrain(IList<StoryFlowCameraClipState> states)
		{
			int num = ((states != null) ? 0 : 3);
			int num3 = default;
			CinemachineBrain cinemachineBrain = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
				{
					bool flag = (byte)num3 != 0;
					cinemachineBrain = ((StoryFlowCameraBrainResolver)(this)).ResolveCameraBrain(((flag ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 2;
					break;
				}
				default:
					num2 = ((states.Count > 0) ? 1 : 0);
					goto IL_0089;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0089;
				case 2:
					{
						StoryFlowCameraBrainResolver.ResetBrainBlendSettings((CinemachineBrain)(cinemachineBrain));
						return cinemachineBrain;
					}
					IL_0089:
					num3 = num2;
					num = 1;
					break;
				}
			}
		}

		public unsafe CinemachineBrain ResolveCameraBrain(bool allowCreateBrain)
		{
			int num = 6;
			CinemachineBrain cinemachineBrain4 = default;
			CinemachineBrain cinemachineBrain = default;
			Camera camera = default;
			string text = default;
			CinemachineBrain cinemachineBrain3 = default;
			CinemachineBrain cinemachineBrain2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(UnityEngine.Object)(_manager.cinemachineBrain) != (UnityEngine.Object)(null)) ? 11 : 1);
					break;
				case 12:
					cinemachineBrain4 = ((StoryFlowCameraBrainResolver)(this)).ResolveBrainOnCamera((Camera)(_manager.mainCamera), ((allowCreateBrain ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(cinemachineBrain4) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_004d;
				case 1:
				{
					CinemachineBrain cinemachineBrain5 = _manager.cinemachineBrain;
					_lastResolvedSource = "Assigned Brain";
					((StoryFlowCameraBrainResolver)(this)).AssignMainCamera((Camera)(((UnityEngine.Component)(cinemachineBrain5)).GetComponent<Camera>()));
					return cinemachineBrain5;
				}
				case 8:
					cinemachineBrain = StoryFlowCameraBrainResolver.FindSceneCameraBrain();
					num = ((!(UnityEngine.Object)(cinemachineBrain) != (UnityEngine.Object)(null)) ? 0 : 10);
					break;
				case 7:
					camera = StoryFlowCameraBrainResolver.ResolveGlobalMainCamera(out *(string*)((UIntPtr)(&text)));
					if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_01b8;
				case 5:
					((StoryFlowCameraBrainResolver)(this)).AssignMainCamera((Camera)(camera));
					cinemachineBrain3 = ((StoryFlowCameraBrainResolver)(this)).ResolveBrainOnCamera((Camera)(camera), ((allowCreateBrain ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(cinemachineBrain3) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01b8;
				case 11:
					cinemachineBrain2 = StoryFlowCameraBrainResolver.ResolveGlobalCameraBrain();
					num = ((UnityEngine.Object)(cinemachineBrain2) != (UnityEngine.Object)(null) ? 9 : 4);
					break;
				case 2:
					_lastResolvedSource = "Assigned Main Camera";
					return ((StoryFlowCameraBrainResolver)(this)).AssignCameraBrain((CinemachineBrain)(cinemachineBrain4));
				case 3:
					_lastResolvedSource = text;
					return ((StoryFlowCameraBrainResolver)(this)).AssignCameraBrain((CinemachineBrain)(cinemachineBrain3));
				case 9:
					_lastResolvedSource = "External Brain Resolver";
					return ((StoryFlowCameraBrainResolver)(this)).AssignCameraBrain((CinemachineBrain)(cinemachineBrain2));
				case 4:
					if ((UnityEngine.Object)(_manager.mainCamera) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_004d;
				case 10:
					_lastResolvedSource = "Scene Brain";
					return ((StoryFlowCameraBrainResolver)(this)).AssignCameraBrain((CinemachineBrain)(cinemachineBrain));
				case 0:
					{
						_lastResolvedSource = "None";
						return _manager.cinemachineBrain;
					}
					IL_004d:
					num = 7;
					break;
					IL_01b8:
					num = 8;
					break;
				}
			}
		}

		public static void ResetBrainBlendSettings(CinemachineBrain brain)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(brain) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					StoryFlowCameraBrainResolver.ApplyBrainBlendSettings((CinemachineBrain)(brain), (new CinemachineBlendDefinition((CinemachineBlendDefinition.Style)(0), 1913848805)));
					return;
				}
				num = 1;
			}
		}

		private static CinemachineBrain ResolveGlobalCameraBrain()
		{
			return StoryFlowCameraBrainResolver.SafeResolve<CinemachineBrain>((Func<CinemachineBrain>)(StoryFlowCameraManager.externalBrainResolver));
		}

		private static Camera ResolveGlobalMainCamera(out string source)
		{
			int num = 1;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				default:
					camera = StoryFlowCameraBrainResolver.SafeResolve<Camera>((Func<Camera>)(StoryFlowCameraManager.externalMainCameraResolver));
					num = ((!(UnityEngine.Object)(camera) != (UnityEngine.Object)(null)) ? 2 : 0);
					break;
				case 0:
					source = "External Main Camera Resolver";
					return camera;
				case 2:
					source = "Camera.main";
					return Camera.main;
				}
			}
		}

		private static T SafeResolve<T>(Func<T> resolver) where T : UnityEngine.Object
		{
			if (resolver == null)
			{
				return null;
			}
			try
			{
				return resolver();
			}
			catch (Exception ex)
			{
				StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow camera external resolver failed: "), (string)(ex.Message))), (UnityEngine.Object)(null));
				return null;
			}
		}

		private static CinemachineBrain FindSceneCameraBrain()
		{
			return UnityEngine.Object.FindObjectOfType<CinemachineBrain>();
		}

		private CinemachineBrain ResolveBrainOnCamera(Camera camera, bool allowCreateBrain)
		{
			int num = 3;
			CinemachineBrain cinemachineBrain = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					cinemachineBrain = ((GameObject)(((UnityEngine.Component)(camera)).gameObject)).AddComponent<CinemachineBrain>();
					break;
				default:
					if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return null;
				case 1:
					if (_manager.createBrainOnResolvedMainCamera)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					cinemachineBrain = ((UnityEngine.Component)(camera)).GetComponent<CinemachineBrain>();
					if ((UnityEngine.Object)(cinemachineBrain) == (UnityEngine.Object)(null) & allowCreateBrain)
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return cinemachineBrain;
		}

		private void AssignMainCamera(Camera camera)
		{
						goto __obf_state_129_default;
			__obf_state_129_default:
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_129_2;
			__obf_state_129_2:
				if ((UnityEngine.Object)(_manager.mainCamera) == (UnityEngine.Object)(camera))
				{
					return;
				}
				goto __obf_state_129_0;
			__obf_state_129_0:
				_manager.mainCamera = camera;
				return;


		}

		private CinemachineBrain AssignCameraBrain(CinemachineBrain brain)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(brain) == (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 2:
					return _manager.cinemachineBrain;
				case 0:
					((StoryFlowCameraBrainResolver)(this)).AssignMainCamera((Camera)(((UnityEngine.Component)(brain)).GetComponent<Camera>()));
					_manager.cinemachineBrain = brain;
					return brain;
				}
			}
		}

		private static void ApplyBrainBlendSettings(CinemachineBrain brain, CinemachineBlendDefinition definition)
		{
			int num = 0;
			int num3 = default;
			AnimationCurve animationCurve = default;
			object obj = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if (num3 == 0)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					num2 = ((((brain.m_DefaultBlend.m_CustomCurve == animationCurve) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00f6;
				case 3:
					if (Mathf.Approximately((brain.m_DefaultBlend.m_Time), (definition.m_Time)))
					{
						num = 1;
						break;
					}
					goto IL_00c8;
				case 2:
					animationCurve = (AnimationCurve)obj;
					if (brain.m_DefaultBlend.m_Style == definition.m_Style)
					{
						num = 3;
						break;
					}
					goto IL_00c8;
				case 6:
					num2 = 1;
					goto IL_00f6;
				default:
					obj = ((definition.m_Style == (CinemachineBlendDefinition.Style)7) ? definition.m_CustomCurve : null);
					num = 2;
					break;
				case 5:
					{
						brain.m_DefaultBlend.m_Style = definition.m_Style;
						brain.m_DefaultBlend.m_Time = definition.m_Time;
						brain.m_DefaultBlend.m_CustomCurve = animationCurve;
						return;
					}
					IL_00c8:
					num = 6;
					break;
					IL_00f6:
					num3 = num2;
					num = 4;
					break;
				}
			}
		}
	}
}
