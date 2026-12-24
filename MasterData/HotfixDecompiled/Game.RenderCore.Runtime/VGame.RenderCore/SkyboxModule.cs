namespace VGame.RenderCore
{
	[CreateAssetMenu(fileName = "SkyboxModule", menuName = "VGame/Render Environment/Modules/Skybox Module")]
	public class SkyboxModule : RenderEnvironmentModule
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
				return ((SkyboxModule.SkyboxShaderState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((SkyboxModule.SkyboxShaderState.Capture()));
			}

			public bool Equals(SkyboxShaderState other)
			{
								goto __obf_state_59_default;
				__obf_state_59_4:
					if (Mathf.Approximately((ExposureMultiplier), (other.ExposureMultiplier)))
					{
						goto __obf_state_59_0;
					}
					goto IL_008f;
				__obf_state_59_0:
					if (Mathf.Approximately((RotationOffset), (other.RotationOffset)))
					{
						goto __obf_state_59_3;
					}
					goto IL_008f;
				__obf_state_59_3:
					return (Tint) == (other.Tint);
				__obf_state_59_default:
					if (Mathf.Approximately((Enabled), (other.Enabled)))
					{
						goto __obf_state_59_4;
					}
					goto IL_008f;
				__obf_state_59_2:
					{
						return (byte)(0) != 0;
					}
				IL_008f:
					goto __obf_state_59_2;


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
				return ((SkyboxModule.AmbientLightingState*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Equals((SkyboxModule.AmbientLightingState.Capture()));
			}

			public bool Equals(AmbientLightingState other)
			{
								goto __obf_state_60_default;
				__obf_state_60_4:
					if ((SkyColor) == (other.SkyColor))
					{
						goto __obf_state_60_1;
					}
					goto IL_00c9;
				__obf_state_60_default:
					if (Mode == other.Mode)
					{
						goto __obf_state_60_0;
					}
					goto IL_00c9;
				__obf_state_60_2:
					return (GroundColor) == (other.GroundColor);
				__obf_state_60_0:
					if ((AmbientLight) == (other.AmbientLight))
					{
						goto __obf_state_60_4;
					}
					goto IL_00c9;
				__obf_state_60_1:
					if ((EquatorColor) == (other.EquatorColor))
					{
						goto __obf_state_60_2;
					}
					goto IL_00c9;
				__obf_state_60_3:
					{
						return (byte)(0) != 0;
					}
				IL_00c9:
					goto __obf_state_60_3;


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
				((SkyboxModule.SkyboxState)(this)).PreviousSkybox = (Material)(previousSkybox);
				((SkyboxModule.SkyboxState)(this)).PreviousAmbient = (previousAmbient);
				((SkyboxModule.SkyboxState)(this)).PreviousShader = (previousShader);
				((SkyboxModule.SkyboxState)(this)).PreviousState = (SkyboxModule.SkyboxState)(previousState);
			}

			public void SetAppliedAmbient(AmbientLightingState appliedAmbient)
			{
				((SkyboxModule.SkyboxState)(this)).AppliedAmbient = (appliedAmbient);
				((SkyboxModule.SkyboxState)(this)).HasAppliedAmbient = (((byte)(1))) != 0;
			}

			public void SetAppliedShader(SkyboxShaderState appliedShader)
			{
				((SkyboxModule.SkyboxState)(this)).AppliedShader = (appliedShader);
				((SkyboxModule.SkyboxState)(this)).HasAppliedShader = (((byte)(1))) != 0;
			}

			public void ReplacePreviousSkybox(Material currentPrevious, Material replacement)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((object)((SkyboxModule.SkyboxState)(this)).PreviousSkybox == currentPrevious)
						{
							break;
						}
						return;
					case 0:
						((SkyboxModule.SkyboxState)(this)).PreviousSkybox = (Material)(replacement);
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
						((SkyboxModule.SkyboxState)(skyboxState8)).PreviousAmbient = (ambientLightingState2);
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
						if (!((SkyboxModule.SkyboxState)(replacement)).HasAppliedAmbient)
						{
							goto IL_00f6;
						}
						skyboxState6 = skyboxState7;
						num = 4;
						break;
					case 4:
						skyboxState5 = skyboxState6;
						ambientLightingState = ((SkyboxModule.SkyboxState)(replacement)).AppliedAmbient;
						goto IL_010e;
					default:
						if (((SkyboxModule.SkyboxState)(this)).PreviousState == currentPrevious)
						{
							num = 7;
							break;
						}
						return;
					case 7:
						((SkyboxModule.SkyboxState)(this)).PreviousState = (SkyboxModule.SkyboxState)(replacement);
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
						if (!((SkyboxModule.SkyboxState)(replacement)).HasAppliedShader)
						{
							goto IL_0128;
						}
						skyboxState2 = skyboxState4;
						num = 0;
						break;
					case 3:
						((SkyboxModule.SkyboxState)(skyboxState3)).PreviousShader = (skyboxShaderState2);
						return;
					case 0:
						{
							skyboxState = skyboxState2;
							skyboxShaderState = ((SkyboxModule.SkyboxState)(replacement)).AppliedShader;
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

		private Dictionary<RenderEnvironmentContext, SkyboxState> states;

		public unsafe override void Apply(RenderEnvironmentContext context)
		{
			int num = ((context != null) ? 6 : 9);
			SkyboxState skyboxState2 = default;
			AmbientLightingState ambientLightingState = default;
			object obj2 = default;
			Material material = default;
			Material material3 = default;
			SkyboxShaderState skyboxShaderState = default;
			while (true)
			{
				object obj3;
				Material material2;
				switch (num)
				{
				default:
					UnityEngine.Debug.LogWarning(("SkyboxModule cannot apply without a RenderEnvironmentContext."), (UnityEngine.Object)(this));
					return;
				case 8:
				{
					AmbientLightingState ambientLightingState2 = ((SkyboxModule.SkyboxState)(skyboxState2)).AppliedAmbient;
					if (((SkyboxModule.AmbientLightingState*)((nint)(&ambientLightingState2)))->Equals((ambientLightingState)))
					{
						num = 0;
						break;
					}
					goto IL_0041;
				}
				case 3:
					skyboxState2 = (SkyboxState)obj2;
					if (skyboxState2 != null)
					{
						num = 5;
						break;
					}
					goto IL_0041;
				case 4:
					material = material3;
					if (ActiveStates.Count > 0)
					{
						num = 7;
						break;
					}
					obj3 = null;
					goto IL_01f3;
				case 6:
					((SkyboxModule)(this)).ReleaseState((RenderEnvironmentContext)(context));
					ambientLightingState = SkyboxModule.AmbientLightingState.Capture();
					skyboxShaderState = SkyboxModule.SkyboxShaderState.Capture();
					if (!(UnityEngine.Object)(skyboxMaterial) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					material2 = skyboxMaterial;
					goto IL_01e5;
				case 7:
					obj3 = ActiveStates[ExprUtility.Subtract((ActiveStates.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))];
					goto IL_01f3;
				case 1:
				{
					SkyboxShaderState skyboxShaderState2 = ((SkyboxModule.SkyboxState)(skyboxState2)).AppliedShader;
					if (!((SkyboxModule.SkyboxShaderState*)((nint)(&skyboxShaderState2)))->Equals((skyboxShaderState)))
					{
						goto IL_0041;
					}
					goto IL_00c8;
				}
				case 0:
					if (((SkyboxModule.SkyboxState)(skyboxState2)).HasAppliedShader)
					{
						num = 1;
						break;
					}
					goto IL_0041;
				case 10:
					material2 = RenderSettings.skybox;
					goto IL_01e5;
				case 5:
					if (((SkyboxModule.SkyboxState)(skyboxState2)).HasAppliedAmbient)
					{
						num = 8;
						break;
					}
					goto IL_0041;
				case 2:
					{
						SkyboxState skyboxState = new SkyboxState(material, RenderSettings.skybox, ambientLightingState, skyboxShaderState, skyboxState2);
						((SkyboxModule)(this)).GetStates().Add(context, skyboxState);
						ActiveStates.Add(skyboxState);
						try
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
									((RenderEnvironmentContext)(context)).SetSkybox((Material)(material));
									goto IL_02a0;
								default:
									num = ((!(UnityEngine.Object)(material) == (UnityEngine.Object)(null)) ? 2 : 1);
									break;
								case 1:
									UnityEngine.Debug.LogWarning(("SkyboxModule has no configured or current skybox material; ambient lighting will still be applied."), (UnityEngine.Object)(this));
									goto IL_02a0;
								case 0:
									{
										((SkyboxModule)(this)).ApplyAmbientLighting((RenderEnvironmentContext)(context));
										((SkyboxModule.SkyboxState)(skyboxState)).SetAppliedAmbient((SkyboxModule.AmbientLightingState.Capture()));
										((SkyboxModule)(this)).ApplySkyboxShaderGlobals((RenderEnvironmentContext)(context));
										((SkyboxModule.SkyboxState)(skyboxState)).SetAppliedShader((SkyboxModule.SkyboxShaderState.Capture()));
										return;
									}
									IL_02a0:
									num = 0;
									break;
								}
							}
						}
						catch
						{
							switch (0)
							{
							default:
								((SkyboxModule)(this)).ReleaseState((RenderEnvironmentContext)(context));
								throw;
							}
						}
					}
					IL_0041:
					skyboxState2 = null;
					goto IL_00c8;
					IL_00c8:
					num = 2;
					break;
					IL_01e5:
					material3 = material2;
					num = 4;
					break;
					IL_01f3:
					obj2 = obj3;
					num = 3;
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
				default:
					if (this.ambientMode == SkyboxAmbientMode.Skybox)
					{
						num = 1;
						break;
					}
					num3 = 3;
					goto IL_0048;
				case 1:
					num3 = 0;
					goto IL_0048;
				case 0:
					{
						AmbientMode ambientMode = (AmbientMode)num2;
						((RenderEnvironmentContext)(context)).SetAmbientMode((AmbientMode)((int)ambientMode));
						((RenderEnvironmentContext)(context)).SetAmbientLight((ambientColor));
						return;
					}
					IL_0048:
					num2 = num3;
					num = 0;
					break;
				}
			}
		}

		private void ApplySkyboxShaderGlobals(RenderEnvironmentContext context)
		{
			float num = Mathf.Clamp((exposureMultiplier), (1913848805), (-2021744766)) / 1671585825;
			float num2 = Mathf.Clamp((rotationOffset), (1913848805), (1151386240));
			((RenderEnvironmentContext)(context)).SetGlobalFloat((ModuleEnabledId), (1908845755));
			((RenderEnvironmentContext)(context)).SetGlobalFloat((ModuleExposureId), (num));
			((RenderEnvironmentContext)(context)).SetGlobalFloat((ModuleRotationId), (num2));
			((RenderEnvironmentContext)(context)).SetGlobalColor((ModuleTintId), (ambientColor));
		}

		public override void Modify(RenderEnvironmentModule module)
		{
			int num = 0;
			SkyboxModule skyboxModule = default;
			while (true)
			{
				switch (num)
				{
				default:
					skyboxModule = module as SkyboxModule;
					if ((UnityEngine.Object)(skyboxModule) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					skyboxMaterial = skyboxModule.skyboxMaterial;
					exposureMultiplier = skyboxModule.exposureMultiplier;
					rotationOffset = skyboxModule.rotationOffset;
					ambientMode = skyboxModule.ambientMode;
					ambientColor = skyboxModule.ambientColor;
					return;
				}
				num = 1;
			}
		}

		public override void Dispose(RenderEnvironmentContext context)
		{
			if (context != null)
			{
				switch (0)
				{
				}
				((SkyboxModule)(this)).ReleaseState((RenderEnvironmentContext)(context));
			}
		}

		private Dictionary<RenderEnvironmentContext, SkyboxState> GetStates()
		{
						goto __obf_state_61_default;
			__obf_state_61_0:
				states = new Dictionary<RenderEnvironmentContext, SkyboxState>();
				goto IL_0037;
			__obf_state_61_default:
				if (states == null)
				{
					goto __obf_state_61_0;
				}
				goto IL_0037;
			__obf_state_61_1:
				{
					return states;
				}
			IL_0037:
				goto __obf_state_61_1;


		}

		private unsafe void ReleaseState(RenderEnvironmentContext context)
		{
			int num = 4;
			SkyboxState value = default;
			int num2 = default;
			SkyboxShaderState skyboxShaderState2 = default;
			AmbientLightingState ambientLightingState3 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = ((ActiveStates[ActiveStates.Count - (1)] == value) ? 1 : 0);
					goto IL_00e8;
				default:
					if (states == null)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e8;
				case 2:
					states.Remove(context);
					num = ((ActiveStates.Count <= 0) ? 0 : 1);
					break;
				case 3:
					if (!states.TryGetValue(context, out value))
					{
						return;
					}
					num = 2;
					break;
				case 5:
					{
						bool flag = (byte)num2 != 0;
						ActiveStates.Remove(value);
						List<SkyboxState>.Enumerator enumerator = ActiveStates.GetEnumerator();
						try
						{
							while (true)
							{
								IL_018e:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_011c;
										}
										num = 0;
										continue;
									}
									SkyboxState current = enumerator.Current;
									((SkyboxModule.SkyboxState)(current)).ReplacePreviousSkybox((Material)(((SkyboxModule.SkyboxState)(value)).AppliedSkybox), (Material)(((SkyboxModule.SkyboxState)(value)).PreviousSkybox));
									((SkyboxModule.SkyboxState)(current)).ReplacePreviousState((SkyboxModule.SkyboxState)(value), (SkyboxModule.SkyboxState)(((SkyboxModule.SkyboxState)(value)).PreviousState), (((SkyboxModule.SkyboxState)(value)).PreviousAmbient), (((SkyboxModule.SkyboxState)(value)).PreviousShader));
									goto IL_018e;
									continue;
									end_IL_011c:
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
						num = 2;
						while (true)
						{
							AmbientLightingState ambientLightingState;
							SkyboxShaderState skyboxShaderState3;
							switch (num)
							{
							case 5:
							{
								SkyboxShaderState skyboxShaderState4 = ((SkyboxModule.SkyboxState)(value)).AppliedShader;
								if (((SkyboxModule.SkyboxShaderState*)((nint)(&skyboxShaderState4)))->MatchesCurrent())
								{
									num = 4;
									break;
								}
								return;
							}
							case 6:
								ambientLightingState = ((SkyboxModule.SkyboxState)(((SkyboxModule.SkyboxState)(value)).PreviousState)).AppliedAmbient;
								goto IL_0464;
							case 14:
								skyboxShaderState3 = ((SkyboxModule.SkyboxState)(((SkyboxModule.SkyboxState)(value)).PreviousState)).AppliedShader;
								goto IL_0472;
							case 7:
								((RenderEnvironmentContext)(context)).SetSkybox((Material)(((SkyboxModule.SkyboxState)(value)).PreviousSkybox));
								goto IL_031b;
							case 3:
								ambientLightingState = ((SkyboxModule.SkyboxState)(value)).PreviousAmbient;
								goto IL_0464;
							case 10:
								skyboxShaderState3 = ((SkyboxModule.SkyboxState)(value)).PreviousShader;
								goto IL_0472;
							case 9:
								if (!((SkyboxModule.SkyboxState)(((SkyboxModule.SkyboxState)(value)).PreviousState)).HasAppliedAmbient)
								{
									goto IL_0440;
								}
								num = 6;
								break;
							case 4:
								if (((SkyboxModule.SkyboxState)(value)).PreviousState != null)
								{
									num = 8;
									break;
								}
								goto IL_0354;
							case 0:
								if (((SkyboxModule.SkyboxState)(value)).HasAppliedShader)
								{
									num = 5;
									break;
								}
								return;
							case 13:
								if (((SkyboxModule.SkyboxState)(value)).PreviousState != null)
								{
									num = 9;
									break;
								}
								goto IL_0440;
							case 11:
							{
								AmbientLightingState ambientLightingState4 = ((SkyboxModule.SkyboxState)(value)).AppliedAmbient;
								if (((SkyboxModule.AmbientLightingState*)((nint)(&ambientLightingState4)))->MatchesCurrent())
								{
									num = 13;
									break;
								}
								goto IL_0458;
							}
							case 8:
								if (((SkyboxModule.SkyboxState)(((SkyboxModule.SkyboxState)(value)).PreviousState)).HasAppliedShader)
								{
									num = 14;
									break;
								}
								goto IL_0354;
							case 15:
							{
								SkyboxShaderState skyboxShaderState = skyboxShaderState2;
								((SkyboxModule.SkyboxShaderState*)((nint)(&skyboxShaderState)))->Apply((RenderEnvironmentContext)(context));
								return;
							}
							case 1:
								if (((SkyboxModule.SkyboxState)(value)).HasAppliedAmbient)
								{
									num = 11;
									break;
								}
								goto IL_0458;
							case 12:
							{
								AmbientLightingState ambientLightingState2 = ambientLightingState3;
								((SkyboxModule.AmbientLightingState*)((nint)(&ambientLightingState2)))->Apply((RenderEnvironmentContext)(context));
								goto IL_0458;
							}
							default:
								{
									if ((UnityEngine.Object)(((SkyboxModule.SkyboxState)(value)).AppliedSkybox) == (UnityEngine.Object)(RenderSettings.skybox))
									{
										num = 7;
										break;
									}
									goto IL_031b;
								}
								IL_031b:
								num = 1;
								break;
								IL_0458:
								num = 0;
								break;
								IL_0472:
								skyboxShaderState2 = skyboxShaderState3;
								num = 15;
								break;
								IL_0464:
								ambientLightingState3 = ambientLightingState;
								num = 12;
								break;
								IL_0354:
								num = 10;
								break;
								IL_0440:
								num = 3;
								break;
							}
						}
					}
					IL_00e8:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}
	}
}
