namespace VGame.FunctionView
{
	internal sealed class VGameUIFontRegistry : ET.Singleton<VGameUIFontRegistry>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreloadAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VGameUIFontRegistry <>4__this;

			private List<RichTextFont> <entries>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGameUIFontRegistry vGameUIFontRegistry = <>4__this;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 2;
						goto IL_01db;
					}
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 0:
							vGameUIFontRegistry.m_Loader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)("VGameUIFontRegistry"), (((byte)(0))) != 0, (((byte)(0))) != 0) as ResLoader;
							num2 = ((vGameUIFontRegistry.m_Loader != null) ? 3 : 1);
							continue;
						default:
							<entries>5__2 = ((TbRichTextFont)(((Tables)(CfgManager.tables)).TbRichTextFont)).DataList;
							if (<entries>5__2.Count == 0)
							{
								goto end_IL_0034;
							}
							num2 = 0;
							continue;
						case 1:
							Log.Error((string)("[VGameUIFontRegistry] 无法获取字体预载 Loader"));
							goto end_IL_0034;
						case 3:
						{
							List<RichTextFont>.Enumerator enumerator = <entries>5__2.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0138:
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
											goto end_IL_0127;
										}
										RichTextFont current = enumerator.Current;
										((ALoader)(vGameUIFontRegistry.m_Loader)).AddLoadTask<TMP_FontAsset>((string)(((RichTextFont)(current)).AssetPath));
										goto IL_0138;
										continue;
										end_IL_0127:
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
											goto IL_01ca;
										}
										break;
									case 0:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_01ca:
									num2 = 0;
								}
							}
							num2 = 3;
							break;
						}
						}
						goto IL_01db;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_01db:
					ETTask eTTask = default;
					RichTextFont current2 = default;
					TMP_FontAsset tMP_FontAsset = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c2;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (!((ET.Singleton<VGameUIFontRegistry>)(vGameUIFontRegistry)).IsDisposed())
							{
								num2 = 4;
								continue;
							}
							break;
						default:
							eTTask = ((ETTask)(((ALoader)(vGameUIFontRegistry.m_Loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_02c2;
						case 4:
							{
								List<RichTextFont>.Enumerator enumerator = <entries>5__2.GetEnumerator();
								try
								{
									while (true)
									{
										IL_030b:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 2:
												Log.Error((string)(ZString.Format((string)("[VGameUIFontRegistry] 字体预载失败：{0} ({1})"), (string)(((RichTextFont)(current2)).FontTag), (string)(((RichTextFont)(current2)).AssetPath))));
												break;
											default:
												current2 = enumerator.Current;
												tMP_FontAsset = AssetCache.GetCachedAsset<TMP_FontAsset>((string)(((RichTextFont)(current2)).AssetPath));
												num2 = ((UnityEngine.Object)(tMP_FontAsset) == (UnityEngine.Object)(null) ? 2 : 3);
												continue;
											case 3:
												vGameUIFontRegistry.m_Fonts[((RichTextFont)(current2)).FontTag] = tMP_FontAsset;
												vGameUIFontRegistry.m_Fonts.TryAdd(((UnityEngine.Object)(tMP_FontAsset)).name, tMP_FontAsset);
												break;
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_02f2;
												}
												num2 = 1;
												continue;
											}
											goto IL_030b;
											continue;
											end_IL_02f2:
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
											if (num < 0)
											{
												goto IL_0418;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0418:
										num2 = 0;
									}
								}
								switch (0)
								{
								default:
									TMP_Text.OnFontAssetRequest += (Func<int, string, TMP_FontAsset>)(new Func<int, string, TMP_FontAsset>(vGameUIFontRegistry.ResolveFontRequest));
									break;
								}
								break;
							}
							IL_02c2:
							num2 = 0;
							continue;
						}
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<entries>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<entries>5__2 = null;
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

		private readonly Dictionary<string, TMP_FontAsset> m_Fonts = new Dictionary<string, TMP_FontAsset>(StringComparer.Ordinal);

		private ResLoader m_Loader;

		[AsyncStateMachine(typeof(<PreloadAsync>d__2))]
		internal unsafe ETTask PreloadAsync()
		{
			<PreloadAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VGameUIFontRegistry.<PreloadAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private TMP_FontAsset ResolveFontRequest(int _, string fontAssetName)
		{
			switch (0)
			{
			default:
			{
				if (!m_Fonts.TryGetValue(fontAssetName, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public override void Dispose()
		{
			int num = 0;
			ResLoader resLoader = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 1;
					continue;
				case 2:
					((ResLoader)(resLoader)).UnloadAll();
					goto case 3;
				case 1:
					m_Loader = null;
					return;
				}
				TMP_Text.OnFontAssetRequest -= (Func<int, string, TMP_FontAsset>)(new Func<int, string, TMP_FontAsset>(ResolveFontRequest));
				m_Fonts.Clear();
				ResLoader loader = m_Loader;
				if (loader == null)
				{
					resLoader = loader;
					num = 3;
				}
				else
				{
					resLoader = loader;
					num = 2;
				}
			}
		}
	}
}
