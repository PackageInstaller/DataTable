namespace VGame.YIUI.Settings
{
	public sealed class SoundView : SoundViewBase, ISettingsView, IYIUIOpen<int>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<CClientSetting> <>9__16_0;

			internal int <InitSettingsOptionConfig>b__16_0(CClientSetting a, CClientSetting b)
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

			public SoundView <>4__this;

			public int p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SoundView soundView = <>4__this;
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
							num2 = (((SoundView)(soundView)).EnsureItemList() ? 2 : 5);
							continue;
						case 5:
							flag = (byte)(0) != 0;
							break;
						case 2:
							eTTask = ((ETTask<bool>)(SettingsLayoutHelper.FillAsync((IReadOnlyList<List<CClientSetting>>)(soundView.dataList), (PooledUIElementCollection<SettingsUnitItem>)(soundView.itemList), (Action<List<CClientSetting>, SettingsUnitItem, int>)(new Action<List<CClientSetting>, SettingsUnitItem, int>(soundView.SetDataAction)), (RectTransform)(((SoundViewBase)(soundView)).u_ComContentRectTransform)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00f6;
						case 0:
							soundView.platformType = p1;
							((SoundView)(soundView)).InitSettingsOptionConfig();
							soundView.initOver = (byte)(1) != 0;
							goto IL_00a0;
						default:
							if (!soundView.initOver)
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
			((UIStateBinder)(((DecoBottomItemBase)(((SoundViewBase)(this)).u_UIDecoBottomItem)).u_ComDecoBottomItemUIStateBinder)).ApplyState((1));
			((SoundView)(this)).EnsureItemList();
		}

		private bool EnsureItemList()
		{
			int num = 7;
			YIUIAsyncObjectPoolManager yIUIAsyncObjectPoolManager = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 8:
					yIUIAsyncObjectPoolManager = (YIUIAsyncObjectPoolManager)obj;
					num = ((yIUIAsyncObjectPoolManager != null) ? 6 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				case 2:
					obj2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr;
					goto IL_010d;
				case 3:
					if (YIUIFramework.Singleton<PanelMgr>.Inst == null)
					{
						obj2 = null;
						goto IL_010d;
					}
					num = 2;
					break;
				case 0:
					num = ((!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null)) ? 3 : 4);
					break;
				default:
					num = ((itemList != null) ? 5 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					{
						itemList = ((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).CreateCollection<SettingsUnitItem>((UIBase)(this));
						return itemList != null;
					}
					IL_010d:
					obj = obj2;
					num = 8;
					break;
				}
			}
		}

		private void DisposeItemList()
		{
			int num = 1;
			PooledUIElementCollection<SettingsUnitItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 0;
					continue;
				case 3:
					((PooledUIElementCollection<SettingsUnitItem>)(pooledUIElementCollection)).Dispose();
					goto case 2;
				case 0:
					itemList = null;
					return;
				}
				PooledUIElementCollection<SettingsUnitItem> pooledUIElementCollection2 = itemList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 2;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 3;
				}
			}
		}

		public void ReleasePooledItems()
		{
			((SoundView)(this)).DisposeItemList();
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

		protected override void OnDisable()
		{
			((SettingsComponent)(settingsComponent)).SaveSliderValue();
		}

		protected override void OnDestroy()
		{
			((SoundView)(this)).DisposeItemList();
		}

		private void SetDataAction(List<CClientSetting> data, SettingsUnitItem item, int arg3)
		{
			if (data == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((SettingsUnitItem)(item)).UpdateData((List<CClientSetting>)(data));
					return;
				}
				if (data.Count > ExprUtility.Multiply((-1691519837), (0)) && item != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void InitSettingsOptionConfig()
		{
			int num = 0;
			Dictionary<string, CClientSetting> dictionary = default;
			KeyValuePair<string, CClientSetting> current = default;
			Comparison<CClientSetting> comparison = default;
			List<CClientSetting> list2 = default;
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
				case 1:
				{
					dataList.Clear();
					List<CClientSetting> list = new List<CClientSetting>();
					Dictionary<string, CClientSetting>.Enumerator enumerator = dictionary.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00cb:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0070;
									}
									num = 2;
									continue;
								case 0:
									if (((CClientSetting)(current.Value)).MajorType == (EMajorType)2)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									list.Add(current.Value);
									break;
								default:
									current = enumerator.Current;
									if (((uint)((CClientSetting)(current.Value)).PlatformType & (uint)platformType) != 0)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_00cb;
								continue;
								end_IL_0070:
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
					num = 2;
					while (true)
					{
						List<CClientSetting> list3;
						Comparison<CClientSetting> comparison2;
						switch (num)
						{
						default:
							list3 = list;
							comparison2 = <>c.<>9__16_0;
							if (comparison2 == null)
							{
								comparison = comparison2;
								list2 = list3;
								num = 1;
								break;
							}
							goto IL_018f;
						case 1:
							list3 = list2;
							comparison2 = (<>c.<>9__16_0 = (CClientSetting a, CClientSetting b) => ((CClientSetting)(a)).Index.CompareTo(((CClientSetting)(b)).Index));
							goto IL_018f;
						case 0:
							{
								list2.Sort(comparison);
								Dictionary<EMinorType, List<CClientSetting>> dictionary2 = new Dictionary<EMinorType, List<CClientSetting>>();
								List<CClientSetting>.Enumerator enumerator2 = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01d7:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 0:
												break;
											default:
												current2 = enumerator2.Current;
												if (!dictionary2.ContainsKey(((CClientSetting)(current2)).MinorType))
												{
													num = 2;
													continue;
												}
												goto IL_022c;
											case 1:
												if (enumerator2.MoveNext())
												{
													num = 3;
													continue;
												}
												goto end_IL_01bc;
											case 2:
												{
													dictionary2[((CClientSetting)(current2)).MinorType] = new List<CClientSetting>();
													goto IL_022c;
												}
												IL_022c:
												num = 0;
												continue;
											}
											dictionary2[((CClientSetting)(current2)).MinorType].Add(current2);
											goto IL_01d7;
											continue;
											end_IL_01bc:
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
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!enumerator3.MoveNext())
													{
														return;
													}
													num = 0;
													continue;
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
							IL_018f:
							comparison = comparison2;
							list2 = list3;
							num = 0;
							break;
						}
					}
				}
				}
				num = 1;
			}
		}
	}
}
