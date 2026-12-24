namespace VGame.YIUI.Common
{
	public sealed class MemoryCoverComp : MemoryCoverCompBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnMemoryCardStatusClick>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryCoverComp <>4__this;

			public CultivationStatusBrief brief;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryCoverComp memoryCoverComp = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((MemoryCoverComp)(memoryCoverComp)).ShowStatusDetail((((MemoryCoverComp)(memoryCoverComp)).IndexOf((CultivationStatusBrief)(brief))));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fb;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fb;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00fb:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PlayHideAnimation>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryCoverComp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryCoverComp memoryCoverComp = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0059;
						default:
							eTTask = ((ETTask)(((CommonStatusTips)(((MemoryCoverCompBase)(memoryCoverComp)).u_UICommonStatusTips)).CloseTips())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0059;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((GameObject)(((UnityEngine.Component)(((MemoryCoverCompBase)(memoryCoverComp)).u_ComButton_StatusDetailMaskRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_0059:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PlayHideOneAnimation>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryCoverComp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryCoverComp memoryCoverComp = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						IEnumerator<CultivationStatusBrief> enumerator = memoryCoverComp._briefs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0083:
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num2 = 0;
											continue;
										}
										goto end_IL_0067;
									}
									((ETTask)(((CultivationStatusBrief)(enumerator.Current)).PlayHideAnimation())).Coroutine();
									goto IL_0083;
									continue;
									end_IL_0067:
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
								if (num < 0)
								{
									enumerator?.Dispose();
								}
								break;
							}
						}
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0153;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((MemoryCoverCompBase)(memoryCoverComp)).u_ComMemoryCoverCompUIAnimationAdapter)).Play((string)("UI_CultivationSettlement_ScreenShowView_Hide"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0153;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0153:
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
		private struct <PlayShowOneAnimation>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryCoverComp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryCoverComp memoryCoverComp = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						IEnumerator<CultivationStatusBrief> enumerator = memoryCoverComp._briefs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0078:
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num2 = 0;
											continue;
										}
										goto end_IL_0067;
									}
									((ETTask)(((CultivationStatusBrief)(enumerator.Current)).PlayShowAnimation())).Coroutine();
									goto IL_0078;
									continue;
									end_IL_0067:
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
								if (num < 0)
								{
									enumerator?.Dispose();
								}
								break;
							}
						}
						num2 = 1;
					}
					else
					{
						num2 = 2;
					}
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((MemoryCoverCompBase)(memoryCoverComp)).u_ComMemoryCoverCompUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0124;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0124;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0124:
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
		private struct <UpdateMemoryCard>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryCoverComp <>4__this;

			public MemoryCardBriefData cardInfo;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryCoverComp memoryCoverComp = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((MemoryCardComponent)(((Entity)(YIUIComponent.ClientScene)).MemoryCardComp())).SetMemoryCardImageForCycleScript((RawImage)(((MemoryCoverCompBase)(memoryCoverComp)).u_ComImg_MemoryCardRawImage), (MemoryCardBriefData)(cardInfo), (RectTransform)(((MemoryCoverCompBase)(memoryCoverComp)).u_ComMaskRectTransform), (Func<bool>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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

		private static int ShowOneHash = Animator.StringToHash((string)("Show1"));

		private PooledUIElementCollection<CultivationStatusBrief> _briefs;

		private List<MemoryCardStatusData> _memoryCardStatusDatas = new List<MemoryCardStatusData>();

		private int curOpenStatusDetailIndex = -1;

		protected override void Initialize()
		{
			((UIBase)(((MemoryCoverCompBase)(this)).u_UICommonStatusTips)).SetActive((((byte)(0))) != 0);
			_briefs = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<CultivationStatusBrief>((UIBase)(this));
		}

		[AsyncStateMachine(typeof(<PlayShowOneAnimation>d__5))]
		public unsafe ETTask PlayShowOneAnimation()
		{
			<PlayShowOneAnimation>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideOneAnimation>d__6))]
		public unsafe ETTask PlayHideOneAnimation()
		{
			<PlayHideOneAnimation>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickStatusMaskAction()
		{
			((ETTask)(((MemoryCoverComp)(this)).PlayHideAnimation())).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__8))]
		private unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnMemoryCardStatusClick>d__9))]
		private unsafe ETTask OnMemoryCardStatusClick(MemoryCardStatusData data, CultivationStatusBrief brief)
		{
			<OnMemoryCardStatusClick>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.brief = brief;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int IndexOf(CultivationStatusBrief brief)
		{
			int num2 = default;
						goto __obf_state_1292_default;
			__obf_state_1292_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0020;
			__obf_state_1292_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0020;
			__obf_state_1292_3:
				if (num2 < ((PooledUIElementCollection<CultivationStatusBrief>)(_briefs)).Count)
				{
					goto __obf_state_1292_0;
				}
				return -1;
			__obf_state_1292_0:
				{
					if (((PooledUIElementCollection<CultivationStatusBrief>)(_briefs))[(num2)] == brief)
					{
						return num2;
					}
					goto __obf_state_1292_1;
				}
			IL_0020:
				goto __obf_state_1292_3;


		}

		private void ShowStatusDetail(int index)
		{
			int num = 1;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (index >= _memoryCardStatusDatas.Count)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					num = (((UIBase)(((MemoryCoverCompBase)(this)).u_UICommonStatusTips)).ActiveSelf ? 0 : 3);
					break;
				case 2:
					vector = new Vector2(1913848805, 1608264047);
					num = ((curOpenStatusDetailIndex == index) ? 5 : 6);
					break;
				case 4:
					if (index < ((PooledUIElementCollection<CultivationStatusBrief>)(_briefs)).Count)
					{
						num = 7;
						break;
					}
					return;
				case 6:
				{
					curOpenStatusDetailIndex = index;
					((GameObject)(((UnityEngine.Component)(((MemoryCoverCompBase)(this)).u_ComButton_StatusDetailMaskRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIBase)(((MemoryCoverCompBase)(this)).u_UICommonStatusTips)).SetActive((((byte)(1))) != 0);
					((Transform)(((MemoryCoverCompBase)(this)).u_UICommonStatusTips.OwnerRectTransform)).position = (((Transform)(((PooledUIElementCollection<CultivationStatusBrief>)(_briefs))[(index)].OwnerRectTransform)).position);
					RectTransform ownerRectTransform = ((MemoryCoverCompBase)(this)).u_UICommonStatusTips.OwnerRectTransform;
					((RectTransform)(ownerRectTransform)).anchoredPosition = ((((RectTransform)(ownerRectTransform)).anchoredPosition) + (vector));
					((CommonStatusTips)(((MemoryCoverCompBase)(this)).u_UICommonStatusTips)).OpenTips((MemoryCardStatusData)(_memoryCardStatusDatas[curOpenStatusDetailIndex]), (2));
					return;
				}
				default:
					if (index >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					return;
				case 0:
					((ETTask)(((CommonStatusTips)(((MemoryCoverCompBase)(this)).u_UICommonStatusTips)).CloseTips())).Coroutine();
					return;
				case 3:
					((GameObject)(((UnityEngine.Component)(((MemoryCoverCompBase)(this)).u_ComButton_StatusDetailMaskRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((CommonStatusTips)(((MemoryCoverCompBase)(this)).u_UICommonStatusTips)).OpenTips((MemoryCardStatusData)(_memoryCardStatusDatas[curOpenStatusDetailIndex]), (2));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<UpdateMemoryCard>d__12))]
		private unsafe ETTask UpdateMemoryCard(MemoryCardBriefData cardInfo)
		{
			<UpdateMemoryCard>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cardInfo = cardInfo;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Open(MemoryCardDetailData memoryCard)
		{
			switch ((memoryCard != null) ? 1 : 0)
			{
			default:
			{
				MemoryCardBriefData memoryCardBriefData = ((MemoryCardDetailData)(memoryCard)).BriefData;
				((MemoryCoverComp)(this)).UpdateData((MemoryCardBriefData)(memoryCardBriefData));
				break;
			}
			case 0:
				Log.Warning((string)("yiuiCmp无数据"));
				break;
			}
		}

		private void UpdateData(MemoryCardBriefData cardInfo)
		{
			(string, string) tuple = default;
						goto __obf_state_1293_default;
			__obf_state_1293_3:
				((ETTask)(((Image)(((MemoryCoverCompBase)(this)).u_ComTeamImgImage)).SetImageSpriteByIconStr((string)(tuple.Item2), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
				goto IL_0231;
			__obf_state_1293_0:
				((UIDataValueBase<string>)(((MemoryCoverCompBase)(this)).u_DataRankingText)).SetValue((string)(Lang.GetText((((MemoryCardBriefData)(cardInfo)).ResultName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)(0))) != 0, (((byte)(1))) != 0);
				goto IL_0252;
			__obf_state_1293_default:
				((Item_CultivationScore)(((MemoryCoverCompBase)(this)).u_UIItem_CultivationScore)).SetItemData((((MemoryCardBriefData)(cardInfo)).Rating.Score), (string)(Lang.GetText((((MemoryCardBriefData)(cardInfo)).Rating.NameTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((MemoryCardBriefData)(cardInfo)).Rating.Level), (((MemoryCardBriefData)(cardInfo)).ScriptID));
				((MemoryCoverComp)(this)).UpdateStatuses((MemoryCardBriefData)(cardInfo));
				((UIDataValueBase<bool>)(((MemoryCoverCompBase)(this)).u_DataWin)).SetValue(((((MemoryCardBriefData)(cardInfo)).FinalSuccess ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (((byte)(1))) != 0);
				tuple = CultivationUtil.GetTeamNameConfig((((MemoryCardBriefData)(cardInfo)).TeamID));
				if (!string.IsNullOrEmpty(Lang.GetText((((MemoryCardBriefData)(cardInfo)).ResultName), (((byte)(0))) != 0)))
				{
					goto __obf_state_1293_0;
				}
				goto IL_0252;
			__obf_state_1293_2:
				if (!string.IsNullOrEmpty(tuple.Item2))
				{
					goto __obf_state_1293_3;
				}
				goto IL_0231;
			__obf_state_1293_6:
				((UIDataValueBase<string>)(((MemoryCoverCompBase)(this)).u_DataTeamNameText)).SetValue((string)(tuple.Item1), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_023c;
			__obf_state_1293_4:
				if (!string.IsNullOrEmpty(tuple.Item1))
				{
					goto __obf_state_1293_6;
				}
				goto IL_023c;
			__obf_state_1293_5:
				{
					((ETTask)(((MemoryCoverComp)(this)).UpdateMemoryCard((MemoryCardBriefData)(cardInfo)))).Coroutine();
					return;
				}
			IL_0252:
				goto __obf_state_1293_4;
			IL_023c:
				goto __obf_state_1293_2;
			IL_0231:
				goto __obf_state_1293_5;


		}

		private void UpdateStatuses(MemoryCardBriefData cardInfo)
		{
			_memoryCardStatusDatas = ((MemoryCardBriefData)(cardInfo)).Statuses;
			((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<MemoryCardStatusData>)(_memoryCardStatusDatas), (PooledUIElementCollection<CultivationStatusBrief>)(_briefs), (Action<MemoryCardStatusData, CultivationStatusBrief, int>)(new Action<MemoryCardStatusData, CultivationStatusBrief, int>(SetStatusBriefDataAction)), (RectTransform)(((MemoryCoverCompBase)(this)).u_ComContainer_StatusesRectTransform), (default)))).Coroutine();
			((GameObject)(((UnityEngine.Component)(((MemoryCoverCompBase)(this)).u_ComNode_NoneRectTransform)).gameObject)).SetActive((((((_memoryCardStatusDatas.Count > 0) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void SetStatusBriefDataAction(MemoryCardStatusData data, CultivationStatusBrief item, int index)
		{
			((CultivationStatusBriefBase)(item)).u_ComCultivationStatusBriefUIButton.btnAudioId = 30040;
			((CultivationStatusBrief)(item)).SetMemoryCardStatusClick((Func<MemoryCardStatusData, CultivationStatusBrief, ETTask>)(new Func<MemoryCardStatusData, CultivationStatusBrief, ETTask>(OnMemoryCardStatusClick)));
			((CultivationStatusBrief)(item)).UpdateMemoryCardStatus((MemoryCardStatusData)(data));
		}
	}
}
