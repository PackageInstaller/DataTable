namespace VGame.YIUI.Settings
{
	public sealed class SettingsUnitItem : SettingsUnitItemBase, IUIBasePoolable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <UpdateDataAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SettingsUnitItem <>4__this;

			public List<CClientSetting> itemDatas;

			private PooledUIElementCollection<SwitchControlTypeWidget> <collection>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SettingsUnitItem settingsUnitItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 2);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CClientSetting>)(settingsUnitItem.dataList), (PooledUIElementCollection<SwitchControlTypeWidget>)(<collection>5__2), (Action<CClientSetting, SwitchControlTypeWidget, int>)(new Action<CClientSetting, SwitchControlTypeWidget, int>(settingsUnitItem.SetDataAction)), (RectTransform)(((SettingsUnitItemBase)(settingsUnitItem)).u_ComSlot_ContentRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_01aa;
						case 4:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01aa;
						default:
							settingsUnitItem.dataList.Clear();
							settingsUnitItem.dataList.AddRange(itemDatas);
							((SettingsUnitItem)(settingsUnitItem)).SetTitleName();
							<collection>5__2 = settingsUnitItem.itemList;
							if (<collection>5__2 == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 0:
							((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
							if (<collection>5__2 == settingsUnitItem.itemList)
							{
								num2 = 5;
								continue;
							}
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((SettingsUnitItem)(settingsUnitItem)).RebuildLayout();
								break;
							}
							IL_01aa:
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
					<collection>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<collection>5__2 = null;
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

		private const int RowConcurrency = 6;

		private List<CClientSetting> dataList = new List<CClientSetting>();

		private PooledUIElementCollection<SwitchControlTypeWidget> itemList;

		private ETTask pendingUpdate;

		public ETTask PendingUpdate
		{
			get
			{
				int num = 2;
				ETTask result = default;
				while (true)
				{
					ETTask eTTask;
					switch (num)
					{
					default:
						eTTask = pendingUpdate;
						pendingUpdate = null;
						if (eTTask == null)
						{
							result = eTTask;
							num = 0;
							break;
						}
						goto IL_004b;
					case 0:
						eTTask = ETTask.CompletedTask;
						goto IL_004b;
					case 1:
						{
							return result;
						}
						IL_004b:
						result = eTTask;
						num = 1;
						break;
					}
				}
			}
		}

		protected override void Initialize()
		{
			((SettingsUnitItem)(this)).EnsureItemList();
		}

		private bool EnsureItemList()
		{
			int num = 1;
			YIUIAsyncObjectPoolManager yIUIAsyncObjectPoolManager = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
					yIUIAsyncObjectPoolManager = (YIUIAsyncObjectPoolManager)obj2;
					num = ((yIUIAsyncObjectPoolManager != null) ? 7 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
					{
						num = 6;
						break;
					}
					obj = null;
					goto IL_00fe;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((!(UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null)) ? 4 : 5);
					break;
				default:
					num = ((itemList == null) ? 0 : 3);
					break;
				case 6:
					obj = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr;
					goto IL_00fe;
				case 3:
					return (byte)(1) != 0;
				case 7:
					{
						itemList = ((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).CreateCollection<SwitchControlTypeWidget>((UIBase)(this), (6));
						return itemList != null;
					}
					IL_00fe:
					obj2 = obj;
					num = 8;
					break;
				}
			}
		}

		private void DisposeItemList()
		{
			int num = 3;
			PooledUIElementCollection<SwitchControlTypeWidget> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					((PooledUIElementCollection<SwitchControlTypeWidget>)(pooledUIElementCollection)).Dispose();
					goto case 0;
				case 2:
					itemList = null;
					return;
				}
				PooledUIElementCollection<SwitchControlTypeWidget> pooledUIElementCollection2 = itemList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 0;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 1;
				}
			}
		}

		public void UpdateData(List<CClientSetting> itemDatas)
		{
			if (itemDatas == null)
			{
				return;
			}
						goto __obf_state_247_default;
			__obf_state_247_0:
				if (!((SettingsUnitItem)(this)).EnsureItemList())
				{
					return;
				}
				goto __obf_state_247_2;
			__obf_state_247_default:
				if (itemDatas.Count == 0)
				{
					return;
				}
				goto __obf_state_247_0;
			__obf_state_247_2:
				pendingUpdate = ((SettingsUnitItem)(this)).UpdateDataAsync((List<CClientSetting>)(itemDatas));
				return;


		}

		[AsyncStateMachine(typeof(<UpdateDataAsync>d__10))]
		private unsafe ETTask UpdateDataAsync(List<CClientSetting> itemDatas)
		{
			<UpdateDataAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.itemDatas = itemDatas;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void RebuildLayout()
		{
						goto __obf_state_248_default;
			__obf_state_248_3:
				if (!((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					return;
				}
				goto __obf_state_248_2;
			__obf_state_248_1:
				if ((UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_248_3;
			__obf_state_248_default:
				if (itemList == null)
				{
					return;
				}
				goto __obf_state_248_1;
			__obf_state_248_2:
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((SettingsUnitItemBase)(this)).u_ComSlot_ContentRectTransform));
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
				((SettingsUnitItem)(this)).RebuildTitleLayout();
				return;


		}

		private void RebuildTitleLayout()
		{
			int num = 1;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					rectTransform = ((UnityEngine.Component)(((SettingsTitleItemBase)(((SettingsUnitItemBase)(this)).u_UISettingsTitleItem)).u_ComNode_TitleHorizontalLayoutGroup)).transform as RectTransform;
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					return;
				}
				num = 0;
			}
		}

		public void OnRelease()
		{
			pendingUpdate = null;
			((SettingsUnitItem)(this)).DisposeItemList();
		}

		private void SetTitleName()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					((TMP_Text)(((SettingsTitleItemBase)(((SettingsUnitItemBase)(this)).u_UISettingsTitleItem)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((300071), (((byte)(0))) != 0));
					return;
				case 1:
					((TMP_Text)(((SettingsTitleItemBase)(((SettingsUnitItemBase)(this)).u_UISettingsTitleItem)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((300074), (((byte)(0))) != 0));
					return;
				case 6:
					((TMP_Text)(((SettingsTitleItemBase)(((SettingsUnitItemBase)(this)).u_UISettingsTitleItem)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((300073), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				case 7:
					((TMP_Text)(((SettingsTitleItemBase)(((SettingsUnitItemBase)(this)).u_UISettingsTitleItem)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((ExprUtility.Multiply((-377475067), (-373925265))), (((byte)(0))) != 0));
					return;
				case 2:
					((TMP_Text)(((SettingsTitleItemBase)(((SettingsUnitItemBase)(this)).u_UISettingsTitleItem)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((300072), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				case 4:
					((TMP_Text)(((SettingsTitleItemBase)(((SettingsUnitItemBase)(this)).u_UISettingsTitleItem)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((300076), (((byte)(0))) != 0));
					return;
				case 0:
					((TMP_Text)(((SettingsTitleItemBase)(((SettingsUnitItemBase)(this)).u_UISettingsTitleItem)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((ExprUtility.Multiply((-1206682761), (667307643))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				}
				EMinorType eMinorType = ((CClientSetting)(dataList[0])).MinorType;
				switch (ExprUtility.Subtract(((int)eMinorType), (1)))
				{
				case 3:
					num = 1;
					break;
				default:
					return;
				case 1:
					num = 2;
					break;
				case 5:
					num = 4;
					break;
				case 4:
					num = 7;
					break;
				case 6:
					num = 0;
					break;
				case 2:
					num = 6;
					break;
				case 0:
					num = 3;
					break;
				}
			}
		}

		private void SetDataAction(CClientSetting data, SwitchControlTypeWidget item, int arg3)
		{
			if (data != null && item != null)
			{
				switch (0)
				{
				}
				((SwitchControlTypeWidget)(item)).UpdateData((CClientSetting)(data));
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((SettingsUnitItem)(this)).DisposeItemList();
		}
	}
}
