namespace VGame.Function
{
	[FriendOf(typeof(MemoryCardComponent))]
	[FriendOf(typeof(MemoryCardComponent))]
	public static class MemoryCardComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_MemoryCardComponent_ResetSystem : ResetSystem<MemoryCardComponent>
		{
			protected override void Reset(MemoryCardComponent self)
			{
				MemoryCardComponentSystem.Reset((MemoryCardComponent)(self));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass17_0
		{
			public byte[] bytes;

			internal unsafe string <GenerateHashAsync>b__0()
			{
				using MD5 mD = MD5.Create();
				switch (0)
				{
				default:
				{
					byte[] array = mD.ComputeHash(bytes);
					Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
					try
					{
						int num = 2;
						byte[] array2 = default;
						int num2 = default;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								byte b = array2[num2];
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(b.ToString("x2")));
								num2 += 1;
								goto IL_00c0;
							}
							default:
								array2 = array;
								num2 = 0;
								goto IL_00c0;
							case 1:
								num = ((num2 >= array2.Length) ? 3 : 0);
								break;
							case 3:
								{
									return utf16ValueStringBuilder.ToString();
								}
								IL_00c0:
								num = 1;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GenerateHashAsync>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<string> <>t__builder;

			public byte[] bytes;

			private TaskAwaiter<string> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				string text;
				try
				{
					if (num == 0)
					{
						goto IL_0095;
					}
					int num2 = 1;
					<>c__DisplayClass17_0 obj = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (obj.bytes.Length != 0)
							{
								break;
							}
							goto IL_008b;
						case 0:
							text = string.Empty;
							goto end_IL_002d;
						default:
							{
								obj = new <>c__DisplayClass17_0();
								obj.bytes = bytes;
								if (obj.bytes != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_008b;
							}
							IL_008b:
							num2 = 0;
							continue;
						}
						goto IL_0095;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0095:
					try
					{
						num2 = ((num != 0) ? 3 : 2);
						TaskAwaiter<string> taskAwaiter = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								taskAwaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_00b7;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = taskAwaiter;
								((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<string>*)((UIntPtr)(&taskAwaiter)), ref this);
								return;
							default:
								taskAwaiter = System.Threading.Tasks.Task.Run((Func<string>)obj.<GenerateHashAsync>b__0).GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_00b7;
							case 0:
								{
									text = taskAwaiter.GetResult();
									break;
								}
								IL_00b7:
								num2 = 0;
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
							Log.LogError((ex));
							Log.LogError((string)("[MemoryCard] 无法生成哈希"));
							text = string.Empty;
							break;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((string)(text));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadBuiltInMemoryCard>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Texture2D> <>t__builder;

			public string path;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Texture2D texture2D;
				try
				{
					int num2 = ((num != 0) ? 5 : 0);
					Texture2D texture2D2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							texture2D2 = AssetCache.GetCachedAsset<Texture2D>((string)(path));
							num2 = ((!(UnityEngine.Object)(texture2D2) != (UnityEngine.Object)(null)) ? 6 : 1);
							continue;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005c;
						case 7:
							texture2D = null;
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = (string.IsNullOrEmpty(path) ? 7 : 2);
							continue;
						case 1:
							texture2D = texture2D2;
							break;
						case 6:
						{
							ALoader aLoader = ((LoaderComponent)(Singleton<LoaderComponent>.Instance)).Get((string)("MemoryCardComponent"), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((ALoader)(aLoader)).AddLoadTask<Texture2D>((string)(path));
							eTTask = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_005c;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								texture2D = AssetCache.GetCachedAsset<Texture2D>((string)(path));
								break;
							}
							IL_005c:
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
					((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Texture2D)(texture2D));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadMemoryCard>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Texture2D> <>t__builder;

			public MemoryCardBriefData briefData;

			public MemoryCardComponent self;

			private int <width>5__2;

			private int <height>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Texture2D texture2D;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 6;
						goto IL_0374;
					}
					num2 = 6;
					string[] array2 = default;
					int result = default;
					string text = default;
					string text2 = default;
					int num3 = default;
					int result2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (int.TryParse(array2[5], out result))
							{
								num2 = 5;
								continue;
							}
							goto IL_01f5;
						case 9:
							text = Path.Combine(MemoryCardComponentSystem.GetLocalMemoryCardFolder((MemoryCardComponent)(self)), text2);
							num2 = (File.Exists(text) ? 3 : 4);
							continue;
						case 10:
							texture2D = null;
							goto end_IL_0030;
						case 1:
							if (array2.Length > 5)
							{
								num2 = 0;
								continue;
							}
							goto IL_01f5;
						case 7:
						{
							<width>5__2 = 1920;
							<height>5__3 = 1080;
							string text3 = text2;
							char[] array = new char[2];
							array[0] = (char)ExprUtility.Multiply((961009273), (-355420265));
							array[1] = (char)ExprUtility.Xor((-1358065151), (-1358065105));
							array2 = text3.Split(array);
							if (array2.Length > ExprUtility.Add((2018297415), (-2018297411)))
							{
								num2 = 8;
								continue;
							}
							goto IL_0081;
						}
						case 4:
							Log.LogWarning((string)("[MemoryCard] 回忆卡本地文件不存在，文件名：{0}"), (string)(text2));
							texture2D = null;
							goto end_IL_0030;
						default:
							text2 = ((MemoryCardBriefData)(briefData)).PictureUrl;
							num3 = ((MemoryCardBriefData)(briefData)).PictureFileSize;
							num2 = ((!string.IsNullOrEmpty(text2)) ? 7 : 10);
							continue;
						case 5:
							<height>5__3 = result;
							goto IL_01f5;
						case 8:
							if (int.TryParse(array2[ExprUtility.Add((2018297415), (-2018297411))], out result2))
							{
								num2 = 2;
								continue;
							}
							goto IL_0081;
						case 2:
							<width>5__2 = result2;
							goto IL_0081;
						case 3:
							{
								if (num3 > 0)
								{
									long num4;
									try
									{
										num4 = 0 switch
										{
											_ => new FileInfo(text).Length, 
										};
									}
									catch (Exception ex)
									{
										switch (0)
										{
										default:
											Log.LogError((ex));
											num4 = -1;
											break;
										}
									}
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 1:
											goto end_IL_02d1;
										}
										if (num4 != num3)
										{
											num2 = 1;
											continue;
										}
										goto IL_0454;
										continue;
										end_IL_02d1:
										break;
									}
									Log.LogWarning((string)("[MemoryCard] 本地文件 fileSize 与服务器不一致，删除文件，文件名：{0}，期望：{1}，实际：{2}"), (string)(text2), (num3), (num4));
									try
									{
										switch (0)
										{
										default:
											File.Delete(text);
											break;
										}
									}
									catch (Exception ex2)
									{
										switch (0)
										{
										default:
											Log.LogError((ex2));
											break;
										}
									}
									num2 = 0;
									break;
								}
								goto IL_0454;
							}
							IL_0081:
							num2 = 1;
							continue;
							IL_0454:
							num2 = 2;
							break;
							IL_01f5:
							num2 = 9;
							continue;
						}
						goto IL_0374;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_0374:
					ETTask<byte[]> eTTask = default;
					byte[] array3 = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask<byte[]>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0441;
						default:
							texture2D = null;
							break;
						case 2:
							eTTask = ((ETTask<byte[]>)(MemoryCardComponentSystem.LoadMemoryCardFromLocal((MemoryCardComponent)(self), (string)(text2)))).GetAwaiter();
							if (!((ETTask<byte[]>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0441;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<byte[]>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							texture2D = null;
							break;
						case 1:
							array3 = ((ETTask<byte[]>)(eTTask)).GetResult();
							num2 = ((array3 != null) ? 5 : 4);
							continue;
						case 5:
							{
								texture2D = MemoryCardComponentSystem.GenerateTexture((array3), (<width>5__2), (<height>5__3));
								break;
							}
							IL_0441:
							num2 = 1;
							continue;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Texture2D)(texture2D));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadMemoryCardFromLocal>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<byte[]> <>t__builder;

			public MemoryCardComponent self;

			public string fileName;

			private string <filePath>5__2;

			private TaskAwaiter<byte[]> <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				byte[] array;
				try
				{
					if (num == 0)
					{
						goto IL_00a2;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							<filePath>5__2 = Path.Combine(MemoryCardComponentSystem.GetLocalMemoryCardFolder((MemoryCardComponent)(self)), fileName);
							if (!File.Exists(<filePath>5__2))
							{
								goto IL_0047;
							}
							break;
						case 1:
							Log.LogInfo((string)("[MemoryCard] 无法读取回忆卡，文件不存在，文件路径：{0}"), (string)(<filePath>5__2));
							array = null;
							goto end_IL_002d;
						}
						goto IL_00a2;
						IL_0047:
						num2 = 1;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_00a2:
					try
					{
						num2 = ((num == 0) ? 0 : 2);
						TaskAwaiter<byte[]> taskAwaiter = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = taskAwaiter;
								((ETAsyncTaskMethodBuilder<byte[]>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<byte[]>*)((UIntPtr)(&taskAwaiter)), ref this);
								return;
							case 0:
								taskAwaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_0172;
							default:
								taskAwaiter = File.ReadAllBytesAsync(<filePath>5__2).GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0172;
							case 1:
								{
									array = taskAwaiter.GetResult();
									break;
								}
								IL_0172:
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
						default:
							Log.LogError((ex));
							Log.LogError((string)("[MemoryCard] 无法读取回忆卡，文件路径：{0}"), (string)(<filePath>5__2));
							array = null;
							break;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<filePath>5__2 = null;
					((ETAsyncTaskMethodBuilder<byte[]>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<filePath>5__2 = null;
				((ETAsyncTaskMethodBuilder<byte[]>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((array));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<byte[]>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadScriptIllustration>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Texture2D> <>t__builder;

			public int scriptID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Texture2D texture2D;
				try
				{
					int num2 = ((num != 0) ? 6 : 4);
					cfg.Cultivation.CCultivationScript cCultivationScript = default;
					cfg.common.Texture texture = default;
					ETTask<Texture2D> eTTask = default;
					string text = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 9:
							obj = null;
							goto IL_023b;
						case 1:
						{
							cfg.common.Texture texture2 = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptCardPic));
							if (texture2 == null)
							{
								texture = texture2;
								num2 = 9;
							}
							else
							{
								texture = texture2;
								num2 = 0;
							}
							continue;
						}
						case 8:
							texture2D = null;
							break;
						case 10:
							eTTask = ((ETTask<Texture2D>)(MemoryCardComponentSystem.LoadBuiltInMemoryCard((string)(text)))).GetAwaiter();
							if (!((ETTask<Texture2D>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0213;
						case 4:
							eTTask = (ETTask<Texture2D>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0213;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Texture2D>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
							if (cCultivationScript != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_010a;
						case 7:
							text = (string)obj2;
							num2 = ((!string.IsNullOrEmpty(text)) ? 10 : 5);
							continue;
						case 5:
							texture2D = null;
							break;
						case 0:
							obj = ((cfg.common.Texture)(texture)).Path;
							goto IL_023b;
						case 11:
							if (!string.IsNullOrEmpty(((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptCardPic))
							{
								num2 = 1;
								continue;
							}
							goto IL_010a;
						case 3:
							{
								texture2D = ((ETTask<Texture2D>)(eTTask)).GetResult();
								break;
							}
							IL_0213:
							num2 = 3;
							continue;
							IL_010a:
							num2 = 8;
							continue;
							IL_023b:
							obj2 = obj;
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
					((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Texture2D)(texture2D));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestMemoryCardCollect>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int cardId;

			public bool isFavorited;

			public MemoryCardComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num == 0) ? 3 : 4);
					ETTask<NetworkResult<ZoneMemoryCardCollectResp>> eTTask = default;
					NetworkResult<ZoneMemoryCardCollectResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMemoryCardCollectResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask<NetworkResult<ZoneMemoryCardCollectResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0051;
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							flag = (byte)(1) != 0;
							break;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneMemoryCardCollectResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneMemoryCardCollectResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 2 : 1);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("MemoryCard"), (ZoneClientCmd)(ExprUtility.Add((-1874979346), (1926412823))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("CardId={0}, IsFavorited={1}"), (cardId), ((isFavorited ? ((byte)1) : ((byte)0))) != 0);
							ZoneMemoryCardCollectReq zoneMemoryCardCollectReq = new ZoneMemoryCardCollectReq();
							((ZoneMemoryCardCollectReq)(zoneMemoryCardCollectReq)).CardId = (cardId);
							((ZoneMemoryCardCollectReq)(zoneMemoryCardCollectReq)).IsFavorited = ((isFavorited ? ((byte)1) : ((byte)0))) != 0;
							ZoneMemoryCardCollectReq zoneMemoryCardCollectReq2 = zoneMemoryCardCollectReq;
							eTTask = ((ETTask<NetworkResult<ZoneMemoryCardCollectResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMemoryCardCollectResp>(((uint)(51433477)), (IMsg)(zoneMemoryCardCollectReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMemoryCardCollectResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0051;
						}
						case 2:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)(0) != 0;
								break;
							}
							IL_0051:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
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
		private struct <RequestMemoryCardDetail>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<MemoryCardDetailData> <>t__builder;

			public int scriptID;

			public int cardID;

			public MemoryCardComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryCardDetailData memoryCardDetailData;
				try
				{
					int num2 = ((num == 0) ? 4 : 6);
					RepeatedField<ZoneMemoryCardDetailMsg> repeatedField = default;
					object obj = default;
					ETTask<NetworkResult<ZoneMemoryCardInfoResp>> eTTask = default;
					ZoneMemoryCardInfoResp zoneMemoryCardInfoResp2 = default;
					NetworkResult<ZoneMemoryCardInfoResp> networkResult = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 9:
							repeatedField = (RepeatedField<ZoneMemoryCardDetailMsg>)obj;
							if (repeatedField != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_009e;
						case 4:
							eTTask = (ETTask<NetworkResult<ZoneMemoryCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0072;
						case 0:
							obj2 = ((ZoneMemoryCardInfoResp)(zoneMemoryCardInfoResp2)).MemoryCardList;
							goto IL_02c5;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("MemoryCard"), (ZoneClientCmd)(51433473));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("ScriptId={0}, CardId={1}"), (scriptID), (cardID));
							ZoneMemoryCardInfoReq zoneMemoryCardInfoReq = new ZoneMemoryCardInfoReq();
							((ZoneMemoryCardInfoReq)(zoneMemoryCardInfoReq)).ScriptId = (scriptID);
							((RepeatedField<int>)(((ZoneMemoryCardInfoReq)(zoneMemoryCardInfoReq)).CardIdList)).Add((cardID));
							ZoneMemoryCardInfoReq zoneMemoryCardInfoReq2 = zoneMemoryCardInfoReq;
							eTTask = ((ETTask<NetworkResult<ZoneMemoryCardInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMemoryCardInfoResp>(((uint)51433473), (IMsg)(zoneMemoryCardInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMemoryCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0072;
						}
						case 8:
						{
							ZoneMemoryCardInfoResp zoneMemoryCardInfoResp = ((NetworkResult<ZoneMemoryCardInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneMemoryCardInfoResp == null)
							{
								zoneMemoryCardInfoResp2 = zoneMemoryCardInfoResp;
								num2 = 10;
							}
							else
							{
								zoneMemoryCardInfoResp2 = zoneMemoryCardInfoResp;
								num2 = 0;
							}
							continue;
						}
						case 5:
							if (((RepeatedField<ZoneMemoryCardDetailMsg>)(repeatedField)).Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 2;
								continue;
							}
							goto IL_009e;
						case 10:
							obj2 = null;
							goto IL_02c5;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneMemoryCardInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneMemoryCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 8;
								continue;
							}
							goto IL_009e;
						case 2:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							memoryCardDetailData = ServerDataConverter.GetMemoryCardDetailData((ZoneMemoryCardDetailMsg)(((RepeatedField<ZoneMemoryCardDetailMsg>)(repeatedField))[(0)]));
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<MemoryCardDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMemoryCardInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								memoryCardDetailData = null;
								break;
							}
							IL_02c5:
							obj = obj2;
							num2 = 9;
							continue;
							IL_0072:
							num2 = 7;
							continue;
							IL_009e:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<MemoryCardDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<MemoryCardDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((MemoryCardDetailData)(memoryCardDetailData));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<MemoryCardDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestMemoryCardDetails>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<List<MemoryCardBriefData>> <>t__builder;

			public IEnumerable<int> cardIDs;

			public int scriptID;

			public MemoryCardComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				List<MemoryCardBriefData> list2;
				try
				{
					int num2 = ((num == 0) ? 8 : 2);
					RepeatedField<ZoneMemoryCardDetailMsg> repeatedField = default;
					object obj = default;
					List<int> list3 = default;
					ETTask<NetworkResult<ZoneMemoryCardInfoResp>> eTTask = default;
					NetworkResult<ZoneMemoryCardInfoResp> networkResult = default;
					ZoneMemoryCardInfoResp zoneMemoryCardInfoResp2 = default;
					List<MemoryCardBriefData> list = default;
					MemoryCardBriefData memoryCardBriefData = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 4:
							list2 = new List<MemoryCardBriefData>();
							goto end_IL_0030;
						case 5:
							repeatedField = (RepeatedField<ZoneMemoryCardDetailMsg>)obj;
							if (repeatedField != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_03e7;
						case 10:
						{
							<log>5__2 = NetLogContext.For((string)("MemoryCard"), (ZoneClientCmd)(51433473));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("Count={0}"), (list3.Count));
							ZoneMemoryCardInfoReq zoneMemoryCardInfoReq = new ZoneMemoryCardInfoReq();
							((ZoneMemoryCardInfoReq)(zoneMemoryCardInfoReq)).ScriptId = (scriptID);
							ZoneMemoryCardInfoReq zoneMemoryCardInfoReq2 = zoneMemoryCardInfoReq;
							((RepeatedField<int>)(((ZoneMemoryCardInfoReq)(zoneMemoryCardInfoReq2)).CardIdList)).AddRange((IEnumerable<int>)(list3));
							eTTask = ((ETTask<NetworkResult<ZoneMemoryCardInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMemoryCardInfoResp>(((uint)51433473), (IMsg)(zoneMemoryCardInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMemoryCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01f9;
						}
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<List<MemoryCardBriefData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMemoryCardInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
							networkResult = ((ETTask<NetworkResult<ZoneMemoryCardInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneMemoryCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 6;
								continue;
							}
							num2 = 1;
							break;
						case 13:
							if (((RepeatedField<ZoneMemoryCardDetailMsg>)(repeatedField)).Count > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_03e7;
						case 1:
							obj2 = null;
							goto IL_02f6;
						case 0:
							obj2 = ((ZoneMemoryCardInfoResp)(zoneMemoryCardInfoResp2)).MemoryCardList;
							goto IL_02f6;
						default:
							num2 = ((cardIDs == null) ? 4 : 11);
							continue;
						case 6:
						{
							list = new List<MemoryCardBriefData>();
							ZoneMemoryCardInfoResp zoneMemoryCardInfoResp = ((NetworkResult<ZoneMemoryCardInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneMemoryCardInfoResp == null)
							{
								zoneMemoryCardInfoResp2 = zoneMemoryCardInfoResp;
								num2 = 1;
							}
							else
							{
								zoneMemoryCardInfoResp2 = zoneMemoryCardInfoResp;
								num2 = 0;
							}
							continue;
						}
						case 8:
							eTTask = (ETTask<NetworkResult<ZoneMemoryCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f9;
						case 11:
							list3 = ((IEnumerable<int>)(cardIDs)).ToList();
							num2 = ((list3.Count != 0) ? 10 : 9);
							continue;
						case 9:
							list2 = new List<MemoryCardBriefData>();
							goto end_IL_0030;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								IEnumerator<ZoneMemoryCardDetailMsg> enumerator = repeatedField.GetEnumerator();
								try
								{
									while (true)
									{
										IL_035d:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											default:
												memoryCardBriefData = ServerDataConverter.GetMemoryCardBriefData((ZoneMemoryCardDetailMsg)(enumerator.Current));
												if (memoryCardBriefData != null)
												{
													num2 = 0;
													continue;
												}
												break;
											case 0:
												list.Add(memoryCardBriefData);
												break;
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 2;
													continue;
												}
												goto end_IL_0326;
											}
											goto IL_035d;
											continue;
											end_IL_0326:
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
								goto IL_03e7;
							}
							IL_03e7:
							num2 = 0;
							break;
							IL_02f6:
							obj = obj2;
							num2 = 5;
							continue;
							IL_01f9:
							num2 = 12;
							continue;
						}
						switch (num2)
						{
						default:
							list2 = list;
							break;
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							list2 = null;
							break;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<List<MemoryCardBriefData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<List<MemoryCardBriefData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((List<MemoryCardBriefData>)(list2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<List<MemoryCardBriefData>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestMemoryCardList>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<MemoryCardBriefInfoResult> <>t__builder;

			public int scriptId;

			public ZoneMemoryCardSortType sortType;

			public MemoryCardComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MemoryCardBriefInfoResult memoryCardBriefInfoResult;
				try
				{
					int num2 = ((num == 0) ? 6 : 5);
					ETTask<NetworkResult<ZoneMemoryCardBriefInfoResp>> eTTask = default;
					MemoryCardBriefInfoResult memoryCardBriefInfoResult4 = default;
					MemoryCardBriefInfoResult memoryCardBriefInfoResult3 = default;
					ZoneMemoryCardBriefInfoResp zoneMemoryCardBriefInfoResp2 = default;
					MemoryCardBriefInfoResult memoryCardBriefInfoResult7 = default;
					MemoryCardBriefInfoResult memoryCardBriefInfoResult5 = default;
					int totalCount = default;
					NetworkResult<ZoneMemoryCardBriefInfoResp> networkResult = default;
					while (true)
					{
						MemoryCardBriefInfoResult memoryCardBriefInfoResult8;
						MemoryCardBriefInfoResult memoryCardBriefInfoResult6;
						int num3;
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<MemoryCardBriefInfoResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMemoryCardBriefInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("MemoryCard"), (ZoneClientCmd)(51433474));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("ScriptId={0}, SortType={1}"), (scriptId), ((int)sortType));
							ZoneMemoryCardBriefInfoReq zoneMemoryCardBriefInfoReq = new ZoneMemoryCardBriefInfoReq();
							((ZoneMemoryCardBriefInfoReq)(zoneMemoryCardBriefInfoReq)).ScriptId = (scriptId);
							((ZoneMemoryCardBriefInfoReq)(zoneMemoryCardBriefInfoReq)).SortType = ((int)sortType);
							ZoneMemoryCardBriefInfoReq zoneMemoryCardBriefInfoReq2 = zoneMemoryCardBriefInfoReq;
							eTTask = ((ETTask<NetworkResult<ZoneMemoryCardBriefInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMemoryCardBriefInfoResp>(((uint)51433474), (IMsg)(zoneMemoryCardBriefInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMemoryCardBriefInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_016a;
						}
						case 0:
							memoryCardBriefInfoResult8 = memoryCardBriefInfoResult4;
							memoryCardBriefInfoResult6 = memoryCardBriefInfoResult3;
							num3 = ((ZoneMemoryCardBriefInfoResp)(zoneMemoryCardBriefInfoResp2)).TotalCount;
							goto IL_02cc;
						case 3:
						{
							MemoryCardBriefInfoResult memoryCardBriefInfoResult9 = memoryCardBriefInfoResult7;
							memoryCardBriefInfoResult5.TotalCount = totalCount;
							memoryCardBriefInfoResult = memoryCardBriefInfoResult9;
							break;
						}
						case 4:
							memoryCardBriefInfoResult8 = memoryCardBriefInfoResult4;
							memoryCardBriefInfoResult6 = memoryCardBriefInfoResult3;
							num3 = 0;
							goto IL_02cc;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneMemoryCardBriefInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016a;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneMemoryCardBriefInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneMemoryCardBriefInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 8 : 2);
							continue;
						case 8:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							MemoryCardBriefInfoResult memoryCardBriefInfoResult2 = new MemoryCardBriefInfoResult
							{
								List = ServerDataConverter.ToList((IEnumerable<ZoneMemoryCardDetailMsg>)(((ZoneMemoryCardBriefInfoResp)(((NetworkResult<ZoneMemoryCardBriefInfoResp>*)((nint)(&networkResult)))->Data)).MemoryCardDetailList), (Func<ZoneMemoryCardDetailMsg, MemoryCardBriefData>)(new Func<ZoneMemoryCardDetailMsg, MemoryCardBriefData>(ServerDataConverter.GetMemoryCardBriefData))),
								IndexList = ServerDataConverter.ToList((IEnumerable<ZoneMemoryCardBriefInfo>)(((ZoneMemoryCardBriefInfoResp)(((NetworkResult<ZoneMemoryCardBriefInfoResp>*)((nint)(&networkResult)))->Data)).MemoryCardIndexList), (Func<ZoneMemoryCardBriefInfo, MemoryCardBriefData>)(new Func<ZoneMemoryCardBriefInfo, MemoryCardBriefData>(ServerDataConverter.GetMemoryCardBriefData)))
							};
							ZoneMemoryCardBriefInfoResp zoneMemoryCardBriefInfoResp = ((NetworkResult<ZoneMemoryCardBriefInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneMemoryCardBriefInfoResp == null)
							{
								zoneMemoryCardBriefInfoResp2 = zoneMemoryCardBriefInfoResp;
								memoryCardBriefInfoResult3 = memoryCardBriefInfoResult2;
								memoryCardBriefInfoResult4 = memoryCardBriefInfoResult2;
								num2 = 4;
							}
							else
							{
								zoneMemoryCardBriefInfoResp2 = zoneMemoryCardBriefInfoResp;
								memoryCardBriefInfoResult3 = memoryCardBriefInfoResult2;
								memoryCardBriefInfoResult4 = memoryCardBriefInfoResult2;
								num2 = 0;
							}
							continue;
						}
						case 2:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								memoryCardBriefInfoResult = null;
								break;
							}
							IL_02cc:
							totalCount = num3;
							memoryCardBriefInfoResult5 = memoryCardBriefInfoResult6;
							memoryCardBriefInfoResult7 = memoryCardBriefInfoResult8;
							num2 = 3;
							continue;
							IL_016a:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<MemoryCardBriefInfoResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<MemoryCardBriefInfoResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((MemoryCardBriefInfoResult)(memoryCardBriefInfoResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<MemoryCardBriefInfoResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestMemoryCardRecycle>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<AwardNotify> <>t__builder;

			public int cardId;

			public MemoryCardComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AwardNotify awardNotify;
				try
				{
					int num2 = ((num == 0) ? 7 : 1);
					ETTask<NetworkResult<ZoneMemoryCardRecycleResp>> eTTask = default;
					object obj2 = default;
					NetworkResult<ZoneMemoryCardRecycleResp> networkResult = default;
					ZoneMemoryCardRecycleResp zoneMemoryCardRecycleResp = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						default:
						{
							<log>5__2 = NetLogContext.For((string)("MemoryCard"), (ZoneClientCmd)(51433476));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("CardId={0}"), (cardId));
							ZoneMemoryCardRecycleReq zoneMemoryCardRecycleReq = new ZoneMemoryCardRecycleReq();
							((ZoneMemoryCardRecycleReq)(zoneMemoryCardRecycleReq)).CardId = (cardId);
							ZoneMemoryCardRecycleReq zoneMemoryCardRecycleReq2 = zoneMemoryCardRecycleReq;
							eTTask = ((ETTask<NetworkResult<ZoneMemoryCardRecycleResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMemoryCardRecycleResp>(((uint)ExprUtility.Xor((-378030521), (-362322365))), (IMsg)(zoneMemoryCardRecycleReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMemoryCardRecycleResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0201;
						}
						case 6:
							awardNotify = (AwardNotify)obj2;
							break;
						case 2:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							ZoneMemoryCardRecycleResp zoneMemoryCardRecycleResp2 = ((NetworkResult<ZoneMemoryCardRecycleResp>*)((nint)(&networkResult)))->Data;
							if (zoneMemoryCardRecycleResp2 == null)
							{
								zoneMemoryCardRecycleResp = zoneMemoryCardRecycleResp2;
								num2 = 4;
							}
							else
							{
								zoneMemoryCardRecycleResp = zoneMemoryCardRecycleResp2;
								num2 = 3;
							}
							continue;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<AwardNotify>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMemoryCardRecycleResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneMemoryCardRecycleResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0201;
						case 8:
							networkResult = ((ETTask<NetworkResult<ZoneMemoryCardRecycleResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneMemoryCardRecycleResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 2 : 5);
							continue;
						case 4:
							obj = null;
							goto IL_024f;
						case 3:
							obj = ((ZoneMemoryCardRecycleResp)(zoneMemoryCardRecycleResp)).AwardNotify;
							goto IL_024f;
						case 5:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								awardNotify = null;
								break;
							}
							IL_024f:
							obj2 = obj;
							num2 = 6;
							continue;
							IL_0201:
							num2 = 8;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<AwardNotify>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<AwardNotify>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((AwardNotify)(awardNotify));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<AwardNotify>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestMemoryCardRename>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<string> <>t__builder;

			public int cardId;

			public string name;

			public MemoryCardComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				string text;
				try
				{
					int num2 = ((num == 0) ? 6 : 8);
					ETTask<NetworkResult<ZoneMemoryCardRenameResp>> eTTask = default;
					object obj = default;
					NetworkResult<ZoneMemoryCardRenameResp> networkResult = default;
					ZoneMemoryCardRenameResp zoneMemoryCardRenameResp2 = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMemoryCardRenameResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							text = (string)obj;
							break;
						case 2:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							ZoneMemoryCardRenameResp zoneMemoryCardRenameResp = ((NetworkResult<ZoneMemoryCardRenameResp>*)((nint)(&networkResult)))->Data;
							if (zoneMemoryCardRenameResp == null)
							{
								zoneMemoryCardRenameResp2 = zoneMemoryCardRenameResp;
								num2 = 0;
							}
							else
							{
								zoneMemoryCardRenameResp2 = zoneMemoryCardRenameResp;
								num2 = 4;
							}
							continue;
						}
						case 4:
							obj2 = ((ZoneMemoryCardRenameResp)(zoneMemoryCardRenameResp2)).Name;
							goto IL_0272;
						case 0:
							obj2 = null;
							goto IL_0272;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("MemoryCard"), (ZoneClientCmd)(51433478));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("CardId={0}"), (cardId));
							ZoneMemoryCardRenameReq zoneMemoryCardRenameReq = new ZoneMemoryCardRenameReq();
							((ZoneMemoryCardRenameReq)(zoneMemoryCardRenameReq)).CardId = (cardId);
							((ZoneMemoryCardRenameReq)(zoneMemoryCardRenameReq)).Name = (string)(name);
							ZoneMemoryCardRenameReq zoneMemoryCardRenameReq2 = zoneMemoryCardRenameReq;
							eTTask = ((ETTask<NetworkResult<ZoneMemoryCardRenameResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMemoryCardRenameResp>(((uint)ExprUtility.Add((-1090062151), (1141495629))), (IMsg)(zoneMemoryCardRenameReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMemoryCardRenameResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00dc;
						}
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneMemoryCardRenameResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneMemoryCardRenameResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 5 : 2);
							continue;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneMemoryCardRenameResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dc;
						case 5:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								text = null;
								break;
							}
							IL_00dc:
							num2 = 3;
							continue;
							IL_0272:
							obj = obj2;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((string)(text));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestMemoryCardRepair>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(bool success, int durability)> <>t__builder;

			public int cardId;

			public int repairCount;

			public MemoryCardComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(bool, int) tuple;
				try
				{
					int num2 = ((num != 0) ? 8 : 0);
					NetworkResult<ZoneMemoryCardRepairResp> networkResult = default;
					ETTask<NetworkResult<ZoneMemoryCardRepairResp>> eTTask = default;
					int? num10 = default;
					ZoneMemoryCardRepairResp zoneMemoryCardRepairResp = default;
					int item2 = default;
					int item = default;
					RetInfo retInfo2 = default;
					int num3 = default;
					ZoneMemoryCardRepairResp zoneMemoryCardRepairResp3 = default;
					int num6 = default;
					while (true)
					{
						int num4;
						int? num8;
						int num5;
						int num7;
						switch (num2)
						{
						case 6:
							networkResult = ((ETTask<NetworkResult<ZoneMemoryCardRepairResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneMemoryCardRepairResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 11 : 9);
							continue;
						case 1:
							num4 = ((num10 == 0) ? 1 : 0);
							goto IL_0354;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMemoryCardRepairResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							ZoneMemoryCardRepairResp zoneMemoryCardRepairResp2 = ((NetworkResult<ZoneMemoryCardRepairResp>*)((nint)(&networkResult)))->Data;
							if (zoneMemoryCardRepairResp2 == null)
							{
								zoneMemoryCardRepairResp = zoneMemoryCardRepairResp2;
								num2 = 13;
							}
							else
							{
								zoneMemoryCardRepairResp = zoneMemoryCardRepairResp2;
								num2 = 14;
							}
							continue;
						}
						case 12:
							tuple = ((byte)item2 != 0, item);
							break;
						case 3:
							num8 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_0346;
						case 7:
						{
							int num9 = num3;
							ZoneMemoryCardRepairResp zoneMemoryCardRepairResp4 = ((NetworkResult<ZoneMemoryCardRepairResp>*)((nint)(&networkResult)))->Data;
							if (zoneMemoryCardRepairResp4 == null)
							{
								zoneMemoryCardRepairResp3 = zoneMemoryCardRepairResp4;
								num6 = num9;
								num2 = 5;
							}
							else
							{
								zoneMemoryCardRepairResp3 = zoneMemoryCardRepairResp4;
								num6 = num9;
								num2 = 2;
							}
							continue;
						}
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneMemoryCardRepairResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0302;
						case 2:
							num5 = num6;
							num7 = ((ZoneMemoryCardRepairResp)(zoneMemoryCardRepairResp3)).Durability;
							goto IL_0382;
						case 10:
							num8 = null;
							goto IL_0346;
						case 13:
							num4 = 0;
							goto IL_0354;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("MemoryCard"), (ZoneClientCmd)(51433475));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("CardId={0}, RepairCount={1}"), (cardId), (repairCount));
							ZoneMemoryCardRepairReq zoneMemoryCardRepairReq = new ZoneMemoryCardRepairReq();
							((ZoneMemoryCardRepairReq)(zoneMemoryCardRepairReq)).CardId = (cardId);
							((ZoneMemoryCardRepairReq)(zoneMemoryCardRepairReq)).RepairCount = (repairCount);
							ZoneMemoryCardRepairReq zoneMemoryCardRepairReq2 = zoneMemoryCardRepairReq;
							eTTask = ((ETTask<NetworkResult<ZoneMemoryCardRepairResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMemoryCardRepairResp>(((uint)(51433475)), (IMsg)(zoneMemoryCardRepairReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMemoryCardRepairResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0302;
						}
						case 5:
							num5 = num6;
							num7 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0382;
						case 14:
						{
							RetInfo retInfo = ((ZoneMemoryCardRepairResp)(zoneMemoryCardRepairResp)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 10;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 3;
							}
							continue;
						}
						case 11:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								tuple = ((byte)(0) != 0, ExprUtility.Multiply((-1691519837), (0)));
								break;
							}
							IL_0354:
							num3 = num4;
							num2 = 7;
							continue;
							IL_0382:
							item = num7;
							item2 = num5;
							num2 = 12;
							continue;
							IL_0302:
							num2 = 6;
							continue;
							IL_0346:
							num10 = num8;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SaveMemoryCard>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Texture2D texture;

			public MemoryCardComponent self;

			private string <fileName>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 5);
					ETTask<(string, long)> eTTask = default;
					string text = default;
					long num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<(string, long)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0123;
						case 8:
							(text, num3) = ((ETTask<(string, long)>)(eTTask)).GetResult();
							if (!string.IsNullOrEmpty(text))
							{
								num2 = 4;
								continue;
							}
							goto IL_005d;
						case 3:
							Log.LogError((string)("[MemoryCard] 无法写入回忆卡，图片为空"));
							break;
						default:
							num2 = ((!(UnityEngine.Object)(texture) == (UnityEngine.Object)(null)) ? 1 : 3);
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(string, long)>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							Log.LogError((string)("[MemoryCard] 保存本地失败，文件名：{0}"), (string)(<fileName>5__2));
							break;
						case 1:
						{
							CultivationComponent cultivationComponent = ((Entity)(self)).CultivationComp();
							int num4 = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0);
							int num5 = ((CultivationComponent)(cultivationComponent)).GetCultivationScriptCompleteCount((num4));
							string text2 = DateTime.Now.ToString("yyyyMMddHHmmssfff");
							<fileName>5__2 = ZString.Format((string)("MC_{0}_{1}_{2}_{3}_{4}.png"), (num4), (num5), (string)(text2), (((UnityEngine.Texture)(texture)).width), (((UnityEngine.Texture)(texture)).height));
							eTTask = ((ETTask<(string, long)>)(MemoryCardComponentSystem.SaveMemoryCardToLocal((MemoryCardComponent)(self), (string)(<fileName>5__2), (Texture2D)(texture)))).GetAwaiter();
							if (!((ETTask<(string, long)>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0123;
						}
						case 4:
							if (num3 <= 0)
							{
								goto IL_005d;
							}
							num2 = 6;
							continue;
						case 6:
							{
								((MemoryCardComponent)(self)).StagedMemoryCard = (StagedMemoryCardInfo)(new StagedMemoryCardInfo
								{
									FileName = <fileName>5__2,
									Md5 = text,
									FileSize = (int)num3
								});
								break;
							}
							IL_0123:
							num2 = 8;
							continue;
							IL_005d:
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
					<fileName>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<fileName>5__2 = null;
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
		private struct <SaveMemoryCardToLocal>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(string hash, long fileSize)> <>t__builder;

			public MemoryCardComponent self;

			public string fileName;

			public Texture2D texture;

			private string <filePath>5__2;

			private byte[] <bytes>5__3;

			private TaskAwaiter <>u__1;

			private object <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(string, long) tuple;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<filePath>5__2 = Path.Combine(MemoryCardComponentSystem.GetLocalMemoryCardFolder((MemoryCardComponent)(self)), fileName);
							break;
						default:
							if ((uint)num > (uint)(1))
							{
								goto IL_003c;
							}
							break;
						}
						break;
						IL_003c:
						num2 = 1;
					}
					try
					{
						num2 = ((num != 0) ? 2 : 1);
						TaskAwaiter taskAwaiter = default;
						ETTask<string> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 7:
								taskAwaiter.GetResult();
								eTTask = ((ETTask<string>)(MemoryCardComponentSystem.GenerateHashAsync((<bytes>5__3)))).GetAwaiter();
								if (!((ETTask<string>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0165;
							case 1:
								taskAwaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_01a0;
							case 6:
								<bytes>5__3 = ((Texture2D)(texture)).EncodeToPNG();
								taskAwaiter = File.WriteAllBytesAsync(<filePath>5__2, <bytes>5__3).GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_01a0;
							case 3:
								eTTask = (ETTask<string>)<>u__2;
								<>u__2 = null;
								num = (<>1__state = -1);
								goto IL_0165;
							case 0:
								num = (<>1__state = 1);
								<>u__2 = eTTask;
								((ETAsyncTaskMethodBuilder<(string, long)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<string>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								num2 = ((num == (1)) ? 3 : 6);
								continue;
							case 4:
								num = (<>1__state = 0);
								<>u__1 = taskAwaiter;
								((ETAsyncTaskMethodBuilder<(string, long)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
								return;
							case 5:
								{
									string item = ((ETTask<string>)(eTTask)).GetResult();
									Log.LogInfo((string)("[MemoryCard] 成功写入回忆卡，文件路径：{0}"), (string)(<filePath>5__2));
									tuple = (item, <bytes>5__3.LongLength);
									break;
								}
								IL_01a0:
								num2 = 7;
								continue;
								IL_0165:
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
						default:
							Log.LogError((ex));
							Log.LogError((string)("[MemoryCard] 无法写入回忆卡，文件路径：{0}"), (string)(<filePath>5__2));
							tuple = (string.Empty, 0);
							break;
						}
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					<filePath>5__2 = null;
					((ETAsyncTaskMethodBuilder<(string, long)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<filePath>5__2 = null;
				((ETAsyncTaskMethodBuilder<(string, long)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(string, long)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetMemoryCardEmptyImage>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RawImage image;

			public RectTransform parentRect;

			public Func<bool> isValid;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 7);
					ETTask<Texture2D> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask2 = ((ETTask<Texture2D>)(MemoryCardComponentSystem.LoadBuiltInMemoryCard((string)("Textures/CommonBigBg/commonEmpty.png")))).GetAwaiter();
							if (!((ETTask<Texture2D>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0240;
						case 7:
							eTTask2 = (ETTask<Texture2D>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0240;
						case 3:
							if ((UnityEngine.Object)(image) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 8;
							continue;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						case 4:
						{
							Texture2D texture2D = ((ETTask<Texture2D>)(eTTask2)).GetResult();
							float num3 = MemoryCardComponentSystem.GetMemoryCardDefaultRatio((RectTransform)(parentRect));
							eTTask = ((ETTask)(MemoryCardComponentSystem.SetMemoryCardImage((RawImage)(image), (Texture2D)(texture2D), (num3), (Func<bool>)(isValid), (((byte)(1))) != 0, (string)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_008f;
						}
						default:
							num2 = ((num != (1)) ? 3 : 0);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Texture2D>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0240:
							num2 = 4;
							continue;
							IL_008f:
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
		private struct <SetMemoryCardImage>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool forceDefaultRatio;

			public Texture2D texture;

			public RawImage image;

			public Func<bool> isValid;

			public string ownedFileName;

			public float defaultRatio;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					AspectRatioFitter aspectRatioFitter4 = default;
					AspectRatioFitter aspectRatioFitter3 = default;
					MemoryCardTextureHolder memoryCardTextureHolder = default;
					ETTask<Texture2D> eTTask = default;
					bool flag = default;
					AspectRatioFitter aspectRatioFitter = default;
					float num3 = default;
					while (true)
					{
						AspectRatioFitter aspectRatioFitter2;
						float num4;
						switch (num2)
						{
						case 16:
							if (isValid != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_0219;
						case 10:
							aspectRatioFitter4 = ((GameObject)(((UnityEngine.Component)(image)).gameObject)).AddComponent<AspectRatioFitter>();
							goto IL_02fb;
						case 0:
							if (!(UnityEngine.Object)(image) == (UnityEngine.Object)(null))
							{
								num2 = 16;
								continue;
							}
							goto IL_00e5;
						case 11:
							aspectRatioFitter2 = aspectRatioFitter3;
							num4 = defaultRatio;
							goto IL_0411;
						case 12:
							((RawImage)(image)).texture = (UnityEngine.Texture)(texture);
							memoryCardTextureHolder = ((UnityEngine.Component)(image)).GetComponent<MemoryCardTextureHolder>();
							if ((UnityEngine.Object)(memoryCardTextureHolder) == (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							goto IL_0381;
						case 14:
							aspectRatioFitter4 = ((UnityEngine.Component)(image)).GetComponent<AspectRatioFitter>();
							if ((UnityEngine.Object)(aspectRatioFitter4) == (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							goto IL_02fb;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Texture2D>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							flag = (byte)(1) != 0;
							goto IL_0356;
						case 8:
							memoryCardTextureHolder = ((GameObject)(((UnityEngine.Component)(image)).gameObject)).AddComponent<MemoryCardTextureHolder>();
							goto IL_0381;
						case 3:
							eTTask = (ETTask<Texture2D>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020d;
						case 13:
							eTTask = ((ETTask<Texture2D>)(MemoryCardComponentSystem.LoadBuiltInMemoryCard((string)("Textures/MemoryCard/DefaultMemoryCard.jpg")))).GetAwaiter();
							if (!((ETTask<Texture2D>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_020d;
						case 20:
							aspectRatioFitter2 = aspectRatioFitter3;
							num4 = (float)((UnityEngine.Texture)(texture)).width / (float)((UnityEngine.Texture)(texture)).height;
							goto IL_0411;
						case 21:
						{
							((AspectRatioFitter)(aspectRatioFitter4)).aspectMode = (AspectRatioFitter.AspectMode)(4);
							AspectRatioFitter aspectRatioFitter5 = aspectRatioFitter4;
							if (!flag)
							{
								aspectRatioFitter3 = aspectRatioFitter5;
								num2 = 20;
							}
							else
							{
								aspectRatioFitter3 = aspectRatioFitter5;
								num2 = 11;
							}
							continue;
						}
						case 1:
							((MemoryCardTextureHolder)(memoryCardTextureHolder)).Hold((string)(ownedFileName));
							goto IL_01be;
						default:
							flag = forceDefaultRatio;
							if ((UnityEngine.Object)(texture) == (UnityEngine.Object)(null))
							{
								num2 = 13;
								continue;
							}
							goto IL_03e9;
						case 6:
							MemoryCardTextureCache.Release((string)(ownedFileName));
							break;
						case 5:
							if (ownedFileName != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0381;
						case 18:
							if ((UnityEngine.Object)(texture) == (UnityEngine.Object)(null))
							{
								num2 = 9;
								continue;
							}
							goto IL_0356;
						case 7:
							if ((UnityEngine.Object)(memoryCardTextureHolder) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto IL_01be;
						case 17:
							if (!isValid())
							{
								goto IL_00e5;
							}
							goto IL_0219;
						case 15:
						{
							Texture2D texture2D = ((ETTask<Texture2D>)(eTTask)).GetResult();
							texture = texture2D;
							flag = (byte)(1) != 0;
							goto IL_03e9;
						}
						case 19:
							{
								((AspectRatioFitter)(aspectRatioFitter)).aspectRatio = (num3);
								break;
							}
							IL_0381:
							num2 = 7;
							continue;
							IL_0411:
							num3 = num4;
							aspectRatioFitter = aspectRatioFitter2;
							num2 = 19;
							continue;
							IL_03e9:
							num2 = 0;
							continue;
							IL_01be:
							num2 = 18;
							continue;
							IL_0219:
							num2 = 12;
							continue;
							IL_00e5:
							num2 = 6;
							continue;
							IL_020d:
							num2 = 15;
							continue;
							IL_0356:
							num2 = 14;
							continue;
							IL_02fb:
							num2 = 21;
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
		private struct <SetMemoryCardImageForCycleScript>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RawImage image;

			public MemoryCardBriefData briefData;

			public MemoryCardComponent self;

			public RectTransform parentRect;

			public Func<bool> isValid;

			private string <fileName>5__2;

			private string <ownedFileName>5__3;

			private string <>7__wrap3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						2 => 0, 
						0 => 9, 
						1 => 15, 
						_ => 14, 
					};
					Texture2D texture2D = default;
					ETTask<Texture2D> eTTask2 = default;
					ETTask eTTask = default;
					ref <SetMemoryCardImageForCycleScript>d__7 reference2 = default;
					ref <SetMemoryCardImageForCycleScript>d__7 reference = default;
					object obj = default;
					while (true)
					{
						ref <SetMemoryCardImageForCycleScript>d__7 reference3;
						object obj2;
						switch (num2)
						{
						case 16:
							texture2D = ((ETTask<Texture2D>)(eTTask2)).GetResult();
							goto IL_0096;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Texture2D>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008d;
						case 7:
							eTTask2 = ((ETTask<Texture2D>)(MemoryCardComponentSystem.LoadScriptIllustration((((MemoryCardBriefData)(briefData)).ScriptID)))).GetAwaiter();
							if (!((ETTask<Texture2D>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0084;
						case 17:
							<>7__wrap3 = <fileName>5__2;
							eTTask2 = ((ETTask<Texture2D>)(((MemoryCardComponent)(self)).LoadMemoryCard((MemoryCardBriefData)(briefData)))).GetAwaiter();
							if (!((ETTask<Texture2D>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0158;
						case 9:
							eTTask2 = (ETTask<Texture2D>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0158;
						case 2:
						{
							float num3 = MemoryCardComponentSystem.GetMemoryCardDefaultRatio((RectTransform)(parentRect));
							eTTask = ((ETTask)(MemoryCardComponentSystem.SetMemoryCardImage((RawImage)(image), (Texture2D)(texture2D), (num3), (Func<bool>)(isValid), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (string)(<ownedFileName>5__3)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008d;
						}
						case 11:
							MemoryCardTextureHolder.ReleaseDestroyed();
							<fileName>5__2 = ((MemoryCardBriefData)(briefData)).PictureUrl;
							texture2D = MemoryCardTextureCache.Acquire((string)(<fileName>5__2));
							if ((UnityEngine.Object)(texture2D) == (UnityEngine.Object)(null))
							{
								num2 = 17;
								continue;
							}
							goto IL_01c8;
						case 1:
						{
							Texture2D texture2D2 = ((ETTask<Texture2D>)(eTTask2)).GetResult();
							texture2D = MemoryCardTextureCache.Add((string)(<>7__wrap3), (Texture2D)(texture2D2));
							<>7__wrap3 = null;
							goto IL_01c8;
						}
						case 12:
							reference3 = ref reference2;
							obj2 = null;
							goto IL_0429;
						case 15:
							eTTask2 = (ETTask<Texture2D>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0084;
						case 3:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							reference3 = ref reference2;
							obj2 = <fileName>5__2;
							goto IL_0429;
						case 4:
							if (!(UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null))
							{
								reference2 = ref this;
								num2 = 12;
							}
							else
							{
								reference2 = ref this;
								num2 = 5;
							}
							continue;
						default:
							if (!(UnityEngine.Object)(image) == (UnityEngine.Object)(null))
							{
								num2 = 11;
								continue;
							}
							break;
						case 13:
							reference.<ownedFileName>5__3 = (string)obj;
							if ((UnityEngine.Object)(texture2D) == (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto IL_0096;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Texture2D>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 10:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0096:
							num2 = 2;
							continue;
							IL_0084:
							num2 = 16;
							continue;
							IL_0429:
							obj = obj2;
							reference = ref reference3;
							num2 = 13;
							continue;
							IL_008d:
							num2 = 10;
							continue;
							IL_01c8:
							num2 = 4;
							continue;
							IL_0158:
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
					<fileName>5__2 = null;
					<ownedFileName>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<fileName>5__2 = null;
				<ownedFileName>5__3 = null;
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
		private struct <SetMemoryCardImageForStoryScript>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public RawImage image;

			public string assetPath;

			public RectTransform parentRect;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					ETTask eTTask = default;
					ETTask<Texture2D> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask2 = (ETTask<Texture2D>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0236;
						case 4:
							if ((UnityEngine.Object)(image) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 8;
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Texture2D>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						default:
							num2 = ((num == (1)) ? 2 : 4);
							continue;
						case 5:
						{
							Texture2D texture2D = ((ETTask<Texture2D>)(eTTask2)).GetResult();
							float num3 = MemoryCardComponentSystem.GetMemoryCardDefaultRatio((RectTransform)(parentRect));
							eTTask = ((ETTask)(MemoryCardComponentSystem.SetMemoryCardImage((RawImage)(image), (Texture2D)(texture2D), (num3), (Func<bool>)(null), (((byte)(0))) != 0, (string)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0236;
						}
						case 8:
							eTTask2 = ((ETTask<Texture2D>)(MemoryCardComponentSystem.LoadBuiltInMemoryCard((string)(assetPath)))).GetAwaiter();
							if (!((ETTask<Texture2D>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_009c;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0236:
							num2 = 3;
							continue;
							IL_009c:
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

		private const string MemoryCardFolder = "MemoryCard";

		private const string MemoryCardNameFormat = "MC_{0}_{1}_{2}_{3}_{4}.png";

		private const string MemoryCardDefaultPath = "Textures/MemoryCard/DefaultMemoryCard.jpg";

		private const string MemoryCardEmptyPath = "Textures/CommonBigBg/commonEmpty.png";

		[EntitySystem]
		private static void Reset(this MemoryCardComponent self)
		{
		}

		public static void ClearTempMemoryCard(this MemoryCardComponent self)
		{
			((MemoryCardComponent)(self)).StagedMemoryCard = (StagedMemoryCardInfo)(null);
		}

		public static StagedMemoryCardInfo GetStagedMemoryCard(this MemoryCardComponent self)
		{
			return ((MemoryCardComponent)(self)).StagedMemoryCard;
		}

		[AsyncStateMachine(typeof(<SetMemoryCardImageForCycleScript>d__7))]
		public unsafe static ETTask SetMemoryCardImageForCycleScript(this MemoryCardComponent self, RawImage image, MemoryCardBriefData briefData, RectTransform parentRect = null, Func<bool> isValid = null)
		{
			<SetMemoryCardImageForCycleScript>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.image = image;
			obj.briefData = briefData;
			obj.parentRect = parentRect;
			obj.isValid = isValid;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<SetMemoryCardImageForCycleScript>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetMemoryCardEmptyImage>d__8))]
		public unsafe static ETTask SetMemoryCardEmptyImage(this MemoryCardComponent self, RawImage image, RectTransform parentRect = null, Func<bool> isValid = null)
		{
			<SetMemoryCardEmptyImage>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.image = image;
			obj.parentRect = parentRect;
			obj.isValid = isValid;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<SetMemoryCardEmptyImage>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadScriptIllustration>d__9))]
		private unsafe static ETTask<Texture2D> LoadScriptIllustration(int scriptID)
		{
			<LoadScriptIllustration>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Texture2D>.Create();
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<LoadScriptIllustration>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetMemoryCardImageForStoryScript>d__10))]
		public unsafe static ETTask SetMemoryCardImageForStoryScript(this MemoryCardComponent self, RawImage image, string assetPath, RectTransform parentRect = null)
		{
			<SetMemoryCardImageForStoryScript>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.image = image;
			obj.assetPath = assetPath;
			obj.parentRect = parentRect;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<SetMemoryCardImageForStoryScript>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static float GetMemoryCardDefaultRatio(RectTransform parentRect)
		{
			int num = 0;
			float result = default;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = -1466732512;
					if ((UnityEngine.Object)(parentRect) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					result = vector.x / vector.y;
					break;
				case 2:
					vector = ((RectTransform)(parentRect)).sizeDelta;
					if (vector.y != 1913848805)
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return result;
		}

		[AsyncStateMachine(typeof(<SetMemoryCardImage>d__12))]
		private unsafe static ETTask SetMemoryCardImage(RawImage image, Texture2D texture, float defaultRatio, Func<bool> isValid = null, bool forceDefaultRatio = false, string ownedFileName = null)
		{
			<SetMemoryCardImage>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.image = image;
			obj.texture = texture;
			obj.defaultRatio = defaultRatio;
			obj.isValid = isValid;
			obj.forceDefaultRatio = forceDefaultRatio;
			obj.ownedFileName = ownedFileName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<SetMemoryCardImage>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadBuiltInMemoryCard>d__13))]
		private unsafe static ETTask<Texture2D> LoadBuiltInMemoryCard(string path)
		{
			<LoadBuiltInMemoryCard>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Texture2D>.Create();
			obj.path = path;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<LoadBuiltInMemoryCard>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SaveMemoryCard>d__14))]
		public unsafe static ETTask SaveMemoryCard(this MemoryCardComponent self, Texture2D texture)
		{
			<SaveMemoryCard>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.texture = texture;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<SaveMemoryCard>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static string GetLocalMemoryCardFolder(this MemoryCardComponent self)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = ((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).FormatAccountStorageFolder((string)("MemoryCard"));
					if (!Directory.Exists(text))
					{
						goto IL_0043;
					}
					break;
				case 1:
					Directory.CreateDirectory(text);
					break;
				}
				break;
				IL_0043:
				num = 1;
			}
			return text;
		}

		[AsyncStateMachine(typeof(<SaveMemoryCardToLocal>d__16))]
		private unsafe static ETTask<(string hash, long fileSize)> SaveMemoryCardToLocal(this MemoryCardComponent self, string fileName, Texture2D texture)
		{
			<SaveMemoryCardToLocal>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(string, long)>.Create();
			obj.self = self;
			obj.fileName = fileName;
			obj.texture = texture;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(string, long)>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<SaveMemoryCardToLocal>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<(string, long)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GenerateHashAsync>d__17))]
		private unsafe static ETTask<string> GenerateHashAsync(byte[] bytes)
		{
			<GenerateHashAsync>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<string>.Create();
			obj.bytes = bytes;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<GenerateHashAsync>d__17*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadMemoryCard>d__18))]
		public unsafe static ETTask<Texture2D> LoadMemoryCard(this MemoryCardComponent self, MemoryCardBriefData briefData)
		{
			<LoadMemoryCard>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Texture2D>.Create();
			obj.self = self;
			obj.briefData = briefData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<LoadMemoryCard>d__18*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Texture2D>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadMemoryCardFromLocal>d__19))]
		private unsafe static ETTask<byte[]> LoadMemoryCardFromLocal(this MemoryCardComponent self, string fileName)
		{
			<LoadMemoryCardFromLocal>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<byte[]>.Create();
			obj.self = self;
			obj.fileName = fileName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<byte[]>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<LoadMemoryCardFromLocal>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<byte[]>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static Texture2D GenerateTexture(byte[] bytes, int width, int height)
		{
			try
			{
				switch (0)
				{
				default:
				{
					Texture2D texture2D = new Texture2D(width, height, (TextureFormat)ExprUtility.Add((2018297415), (-2018297411)), (byte)(0) != 0);
					((Texture2D)(texture2D)).LoadImage((bytes));
					return texture2D;
				}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					Log.LogError((ex));
					Log.LogError((string)("[MemoryCard] 无法生成贴图"));
					return null;
				}
			}
		}

		public static ETTask DeleteMemoryCardStorage(this MemoryCardComponent self, string fileName)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!string.IsNullOrEmpty(fileName)) ? 0 : 2);
					break;
				case 2:
					return ETTask.CompletedTask;
				case 0:
				{
					string path = Path.Combine(MemoryCardComponentSystem.GetLocalMemoryCardFolder((MemoryCardComponent)(self)), fileName);
					if (File.Exists(path))
					{
						try
						{
							switch (0)
							{
							default:
								File.Delete(path);
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
								Log.LogError((ex));
								break;
							}
						}
					}
					return 0 switch
					{
						_ => ETTask.CompletedTask, 
					};
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestMemoryCardList>d__22))]
		public unsafe static ETTask<MemoryCardBriefInfoResult> RequestMemoryCardList(this MemoryCardComponent self, int scriptId = 0, ZoneMemoryCardSortType sortType = ZoneMemoryCardSortType.Rating, int page = -1)
		{
			<RequestMemoryCardList>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<MemoryCardBriefInfoResult>.Create();
			obj.self = self;
			obj.scriptId = scriptId;
			obj.sortType = sortType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<MemoryCardBriefInfoResult>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<RequestMemoryCardList>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<MemoryCardBriefInfoResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMemoryCardDetail>d__23))]
		public unsafe static ETTask<MemoryCardDetailData> RequestMemoryCardDetail(this MemoryCardComponent self, int scriptID, int cardID)
		{
			<RequestMemoryCardDetail>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<MemoryCardDetailData>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.cardID = cardID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<MemoryCardDetailData>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<RequestMemoryCardDetail>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<MemoryCardDetailData>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMemoryCardDetails>d__24))]
		public unsafe static ETTask<List<MemoryCardBriefData>> RequestMemoryCardDetails(this MemoryCardComponent self, int scriptID, IEnumerable<int> cardIDs)
		{
			<RequestMemoryCardDetails>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<List<MemoryCardBriefData>>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.cardIDs = cardIDs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<List<MemoryCardBriefData>>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<RequestMemoryCardDetails>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<List<MemoryCardBriefData>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMemoryCardRepair>d__25))]
		public unsafe static ETTask<(bool success, int durability)> RequestMemoryCardRepair(this MemoryCardComponent self, int cardId, int repairCount)
		{
			<RequestMemoryCardRepair>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(bool, int)>.Create();
			obj.self = self;
			obj.cardId = cardId;
			obj.repairCount = repairCount;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<RequestMemoryCardRepair>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<(bool, int)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMemoryCardRecycle>d__26))]
		public unsafe static ETTask<AwardNotify> RequestMemoryCardRecycle(this MemoryCardComponent self, int cardId)
		{
			<RequestMemoryCardRecycle>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<AwardNotify>.Create();
			obj.self = self;
			obj.cardId = cardId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<AwardNotify>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<RequestMemoryCardRecycle>d__26*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<AwardNotify>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMemoryCardCollect>d__27))]
		public unsafe static ETTask<bool> RequestMemoryCardCollect(this MemoryCardComponent self, int cardId, bool isFavorited)
		{
			<RequestMemoryCardCollect>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.cardId = cardId;
			obj.isFavorited = isFavorited;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<RequestMemoryCardCollect>d__27*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestMemoryCardRename>d__28))]
		public unsafe static ETTask<string> RequestMemoryCardRename(this MemoryCardComponent self, int cardId, string name)
		{
			<RequestMemoryCardRename>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<string>.Create();
			obj.self = self;
			obj.cardId = cardId;
			obj.name = name;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Start(ref *(MemoryCardComponentSystem.<RequestMemoryCardRename>d__28*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static MemoryCardComponent MemoryCardComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<MemoryCardComponent>();
		}

		public static void AssembleDomainComponents(this MemoryCardComponent self)
		{
		}

		public static void DisassembleDomainComponents(this MemoryCardComponent self)
		{
		}
	}
}
