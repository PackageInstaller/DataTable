namespace VGame.YIUI.Settings
{
	public sealed class GameplayView : GameplayViewBase, ISettingsView, IYIUIOpen<int>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<CClientSetting> <>9__15_0;

			internal int <InitSettingsOptionConfig>b__15_0(CClientSetting a, CClientSetting b)
			{
				return ((CClientSetting)(a)).Index.CompareTo(((CClientSetting)(b)).Index);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GameplayView <>4__this;

			public int p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameplayView gameplayView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 7);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f6;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num2 = (((GameplayView)(gameplayView)).EnsureItemList() ? 2 : 5);
							continue;
						case 5:
							flag = (byte)(0) != 0;
							break;
						case 2:
							eTTask = ((ETTask<bool>)(SettingsLayoutHelper.FillAsync((IReadOnlyList<List<CClientSetting>>)(gameplayView.dataList), (PooledUIElementCollection<SettingsUnitItem>)(gameplayView.itemList), (Action<List<CClientSetting>, SettingsUnitItem, int>)(new Action<List<CClientSetting>, SettingsUnitItem, int>(gameplayView.SetDataAction)), (RectTransform)(((GameplayViewBase)(gameplayView)).u_ComContentRectTransform)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00f6;
						case 0:
							gameplayView.platformType = p1;
							((GameplayView)(gameplayView)).InitSettingsOptionConfig();
							gameplayView.initOver = (byte)(1) != 0;
							goto IL_00a0;
						default:
							if (!gameplayView.initOver)
							{
								num2 = 0;
								continue;
							}
							goto IL_00a0;
						case 3:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00f6:
							num2 = 3;
							continue;
							IL_00a0:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private bool initOver;

		private SettingsComponent settingsComponent;

		private List<List<CClientSetting>> dataList = new List<List<CClientSetting>>();

		private PooledUIElementCollection<SettingsUnitItem> itemList;

		private int platformType;

		public override bool WindowSkipOtherCloseTween => (byte)(1) != 0;

		protected override void Initialize()
		{
			settingsComponent = ((Entity)(YIUIComponent.ClientScene)).SettingsComp();
			((UIStateBinder)(((DecoBottomItemBase)(((GameplayViewBase)(this)).u_UIDecoBottomItem)).u_ComDecoBottomItemUIStateBinder)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
			((GameplayView)(this)).EnsureItemList();
		}

		private bool EnsureItemList()
		{
			int num = 5;
			YIUIAsyncObjectPoolManager yIUIAsyncObjectPoolManager = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					num = ((itemList == null) ? 6 : 8);
					break;
				case 8:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
					{
						num = 7;
						break;
					}
					obj2 = null;
					goto IL_010a;
				case 3:
					yIUIAsyncObjectPoolManager = (YIUIAsyncObjectPoolManager)obj;
					num = ((yIUIAsyncObjectPoolManager != null) ? 1 : 0);
					break;
				case 7:
					obj2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr;
					goto IL_010a;
				case 6:
					num = ((!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null)) ? 2 : 4);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					{
						itemList = ((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).CreateCollection<SettingsUnitItem>((UIBase)(this));
						return itemList != null;
					}
					IL_010a:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		private void DisposeItemList()
		{
			int num = 2;
			PooledUIElementCollection<SettingsUnitItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PooledUIElementCollection<SettingsUnitItem>)(pooledUIElementCollection)).Dispose();
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 3:
					itemList = null;
					return;
				}
				PooledUIElementCollection<SettingsUnitItem> pooledUIElementCollection2 = itemList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 1;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 0;
				}
			}
		}

		public void ReleasePooledItems()
		{
			((GameplayView)(this)).DisposeItemList();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__11))]
		public unsafe ETTask<bool> OnOpen(int p1)
		{
			<OnOpen>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void PlayCloseViewAnim()
		{
		}

		protected override void OnDestroy()
		{
			((GameplayView)(this)).DisposeItemList();
		}

		private void SetDataAction(List<CClientSetting> data, SettingsUnitItem item, int arg3)
		{
			if (data == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (data.Count > ExprUtility.Multiply((-1691519837), (0)) && item != null)
					{
						break;
					}
					return;
				case 0:
					((SettingsUnitItem)(item)).UpdateData((List<CClientSetting>)(data));
					return;
				}
				num = 0;
			}
		}

		private void InitSettingsOptionConfig()
		{
			int num = 1;
			Dictionary<string, CClientSetting> dictionary = default;
			KeyValuePair<string, CClientSetting> current = default;
			List<CClientSetting> list2 = default;
			Comparison<CClientSetting> comparison = default;
			CClientSetting current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					dictionary = ((TbClientSetting)(((Tables)(CfgManager.tables)).TbClientSetting)).DataMap;
					if (dictionary == null)
					{
						return;
					}
					break;
				case 0:
				{
					dataList.Clear();
					List<CClientSetting> list = new List<CClientSetting>();
					Dictionary<string, CClientSetting>.Enumerator enumerator = dictionary.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00e5:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (((CClientSetting)(current.Value)).MajorType == (EMajorType)3)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									list.Add(current.Value);
									break;
								default:
									current = enumerator.Current;
									if (((uint)((CClientSetting)(current.Value)).PlatformType & (uint)platformType) != 0)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0073;
									}
									num = 0;
									continue;
								}
								goto IL_00e5;
								continue;
								end_IL_0073:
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
						List<CClientSetting> list3;
						Comparison<CClientSetting> comparison2;
						switch (num)
						{
						case 2:
							list3 = list2;
							comparison2 = (<>c.<>9__15_0 = (CClientSetting a, CClientSetting b) => ((CClientSetting)(a)).Index.CompareTo(((CClientSetting)(b)).Index));
							goto IL_019b;
						default:
							list3 = list;
							comparison2 = <>c.<>9__15_0;
							if (comparison2 == null)
							{
								comparison = comparison2;
								list2 = list3;
								num = 2;
								break;
							}
							goto IL_019b;
						case 0:
							{
								list2.Sort(comparison);
								Dictionary<EMinorType, List<CClientSetting>> dictionary2 = new Dictionary<EMinorType, List<CClientSetting>>();
								List<CClientSetting>.Enumerator enumerator2 = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_023a:
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 2:
												goto IL_01ec;
											default:
												current2 = enumerator2.Current;
												if (!dictionary2.ContainsKey(((CClientSetting)(current2)).MinorType))
												{
													num = 1;
													continue;
												}
												break;
											case 3:
												if (enumerator2.MoveNext())
												{
													num = 0;
													continue;
												}
												goto end_IL_01c8;
											case 1:
												dictionary2[((CClientSetting)(current2)).MinorType] = new List<CClientSetting>();
												break;
											}
											num = 2;
											continue;
											IL_01ec:
											dictionary2[((CClientSetting)(current2)).MinorType].Add(current2);
											goto IL_023a;
											continue;
											end_IL_01c8:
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								switch (0)
								{
								default:
								{
									Dictionary<EMinorType, List<CClientSetting>>.Enumerator enumerator3 = dictionary2.GetEnumerator();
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
													if (enumerator3.MoveNext())
													{
														num = 1;
														continue;
													}
													return;
												}
												break;
											}
											KeyValuePair<EMinorType, List<CClientSetting>> current3 = enumerator3.Current;
											dataList.Add(current3.Value);
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								}
							}
							IL_019b:
							comparison = comparison2;
							list2 = list3;
							num = 0;
							break;
						}
					}
				}
				}
				num = 0;
			}
		}
	}
}
