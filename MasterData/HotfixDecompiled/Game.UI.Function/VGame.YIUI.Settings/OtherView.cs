namespace VGame.YIUI.Settings
{
	public sealed class OtherView : OtherViewBase, ISettingsView, IYIUIOpen<int>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<CClientSetting> <>9__14_0;

			internal int <InitSettingsOptionConfig>b__14_0(CClientSetting a, CClientSetting b)
			{
				return ((CClientSetting)(a)).Index.CompareTo(((CClientSetting)(b)).Index);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public OtherView <>4__this;

			public int p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				OtherView otherView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 6 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							otherView.platformType = p1;
							((OtherView)(otherView)).InitSettingsOptionConfig();
							otherView.initOver = (byte)(1) != 0;
							goto IL_00f7;
						case 3:
							flag = (byte)(0) != 0;
							break;
						case 5:
							num2 = (((OtherView)(otherView)).EnsureItemList() ? 2 : 3);
							continue;
						default:
							if (!otherView.initOver)
							{
								num2 = 4;
								continue;
							}
							goto IL_00f7;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d3;
						case 2:
							eTTask = ((ETTask<bool>)(SettingsLayoutHelper.FillAsync((IReadOnlyList<List<CClientSetting>>)(otherView.dataList), (PooledUIElementCollection<SettingsUnitItem>)(otherView.itemList), (Action<List<CClientSetting>, SettingsUnitItem, int>)(new Action<List<CClientSetting>, SettingsUnitItem, int>(otherView.SetDataAction)), (RectTransform)(((OtherViewBase)(otherView)).u_ComContentRectTransform)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d3;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00f7:
							num2 = 5;
							continue;
							IL_00d3:
							num2 = 7;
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

		private List<List<CClientSetting>> dataList = new List<List<CClientSetting>>();

		private PooledUIElementCollection<SettingsUnitItem> itemList;

		private int platformType;

		public override bool WindowSkipOtherCloseTween => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected override void Initialize()
		{
			((OtherView)(this)).InitSettingsOptionConfig();
			((UIStateBinder)(((DecoBottomItemBase)(((OtherViewBase)(this)).u_UIDecoBottomItem)).u_ComDecoBottomItemUIStateBinder)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
			((OtherView)(this)).EnsureItemList();
		}

		private bool EnsureItemList()
		{
			int num = 3;
			YIUIAsyncObjectPoolManager yIUIAsyncObjectPoolManager = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					obj = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr;
					goto IL_0110;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					yIUIAsyncObjectPoolManager = (YIUIAsyncObjectPoolManager)obj2;
					num = ((yIUIAsyncObjectPoolManager == null) ? 2 : 8);
					break;
				case 0:
					num = ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null) ? 7 : 5);
					break;
				default:
					num = ((itemList == null) ? 0 : 4);
					break;
				case 5:
					if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
					{
						num = 6;
						break;
					}
					obj = null;
					goto IL_0110;
				case 8:
					{
						itemList = ((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).CreateCollection<SettingsUnitItem>((UIBase)(this));
						return itemList != null;
					}
					IL_0110:
					obj2 = obj;
					num = 1;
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
					goto case 3;
				case 3:
					num = 1;
					continue;
				case 1:
					itemList = null;
					return;
				}
				PooledUIElementCollection<SettingsUnitItem> pooledUIElementCollection2 = itemList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 3;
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
			((OtherView)(this)).DisposeItemList();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		public unsafe ETTask<bool> OnOpen(int p1)
		{
			<OnOpen>d__10 obj = default;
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
			((OtherView)(this)).DisposeItemList();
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
					if (data.Count > 0 && item != null)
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
							IL_00cc:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									list.Add(current.Value);
									break;
								case 3:
									if (((CClientSetting)(current.Value)).MajorType == (EMajorType)(4))
									{
										num = 0;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (((uint)((CClientSetting)(current.Value)).PlatformType & (uint)platformType) != 0)
									{
										num = 3;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0070;
								}
								goto IL_00cc;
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
						case 0:
							list3 = list2;
							comparison2 = (<>c.<>9__14_0 = (CClientSetting a, CClientSetting b) => ((CClientSetting)(a)).Index.CompareTo(((CClientSetting)(b)).Index));
							goto IL_0198;
						default:
							list3 = list;
							comparison2 = <>c.<>9__14_0;
							if (comparison2 == null)
							{
								comparison = comparison2;
								list2 = list3;
								num = 0;
								break;
							}
							goto IL_0198;
						case 1:
							{
								list2.Sort(comparison);
								Dictionary<EMinorType, List<CClientSetting>> dictionary2 = new Dictionary<EMinorType, List<CClientSetting>>();
								List<CClientSetting>.Enumerator enumerator2 = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_025c:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (enumerator2.MoveNext())
												{
													num = 2;
													continue;
												}
												goto end_IL_01c5;
											default:
												current2 = enumerator2.Current;
												if (!dictionary2.ContainsKey(((CClientSetting)(current2)).MinorType))
												{
													num = 3;
													continue;
												}
												goto IL_0211;
											case 0:
												break;
											case 3:
												{
													dictionary2[((CClientSetting)(current2)).MinorType] = new List<CClientSetting>();
													goto IL_0211;
												}
												IL_0211:
												num = 0;
												continue;
											}
											dictionary2[((CClientSetting)(current2)).MinorType].Add(current2);
											goto IL_025c;
											continue;
											end_IL_01c5:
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
													if (!enumerator3.MoveNext())
													{
														return;
													}
													num = 1;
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
							IL_0198:
							comparison = comparison2;
							list2 = list3;
							num = 1;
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
