namespace VGame.YIUI.CommonTips
{
	[PanelEvent]
	public sealed class CommonTipsPanel : CommonTipsPanelBase, IYIUIOpen<CommonTipsData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CommonTipsData data;

			public CommonTipsPanel <>4__this;

			private CommonTipsItem <tipItem>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonTipsPanel commonTipsPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						1 => 7, 
						2 => 12, 
						0 => 5, 
						3 => 18, 
						_ => 11, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c2;
						case 6:
							Log.Warning((string)("CommonTipsPanel: 提示文本为空"));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c2;
						case 17:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)(0) != 0;
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0144;
						case 13:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							eTTask = ((ETTask)(((CommonTipsPanel)(commonTipsPanel)).SetIconAsync((CommonTipsItem)(<tipItem>5__2), (string)(data.iconName)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_02b2;
						case 19:
							((CommonTipsItem)(commonTipsPanel.currentTipItem)).PlayOutAnimation();
							commonTipsPanel.currentTipItem = null;
							goto IL_0138;
						case 18:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a6;
						case 10:
							<tipItem>5__2 = ((CommonTipsPanel)(commonTipsPanel)).GetOrCreateTipItem();
							num2 = ((UnityEngine.Object)(<tipItem>5__2) == (UnityEngine.Object)(null) ? 16 : 15);
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 20:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (data != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0230;
						case 14:
							if (((CommonTipsItem)(commonTipsPanel.currentTipItem)).IsShowing)
							{
								num2 = 19;
								continue;
							}
							goto IL_0138;
						case 8:
							Log.Info((string)(ZString.Format((string)("CommonTipsPanel: {0}, duration={1}ms, source={2}"), (string)(data.content), (data.duration), (string)(data.source))));
							if ((UnityEngine.Object)(commonTipsPanel.currentTipItem) != (UnityEngine.Object)(null))
							{
								num2 = 14;
								continue;
							}
							goto IL_0138;
						case 4:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 9:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (!string.IsNullOrEmpty(data.content))
							{
								num2 = 8;
								continue;
							}
							goto IL_0230;
						case 2:
							((ETTask)(eTTask)).GetResult();
							commonTipsPanel.currentTipItem = <tipItem>5__2;
							((CommonTipsItem)(<tipItem>5__2)).Show((string)(data.content), (data.duration), (Action<CommonTipsItem>)(new Action<CommonTipsItem>(commonTipsPanel.OnTipComplete)));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_02a6;
						case 16:
							Log.Error((string)("CommonTipsPanel: 无法创建飘窗实例"));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_0144;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b2;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_02b2:
							num2 = 2;
							continue;
							IL_0144:
							num2 = 17;
							continue;
							IL_0230:
							num2 = 6;
							continue;
							IL_00c2:
							num2 = 4;
							continue;
							IL_02a6:
							num2 = 0;
							continue;
							IL_0138:
							num2 = 10;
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
					<tipItem>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<tipItem>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetIconAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonTipsItem tipItem;

			public string iconPath;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					Image image = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c7;
						case 7:
							image = ((CommonTipsItem)(tipItem)).GetIconImage();
							num2 = ((UnityEngine.Object)(image) == (UnityEngine.Object)(null) ? 6 : 8);
							continue;
						case 8:
							num2 = (string.IsNullOrEmpty(iconPath) ? 2 : 5);
							continue;
						case 5:
							((CommonTipsItem)(tipItem)).SetIconVisible((((byte)(1))) != 0);
							eTTask = ((ETTask)(((Image)(image)).SetImageSprite((string)(iconPath), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01c7;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							Log.Warning((string)("CommonTipsPanel: 在飘窗实例中找不到 iconImg 组件"));
							break;
						default:
							if ((UnityEngine.Object)(tipItem) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 7;
							continue;
						case 2:
							((CommonTipsItem)(tipItem)).SetIconVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							break;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01c7:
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

		private CommonTipsItem currentTipItem;

		private List<CommonTipsItem> pool = new List<CommonTipsItem>();

		protected override void Initialize()
		{
						goto __obf_state_813_default;
			__obf_state_813_default:
				if ((UnityEngine.Object)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_813_1;
				}
				goto IL_003c;
			__obf_state_813_1:
				((GameObject)(((UnityEngine.Component)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_003c;
			__obf_state_813_0:
				{
					((CommonTipsPanel)(this)).DisableRaycastBlocking();
					return;
				}
			IL_003c:
				goto __obf_state_813_0;


		}

		protected override void Start()
		{
						goto __obf_state_814_default;
			__obf_state_814_2:
				((GameObject)(((UnityEngine.Component)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0071;
			__obf_state_814_default:
				if ((UnityEngine.Object)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_814_2;
				}
				goto IL_0071;
			__obf_state_814_1:
				{
					((CommonTipsPanel)(this)).DisableRaycastBlocking();
					return;
				}
			IL_0071:
				goto __obf_state_814_1;


		}

		private void DisableRaycastBlocking()
		{
			Image image = default;
			Graphic graphic = default;
			GraphicRaycaster graphicRaycaster = default;
			Canvas canvas = default;
						goto __obf_state_815_default;
			__obf_state_815_2:
				((Graphic)(image)).raycastTarget = (((byte)(0))) != 0;
				goto IL_0124;
			__obf_state_815_3:
				image = ((GameObject)(OwnerGameObject)).GetComponent<Image>();
				if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
				{
					goto __obf_state_815_2;
				}
				goto IL_0124;
			__obf_state_815_6:
				((Graphic)(graphic)).raycastTarget = (((byte)(0))) != 0;
				return;
			__obf_state_815_7:
				((Behaviour)(graphicRaycaster)).enabled = (((byte)(0))) != 0;
				Log.Info((string)("CommonTipsPanel: 已禁用 GraphicRaycaster，防止阻挡点击事件"));
				goto IL_00ec;
			__obf_state_815_1:
				if (((Behaviour)(graphicRaycaster)).enabled)
				{
					goto __obf_state_815_7;
				}
				goto IL_00ec;
			__obf_state_815_4:
				if ((UnityEngine.Object)(graphic) != (UnityEngine.Object)(image))
				{
					goto __obf_state_815_6;
				}
				return;
			__obf_state_815_default:
				if (!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_815_9;
				}
				return;
			__obf_state_815_9:
				canvas = ((GameObject)(OwnerGameObject)).GetComponent<Canvas>();
				if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
				{
					goto __obf_state_815_5;
				}
				goto IL_00ec;
			__obf_state_815_5:
				graphicRaycaster = ((UnityEngine.Component)(canvas)).GetComponent<GraphicRaycaster>();
				if ((UnityEngine.Object)(graphicRaycaster) != (UnityEngine.Object)(null))
				{
					goto __obf_state_815_1;
				}
				goto IL_00ec;
			__obf_state_815_0:
				{
					graphic = ((GameObject)(OwnerGameObject)).GetComponent<Graphic>();
					if ((UnityEngine.Object)(graphic) != (UnityEngine.Object)(null))
					{
						goto __obf_state_815_4;
					}
					return;
				}
			IL_00ec:
				goto __obf_state_815_3;
			IL_0124:
				goto __obf_state_815_0;


		}

		protected override void OnEnable()
		{
			((CommonTipsPanel)(this)).DisableRaycastBlocking();
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 2;
			CommonTipsItem current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(currentTipItem) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0037;
				case 0:
					((CommonTipsItem)(currentTipItem)).KillAnimation();
					currentTipItem = null;
					goto IL_0037;
				case 1:
					{
						List<CommonTipsItem>.Enumerator enumerator = pool.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00fa:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										if ((UnityEngine.Object)(((UnityEngine.Component)(current)).gameObject) != (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0074;
										}
										num = 1;
										continue;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(current)).gameObject));
										break;
									}
									goto IL_00fa;
									continue;
									end_IL_0074:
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
						}
						pool.Clear();
						return;
					}
					IL_0037:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		public unsafe ETTask<bool> OnOpen(CommonTipsData data)
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetIconAsync>d__9))]
		private unsafe ETTask SetIconAsync(CommonTipsItem tipItem, string iconPath)
		{
			<SetIconAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.tipItem = tipItem;
			obj.iconPath = iconPath;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private CommonTipsItem GetOrCreateTipItem()
		{
			int num = 10;
			CommonTipsItem commonTipsItem = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((GameObject)(((UnityEngine.Component)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_026f;
				case 7:
					if ((UnityEngine.Object)(commonTipsItem) != (UnityEngine.Object)(null))
					{
						num = 12;
						continue;
					}
					break;
				case 11:
					Log.Warning((string)("CommonTipsPanel: 模板是激活状态，将其隐藏"));
					((GameObject)(((UnityEngine.Component)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00ef;
				case 6:
					if (((GameObject)(((UnityEngine.Component)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).activeSelf)
					{
						num = 11;
						continue;
					}
					goto IL_00ef;
				case 12:
					((CommonTipsItem)(commonTipsItem)).Reset();
					((GameObject)(((UnityEngine.Component)(commonTipsItem)).gameObject)).SetActive((((byte)(1))) != 0);
					break;
				case 5:
					commonTipsItem = pool[0];
					pool.RemoveAt(0);
					Log.Info((string)("CommonTipsPanel: 从对象池获取飘窗实例"));
					goto IL_0200;
				case 1:
					Log.Info((string)($"CommonTipsPanel: 创建新的飘窗实例, tipGO.activeSelf={((GameObject)(gameObject)).activeSelf}"));
					goto IL_0200;
				default:
					commonTipsItem = null;
					if ((UnityEngine.Object)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_00ef;
				case 0:
					commonTipsItem = ((GameObject)(gameObject)).AddComponent<CommonTipsItem>();
					goto IL_0110;
				case 4:
					num = ((!(UnityEngine.Object)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform) == (UnityEngine.Object)(null)) ? 8 : 13);
					continue;
				case 8:
					if (((GameObject)(((UnityEngine.Component)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).activeSelf)
					{
						num = 3;
						continue;
					}
					goto IL_026f;
				case 2:
					num = ((pool.Count > ExprUtility.Multiply((-1691519837), (0))) ? 5 : 4);
					continue;
				case 9:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(((CommonTipsPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject), (Transform)(((CommonTipsPanelBase)(this)).u_ComRT_OriginRectTransform));
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					commonTipsItem = ((GameObject)(gameObject)).GetComponent<CommonTipsItem>();
					if ((UnityEngine.Object)(commonTipsItem) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_0110;
				case 13:
					{
						Log.Error((string)("CommonTipsPanel: u_ComRT_TipsRectTransform 为空"));
						return null;
					}
					IL_00ef:
					num = 2;
					continue;
					IL_0110:
					num = 1;
					continue;
					IL_026f:
					num = 9;
					continue;
					IL_0200:
					num = 7;
					continue;
				}
				break;
			}
			return commonTipsItem;
		}

		private void OnTipComplete(CommonTipsItem tipItem)
		{
			try
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(tipItem)).gameObject));
						return;
					case 4:
						if ((UnityEngine.Object)(tipItem) == (UnityEngine.Object)(currentTipItem))
						{
							num = 6;
							break;
						}
						goto IL_006b;
					case 6:
						currentTipItem = null;
						goto IL_006b;
					case 7:
						Log.Warning((string)("CommonTipsPanel: OnTipComplete tipItem 为空"));
						return;
					case 2:
						pool.Add(tipItem);
						return;
					case 5:
						((CommonTipsItem)(tipItem)).KillAnimation();
						if ((UnityEngine.Object)(((UnityEngine.Component)(tipItem)).gameObject) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						return;
					default:
						num = ((UnityEngine.Object)(tipItem) == (UnityEngine.Object)(null) ? 7 : 4);
						break;
					case 1:
						{
							((GameObject)(((UnityEngine.Component)(tipItem)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							num = ((pool.Count < 5) ? 2 : 3);
							break;
						}
						IL_006b:
						num = 5;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception arg = ex;
				Log.Error((string)($"CommonTipsPanel: OnTipComplete 发生异常: {arg}"));
			}
		}
	}
}
