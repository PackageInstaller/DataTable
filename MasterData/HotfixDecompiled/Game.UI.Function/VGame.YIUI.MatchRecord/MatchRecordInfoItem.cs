namespace VGame.YIUI.MatchRecord
{
	public sealed class MatchRecordInfoItem : MatchRecordInfoItemBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass35_0
		{
			public int version;

			public MatchRecordInfoItem <>4__this;

			internal bool <UpdateMemoryCard>b__0()
			{
				return version == <>4__this._pictureVersion;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass37_0
		{
			public bool[] visibleFlags;

			internal void <MatchStatusIconsAsync>b__0(MemoryCardStatusData data, TeamIconItem item, int index)
			{
				if (data != null && item != null)
				{
					switch (0)
					{
					}
					visibleFlags[index] = ((TeamIconItem)(item)).SetTeamIcon((MemoryCardStatusData)(data), (((byte)(0))) != 0);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchStatusIconsAsync>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordInfoItem <>4__this;

			private <>c__DisplayClass37_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordInfoItem matchRecordInfoItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 4);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					TeamIconItem teamIconItem = default;
					int num3 = default;
					GameObject gameObject3 = default;
					GameObject gameObject = default;
					int num4 = default;
					while (true)
					{
						GameObject gameObject2;
						int num5;
						switch (num2)
						{
						case 0:
							<>8__1.visibleFlags = new bool[matchRecordInfoItem._memoryCardStatusDatas.Count];
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<MemoryCardStatusData>)(matchRecordInfoItem._memoryCardStatusDatas), (PooledUIElementCollection<TeamIconItem>)(matchRecordInfoItem._iconItems), (Action<MemoryCardStatusData, TeamIconItem, int>)((Action<MemoryCardStatusData, TeamIconItem, int>)((MemoryCardStatusData data, TeamIconItem item, int index) =>
							{
								if (data != null && item != null)
								{
									switch (0)
									{
									default:
										<>8__1.visibleFlags[index] = ((TeamIconItem)(item)).SetTeamIcon((MemoryCardStatusData)(data), (((byte)(0))) != 0);
										break;
									}
								}
							})), (RectTransform)(((MatchRecordInfoItemBase)(matchRecordInfoItem)).u_ComSlot_IconGroupRectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01ed;
						case 6:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								goto end_IL_0037;
							}
							num2 = 9;
							continue;
						case 8:
							teamIconItem = ((PooledUIElementCollection<TeamIconItem>)(matchRecordInfoItem._iconItems))[(num3)];
							if (teamIconItem != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_02d5;
						case 11:
							gameObject2 = gameObject3;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							break;
						case 3:
						{
							GameObject ownerGameObject = teamIconItem.OwnerGameObject;
							if (num3 < <>8__1.visibleFlags.Length)
							{
								gameObject3 = ownerGameObject;
								num2 = 15;
							}
							else
							{
								gameObject3 = ownerGameObject;
								num2 = 11;
							}
							continue;
						}
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							gameObject2 = gameObject3;
							num5 = (<>8__1.visibleFlags[num3] ? 1 : 0);
							break;
						case 4:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ed;
						case 9:
							if (matchRecordInfoItem._iconItems == null)
							{
								goto end_IL_0037;
							}
							num2 = 10;
							continue;
						case 14:
							if (!(UnityEngine.Object)(teamIconItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							goto IL_02d5;
						case 10:
							if ((UnityEngine.Object)(matchRecordInfoItem.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 5;
							continue;
						case 12:
							if (num3 < ((PooledUIElementCollection<TeamIconItem>)(matchRecordInfoItem._iconItems)).Count)
							{
								num2 = 8;
								continue;
							}
							goto end_IL_0037;
						case 1:
							((GameObject)(gameObject)).SetActive((((byte)num4)) != 0);
							goto IL_02d5;
						case 13:
							num3 += 1;
							goto IL_0220;
						default:
							<>8__1 = new <>c__DisplayClass37_0();
							if (matchRecordInfoItem._iconItems == null)
							{
								goto end_IL_0037;
							}
							num2 = 0;
							continue;
						case 5:
							{
								num3 = 0;
								goto IL_0220;
							}
							IL_01ed:
							num2 = 6;
							continue;
							IL_0220:
							num2 = 12;
							continue;
							IL_02d5:
							num2 = 13;
							continue;
						}
						num4 = num5;
						gameObject = gameObject2;
						num2 = 1;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <UpdateMemoryCard>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordInfoItem <>4__this;

			public MemoryCardBriefData cardInfo;

			private RawImage <image>5__2;

			private Func<bool> <isValid>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordInfoItem matchRecordInfoItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 5);
					ETTask eTTask = default;
					<>c__DisplayClass35_0 obj = default;
					MemoryCardComponent memoryCardComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((Behaviour)(<image>5__2)).enabled = (((UnityEngine.Object)(((RawImage)(<image>5__2)).texture) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0;
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0198;
						case 4:
							((RawImage)(<image>5__2)).texture = (UnityEngine.Texture)(null);
							((Behaviour)(<image>5__2)).enabled = (((byte)(0))) != 0;
							<isValid>5__3 = obj.<UpdateMemoryCard>b__0;
							eTTask = ((ETTask)(((MemoryCardComponent)(memoryCardComponent)).SetMemoryCardImageForCycleScript((RawImage)(<image>5__2), (MemoryCardBriefData)(cardInfo), (RectTransform)(((MatchRecordInfoItemBase)(matchRecordInfoItem)).u_ComMask_PictureRectTransform), (Func<bool>)(<isValid>5__3)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0198;
						default:
							obj = new <>c__DisplayClass35_0();
							obj.<>4__this = <>4__this;
							obj.version = (matchRecordInfoItem._pictureVersion += 1);
							<image>5__2 = ((MatchRecordInfoItemBase)(matchRecordInfoItem)).u_ComImg_PictureRawImage;
							memoryCardComponent = ((Entity)(YIUIComponent.ClientScene)).MemoryCardComp();
							if (!(UnityEngine.Object)(<image>5__2) == (UnityEngine.Object)(null) && memoryCardComponent != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 6:
							if ((UnityEngine.Object)(<image>5__2) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								if (<isValid>5__3())
								{
									num2 = 6;
									continue;
								}
								break;
							}
							IL_0198:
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
					<image>5__2 = null;
					<isValid>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<image>5__2 = null;
				<isValid>5__3 = null;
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

		private MemoryCardBriefData _matchRecordInfoItemData;

		private Action<MemoryCardBriefData> _openDetailAction;

		private Action<MemoryCardBriefData> _clickAction;

		private List<MemoryCardStatusData> _memoryCardStatusDatas = new List<MemoryCardStatusData>();

		private PooledUIElementCollection<TeamIconItem> _iconItems;

		public const string GuideCompleteKey_MatchRecordDetailBtn = "MatchRecordList20";

		private bool _isLoading;

		private bool _isSelected;

		private bool _showCommissionOccupy = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private bool _highlightDurabilityNotEnough;

		private static readonly Color DurabilityNotEnoughColor = (Color)(new Color32((byte)(255), (byte)76, (byte)(97), (byte)ExprUtility.Xor((-1274468328), (-1274468121))));

		private int _pictureVersion;

		protected override void Initialize()
		{
			_iconItems = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<TeamIconItem>((UIBase)(this));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordIsCollect>)(new Action<Evt_MatchRecordIsCollect>(UpdateCollectState)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordFixDurablity>)(new Action<Evt_MatchRecordFixDurablity>(UpdateMatchRecordDurablity)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MatchRecordRename>)(new Action<Evt_MatchRecordRename>(UpdateCardName)), (((byte)(0))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
						goto __obf_state_529_default;
			__obf_state_529_2:
				if (_iconItems != null)
				{
					goto __obf_state_529_8;
				}
				return;
			__obf_state_529_8:
				if (((PooledUIElementCollection<TeamIconItem>)(_iconItems)).Count > 0)
				{
					return;
				}
				goto __obf_state_529_6;
			__obf_state_529_3:
				((ETTask)(((MatchRecordInfoItem)(this)).UpdateMemoryCard((MemoryCardBriefData)(_matchRecordInfoItemData)))).Coroutine();
				goto IL_0113;
			__obf_state_529_7:
				if (_memoryCardStatusDatas.Count != 0)
				{
					goto __obf_state_529_1;
				}
				return;
			__obf_state_529_5:
				if (_matchRecordInfoItemData != null)
				{
					goto __obf_state_529_7;
				}
				return;
			__obf_state_529_6:
				if (_isLoading)
				{
					return;
				}
				goto __obf_state_529_5;
			__obf_state_529_9:
				if (!((Behaviour)(((MatchRecordInfoItemBase)(this)).u_ComImg_PictureRawImage)).enabled)
				{
					goto __obf_state_529_3;
				}
				goto IL_0113;
			__obf_state_529_default:
				if (_matchRecordInfoItemData != null)
				{
					goto __obf_state_529_0;
				}
				goto IL_0113;
			__obf_state_529_0:
				if ((UnityEngine.Object)(((MatchRecordInfoItemBase)(this)).u_ComImg_PictureRawImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_529_9;
				}
				goto IL_0113;
			__obf_state_529_1:
				{
					((ETTask)(((MatchRecordInfoItem)(this)).MatchStatusIconsAsync())).Coroutine();
					return;
				}
			IL_0113:
				goto __obf_state_529_2;


		}

		protected override void OnDisable()
		{
			int num = 0;
			PooledUIElementCollection<TeamIconItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 3;
					continue;
				case 1:
					((PooledUIElementCollection<TeamIconItem>)(pooledUIElementCollection)).Clear();
					goto case 2;
				case 3:
					_pictureVersion += ExprUtility.Xor((-2097817526), (-2097817525));
					return;
				}
				PooledUIElementCollection<TeamIconItem> iconItems = _iconItems;
				if (iconItems == null)
				{
					pooledUIElementCollection = iconItems;
					num = 2;
				}
				else
				{
					pooledUIElementCollection = iconItems;
					num = 1;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 0;
			PooledUIElementCollection<TeamIconItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PooledUIElementCollection<TeamIconItem>)(pooledUIElementCollection)).Dispose();
					goto case 3;
				case 3:
					num = 1;
					continue;
				case 1:
					_iconItems = null;
					return;
				}
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MatchRecordIsCollect>)(new Action<Evt_MatchRecordIsCollect>(UpdateCollectState)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MatchRecordFixDurablity>)(new Action<Evt_MatchRecordFixDurablity>(UpdateMatchRecordDurablity)));
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MatchRecordRename>)(new Action<Evt_MatchRecordRename>(UpdateCardName)));
				_openDetailAction = null;
				_clickAction = null;
				_matchRecordInfoItemData = null;
				PooledUIElementCollection<TeamIconItem> iconItems = _iconItems;
				if (iconItems == null)
				{
					pooledUIElementCollection = iconItems;
					num = 3;
				}
				else
				{
					pooledUIElementCollection = iconItems;
					num = 2;
				}
			}
		}

		protected override void OnEventOpenDetailAction()
		{
			int num = 4;
			Action<MemoryCardBriefData> action = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					action(_matchRecordInfoItemData);
					goto case 0;
				default:
					if (_matchRecordInfoItemData != null)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					num = 2;
					break;
				case 1:
				{
					Action<MemoryCardBriefData> openDetailAction = _openDetailAction;
					if (openDetailAction == null)
					{
						action = openDetailAction;
						num = 0;
					}
					else
					{
						action = openDetailAction;
						num = 5;
					}
					break;
				}
				case 3:
					if (!_isLoading)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					MatchRecordInfoItem.FireGuideComplete((string)("MatchRecordList20"));
					return;
				}
			}
		}

		protected override void OnEventClickItemAction()
		{
			int num = 1;
			Action<MemoryCardBriefData> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_matchRecordInfoItemData == null)
					{
						return;
					}
					num = 3;
					break;
				case 2:
				{
					Action<MemoryCardBriefData> clickAction = _clickAction;
					if (clickAction == null)
					{
						action = clickAction;
						num = 0;
					}
					else
					{
						action = clickAction;
						num = 4;
					}
					break;
				}
				case 0:
					return;
				case 3:
					if (!_isLoading)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					action(_matchRecordInfoItemData);
					return;
				}
			}
		}

		public RectTransform GetDetailRectTransform(int cardId, int durability)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((MatchRecordInfoItem)(this)).IsGuideTarget((cardId), (durability)))
					{
						break;
					}
					return null;
				case 0:
					return ((MatchRecordInfoItemBase)(this)).u_ComNode_DetailRectTransform;
				}
				num = 0;
			}
		}

		public RectTransform GetStaminaRectTransform(int cardId, int durability)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((MatchRecordInfoItemBase)(this)).u_ComNode_StaminaRectTransform;
				}
				if (((MatchRecordInfoItem)(this)).IsGuideTarget((cardId), (durability)))
				{
					num = 0;
					continue;
				}
				return null;
			}
		}

		private bool IsGuideTarget(int cardId, int durability)
		{
						goto __obf_state_530_default;
			__obf_state_530_0:
				if (((MemoryCardBriefData)(_matchRecordInfoItemData)).CardID == cardId)
				{
					goto __obf_state_530_2;
				}
				goto IL_0076;
			__obf_state_530_default:
				if (_matchRecordInfoItemData != null)
				{
					goto __obf_state_530_0;
				}
				goto IL_0076;
			__obf_state_530_2:
				return ((((MemoryCardBriefData)(_matchRecordInfoItemData)).Durability > durability) ? 1 : 0) == 0;
			__obf_state_530_3:
				{
					return (byte)(0) != 0;
				}
			IL_0076:
				goto __obf_state_530_3;


		}

		public void SetShowCommissionOccupy(bool show)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_showCommissionOccupy = show;
					if (!show)
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(((MatchRecordInfoItemBase)(this)).u_ComNode_CommissionRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void SetOpenDetailAction(Action<MemoryCardBriefData> action)
		{
			_openDetailAction = action;
		}

		public void SetClickAction(Action<MemoryCardBriefData> action)
		{
			_clickAction = action;
		}

		public void UpdateData(MemoryCardBriefData data, bool select, bool highlightDurabilityNotEnough = false)
		{
			int num = 6;
			MatchRecordInfoItem matchRecordInfoItem2 = default;
			MatchRecordInfoItem matchRecordInfoItem3 = default;
			int num3 = default;
			while (true)
			{
				MatchRecordInfoItem matchRecordInfoItem;
				int num2;
				switch (num)
				{
				case 4:
					((MatchRecordInfoItem)(this)).ApplyDetailContent((MemoryCardBriefData)(_matchRecordInfoItemData));
					goto IL_0139;
				case 0:
					matchRecordInfoItem = matchRecordInfoItem2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0175;
				case 1:
					((MatchRecordInfoItem)(this)).ApplyLoadingPlaceholder();
					goto IL_0139;
				case 2:
					((MatchRecordInfoItemBase)(matchRecordInfoItem3)).ApplyStateCollect((MatchRecordInfoItemBase.ECollect)(num3));
					((MatchRecordInfoItem)(this)).RefreshStaminaDisplay();
					num = (_isLoading ? 1 : 4);
					continue;
				case 5:
					matchRecordInfoItem = matchRecordInfoItem2;
					num2 = 0;
					goto IL_0175;
				case 3:
					{
						((MatchRecordInfoItem)(this)).RefreshCommissionOccupy();
						return;
					}
					IL_0139:
					num = 3;
					continue;
					IL_0175:
					num3 = num2;
					matchRecordInfoItem3 = matchRecordInfoItem;
					num = 2;
					continue;
				}
				_matchRecordInfoItemData = data;
				_isSelected = select;
				_highlightDurabilityNotEnough = highlightDurabilityNotEnough;
				((MatchRecordInfoItem)(this)).SetSelected(((select ? ((byte)1) : ((byte)0))) != 0);
				((Item_CultivationScore)(((MatchRecordInfoItemBase)(this)).u_UIItem_CultivationScore)).SetItemData((((MemoryCardBriefData)(data)).Rating.Score), (string)(Lang.GetText((((MemoryCardBriefData)(data)).Rating.NameTextID), (((byte)(0))) != 0)), (((MemoryCardBriefData)(data)).Rating.Level), (((MemoryCardBriefData)(data)).ScriptID));
				if (((MemoryCardBriefData)(_matchRecordInfoItemData)).IsFavorited != 0)
				{
					matchRecordInfoItem2 = this;
					num = 0;
				}
				else
				{
					matchRecordInfoItem2 = this;
					num = 5;
				}
			}
		}

		private void RefreshStaminaDisplay()
		{
			int num = 3;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			Color color = default;
			while (true)
			{
				int num2;
				TextMeshProUGUI textMeshProUGUI2;
				Color color2;
				switch (num)
				{
				case 0:
				{
					bool flag = (byte)num3 != 0;
					TextMeshProUGUI textMeshProUGUI4 = ((MatchRecordInfoItemBase)(this)).u_ComTxt_NumTextMeshProUGUI;
					if (!flag)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 6;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					break;
				}
				case 7:
					num2 = 0;
					goto IL_0112;
				case 2:
					((TMP_Text)(((MatchRecordInfoItemBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("印象：{0}/{1}"), (((MemoryCardBriefData)(_matchRecordInfoItemData)).Durability), (((MemoryCardBriefData)(_matchRecordInfoItemData)).MaxDurability)));
					num = ((!_highlightDurabilityNotEnough) ? 7 : 5);
					break;
				case 6:
					textMeshProUGUI2 = textMeshProUGUI3;
					color2 = Color.black;
					goto IL_0136;
				case 5:
					num2 = (((CultivationViewUtil.IsMatchRecordDurabilityEnough((MemoryCardBriefData)(_matchRecordInfoItemData)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0112;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					color2 = DurabilityNotEnoughColor;
					goto IL_0136;
				default:
					if (_matchRecordInfoItemData == null)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					{
						((Graphic)(textMeshProUGUI)).color = (color);
						return;
					}
					IL_0136:
					color = color2;
					textMeshProUGUI = textMeshProUGUI2;
					num = 4;
					break;
					IL_0112:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}

		public void ResetAnimationState()
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (1908845755));
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = base.uIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 1;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
			}
		}

		private void RefreshCommissionOccupy()
		{
			int num = 4;
			Scene scene = default;
			ScenarioComponent scenarioComponent = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				object obj;
				switch (num)
				{
				case 7:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012b;
				case 0:
					obj = ((Entity)(scene)).ScenarioComp();
					goto IL_011e;
				case 3:
					num3 = (((ScenarioComponent)(scenarioComponent)).IsMemoryCardInCommission((((MemoryCardBriefData)(_matchRecordInfoItemData)).CardID)) ? 1 : 0);
					goto IL_012b;
				default:
					num = ((!_showCommissionOccupy) ? 1 : 6);
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((MatchRecordInfoItemBase)(this)).u_ComNode_CommissionRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 5:
					scenarioComponent = (ScenarioComponent)obj2;
					num = ((_matchRecordInfoItemData == null || scenarioComponent == null) ? 7 : 3);
					break;
				case 6:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 2;
					}
					else
					{
						scene = clientScene;
						num = 0;
					}
					break;
				}
				case 2:
					obj = null;
					goto IL_011e;
				case 8:
					{
						bool flag = (byte)num2 != 0;
						((GameObject)(((UnityEngine.Component)(((MatchRecordInfoItemBase)(this)).u_ComNode_CommissionRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_012b:
					num2 = num3;
					num = 8;
					break;
					IL_011e:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		public void SetLoading(bool isLoading)
		{
			_isLoading = isLoading;
		}

		private void ApplyLoadingPlaceholder()
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI3 = default;
			string text2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "...";
					goto IL_00e6;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = text2;
					goto IL_00e6;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((ETTask)(((MatchRecordInfoItem)(this)).UpdateMemoryCard((MemoryCardBriefData)(_matchRecordInfoItemData)))).Coroutine();
						return;
					}
					IL_00e6:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					continue;
				}
				((MatchRecordInfoItemBase)(this)).ApplyStateIconshow((MatchRecordInfoItemBase.EIconshow)(ExprUtility.Xor((-2097817526), (-2097817525))));
				((TMP_Text)(((MatchRecordInfoItemBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI)).text = (string)(string.Empty);
				((TMP_Text)(((MatchRecordInfoItemBase)(this)).u_ComTxt_NameTextMeshProUGUI_1)).text = (string)(CultivationViewUtil.GetMemoryCardLeaderName((MemoryCardBriefData)(_matchRecordInfoItemData)));
				((MatchRecordInfoItem)(this)).ClearTeamIcon();
				text2 = CultivationViewUtil.GetScriptName((((MemoryCardBriefData)(_matchRecordInfoItemData)).ScriptID));
				TextMeshProUGUI textMeshProUGUI4 = ((MatchRecordInfoItemBase)(this)).u_ComTxt_NameTextMeshProUGUI;
				if (!string.IsNullOrEmpty(text2))
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 2;
				}
			}
		}

		private void ApplyDetailContent(MemoryCardBriefData cardInfo)
		{
			int num = 8;
			TextMeshProUGUI textMeshProUGUI5 = default;
			string text4 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj3 = default;
			object obj2 = default;
			(string, string) tuple2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				string text2;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				string text3;
				switch (num)
				{
				case 3:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = ZString.Format((string)("{0}{1}"), (string)(text4.Substring(ExprUtility.Multiply((-1691519837), (0)), 8)), (string)("..."));
					goto IL_024e;
				case 6:
					textMeshProUGUI4 = textMeshProUGUI5;
					text2 = text4;
					goto IL_024e;
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_026c;
				case 4:
				{
					text4 = (string)obj3;
					TextMeshProUGUI textMeshProUGUI6 = ((MatchRecordInfoItemBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (text4.Length <= 8)
					{
						textMeshProUGUI5 = textMeshProUGUI6;
						num = 6;
					}
					else
					{
						textMeshProUGUI5 = textMeshProUGUI6;
						num = 3;
					}
					break;
				}
				case 7:
					text3 = ZString.Format((string)("{0}-{1}"), (string)(CultivationViewUtil.GetScriptName((((MemoryCardBriefData)(cardInfo)).ScriptID))), (string)(Lang.GetText((((MemoryCardBriefData)(cardInfo)).ResultName), (((byte)(0))) != 0)));
					goto IL_0228;
				case 10:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj2);
					((MatchRecordInfoItem)(this)).ClearTeamIcon();
					if (!string.IsNullOrEmpty(tuple2.Item2))
					{
						num = 5;
						break;
					}
					goto IL_00a4;
				default:
					((MatchRecordInfoItem)(this)).UpdateStatuses((MemoryCardBriefData)(cardInfo));
					tuple2 = CultivationUtil.GetTeamNameConfig((((MemoryCardBriefData)(cardInfo)).TeamID));
					num = ((!string.IsNullOrEmpty(((MemoryCardBriefData)(cardInfo)).CustomName)) ? 9 : 7);
					break;
				case 5:
					((ETTask)(((Image)(((MatchRecordInfoItemBase)(this)).u_ComIcon_TeamImage)).SetImageSpriteByIconStr((string)(tuple2.Item2), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_00a4;
				case 9:
					text3 = ((MemoryCardBriefData)(cardInfo)).CustomName;
					goto IL_0228;
				case 2:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					((TMP_Text)(((MatchRecordInfoItemBase)(this)).u_ComTxt_NameTextMeshProUGUI_1)).text = (string)(CultivationViewUtil.GetMemoryCardLeaderName((MemoryCardBriefData)(cardInfo)));
					textMeshProUGUI2 = ((MatchRecordInfoItemBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI;
					(text, _) = tuple2;
					if (text == null)
					{
						obj2 = text;
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 0;
						break;
					}
					goto IL_026c;
				case 1:
					{
						((ETTask)(((MatchRecordInfoItem)(this)).UpdateMemoryCard((MemoryCardBriefData)(cardInfo)))).Coroutine();
						return;
					}
					IL_024e:
					obj = text2;
					textMeshProUGUI = textMeshProUGUI4;
					num = 2;
					break;
					IL_026c:
					obj2 = text;
					textMeshProUGUI3 = textMeshProUGUI2;
					num = 10;
					break;
					IL_00a4:
					num = 1;
					break;
					IL_0228:
					obj3 = text3;
					num = 4;
					break;
				}
			}
		}

		private void ClearTeamIcon()
		{
			((Image)(((MatchRecordInfoItemBase)(this)).u_ComIcon_TeamImage)).sprite = (Sprite)(null);
			((Behaviour)(((MatchRecordInfoItemBase)(this)).u_ComIcon_TeamImage)).enabled = (((byte)(0))) != 0;
		}

		public void SetSelected(bool selected)
		{
			int num = 2;
			MatchRecordInfoItem matchRecordInfoItem3 = default;
			MatchRecordInfoItem matchRecordInfoItem = default;
			int num2 = default;
			while (true)
			{
				MatchRecordInfoItem matchRecordInfoItem2;
				int num3;
				switch (num)
				{
				case 1:
					matchRecordInfoItem2 = matchRecordInfoItem3;
					num3 = 0;
					goto IL_005a;
				case 3:
					matchRecordInfoItem2 = matchRecordInfoItem3;
					num3 = 1;
					goto IL_005a;
				case 0:
					{
						((MatchRecordInfoItemBase)(matchRecordInfoItem)).ApplyStateSelect((MatchRecordInfoItemBase.ESelect)(num2));
						return;
					}
					IL_005a:
					num2 = num3;
					matchRecordInfoItem = matchRecordInfoItem2;
					num = 0;
					continue;
				}
				if (!selected)
				{
					matchRecordInfoItem3 = this;
					num = 1;
				}
				else
				{
					matchRecordInfoItem3 = this;
					num = 3;
				}
			}
		}

		private static void FireGuideComplete(string key)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = key
			}));
		}

		[AsyncStateMachine(typeof(<UpdateMemoryCard>d__35))]
		private unsafe ETTask UpdateMemoryCard(MemoryCardBriefData cardInfo)
		{
			<UpdateMemoryCard>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cardInfo = cardInfo;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateStatuses(MemoryCardBriefData cardInfo)
		{
			int num = 5;
			MatchRecordInfoItem matchRecordInfoItem4 = default;
			MatchRecordInfoItem matchRecordInfoItem3 = default;
			List<MemoryCardStatusData> memoryCardStatusDatas = default;
			MatchRecordInfoItem matchRecordInfoItem = default;
			int num2 = default;
			while (true)
			{
				MatchRecordInfoItem matchRecordInfoItem5;
				int num3;
				MatchRecordInfoItem matchRecordInfoItem2;
				List<MemoryCardStatusData> list;
				switch (num)
				{
				case 0:
					matchRecordInfoItem5 = matchRecordInfoItem4;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ce;
				case 4:
					matchRecordInfoItem2 = matchRecordInfoItem3;
					list = new List<MemoryCardStatusData>();
					goto IL_00a9;
				case 2:
					matchRecordInfoItem5 = matchRecordInfoItem4;
					num3 = 1;
					goto IL_00ce;
				case 1:
					matchRecordInfoItem3._memoryCardStatusDatas = memoryCardStatusDatas;
					if (_memoryCardStatusDatas.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						matchRecordInfoItem4 = this;
						num = 2;
					}
					else
					{
						matchRecordInfoItem4 = this;
						num = 0;
					}
					break;
				default:
					matchRecordInfoItem2 = this;
					list = ((MemoryCardBriefData)(cardInfo)).Statuses;
					if (list == null)
					{
						memoryCardStatusDatas = list;
						matchRecordInfoItem3 = matchRecordInfoItem2;
						num = 4;
						break;
					}
					goto IL_00a9;
				case 3:
					{
						((MatchRecordInfoItemBase)(matchRecordInfoItem)).ApplyStateIconshow((MatchRecordInfoItemBase.EIconshow)(num2));
						((ETTask)(((MatchRecordInfoItem)(this)).MatchStatusIconsAsync())).Coroutine();
						return;
					}
					IL_00a9:
					memoryCardStatusDatas = list;
					matchRecordInfoItem3 = matchRecordInfoItem2;
					num = 1;
					break;
					IL_00ce:
					num2 = num3;
					matchRecordInfoItem = matchRecordInfoItem5;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<MatchStatusIconsAsync>d__37))]
		private unsafe ETTask MatchStatusIconsAsync()
		{
			<MatchStatusIconsAsync>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void UpdateCollectState(Evt_MatchRecordIsCollect evt)
		{
			int num = 1;
			MatchRecordInfoItem matchRecordInfoItem3 = default;
			MatchRecordInfoItem matchRecordInfoItem = default;
			int num2 = default;
			while (true)
			{
				MatchRecordInfoItem matchRecordInfoItem2;
				int num3;
				switch (num)
				{
				case 5:
					matchRecordInfoItem2 = matchRecordInfoItem3;
					num3 = 1;
					goto IL_00b0;
				case 3:
					matchRecordInfoItem2 = matchRecordInfoItem3;
					num3 = 0;
					goto IL_00b0;
				case 2:
					if (evt.CardId == ((MemoryCardBriefData)(_matchRecordInfoItemData)).CardID)
					{
						num = 0;
						break;
					}
					return;
				case 4:
					((MatchRecordInfoItemBase)(matchRecordInfoItem)).ApplyStateCollect((MatchRecordInfoItemBase.ECollect)(num2));
					return;
				case 0:
					if (!evt.IsCollect)
					{
						matchRecordInfoItem3 = this;
						num = 3;
					}
					else
					{
						matchRecordInfoItem3 = this;
						num = 5;
					}
					break;
				default:
					{
						if (_matchRecordInfoItemData == null)
						{
							return;
						}
						num = 2;
						break;
					}
					IL_00b0:
					num2 = num3;
					matchRecordInfoItem = matchRecordInfoItem2;
					num = 4;
					break;
				}
			}
		}

		public void UpdateCardName(Evt_MatchRecordRename evt)
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				switch (num)
				{
				default:
					if (_matchRecordInfoItemData == null)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					if (evt.CardId == ((MemoryCardBriefData)(_matchRecordInfoItemData)).CardID)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = ZString.Format((string)("{0}{1}"), (string)(evt.CardName.Substring(ExprUtility.Multiply((-1691519837), (0)), 8)), (string)("..."));
					break;
				case 0:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = evt.CardName;
					break;
				case 2:
				{
					TextMeshProUGUI textMeshProUGUI2 = ((MatchRecordInfoItemBase)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (evt.CardName.Length <= 8)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 0;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 5;
					}
					continue;
				}
				case 3:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					return;
				}
				obj = text;
				textMeshProUGUI = textMeshProUGUI4;
				num = 3;
			}
		}

		private void UpdateMatchRecordDurablity(Evt_MatchRecordFixDurablity evt)
		{
						goto __obf_state_531_default;
			__obf_state_531_1:
				if (((MemoryCardBriefData)(_matchRecordInfoItemData)).CardID == evt.CardId)
				{
					goto __obf_state_531_0;
				}
				return;
			__obf_state_531_default:
				if (_matchRecordInfoItemData == null)
				{
					return;
				}
				goto __obf_state_531_1;
			__obf_state_531_0:
				((MemoryCardBriefData)(_matchRecordInfoItemData)).Durability = (evt.Durablity);
				((MatchRecordInfoItem)(this)).RefreshStaminaDisplay();
				return;


		}
	}
}
