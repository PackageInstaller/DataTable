namespace VGame.YIUI.MonoUI.Phone
{
	public class FriendView_Mono : VGameMonoUIBase, UnityEngine.UI.YIUILoopScrollRect.LoopScrollPrefabSource, UnityEngine.UI.YIUILoopScrollRect.LoopScrollDataSource
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<FriendItemData, bool> <>9__16_0;

			public static Func<FriendItemData, bool> <>9__27_0;

			internal bool <OnAddOrChangeMsgProperty>b__16_0(FriendItemData f)
			{
				return (f.RedPoint ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}

			internal bool <OnOpen>b__27_0(FriendItemData f)
			{
				return (f.RedPoint ? 1 : 0) == 0;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FriendView_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FriendView_Mono friendView_Mono = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					List<FriendItemData> list2 = default;
					Func<FriendItemData, bool> func2 = default;
					while (true)
					{
						List<FriendItemData> list;
						Func<FriendItemData, bool> func;
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0093;
						case 0:
							((ETTask)(eTTask)).GetResult();
							((YIUI_PhoneComponent)(((FriendView_Mono)(friendView_Mono)).phoneComponent)).RefreshFriendListDerived();
							if (((FriendView_Mono)(friendView_Mono)).phoneComponent.FriendListChange)
							{
								num2 = 4;
								continue;
							}
							goto IL_0136;
						case 2:
							((IList<FriendItemData>)(list2)).OrderSelf((Func<FriendItemData, bool>)(func2), (((byte)(0))) != 0);
							goto IL_0136;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0093;
						case 4:
							list = ((FriendView_Mono)(friendView_Mono)).phoneComponent.friendItemDataList;
							func = <>c.<>9__27_0;
							if (func == null)
							{
								func2 = func;
								list2 = list;
								num2 = 7;
								continue;
							}
							goto IL_01bb;
						case 7:
							list = list2;
							func = (<>c.<>9__27_0 = (FriendItemData f) => (f.RedPoint ? 1 : 0) == 0);
							goto IL_01bb;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((FriendView_Mono)(friendView_Mono)).SetDataRefresh((IList<FriendItemData>)(((FriendView_Mono)(friendView_Mono)).phoneComponent.friendItemDataList));
								((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(friendView_Mono.u_ComLoopScrollVerticalLoopVerticalScrollRect)).ScrollToCell((0), (1908845755), (1913848805), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollMode)(ExprUtility.Multiply((-1691519837), (0))), (UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase.ScrollCurve)(ExprUtility.Multiply((-1691519837), (0))));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0136:
							num2 = 5;
							continue;
							IL_01bb:
							func2 = func;
							list2 = list;
							num2 = 2;
							continue;
							IL_0093:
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/FriendView_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "FriendView";

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect;

		private readonly Queue<FriendViewItem_Mono> _itemPool = new Queue<FriendViewItem_Mono>();

		private readonly Dictionary<Transform, FriendViewItem_Mono> _itemDic = new Dictionary<Transform, FriendViewItem_Mono>();

		private readonly Dictionary<Transform, int> _itemIndexDic = new Dictionary<Transform, int>();

		private RectTransform _cacheRect;

		private IList<FriendItemData> _data;

		private int _selectIndex = -1;

		private YIUI_PhoneComponent _phoneComponent;

		private int _selectedFriendItem;

		private YIUI_PhoneComponent phoneComponent
		{
			get
			{
								goto __obf_state_1168_default;
				__obf_state_1168_default:
					if (_phoneComponent == null)
					{
						goto __obf_state_1168_0;
					}
					goto IL_002a;
				__obf_state_1168_0:
					_phoneComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_002a;
				__obf_state_1168_2:
					{
						return _phoneComponent;
					}
				IL_002a:
					goto __obf_state_1168_2;


			}
		}

		public override void GetDependentRes(List<string> lstRes)
		{
			lstRes.Add(Phone_Mono.FriendViewItem);
			lstRes.Add(Phone_Mono.FriendHeadIconItem);
		}

		protected override void Initialize()
		{
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((FriendView_Mono)(this)).phoneComponent)).NewMsgProperty)).Register((Action<ChatItemData>)(new Action<ChatItemData>(OnAddOrChangeMsgProperty)));
			((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((FriendView_Mono)(this)).phoneComponent)).MsgChangeProperty)).Register((Action<ChatItemData>)(new Action<ChatItemData>(OnAddOrChangeMsgProperty)));
			((FriendView_Mono)(this)).InitScroll();
		}

		private void OnAddOrChangeMsgProperty(ChatItemData chatItemData)
		{
			int num = 0;
			List<FriendItemData> list2 = default;
			Func<FriendItemData, bool> func2 = default;
			while (true)
			{
				List<FriendItemData> list;
				Func<FriendItemData, bool> func;
				switch (num)
				{
				case 3:
					((IList<FriendItemData>)(list2)).OrderSelf((Func<FriendItemData, bool>)(func2), (((byte)(0))) != 0);
					((FriendView_Mono)(this)).SetDataRefresh((IList<FriendItemData>)(((FriendView_Mono)(this)).phoneComponent.friendItemDataList));
					return;
				case 2:
					if (chatItemData.ItemType == (ChatItemType)7)
					{
						return;
					}
					num = 6;
					continue;
				case 4:
					if (((FriendView_Mono)(this)).phoneComponent.FriendListChange)
					{
						num = 5;
						continue;
					}
					return;
				default:
					if (chatItemData.ItemType != (ChatItemType)6)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					list = list2;
					func = (<>c.<>9__16_0 = (FriendItemData f) => (f.RedPoint ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)));
					break;
				case 6:
					if (chatItemData.isSendOver)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					list = ((FriendView_Mono)(this)).phoneComponent.friendItemDataList;
					func = <>c.<>9__16_0;
					if (func == null)
					{
						func2 = func;
						list2 = list;
						num = 1;
						continue;
					}
					break;
				}
				func2 = func;
				list2 = list;
				num = 3;
			}
		}

		private void InitScroll()
		{
			RectTransform rectTransform = default;
						goto __obf_state_1169_default;
			__obf_state_1169_0:
				{
					Transform transform = ((Transform)(rectTransform)).GetChild((((Transform)(rectTransform)).childCount - (1)));
					((Transform)(transform)).SetParent((Transform)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject));
					goto IL_007d;
				}
			__obf_state_1169_1:
				if (((Transform)(rectTransform)).childCount <= 0)
				{
					return;
				}
				goto __obf_state_1169_0;
			__obf_state_1169_default:
				{
					UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect = u_ComLoopScrollVerticalLoopVerticalScrollRect;
					loopVerticalScrollRect.prefabSource = this;
					loopVerticalScrollRect.dataSource = this;
					GameObject gameObject = new GameObject("FriendViewItemCache");
					_cacheRect = ((GameObject)(gameObject)).AddComponent<RectTransform>();
					((Transform)(_cacheRect)).SetParent((Transform)(((UnityEngine.Component)(this)).transform), (((byte)(0))) != 0);
					((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
					rectTransform = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopVerticalScrollRect)).content;
					goto IL_007d;
				}
			IL_007d:
				goto __obf_state_1169_1;


		}

		public GameObject GetObject(int index)
		{
			int num = 2;
			FriendViewItem_Mono friendViewItem_Mono = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_itemPool.Count > 0) ? 0 : 3);
					break;
				case 1:
					_itemDic[((VGameMonoUIBase)(friendViewItem_Mono)).OwnerRectTransform] = friendViewItem_Mono;
					goto IL_0022;
				case 0:
					friendViewItem_Mono = _itemPool.Dequeue();
					goto IL_0022;
				case 3:
					friendViewItem_Mono = VGameMonoUIBase.Instantiate<FriendViewItem_Mono>((string)(Phone_Mono.FriendViewItem), (Transform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComLoopScrollVerticalLoopVerticalScrollRect)).content));
					if ((UnityEngine.Object)(friendViewItem_Mono) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 1;
					break;
				case 4:
					{
						((VGameMonoUIBase)(friendViewItem_Mono)).SetActive((((byte)(1))) != 0);
						return ((VGameMonoUIBase)(friendViewItem_Mono)).OwnerGameObject;
					}
					IL_0022:
					num = 4;
					break;
				}
			}
		}

		public void ReturnObject(Transform transform)
		{
			FriendViewItem_Mono value = default;
						goto __obf_state_1170_default;
			__obf_state_1170_1:
				if ((UnityEngine.Object)(value) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1170_0;
			__obf_state_1170_default:
				if (_itemDic.TryGetValue(transform, out value))
				{
					goto __obf_state_1170_1;
				}
				return;
			__obf_state_1170_0:
				((FriendView_Mono)(this)).ReleaseData((Transform)(transform));
				_itemPool.Enqueue(value);
				((Transform)(transform)).SetParent((Transform)(_cacheRect), (((byte)(0))) != 0);
				return;


		}

		public void ProvideData(Transform transform, int index)
		{
			FriendViewItem_Mono value = default;
						goto __obf_state_1171_default;
			__obf_state_1171_default:
				if (!_itemDic.TryGetValue(transform, out value))
				{
					return;
				}
				goto __obf_state_1171_1;
			__obf_state_1171_3:
				if (_data != null)
				{
					goto __obf_state_1171_0;
				}
				return;
			__obf_state_1171_1:
				if ((UnityEngine.Object)(value) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1171_3;
			__obf_state_1171_0:
				_itemIndexDic[transform] = index;
				((FriendView_Mono)(this)).ListItemRenderer((index), (FriendItemData)(_data[index]), (FriendViewItem_Mono)(value), (((_selectIndex == index) ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		public void ReleaseData(Transform transform)
		{
			_itemIndexDic[transform] = -1;
		}

		private void SetDataRefresh(IList<FriendItemData> data)
		{
			int num = 0;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect3 = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect = default;
			int totalCount = default;
			while (true)
			{
				UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect2;
				int num2;
				switch (num)
				{
				case 1:
					loopVerticalScrollRect2 = loopVerticalScrollRect3;
					num2 = 0;
					goto IL_0061;
				case 3:
					loopVerticalScrollRect2 = loopVerticalScrollRect3;
					num2 = data.Count;
					goto IL_0061;
				case 2:
					{
						loopVerticalScrollRect.totalCount = totalCount;
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(u_ComLoopScrollVerticalLoopVerticalScrollRect)).RefillCells((ExprUtility.Multiply((-1691519837), (0))), (1913848805));
						return;
					}
					IL_0061:
					totalCount = num2;
					loopVerticalScrollRect = loopVerticalScrollRect2;
					num = 2;
					continue;
				}
				_data = data;
				UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect4 = u_ComLoopScrollVerticalLoopVerticalScrollRect;
				if (data == null)
				{
					loopVerticalScrollRect3 = loopVerticalScrollRect4;
					num = 1;
				}
				else
				{
					loopVerticalScrollRect3 = loopVerticalScrollRect4;
					num = 3;
				}
			}
		}

		private void ListItemRenderer(int index, FriendItemData data, FriendViewItem_Mono item, bool select)
		{
			item.OnClickAction = OnItemClicked;
			((FriendViewItem_Mono)(item)).UpdateData((FriendItemData)(data), ((select ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnItemClicked(FriendViewItem_Mono item)
		{
			int value = default;
						goto __obf_state_1172_default;
			__obf_state_1172_0:
				if (value >= _data.Count)
				{
					return;
				}
				goto __obf_state_1172_3;
			__obf_state_1172_default:
				if (_itemIndexDic.TryGetValue(((VGameMonoUIBase)(item)).OwnerRectTransform, out value))
				{
					goto __obf_state_1172_1;
				}
				return;
			__obf_state_1172_1:
				if (value >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1172_2;
				}
				return;
			__obf_state_1172_2:
				if (_data != null)
				{
					goto __obf_state_1172_0;
				}
				return;
			__obf_state_1172_3:
				{
					_selectIndex = value;
					FriendItemData friendItemData = _data[value];
					((FriendViewItem_Mono)(item)).UpdateSelectState((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((FriendView_Mono)(this)).OnSelectionChanged((value), (FriendItemData)(friendItemData));
					return;
				}


		}

		private void OnSelectionChanged(int index, FriendItemData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((BindableProperty<int>)(((YIUI_PhoneComponent)(((FriendView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value = (data.DirectoryId);
					Log.LogInfo((string)("OnSelectionChanged index={0} directoryID={1}"), (index), (data.DirectoryId));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_CurDirectoryIdChange
					{
						CurDirectoryId = data.DirectoryId
					}));
					_selectedFriendItem = index;
					((YIUI_PhoneComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PhoneComponent>())).ChangePhoneView((EPhonePanelViewEnum)(2));
					if (data.RedPoint)
					{
						break;
					}
					return;
				case 0:
					((YIUI_PhoneComponent)(((FriendView_Mono)(this)).phoneComponent)).SetIsRead((FriendItemData)(data));
					return;
				}
				num = 0;
			}
		}

		protected override void OnDestroy()
		{
			UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect loopVerticalScrollRect = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					loopVerticalScrollRect = u_ComLoopScrollVerticalLoopVerticalScrollRect;
					if ((UnityEngine.Object)(loopVerticalScrollRect) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0025;
				case 4:
					loopVerticalScrollRect.prefabSource = null;
					loopVerticalScrollRect.dataSource = null;
					goto IL_0025;
				case 1:
					((BindableProperty<int>)(((YIUI_PhoneComponent)(((FriendView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value = (-1);
					Log.LogInfo((string)("OnDestroy CurDirectoryId={0}"), (((BindableProperty<int>)(((YIUI_PhoneComponent)(((FriendView_Mono)(this)).phoneComponent)).GetCurDirectoryId())).Value));
					((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((FriendView_Mono)(this)).phoneComponent)).NewMsgProperty)).UnRegister((Action<ChatItemData>)(new Action<ChatItemData>(OnAddOrChangeMsgProperty)));
					((BindableProperty<ChatItemData>)(((YIUI_PhoneComponent)(((FriendView_Mono)(this)).phoneComponent)).MsgChangeProperty)).UnRegister((Action<ChatItemData>)(new Action<ChatItemData>(OnAddOrChangeMsgProperty)));
					goto IL_0054;
				default:
					if (((FriendView_Mono)(this)).phoneComponent != null)
					{
						num = 1;
						break;
					}
					goto IL_0054;
				case 0:
					{
						Dictionary<Transform, FriendViewItem_Mono>.ValueCollection.Enumerator enumerator = _itemDic.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0167:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_014f;
									}
									VGameMonoUIBase.DestroyUI((VGameMonoUIBase)(enumerator.Current));
									goto IL_0167;
									continue;
									end_IL_014f:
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
						num = 0;
												goto __obf_state_1173_default;
						__obf_state_1173_default:
							_itemDic.Clear();
							_itemIndexDic.Clear();
							_itemPool.Clear();
							if ((UnityEngine.Object)(_cacheRect) != (UnityEngine.Object)(null))
							{
								goto __obf_state_1173_2;
							}
							goto IL_0211;
						__obf_state_1173_2:
							UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(_cacheRect)).gameObject));
							_cacheRect = null;
							goto IL_0211;
						__obf_state_1173_1:
							{
								((VGameMonoUIBase)(this)).OnDestroy();
								return;
							}
						IL_0211:
							goto __obf_state_1173_1;


					}
					IL_0025:
					num = 0;
					break;
					IL_0054:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__27))]
		public unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
