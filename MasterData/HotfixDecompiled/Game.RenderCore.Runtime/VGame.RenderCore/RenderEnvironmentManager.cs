namespace VGame.RenderCore
{
	[ExecuteAlways]
	public class RenderEnvironmentManager : VGameSceneComponentBase
	{
		[SerializeField]
		private RenderEnvironmentProfile profile;

		[SerializeField]
		private Camera targetCamera;

		[SerializeField]
		private Light mainLight;

		[SerializeField]
		private Volume globalVolume;

		[SerializeField]
		private bool logApply;

		private readonly List<RenderEnvironmentModule> enabledModules = new List<RenderEnvironmentModule>();

		private readonly List<RenderEnvironmentModule> appliedModules = new List<RenderEnvironmentModule>();

		private readonly List<RenderEnvironmentModule> clonedModules = new List<RenderEnvironmentModule>();

		private RenderEnvironmentContext context;

		public RenderEnvironmentProfile Profile => profile;

		public RenderEnvironmentContext Context => context;

		public override EVGameSceneComponentType ComponentType { get; } = (EVGameSceneComponentType)5;

		public override void Apply()
		{
			((RenderEnvironmentManager)(this)).ApplyProfile();
		}

		protected override void DisableAction()
		{
			((RenderEnvironmentManager)(this)).DisposeAppliedModules();
		}

		public void SetProfile(RenderEnvironmentProfile newProfile, bool applyImmediately = true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					profile = newProfile;
					if (applyImmediately)
					{
						break;
					}
					return;
				case 0:
					((RenderEnvironmentManager)(this)).ApplyProfile();
					return;
				}
				num = 0;
			}
		}

		public void ApplyProfile()
		{
			int num = 0;
			RenderEnvironmentModule renderEnvironmentModule = default;
			while (true)
			{
				switch (num)
				{
				default:
					((RenderEnvironmentManager)(this)).DisposeAppliedModules();
					num = ((UnityEngine.Object)(profile) == (UnityEngine.Object)(null) ? 1 : 3);
					break;
				case 1:
					if (logApply)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					UnityEngine.Debug.LogWarning(("RenderEnvironmentManager has no profile."), (UnityEngine.Object)(this));
					return;
				case 3:
				{
					context = ((RenderEnvironmentManager)(this)).BuildContext();
					RenderEnvironmentContext renderEnvironmentContext = context;
					((RenderEnvironmentProfile)(profile)).GetEnabledModules((List<RenderEnvironmentModule>)(enabledModules));
					List<RenderEnvironmentModule>.Enumerator enumerator = new List<RenderEnvironmentModule>(enabledModules).GetEnumerator();
					try
					{
						while (true)
						{
							IL_012c:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00c9;
									}
									num = 3;
									continue;
								default:
								{
									RenderEnvironmentModule current = enumerator.Current;
									renderEnvironmentModule = ((RenderEnvironmentManager)(this)).CreateRuntimeModule((RenderEnvironmentModule)(current));
									if (!(UnityEngine.Object)(renderEnvironmentModule) == (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									break;
								}
								case 2:
									if (((RenderEnvironmentManager)(this)).TryInitializeAndApply((RenderEnvironmentModule)(renderEnvironmentModule), (RenderEnvironmentContext)(renderEnvironmentContext)))
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									appliedModules.Add(renderEnvironmentModule);
									break;
								}
								goto IL_012c;
								continue;
								end_IL_00c9:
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
					num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							VGameSceneLightingSettings.FlushAmbient();
							if (logApply)
							{
								break;
							}
							return;
						case 0:
							UnityEngine.Debug.Log(($"Applied RenderEnvironment profile '{((UnityEngine.Object)(profile)).name}' with {appliedModules.Count} modules."), (UnityEngine.Object)(this));
							return;
						}
						num = 0;
					}
				}
				}
			}
		}

		public void DisposeAppliedModules()
		{
			switch (0)
			{
			default:
			{
				RenderEnvironmentContext renderEnvironmentContext = context;
				List<RenderEnvironmentModule> list = new List<RenderEnvironmentModule>(appliedModules);
				List<RenderEnvironmentModule> list2 = new List<RenderEnvironmentModule>(clonedModules);
				enabledModules.Clear();
				appliedModules.Clear();
				clonedModules.Clear();
				List<RenderEnvironmentModule>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					RenderEnvironmentModule current = default;
					while (true)
					{
						IL_009d:
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_006b;
								}
								num = 0;
								continue;
							case 2:
								((RenderEnvironmentManager)(this)).TryDisposeModule((RenderEnvironmentModule)(current), (RenderEnvironmentContext)(renderEnvironmentContext));
								break;
							default:
								current = enumerator.Current;
								if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								break;
							}
							goto IL_009d;
							continue;
							end_IL_006b:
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
				default:
				{
					enumerator = list2.GetEnumerator();
					int num;
					try
					{
						RenderEnvironmentModule current2 = default;
						while (true)
						{
							IL_0184:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(current2));
									break;
								case 4:
									UnityEngine.Object.Destroy((UnityEngine.Object)(current2));
									break;
								case 3:
									num = (Application.isPlaying ? 4 : 1);
									continue;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0129;
									}
									num = 2;
									continue;
								default:
									current2 = enumerator.Current;
									if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_0184;
								continue;
								end_IL_0129:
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
					num = 0;
										goto __obf_state_62_1;
					__obf_state_62_default:
						if (context == renderEnvironmentContext)
						{
							goto __obf_state_62_2;
						}
						goto IL_0221;
					__obf_state_62_2:
						context = null;
						goto IL_0221;
					__obf_state_62_1:
						{
							VGameSceneLightingSettings.FlushAmbient();
							return;
						}
					IL_0221:
						goto __obf_state_62_1;


				}
				}
			}
			}
		}

		private bool TryInitializeAndApply(RenderEnvironmentModule module, RenderEnvironmentContext moduleContext)
		{
			switch (0)
			{
			default:
			{
				bool flag = (byte)(0) != 0;
				try
				{
					switch (0)
					{
					default:
						((RenderEnvironmentModule)(module)).Initialize((RenderEnvironmentContext)(moduleContext));
						flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((RenderEnvironmentModule)(module)).Apply((RenderEnvironmentContext)(moduleContext));
						return (byte)(1) != 0;
					}
				}
				catch (Exception ex)
				{
										goto __obf_state_63_default;
					__obf_state_63_default:
						UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(module));
						if (flag)
						{
							goto __obf_state_63_1;
						}
						goto IL_0097;
					__obf_state_63_1:
						((RenderEnvironmentManager)(this)).TryDisposeModule((RenderEnvironmentModule)(module), (RenderEnvironmentContext)(moduleContext));
						goto IL_0097;
					__obf_state_63_2:
						{
							return (byte)(0) != 0;
						}
					IL_0097:
						goto __obf_state_63_2;


				}
			}
			}
		}

		private void TryDisposeModule(RenderEnvironmentModule module, RenderEnvironmentContext moduleContext)
		{
			try
			{
				switch (0)
				{
				}
				((RenderEnvironmentModule)(module)).Dispose((RenderEnvironmentContext)(moduleContext));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(module));
			}
		}

		private RenderEnvironmentContext BuildContext()
		{
			int num = 0;
			Camera camera2 = default;
			while (true)
			{
				Camera camera3;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(targetCamera) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					camera3 = targetCamera;
					goto IL_0053;
				case 2:
					camera3 = Camera.main;
					goto IL_0053;
				case 1:
					{
						Camera camera = camera2;
						return new RenderEnvironmentContext(this, profile, ((UnityEngine.Component)(this)).gameObject, ((UnityEngine.Component)(this)).transform, camera, mainLight, globalVolume);
					}
					IL_0053:
					camera2 = camera3;
					num = 1;
					break;
				}
			}
		}

		private RenderEnvironmentModule CreateRuntimeModule(RenderEnvironmentModule sourceModule)
		{
						goto __obf_state_64_default;
			__obf_state_64_2:
				if (!Application.isPlaying)
				{
					return sourceModule;
				}
				goto __obf_state_64_1;
			__obf_state_64_default:
				if ((UnityEngine.Object)(sourceModule) == (UnityEngine.Object)(null))
				{
					return null;
				}
				goto __obf_state_64_2;
			__obf_state_64_1:
				{
					RenderEnvironmentModule renderEnvironmentModule = UnityEngine.Object.Instantiate((RenderEnvironmentModule)(sourceModule));
					((UnityEngine.Object)(renderEnvironmentModule)).name = (string)(((UnityEngine.Object)(sourceModule)).name + " (Runtime)");
					clonedModules.Add(renderEnvironmentModule);
					return renderEnvironmentModule;
				}


		}
	}
}
