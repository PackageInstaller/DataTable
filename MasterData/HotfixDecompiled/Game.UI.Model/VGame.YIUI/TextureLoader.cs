namespace VGame.YIUI
{
	public static class TextureLoader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreloadTexturesAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<string> paths;

			public string loaderName;

			private AsyncLockComponent <asyncLock>5__2;

			private VGame.Core.Pool.PooledObject<List<string>> <__uncached>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 1);
					ETTask<AsyncLockComponent> eTTask = default;
					List<string> list = default;
					ALoader aLoader = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (paths != null)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0030;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<AsyncLockComponent>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask<AsyncLockComponent>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0072;
						case 4:
						{
							AsyncLockComponent asyncLockComponent = ((ETTask<AsyncLockComponent>)(eTTask)).GetResult();
							<asyncLock>5__2 = asyncLockComponent;
							break;
						}
						default:
							if (num != (1))
							{
								num2 = 0;
								continue;
							}
							break;
						case 7:
							eTTask = ((ETTask<AsyncLockComponent>)(((AsyncLockMgr)(YIUIFramework.Singleton<AsyncLockMgr>.Inst)).Wait((loaderName.GetHashCode()), (-1)))).GetAwaiter();
							if (!((ETTask<AsyncLockComponent>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0072;
						case 2:
							if (paths.Count != 0)
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0030;
						case 5:
							{
								if (!string.IsNullOrWhiteSpace(loaderName))
								{
									num2 = 7;
									continue;
								}
								goto end_IL_0030;
							}
							IL_0072:
							num2 = 4;
							continue;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										goto IL_01f2;
									}
									break;
								case 1:
									<__uncached>5__3 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
									break;
								}
								break;
								IL_01f2:
								num2 = 1;
							}
							try
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num != (1))
										{
											num2 = 2;
											continue;
										}
										num2 = 2;
										break;
									case 2:
										AssetCache.GetUncached((IList)(paths), (List<string>)(list));
										if (list.Count == 0)
										{
											goto end_IL_0220;
										}
										num2 = 0;
										continue;
									case 0:
									{
										aLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
										List<string>.Enumerator enumerator = list.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0300:
												num2 = 0;
												while (true)
												{
													switch (num2)
													{
													case 0:
														if (enumerator.MoveNext())
														{
															num2 = 1;
															continue;
														}
														goto end_IL_02ce;
													}
													string current = enumerator.Current;
													((ALoader)(aLoader)).AddLoadTask((string)(current));
													goto IL_0300;
													continue;
													end_IL_02ce:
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
													if (num < ExprUtility.Multiply((-1691519837), (0)))
													{
														goto IL_0355;
													}
													break;
												case 1:
													((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
													break;
												}
												break;
												IL_0355:
												num2 = 1;
											}
										}
										num2 = 0;
										break;
									}
									}
									while (true)
									{
										switch (num2)
										{
										case 2:
											eTTask2 = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_03f0;
										case 1:
											num = (<>1__state = 1);
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
											return;
										default:
											eTTask2 = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
											if (!((ETTask)(eTTask2)).IsCompleted)
											{
												num2 = 1;
												continue;
											}
											goto IL_03f0;
										case 3:
											{
												((ETTask)(eTTask2)).GetResult();
												break;
											}
											IL_03f0:
											num2 = 3;
											continue;
										}
										break;
									}
									break;
									continue;
									end_IL_0220:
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
										((IDisposable)<__uncached>5__3/*cast due to constrained. prefix*/).Dispose();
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
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									if (<asyncLock>5__2 != null)
									{
										num2 = 2;
										continue;
									}
									break;
								case 2:
									((IDisposable)<asyncLock>5__2).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0030:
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
					<asyncLock>5__2 = null;
					<__uncached>5__3 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<asyncLock>5__2 = null;
				<__uncached>5__3 = default;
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
		private struct <SetSpriteAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public string path;

			public string loaderName;

			public Image image;

			private AsyncLockComponent <asyncLock>5__2;

			private VGame.Core.Pool.PooledObject<List<string>> <lstRes>5__3;

			private VGame.Core.Pool.PooledObject<List<string>> <uncached>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 4 : 5);
					ETTask<AsyncLockComponent> eTTask = default;
					List<string> list = default;
					List<string> list2 = default;
					ALoader aLoader = default;
					ETTask eTTask2 = default;
					Texture2D texture2D = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							if (string.IsNullOrWhiteSpace(loaderName))
							{
								goto IL_0187;
							}
							num2 = 1;
							continue;
						case 6:
							flag = (byte)(0) != 0;
							goto end_IL_0030;
						case 1:
							num2 = ((UnityEngine.Object)(image) ? 3 : 7);
							continue;
						case 0:
							if (!string.IsNullOrWhiteSpace(path))
							{
								num2 = 9;
								continue;
							}
							goto IL_0187;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<AsyncLockComponent>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							eTTask = (ETTask<AsyncLockComponent>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b0;
						default:
							if (num != (1))
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
						{
							AsyncLockComponent asyncLockComponent = ((ETTask<AsyncLockComponent>)(eTTask)).GetResult();
							<asyncLock>5__2 = asyncLockComponent;
							break;
						}
						case 7:
							flag = (byte)(0) != 0;
							goto end_IL_0030;
						case 3:
							{
								eTTask = ((ETTask<AsyncLockComponent>)(((AsyncLockMgr)(YIUIFramework.Singleton<AsyncLockMgr>.Inst)).Wait((loaderName.GetHashCode()), (-1)))).GetAwaiter();
								if (!((ETTask<AsyncLockComponent>)(eTTask)).IsCompleted)
								{
									num2 = 8;
									continue;
								}
								goto IL_01b0;
							}
							IL_0187:
							num2 = 6;
							continue;
							IL_01b0:
							num2 = 2;
							continue;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									<lstRes>5__3 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
									break;
								default:
									if (num != (1))
									{
										goto IL_0243;
									}
									break;
								}
								break;
								IL_0243:
								num2 = 1;
							}
							try
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num != (1))
										{
											goto IL_0292;
										}
										break;
									case 1:
										<uncached>5__4 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list2)));
										break;
									}
									break;
									IL_0292:
									num2 = 1;
								}
								try
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
											{
												goto IL_02bd;
											}
											num2 = 2;
											break;
										case 1:
										{
											list.Add(path);
											AssetCache.GetUncached((IList)(list), (List<string>)(list2));
											aLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)(1))) != 0, (((byte)(0))) != 0);
											List<string>.Enumerator enumerator = list2.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0359:
													num2 = 1;
													while (true)
													{
														switch (num2)
														{
														case 1:
															if (!enumerator.MoveNext())
															{
																goto end_IL_033d;
															}
															num2 = 0;
															continue;
														}
														string current = enumerator.Current;
														((ALoader)(aLoader)).AddLoadTask((string)(current));
														goto IL_0359;
														continue;
														end_IL_033d:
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
															goto IL_03bc;
														}
														break;
													case 1:
														((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
														break;
													}
													break;
													IL_03bc:
													num2 = 1;
												}
											}
											num2 = 6;
											break;
										}
										}
										break;
										IL_02bd:
										num2 = 1;
									}
									while (true)
									{
										switch (num2)
										{
										case 4:
											flag = (byte)(0) != 0;
											break;
										case 2:
											eTTask2 = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0493;
										case 0:
											((ETTask)(eTTask2)).GetResult();
											texture2D = AssetCache.GetCachedAssetAutoLoad<Texture2D>((string)(path));
											if (!(UnityEngine.Object)(texture2D) == (UnityEngine.Object)(null))
											{
												num2 = 3;
												continue;
											}
											goto IL_050a;
										default:
											eTTask2 = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
											if (!((ETTask)(eTTask2)).IsCompleted)
											{
												num2 = 5;
												continue;
											}
											goto IL_0493;
										case 3:
											if (!(UnityEngine.Object)(image))
											{
												goto IL_050a;
											}
											num2 = 1;
											continue;
										case 5:
											num = (<>1__state = 1);
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
											return;
										case 1:
											{
												((Image)(image)).sprite = (Sprite)(Sprite.Create((Texture2D)(texture2D), (new Rect(1913848805, 1913848805, ((UnityEngine.Texture)(texture2D)).width, ((UnityEngine.Texture)(texture2D)).height)), (new Vector2(1671585825, 1671585825)), (-1148162845)));
												AssetScopeBinder.RetainForOwner((UnityEngine.Component)(image), (string)(path));
												flag = (byte)(1) != 0;
												break;
											}
											IL_0493:
											num2 = 0;
											continue;
											IL_050a:
											num2 = 4;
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
											((IDisposable)<uncached>5__4/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < 0)
											{
												num2 = 1;
												continue;
											}
											break;
										}
										break;
									}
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
										if (num < 0)
										{
											goto IL_0624;
										}
										break;
									case 0:
										((IDisposable)<lstRes>5__3/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0624:
									num2 = 0;
								}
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
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									if (<asyncLock>5__2 != null)
									{
										num2 = 2;
										continue;
									}
									break;
								case 2:
									((IDisposable)<asyncLock>5__2).Dispose();
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0030:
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
					<asyncLock>5__2 = null;
					<lstRes>5__3 = default;
					<uncached>5__4 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<asyncLock>5__2 = null;
				<lstRes>5__3 = default;
				<uncached>5__4 = default;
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
		private struct <SetTexture>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public string path;

			public string loaderName;

			public RawImage rawImage;

			public bool isSetNativeSize;

			public Action loadedCallback;

			private AsyncLockComponent <asyncLock>5__2;

			private Vector3 <originScale>5__3;

			private VGame.Core.Pool.PooledObject<List<string>> <__lstRes>5__4;

			private VGame.Core.Pool.PooledObject<List<string>> <__uncached>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 6);
					ETTask<AsyncLockComponent> awaiter = default;
					List<string> list = default;
					List<string> list2 = default;
					ALoader aLoader = default;
					Action action2 = default;
					ETTask awaiter2 = default;
					UnityEngine.Texture texture = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 0;
								continue;
							}
							break;
						case 3:
							awaiter = ((ETTask<AsyncLockComponent>)(((AsyncLockMgr)(YIUIFramework.Singleton<AsyncLockMgr>.Inst)).Wait((loaderName.GetHashCode()), (-1)))).GetAwaiter();
							if (!((ETTask<AsyncLockComponent>)(awaiter)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0085;
						case 2:
							if (string.IsNullOrWhiteSpace(loaderName))
							{
								goto end_IL_002d;
							}
							num2 = 3;
							continue;
						case 0:
							if (string.IsNullOrWhiteSpace(path))
							{
								goto end_IL_002d;
							}
							num2 = 2;
							continue;
						case 1:
							awaiter = (ETTask<AsyncLockComponent>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0085;
						case 4:
						{
							AsyncLockComponent asyncLockComponent = ((ETTask<AsyncLockComponent>)(awaiter)).GetResult();
							<asyncLock>5__2 = asyncLockComponent;
							break;
						}
						case 5:
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							IL_0085:
							num2 = 4;
							continue;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									<originScale>5__3 = ((Transform)(((Graphic)(rawImage)).rectTransform)).localScale;
									((Transform)(((Graphic)(rawImage)).rectTransform)).localScale = (Vector3.zero);
									<__lstRes>5__4 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
									break;
								default:
									if (num != (1))
									{
										goto IL_021b;
									}
									break;
								}
								break;
								IL_021b:
								num2 = 1;
							}
							try
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num != (1))
										{
											goto IL_0259;
										}
										break;
									case 0:
										<__uncached>5__5 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list2)));
										break;
									}
									break;
									IL_0259:
									num2 = 0;
								}
								try
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num != (1))
											{
												goto IL_028f;
											}
											num2 = 7;
											break;
										case 1:
										{
											list.Add(path);
											AssetCache.GetUncached((IList)(list), (List<string>)(list2));
											aLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
											List<string>.Enumerator enumerator = list2.GetEnumerator();
											try
											{
												while (true)
												{
													IL_033c:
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
															goto end_IL_0320;
														}
														string current = enumerator.Current;
														((ALoader)(aLoader)).AddLoadTask((string)(current));
														goto IL_033c;
														continue;
														end_IL_0320:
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
													case 0:
														((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
														break;
													default:
														if (num < 0)
														{
															num2 = 0;
															continue;
														}
														break;
													}
													break;
												}
											}
											num2 = 8;
											break;
										}
										}
										break;
										IL_028f:
										num2 = 1;
									}
									while (true)
									{
										switch (num2)
										{
										case 2:
											((Transform)(((Graphic)(rawImage)).rectTransform)).localScale = (<originScale>5__3);
											goto IL_05ed;
										case 9:
											action2();
											break;
										case 4:
											num = (<>1__state = 1);
											<>u__1 = awaiter2;
											<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
											return;
										case 3:
										{
											AssetScopeBinder.RetainForOwner((UnityEngine.Component)(rawImage), (string)(path));
											Action action = loadedCallback;
											if (action == null)
											{
												action2 = action;
												num2 = 6;
											}
											else
											{
												action2 = action;
												num2 = 9;
											}
											continue;
										}
										case 6:
											break;
										case 10:
											if ((UnityEngine.Object)(texture))
											{
												num2 = 0;
												continue;
											}
											break;
										case 11:
											((ETTask)(awaiter2)).GetResult();
											texture = AssetCache.GetCachedAssetAutoLoad<UnityEngine.Texture>((string)(path));
											if ((UnityEngine.Object)(rawImage))
											{
												num2 = 10;
												continue;
											}
											break;
										case 0:
											((RawImage)(rawImage)).texture = (UnityEngine.Texture)(texture);
											if (isSetNativeSize)
											{
												num2 = 5;
												continue;
											}
											goto IL_0492;
										case 1:
											if ((((Transform)(((Graphic)(rawImage)).rectTransform)).localScale) == (Vector3.zero))
											{
												num2 = 2;
												continue;
											}
											goto IL_05ed;
										case 5:
											((Graphic)(rawImage)).SetNativeSize();
											goto IL_0492;
										default:
											awaiter2 = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
											if (!((ETTask)(awaiter2)).IsCompleted)
											{
												num2 = 4;
												continue;
											}
											goto IL_03fa;
										case 7:
											{
												awaiter2 = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_03fa;
											}
											IL_03fa:
											num2 = 11;
											continue;
											IL_05ed:
											num2 = 3;
											continue;
											IL_0492:
											num2 = 1;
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
										case 0:
											((IDisposable)<__uncached>5__5/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												num2 = 0;
												continue;
											}
											break;
										}
										break;
									}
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
										if (num < 0)
										{
											goto IL_06ae;
										}
										break;
									case 0:
										((IDisposable)<__lstRes>5__4/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_06ae:
									num2 = 0;
								}
							}
						}
						finally
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)<asyncLock>5__2).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 1;
										continue;
									}
									break;
								case 1:
									if (<asyncLock>5__2 != null)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_002d:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<asyncLock>5__2 = null;
					<__lstRes>5__4 = default;
					<__uncached>5__5 = default;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<asyncLock>5__2 = null;
				<__lstRes>5__4 = default;
				<__uncached>5__5 = default;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static void SetTextureByName(RawImage rawImage, string name, string loaderName, bool isSetNativeSize = false, Action loadedCallback = null)
		{
			int num = 1;
			string text = default;
			object obj = default;
			cfg.common.Texture texture = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					text = (string)obj;
					if (string.IsNullOrWhiteSpace(text))
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					obj2 = null;
					goto IL_008a;
				case 3:
					obj2 = ((cfg.common.Texture)(texture)).Path;
					goto IL_008a;
				case 2:
					{
						TextureLoader.SetTexture((RawImage)(rawImage), (string)(text), (string)(loaderName), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (Action)(loadedCallback));
						return;
					}
					IL_008a:
					obj = obj2;
					num = 4;
					continue;
				}
				cfg.common.Texture texture2 = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(name));
				if (texture2 == null)
				{
					texture = texture2;
					num = 0;
				}
				else
				{
					texture = texture2;
					num = 3;
				}
			}
		}

		public static void SetTextureById(RawImage rawImage, int id, string loaderName, bool isSetNativeSize = false, Action loadedCallback = null)
		{
			int num = 2;
			string text = default;
			object obj2 = default;
			cfg.common.Texture texture = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = null;
					goto IL_008a;
				case 1:
					text = (string)obj2;
					if (!string.IsNullOrWhiteSpace(text))
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					obj = ((cfg.common.Texture)(texture)).Path;
					goto IL_008a;
				case 0:
					{
						TextureLoader.SetTexture((RawImage)(rawImage), (string)(text), (string)(loaderName), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (Action)(loadedCallback));
						return;
					}
					IL_008a:
					obj2 = obj;
					num = 1;
					continue;
				}
				cfg.common.Texture texture2 = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetById((id));
				if (texture2 == null)
				{
					texture = texture2;
					num = 4;
				}
				else
				{
					texture = texture2;
					num = 3;
				}
			}
		}

		public static void SetTextureByName(Image img, string name, string loaderName, bool isSetNativeSize = false)
		{
			int num = 0;
			cfg.common.Texture texture = default;
			string text = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = ((cfg.common.Texture)(texture)).Path;
					goto IL_008a;
				case 1:
					text = (string)obj2;
					if (string.IsNullOrWhiteSpace(text))
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					obj = null;
					goto IL_008a;
				case 2:
					{
						TextureLoader.SetTextureSync((Image)(img), (string)(text), (string)(loaderName), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_008a:
					obj2 = obj;
					num = 1;
					continue;
				}
				cfg.common.Texture texture2 = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(name));
				if (texture2 == null)
				{
					texture = texture2;
					num = 3;
				}
				else
				{
					texture = texture2;
					num = 4;
				}
			}
		}

		public static void SetTextureById(Image img, int id, string loaderName, bool isSetNativeSize = false)
		{
			int num = 0;
			string text = default;
			object obj2 = default;
			cfg.common.Texture texture = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = null;
					goto IL_008a;
				case 3:
					text = (string)obj2;
					if (!string.IsNullOrWhiteSpace(text))
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					obj = ((cfg.common.Texture)(texture)).Path;
					goto IL_008a;
				case 4:
					{
						TextureLoader.SetTextureSync((Image)(img), (string)(text), (string)(loaderName), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_008a:
					obj2 = obj;
					num = 3;
					continue;
				}
				cfg.common.Texture texture2 = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetById((id));
				if (texture2 == null)
				{
					texture = texture2;
					num = 1;
				}
				else
				{
					texture = texture2;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<SetTexture>d__4))]
		public static void SetTexture(RawImage rawImage, string path, string loaderName, bool isSetNativeSize = false, Action loadedCallback = null)
		{
			<SetTexture>d__4 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.rawImage = rawImage;
			stateMachine.path = path;
			stateMachine.loaderName = loaderName;
			stateMachine.isSetNativeSize = isSetNativeSize;
			stateMachine.loadedCallback = loadedCallback;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		[AsyncStateMachine(typeof(<PreloadTexturesAsync>d__5))]
		public unsafe static ETTask PreloadTexturesAsync(List<string> paths, string loaderName)
		{
			<PreloadTexturesAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.paths = paths;
			obj.loaderName = loaderName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TextureLoader.<PreloadTexturesAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool SetTextureSync(RawImage rawImage, string path, string loaderName, bool isSetNativeSize = false)
		{
			int num = 1;
			UnityEngine.Texture texture = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 8:
					texture = ((ALoader)(((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0))).Load<UnityEngine.Texture>((string)(path));
					num = ((!(UnityEngine.Object)(texture)) ? 3 : 4);
					break;
				case 6:
					((Graphic)(rawImage)).SetNativeSize();
					goto IL_00c2;
				case 4:
					((RawImage)(rawImage)).texture = (UnityEngine.Texture)(texture);
					if (isSetNativeSize)
					{
						num = 6;
						break;
					}
					goto IL_00c2;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					if (!string.IsNullOrWhiteSpace(path))
					{
						num = 7;
						break;
					}
					goto IL_0131;
				case 0:
					num = ((UnityEngine.Object)(rawImage) ? 8 : 2);
					break;
				case 7:
					if (!string.IsNullOrWhiteSpace(loaderName))
					{
						num = 0;
						break;
					}
					goto IL_0131;
				case 5:
					{
						AssetScopeBinder.RetainForOwner((UnityEngine.Component)(rawImage), (string)(path));
						return (byte)(1) != 0;
					}
					IL_00c2:
					num = 5;
					break;
					IL_0131:
					num = 9;
					break;
				}
			}
		}

		public static bool SetTextureSync(Image image, string path, string loaderName, bool isSetNativeSize = false)
		{
			int num = 0;
			Texture2D texture2D = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 1:
					num = ((!(UnityEngine.Object)(image)) ? 8 : 6);
					break;
				default:
					if (!string.IsNullOrWhiteSpace(path))
					{
						num = 3;
						break;
					}
					goto IL_0109;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					texture2D = ((ALoader)(((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0))).Load<Texture2D>((string)(path));
					num = ((UnityEngine.Object)(texture2D) ? 5 : 7);
					break;
				case 3:
					if (!string.IsNullOrWhiteSpace(loaderName))
					{
						num = 1;
						break;
					}
					goto IL_0109;
				case 4:
					return (byte)(0) != 0;
				case 2:
					((Graphic)(image)).SetNativeSize();
					goto IL_0074;
				case 5:
					((Image)(image)).sprite = (Sprite)(Sprite.Create((Texture2D)(texture2D), (new Rect(1913848805, 1913848805, ((UnityEngine.Texture)(texture2D)).width, ((UnityEngine.Texture)(texture2D)).height)), (new Vector2(1671585825, 1671585825)), (-1148162845)));
					if (isSetNativeSize)
					{
						num = 2;
						break;
					}
					goto IL_0074;
				case 9:
					{
						AssetScopeBinder.RetainForOwner((UnityEngine.Component)(image), (string)(path));
						return (byte)(1) != 0;
					}
					IL_0074:
					num = 9;
					break;
					IL_0109:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SetSpriteAsync>d__8))]
		public unsafe static ETTask<bool> SetSpriteAsync(Image image, string path, string loaderName)
		{
			<SetSpriteAsync>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.image = image;
			obj.path = path;
			obj.loaderName = loaderName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(TextureLoader.<SetSpriteAsync>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
