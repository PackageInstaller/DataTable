namespace Slate
{
	[Name("后处理/后处理模板")]
	public class CPostProcessTemplateClip : DirectorActionClip, ICutscenePreload, IPrepareAbleClip
	{
		[Serializable]
		public struct ConditionedPostProcessItem
		{
			[Serializable]
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9 = new <>c();

				public static Func<CEditorPostprocessTemplateTable, ValueDropdownItem> <>9__3_0;

				internal ValueDropdownItem <PostprocessConfig>b__3_0(CEditorPostprocessTemplateTable x)
				{
					return new ValueDropdownItem($"{((CEditorPostprocessTemplateTable)(x)).ID}-{((CEditorPostprocessTemplateTable)(x)).Detail}", ((CEditorPostprocessTemplateTable)(x)).ID);
				}
			}

			public EWeatherType weatherType;

			public EScheduleMomentType scheduleMomentType;

			public int templateId;

			private IEnumerable PostprocessConfig()
			{
				int num = 2;
				Func<CEditorPostprocessTemplateTable, ValueDropdownItem> func = default;
				List<CEditorPostprocessTemplateTable> list = default;
				while (true)
				{
					List<CEditorPostprocessTemplateTable> list2;
					Func<CEditorPostprocessTemplateTable, ValueDropdownItem> func2;
					switch (num)
					{
					default:
						list2 = ((TbCEditorPostprocessTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorPostprocessTemplateTable)).DataList;
						func2 = <>c.<>9__3_0;
						if (func2 == null)
						{
							func = func2;
							list = list2;
							num = 1;
							break;
						}
						goto IL_006f;
					case 1:
						list2 = list;
						func2 = (<>c.<>9__3_0 = (CEditorPostprocessTemplateTable x) => new ValueDropdownItem($"{((CEditorPostprocessTemplateTable)(x)).ID}-{((CEditorPostprocessTemplateTable)(x)).Detail}", ((CEditorPostprocessTemplateTable)(x)).ID));
						goto IL_006f;
					case 0:
						{
							return ((IEnumerable<CEditorPostprocessTemplateTable>)(list)).Select((Func<CEditorPostprocessTemplateTable, ValueDropdownItem>)(func));
						}
						IL_006f:
						func = func2;
						list = list2;
						num = 0;
						break;
					}
				}
			}
		}

		[Serializable]
		public struct CamTemplateConditionedPostProcess
		{
			[Serializable]
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9 = new <>c();

				public static Func<CEditorPostprocessTemplateTable, ValueDropdownItem> <>9__5_0;

				internal ValueDropdownItem <PostprocessConfig>b__5_0(CEditorPostprocessTemplateTable x)
				{
					return new ValueDropdownItem($"{((CEditorPostprocessTemplateTable)(x)).ID}-{((CEditorPostprocessTemplateTable)(x)).Detail}", ((CEditorPostprocessTemplateTable)(x)).ID);
				}
			}

			[Tooltip("按所属站位模板匹配：填 140000 或 140001、140002… 均归属站位模板 140000，镜头轨道为 140000 时生效")]
			public int camTemplateId;

			public int templateId;

			public List<ConditionedPostProcessItem> conditionedPostProcessTemplates;

			private string CamTemplateGroupSuffix => CamTemplateGroupUtility.GetGroupSuffix((camTemplateId));

			private IEnumerable PostprocessConfig()
			{
				int num = 2;
				Func<CEditorPostprocessTemplateTable, ValueDropdownItem> func = default;
				List<CEditorPostprocessTemplateTable> list = default;
				while (true)
				{
					List<CEditorPostprocessTemplateTable> list2;
					Func<CEditorPostprocessTemplateTable, ValueDropdownItem> func2;
					switch (num)
					{
					default:
						list2 = ((TbCEditorPostprocessTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorPostprocessTemplateTable)).DataList;
						func2 = <>c.<>9__5_0;
						if (func2 == null)
						{
							func = func2;
							list = list2;
							num = 1;
							break;
						}
						goto IL_006f;
					case 1:
						list2 = list;
						func2 = (<>c.<>9__5_0 = (CEditorPostprocessTemplateTable x) => new ValueDropdownItem($"{((CEditorPostprocessTemplateTable)(x)).ID}-{((CEditorPostprocessTemplateTable)(x)).Detail}", ((CEditorPostprocessTemplateTable)(x)).ID));
						goto IL_006f;
					case 0:
						{
							return ((IEnumerable<CEditorPostprocessTemplateTable>)(list)).Select((Func<CEditorPostprocessTemplateTable, ValueDropdownItem>)(func));
						}
						IL_006f:
						func = func2;
						list = list2;
						num = 0;
						break;
					}
				}
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorPostprocessTemplateTable, ValueDropdownItem> <>9__15_0;

			internal ValueDropdownItem <PostprocessConfig>b__15_0(CEditorPostprocessTemplateTable x)
			{
				return new ValueDropdownItem($"{((CEditorPostprocessTemplateTable)(x)).ID}-{((CEditorPostprocessTemplateTable)(x)).Detail}", ((CEditorPostprocessTemplateTable)(x)).ID);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CPostProcessTemplateClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CPostProcessTemplateClip cPostProcessTemplateClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((Slate.ActionClip)(cPostProcessTemplateClip)).OnEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00e5;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e5:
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

		public int templateId;

		public List<ConditionedPostProcessItem> conditionedPostProcessTemplates = new List<ConditionedPostProcessItem>();

		[Tooltip("当 Cutscene.GetStationTemplateID() 与此列表中某项的 CamTemplateID 属于同一镜头组时，优先使用该项内的后处理配置；否则回落到默认的 templateId / conditionedPostProcessTemplates。")]
		public List<CamTemplateConditionedPostProcess> camTemplateConditionedPostProcessTemplates = new List<CamTemplateConditionedPostProcess>();

		public bool onlyOne;

		[HideInInspector]
		public int orderInTrack;

		[HideInInspector]
		public bool isOrderValid = (byte)(1) != 0;

		public bool normalizeInstance = (byte)(1) != 0;

		private bool _entered;

		private int _claimedTemplateId;

		public override bool isValid
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (uint)((CPostProcessTemplateClip)(this)).GetCurrentTemplateId() > (uint)ExprUtility.Multiply((-1691519837), (0));
					case 2:
						return (byte)(0) != 0;
					}
					num = (isOrderValid ? 1 : 2);
				}
			}
		}

		private Cutscene ResolveOwnerCutscene()
		{
						goto __obf_state_380_default;
			__obf_state_380_2:
				if (((Slate.ActionClip)(this)).parentCutscene is Cutscene result2)
				{
					return result2;
				}
				goto __obf_state_380_1;
			__obf_state_380_default:
				if (((Slate.ActionClip)(this)).root is Cutscene result)
				{
					return result;
				}
				goto __obf_state_380_2;
			__obf_state_380_1:
				return ((UnityEngine.Component)(this)).GetComponentInParent<Cutscene>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);


		}

		public int GetCurrentTemplateId()
		{
			int num = 2;
			Cutscene cutscene = default;
			EWeatherType weatherType = default;
			EScheduleMomentType scheduleMomentType = default;
			ConditionedPostProcessItem current = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					cutscene = ((CPostProcessTemplateClip)(this)).ResolveOwnerCutscene();
					CutsceneCultivationCondition cutsceneCultivationCondition = CutsceneCultivationCondition.Resolve((Cutscene)(cutscene));
					weatherType = cutsceneCultivationCondition.WeatherType;
					scheduleMomentType = cutsceneCultivationCondition.ScheduleMomentType;
					if (cutsceneCultivationCondition.LocalMomentOnly)
					{
						num = 0;
						continue;
					}
					num = 0;
					break;
				}
				case 0:
					if (conditionedPostProcessTemplates != null)
					{
						num = 1;
						continue;
					}
					goto IL_01a8;
				case 1:
					{
						List<ConditionedPostProcessItem>.Enumerator enumerator = conditionedPostProcessTemplates.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e1:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										return current.templateId;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_008a;
									}
									current = enumerator.Current;
									if (current.scheduleMomentType == scheduleMomentType)
									{
										num = 0;
										continue;
									}
									goto IL_00e1;
									continue;
									end_IL_008a:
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
						goto IL_01a8;
					}
					IL_01a8:
					num = 1;
					break;
				}
				break;
			}
			int num2 = default;
			CamTemplateConditionedPostProcess current2 = default;
			ConditionedPostProcessItem current3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					num2 = ((Cutscene)(cutscene)).GetStationTemplateID();
					if (num2 > 0)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (camTemplateConditionedPostProcessTemplates.Count > 0)
					{
						num = 2;
						continue;
					}
					break;
				default:
					return templateId;
				case 4:
					if (camTemplateConditionedPostProcessTemplates != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
				{
					List<CamTemplateConditionedPostProcess>.Enumerator enumerator2 = camTemplateConditionedPostProcessTemplates.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0358:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator2.MoveNext())
									{
										break;
									}
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (current2.conditionedPostProcessTemplates != null)
											{
												num = 1;
												continue;
											}
											goto end_IL_0202;
										case 1:
										{
											List<ConditionedPostProcessItem>.Enumerator enumerator = current2.conditionedPostProcessTemplates.GetEnumerator();
											try
											{
												while (true)
												{
													IL_02d0:
													num = 3;
													while (true)
													{
														switch (num)
														{
														case 1:
															return current3.templateId;
														case 3:
															if (enumerator.MoveNext())
															{
																num = 2;
																continue;
															}
															goto end_IL_027e;
														case 0:
															if (current3.scheduleMomentType == scheduleMomentType)
															{
																num = 1;
																continue;
															}
															break;
														default:
															current3 = enumerator.Current;
															if (current3.weatherType == weatherType)
															{
																num = 0;
																continue;
															}
															break;
														}
														goto IL_02d0;
														continue;
														end_IL_027e:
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
											goto end_IL_0202;
										}
										}
										current2 = enumerator2.Current;
										if (CamTemplateGroupUtility.IsSameGroup((current2.camTemplateId), (num2)))
										{
											num = 0;
											continue;
										}
										goto IL_0358;
										continue;
										end_IL_0202:
										break;
									}
									goto IL_0361;
								default:
									return current2.templateId;
								}
								break;
								IL_0361:
								num = 1;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
			}
			num = 0;
			ConditionedPostProcessItem current4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (conditionedPostProcessTemplates.Count > 0)
					{
						goto IL_03d5;
					}
					break;
				case 1:
				{
					List<ConditionedPostProcessItem>.Enumerator enumerator = conditionedPostProcessTemplates.GetEnumerator();
					try
					{
						while (true)
						{
							IL_043e:
							num = 3;
							while (true)
							{
								switch (num)
								{
								default:
									current4 = enumerator.Current;
									if (current4.weatherType == weatherType)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (current4.scheduleMomentType == scheduleMomentType)
									{
										num = 0;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_03f3;
								case 0:
									return current4.templateId;
								}
								goto IL_043e;
								continue;
								end_IL_03f3:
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
					break;
				}
				}
				break;
				IL_03d5:
				num = 1;
			}
			return 0 switch
			{
				_ => templateId, 
			};
		}

		private IEnumerable PostprocessConfig()
		{
			int num = 1;
			List<CEditorPostprocessTemplateTable> list = default;
			Func<CEditorPostprocessTemplateTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorPostprocessTemplateTable> list2;
				Func<CEditorPostprocessTemplateTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__15_0 = (CEditorPostprocessTemplateTable x) => new ValueDropdownItem($"{((CEditorPostprocessTemplateTable)(x)).ID}-{((CEditorPostprocessTemplateTable)(x)).Detail}", ((CEditorPostprocessTemplateTable)(x)).ID));
					goto IL_006f;
				default:
					list2 = ((TbCEditorPostprocessTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorPostprocessTemplateTable)).DataList;
					func2 = <>c.<>9__15_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_006f;
				case 2:
					{
						return ((IEnumerable<CEditorPostprocessTemplateTable>)(list)).Select((Func<CEditorPostprocessTemplateTable, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__16))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CPostProcessTemplateClip.<Prepare>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			int num = 1;
			StorySceneManager storySceneManager = default;
			int claimedTemplateId = default;
			GameObject gameObject2 = default;
			CEditorPostprocessTemplateTable cEditorPostprocessTemplateTable = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((StorySceneManager)(storySceneManager)).UnregisterPostprocessTemplate((claimedTemplateId), (this), (((byte)(0))) != 0);
					return;
				case 6:
					gameObject2 = DialogueUtil.GetPreloadedAsset<GameObject>((string)(((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)).FileName));
					if (!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 2:
					num2 = ((CPostProcessTemplateClip)(this)).GetCurrentTemplateId();
					claimedTemplateId = _claimedTemplateId;
					storySceneManager = StationTemplateManager.instance;
					num = (((StorySceneManager)(storySceneManager)).IsPostprocessTemplateRegistered((num2)) ? 3 : 4);
					break;
				default:
					if (_entered)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					cEditorPostprocessTemplateTable = ((TbCEditorPostprocessTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorPostprocessTemplateTable)).GetOrDefault((num2));
					if (cEditorPostprocessTemplateTable != null)
					{
						num = 6;
						break;
					}
					return;
				case 3:
					Log.LogInfo((string)("CPostProcessTemplateClip reuse post process template, id: {0}"), (num2));
					((StorySceneManager)(storySceneManager)).ReusePostprocessTemplate((num2), (this), ((normalizeInstance ? ((byte)1) : ((byte)0))) != 0);
					_claimedTemplateId = num2;
					goto IL_01a4;
				case 5:
				{
					GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(gameObject2));
					Log.LogInfo((string)("CPostProcessTemplateClip register postprocess template, id: {0}, instance: {1}"), (num2), (string)(((UnityEngine.Object)(gameObject)).name));
					((StorySceneManager)(storySceneManager)).RegisterPostprocessTemplate((num2), (GameObject)(gameObject), (this), ((normalizeInstance ? ((byte)1) : ((byte)0))) != 0, ((onlyOne ? ((byte)1) : ((byte)0))) != 0);
					_claimedTemplateId = num2;
					_entered = (byte)(1) != 0;
					goto IL_01a4;
				}
				case 0:
					{
						if (claimedTemplateId != _claimedTemplateId)
						{
							num = 7;
							break;
						}
						return;
					}
					IL_01a4:
					if (claimedTemplateId != 0)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		protected override void OnRootDestroyed()
		{
			int claimedTemplateId = default;
						goto __obf_state_381_default;
			__obf_state_381_default:
				claimedTemplateId = _claimedTemplateId;
				if (claimedTemplateId == 0)
				{
					return;
				}
				goto __obf_state_381_1;
			__obf_state_381_1:
				_claimedTemplateId = 0;
				if (StationTemplateManager.HasInstance())
				{
					goto __obf_state_381_2;
				}
				return;
			__obf_state_381_2:
				if (((StorySceneManager)(StationTemplateManager.instance)).UnregisterPostprocessTemplate((claimedTemplateId), (this), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
				{
					goto __obf_state_381_0;
				}
				return;
			__obf_state_381_0:
				Log.LogInfo((string)("CPostProcessTemplateClip unregister postprocess template, id: {0}"), (claimedTemplateId));
				return;


		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 3;
			CEditorPostprocessTemplateTable cEditorPostprocessTemplateTable = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!string.IsNullOrEmpty(((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)).FileName))
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (lstRes.Contains(((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)).FileName))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					lstRes.Add(((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)).FileName);
					return;
				}
				int num2 = ((CPostProcessTemplateClip)(this)).GetCurrentTemplateId();
				cEditorPostprocessTemplateTable = ((TbCEditorPostprocessTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorPostprocessTemplateTable)).GetOrDefault((num2));
				if (cEditorPostprocessTemplateTable == null)
				{
					return;
				}
				num = 1;
			}
		}

		protected override void OnExit()
		{
			_entered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override void OnReverse()
		{
			_entered = (byte)(0) != 0;
		}
	}
}
