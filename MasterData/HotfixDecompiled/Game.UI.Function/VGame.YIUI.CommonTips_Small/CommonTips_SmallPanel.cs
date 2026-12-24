namespace VGame.YIUI.CommonTips_Small
{
	[PanelEvent]
	public sealed class CommonTips_SmallPanel : CommonTips_SmallPanelBase, IYIUIOpen<CommonTipsData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CommonTipsData data;

			public CommonTips_SmallPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonTips_SmallPanel commonTips_SmallPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						2 => 16, 
						1 => 11, 
						0 => 8, 
						_ => 2, 
					};
					ETTask eTTask = default;
					CommonTipsItem commonTipsItem = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00be;
						default:
							if (data != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_0454;
						case 7:
							if (((CommonTipsItem)(commonTips_SmallPanel.currentTipItem)).IsShowing)
							{
								num2 = 5;
								continue;
							}
							goto IL_0190;
						case 1:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 3:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)(0) != 0;
							break;
						case 10:
							Log.Error((string)("CommonTips_SmallPanel: 无法创建飘窗实例"));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0430;
						case 13:
							if (!string.IsNullOrEmpty(data.content))
							{
								num2 = 17;
								continue;
							}
							goto IL_0454;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0430;
						case 14:
							commonTips_SmallPanel.currentTipItem = commonTipsItem;
							((CommonTipsItem)(commonTipsItem)).Show((string)(data.content), (data.duration), (Action<CommonTipsItem>)(new Action<CommonTipsItem>(commonTips_SmallPanel.OnTipComplete)));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00be;
						case 5:
							((CommonTipsItem)(commonTips_SmallPanel.currentTipItem)).PlayOutAnimation();
							commonTips_SmallPanel.currentTipItem = null;
							goto IL_0190;
						case 15:
							commonTipsItem = ((CommonTips_SmallPanel)(commonTips_SmallPanel)).GetOrCreateTipItem();
							num2 = ((UnityEngine.Object)(commonTipsItem) == (UnityEngine.Object)(null) ? 10 : 14);
							continue;
						case 17:
							Log.Info((string)(ZString.Format((string)("CommonTips_SmallPanel: {0}, duration={1}ms, source={2}"), (string)(data.content), (data.duration), (string)(data.source))));
							if ((UnityEngine.Object)(commonTips_SmallPanel.currentTipItem) != (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto IL_0190;
						case 12:
							Log.Warning((string)("CommonTips_SmallPanel: 提示文本为空"));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00d6;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d6;
						case 0:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00d6:
							num2 = 1;
							continue;
							IL_00be:
							num2 = 9;
							continue;
							IL_0190:
							num2 = 15;
							continue;
							IL_0454:
							num2 = 12;
							continue;
							IL_0430:
							num2 = 3;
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

		private CommonTipsItem currentTipItem;

		private List<CommonTipsItem> pool = new List<CommonTipsItem>();

		protected override void Initialize()
		{
						goto __obf_state_810_default;
			__obf_state_810_default:
				if ((UnityEngine.Object)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_810_1;
				}
				goto IL_0070;
			__obf_state_810_1:
				((GameObject)(((UnityEngine.Component)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_0070;
			__obf_state_810_0:
				{
					((CommonTips_SmallPanel)(this)).DisableRaycastBlocking();
					return;
				}
			IL_0070:
				goto __obf_state_810_0;


		}

		protected override void Start()
		{
						goto __obf_state_811_default;
			__obf_state_811_1:
				((GameObject)(((UnityEngine.Component)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_001a;
			__obf_state_811_default:
				if ((UnityEngine.Object)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_811_1;
				}
				goto IL_001a;
			__obf_state_811_2:
				{
					((CommonTips_SmallPanel)(this)).DisableRaycastBlocking();
					return;
				}
			IL_001a:
				goto __obf_state_811_2;


		}

		private void DisableRaycastBlocking()
		{
			GraphicRaycaster graphicRaycaster = default;
			Canvas canvas = default;
			Graphic graphic = default;
			Image image = default;
						goto __obf_state_812_default;
			__obf_state_812_3:
				graphicRaycaster = ((UnityEngine.Component)(canvas)).GetComponent<GraphicRaycaster>();
				if ((UnityEngine.Object)(graphicRaycaster) != (UnityEngine.Object)(null))
				{
					goto __obf_state_812_8;
				}
				goto IL_00fc;
			__obf_state_812_default:
				if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_812_1;
			__obf_state_812_1:
				canvas = ((GameObject)(OwnerGameObject)).GetComponent<Canvas>();
				if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
				{
					goto __obf_state_812_3;
				}
				goto IL_00fc;
			__obf_state_812_5:
				((Behaviour)(graphicRaycaster)).enabled = (((byte)(0))) != 0;
				Log.Info((string)("CommonTips_SmallPanel: 已禁用 GraphicRaycaster，防止阻挡点击事件"));
				goto IL_00fc;
			__obf_state_812_9:
				((Graphic)(graphic)).raycastTarget = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				return;
			__obf_state_812_4:
				((Graphic)(image)).raycastTarget = (((byte)(0))) != 0;
				goto IL_0176;
			__obf_state_812_2:
				if ((UnityEngine.Object)(graphic) != (UnityEngine.Object)(image))
				{
					goto __obf_state_812_9;
				}
				return;
			__obf_state_812_6:
				image = ((GameObject)(OwnerGameObject)).GetComponent<Image>();
				if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
				{
					goto __obf_state_812_4;
				}
				goto IL_0176;
			__obf_state_812_0:
				graphic = ((GameObject)(OwnerGameObject)).GetComponent<Graphic>();
				if ((UnityEngine.Object)(graphic) != (UnityEngine.Object)(null))
				{
					goto __obf_state_812_2;
				}
				return;
			__obf_state_812_8:
				{
					if (((Behaviour)(graphicRaycaster)).enabled)
					{
						goto __obf_state_812_5;
					}
					goto IL_00fc;
				}
			IL_00fc:
				goto __obf_state_812_6;
			IL_0176:
				goto __obf_state_812_0;


		}

		protected override void OnEnable()
		{
			((CommonTips_SmallPanel)(this)).DisableRaycastBlocking();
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
					goto IL_0022;
				case 0:
					((CommonTipsItem)(currentTipItem)).KillAnimation();
					currentTipItem = null;
					goto IL_0022;
				case 1:
					{
						List<CommonTipsItem>.Enumerator enumerator = pool.GetEnumerator();
						try
						{
							while (true)
							{
								IL_009c:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 3:
										UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(current)).gameObject));
										break;
									case 0:
										if ((UnityEngine.Object)(((UnityEngine.Component)(current)).gameObject) != (UnityEngine.Object)(null))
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
										goto end_IL_0074;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_009c;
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
					IL_0022:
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

		private CommonTipsItem GetOrCreateTipItem()
		{
			int num = 12;
			CommonTipsItem commonTipsItem = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(commonTipsItem) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num = ((!(UnityEngine.Object)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform) == (UnityEngine.Object)(null)) ? 5 : 8);
					continue;
				case 7:
					Log.Warning((string)("CommonTips_SmallPanel: 模板是激活状态，将其隐藏"));
					((GameObject)(((UnityEngine.Component)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00de;
				case 3:
					((GameObject)(((UnityEngine.Component)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_016e;
				case 5:
					if (((GameObject)(((UnityEngine.Component)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).activeSelf)
					{
						num = 3;
						continue;
					}
					goto IL_016e;
				default:
					commonTipsItem = null;
					if ((UnityEngine.Object)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					goto IL_00de;
				case 13:
					commonTipsItem = pool[ExprUtility.Multiply((-1691519837), (0))];
					pool.RemoveAt(0);
					Log.Info((string)("CommonTips_SmallPanel: 从对象池获取飘窗实例"));
					goto IL_0254;
				case 2:
					((CommonTipsItem)(commonTipsItem)).Reset();
					((GameObject)(((UnityEngine.Component)(commonTipsItem)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					break;
				case 8:
					Log.Error((string)("CommonTips_SmallPanel: u_ComRT_TipsRectTransform 为空"));
					return null;
				case 6:
					Log.Info((string)($"CommonTips_SmallPanel: 创建新的飘窗实例, tipGO.activeSelf={((GameObject)(gameObject)).activeSelf}"));
					goto IL_0254;
				case 10:
					gameObject = UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject), (Transform)(((CommonTips_SmallPanelBase)(this)).u_ComRT_OriginRectTransform));
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					commonTipsItem = ((GameObject)(gameObject)).GetComponent<CommonTipsItem>();
					if ((UnityEngine.Object)(commonTipsItem) == (UnityEngine.Object)(null))
					{
						num = 11;
						continue;
					}
					goto IL_02bc;
				case 9:
					if (((GameObject)(((UnityEngine.Component)(((CommonTips_SmallPanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).activeSelf)
					{
						num = 7;
						continue;
					}
					goto IL_00de;
				case 1:
					num = ((pool.Count <= 0) ? 4 : 13);
					continue;
				case 11:
					{
						commonTipsItem = ((GameObject)(gameObject)).AddComponent<CommonTipsItem>();
						goto IL_02bc;
					}
					IL_016e:
					num = 10;
					continue;
					IL_00de:
					num = 1;
					continue;
					IL_02bc:
					num = 6;
					continue;
					IL_0254:
					num = 0;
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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 7:
						((GameObject)(((UnityEngine.Component)(tipItem)).gameObject)).SetActive((((byte)(0))) != 0);
						num = ((pool.Count >= 5) ? 1 : 4);
						break;
					default:
						num = ((UnityEngine.Object)(tipItem) == (UnityEngine.Object)(null) ? 3 : 5);
						break;
					case 4:
						pool.Add(tipItem);
						return;
					case 5:
						if ((UnityEngine.Object)(tipItem) == (UnityEngine.Object)(currentTipItem))
						{
							num = 2;
							break;
						}
						goto IL_002e;
					case 0:
						((CommonTipsItem)(tipItem)).KillAnimation();
						if ((UnityEngine.Object)(((UnityEngine.Component)(tipItem)).gameObject) != (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						return;
					case 2:
						currentTipItem = null;
						goto IL_002e;
					case 1:
						UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(tipItem)).gameObject));
						return;
					case 3:
						{
							Log.Warning((string)("CommonTips_SmallPanel: OnTipComplete tipItem 为空"));
							return;
						}
						IL_002e:
						num = 0;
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
				Log.Error((string)($"CommonTips_SmallPanel: OnTipComplete 发生异常: {arg}"));
			}
		}
	}
}
