namespace VGame.Mono
{
	public static class SpriteLoader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAssetAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Sprite> <>t__builder;

			public string loaderName;

			public string assetPath;

			private VGame.Core.Pool.PooledObject<List<string>> <__lstRes>5__2;

			private VGame.Core.Pool.PooledObject<List<string>> <__uncached>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Sprite sprite;
				try
				{
					List<string> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__lstRes>5__2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
					}
					try
					{
						List<string> list2 = default;
						if (num != 0)
						{
							switch (0)
							{
							}
							<__uncached>5__3 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list2)));
						}
						try
						{
							ALoader aLoader = default;
							int num2;
							if (num != 0)
							{
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 3:
										loaderName = "Sprite";
										goto IL_00c1;
									case 0:
										break;
									default:
										if (loaderName == null)
										{
											num2 = 3;
											continue;
										}
										goto IL_00c1;
									case 2:
										goto end_IL_009f;
										IL_00c1:
										num2 = 0;
										continue;
									}
									list.Add(assetPath);
									AssetCache.GetUncached((IList)(list), (List<string>)(list2));
									if (list2.Count > 0)
									{
										num2 = 2;
										continue;
									}
									goto IL_0253;
									continue;
									end_IL_009f:
									break;
								}
								aLoader = ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)(1))) != 0, (((byte)(0))) != 0);
								List<string>.Enumerator enumerator = list2.GetEnumerator();
								try
								{
									while (true)
									{
										IL_018a:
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
												goto end_IL_016e;
											}
											string current = enumerator.Current;
											((ALoader)(aLoader)).AddLoadTask<Sprite>((string)(current));
											goto IL_018a;
											continue;
											end_IL_016e:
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
												goto IL_01fc;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_01fc:
										num2 = 1;
									}
								}
								num2 = 2;
							}
							else
							{
								num2 = 0;
							}
							goto IL_020d;
							IL_0253:
							num2 = 1;
							goto IL_020d;
							IL_020d:
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								default:
									eTTask = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_025c;
								case 4:
									((ETTask)(eTTask)).GetResult();
									break;
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_025c;
								case 1:
									{
										sprite = AssetCache.GetCachedAssetAutoLoad<Sprite>((string)(assetPath));
										goto end_IL_020d;
									}
									IL_025c:
									num2 = 4;
									continue;
								}
								goto IL_0253;
								continue;
								end_IL_020d:
								break;
							}
						}
						finally
						{
							int num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)<__uncached>5__3/*cast due to constrained. prefix*/).Dispose();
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
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<__lstRes>5__2/*cast due to constrained. prefix*/).Dispose();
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__lstRes>5__2 = default;
					<__uncached>5__3 = default;
					((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__lstRes>5__2 = default;
				<__uncached>5__3 = default;
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Sprite)(sprite));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAtlasAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<SpriteAtlas> <>t__builder;

			public string loaderName;

			public string atlas;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SpriteAtlas spriteAtlas;
				try
				{
					int num2 = ((num == 0) ? 5 : 1);
					ETTask<SpriteAtlas> eTTask = default;
					LoaderComponent loaderComponent2 = default;
					object obj = default;
					while (true)
					{
						LoaderComponent loaderComponent;
						string text;
						switch (num2)
						{
						case 5:
							eTTask = (ETTask<SpriteAtlas>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0145;
						case 0:
							loaderComponent = loaderComponent2;
							text = atlas;
							goto IL_0182;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<SpriteAtlas>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
						{
							ALoader loader = ((LoaderComponent)(loaderComponent2)).Get((string)(obj), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask = ((ETTask<SpriteAtlas>)(SpriteLoader.LoadOwnedAtlasAsync((string)(atlas), (new AssetScopeBinder.LoaderLease(loader))))).GetAwaiter();
							if (!((ETTask<SpriteAtlas>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0145;
						}
						default:
							loaderComponent = ET.Singleton<LoaderComponent>.Instance;
							text = loaderName;
							if (text == null)
							{
								obj = text;
								loaderComponent2 = loaderComponent;
								num2 = 0;
								continue;
							}
							goto IL_0182;
						case 4:
							{
								spriteAtlas = ((ETTask<SpriteAtlas>)(eTTask)).GetResult();
								break;
							}
							IL_0145:
							num2 = 4;
							continue;
							IL_0182:
							obj = text;
							loaderComponent2 = loaderComponent;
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
					((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((SpriteAtlas)(spriteAtlas));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAtlasForOwnerAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<SpriteAtlas> <>t__builder;

			public UnityEngine.Component owner;

			public string atlas;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SpriteAtlas spriteAtlas;
				try
				{
					int num2 = ((num != 0) ? 6 : 2);
					ETTask<SpriteAtlas> eTTask = default;
					UnityEngine.Component component = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 5:
						{
							AssetScopeBinder assetScopeBinder = ((UnityEngine.Component)(owner)).GetComponentInParent<AssetScopeBinder>((((byte)(1))) != 0);
							if (!(UnityEngine.Object)(assetScopeBinder))
							{
								num2 = 4;
								continue;
							}
							obj = assetScopeBinder;
							goto IL_019b;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<SpriteAtlas>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							obj = owner;
							goto IL_019b;
						case 3:
						{
							AssetScopeBinder.LoaderLease loaderLease = AssetScopeBinder.GetOrBindLoader((UnityEngine.Component)(component), (string)("UIAtlas"));
							eTTask = ((ETTask<SpriteAtlas>)(SpriteLoader.LoadOwnedAtlasAsync((string)(atlas), (loaderLease)))).GetAwaiter();
							if (!((ETTask<SpriteAtlas>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0188;
						}
						default:
							num2 = ((UnityEngine.Object)(owner) ? 5 : 1);
							continue;
						case 2:
							eTTask = (ETTask<SpriteAtlas>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0188;
						case 1:
							spriteAtlas = null;
							break;
						case 7:
							{
								spriteAtlas = ((ETTask<SpriteAtlas>)(eTTask)).GetResult();
								break;
							}
							IL_019b:
							component = (UnityEngine.Component)obj;
							num2 = 3;
							continue;
							IL_0188:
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
					((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((SpriteAtlas)(spriteAtlas));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadOwnedAtlasAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<SpriteAtlas> <>t__builder;

			public AssetScopeBinder.LoaderLease lease;

			public string atlas;

			private ALoader <loader>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SpriteAtlas spriteAtlas;
				try
				{
					int num2 = ((num == 0) ? 9 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0134;
						case 10:
							num2 = (((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).IsLeaseActive((ALoader)(<loader>5__2), (lease.LeaseId)) ? 11 : 5);
							continue;
						case 0:
							spriteAtlas = null;
							break;
						case 6:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).IsLeaseActive((ALoader)(<loader>5__2), (lease.LeaseId))) ? 0 : 2);
							continue;
						default:
							num2 = ((!((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref lease)))->IsValid) ? 1 : 4);
							continue;
						case 4:
							<loader>5__2 = lease.Loader;
							num2 = ((!((HashSet<string>)(((ALoader)(<loader>5__2)).ResCache)).Contains((string)(atlas))) ? 10 : 8);
							continue;
						case 1:
							spriteAtlas = null;
							break;
						case 5:
							spriteAtlas = null;
							break;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							((ALoader)(<loader>5__2)).AddLoadTask((string)(atlas));
							eTTask = ((ETTask)(((ALoader)(<loader>5__2)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0134;
						case 8:
							spriteAtlas = AssetCache.GetCachedAsset<SpriteAtlas>((string)(atlas));
							break;
						case 2:
							{
								spriteAtlas = AssetCache.GetCachedAsset<SpriteAtlas>((string)(atlas));
								break;
							}
							IL_0134:
							num2 = 6;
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
					<loader>5__2 = null;
					((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<loader>5__2 = null;
				((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((SpriteAtlas)(spriteAtlas));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadSpriteAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Sprite> <>t__builder;

			public string spritePath;

			public string loaderName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Sprite sprite;
				try
				{
					int num2 = ((num != 0) ? 7 : 9);
					ETTask<Sprite> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							sprite = ((ETTask<Sprite>)(eTTask)).GetResult();
							break;
						default:
							num2 = ((num == (1)) ? 1 : 3);
							continue;
						case 2:
							eTTask = ((ETTask<Sprite>)(SpriteLoader.LoadAssetAsync((string)(spritePath), (string)(loaderName)))).GetAwaiter();
							if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006a;
						case 3:
							num2 = (spritePath.EndsWith(".png") ? 2 : 6);
							continue;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask<Sprite>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d6;
						case 9:
							eTTask = (ETTask<Sprite>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006a;
						case 6:
						{
							(string, string) tuple = SpriteLoader.GetAtlasSpritePathByConfigPath((string)(spritePath));
							string item = tuple.Item1;
							string item2 = tuple.Item2;
							eTTask = ((ETTask<Sprite>)(SpriteLoader.LoadSpriteByAtlasAsync((string)(item), (string)(item2), (string)(loaderName)))).GetAwaiter();
							if (!((ETTask<Sprite>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00d6;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Sprite>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								sprite = ((ETTask<Sprite>)(eTTask)).GetResult();
								break;
							}
							IL_00d6:
							num2 = 4;
							continue;
							IL_006a:
							num2 = 5;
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
					((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Sprite)(sprite));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadSpriteByAtlasAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Sprite> <>t__builder;

			public string atlas;

			public string loaderName;

			public string spriteName;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Sprite sprite;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<SpriteAtlas> eTTask = default;
					SpriteAtlas spriteAtlas = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							sprite = null;
							break;
						default:
							eTTask = ((ETTask<SpriteAtlas>)(SpriteLoader.LoadAtlasAsync((string)(atlas), (string)(loaderName)))).GetAwaiter();
							if (!((ETTask<SpriteAtlas>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0058;
						case 3:
							spriteAtlas = ((ETTask<SpriteAtlas>)(eTTask)).GetResult();
							num2 = ((!(UnityEngine.Object)(spriteAtlas)) ? 5 : 4);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<SpriteAtlas>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask<SpriteAtlas>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 4:
							{
								sprite = ((SpriteAtlas)(spriteAtlas)).GetSprite((string)(spriteName));
								break;
							}
							IL_0058:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Sprite)(sprite));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Sprite>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static Sprite LoadSpriteByAtlas(string atlas, string spriteName, string loaderName = null)
		{
			int num = 0;
			SpriteAtlas spriteAtlas = default;
			while (true)
			{
				switch (num)
				{
				default:
					spriteAtlas = SpriteLoader.LoadAtlas((string)(atlas), (string)(loaderName));
					if (!(UnityEngine.Object)(spriteAtlas))
					{
						return null;
					}
					break;
				case 1:
					return ((SpriteAtlas)(spriteAtlas)).GetSprite((string)(spriteName));
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<LoadSpriteByAtlasAsync>d__1))]
		public unsafe static ETTask<Sprite> LoadSpriteByAtlasAsync(string atlas, string spriteName, string loaderName = null)
		{
			<LoadSpriteByAtlasAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Sprite>.Create();
			obj.atlas = atlas;
			obj.spriteName = spriteName;
			obj.loaderName = loaderName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteLoader.<LoadSpriteByAtlasAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAtlasAsync>d__2))]
		public unsafe static ETTask<SpriteAtlas> LoadAtlasAsync(string atlas, string loaderName = null)
		{
			<LoadAtlasAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<SpriteAtlas>.Create();
			obj.atlas = atlas;
			obj.loaderName = loaderName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteLoader.<LoadAtlasAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAtlasForOwnerAsync>d__3))]
		public unsafe static ETTask<SpriteAtlas> LoadAtlasForOwnerAsync(string atlas, UnityEngine.Component owner)
		{
			<LoadAtlasForOwnerAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<SpriteAtlas>.Create();
			obj.atlas = atlas;
			obj.owner = owner;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteLoader.<LoadAtlasForOwnerAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadOwnedAtlasAsync>d__4))]
		private unsafe static ETTask<SpriteAtlas> LoadOwnedAtlasAsync(string atlas, AssetScopeBinder.LoaderLease lease)
		{
			<LoadOwnedAtlasAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<SpriteAtlas>.Create();
			obj.atlas = atlas;
			obj.lease = lease;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteLoader.<LoadOwnedAtlasAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<SpriteAtlas>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static SpriteAtlas LoadAtlas(string atlas, string loaderName = null)
		{
			if (loaderName == null)
			{
				loaderName = atlas;
			}
			return 0 switch
			{
				_ => ((ALoader)(((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)(loaderName), (((byte)(1))) != 0, (((byte)(0))) != 0))).Load<SpriteAtlas>((string)(atlas)), 
			};
		}

		[AsyncStateMachine(typeof(<LoadSpriteAsync>d__6))]
		public unsafe static ETTask<Sprite> LoadSpriteAsync(string spritePath, string loaderName = null)
		{
			<LoadSpriteAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Sprite>.Create();
			obj.spritePath = spritePath;
			obj.loaderName = loaderName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteLoader.<LoadSpriteAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadAssetAsync>d__7))]
		public unsafe static ETTask<Sprite> LoadAssetAsync(string assetPath, string loaderName = null)
		{
			<LoadAssetAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Sprite>.Create();
			obj.assetPath = assetPath;
			obj.loaderName = loaderName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteLoader.<LoadAssetAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Sprite>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static (string atlas, string spriteName) GetAtlasSpritePathByConfigPath(string spriteLoadPath)
		{
			int num = 0;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (atlas: string.Empty, spriteName: string.Empty);
				default:
					array = spriteLoadPath.Split((char)47, (StringSplitOptions)(0));
					num = ((array.Length < 2) ? 2 : 1);
					break;
				case 1:
				{
					string item = array[ExprUtility.Multiply((-1691519837), (0))];
					string path = array[ExprUtility.Subtract((array.Length), (1))];
					path = Path.GetFileNameWithoutExtension(path);
					return (atlas: item, spriteName: path);
				}
				}
			}
		}

		public static string GetAddressAblePath(this Sprite sprite)
		{
			UnityEngine.Debug.LogWarning(("Addressable信息只能在编辑器模式下获取"));
			return null;
		}
	}
}
