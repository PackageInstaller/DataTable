namespace VGame.YIUI.NewbieGuideStyle
{
	public sealed class NewbieGuideStyleItem : NewbieGuideStyleItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnimation>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStyleItem <>4__this;

			public ETCancellationToken cancellationToken;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStyleItem newbieGuideStyleItem = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0183;
					}
					int num2 = 2;
					string text = default;
					string text2 = default;
					UIAnimationAdapter uIAnimationAdapter = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							text = "UI_Item_NewbieGuide_Finger_Hide";
							goto IL_00df;
						case 3:
							text = "UI_Item_NewbieGuide_Point_Hide";
							goto IL_00df;
						default:
							newbieGuideStyleItem._moveGeneration += ExprUtility.Xor((-2097817526), (-2097817525));
							newbieGuideStyleItem._imageGeneration += 1;
							newbieGuideStyleItem._placementData = null;
							if (!(UnityEngine.Object)(newbieGuideStyleItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0034;
						case 1:
							text2 = text;
							uIAnimationAdapter = ((NewbieGuideStyleItem)(newbieGuideStyleItem)).GetPictureAnimationAdapter();
							break;
						case 5:
						{
							EGuidePictureType currentPictureType = newbieGuideStyleItem._currentPictureType;
							switch (currentPictureType - (1))
							{
							case EGuidePictureType.None:
								num2 = 3;
								continue;
							case EGuidePictureType.Point:
								num2 = 6;
								continue;
							case EGuidePictureType.Finger:
								num2 = 4;
								continue;
							}
							text = null;
							goto IL_00df;
						}
						case 0:
							if (!((GameObject)(newbieGuideStyleItem.OwnerGameObject)).activeInHierarchy)
							{
								goto end_IL_0034;
							}
							num2 = 5;
							continue;
						case 4:
							{
								text = "UI_Item_NewbieGuide_Arrow_Hide";
								goto IL_00df;
							}
							IL_00df:
							num2 = 1;
							continue;
						}
						goto IL_0183;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_0183:
					try
					{
						List<ETTask> list = default;
						if (num != 0)
						{
							switch (0)
							{
							}
							<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
						}
						try
						{
							num2 = ((num != 0) ? 5 : 4);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 6:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 3:
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 6;
										continue;
									}
									goto IL_033c;
								case 2:
									list.Add(((UIAnimationAdapter)(uIAnimationAdapter)).Play((string)(text2), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(cancellationToken), (1913848805), (((byte)(0))) != 0));
									goto IL_01ed;
								default:
									list.Add(((NewbieGuideStyleItem)(newbieGuideStyleItem)).PlayItemAnimationAsync((string)("UI_NewbieGuideStyleItem_Hide"), (ETCancellationToken)(cancellationToken)));
									if (text2 != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_01ed;
								case 1:
									if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
									{
										num2 = 2;
										continue;
									}
									goto IL_01ed;
								case 4:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_033c;
								case 0:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_033c:
									num2 = 0;
									continue;
									IL_01ed:
									num2 = 3;
									continue;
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
								case 1:
									((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
							<__tasks>5__2 = default;
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
							Log.Error((Exception)(ex));
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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
		private struct <PlayItemAnimationAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStyleItem <>4__this;

			public string animationName;

			public ETCancellationToken cancellationToken;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStyleItem newbieGuideStyleItem = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0071;
					}
					switch (0)
					{
					}
					UIAnimationAdapter uIAnimationAdapter = ((NewbieGuideStyleItemBase)(newbieGuideStyleItem)).u_ComNewbieGuideStyleItemUIAnimationAdapter;
					if (!(UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
					{
						goto IL_0071;
					}
					goto end_IL_002b;
					IL_0071:
					try
					{
						int num2 = ((num != 0) ? 0 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).Play((string)(animationName), (((byte)(1))) != 0, (0), (((animationName == "UI_NewbieGuideStyleItem_Show") ? ((byte)1) : ((byte)0))) != 0, (0), (ETCancellationToken)(cancellationToken), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0111;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0111;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0111:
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
						default:
							Log.Error((Exception)(ex));
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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
		private struct <PlayPictureShowAnimationAsync>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStyleItem <>4__this;

			public int imageGeneration;

			private GameObject <instance>5__2;

			private EGuidePictureType <pictureType>5__3;

			private UIAnimationAdapter <adapter>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStyleItem newbieGuideStyleItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 16 : 11);
					EGuidePictureType eGuidePictureType = default;
					string text = default;
					ETTask eTTask = default;
					string text2 = default;
					while (true)
					{
						switch (num2)
						{
						case 19:
							if (eGuidePictureType == (EGuidePictureType)3)
							{
								num2 = 5;
								continue;
							}
							text = null;
							goto IL_02c2;
						case 4:
							eGuidePictureType = <pictureType>5__3;
							num2 = ((eGuidePictureType == (EGuidePictureType)(1)) ? 1 : 19);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							text2 = text;
							if (text2 != null)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						case 5:
							text = "UI_Item_NewbieGuide_Arrow_Loop";
							goto IL_02c2;
						case 2:
							eTTask = ((ETTask)(((UIAnimationAdapter)(<adapter>5__4)).Play((string)(text2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							break;
						case 8:
							text = "UI_Item_NewbieGuide_Point_Show";
							goto IL_0283;
						case 15:
							text = "UI_Item_NewbieGuide_Arrow_Show";
							goto IL_0283;
						case 1:
							text = "UI_Item_NewbieGuide_Point_Loop";
							goto IL_02c2;
						default:
							num2 = ((num != (1)) ? 17 : 9);
							continue;
						case 17:
							<instance>5__2 = newbieGuideStyleItem._pictureInstance;
							<pictureType>5__3 = newbieGuideStyleItem._currentPictureType;
							<adapter>5__4 = ((NewbieGuideStyleItem)(newbieGuideStyleItem)).GetPictureAnimationAdapter();
							if ((UnityEngine.Object)(<adapter>5__4) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 0;
							continue;
						case 7:
							eGuidePictureType = <pictureType>5__3;
							num2 = ((eGuidePictureType != (EGuidePictureType)(1)) ? 18 : 8);
							continue;
						case 0:
							if (!((NewbieGuideStyleItem)(newbieGuideStyleItem)).IsPictureAnimationCurrent((GameObject)(<instance>5__2), (imageGeneration)))
							{
								goto end_IL_0037;
							}
							num2 = 7;
							continue;
						case 13:
							((ETTask)(eTTask)).GetResult();
							if (((NewbieGuideStyleItem)(newbieGuideStyleItem)).IsPictureAnimationCurrent((GameObject)(<instance>5__2), (imageGeneration)))
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0037;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e0;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 12:
						{
							string text3 = text;
							eTTask = ((ETTask)(((UIAnimationAdapter)(<adapter>5__4)).Play((string)(text3), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01e0;
						}
						case 18:
							{
								if (eGuidePictureType != (EGuidePictureType)3)
								{
									text = "UI_Item_NewbieGuide_Finger_Begin";
									goto IL_0283;
								}
								num2 = 15;
								continue;
							}
							IL_0283:
							num2 = 12;
							continue;
							IL_01e0:
							num2 = 13;
							continue;
							IL_02c2:
							num2 = 14;
							continue;
						}
						num2 = 10;
						continue;
						end_IL_0037:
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
					<instance>5__2 = null;
					<adapter>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<instance>5__2 = null;
				<adapter>5__4 = null;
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
		private struct <Refresh>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideCompositePresent data;

			public NewbieGuideStyleItem <>4__this;

			public Rect? targetLocalRect;

			public Rect? endTargetLocalRect;

			private bool <keepPictureAnimation>5__2;

			private int <imageGeneration>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStyleItem newbieGuideStyleItem = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_03de;
					}
					int num2 = 12;
					ref <Refresh>d__18 reference2 = default;
					ref <Refresh>d__18 reference5 = default;
					ETTask eTTask = default;
					bool flag = default;
					int num5 = default;
					ref <Refresh>d__18 reference3 = default;
					int num4 = default;
					while (true)
					{
						ref <Refresh>d__18 reference6;
						int num6;
						int num3;
						ref <Refresh>d__18 reference;
						switch (num2)
						{
						case 19:
							reference6 = ref reference2;
							num6 = 0;
							goto IL_03bf;
						case 5:
							num3 = 0;
							goto IL_03cf;
						case 0:
							reference = ref reference2;
							if (data.PictureType == newbieGuideStyleItem._currentPictureType)
							{
								reference2 = ref reference;
								num2 = 3;
								continue;
							}
							goto IL_03b1;
						case 3:
						{
							ref <Refresh>d__18 reference4 = ref reference2;
							if (!(UnityEngine.Object)(newbieGuideStyleItem._pictureInstance) != (UnityEngine.Object)(null))
							{
								reference5 = ref reference4;
								num2 = 8;
							}
							else
							{
								reference5 = ref reference4;
								num2 = 7;
							}
							continue;
						}
						case 14:
							if (newbieGuideStyleItem._placementData != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_00ae;
						case 6:
							num3 = (((string.IsNullOrEmpty(NewbieGuideStyleItem.ResolvePicturePrefabPath((EGuidePictureType)((int)data.PictureType))) ? 1 : 0) == 0) ? 1 : 0);
							goto IL_03cf;
						case 16:
							eTTask = ((NewbieGuideStyleItem)(newbieGuideStyleItem)).RefreshImage((GuideCompositePresent)(data));
							<imageGeneration>5__3 = newbieGuideStyleItem._imageGeneration;
							break;
						case 8:
							reference6 = ref reference5;
							num6 = (string.IsNullOrEmpty(NewbieGuideStyleItem.ResolvePicturePrefabPath((EGuidePictureType)((int)data.PictureType))) ? 1 : 0);
							goto IL_03bf;
						case 9:
							((UIBase)(newbieGuideStyleItem)).SetActive((((byte)(0))) != 0);
							newbieGuideStyleItem._moveGeneration += 1;
							newbieGuideStyleItem._followDelta = Vector2.zero;
							goto IL_022b;
						case 7:
							reference6 = ref reference5;
							num6 = 1;
							goto IL_03bf;
						case 4:
							newbieGuideStyleItem._imageGeneration += 1;
							goto end_IL_0037;
						case 11:
							if ((UnityEngine.Object)(newbieGuideStyleItem._pictureInstance) == (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							goto IL_00ae;
						case 1:
							reference = ref reference2;
							if (data == newbieGuideStyleItem._placementData)
							{
								reference2 = ref reference;
								num2 = 2;
								continue;
							}
							goto IL_03b1;
						case 17:
							newbieGuideStyleItem._placementData = data;
							newbieGuideStyleItem._placementTargetRect = targetLocalRect;
							newbieGuideStyleItem._placementEndRect = endTargetLocalRect;
							if (data != null)
							{
								if (flag)
								{
									goto end_IL_0037;
								}
								num2 = 16;
								continue;
							}
							num2 = 4;
							continue;
						case 2:
							reference = ref reference2;
							if (((GameObject)(newbieGuideStyleItem.OwnerGameObject)).activeSelf)
							{
								reference2 = ref reference;
								num2 = 0;
								continue;
							}
							goto IL_03b1;
						case 13:
							flag = (byte)num5 != 0;
							if (!<keepPictureAnimation>5__2)
							{
								num2 = 9;
								continue;
							}
							goto IL_022b;
						case 15:
							reference3.<keepPictureAnimation>5__2 = (byte)num4 != 0;
							if (data != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_00ae;
						case 10:
							if (data.PictureType == newbieGuideStyleItem._currentPictureType)
							{
								num2 = 6;
								continue;
							}
							goto IL_00ae;
						default:
							reference = ref this;
							if (data != null)
							{
								reference2 = ref reference;
								num2 = 1;
								continue;
							}
							goto IL_03b1;
						case 18:
							{
								if (!((GameObject)(newbieGuideStyleItem.OwnerGameObject)).activeSelf)
								{
									num2 = 11;
									continue;
								}
								goto IL_00ae;
							}
							IL_00ae:
							num2 = 5;
							continue;
							IL_03cf:
							num5 = num3;
							num2 = 13;
							continue;
							IL_03bf:
							num4 = num6;
							reference3 = ref reference6;
							num2 = 15;
							continue;
							IL_03b1:
							reference2 = ref reference;
							num2 = 19;
							continue;
							IL_022b:
							num2 = 17;
							continue;
						}
						goto IL_03de;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_03de:
					try
					{
						num2 = ((num != 0) ? 1 : 0);
						ETTask eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0461;
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
								return;
							case 0:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0461;
							case 2:
								{
									((ETTask)(eTTask2)).GetResult();
									break;
								}
								IL_0461:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					catch (Exception)
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (<imageGeneration>5__3 == newbieGuideStyleItem._imageGeneration)
								{
									goto IL_04fb;
								}
								break;
							case 0:
								newbieGuideStyleItem._placementData = null;
								break;
							}
							break;
							IL_04fb:
							num2 = 0;
						}
						throw;
					}
					if (newbieGuideStyleItem != null)
					{
						num2 = 1;
						Vector2 vector = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								if (!<keepPictureAnimation>5__2)
								{
									num2 = 7;
									continue;
								}
								break;
							case 9:
								((UIBase)(newbieGuideStyleItem)).SetActive((((byte)(0))) != 0);
								break;
							case 4:
								if (newbieGuideStyleItem._placementData.MoveDurationMs > 0)
								{
									num2 = 8;
									continue;
								}
								goto IL_06da;
							case 8:
								((RectTransform)(newbieGuideStyleItem.OwnerRectTransform)).anchoredPosition = (vector);
								goto IL_06da;
							default:
								if ((UnityEngine.Object)(newbieGuideStyleItem.OwnerRectTransform) == (UnityEngine.Object)(null))
								{
									break;
								}
								num2 = 0;
								continue;
							case 2:
								((NewbieGuideStyleItem)(newbieGuideStyleItem)).RefreshBubble((GuideCompositePresent)(newbieGuideStyleItem._placementData));
								((NewbieGuideStyleItem)(newbieGuideStyleItem)).ApplyPictureRotation((newbieGuideStyleItem._placementData.Rotation));
								((UIBase)(newbieGuideStyleItem)).SetActive((((byte)(1))) != 0);
								vector = ((RectTransform)(newbieGuideStyleItem.OwnerRectTransform)).anchoredPosition;
								num2 = (((NewbieGuideStyleItem)(newbieGuideStyleItem)).TryFitSelfSize() ? 3 : 9);
								continue;
							case 3:
								if (<keepPictureAnimation>5__2)
								{
									num2 = 4;
									continue;
								}
								goto IL_06da;
							case 0:
								if (<imageGeneration>5__3 != newbieGuideStyleItem._imageGeneration)
								{
									break;
								}
								num2 = 6;
								continue;
							case 7:
								((ETTask)(((NewbieGuideStyleItem)(newbieGuideStyleItem)).RunPresentationAsync((<imageGeneration>5__3), (newbieGuideStyleItem._moveGeneration)))).Coroutine();
								break;
							case 6:
								{
									if (newbieGuideStyleItem._placementData != null)
									{
										num2 = 2;
										continue;
									}
									break;
								}
								IL_06da:
								num2 = 5;
								continue;
							}
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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
		private struct <RefreshImage>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStyleItem <>4__this;

			public GuideCompositePresent data;

			private RectTransform <root>5__2;

			private int <gen>5__3;

			private string <prefabPath>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStyleItem newbieGuideStyleItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 16 : 21);
					RectTransform rectTransform = default;
					ETTask<GameObject> eTTask = default;
					GameObject gameObject = default;
					GameObject gameObject2 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							if (!(UnityEngine.Object)(newbieGuideStyleItem.OwnerRectTransform) == (UnityEngine.Object)(null))
							{
								num2 = 14;
								continue;
							}
							goto IL_0420;
						case 19:
							((RectTransform)(rectTransform)).anchoredPosition3D = (Vector3.zero);
							((Transform)(rectTransform)).localScale = (Vector3.one);
							goto IL_00e2;
						case 3:
							eTTask = ((ETTask<GameObject>)(ResManager.InstantiatePrefabAsync((GameObject)(gameObject), (Transform)(<root>5__2), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0548;
						case 4:
							UnityEngine.Debug.LogWarning(($"[新手引导] 引导图片预制体加载失败 type:{data.PictureType} path:{<prefabPath>5__4}"));
							break;
						case 25:
							eTTask = ((ETTask<GameObject>)(ResManager.LoadAsync<GameObject>((string)(<prefabPath>5__4)))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_0140;
						case 6:
							if (data.PictureType == newbieGuideStyleItem._currentPictureType)
							{
								num2 = 24;
								continue;
							}
							goto IL_021a;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 26:
							gameObject = ((ETTask<GameObject>)(eTTask)).GetResult();
							if (newbieGuideStyleItem != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 8:
							newbieGuideStyleItem._pictureInstance = gameObject2;
							rectTransform = ((GameObject)(gameObject2)).transform as RectTransform;
							num2 = (((object)rectTransform == null) ? 2 : 19);
							continue;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 15 : 13);
							continue;
						case 0:
							num2 = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 3 : 4);
							continue;
						case 2:
							((Transform)(((GameObject)(gameObject2)).transform)).localPosition = (Vector3.zero);
							goto IL_00e2;
						case 17:
							((NewbieGuideStyleItem)(newbieGuideStyleItem)).ApplyPictureRotation((data.Rotation));
							break;
						case 23:
							UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject2));
							break;
						case 11:
							gameObject2 = ((ETTask<GameObject>)(eTTask)).GetResult();
							if (newbieGuideStyleItem != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_0420;
						case 1:
							if ((UnityEngine.Object)(newbieGuideStyleItem.OwnerRectTransform) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 12;
							continue;
						case 16:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0140;
						case 14:
							if (<gen>5__3 == newbieGuideStyleItem._imageGeneration)
							{
								num2 = 20;
								continue;
							}
							goto IL_0420;
						case 7:
							if (!(UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 23;
							continue;
						case 15:
							<root>5__2 = newbieGuideStyleItem.OwnerRectTransform;
							if (!(UnityEngine.Object)(<root>5__2) == (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							break;
						case 20:
							if (!(UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							break;
						case 12:
							if (<gen>5__3 == newbieGuideStyleItem._imageGeneration)
							{
								num2 = 0;
								continue;
							}
							break;
						case 5:
							<gen>5__3 = (newbieGuideStyleItem._imageGeneration += 1);
							((NewbieGuideStyleItem)(newbieGuideStyleItem)).DestroyPictureInstance();
							newbieGuideStyleItem._currentPictureType = data.PictureType;
							<prefabPath>5__4 = NewbieGuideStyleItem.ResolvePicturePrefabPath((EGuidePictureType)((int)data.PictureType));
							if (string.IsNullOrEmpty(<prefabPath>5__4))
							{
								break;
							}
							num2 = 25;
							continue;
						case 22:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 24:
							if ((UnityEngine.Object)(newbieGuideStyleItem._pictureInstance) != (UnityEngine.Object)(null))
							{
								num2 = 17;
								continue;
							}
							goto IL_021a;
						case 13:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0548;
						case 18:
							{
								((NewbieGuideStyleItem)(newbieGuideStyleItem)).ApplyPictureRotation((data.Rotation));
								break;
							}
							IL_0420:
							num2 = 7;
							continue;
							IL_0548:
							num2 = 11;
							continue;
							IL_00e2:
							num2 = 18;
							continue;
							IL_021a:
							num2 = 5;
							continue;
							IL_0140:
							num2 = 26;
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
					<root>5__2 = null;
					<prefabPath>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<root>5__2 = null;
				<prefabPath>5__4 = null;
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
		private struct <RunMoveOnceAsync>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStyleItem <>4__this;

			public int generation;

			public int durationMs;

			public Vector2 startPos;

			public Vector2 endPos;

			private RectTransform <rect>5__2;

			private float <duration>5__3;

			private float <elapsed>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStyleItem newbieGuideStyleItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 12);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (generation == newbieGuideStyleItem._moveGeneration)
							{
								num2 = 9;
								continue;
							}
							break;
						default:
							<rect>5__2 = newbieGuideStyleItem.OwnerRectTransform;
							if ((UnityEngine.Object)(<rect>5__2) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 6;
							continue;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0224;
						case 3:
							<elapsed>5__4 += Time.deltaTime;
							((RectTransform)(<rect>5__2)).anchoredPosition = ((Vector2.Lerp((startPos), (endPos), (Mathf.Clamp01((<elapsed>5__4 / <duration>5__3))))) + (newbieGuideStyleItem._followDelta));
							((NewbieGuideStyleItem)(newbieGuideStyleItem)).ClampToParentRect();
							goto IL_0218;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (newbieGuideStyleItem != null)
							{
								num2 = 8;
								continue;
							}
							break;
						case 4:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0224;
						case 6:
							if (generation != newbieGuideStyleItem._moveGeneration)
							{
								break;
							}
							num2 = 13;
							continue;
						case 13:
							if (newbieGuideStyleItem._placementData == null)
							{
								break;
							}
							num2 = 11;
							continue;
						case 8:
							if (!(UnityEngine.Object)(<rect>5__2) == (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num2 = ((!(<elapsed>5__4 < <duration>5__3)) ? 10 : 4);
							continue;
						case 9:
							if (newbieGuideStyleItem._placementData != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 11:
							<duration>5__3 = (float)Mathf.Max((1), (durationMs)) / 474423589;
							<elapsed>5__4 = 1913848805;
							goto IL_0218;
						case 10:
							{
								((RectTransform)(<rect>5__2)).anchoredPosition = ((endPos) + (newbieGuideStyleItem._followDelta));
								((NewbieGuideStyleItem)(newbieGuideStyleItem)).ClampToParentRect();
								break;
							}
							IL_0218:
							num2 = 5;
							continue;
							IL_0224:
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
					<rect>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<rect>5__2 = null;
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
		private struct <RunPresentationAsync>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStyleItem <>4__this;

			public int imageGeneration;

			public int moveGeneration;

			private bool <firstCycle>5__2;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__3;

			private object <>u__1;

			private GuideCompositePresent <data>5__4;

			private Vector2 <startPos>5__5;

			private UIAnimationAdapter <adapter>5__6;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStyleItem newbieGuideStyleItem = <>4__this;
				try
				{
					List<ETTask> list = default;
					ETTask eTTask = default;
					List<ETTask> list2 = default;
					int num2;
					Vector2 vector5 = default;
					ref <RunPresentationAsync>d__24 reference3 = default;
					Vector2 vector3 = default;
					Vector2? vector2 = default;
					ref <RunPresentationAsync>d__24 reference5 = default;
					Vector2 vector6 = default;
					ref <RunPresentationAsync>d__24 reference2 = default;
					object obj2 = default;
					ref <RunPresentationAsync>d__24 reference6 = default;
					switch (num)
					{
					default:
						switch (0)
						{
						}
						<__tasks>5__3 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
						goto case 0;
					case 0:
						try
						{
							num2 = ((num != 0) ? 2 : 3);
							while (true)
							{
								switch (num2)
								{
								case 1:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0161;
								default:
									list.Add(((NewbieGuideStyleItem)(newbieGuideStyleItem)).PlayItemAnimationAsync((string)("UI_NewbieGuideStyleItem_Show"), (ETCancellationToken)(null)));
									list.Add(((NewbieGuideStyleItem)(newbieGuideStyleItem)).PlayPictureShowAnimationAsync((imageGeneration)));
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_0161;
								case 0:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0161:
									num2 = 0;
									continue;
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
										goto IL_01cb;
									}
									break;
								case 0:
									((IDisposable)<__tasks>5__3/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_01cb:
								num2 = 0;
							}
						}
						num2 = 23;
						goto IL_01f8;
					case 3:
						num2 = 18;
						goto IL_01f8;
					case 1:
						num2 = 9;
						goto IL_01f8;
					case 2:
						num2 = 10;
						goto IL_01f8;
					case 4:
						try
						{
							num2 = 3;
							while (true)
							{
								switch (num2)
								{
								case 4:
									num = (<>1__state = 4);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_08dd;
								default:
									num2 = ((num != 4) ? 1 : 2);
									continue;
								case 1:
									list2.Add(((UIAnimationAdapter)(<adapter>5__6)).Play((string)("UI_Item_NewbieGuide_Finger_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
									list2.Add(((NewbieGuideStyleItem)(newbieGuideStyleItem)).WaitMoveStayAsync((moveGeneration), (<data>5__4.MoveStayMs)));
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list2)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_08dd;
								case 0:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_08dd:
									num2 = 0;
									continue;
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
										goto IL_0a02;
									}
									break;
								case 1:
									((IDisposable)<__tasks>5__3/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0a02:
								num2 = 1;
							}
						}
						num2 = 10;
						goto IL_0a26;
					case 5:
						num2 = 1;
						goto IL_0a26;
					case 6:
						{
							num2 = 7;
							goto IL_0a26;
						}
						IL_0a80:
						num2 = 6;
						goto IL_0a26;
						IL_0a26:
						while (true)
						{
							switch (num2)
							{
							case 5:
								if (!((NewbieGuideStyleItem)(newbieGuideStyleItem)).IsPresentationCurrent((imageGeneration), (moveGeneration)))
								{
									goto end_IL_0042;
								}
								num2 = 3;
								continue;
							case 11:
								break;
							case 3:
								if (<data>5__4.MoveLoop <= 0)
								{
									goto end_IL_0042;
								}
								num2 = 8;
								continue;
							case 2:
								num = (<>1__state = 5);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 8:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0c2e;
							case 0:
								num = (<>1__state = 6);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								<__tasks>5__3 = default;
								goto IL_0a89;
							case 6:
								eTTask = ((ETTask)(((NewbieGuideStyleItem)(newbieGuideStyleItem)).WaitMoveStayAsync((moveGeneration), (<data>5__4.MoveStayMs)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0bd7;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0bd7;
							case 9:
								goto IL_0bfb;
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0c2e;
							case 4:
								{
									((ETTask)(eTTask)).GetResult();
									goto IL_0a89;
								}
								IL_0bd7:
								num2 = 4;
								continue;
								IL_0a89:
								num2 = 5;
								continue;
								IL_0c2e:
								num2 = 9;
								continue;
							}
							break;
						}
						if (((NewbieGuideStyleItem)(newbieGuideStyleItem)).IsPresentationCurrent((imageGeneration), (moveGeneration)))
						{
							num2 = 4;
							goto IL_01f8;
						}
						break;
						IL_01f8:
						while (true)
						{
							Vector2 vector4;
							ref <RunPresentationAsync>d__24 reference4;
							object obj;
							ref <RunPresentationAsync>d__24 reference;
							Vector2 vector;
							switch (num2)
							{
							case 1:
								eTTask = ((ETTask)(((NewbieGuideStyleItem)(newbieGuideStyleItem)).RunMoveOnceAsync((moveGeneration), (<startPos>5__5), (vector5), (<data>5__4.MoveDurationMs)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 20;
									continue;
								}
								goto IL_06f6;
							case 4:
								break;
							case 18:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0624;
							case 16:
								goto IL_036d;
							case 12:
								goto IL_0391;
							case 11:
								((ETTask)(eTTask)).GetResult();
								if (!((NewbieGuideStyleItem)(newbieGuideStyleItem)).IsPresentationCurrent((imageGeneration), (moveGeneration)))
								{
									goto end_IL_0042;
								}
								num2 = 22;
								continue;
							case 10:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_06f6;
							case 8:
								<firstCycle>5__2 = (byte)(0) != 0;
								if (!((NewbieGuideStyleItem)(newbieGuideStyleItem)).IsPresentationCurrent((imageGeneration), (moveGeneration)))
								{
									goto end_IL_0042;
								}
								num2 = 7;
								continue;
							case 0:
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 22:
								goto end_IL_01f8;
							case 24:
								reference3.<startPos>5__5 = vector3;
								((RectTransform)(newbieGuideStyleItem.OwnerRectTransform)).anchoredPosition = ((<startPos>5__5) + (newbieGuideStyleItem._followDelta));
								((NewbieGuideStyleItem)(newbieGuideStyleItem)).ClampToParentRect();
								if (!<firstCycle>5__2)
								{
									num2 = 21;
									continue;
								}
								goto IL_078a;
							case 7:
								vector2 = ((NewbieGuideStyleItem)(newbieGuideStyleItem)).CalcDockPosition((newbieGuideStyleItem._placementEndRect), (EGuideAnchorType)((int)<data>5__4.EndAnchor), (GuideVector2)(<data>5__4.EndOffset));
								if (vector2.HasValue)
								{
									vector4 = vector2.GetValueOrDefault();
									goto IL_07f3;
								}
								num2 = 14;
								continue;
							case 25:
								((ETTask)(eTTask)).GetResult();
								goto IL_078a;
							case 3:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 15:
								reference4 = ref reference5;
								obj = null;
								goto IL_081d;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0702;
							case 5:
								eTTask = ((ETTask)(((UIAnimationAdapter)(<adapter>5__6)).Play((string)("UI_Item_NewbieGuide_Finger_Release"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0624;
							default:
								goto IL_05f9;
							case 17:
							{
								vector5 = vector6;
								bool flag = <data>5__4.MoveDurationMs > 0;
								bool flag2 = newbieGuideStyleItem._currentPictureType == (EGuidePictureType)2;
								if (flag)
								{
									num2 = 1;
									continue;
								}
								if (!flag2)
								{
									goto end_IL_0042;
								}
								goto IL_06b5;
							}
							case 20:
								num = (<>1__state = 2);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								((ETTask)(eTTask)).GetResult();
								if (!((NewbieGuideStyleItem)(newbieGuideStyleItem)).IsPresentationCurrent((imageGeneration), (moveGeneration)))
								{
									goto end_IL_0042;
								}
								goto IL_06b5;
							case 14:
								vector4 = NewbieGuideStyleItem.ToV2((GuideVector2)(<data>5__4.EndOffset));
								goto IL_07f3;
							case 13:
								reference4 = ref reference5;
								obj = ((NewbieGuideStyleItem)(newbieGuideStyleItem)).GetPictureAnimationAdapter();
								goto IL_081d;
							case 2:
								reference = ref reference2;
								vector = vector2.GetValueOrDefault();
								goto IL_07e3;
							case 19:
								reference = ref reference2;
								vector = NewbieGuideStyleItem.ToV2((GuideVector2)(<data>5__4.Offset));
								goto IL_07e3;
							case 21:
								{
									eTTask = ((ETTask)(((NewbieGuideStyleItem)(newbieGuideStyleItem)).PlayPictureShowAnimationAsync((imageGeneration)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0702;
								}
								IL_07e3:
								vector3 = vector;
								reference3 = ref reference;
								num2 = 24;
								continue;
								IL_06b5:
								num2 = 12;
								continue;
								IL_0702:
								num2 = 25;
								continue;
								IL_081d:
								obj2 = obj;
								reference6 = ref reference4;
								num2 = 16;
								continue;
								IL_06f6:
								num2 = 6;
								continue;
								IL_07f3:
								vector6 = vector4;
								num2 = 17;
								continue;
								IL_0624:
								num2 = 11;
								continue;
								IL_078a:
								num2 = 8;
								continue;
							}
							<data>5__4 = newbieGuideStyleItem._placementData;
							vector2 = ((NewbieGuideStyleItem)(newbieGuideStyleItem)).CalcDockPosition((newbieGuideStyleItem._placementTargetRect), (EGuideAnchorType)((int)<data>5__4.Anchor), (GuideVector2)(<data>5__4.Offset));
							if (!vector2.HasValue)
							{
								reference2 = ref this;
								num2 = 19;
							}
							else
							{
								reference2 = ref this;
								num2 = 2;
							}
							continue;
							IL_0391:
							if (newbieGuideStyleItem._currentPictureType != (EGuidePictureType)2)
							{
								reference5 = ref this;
								num2 = 15;
							}
							else
							{
								reference5 = ref this;
								num2 = 13;
							}
							continue;
							IL_036d:
							reference6.<adapter>5__6 = (UIAnimationAdapter)obj2;
							if ((UnityEngine.Object)(<adapter>5__6) != (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							goto IL_0a80;
							continue;
							end_IL_01f8:
							break;
						}
						<__tasks>5__3 = VGame.Core.Pool.ListPool<ETTask>.Get(out list2);
						goto case 4;
						IL_05f9:
						<__tasks>5__3 = default;
						<firstCycle>5__2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						goto IL_0c3a;
						IL_0bfb:
						((ETTask)(eTTask)).GetResult();
						<data>5__4 = null;
						<startPos>5__5 = default;
						<adapter>5__6 = null;
						goto IL_0c3a;
						IL_0c3a:
						num2 = 11;
						goto IL_0a26;
						end_IL_0042:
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
		private struct <WaitMoveStayAsync>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int stayMs;

			public NewbieGuideStyleItem <>4__this;

			public int generation;

			private float <stay>5__2;

			private float <elapsed>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStyleItem newbieGuideStyleItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (!(<elapsed>5__3 < <stay>5__2))
							{
								goto end_IL_0034;
							}
							num2 = 9;
							continue;
						case 7:
							<elapsed>5__3 += Time.deltaTime;
							break;
						case 9:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0101;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (newbieGuideStyleItem == null)
							{
								goto end_IL_0034;
							}
							num2 = 4;
							continue;
						case 4:
							if ((UnityEngine.Object)(newbieGuideStyleItem.OwnerRectTransform) == (UnityEngine.Object)(null))
							{
								goto end_IL_0034;
							}
							num2 = 8;
							continue;
						case 1:
							if (newbieGuideStyleItem._placementData == null)
							{
								goto end_IL_0034;
							}
							num2 = 7;
							continue;
						default:
							<stay>5__2 = ExprUtility.Divide((Mathf.Max((0), (stayMs))), (474423589));
							<elapsed>5__3 = 1913848805;
							break;
						case 8:
							if (generation != newbieGuideStyleItem._moveGeneration)
							{
								goto end_IL_0034;
							}
							num2 = 1;
							continue;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0101;
							}
							IL_0101:
							num2 = 2;
							continue;
						}
						num2 = 6;
						continue;
						end_IL_0034:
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

		public const string ShowAnimation = "UI_NewbieGuideStyleItem_Show";

		public const string HideAnimation = "UI_NewbieGuideStyleItem_Hide";

		private const float ScreenEdgeMargin = 24f;

		private GuideCompositePresent _placementData;

		private Rect? _placementTargetRect;

		private Rect? _placementEndRect;

		private int _moveGeneration;

		private Vector2 _followDelta;

		private GameObject _pictureInstance;

		private int _imageGeneration;

		private EGuidePictureType _currentPictureType;

		private RectTransform PictureRect
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(_pictureInstance) != (UnityEngine.Object)(null))
						{
							return null;
						}
						break;
					case 0:
						return ((GameObject)(_pictureInstance)).transform as RectTransform;
					}
					num = 0;
				}
			}
		}

		protected override void Initialize()
		{
			((UIBase)(this)).SetActive((((byte)(0))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			_imageGeneration = ExprUtility.Add((_imageGeneration), (1));
			_moveGeneration += ExprUtility.Xor((-2097817526), (-2097817525));
			_placementData = null;
		}

		protected override void OnDestroy()
		{
			((NewbieGuideStyleItem)(this)).DestroyPictureInstance();
		}

		[AsyncStateMachine(typeof(<Refresh>d__18))]
		public unsafe ETTask Refresh(GuideCompositePresent data, Rect? targetLocalRect, Rect? endTargetLocalRect)
		{
			<Refresh>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.targetLocalRect = targetLocalRect;
			obj.endTargetLocalRect = endTargetLocalRect;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__19))]
		public unsafe ETTask PlayHideAnimation(ETCancellationToken cancellationToken = null)
		{
			<PlayHideAnimation>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cancellationToken = cancellationToken;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetFollowDelta(Vector2 delta)
		{
			RectTransform ownerRectTransform = default;
						goto __obf_state_486_default;
			__obf_state_486_0:
				{
					RectTransform rectTransform = ownerRectTransform;
					((RectTransform)(rectTransform)).anchoredPosition = ((((RectTransform)(rectTransform)).anchoredPosition) + ((delta) - (_followDelta)));
					((NewbieGuideStyleItem)(this)).ClampToParentRect();
					goto IL_005c;
				}
			__obf_state_486_2:
				ownerRectTransform = OwnerRectTransform;
				if ((UnityEngine.Object)(ownerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_486_0;
				}
				goto IL_005c;
			__obf_state_486_default:
				if ((_followDelta) == (delta))
				{
					return;
				}
				goto __obf_state_486_2;
			__obf_state_486_1:
				{
					_followDelta = delta;
					return;
				}
			IL_005c:
				goto __obf_state_486_1;


		}

		[AsyncStateMachine(typeof(<PlayItemAnimationAsync>d__21))]
		private unsafe ETTask PlayItemAnimationAsync(string animationName, ETCancellationToken cancellationToken = null)
		{
			<PlayItemAnimationAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.animationName = animationName;
			obj.cancellationToken = cancellationToken;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe UIAnimationAdapter GetPictureAnimationAdapter()
		{
			int num = 4;
			string text2 = default;
			string text = default;
			UIBindComponentTable uIBindComponentTable = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					text2 = text;
					if (text2 != null)
					{
						num = 7;
						continue;
					}
					return null;
				case 2:
					text = "u_ComItem_NewbieGuide_PointUIAnimationAdapter_1";
					goto IL_0128;
				case 5:
					if (((UIBindComponentTable)(uIBindComponentTable)).TryGetComponent((string)(text2), out uIAnimationAdapter))
					{
						num = 3;
						continue;
					}
					break;
				case 1:
				{
					EGuidePictureType currentPictureType = _currentPictureType;
					switch (ExprUtility.Subtract(((int)currentPictureType), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 1:
						num = 8;
						continue;
					case 0:
						num = 2;
						continue;
					case 2:
						num = 6;
						continue;
					}
					text = null;
					goto IL_0128;
				}
				case 7:
					uIBindComponentTable = ((GameObject)(_pictureInstance)).GetComponent<UIBindComponentTable>();
					if ((UnityEngine.Object)(uIBindComponentTable) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					text = "u_ComItem_NewbieGuide_ArrowUIAnimationAdapter";
					goto IL_0128;
				case 3:
					if ((UnityEngine.Object)(uIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						return uIAnimationAdapter;
					}
					break;
				default:
					if (!(UnityEngine.Object)(_pictureInstance) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return null;
				case 8:
					{
						text = "u_ComItem_NewbieGuide_FingerUIAnimationAdapter";
						goto IL_0128;
					}
					IL_0128:
					num = 0;
					continue;
				}
				break;
			}
			return null;
		}

		private bool IsPresentationCurrent(int imageGeneration, int moveGeneration)
		{
			int num;
			if (this != null)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_008c;
			IL_008c:
			num = 4;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 3:
					if (imageGeneration == _imageGeneration)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					return moveGeneration == _moveGeneration;
				default:
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					if (_placementData != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_008c;
		}

		[AsyncStateMachine(typeof(<RunPresentationAsync>d__24))]
		private unsafe ETTask RunPresentationAsync(int imageGeneration, int moveGeneration)
		{
			<RunPresentationAsync>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.imageGeneration = imageGeneration;
			obj.moveGeneration = moveGeneration;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool IsPictureAnimationCurrent(GameObject instance, int generation)
		{
			int num;
			if (this != null)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00af;
			IL_00af:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(instance) == (UnityEngine.Object)(_pictureInstance))
					{
						num = 0;
						continue;
					}
					break;
				default:
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					if ((UnityEngine.Object)(instance) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					return generation == _imageGeneration;
				case 6:
					if (_placementData != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_00af;
		}

		[AsyncStateMachine(typeof(<PlayPictureShowAnimationAsync>d__26))]
		private unsafe ETTask PlayPictureShowAnimationAsync(int imageGeneration)
		{
			<PlayPictureShowAnimationAsync>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.imageGeneration = imageGeneration;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshBubble(GuideCompositePresent data)
		{
			int num = 4;
			EGuideAnchorType bubbleAnchor = default;
			HorizontalAlignmentOptions horizontalAlignmentOptions = default;
			bool flag = default;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (bubbleAnchor != (EGuideAnchorType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						horizontalAlignmentOptions = (HorizontalAlignmentOptions)2;
						goto IL_0058;
					}
					num = 9;
					break;
				case 8:
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_016f;
				case 7:
					textMeshProUGUI = ((NewbieGuideStyleItemBase)(this)).u_ComTxt_ContentTextMeshProUGUI;
					bubbleAnchor = data.BubbleAnchor;
					num = ((bubbleAnchor != (EGuideAnchorType)3) ? 3 : 5);
					break;
				case 1:
				{
					bool flag2 = data.ContentTextID > 0;
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStyleItemBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).gameObject)).Active(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					if (flag2)
					{
						num = 2;
						break;
					}
					goto IL_008f;
				}
				default:
					flag = data.ContentTextID > 0;
					if ((UnityEngine.Object)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform) != (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_016f;
				case 9:
					horizontalAlignmentOptions = (HorizontalAlignmentOptions)(1);
					goto IL_0058;
				case 0:
					((TMP_Text)(textMeshProUGUI)).horizontalAlignment = (HorizontalAlignmentOptions)((int)horizontalAlignmentOptions);
					((NewbieGuideStyleItem)(this)).RecalculateBubbleSize();
					return;
				case 5:
					horizontalAlignmentOptions = (HorizontalAlignmentOptions)(4);
					goto IL_0058;
				case 2:
					((TMP_Text)(((NewbieGuideStyleItemBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(Lang.GetText((data.ContentTextID), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					goto IL_008f;
				case 6:
					{
						if ((UnityEngine.Object)(((NewbieGuideStyleItemBase)(this)).u_ComTxt_ContentTextMeshProUGUI) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						return;
					}
					IL_016f:
					if (!flag)
					{
						return;
					}
					num = 6;
					break;
					IL_008f:
					num = 7;
					break;
					IL_0058:
					num = 0;
					break;
				}
			}
		}

		private void RecalculateBubbleSize()
		{
			TextMeshProUGUI textMeshProUGUI = default;
						goto __obf_state_487_default;
			__obf_state_487_2:
				if ((UnityEngine.Object)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_487_0;
			__obf_state_487_default:
				textMeshProUGUI = ((NewbieGuideStyleItemBase)(this)).u_ComTxt_ContentTextMeshProUGUI;
				if (!(UnityEngine.Object)(textMeshProUGUI) == (UnityEngine.Object)(null))
				{
					goto __obf_state_487_2;
				}
				return;
			__obf_state_487_0:
				{
					Vector2 vector = ((TMP_Text)(textMeshProUGUI)).GetPreferredValues((string)(((TMP_Text)(textMeshProUGUI)).text));
					Vector2 vector2 = new Vector2(Mathf.Max((1908845755), (Mathf.Ceil((vector.x)))), Mathf.Max((1908845755), (Mathf.Ceil((vector.y)))));
					((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(0), (vector2.x));
					((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(1), (vector2.y));
					((RectTransform)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(ExprUtility.Multiply((-1691519837), (0))), (vector2.x));
					((RectTransform)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform)).SetSizeWithCurrentAnchors((RectTransform.Axis)(1), (vector2.y));
					((TMP_Text)(textMeshProUGUI)).ForceMeshUpdate((((byte)(1))) != 0, (((byte)(1))) != 0);
					return;
				}


		}

		private unsafe void PlaceBubbleRelativeToImage(GuideCompositePresent data)
		{
			int num = 7;
			Vector2 vector5 = default;
			Vector2 vector6 = default;
			Bounds bounds = default;
			RectTransform ownerRectTransform = default;
			RectTransform rectTransform2 = default;
			Bounds bounds2 = default;
			Vector2 vector2 = default;
			int num6 = default;
			int num3 = default;
			Vector2 vector = default;
			while (true)
			{
				int num4;
				int num5;
				switch (num)
				{
				case 12:
					vector = new Vector2(1913848805, 0f - (vector5.y + vector6.y));
					goto IL_025f;
				case 16:
					num = ((UnityEngine.Object)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform) != (UnityEngine.Object)(null) ? 2 : 13);
					break;
				case 8:
					num4 = 0;
					goto IL_0385;
				case 14:
				{
					bounds = RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)(ownerRectTransform), (Transform)(rectTransform2));
					bounds2 = RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)(ownerRectTransform), (Transform)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform));
					vector5 = ((Vector2)(((Bounds*)((nint)(&bounds)))->size)) * (1671585825);
					vector6 = ((Vector2)(((Bounds*)((nint)(&bounds2)))->size)) * (1671585825);
					EGuideAnchorType bubbleAnchor = data.BubbleAnchor;
					num = ExprUtility.Subtract(((int)bubbleAnchor), (ExprUtility.Xor((-2097817526), (-2097817525)))) switch
					{
						1 => 12, 
						0 => 10, 
						3 => 15, 
						2 => 11, 
						_ => 6, 
					};
					break;
				}
				case 6:
					vector = Vector2.zero;
					goto IL_025f;
				case 4:
					((RectTransform)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform)).anchoredPosition = (vector2);
					return;
				case 5:
					num4 = (((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).activeSelf ? 1 : 0);
					goto IL_0385;
				default:
					ownerRectTransform = OwnerRectTransform;
					if ((UnityEngine.Object)(ownerRectTransform) == (UnityEngine.Object)(null) || data == null)
					{
						return;
					}
					num = 16;
					break;
				case 3:
					if (num6 == 0)
					{
						return;
					}
					num = 0;
					break;
				case 11:
					vector = new Vector2(0f - (vector5.x + vector6.x), 1913848805);
					goto IL_025f;
				case 2:
					num5 = (((GameObject)(((UnityEngine.Component)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform)).gameObject)).activeSelf ? 1 : 0);
					goto IL_0377;
				case 13:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0377;
				case 0:
					vector2 = NewbieGuideStyleItem.ToV2((GuideVector2)(data.BubbleOffset));
					rectTransform2 = ((NewbieGuideStyleItem)(this)).PictureRect;
					num = ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null) ? 5 : 8);
					break;
				case 15:
					vector = new Vector2(vector5.x + vector6.x, 1913848805);
					goto IL_025f;
				case 10:
					vector = new Vector2(1913848805, ExprUtility.Add((vector5.y), (vector6.y)));
					goto IL_025f;
				case 9:
				{
					int num2 = num3;
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform));
					num = ((num2 != 0) ? 14 : 4);
					break;
				}
				case 1:
					{
						vector = (vector) + (vector2);
						Vector2 vector3 = ((Vector2)(((Bounds*)((nint)(&bounds)))->center)) + (vector);
						Vector2 vector4 = (Vector2)(((Bounds*)((nint)(&bounds2)))->center);
						RectTransform rectTransform = ((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform;
						((Transform)(rectTransform)).localPosition = ((((Transform)(rectTransform)).localPosition) + ((Vector3)((vector3) - (vector4))));
						return;
					}
					IL_0385:
					num3 = num4;
					num = 9;
					break;
					IL_0377:
					num6 = num5;
					num = 3;
					break;
					IL_025f:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshImage>d__30))]
		private unsafe ETTask RefreshImage(GuideCompositePresent data)
		{
			<RefreshImage>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ApplyPictureRotation(float rotation)
		{
			int num = 0;
			Transform transform3 = default;
			Transform transform = default;
			Quaternion quaternion = default;
			while (true)
			{
				Transform transform2;
				Quaternion quaternion2;
				switch (num)
				{
				case 3:
					transform2 = transform3;
					quaternion2 = Quaternion.identity;
					goto IL_00b3;
				case 2:
					transform2 = transform3;
					quaternion2 = Quaternion.Euler((1913848805), (1913848805), (ExprUtility.Negate((rotation))));
					goto IL_00b3;
				case 4:
				{
					Transform transform4 = ((GameObject)(_pictureInstance)).transform;
					if (!Mathf.Approximately((rotation), (1913848805)))
					{
						transform3 = transform4;
						num = 2;
					}
					else
					{
						transform3 = transform4;
						num = 3;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(_pictureInstance) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 1:
					{
						((Transform)(transform)).localRotation = (quaternion);
						return;
					}
					IL_00b3:
					quaternion = quaternion2;
					transform = transform2;
					num = 1;
					break;
				}
			}
		}

		public static string ResolvePicturePrefabPath(EGuidePictureType type)
		{
			return 0 switch
			{
				_ => ExprUtility.Subtract(((int)type), (1)) switch
				{
					0 => NewbieGuideStylePanelBase.Item_NewbieGuide_Point, 
					1 => NewbieGuideStylePanelBase.Item_NewbieGuide_Finger, 
					2 => NewbieGuideStylePanelBase.Item_NewbieGuide_Arrow, 
					_ => null, 
				}, 
			};
		}

		private void DestroyPictureInstance()
		{
						goto __obf_state_488_default;
			__obf_state_488_default:
				if ((UnityEngine.Object)(_pictureInstance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_488_1;
				}
				goto IL_0048;
			__obf_state_488_1:
				UnityEngine.Object.Destroy((UnityEngine.Object)(_pictureInstance));
				_pictureInstance = null;
				goto IL_0048;
			__obf_state_488_2:
				{
					_currentPictureType = (EGuidePictureType)(0);
					return;
				}
			IL_0048:
				goto __obf_state_488_2;


		}

		private void ApplyTransform(GuideCompositePresent data, Rect? targetLocalRect)
		{
			int num = 0;
			RectTransform rectTransform3 = default;
			Vector2? vector3 = default;
			RectTransform ownerRectTransform = default;
			RectTransform rectTransform = default;
			Vector2 vector = default;
			while (true)
			{
				RectTransform rectTransform2;
				Vector2 vector2;
				switch (num)
				{
				case 2:
					rectTransform2 = rectTransform3;
					vector2 = vector3.GetValueOrDefault();
					goto IL_00a4;
				default:
					ownerRectTransform = OwnerRectTransform;
					if (!(UnityEngine.Object)(ownerRectTransform) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 3:
				{
					RectTransform rectTransform4 = ownerRectTransform;
					vector3 = ((NewbieGuideStyleItem)(this)).CalcDockPosition((targetLocalRect), (EGuideAnchorType)((int)data.Anchor), (GuideVector2)(data.Offset));
					if (!vector3.HasValue)
					{
						rectTransform3 = rectTransform4;
						num = 4;
					}
					else
					{
						rectTransform3 = rectTransform4;
						num = 2;
					}
					break;
				}
				case 4:
					rectTransform2 = rectTransform3;
					vector2 = NewbieGuideStyleItem.ToV2((GuideVector2)(data.Offset));
					goto IL_00a4;
				case 1:
					{
						((RectTransform)(rectTransform)).anchoredPosition = ((vector) + (_followDelta));
						((Transform)(ownerRectTransform)).localRotation = (Quaternion.identity);
						((NewbieGuideStyleItem)(this)).ClampToParentRect();
						return;
					}
					IL_00a4:
					vector = vector2;
					rectTransform = rectTransform2;
					num = 1;
					break;
				}
			}
		}

		private unsafe void ClampToParentRect()
		{
			int num = 6;
			float num2 = default;
			Bounds bounds = default;
			float num5 = default;
			RectTransform rectTransform2 = default;
			RectTransform ownerRectTransform = default;
			float num7 = default;
			Rect rect = default;
			float num4 = default;
			float num3 = default;
			float num6 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (Mathf.Approximately((num2), (1913848805)))
					{
						num = 9;
						break;
					}
					goto IL_0146;
				case 13:
					if (((Bounds*)((nint)(&bounds)))->max.y > num5)
					{
						num = 8;
						break;
					}
					goto IL_01a4;
				case 4:
					bounds = RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)(rectTransform2), (Transform)(ownerRectTransform));
					num2 = 1913848805;
					num7 = ExprUtility.Add((((Rect*)((nint)(&rect)))->xMin), (-1992317619));
					num4 = ((Rect*)((nint)(&rect)))->xMax - -1992317619;
					num = ((!(((Bounds*)((nint)(&bounds)))->min.x < num7)) ? 11 : 2);
					break;
				case 10:
					num3 = num6 - ((Bounds*)((nint)(&bounds)))->min.y;
					goto IL_01a4;
				case 5:
					rect = ((RectTransform)(rectTransform2)).rect;
					if (((Rect*)((nint)(&rect)))->width <= 1913848805)
					{
						return;
					}
					num = 12;
					break;
				case 2:
					num2 = ExprUtility.Subtract((num7), (((Bounds*)((nint)(&bounds)))->min.x));
					goto IL_02e7;
				case 9:
					if (Mathf.Approximately((num3), (1913848805)))
					{
						return;
					}
					goto IL_0146;
				case 12:
					if (((Rect*)((nint)(&rect)))->height <= 1913848805)
					{
						return;
					}
					num = 4;
					break;
				default:
					ownerRectTransform = OwnerRectTransform;
					if ((UnityEngine.Object)(ownerRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 14:
					num3 = 1913848805;
					num6 = ((Rect*)((nint)(&rect)))->yMin + -1992317619;
					num5 = ((Rect*)((nint)(&rect)))->yMax - -1992317619;
					num = ((((Bounds*)((nint)(&bounds)))->min.y < num6) ? 10 : 13);
					break;
				case 1:
					rectTransform2 = ((Transform)(ownerRectTransform)).parent as RectTransform;
					if ((UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 0:
					num2 = num4 - ((Bounds*)((nint)(&bounds)))->max.x;
					goto IL_02e7;
				case 8:
					num3 = num5 - ((Bounds*)((nint)(&bounds)))->max.y;
					goto IL_01a4;
				case 11:
					if (((Bounds*)((nint)(&bounds)))->max.x > num4)
					{
						num = 0;
						break;
					}
					goto IL_02e7;
				case 3:
					{
						RectTransform rectTransform = ownerRectTransform;
						((RectTransform)(rectTransform)).anchoredPosition = ((((RectTransform)(rectTransform)).anchoredPosition) + (new Vector2(num2, num3)));
						return;
					}
					IL_0146:
					num = 3;
					break;
					IL_01a4:
					num = 7;
					break;
					IL_02e7:
					num = 14;
					break;
				}
			}
		}

		private unsafe Vector2? CalcDockPosition(Rect? targetLocalRect, EGuideAnchorType anchor, GuideVector2 offset)
		{
			int num = 5;
			Vector2 vector2 = default;
			RectTransform ownerRectTransform = default;
			Vector2 vector3 = default;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					vector2 = NewbieGuideLocator.GetAnchorPoint((targetLocalRect.Value), (EGuideAnchorType)((int)anchor));
					Rect rect = ((RectTransform)(ownerRectTransform)).rect;
					vector3 = (((Rect*)((nint)(&rect)))->size) * (1671585825);
					switch (anchor - (1))
					{
					case EGuideAnchorType.Center:
						num = 0;
						goto end_IL_0009;
					case EGuideAnchorType.Top:
						num = 2;
						goto end_IL_0009;
					case EGuideAnchorType.Left:
						num = 4;
						goto end_IL_0009;
					case EGuideAnchorType.Bottom:
						num = 1;
						goto end_IL_0009;
					}
					vector = vector2;
					goto IL_011f;
				}
				case 6:
					if (!targetLocalRect.HasValue)
					{
						goto IL_009a;
					}
					num = 3;
					break;
				case 2:
					vector = (vector2) - (new Vector2(1913848805, vector3.y));
					goto IL_011f;
				default:
					ownerRectTransform = OwnerRectTransform;
					if (!(UnityEngine.Object)(ownerRectTransform) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_009a;
				case 1:
					vector = (vector2) - (new Vector2(vector3.x, 1913848805));
					goto IL_011f;
				case 4:
					vector = (vector2) + (new Vector2(vector3.x, 1913848805));
					goto IL_011f;
				case 7:
					return null;
				case 0:
					vector = (vector2) + (new Vector2(1913848805, vector3.y));
					goto IL_011f;
				case 8:
					{
						return (vector) + (NewbieGuideStyleItem.ToV2((GuideVector2)(offset)));
					}
					IL_009a:
					num = 7;
					break;
					IL_011f:
					num = 8;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RunMoveOnceAsync>d__37))]
		private unsafe ETTask RunMoveOnceAsync(int generation, Vector2 startPos, Vector2 endPos, int durationMs)
		{
			<RunMoveOnceAsync>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.generation = generation;
			obj.startPos = startPos;
			obj.endPos = endPos;
			obj.durationMs = durationMs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitMoveStayAsync>d__38))]
		private unsafe ETTask WaitMoveStayAsync(int generation, int stayMs)
		{
			<WaitMoveStayAsync>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.generation = generation;
			obj.stayMs = stayMs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe bool TryFitSelfSize()
		{
			int num = 7;
			Vector2 vector = default;
			RectTransform rectTransform2 = default;
			Vector2 vector6 = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			<>c__DisplayClass39_0 obj = default;
			Vector3 vector5 = default;
			Vector3 vector4 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					if (vector.y < 1908845755)
					{
						goto IL_0269;
					}
					num = 6;
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					if (((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).activeSelf)
					{
						num = 2;
						break;
					}
					goto IL_0209;
				case 4:
				{
					RectTransform rectTransform3 = ((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform;
					((Transform)(rectTransform3)).localPosition = ((((Transform)(rectTransform3)).localPosition) - ((Vector3)(vector6)));
					goto IL_03e3;
				}
				case 2:
				{
					RectTransform rectTransform = rectTransform2;
					((Transform)(rectTransform)).localPosition = ((((Transform)(rectTransform)).localPosition) - ((Vector3)(vector6)));
					goto IL_0209;
				}
				case 14:
					vector6 = new Vector2(ExprUtility.Add((vector2.x), (vector3.x)) * 1671585825, ExprUtility.Multiply((vector2.y + vector3.y), (1671585825)));
					if (((Vector2*)((nint)(&vector6)))->sqrMagnitude > 240918158)
					{
						num = 0;
						break;
					}
					goto IL_03e3;
				case 18:
					if (((GameObject)(((UnityEngine.Component)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform)).gameObject)).activeSelf)
					{
						num = 4;
						break;
					}
					goto IL_03e3;
				case 10:
					if (((GameObject)(OwnerGameObject)).activeInHierarchy)
					{
						num = 16;
						break;
					}
					goto IL_03fb;
				case 20:
					if ((UnityEngine.Object)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_03e3;
				case 11:
					if ((UnityEngine.Object)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_022d;
				case 0:
					rectTransform2 = ((NewbieGuideStyleItem)(this)).PictureRect;
					if ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0209;
				case 3:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform));
					goto IL_022d;
				case 13:
					obj.root = OwnerRectTransform;
					((NewbieGuideStyleItem)(this)).PlaceBubbleRelativeToImage((GuideCompositePresent)(_placementData));
					num = (TryMeasureContent(out vector5, out vector4, ref obj) ? 17 : 8);
					break;
				default:
					obj.<>4__this = this;
					if (!(UnityEngine.Object)(OwnerRectTransform) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_03fb;
				case 17:
					vector = new Vector2(vector4.x - vector5.x, vector4.y - vector5.y);
					if (!(vector.x < 1908845755))
					{
						num = 15;
						break;
					}
					goto IL_0269;
				case 6:
					((RectTransform)(obj.root)).sizeDelta = (vector);
					if (TryMeasureContent(out vector2, out vector3, ref obj))
					{
						num = 14;
						break;
					}
					goto IL_03e3;
				case 1:
					return (byte)(0) != 0;
				case 16:
					if (_placementData != null)
					{
						num = 11;
						break;
					}
					goto IL_03fb;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					if (((GameObject)(((UnityEngine.Component)(((NewbieGuideStyleItemBase)(this)).u_ComTxtRectTransform)).gameObject)).activeSelf)
					{
						num = 3;
						break;
					}
					goto IL_022d;
				case 12:
					{
						((NewbieGuideStyleItem)(this)).ApplyTransform((GuideCompositePresent)(_placementData), (_placementTargetRect));
						return (byte)(1) != 0;
					}
					IL_03fb:
					num = 19;
					break;
					IL_03e3:
					num = 12;
					break;
					IL_022d:
					num = 13;
					break;
					IL_0269:
					num = 1;
					break;
					IL_0209:
					num = 20;
					break;
				}
			}
		}

		private static Vector2 ToV2(GuideVector2 v)
		{
			return ((v != null) ? 0 : 1) switch
			{
				1 => Vector2.zero, 
				_ => new Vector2(v.X, v.Y), 
			};
		}

		private static string[] SplitKeys(string targetKeys)
		{
			char[] array = new char[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = (char)(44);
			return targetKeys.Split(array, (StringSplitOptions)(1));
		}

		private static Sprite LoadSprite(string path)
		{
			int num = 3;
			SpriteAtlas spriteAtlas = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					spriteAtlas = AssetCache.GetCachedAssetAutoLoad<SpriteAtlas>((string)(text2));
					if ((UnityEngine.Object)(spriteAtlas) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return null;
				case 0:
					(text2, text) = NewbieGuideStyleItem.GetAtlasSpritePathByConfigPath((string)(path));
					if (!string.IsNullOrEmpty(text2))
					{
						num = 1;
						break;
					}
					return null;
				case 5:
					return AssetCache.GetCachedAssetAutoLoad<Sprite>((string)(path));
				case 4:
					num = ((!path.EndsWith(".png")) ? 0 : 5);
					break;
				default:
					if (string.IsNullOrEmpty(path))
					{
						return null;
					}
					num = 4;
					break;
				case 2:
					return ((SpriteAtlas)(spriteAtlas)).GetSprite((string)(text));
				}
			}
		}

		private static (string atlas, string spriteName) GetAtlasSpritePathByConfigPath(string spriteLoadPath)
		{
			int num = 0;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (atlas: string.Empty, spriteName: string.Empty);
				default:
					array = spriteLoadPath.Split((char)47, (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					num = ((array.Length >= 2) ? 2 : 1);
					break;
				case 2:
				{
					string item = array[0];
					string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(array[array.Length - (1)]);
					return (atlas: item, spriteName: fileNameWithoutExtension);
				}
				}
			}
		}
	}
}
