namespace VGame.YIUI
{
	public static class CultivationWatchItemManager
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateItemAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ICultivationWatchItem> <>t__builder;

			public int itemType;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ICultivationWatchItem cultivationWatchItem;
				try
				{
					int num2 = num switch
					{
						0 => 3, 
						3 => 5, 
						2 => 11, 
						1 => 8, 
						_ => 12, 
					};
					ETTask<ICultivationWatchItem> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = (ETTask<ICultivationWatchItem>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008d;
						case 5:
							eTTask = (ETTask<ICultivationWatchItem>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02d0;
						case 1:
							eTTask = ((ETTask<ICultivationWatchItem>)(CultivationWatchItemManager.CreateItemAsync<CultivationWatchAttributeGradeItem>((string)("VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchAttributeGradeItem.prefab")))).GetAwaiter();
							if (!((ETTask<ICultivationWatchItem>)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_008d;
						case 16:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							eTTask = ((ETTask<ICultivationWatchItem>)(CultivationWatchItemManager.CreateItemAsync<CultivationWatchTeamItem>((string)("VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchTeamItem.prefab")))).GetAwaiter();
							if (!((ETTask<ICultivationWatchItem>)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_010d;
						case 7:
							eTTask = ((ETTask<ICultivationWatchItem>)(CultivationWatchItemManager.CreateItemAsync<CultivationScheduleWatchSpace>((string)("VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationScheduleWatchSpace.prefab")))).GetAwaiter();
							if (!((ETTask<ICultivationWatchItem>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_02d0;
						case 6:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<ICultivationWatchItem>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03c8;
						case 11:
							eTTask = (ETTask<ICultivationWatchItem>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010d;
						case 17:
							cultivationWatchItem = ((ETTask<ICultivationWatchItem>)(eTTask)).GetResult();
							break;
						case 0:
							cultivationWatchItem = ((ETTask<ICultivationWatchItem>)(eTTask)).GetResult();
							break;
						case 13:
							eTTask = ((ETTask<ICultivationWatchItem>)(CultivationWatchItemManager.CreateItemAsync<CultivationWatchAttributeValueItem>((string)("VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchAttributeValueItem.prefab")))).GetAwaiter();
							if (!((ETTask<ICultivationWatchItem>)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_03c8;
						default:
							switch ((ECultivationWatchItemType)itemType)
							{
							case ECultivationWatchItemType.AttributeGrade:
								num2 = 1;
								break;
							case ECultivationWatchItemType.Team:
								num2 = 10;
								break;
							case ECultivationWatchItemType.AttributeValue:
							case ECultivationWatchItemType.Pressure:
								num2 = 13;
								break;
							default:
								num2 = 9;
								break;
							case ECultivationWatchItemType.Space:
								num2 = 7;
								break;
							}
							continue;
						case 4:
							cultivationWatchItem = ((ETTask<ICultivationWatchItem>)(eTTask)).GetResult();
							break;
						case 2:
							cultivationWatchItem = ((ETTask<ICultivationWatchItem>)(eTTask)).GetResult();
							break;
						case 9:
							{
								cultivationWatchItem = null;
								break;
							}
							IL_03c8:
							num2 = 4;
							continue;
							IL_02d0:
							num2 = 2;
							continue;
							IL_010d:
							num2 = 0;
							continue;
							IL_008d:
							num2 = 17;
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
					((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ICultivationWatchItem)(cultivationWatchItem));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateItemAsync>d__14<T> : IAsyncStateMachine where T : UIBase
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ICultivationWatchItem> <>t__builder;

			public string assPath;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				ICultivationWatchItem cultivationWatchItem;
				try
				{
					ETTask<GameObject> awaiter;
					if (num != 0)
					{
						awaiter = ((ETTask<GameObject>)(((YIUILoader)(YIUILoader.Instance)).InstantiateGameObjectAsync((string)(assPath), (string)(assPath)))).GetAwaiter();
						if (!((ETTask<GameObject>)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					GameObject gameObject = ((ETTask<GameObject>)(awaiter)).GetResult();
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						Log.Error((string)(ZString.Format((string)("[CultivationScheduleWatch][ItemManager] 结算项异步实例化失败：{0}"), (string)(assPath))));
						cultivationWatchItem = null;
					}
					else
					{
						cultivationWatchItem = YIUIFactory.CreateCommon<T>(gameObject) as ICultivationWatchItem;
					}
				}
				catch (Exception ex)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ICultivationWatchItem)(cultivationWatchItem));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetItemAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ICultivationWatchItem> <>t__builder;

			public int itemType;

			private int <generation>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ICultivationWatchItem cultivationWatchItem2;
				try
				{
					int num2 = ((num != 0) ? 5 : 0);
					ICultivationWatchItem cultivationWatchItem = default;
					ETTask<ICultivationWatchItem> eTTask = default;
					ICultivationWatchItem cultivationWatchItem3 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							UnityEngine.Object.Destroy((UnityEngine.Object)(((ICultivationWatchItem)(cultivationWatchItem)).Owner));
							cultivationWatchItem2 = null;
							break;
						case 4:
							<generation>5__2 = _generation;
							eTTask = ((ETTask<ICultivationWatchItem>)(CultivationWatchItemManager.CreateItemAsync((itemType)))).GetAwaiter();
							if (!((ETTask<ICultivationWatchItem>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00fb;
						case 3:
							cultivationWatchItem = ((ETTask<ICultivationWatchItem>)(eTTask)).GetResult();
							num2 = ((cultivationWatchItem == null) ? 6 : 9);
							continue;
						case 9:
							num2 = ((<generation>5__2 != _generation) ? 1 : 8);
							continue;
						case 7:
							((GameObject)(((ICultivationWatchItem)(cultivationWatchItem3)).Owner)).Active((((byte)(0))) != 0);
							cultivationWatchItem2 = cultivationWatchItem3;
							break;
						case 6:
							cultivationWatchItem2 = null;
							break;
						case 0:
							eTTask = (ETTask<ICultivationWatchItem>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fb;
						default:
							cultivationWatchItem3 = CultivationWatchItemManager.TryDequeue((itemType));
							num2 = ((cultivationWatchItem3 != null) ? 7 : 4);
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							{
								((GameObject)(((ICultivationWatchItem)(cultivationWatchItem)).Owner)).Active((((byte)(0))) != 0);
								cultivationWatchItem2 = cultivationWatchItem;
								break;
							}
							IL_00fb:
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
					((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ICultivationWatchItem)(cultivationWatchItem2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static Dictionary<int, Queue<ICultivationWatchItem>> _poolDict;

		private static int _generation;

		public static int Generation => _generation;

		public static ICultivationWatchItem GetItem(int itemType)
		{
			ICultivationWatchItem cultivationWatchItem = default;
						goto __obf_state_138_default;
			__obf_state_138_1:
				cultivationWatchItem = CultivationWatchItemManager.CreateItem((itemType));
				goto IL_004b;
			__obf_state_138_default:
				cultivationWatchItem = CultivationWatchItemManager.TryDequeue((itemType));
				if (cultivationWatchItem == null)
				{
					goto __obf_state_138_1;
				}
				goto IL_004b;
			__obf_state_138_2:
				{
					((GameObject)(((ICultivationWatchItem)(cultivationWatchItem)).Owner)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return cultivationWatchItem;
				}
			IL_004b:
				if (cultivationWatchItem == null)
				{
					return null;
				}
				goto __obf_state_138_2;


		}

		[AsyncStateMachine(typeof(<GetItemAsync>d__5))]
		public unsafe static ETTask<ICultivationWatchItem> GetItemAsync(int itemType)
		{
			<GetItemAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ICultivationWatchItem>.Create();
			obj.itemType = itemType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ReturnItem(ICultivationWatchItem item, Transform cacheParent)
		{
			CultivationWatchItemManager.ReturnItem((ICultivationWatchItem)(item), ((int)((ICultivationWatchItemData)(((ICultivationWatchItem)(item)).Data)).Type), (Transform)(cacheParent));
		}

		public static void ReturnItem(ICultivationWatchItem item, int itemType, Transform cacheParent)
		{
			int num = 0;
			Queue<ICultivationWatchItem> queue2 = default;
			while (true)
			{
				Queue<ICultivationWatchItem> queue3;
				switch (num)
				{
				case 1:
					queue3 = queue2;
					((Transform)(((GameObject)(((ICultivationWatchItem)(item)).Owner)).transform)).SetParent((Transform)(cacheParent), (((byte)(0))) != 0);
					goto IL_00a3;
				default:
					queue3 = CultivationWatchItemManager.GetPool((itemType));
					((ICultivationWatchItem)(item)).Data = (ICultivationWatchItemData)(null);
					((GameObject)(((ICultivationWatchItem)(item)).Owner)).Active((((byte)(0))) != 0);
					if ((UnityEngine.Object)(cacheParent) != (UnityEngine.Object)(null))
					{
						queue2 = queue3;
						num = 1;
						break;
					}
					goto IL_00a3;
				case 2:
					{
						Queue<ICultivationWatchItem> queue = queue2;
						CultivationWatchItemManager.ResetShowAnim((ICultivationWatchItem)(item));
						queue.Enqueue(item);
						return;
					}
					IL_00a3:
					queue2 = queue3;
					num = 2;
					break;
				}
			}
		}

		public static void ResetShowAnim(ICultivationWatchItem item)
		{
			int num = 2;
			CultivationWatchTeamItem cultivationWatchTeamItem = default;
			CultivationWatchAttributeValueItem cultivationWatchAttributeValueItem = default;
			CultivationWatchAttributeGradeItem cultivationWatchAttributeGradeItem = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					cultivationWatchTeamItem = item as CultivationWatchTeamItem;
					if (cultivationWatchTeamItem != null)
					{
						num = 0;
						break;
					}
					return;
				default:
					CultivationWatchItemAnimHelper.StopItemShowAnim((GameObject)(((ICultivationWatchItem)(item)).Owner));
					cultivationWatchAttributeValueItem = item as CultivationWatchAttributeValueItem;
					num = ((cultivationWatchAttributeValueItem != null) ? 5 : 3);
					break;
				case 3:
					cultivationWatchAttributeGradeItem = item as CultivationWatchAttributeGradeItem;
					num = ((cultivationWatchAttributeGradeItem != null) ? 4 : 1);
					break;
				case 5:
					cultivationWatchAttributeValueItem.isShowAnim = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 0:
					cultivationWatchTeamItem.isShowAnim = (byte)(0) != 0;
					return;
				case 4:
					cultivationWatchAttributeGradeItem.isShowAnim = (byte)(0) != 0;
					return;
				}
			}
		}

		public static void Release()
		{
			int num = 1;
			ICultivationWatchItem cultivationWatchItem = default;
			Queue<ICultivationWatchItem> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					_generation = ExprUtility.Add((_generation), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (_poolDict == null)
					{
						return;
					}
					break;
				case 0:
				{
					Dictionary<int, Queue<ICultivationWatchItem>>.ValueCollection.Enumerator enumerator = _poolDict.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b7:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								case 4:
									UnityEngine.Object.Destroy((UnityEngine.Object)(((ICultivationWatchItem)(cultivationWatchItem)).Owner));
									goto IL_008e;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0070;
									}
									num = 1;
									continue;
								case 3:
									cultivationWatchItem = current.Dequeue();
									if ((UnityEngine.Object)(((ICultivationWatchItem)(cultivationWatchItem)).Owner) != (UnityEngine.Object)(null))
									{
										num = 4;
										continue;
									}
									goto IL_008e;
								default:
									{
										current = enumerator.Current;
										goto IL_008e;
									}
									IL_008e:
									num = 0;
									continue;
								}
								if (current.Count == 0)
								{
									goto IL_00b7;
								}
								num = 3;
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
					switch (0)
					{
					}
					_poolDict.Clear();
					_poolDict = null;
					return;
				}
				}
				num = 0;
			}
		}

		private static ICultivationWatchItem TryDequeue(int itemType)
		{
			ICultivationWatchItem cultivationWatchItem = default;
			Queue<ICultivationWatchItem> queue = default;
						goto __obf_state_139_default;
			__obf_state_139_1:
				cultivationWatchItem = queue.Dequeue();
				if (cultivationWatchItem != null)
				{
					goto __obf_state_139_3;
				}
				goto IL_005c;
			__obf_state_139_3:
				if ((UnityEngine.Object)(((ICultivationWatchItem)(cultivationWatchItem)).Owner) != (UnityEngine.Object)(null))
				{
					return cultivationWatchItem;
				}
				goto IL_005c;
			__obf_state_139_default:
				queue = CultivationWatchItemManager.GetPool((itemType));
				goto IL_005c;
			__obf_state_139_0:
				{
					if (queue.Count > 0)
					{
						goto __obf_state_139_1;
					}
					return null;
				}
			IL_005c:
				goto __obf_state_139_0;


		}

		private static ICultivationWatchItem CreateItem(int itemType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return CultivationWatchItemManager.CreateItem<CultivationWatchTeamItem>((string)("VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchTeamItem.prefab"));
				case 2:
					return CultivationWatchItemManager.CreateItem<CultivationWatchAttributeValueItem>((string)("VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchAttributeValueItem.prefab"));
				case 4:
					return CultivationWatchItemManager.CreateItem<CultivationScheduleWatchSpace>((string)("VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationScheduleWatchSpace.prefab"));
				case 3:
					return CultivationWatchItemManager.CreateItem<CultivationWatchAttributeGradeItem>((string)("VGameUI/CultivationScheduleWatch/Prefabs/Item/CultivationWatchAttributeGradeItem.prefab"));
				}
				switch ((ECultivationWatchItemType)itemType)
				{
				case ECultivationWatchItemType.Team:
					num = 1;
					break;
				case ECultivationWatchItemType.Space:
					num = 4;
					break;
				case ECultivationWatchItemType.AttributeGrade:
					num = 3;
					break;
				case ECultivationWatchItemType.AttributeValue:
				case ECultivationWatchItemType.Pressure:
					num = 2;
					break;
				default:
					return null;
				}
			}
		}

		[AsyncStateMachine(typeof(<CreateItemAsync>d__12))]
		private unsafe static ETTask<ICultivationWatchItem> CreateItemAsync(int itemType)
		{
			<CreateItemAsync>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ICultivationWatchItem>.Create();
			obj.itemType = itemType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static T CreateItem<T>(string assPath) where T : UIBase
		{
			return YIUIFactory.CreateCommon<T>(((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)(assPath)));
		}

		[AsyncStateMachine(typeof(<CreateItemAsync>d__14<>))]
		private unsafe static ETTask<ICultivationWatchItem> CreateItemAsync<T>(string assPath) where T : UIBase
		{
			<CreateItemAsync>d__14<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<ICultivationWatchItem>.Create();
			stateMachine.assPath = assPath;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder<ICultivationWatchItem>*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		private static Queue<ICultivationWatchItem> GetPool(int key)
		{
			if (_poolDict == null)
			{
				_poolDict = new Dictionary<int, Queue<ICultivationWatchItem>>();
			}
			int num = 0;
			Queue<ICultivationWatchItem> value;
			while (true)
			{
				switch (num)
				{
				case 1:
					value = (_poolDict[key] = new Queue<ICultivationWatchItem>());
					break;
				default:
					if (!_poolDict.TryGetValue(key, out value))
					{
						goto IL_005a;
					}
					break;
				}
				break;
				IL_005a:
				num = 1;
			}
			return value;
		}
	}
}
