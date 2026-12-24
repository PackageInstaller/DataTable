namespace VGame.FunctionView
{
	[Event(SceneType.Process)]
	public class ClientEntryViewEvent : AAsyncEvent<Evt_ClientEntryView>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ALoader> <>9__4_0;

			internal ALoader <Run>b__4_0()
			{
				return new ResLoader();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadCommonRes>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Action<float> onProgress;

			private ALoader <loader>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 9 : 14);
					int num3 = default;
					string[] names = default;
					ETTask eTTask = default;
					string text = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num2 = ((num3 >= names.Length) ? 5 : 10);
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_00bb;
						case 3:
							num3 += 1;
							goto IL_016c;
						case 13:
							((ALoader)(<loader>5__2)).AddLoadTask((string)(text));
							goto IL_00db;
						case 0:
							((ALoader)(<loader>5__2)).AddLoadTask((string)(MouseTrack.prefabPath));
							names = Enum.GetNames(typeof(IconType));
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_016c;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 2:
							((ALoader)(<loader>5__2)).AddLoadTask((string)("Profile/AdaptiveLod_Android.asset"));
							eTTask = ((ETTask)(((ALoader)(<loader>5__2)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_009f;
						case 10:
							text = names[num3];
							if (text != "Skill")
							{
								num2 = 11;
								continue;
							}
							goto IL_00db;
						case 12:
							<loader>5__2 = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)("Common"), (((byte)(0))) != 0, (((byte)(0))) != 0);
							if (!((HashSet<string>)(((ALoader)(<loader>5__2)).ResCache)).Contains((string)("Profile/AdaptiveLod_Android.asset")))
							{
								num2 = 2;
								continue;
							}
							goto IL_00bb;
						case 11:
							if (text != "Character")
							{
								num2 = 13;
								continue;
							}
							goto IL_00db;
						case 7:
							PerformanceManager.Initialize();
							((ALoader)(<loader>5__2)).AddLoadTask((string)("Managers/PerformanceTools.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("Managers/RenderManager.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/LoadingAnimation/Prefabs/LoadingAnimationPanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/CommonLoading/Prefabs/CommonLoadingPanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/Subtitle/Prefabs/SubtitlePanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/LeftTopTips/Prefabs/LeftTopTipsPanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/LeftTopTips/Prefabs/DependentRes/CultivationInquiryCompleteTips.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/LeftTopTips/Prefabs/DependentRes/CultivationInquiryProgressTips.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/LeftTopTips/Prefabs/DependentRes/IconTextTips.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/OpinionEntry/Prefabs/OpinionEntryPanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/Opinion/Prefabs/OpinionPanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/CultivationDayEntry/Prefabs/CultivationDayEntryPanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/MessageBox/Prefabs/MessageBoxPanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/MiniLoading/Prefabs/MiniLoadingPanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("VGameUI/ScreenTransition/Prefabs/ScreenTransitionPanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("Lights/PointLight.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("Lights/SpotLight.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask<Shader>((string)("UI/UI-Effect.shader"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("Cameras/VCams.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("Cameras/VPrebattleCams.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("StShake.asset"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("StShakeSpell.asset"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("StShakeQuick.asset"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("StShakeBlock.asset"));
							((ALoader)(<loader>5__2)).AddLoadTask((string)("Common_AnimTransPlayableConfig"));
							if (UnityUtil.IsEditor)
							{
								num2 = 4;
								continue;
							}
							goto IL_0160;
						case 4:
							((ALoader)(<loader>5__2)).AddLoadTask((string)(CameraComponent.SettingPath));
							goto IL_0160;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (num != (1))
							{
								num2 = 12;
								continue;
							}
							num2 = 0;
							break;
						case 5:
							{
								ALoader aLoader = <loader>5__2;
								bool isEditor = UnityUtil.IsEditor;
								TraceRt.ViewEnter((ExprUtility.Multiply((1266883475), (-694612973))));
								BattleBootstrap.EnqueueBattleConfigLoads((ALoader)(aLoader), ((isEditor ? ((byte)1) : ((byte)0))) != 0);
								TraceRt.ViewExit();
								Dictionary<VolumeAssetPathType, string>.Enumerator enumerator = UIPostProcessComponent.VolumePathByType.GetEnumerator();
								try
								{
									while (true)
									{
										IL_05bd:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0574;
												}
												num2 = 0;
												continue;
											}
											KeyValuePair<VolumeAssetPathType, string> current = enumerator.Current;
											((ALoader)(<loader>5__2)).AddLoadTask((string)(current.Value));
											goto IL_05bd;
											continue;
											end_IL_0574:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_05e0;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_05e0:
										num2 = 1;
									}
								}
								switch (0)
								{
								}
								Dictionary<VolumePrefabAssetPathType, string>.Enumerator enumerator2 = UIPostProcessComponent.VolumePrefabPathByType.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0662:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_0644;
												}
												num2 = 0;
												continue;
											}
											KeyValuePair<VolumePrefabAssetPathType, string> current2 = enumerator2.Current;
											((ALoader)(<loader>5__2)).AddLoadTask((string)(current2.Value));
											goto IL_0662;
											continue;
											end_IL_0644:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												goto IL_06d5;
											}
											break;
										case 0:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_06d5:
										num2 = 0;
									}
								}
								num2 = 1;
								break;
							}
							IL_009f:
							num2 = 1;
							continue;
							IL_00db:
							num2 = 3;
							continue;
							IL_0160:
							num2 = 0;
							continue;
							IL_016c:
							num2 = 8;
							continue;
							IL_00bb:
							num2 = 7;
							continue;
						}
						break;
					}
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_076b;
						default:
							eTTask = ((ETTask)(((ALoader)(<loader>5__2)).StartLoadTaskAsync((Action<float>)(onProgress)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_076b;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_076b:
							num2 = 2;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<loader>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<loader>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadResourceMapping>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Action<float> onProgress;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ff;
						default:
						{
							Action<float> action = onProgress;
							TraceRt.ViewEnter((466420010));
							ETTask eTTask2 = BattleBootstrap.LoadResourceMappingAsync((Action<float>)(action));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ff;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ff:
							num2 = 1;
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
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreLoadResource>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0140;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ALoader aLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)("Common"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
							((ALoader)(aLoader)).AddLoadTask((string)(PerformancePlatformConfig.ResoucePath));
							((ALoader)(aLoader)).AddLoadTask((string)("Profile/AdaptiveLod_Android.asset"));
							((ALoader)(aLoader)).AddLoadTask((string)(CustomSettingMetaConfig.ResoucePath));
							((ALoader)(aLoader)).AddLoadTask((string)("VGameUI/MapLoading/Prefabs/MapLoadingPanel.prefab"));
							eTTask = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0140;
						}
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0140:
							num2 = 2;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ClientEntryViewEvent <>4__this;

			private ShaderPreLoader <shaderPreLoader>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ClientEntryViewEvent CS$<>8__locals12 = <>4__this;
				try
				{
					int num2 = num switch
					{
						6 => 22, 
						5 => 18, 
						0 => 0, 
						8 => 16, 
						9 => 25, 
						1 => 24, 
						4 => 34, 
						2 => 20, 
						7 => 8, 
						3 => 4, 
						_ => 27, 
					};
					Func<ALoader> createFunc = default;
					LoaderComponent loaderComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						LoaderComponent loaderComponent2;
						Func<ALoader> func;
						switch (num2)
						{
						default:
							ClientEntryViewEvent.WarmedBeforeCommon = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							MonoUtil.SetGcFixDisappearingLinkRace((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							ET.Game.AddSingleton<ConfigComponent>();
							loaderComponent2 = ET.Game.AddSingleton<LoaderComponent>();
							func = <>c.<>9__4_0;
							if (func == null)
							{
								createFunc = func;
								loaderComponent = loaderComponent2;
								num2 = 9;
								continue;
							}
							goto IL_0d65;
						case 25:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0328;
						case 34:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b8;
						case 11:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 26:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = ((ETTask)(((VGameUIFontRegistry)(ET.Game.AddSingleton<VGameUIFontRegistry>())).PreloadAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_027a;
						case 28:
							((ShaderPreLoader)(<shaderPreLoader>5__2)).SetCachedBootUnits((List<string>)(SceneChangeLoadBootEvent.CollectBootWarmupUnits((ShaderPreLoader.CachedBootScope)((int)((ShaderPreLoader)(<shaderPreLoader>5__2)).ActiveCachedBootScope))));
							goto IL_078c;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0cc5;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((ClientEntryViewEvent)(CS$<>8__locals12)).LoadCommonRes((Action<float>)((Action<float>)((float progress) =>
							{
								((ClientEntryViewEvent)(CS$<>8__locals12)).UpdateLoadingProgress((-950000248 + progress * 1831191875));
							}))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_06b0;
						case 32:
						{
							((ETTask)(eTTask)).GetResult();
							DeviceProfileManager.SetConfigProvider((IDeviceProfileConfigProvider)(new CfgDeviceProfileConfigProvider()));
							((VGameAudioManager)(VGameAudioManager.Instance)).InitAuido();
							ResourceMappingData.TYPE_DEF.Add(2, typeof(EffectInfo));
							ItemTagLogicLoader.Init();
							UIController.Init();
							GMBridge.TryInitialize();
							bool gMEnable = Index.Define.GMEnable;
							TraceRt.ViewDirect((0x659788A6 ^ 1868265819));
							BattleRecordPersistent.AutoSave = gMEnable;
							Scene scene = ((Root)(ET.Singleton<Root>.Instance)).Scene;
							int num3 = 0;
							TraceRt.ViewEnter((82318629));
							((Entity)(scene)).AddComponent<GlobalComponent>((((byte)num3)) != 0);
							TraceRt.ViewExit();
							ET.Game.AddSingleton<EffectSystem>();
							int num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							TraceRt.ViewEnter((0x61745AFE ^ 1905010571));
							Scene scene2 = SceneFactory.CreateClientScene((num4), (string)("Game"));
							TraceRt.ViewExit();
							int num5 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((172488583));
							((Entity)(scene2)).AddComponent<PlayerComponent>((((byte)num5)) != 0);
							TraceRt.ViewExit();
							int num6 = 0;
							TraceRt.ViewEnter((111676350));
							((Entity)(scene2)).AddComponent<NewbieGuideComponent>((((byte)num6)) != 0);
							TraceRt.ViewExit();
							int num7 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((99079472));
							SystemDomainComponent systemDomainComponent = ((Entity)(scene2)).AddComponent<SystemDomainComponent>((((byte)num7)) != 0);
							TraceRt.ViewExit();
							((SystemDomainComponent)(systemDomainComponent)).RegisterSystemDomain();
							int num8 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((0x33422236 ^ 634256603));
							((Entity)(scene2)).AddComponent<NetworkComponent>((((byte)num8)) != 0);
							TraceRt.ViewExit();
							int num9 = 0;
							TraceRt.ViewEnter((ExprUtility.Add((-833814529), (950343901))));
							((Entity)(scene2)).AddComponent<DirSession>((((byte)num9)) != 0);
							TraceRt.ViewExit();
							int num10 = 0;
							TraceRt.ViewEnter((492549695));
							((Entity)(scene2)).AddComponent<ZoneSession>((((byte)num10)) != 0);
							TraceRt.ViewExit();
							int num11 = 0;
							TraceRt.ViewEnter((224599841));
							((Entity)(scene2)).AddComponent<ConnectorComponent>((((byte)num11)) != 0);
							TraceRt.ViewExit();
							int num12 = 0;
							TraceRt.ViewEnter((80645102));
							((Entity)(scene2)).AddComponent<NetTransportComponent>((((byte)num12)) != 0);
							TraceRt.ViewExit();
							eTTask = ((ETTask)(((ClientEntryViewEvent)(CS$<>8__locals12)).PreLoadResource())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 33;
								continue;
							}
							goto IL_0262;
						}
						case 23:
							((ETTask)(eTTask)).GetResult();
							new CfgManager();
							<shaderPreLoader>5__2 = SingletonMono<ShaderPreLoader>.Instance;
							if (((ShaderPreLoader)(<shaderPreLoader>5__2)).HasCachedBootWarmup)
							{
								num2 = 28;
								continue;
							}
							goto IL_078c;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027a;
						case 21:
							num = (<>1__state = 8);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							num = (<>1__state = 7);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
							((ETTask)(eTTask)).GetResult();
							ClientBridge.NotifyMapLoadingPanelOpened();
							eTTask = ((ETTask)(ETTaskWaitUntil.WaitUntil((Func<bool>)(new Func<bool>(new PatchUiReleaseWait().IsDone)), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0152;
						case 9:
							loaderComponent2 = loaderComponent;
							func = (<>c.<>9__4_0 = () => new ResLoader());
							goto IL_0d65;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0aba;
						case 30:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("MapLoadingPanel"), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 26;
								continue;
							}
							goto IL_01b8;
						case 15:
							((ETTask)(eTTask)).GetResult();
							GC.Collect();
							eTTask = ((AsyncOperation)(Resources.UnloadUnusedAssets())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0d18;
						case 17:
							num = (<>1__state = 6);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 33:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 29:
							loaderComponent.CreateFunc = createFunc;
							ResLoader.Prepare((4000));
							AssetCacheInitialization.Initialize((Action<object>)(new Action<object>(ResManager.Release)));
							ET.Game.AddSingleton<LoaderManageComponent>();
							ET.Game.AddSingleton<LowMemoryHandler>();
							((ShaderPreLoader)(SingletonMono<ShaderPreLoader>.Instance)).StartCachedBootWarmup();
							RuntimeHelpers.RunClassConstructor(typeof(Slate.AnimatedParameter).TypeHandle);
							ET.Game.AddSingleton<CutsceneCache>();
							ET.Game.AddSingleton<ProgressService>();
							((ProgressService)(ET.Singleton<ProgressService>.Instance)).Sink = (IProgress<float>)(new ProgressSink());
							((ProgressService)(ET.Singleton<ProgressService>.Instance)).FlowResolver = (Func<SceneSwitchContext, ProgressSegmentDef[]>)(new Func<SceneSwitchContext, ProgressSegmentDef[]>(ProgressResolver.Resolve));
							((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).ReleaseAll();
							eTTask = ((ETTask)(CfgManager.LoadAll())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0aba;
						case 10:
							((ETTask)(eTTask)).GetResult();
							((ClientEntryViewEvent)(CS$<>8__locals12)).UpdateLoadingTipText((string)("加载中"));
							((ClientEntryViewEvent)(CS$<>8__locals12)).UpdateLoadingProgress((1555229842));
							eTTask = ((ETTask)(((ClientEntryViewEvent)(CS$<>8__locals12)).LoadResourceMapping((Action<float>)((Action<float>)((float progress) =>
							{
								((ClientEntryViewEvent)(CS$<>8__locals12)).UpdateLoadingProgress((1555229842 + progress * 1657413863));
							}))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0cc5;
						case 24:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0d18;
						case 7:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 22:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0334;
						case 18:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0152;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0262;
						case 6:
							num = (<>1__state = 9);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 31:
							((ETTask)(eTTask)).GetResult();
							((ClientEntryViewEvent)(CS$<>8__locals12)).UpdateLoadingProgress((1674237483));
							((ClientEntryViewEvent)(CS$<>8__locals12)).CreateManagerInstance((string)("Managers/PerformanceTools.prefab"), (string)("PerformanceTools"));
							ResolutionModule.RegisterHooks();
							((ClientEntryViewEvent)(CS$<>8__locals12)).CreateManagerInstance((string)("Managers/RenderManager.prefab"), (string)("RenderManager"));
							((AnimStreamMgr)(AnimStreamMgr.Instance)).Init();
							((ClientEntryViewEvent)(CS$<>8__locals12)).UpdateLoadingProgress((-1032117084));
							((DeviceProfileManager)(DeviceProfileManager.Instance)).OnDeviceGradeChange((-1));
							UwaManager.AutoStartupUWA();
							eTTask = ((ETTask)(PrefabSerializeManager.InitGameObjectCache())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0328;
						case 19:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(ClientEntryViewEvent.WarmupShadersBeforeCommon((ShaderPreLoader)(<shaderPreLoader>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_0334;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_06b0;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								((ClientEntryViewEvent)(CS$<>8__locals12)).UpdateLoadingProgress((1908845755));
								break;
							}
							IL_0d65:
							createFunc = func;
							loaderComponent = loaderComponent2;
							num2 = 29;
							continue;
							IL_0334:
							num2 = 10;
							continue;
							IL_027a:
							num2 = 32;
							continue;
							IL_0d18:
							num2 = 23;
							continue;
							IL_0aba:
							num2 = 15;
							continue;
							IL_01b8:
							num2 = 12;
							continue;
							IL_0152:
							num2 = 19;
							continue;
							IL_0328:
							num2 = 5;
							continue;
							IL_0262:
							num2 = 30;
							continue;
							IL_06b0:
							num2 = 31;
							continue;
							IL_0cc5:
							num2 = 13;
							continue;
							IL_078c:
							num2 = 1;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<shaderPreLoader>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<shaderPreLoader>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WarmupShadersBeforeCommon>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShaderPreLoader preloader;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						1 => 2, 
						0 => 3, 
						2 => 4, 
						_ => 5, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							((DeviceProfileManager)(DeviceProfileManager.Instance)).InitShaderWarmupLevel();
							goto IL_01d6;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01cb;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0084;
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = ((ETTask)(SceneChangeLoadBootEvent.RunBootWarmup((ShaderPreLoader)(preloader)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0213;
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0213;
						case 7:
							if (SceneChangeLoadBootEvent.ShouldWarmupBeforeCommon((ShaderPreLoader)(preloader)))
							{
								num2 = 12;
								continue;
							}
							break;
						default:
							if (!((ShaderPreLoader)(preloader)).HasCachedBootWarmup)
							{
								num2 = 7;
								continue;
							}
							goto IL_01d6;
						case 9:
							((ETTask)(eTTask)).GetResult();
							ClientEntryViewEvent.WarmedBeforeCommon = (((byte)(1))) != 0;
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0084;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((AsyncOperation)(Resources.UnloadUnusedAssets())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01cb;
						case 11:
							{
								((ETTask)(eTTask)).GetResult();
								ShaderPreLoader.InvalidateWarmedVariants((string)("启动预热后、Common 加载前"));
								break;
							}
							IL_0084:
							num2 = 1;
							continue;
							IL_01cb:
							num2 = 11;
							continue;
							IL_01d6:
							num2 = 0;
							continue;
							IL_0213:
							num2 = 9;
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
				<>1__state = -2;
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

		internal static bool WarmedBeforeCommon { get; private set; }

		[AsyncStateMachine(typeof(<Run>d__4))]
		protected unsafe override ETTask Run(Scene scene, Evt_ClientEntryView args)
		{
			<Run>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ClientEntryViewEvent.<Run>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WarmupShadersBeforeCommon>d__5))]
		private unsafe static ETTask WarmupShadersBeforeCommon(ShaderPreLoader preloader)
		{
			<WarmupShadersBeforeCommon>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.preloader = preloader;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ClientEntryViewEvent.<WarmupShadersBeforeCommon>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[RuntimeInitializeOnLoadMethod]
		public static void InitOnLoad()
		{
			DeviceProfileManager.SetConfigProvider((IDeviceProfileConfigProvider)(new CfgDeviceProfileConfigProvider()));
			((DeviceProfileManager)(DeviceProfileManager.Instance)).InitShaderWarmupLevel();
		}

		public void CreateManagerInstance(string resPath, string resName)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(resPath))));
			((UnityEngine.Object)(gameObject)).name = (string)(resName);
			UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
		}

		[AsyncStateMachine(typeof(<PreLoadResource>d__8))]
		public unsafe ETTask PreLoadResource()
		{
			<PreLoadResource>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ClientEntryViewEvent.<PreLoadResource>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadResourceMapping>d__9))]
		public unsafe ETTask LoadResourceMapping(Action<float> onProgress = null)
		{
			<LoadResourceMapping>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.onProgress = onProgress;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ClientEntryViewEvent.<LoadResourceMapping>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadCommonRes>d__10))]
		public unsafe ETTask LoadCommonRes(Action<float> onProgress = null)
		{
			<LoadCommonRes>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.onProgress = onProgress;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ClientEntryViewEvent.<LoadCommonRes>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateLoadingProgress(float percent)
		{
			float num = (float)Math.Round(percent, 2);
			num = Mathf.Clamp01((num));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_LoadingProgress
			{
				Percent = num
			}));
		}

		private void UpdateLoadingTipText(string tipText)
		{
			if (YIUIComponent.Instance == null)
			{
				return;
			}
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = ((Entity)(YIUIComponent.Instance)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent != null)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new Evt_LoadingTipText
					{
						TipText = tipText
					}));
					return;
				}
				num = 1;
			}
		}
	}
}
