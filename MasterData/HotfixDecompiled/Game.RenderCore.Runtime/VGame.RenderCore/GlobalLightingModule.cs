namespace VGame.RenderCore
{
	[CreateAssetMenu(fileName = "GlobalLightingModule", menuName = "VGame/Render Environment/Modules/Global Lighting Module")]
	public class GlobalLightingModule : RenderEnvironmentModule
	{
		private enum SkyboxAmbientMode
		{
			Skybox = 0,
			Flat = 3
		}

		private struct SkyboxShaderState
		{
			public float Enabled;

			public float ExposureMultiplier;

			public float RotationOffset;

			public Color Tint;

			public static SkyboxShaderState Capture()
			{
				return new SkyboxShaderState
				{
					Enabled = Shader.GetGlobalFloat((ModuleEnabledId)),
					ExposureMultiplier = Shader.GetGlobalFloat((ModuleExposureId)),
					RotationOffset = Shader.GetGlobalFloat((ModuleRotationId)),
					Tint = Shader.GetGlobalColor((ModuleTintId))
				};
			}

			public void Apply(RenderEnvironmentContext context)
			{
				((RenderEnvironmentContext)(context)).SetGlobalFloat((ModuleEnabledId), (Enabled));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((ModuleExposureId), (ExposureMultiplier));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((ModuleRotationId), (RotationOffset));
				((RenderEnvironmentContext)(context)).SetGlobalColor((ModuleTintId), (Tint));
			}

			public unsafe bool MatchesCurrent()
			{
				return ((GlobalLightingModule.SkyboxShaderState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((GlobalLightingModule.SkyboxShaderState.Capture()));
			}

			public bool Equals(SkyboxShaderState other)
			{
								goto __obf_state_55_default;
				__obf_state_55_4:
					if (Mathf.Approximately((ExposureMultiplier), (other.ExposureMultiplier)))
					{
						goto __obf_state_55_0;
					}
					goto IL_008f;
				__obf_state_55_0:
					if (Mathf.Approximately((RotationOffset), (other.RotationOffset)))
					{
						goto __obf_state_55_3;
					}
					goto IL_008f;
				__obf_state_55_3:
					return (Tint) == (other.Tint);
				__obf_state_55_default:
					if (Mathf.Approximately((Enabled), (other.Enabled)))
					{
						goto __obf_state_55_4;
					}
					goto IL_008f;
				__obf_state_55_2:
					{
						return (byte)(0) != 0;
					}
				IL_008f:
					goto __obf_state_55_2;


			}
		}

		private struct AmbientLightingState
		{
			public AmbientMode Mode;

			public Color AmbientLight;

			public Color SkyColor;

			public Color EquatorColor;

			public Color GroundColor;

			public static AmbientLightingState Capture()
			{
				return new AmbientLightingState
				{
					Mode = RenderSettings.ambientMode,
					AmbientLight = RenderSettings.ambientLight,
					SkyColor = RenderSettings.ambientSkyColor,
					EquatorColor = RenderSettings.ambientEquatorColor,
					GroundColor = RenderSettings.ambientGroundColor
				};
			}

			public void Apply(RenderEnvironmentContext context)
			{
				((RenderEnvironmentContext)(context)).SetAmbientMode((AmbientMode)((int)Mode));
				((RenderEnvironmentContext)(context)).SetAmbientLight((AmbientLight));
				((RenderEnvironmentContext)(context)).SetAmbientSkyColor((SkyColor));
				((RenderEnvironmentContext)(context)).SetAmbientEquatorColor((EquatorColor));
				((RenderEnvironmentContext)(context)).SetAmbientGroundColor((GroundColor));
			}

			public unsafe bool MatchesCurrent()
			{
				return ((GlobalLightingModule.AmbientLightingState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((GlobalLightingModule.AmbientLightingState.Capture()));
			}

			public bool Equals(AmbientLightingState other)
			{
								goto __obf_state_56_default;
				__obf_state_56_4:
					if ((SkyColor) == (other.SkyColor))
					{
						goto __obf_state_56_1;
					}
					goto IL_00c9;
				__obf_state_56_default:
					if (Mode == other.Mode)
					{
						goto __obf_state_56_0;
					}
					goto IL_00c9;
				__obf_state_56_2:
					return (GroundColor) == (other.GroundColor);
				__obf_state_56_0:
					if ((AmbientLight) == (other.AmbientLight))
					{
						goto __obf_state_56_4;
					}
					goto IL_00c9;
				__obf_state_56_1:
					if ((EquatorColor) == (other.EquatorColor))
					{
						goto __obf_state_56_2;
					}
					goto IL_00c9;
				__obf_state_56_3:
					{
						return (byte)(0) != 0;
					}
				IL_00c9:
					goto __obf_state_56_3;


			}
		}

		private sealed class SkyboxState
		{
			public Material PreviousSkybox { get; private set; }

			public Material AppliedSkybox { get; }

			public AmbientLightingState PreviousAmbient { get; private set; }

			public AmbientLightingState AppliedAmbient { get; private set; }

			public bool HasAppliedAmbient { get; private set; }

			public SkyboxShaderState PreviousShader { get; private set; }

			public SkyboxShaderState AppliedShader { get; private set; }

			public bool HasAppliedShader { get; private set; }

			public SkyboxState PreviousState { get; private set; }

			public SkyboxState(Material appliedSkybox, Material previousSkybox, AmbientLightingState previousAmbient, SkyboxShaderState previousShader, SkyboxState previousState)
			{
				AppliedSkybox = appliedSkybox;
				((GlobalLightingModule.SkyboxState)(this)).PreviousSkybox = (Material)(previousSkybox);
				((GlobalLightingModule.SkyboxState)(this)).PreviousAmbient = (previousAmbient);
				((GlobalLightingModule.SkyboxState)(this)).PreviousShader = (previousShader);
				((GlobalLightingModule.SkyboxState)(this)).PreviousState = (GlobalLightingModule.SkyboxState)(previousState);
			}

			public void SetAppliedAmbient(AmbientLightingState appliedAmbient)
			{
				((GlobalLightingModule.SkyboxState)(this)).AppliedAmbient = (appliedAmbient);
				((GlobalLightingModule.SkyboxState)(this)).HasAppliedAmbient = (((byte)(1))) != 0;
			}

			public void SetAppliedShader(SkyboxShaderState appliedShader)
			{
				((GlobalLightingModule.SkyboxState)(this)).AppliedShader = (appliedShader);
				((GlobalLightingModule.SkyboxState)(this)).HasAppliedShader = (((byte)(1))) != 0;
			}

			public void ReplacePreviousSkybox(Material currentPrevious, Material replacement)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((object)((GlobalLightingModule.SkyboxState)(this)).PreviousSkybox == currentPrevious)
						{
							break;
						}
						return;
					case 0:
						((GlobalLightingModule.SkyboxState)(this)).PreviousSkybox = (Material)(replacement);
						return;
					}
					num = 0;
				}
			}

			public void ReplacePreviousState(SkyboxState currentPrevious, SkyboxState replacement, AmbientLightingState replacementAmbient, SkyboxShaderState replacementShader)
			{
				int num = 9;
				SkyboxState skyboxState8 = default;
				AmbientLightingState ambientLightingState2 = default;
				SkyboxState skyboxState2 = default;
				SkyboxState skyboxState6 = default;
				SkyboxState skyboxState3 = default;
				SkyboxShaderState skyboxShaderState2 = default;
				while (true)
				{
					SkyboxState skyboxState4;
					SkyboxState skyboxState5;
					AmbientLightingState ambientLightingState;
					SkyboxState skyboxState;
					SkyboxShaderState skyboxShaderState;
					SkyboxState skyboxState7;
					switch (num)
					{
					case 5:
						((GlobalLightingModule.SkyboxState)(skyboxState8)).PreviousAmbient = (ambientLightingState2);
						skyboxState4 = this;
						if (replacement != null)
						{
							skyboxState2 = skyboxState4;
							num = 6;
							break;
						}
						goto IL_0128;
					case 8:
						skyboxState5 = skyboxState6;
						ambientLightingState = replacementAmbient;
						goto IL_010e;
					case 2:
						skyboxState = skyboxState2;
						skyboxShaderState = replacementShader;
						goto IL_0142;
					case 1:
						skyboxState7 = skyboxState6;
						if (!((GlobalLightingModule.SkyboxState)(replacement)).HasAppliedAmbient)
						{
							goto IL_00f6;
						}
						skyboxState6 = skyboxState7;
						num = 4;
						break;
					case 4:
						skyboxState5 = skyboxState6;
						ambientLightingState = ((GlobalLightingModule.SkyboxState)(replacement)).AppliedAmbient;
						goto IL_010e;
					default:
						if (((GlobalLightingModule.SkyboxState)(this)).PreviousState == currentPrevious)
						{
							num = 7;
							break;
						}
						return;
					case 7:
						((GlobalLightingModule.SkyboxState)(this)).PreviousState = (GlobalLightingModule.SkyboxState)(replacement);
						skyboxState7 = this;
						if (replacement != null)
						{
							skyboxState6 = skyboxState7;
							num = 1;
							break;
						}
						goto IL_00f6;
					case 6:
						skyboxState4 = skyboxState2;
						if (!((GlobalLightingModule.SkyboxState)(replacement)).HasAppliedShader)
						{
							goto IL_0128;
						}
						skyboxState2 = skyboxState4;
						num = 0;
						break;
					case 3:
						((GlobalLightingModule.SkyboxState)(skyboxState3)).PreviousShader = (skyboxShaderState2);
						return;
					case 0:
						{
							skyboxState = skyboxState2;
							skyboxShaderState = ((GlobalLightingModule.SkyboxState)(replacement)).AppliedShader;
							goto IL_0142;
						}
						IL_010e:
						ambientLightingState2 = ambientLightingState;
						skyboxState8 = skyboxState5;
						num = 5;
						break;
						IL_00f6:
						skyboxState6 = skyboxState7;
						num = 8;
						break;
						IL_0128:
						skyboxState2 = skyboxState4;
						num = 2;
						break;
						IL_0142:
						skyboxShaderState2 = skyboxShaderState;
						skyboxState3 = skyboxState;
						num = 3;
						break;
					}
				}
			}
		}

		private const float MinExposure = 0f;

		private const float MaxExposure = 8f;

		private const float NeutralExposure = 0.5f;

		private const float MinRotation = 0f;

		private const float MaxRotation = 360f;

		private static readonly int ModuleEnabledId = Shader.PropertyToID((string)("_VGameSkyboxModuleEnabled"));

		private static readonly int ModuleExposureId = Shader.PropertyToID((string)("_VGameSkyboxExposureMultiplier"));

		private static readonly int ModuleRotationId = Shader.PropertyToID((string)("_VGameSkyboxRotationOffset"));

		private static readonly int ModuleTintId = Shader.PropertyToID((string)("_VGameSkyboxTint"));

		private static readonly int Chara2ScenePerShadowIntId = Shader.PropertyToID((string)("_Chara2Scene_PerShadowInt"));

		private static readonly int ShadowTrickId = Shader.PropertyToID((string)("_ShadowTrick"));

		private static readonly List<SkyboxState> ActiveStates = new List<SkyboxState>();

		[RenderEnvironmentGroup("Skybox")]
		[SerializeField]
		private Material skyboxMaterial;

		[RenderEnvironmentGroup("ToonSky")]
		[RenderEnvironmentRange(0f, 8f, "暗", "亮")]
		[InspectorName("Exposure")]
		[SerializeField]
		private float exposureMultiplier = 1671585825;

		[RenderEnvironmentGroup("ToonSky")]
		[RenderEnvironmentRange(0f, 360f, "0°", "360°")]
		[InspectorName("Rotation")]
		[SerializeField]
		private float rotationOffset;

		[RenderEnvironmentGroup("Environment Lighting")]
		[SerializeField]
		private SkyboxAmbientMode ambientMode = (SkyboxAmbientMode)3;

		[RenderEnvironmentGroup("Environment Lighting")]
		[ColorUsage(true, true)]
		[SerializeField]
		private Color ambientColor = Color.white;

		[RenderEnvironmentGroup("Character To Scene")]
		[RenderEnvironmentRange(0f, 1f, "弱", "强")]
		[SerializeField]
		private float pershadowInt = 1852678144;

		[RenderEnvironmentGroup("Character To Scene")]
		[RenderEnvironmentRange(0f, 1f, "近", "远")]
		[SerializeField]
		private float pershadowRange;

		private Dictionary<RenderEnvironmentContext, SkyboxState> states;

		public unsafe override void Apply(RenderEnvironmentContext context)
		{
			int num = ((context == null) ? 4 : 1);
			SkyboxState skyboxState2 = default;
			AmbientLightingState ambientLightingState = default;
			object obj3 = default;
			SkyboxShaderState skyboxShaderState = default;
			Material material = default;
			Material material2 = default;
			while (true)
			{
				Material material3;
				object obj2;
				switch (num)
				{
				case 6:
				{
					AmbientLightingState ambientLightingState2 = ((GlobalLightingModule.SkyboxState)(skyboxState2)).AppliedAmbient;
					if (((GlobalLightingModule.AmbientLightingState*)((nint)(&ambientLightingState2)))->Equals((ambientLightingState)))
					{
						num = 7;
						break;
					}
					goto IL_01d8;
				}
				case 7:
					if (((GlobalLightingModule.SkyboxState)(skyboxState2)).HasAppliedShader)
					{
						num = 8;
						break;
					}
					goto IL_01d8;
				case 9:
					skyboxState2 = (SkyboxState)obj3;
					if (skyboxState2 != null)
					{
						num = 10;
						break;
					}
					goto IL_01d8;
				default:
					UnityEngine.Debug.LogWarning(("GlobalLightingModule cannot apply without a RenderEnvironmentContext."), (UnityEngine.Object)(this));
					return;
				case 8:
				{
					SkyboxShaderState skyboxShaderState2 = ((GlobalLightingModule.SkyboxState)(skyboxState2)).AppliedShader;
					if (((GlobalLightingModule.SkyboxShaderState*)((nint)(&skyboxShaderState2)))->Equals((skyboxShaderState)))
					{
						goto IL_01cc;
					}
					goto IL_01d8;
				}
				case 1:
					((GlobalLightingModule)(this)).ReleaseState((RenderEnvironmentContext)(context));
					ambientLightingState = GlobalLightingModule.AmbientLightingState.Capture();
					skyboxShaderState = GlobalLightingModule.SkyboxShaderState.Capture();
					if ((UnityEngine.Object)(skyboxMaterial) != (UnityEngine.Object)(null))
					{
						material3 = skyboxMaterial;
						goto IL_01dc;
					}
					num = 0;
					break;
				case 0:
					material3 = RenderSettings.skybox;
					goto IL_01dc;
				case 10:
					if (((GlobalLightingModule.SkyboxState)(skyboxState2)).HasAppliedAmbient)
					{
						num = 6;
						break;
					}
					goto IL_01d8;
				case 2:
					material = material2;
					if (ActiveStates.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						obj2 = null;
						goto IL_01ea;
					}
					num = 5;
					break;
				case 5:
					obj2 = ActiveStates[ActiveStates.Count - (1)];
					goto IL_01ea;
				case 3:
					{
						SkyboxState skyboxState = new SkyboxState(material, RenderSettings.skybox, ambientLightingState, skyboxShaderState, skyboxState2);
						((GlobalLightingModule)(this)).GetStates()[context] = skyboxState;
						ActiveStates.Add(skyboxState);
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									num = ((!(UnityEngine.Object)(material) == (UnityEngine.Object)(null)) ? 0 : 2);
									break;
								case 0:
									((RenderEnvironmentContext)(context)).SetSkybox((Material)(material));
									goto IL_024c;
								case 2:
									UnityEngine.Debug.LogWarning(("GlobalLightingModule has no configured or current skybox material; ambient lighting will still be applied."), (UnityEngine.Object)(this));
									goto IL_024c;
								case 3:
									{
										((GlobalLightingModule)(this)).ApplyAmbientLighting((RenderEnvironmentContext)(context));
										((RenderEnvironmentContext)(context)).FlushAmbient();
										((GlobalLightingModule.SkyboxState)(skyboxState)).SetAppliedAmbient((GlobalLightingModule.AmbientLightingState.Capture()));
										((GlobalLightingModule)(this)).ApplySkyboxShaderGlobals((RenderEnvironmentContext)(context));
										((GlobalLightingModule.SkyboxState)(skyboxState)).SetAppliedShader((GlobalLightingModule.SkyboxShaderState.Capture()));
										((GlobalLightingModule)(this)).ApplyCharacterToScene((RenderEnvironmentContext)(context));
										return;
									}
									IL_024c:
									num = 3;
									break;
								}
							}
						}
						catch
						{
							switch (0)
							{
							default:
								((GlobalLightingModule)(this)).ReleaseState((RenderEnvironmentContext)(context));
								throw;
							}
						}
					}
					IL_01ea:
					obj3 = obj2;
					num = 9;
					break;
					IL_01cc:
					num = 3;
					break;
					IL_01d8:
					skyboxState2 = null;
					goto IL_01cc;
					IL_01dc:
					material2 = material3;
					num = 2;
					break;
				}
			}
		}

		private void ApplyAmbientLighting(RenderEnvironmentContext context)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					num3 = 0;
					goto IL_0048;
				default:
					if (this.ambientMode != SkyboxAmbientMode.Skybox)
					{
						num3 = 3;
						goto IL_0048;
					}
					num = 0;
					break;
				case 1:
					{
						AmbientMode ambientMode = (AmbientMode)num2;
						((RenderEnvironmentContext)(context)).SetAmbientMode((AmbientMode)((int)ambientMode));
						((RenderEnvironmentContext)(context)).SetAmbientLight((ambientColor));
						return;
					}
					IL_0048:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		private void ApplySkyboxShaderGlobals(RenderEnvironmentContext context)
		{
			float num = ExprUtility.Divide((Mathf.Clamp((exposureMultiplier), (1913848805), (-2021744766))), (1671585825));
			float num2 = Mathf.Clamp((rotationOffset), (1913848805), (1151386240));
			((RenderEnvironmentContext)(context)).SetGlobalFloat((ModuleEnabledId), (1908845755));
			((RenderEnvironmentContext)(context)).SetGlobalFloat((ModuleExposureId), (num));
			((RenderEnvironmentContext)(context)).SetGlobalFloat((ModuleRotationId), (num2));
			((RenderEnvironmentContext)(context)).SetGlobalColor((ModuleTintId), (ambientColor));
		}

		private void ApplyCharacterToScene(RenderEnvironmentContext context)
		{
			((RenderEnvironmentContext)(context)).SetGlobalFloat((Chara2ScenePerShadowIntId), (pershadowInt));
			((RenderEnvironmentContext)(context)).SetGlobalFloat((ShadowTrickId), (pershadowRange));
		}

		public override void Modify(RenderEnvironmentModule module)
		{
			int num = 1;
			GlobalLightingModule globalLightingModule = default;
			while (true)
			{
				switch (num)
				{
				default:
					globalLightingModule = module as GlobalLightingModule;
					if ((UnityEngine.Object)(globalLightingModule) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					skyboxMaterial = globalLightingModule.skyboxMaterial;
					exposureMultiplier = globalLightingModule.exposureMultiplier;
					rotationOffset = globalLightingModule.rotationOffset;
					ambientMode = globalLightingModule.ambientMode;
					ambientColor = globalLightingModule.ambientColor;
					pershadowInt = globalLightingModule.pershadowInt;
					pershadowRange = globalLightingModule.pershadowRange;
					return;
				}
				num = 0;
			}
		}

		public override void Dispose(RenderEnvironmentContext context)
		{
			if (context != null)
			{
				switch (0)
				{
				}
				((GlobalLightingModule)(this)).ReleaseState((RenderEnvironmentContext)(context));
			}
		}

		private Dictionary<RenderEnvironmentContext, SkyboxState> GetStates()
		{
						goto __obf_state_57_default;
			__obf_state_57_1:
				states = new Dictionary<RenderEnvironmentContext, SkyboxState>();
				goto IL_0041;
			__obf_state_57_default:
				if (states == null)
				{
					goto __obf_state_57_1;
				}
				goto IL_0041;
			__obf_state_57_0:
				{
					return states;
				}
			IL_0041:
				goto __obf_state_57_0;


		}

		private unsafe void ReleaseState(RenderEnvironmentContext context)
		{
			int num = 1;
			SkyboxState value = default;
			int num2 = default;
			AmbientLightingState ambientLightingState3 = default;
			SkyboxShaderState skyboxShaderState2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					states.Remove(context);
					num = ((ActiveStates.Count <= 0) ? 5 : 4);
					break;
				case 4:
					num3 = ((ActiveStates[ExprUtility.Subtract((ActiveStates.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))] == value) ? 1 : 0);
					goto IL_00f1;
				case 5:
					num3 = 0;
					goto IL_00f1;
				case 0:
					if (!states.TryGetValue(context, out value))
					{
						return;
					}
					num = 3;
					break;
				default:
					if (states == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					{
						bool flag = (byte)num2 != 0;
						ActiveStates.Remove(value);
						List<SkyboxState>.Enumerator enumerator = ActiveStates.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0133:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0122;
										}
										num = 1;
										continue;
									}
									SkyboxState current = enumerator.Current;
									((GlobalLightingModule.SkyboxState)(current)).ReplacePreviousSkybox((Material)(((GlobalLightingModule.SkyboxState)(value)).AppliedSkybox), (Material)(((GlobalLightingModule.SkyboxState)(value)).PreviousSkybox));
									((GlobalLightingModule.SkyboxState)(current)).ReplacePreviousState((GlobalLightingModule.SkyboxState)(value), (GlobalLightingModule.SkyboxState)(((GlobalLightingModule.SkyboxState)(value)).PreviousState), (((GlobalLightingModule.SkyboxState)(value)).PreviousAmbient), (((GlobalLightingModule.SkyboxState)(value)).PreviousShader));
									goto IL_0133;
									continue;
									end_IL_0122:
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
						if (!flag)
						{
							return;
						}
						num = 12;
						while (true)
						{
							AmbientLightingState ambientLightingState;
							SkyboxShaderState skyboxShaderState;
							switch (num)
							{
							case 5:
								((RenderEnvironmentContext)(context)).SetSkybox((Material)(((GlobalLightingModule.SkyboxState)(value)).PreviousSkybox));
								((RenderEnvironmentContext)(context)).FlushAmbient();
								goto IL_0233;
							case 14:
								if (!((GlobalLightingModule.SkyboxState)(((GlobalLightingModule.SkyboxState)(value)).PreviousState)).HasAppliedShader)
								{
									goto IL_043c;
								}
								num = 15;
								break;
							case 10:
								if (!((GlobalLightingModule.SkyboxState)(((GlobalLightingModule.SkyboxState)(value)).PreviousState)).HasAppliedAmbient)
								{
									goto IL_027e;
								}
								num = 8;
								break;
							case 1:
								if (((GlobalLightingModule.SkyboxState)(value)).PreviousState != null)
								{
									num = 14;
									break;
								}
								goto IL_043c;
							case 11:
							{
								SkyboxShaderState skyboxShaderState4 = ((GlobalLightingModule.SkyboxState)(value)).AppliedShader;
								if (((GlobalLightingModule.SkyboxShaderState*)((nint)(&skyboxShaderState4)))->MatchesCurrent())
								{
									num = 1;
									break;
								}
								return;
							}
							case 3:
							{
								AmbientLightingState ambientLightingState4 = ambientLightingState3;
								((GlobalLightingModule.AmbientLightingState*)((nint)(&ambientLightingState4)))->Apply((RenderEnvironmentContext)(context));
								goto IL_034e;
							}
							case 8:
								ambientLightingState = ((GlobalLightingModule.SkyboxState)(((GlobalLightingModule.SkyboxState)(value)).PreviousState)).AppliedAmbient;
								goto IL_046c;
							case 13:
								if (((GlobalLightingModule.SkyboxState)(value)).HasAppliedShader)
								{
									num = 11;
									break;
								}
								return;
							case 7:
							{
								SkyboxShaderState skyboxShaderState3 = skyboxShaderState2;
								((GlobalLightingModule.SkyboxShaderState*)((nint)(&skyboxShaderState3)))->Apply((RenderEnvironmentContext)(context));
								return;
							}
							case 2:
							{
								AmbientLightingState ambientLightingState2 = ((GlobalLightingModule.SkyboxState)(value)).AppliedAmbient;
								if (((GlobalLightingModule.AmbientLightingState*)((nint)(&ambientLightingState2)))->MatchesCurrent())
								{
									num = 0;
									break;
								}
								goto IL_034e;
							}
							case 9:
								ambientLightingState = ((GlobalLightingModule.SkyboxState)(value)).PreviousAmbient;
								goto IL_046c;
							case 4:
								if (((GlobalLightingModule.SkyboxState)(value)).HasAppliedAmbient)
								{
									num = 2;
									break;
								}
								goto IL_034e;
							case 15:
								skyboxShaderState = ((GlobalLightingModule.SkyboxState)(((GlobalLightingModule.SkyboxState)(value)).PreviousState)).AppliedShader;
								goto IL_047a;
							case 0:
								if (((GlobalLightingModule.SkyboxState)(value)).PreviousState != null)
								{
									num = 10;
									break;
								}
								goto IL_027e;
							default:
								if ((UnityEngine.Object)(((GlobalLightingModule.SkyboxState)(value)).AppliedSkybox) == (UnityEngine.Object)(RenderSettings.skybox))
								{
									num = 5;
									break;
								}
								goto IL_0233;
							case 6:
								{
									skyboxShaderState = ((GlobalLightingModule.SkyboxState)(value)).PreviousShader;
									goto IL_047a;
								}
								IL_0233:
								num = 4;
								break;
								IL_047a:
								skyboxShaderState2 = skyboxShaderState;
								num = 7;
								break;
								IL_027e:
								num = 9;
								break;
								IL_046c:
								ambientLightingState3 = ambientLightingState;
								num = 3;
								break;
								IL_034e:
								num = 13;
								break;
								IL_043c:
								num = 6;
								break;
							}
						}
					}
					IL_00f1:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}
	}
}
