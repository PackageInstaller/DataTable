namespace VGame.Mono
{
	public static class StorageSpaceManager
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<MetadataItem, StoragePriority> <>9__8_1;

			public static Func<MetadataItem, DateTime> <>9__8_2;

			public static Func<MetadataItem, StoragePriority> <>9__9_1;

			public static Func<MetadataItem, DateTime> <>9__9_2;

			public static Func<MetadataItem, int> <>9__10_0;

			public static Func<MetadataItem, int> <>9__11_0;

			internal StoragePriority <CleanupLowerPriorityData>b__8_1(MetadataItem item)
			{
				return ((MetadataItem)(item)).Priority;
			}

			internal DateTime <CleanupLowerPriorityData>b__8_2(MetadataItem item)
			{
				return ((MetadataItem)(item)).LastAccessTime;
			}

			internal StoragePriority <CleanupLowerPriorityDataAsync>b__9_1(MetadataItem item)
			{
				return ((MetadataItem)(item)).Priority;
			}

			internal DateTime <CleanupLowerPriorityDataAsync>b__9_2(MetadataItem item)
			{
				return ((MetadataItem)(item)).LastAccessTime;
			}

			internal int <GetCurrentStorageUsage>b__10_0(MetadataItem item)
			{
				return ((MetadataItem)(item)).Size;
			}

			internal int <GetCurrentStorageUsageAsync>b__11_0(MetadataItem item)
			{
				return ((MetadataItem)(item)).Size;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CheckAndCleanupSpaceAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public long requiredSpace;

			public StoragePriority currentPriority;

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
					int num2 = ((num == 0) ? 4 : 6);
					ETTask eTTask = default;
					long num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_018b;
						case 1:
							eTTask = ((ETTask)(StorageSpaceManager.CleanupLowerPriorityDataAsync((ExprUtility.Subtract((num3 + requiredSpace), (capacityThreshold))), (StoragePriority)((int)currentPriority)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00dd;
						case 7:
							UnityEngine.Debug.LogError(($"需要的空间 {requiredSpace} 超过总容量 {capacityThreshold}"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dd;
						case 2:
							if (ExprUtility.Add((num3), (requiredSpace)) > capacityThreshold)
							{
								num2 = 1;
								continue;
							}
							goto IL_018b;
						default:
							num3 = StorageSpaceManager.GetCurrentStorageUsageAsync();
							num2 = ((requiredSpace > capacityThreshold) ? 7 : 2);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								flag = ((ExprUtility.Add((StorageSpaceManager.GetCurrentStorageUsageAsync()), (requiredSpace)) > capacityThreshold) ? 1 : 0) == 0;
								break;
							}
							IL_018b:
							num2 = 3;
							continue;
							IL_00dd:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CleanupLowerPriorityDataAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoragePriority minPriority;

			public long bytesToFree;

			private long <freedBytes>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2;
					if (num != 0)
					{
						num2 = 1;
						IEnumerable<MetadataItem> enumerable2 = default;
						Func<MetadataItem, StoragePriority> func2 = default;
						Func<MetadataItem, DateTime> func4 = default;
						IOrderedEnumerable<MetadataItem> orderedEnumerable2 = default;
						while (true)
						{
							IEnumerable<MetadataItem> enumerable;
							Func<MetadataItem, StoragePriority> func;
							IOrderedEnumerable<MetadataItem> orderedEnumerable;
							Func<MetadataItem, DateTime> func3;
							switch (num2)
							{
							case 2:
								enumerable = enumerable2;
								func = (<>c.<>9__9_1 = (MetadataItem item) => ((MetadataItem)(item)).Priority);
								goto IL_0137;
							case 4:
								orderedEnumerable = ((IEnumerable<MetadataItem>)(enumerable2)).OrderBy((Func<MetadataItem, StoragePriority>)(func2));
								func3 = <>c.<>9__9_2;
								if (func3 == null)
								{
									func4 = func3;
									orderedEnumerable2 = orderedEnumerable;
									num2 = 3;
									continue;
								}
								goto IL_0157;
							case 3:
								orderedEnumerable = orderedEnumerable2;
								func3 = (<>c.<>9__9_2 = (MetadataItem item) => ((MetadataItem)(item)).LastAccessTime);
								goto IL_0157;
							default:
							{
								StoragePriority minPriority = this.minPriority;
								UnityEngine.Debug.Log(($"需要释放 {bytesToFree} 字节空间，只清理优先级≤{minPriority}的数据"));
								enumerable = ((IEnumerable<MetadataItem>)(((GlobalMetadata)(globalMetadata)).Items)).Where((Func<MetadataItem, bool>)((Func<MetadataItem, bool>)((MetadataItem item) => ((((MetadataItem)(item)).Priority > minPriority) ? 1 : 0) == 0)));
								func = <>c.<>9__9_1;
								if (func == null)
								{
									func2 = func;
									enumerable2 = enumerable;
									num2 = 2;
									continue;
								}
								goto IL_0137;
							}
							case 0:
								break;
								IL_0137:
								func2 = func;
								enumerable2 = enumerable;
								num2 = 4;
								continue;
								IL_0157:
								func4 = func3;
								orderedEnumerable2 = orderedEnumerable;
								num2 = 0;
								continue;
							}
							break;
						}
						List<MetadataItem> list = ((IEnumerable<MetadataItem>)(((IOrderedEnumerable<MetadataItem>)(orderedEnumerable2)).ThenBy((Func<MetadataItem, DateTime>)(func4)))).ToList();
						<freedBytes>5__2 = 0;
						List<MetadataItem>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							MetadataItem current = default;
							string path = default;
							while (true)
							{
								IL_0215:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 2:
										if (<freedBytes>5__2 < bytesToFree)
										{
											break;
										}
										goto end_IL_01a0;
									default:
										current = enumerator.Current;
										path = StorageSpaceManager.GetFilePath((string)(((MetadataItem)(current)).TypeName), (string)(((MetadataItem)(current)).Key));
										if (File.Exists(path))
										{
											num2 = 1;
											continue;
										}
										goto IL_01bb;
									case 1:
										File.Delete(path);
										<freedBytes>5__2 = ExprUtility.Add((<freedBytes>5__2), (((MetadataItem)(current)).Size));
										((GlobalMetadata)(globalMetadata)).Items.Remove(current);
										goto IL_01bb;
									case 0:
										{
											if (enumerator.MoveNext())
											{
												num2 = 3;
												continue;
											}
											goto end_IL_01a0;
										}
										IL_01bb:
										num2 = 2;
										continue;
									}
									goto IL_0215;
									continue;
									end_IL_01a0:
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
										goto IL_0296;
									}
									break;
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0296:
								num2 = 0;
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
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0394;
						default:
							eTTask = ((ETTask)(StorageSpaceManager.SaveGlobalMetadataAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0394;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								UnityEngine.Debug.Log(($"已释放 {<freedBytes>5__2} 字节空间"));
								break;
							}
							IL_0394:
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
		private struct <RemoveMetadataAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string typeName;

			public string key;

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
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							string typeName = this.typeName;
							string key = this.key;
							((GlobalMetadata)(globalMetadata)).Items.RemoveAll((MetadataItem item) =>
							{
								int num3 = 1;
								while (true)
								{
									switch (num3)
									{
									default:
										num3 = ((!(((MetadataItem)(item)).TypeName == typeName)) ? 2 : 0);
										break;
									case 0:
										return ((MetadataItem)(item)).Key == key;
									case 2:
										return (byte)(0) != 0;
									}
								}
							});
							eTTask = ((ETTask)(StorageSpaceManager.SaveGlobalMetadataAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0049;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0049:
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
		private struct <SaveGlobalMetadataAsync>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 0 : 2);
							TaskAwaiter taskAwaiter = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = taskAwaiter;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
									return;
								case 2:
									taskAwaiter = <>u__1;
									<>u__1 = default;
									num = (<>1__state = -1);
									goto IL_007e;
								default:
								{
									byte[] bytes = MemoryPackSerializer.Serialize(in *(GlobalMetadata?*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref globalMetadata)), (MemoryPackSerializerOptions?)(null));
									taskAwaiter = File.WriteAllBytesAsync(GlobalMetadataPath, bytes).GetAwaiter();
									if (!taskAwaiter.IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_007e;
								}
								case 3:
									{
										taskAwaiter.GetResult();
										break;
									}
									IL_007e:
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
							{
								Exception ex2 = ex;
								UnityEngine.Debug.LogError(("保存全局元数据失败: " + ex2.Message));
								break;
							}
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <UpdateMetadataAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string typeName;

			public string key;

			public int size;

			public StoragePriority priority;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c4;
						default:
						{
							string typeName = this.typeName;
							string key = this.key;
							((GlobalMetadata)(globalMetadata)).Items.RemoveAll((MetadataItem item) =>
							{
								int num3 = 0;
								while (true)
								{
									switch (num3)
									{
									default:
										num3 = ((((MetadataItem)(item)).TypeName == typeName) ? 1 : 2);
										break;
									case 1:
										return ((MetadataItem)(item)).Key == key;
									case 2:
										return (byte)(0) != 0;
									}
								}
							});
							List<MetadataItem> list = ((GlobalMetadata)(globalMetadata)).Items;
							MetadataItem metadataItem = new MetadataItem();
							((MetadataItem)(metadataItem)).TypeName = (string)(typeName);
							((MetadataItem)(metadataItem)).Key = (string)(key);
							((MetadataItem)(metadataItem)).Size = (size);
							((MetadataItem)(metadataItem)).Priority = (StoragePriority)((int)priority);
							((MetadataItem)(metadataItem)).LastAccessTime = (DateTime.Now);
							list.Add(metadataItem);
							eTTask = ((ETTask)(StorageSpaceManager.SaveGlobalMetadataAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c4;
						}
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c4:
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

		private static readonly string StorageDirectory = Path.Combine(Application.persistentDataPath, "Storage");

		private static readonly string GlobalMetadataPath = Path.Combine(StorageDirectory, "global_metadata.memorypack");

		private static long capacityThreshold = ExprUtility.Multiply((-1142066013), (79691776));

		private static GlobalMetadata globalMetadata = new GlobalMetadata();

		[RuntimeInitializeOnLoadMethod]
		private static void Initialize()
		{
						goto __obf_state_96_default;
			__obf_state_96_default:
				if (!Directory.Exists(StorageDirectory))
				{
					goto __obf_state_96_0;
				}
				goto IL_0045;
			__obf_state_96_0:
				Directory.CreateDirectory(StorageDirectory);
				goto IL_0045;
			__obf_state_96_1:
				{
					StorageSpaceManager.LoadGlobalMetadata();
					return;
				}
			IL_0045:
				goto __obf_state_96_1;


		}

		public static void SetCapacityThreshold(long bytes)
		{
			capacityThreshold = bytes;
		}

		public static bool CheckAndCleanupSpace(StoragePriority currentPriority, long requiredSpace)
		{
			int num = 1;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 + requiredSpace > capacityThreshold)
					{
						num = 2;
						break;
					}
					goto IL_00c1;
				case 2:
					StorageSpaceManager.CleanupLowerPriorityData((num2 + requiredSpace - capacityThreshold), (StoragePriority)((int)currentPriority));
					goto IL_00c1;
				case 4:
					UnityEngine.Debug.LogError(($"需要的空间 {requiredSpace} 超过总容量 {capacityThreshold}"));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num2 = StorageSpaceManager.GetCurrentStorageUsage();
					num = ((requiredSpace > capacityThreshold) ? 4 : 0);
					break;
				case 3:
					{
						return ((StorageSpaceManager.GetCurrentStorageUsage() + requiredSpace > capacityThreshold) ? 1 : 0) == 0;
					}
					IL_00c1:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<CheckAndCleanupSpaceAsync>d__7))]
		public unsafe static ETTask<bool> CheckAndCleanupSpaceAsync(StoragePriority currentPriority, long requiredSpace)
		{
			<CheckAndCleanupSpaceAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.currentPriority = currentPriority;
			obj.requiredSpace = requiredSpace;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(StorageSpaceManager.<CheckAndCleanupSpaceAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void CleanupLowerPriorityData(long bytesToFree, StoragePriority minPriority)
		{
			int num = 1;
			IOrderedEnumerable<MetadataItem> orderedEnumerable = default;
			IEnumerable<MetadataItem> enumerable = default;
			Func<MetadataItem, StoragePriority> func2 = default;
			Func<MetadataItem, DateTime> func = default;
			MetadataItem current = default;
			string path = default;
			while (true)
			{
				IOrderedEnumerable<MetadataItem> orderedEnumerable2;
				Func<MetadataItem, DateTime> func4;
				IEnumerable<MetadataItem> enumerable2;
				Func<MetadataItem, StoragePriority> func3;
				switch (num)
				{
				case 2:
					orderedEnumerable2 = orderedEnumerable;
					func4 = (<>c.<>9__8_2 = (MetadataItem item) => ((MetadataItem)(item)).LastAccessTime);
					goto IL_011c;
				case 0:
					enumerable2 = enumerable;
					func3 = (<>c.<>9__8_1 = (MetadataItem item) => ((MetadataItem)(item)).Priority);
					goto IL_00fc;
				case 4:
					orderedEnumerable2 = ((IEnumerable<MetadataItem>)(enumerable)).OrderBy((Func<MetadataItem, StoragePriority>)(func2));
					func4 = <>c.<>9__8_2;
					if (func4 == null)
					{
						func = func4;
						orderedEnumerable = orderedEnumerable2;
						num = 2;
						break;
					}
					goto IL_011c;
				default:
					UnityEngine.Debug.Log(($"需要释放 {bytesToFree} 字节空间，只清理优先级≤{minPriority}的数据"));
					enumerable2 = ((IEnumerable<MetadataItem>)(((GlobalMetadata)(globalMetadata)).Items)).Where((Func<MetadataItem, bool>)((Func<MetadataItem, bool>)((MetadataItem item) => ((((MetadataItem)(item)).Priority > minPriority) ? 1 : 0) == 0)));
					func3 = <>c.<>9__8_1;
					if (func3 == null)
					{
						func2 = func3;
						enumerable = enumerable2;
						num = 0;
						break;
					}
					goto IL_00fc;
				case 3:
					{
						List<MetadataItem> list = ((IEnumerable<MetadataItem>)(((IOrderedEnumerable<MetadataItem>)(orderedEnumerable)).ThenBy((Func<MetadataItem, DateTime>)(func)))).ToList();
						long num2 = 0;
						List<MetadataItem>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01a0:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (num2 < bytesToFree)
										{
											break;
										}
										goto end_IL_0163;
									default:
										current = enumerator.Current;
										path = StorageSpaceManager.GetFilePath((string)(((MetadataItem)(current)).TypeName), (string)(((MetadataItem)(current)).Key));
										if (File.Exists(path))
										{
											num = 3;
											continue;
										}
										goto IL_0197;
									case 3:
										File.Delete(path);
										num2 += ((MetadataItem)(current)).Size;
										((GlobalMetadata)(globalMetadata)).Items.Remove(current);
										goto IL_0197;
									case 0:
										{
											if (enumerator.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_0163;
										}
										IL_0197:
										num = 1;
										continue;
									}
									goto IL_01a0;
									continue;
									end_IL_0163:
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
						StorageSpaceManager.SaveGlobalMetadata();
						UnityEngine.Debug.Log(($"已释放 {num2} 字节空间"));
						return;
					}
					IL_00fc:
					func2 = func3;
					enumerable = enumerable2;
					num = 4;
					break;
					IL_011c:
					func = func4;
					orderedEnumerable = orderedEnumerable2;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<CleanupLowerPriorityDataAsync>d__9))]
		private unsafe static ETTask CleanupLowerPriorityDataAsync(long bytesToFree, StoragePriority minPriority)
		{
			<CleanupLowerPriorityDataAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.bytesToFree = bytesToFree;
			obj.minPriority = minPriority;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StorageSpaceManager.<CleanupLowerPriorityDataAsync>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static long GetCurrentStorageUsage()
		{
			try
			{
				int num = 2;
				List<MetadataItem> list = default;
				Func<MetadataItem, int> func = default;
				while (true)
				{
					List<MetadataItem> list2;
					Func<MetadataItem, int> func2;
					switch (num)
					{
					case 1:
						list2 = list;
						func2 = (<>c.<>9__10_0 = (MetadataItem item) => ((MetadataItem)(item)).Size);
						goto IL_0062;
					default:
						list2 = ((GlobalMetadata)(globalMetadata)).Items;
						func2 = <>c.<>9__10_0;
						if (func2 == null)
						{
							func = func2;
							list = list2;
							num = 1;
							break;
						}
						goto IL_0062;
					case 0:
						{
							return ((IEnumerable<MetadataItem>)(list)).Sum((Func<MetadataItem, int>)(func));
						}
						IL_0062:
						func = func2;
						list = list2;
						num = 0;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					UnityEngine.Debug.LogError(("计算存储使用量失败: " + ex2.Message));
					return 0;
				}
				}
			}
		}

		private static long GetCurrentStorageUsageAsync()
		{
			try
			{
				int num = 0;
				Func<MetadataItem, int> func = default;
				List<MetadataItem> list = default;
				while (true)
				{
					List<MetadataItem> list2;
					Func<MetadataItem, int> func2;
					switch (num)
					{
					default:
						list2 = ((GlobalMetadata)(globalMetadata)).Items;
						func2 = <>c.<>9__11_0;
						if (func2 == null)
						{
							func = func2;
							list = list2;
							num = 1;
							break;
						}
						goto IL_0062;
					case 1:
						list2 = list;
						func2 = (<>c.<>9__11_0 = (MetadataItem item) => ((MetadataItem)(item)).Size);
						goto IL_0062;
					case 2:
						{
							return ((IEnumerable<MetadataItem>)(list)).Sum((Func<MetadataItem, int>)(func));
						}
						IL_0062:
						func = func2;
						list = list2;
						num = 2;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					UnityEngine.Debug.LogError(("计算存储使用量失败: " + ex2.Message));
					return ExprUtility.Multiply((-1691519837), (0));
				}
				}
			}
		}

		internal static void UpdateMetadata(string typeName, string key, int size, StoragePriority priority)
		{
			((GlobalMetadata)(globalMetadata)).Items.RemoveAll((MetadataItem item) =>
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((MetadataItem)(item)).Key == key;
					default:
						num = ((!(((MetadataItem)(item)).TypeName == typeName)) ? 0 : 2);
						break;
					case 0:
						return (byte)(0) != 0;
					}
				}
			});
			List<MetadataItem> list = ((GlobalMetadata)(globalMetadata)).Items;
			MetadataItem metadataItem = new MetadataItem();
			((MetadataItem)(metadataItem)).TypeName = (string)(typeName);
			((MetadataItem)(metadataItem)).Key = (string)(key);
			((MetadataItem)(metadataItem)).Size = (size);
			((MetadataItem)(metadataItem)).Priority = (StoragePriority)((int)priority);
			((MetadataItem)(metadataItem)).LastAccessTime = (DateTime.Now);
			list.Add(metadataItem);
			StorageSpaceManager.SaveGlobalMetadata();
		}

		[AsyncStateMachine(typeof(<UpdateMetadataAsync>d__13))]
		internal unsafe static ETTask UpdateMetadataAsync(string typeName, string key, int size, StoragePriority priority)
		{
			<UpdateMetadataAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.typeName = typeName;
			obj.key = key;
			obj.size = size;
			obj.priority = priority;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StorageSpaceManager.<UpdateMetadataAsync>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal static void RemoveMetadata(string typeName, string key)
		{
			((GlobalMetadata)(globalMetadata)).Items.RemoveAll((MetadataItem item) =>
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((MetadataItem)(item)).Key == key;
					default:
						num = ((((MetadataItem)(item)).TypeName == typeName) ? 1 : 2);
						break;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			});
			StorageSpaceManager.SaveGlobalMetadata();
		}

		[AsyncStateMachine(typeof(<RemoveMetadataAsync>d__15))]
		internal unsafe static ETTask RemoveMetadataAsync(string typeName, string key)
		{
			<RemoveMetadataAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.typeName = typeName;
			obj.key = key;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StorageSpaceManager.<RemoveMetadataAsync>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal static string GetStorageDirectory()
		{
			return StorageDirectory;
		}

		internal static void RemoveTypeFromMetadata(string typeName)
		{
			((GlobalMetadata)(globalMetadata)).Items.RemoveAll((MetadataItem item) => ((MetadataItem)(item)).TypeName == typeName);
			StorageSpaceManager.SaveGlobalMetadata();
		}

		internal static string GetFilePath(string typeName, string key)
		{
			string text = default;
						goto __obf_state_97_default;
			__obf_state_97_default:
				text = Path.Combine(StorageDirectory, typeName);
				if (!Directory.Exists(text))
				{
					goto __obf_state_97_0;
				}
				goto IL_0040;
			__obf_state_97_0:
				Directory.CreateDirectory(text);
				goto IL_0040;
			__obf_state_97_1:
				{
					string path = $"data_{key.GetHashCode():x8}.memorypack";
					return Path.Combine(text, path);
				}
			IL_0040:
				goto __obf_state_97_1;


		}

		private static void LoadGlobalMetadata()
		{
			switch (0)
			{
			}
			if (!File.Exists(GlobalMetadataPath))
			{
				return;
			}
			try
			{
				switch (0)
				{
				}
				globalMetadata = MemoryPackSerializer.Deserialize<GlobalMetadata>((File.ReadAllBytes(GlobalMetadataPath)), (MemoryPackSerializerOptions?)(null));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				UnityEngine.Debug.LogError(("加载全局元数据失败: " + ex2.Message));
				globalMetadata = new GlobalMetadata();
			}
		}

		public static void WipeAllData()
		{
			try
			{
								goto __obf_state_98_default;
				__obf_state_98_default:
					if (Directory.Exists(StorageDirectory))
					{
						goto __obf_state_98_2;
					}
					goto IL_0030;
				__obf_state_98_2:
					Directory.Delete(StorageDirectory, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
					goto IL_0030;
				__obf_state_98_0:
					{
						Directory.CreateDirectory(StorageDirectory);
						((GlobalMetadata)(globalMetadata)).Items.Clear();
						StorageSpaceManager.SaveGlobalMetadata();
						UnityEngine.Debug.Log(("已彻底删除所有数据（不保留任何优先级）"));
						return;
					}
				IL_0030:
					goto __obf_state_98_0;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				UnityEngine.Debug.LogError(("彻底删除所有数据失败: " + ex2.Message));
			}
		}

		public static void DeleteAllData(StoragePriority keepPriority = StoragePriority.High)
		{
			switch (0)
			{
			}
			try
			{
				int num = 1;
				List<MetadataItem> list2 = default;
				string path = default;
				MetadataItem current = default;
				while (true)
				{
					List<MetadataItem> list3;
					switch (num)
					{
					default:
						list3 = ((IEnumerable<MetadataItem>)(((IEnumerable<MetadataItem>)(((GlobalMetadata)(globalMetadata)).Items)).Where((Func<MetadataItem, bool>)((Func<MetadataItem, bool>)((MetadataItem item) => ((((MetadataItem)(item)).Priority < keepPriority) ? 1 : 0) == 0))))).ToList();
						if (Directory.Exists(StorageDirectory))
						{
							list2 = list3;
							num = 2;
							break;
						}
						goto IL_00be;
					case 2:
						list3 = list2;
						Directory.Delete(StorageDirectory, (byte)(1) != 0);
						Directory.CreateDirectory(StorageDirectory);
						goto IL_00be;
					case 0:
						{
							List<MetadataItem> list = list2;
							((GlobalMetadata)(globalMetadata)).Items.Clear();
							List<MetadataItem>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0148:
									num = 3;
									while (true)
									{
										switch (num)
										{
										case 1:
											Directory.CreateDirectory(path);
											break;
										default:
											current = enumerator.Current;
											path = Path.Combine(StorageDirectory, ((MetadataItem)(current)).TypeName);
											if (!Directory.Exists(path))
											{
												num = 1;
												continue;
											}
											break;
										case 3:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00f1;
											}
											num = 2;
											continue;
										case 0:
											goto IL_0151;
										}
										num = 0;
										continue;
										IL_0151:
										((GlobalMetadata)(globalMetadata)).Items.Add(current);
										goto IL_0148;
										continue;
										end_IL_00f1:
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
							StorageSpaceManager.SaveGlobalMetadata();
							UnityEngine.Debug.Log(($"已删除所有优先级低于 {keepPriority} 的数据"));
							return;
						}
						IL_00be:
						list2 = list3;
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
				Exception ex2 = ex;
				UnityEngine.Debug.LogError(("删除所有数据失败: " + ex2.Message));
			}
		}

		private unsafe static void SaveGlobalMetadata()
		{
			try
			{
				switch (0)
				{
				}
				byte[] bytes = MemoryPackSerializer.Serialize(in *(GlobalMetadata?*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref globalMetadata)), (MemoryPackSerializerOptions?)(null));
				File.WriteAllBytes(GlobalMetadataPath, bytes);
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				UnityEngine.Debug.LogError(("保存全局元数据失败: " + ex2.Message));
			}
		}

		[AsyncStateMachine(typeof(<SaveGlobalMetadataAsync>d__23))]
		private unsafe static ETTask SaveGlobalMetadataAsync()
		{
			<SaveGlobalMetadataAsync>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StorageSpaceManager.<SaveGlobalMetadataAsync>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
