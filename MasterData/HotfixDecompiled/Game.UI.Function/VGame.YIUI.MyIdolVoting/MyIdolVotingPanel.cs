namespace VGame.YIUI.MyIdolVoting
{
	[PanelEvent]
	public sealed class MyIdolVotingPanel : MyIdolVotingPanelBase, IYIUIOpen<FollowIdolData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MyIdolVotingPanel <>4__this;

			public FollowIdolData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MyIdolVotingPanel myIdolVotingPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								myIdolVotingPanel._followIdolData = data;
								((MyIdolVotingPanel)(myIdolVotingPanel)).SetVotingInfo();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0050:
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

		private FollowIdolData _followIdolData;

		private List<int> _dataList = new List<int>();

		private YIUISnapLoopScroll<int, MyIdolSlogan> _loopScroll;

		private MyIdolComponent _myIdolComponent;

		private PlayerComponent _playerComponent;

		private int _curTagId;

		private long _curItemCount;

		private string _itemName = "心意票";

		private int _selectedSloganIndex = -1;

		protected override void Initialize()
		{
			_myIdolComponent = ((Entity)(YIUIComponent.Instance)).MyIdolComp();
			_playerComponent = ((Entity)(YIUIComponent.Instance)).PlayerComp();
			_loopScroll = new YIUISnapLoopScroll<int, MyIdolSlogan>(((MyIdolVotingPanelBase)(this)).u_ComSloganListSnapLoopVerticalScrollRect, ItemRenderer);
			((YIUISnapLoopScroll<int, MyIdolSlogan>)(_loopScroll)).SetOnFocusChanged((YIUISnapLoopScroll<int, MyIdolSlogan>.FocusChanged)(new YIUISnapLoopScroll<int, MyIdolSlogan>.FocusChanged(OnSloganFocusChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_MyIdolSendLetter>)(new Action<Evt_MyIdolSendLetter>(UpdateRemainTicket)), (((byte)(0))) != 0);
			((TMP_Text)(((MyIdolVotingPanelBase)(this)).u_ComVotingTitleTextMeshProUGUI)).text = (string)(Lang.GetText((803018), (((byte)(0))) != 0));
			((TMP_Text)(((MyIdolVotingPanelBase)(this)).u_ComTxt_TipsTitleTextMeshProUGUI)).text = (string)(Lang.GetText((803019), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((TMP_Text)(((MyIdolVotingPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(Lang.GetText((803020), (((byte)(0))) != 0));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			int num = 1;
			SnapScrollController snapScrollController2 = default;
			SnapScrollController snapScrollController3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = 2;
					break;
				case 4:
					((SnapScrollController)(snapScrollController2)).CancelSnap();
					goto case 6;
				case 0:
					((SnapScrollController)(snapScrollController3)).CancelDrive();
					goto case 5;
				case 2:
				{
					SnapScrollController snapScrollController4 = ((YIUISnapLoopScroll<int, MyIdolSlogan>)(_loopScroll)).Controller;
					if (snapScrollController4 == null)
					{
						snapScrollController3 = snapScrollController4;
						num = 5;
					}
					else
					{
						snapScrollController3 = snapScrollController4;
						num = 0;
					}
					break;
				}
				default:
				{
					SnapScrollController snapScrollController = ((YIUISnapLoopScroll<int, MyIdolSlogan>)(_loopScroll)).Controller;
					if (snapScrollController == null)
					{
						snapScrollController2 = snapScrollController;
						num = 6;
					}
					else
					{
						snapScrollController2 = snapScrollController;
						num = 4;
					}
					break;
				}
				case 5:
					num = 3;
					break;
				case 3:
					((YIUILoopScroll<int, MyIdolSlogan>)(((YIUISnapLoopScroll<int, MyIdolSlogan>)(_loopScroll)).List)).StopMovement();
					((YIUISnapLoopScroll<int, MyIdolSlogan>)(_loopScroll)).ClearCells();
					_selectedSloganIndex = -1;
					return;
				}
			}
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_MyIdolSendLetter>)(new Action<Evt_MyIdolSendLetter>(UpdateRemainTicket)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(FollowIdolData data)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickCloseAction()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}

		private void SetVotingInfo()
		{
			CItemConf cItemConf = default;
						goto __obf_state_504_default;
			__obf_state_504_0:
				_itemName = ((CItemConf)(cItemConf)).Name;
				goto IL_018d;
			__obf_state_504_default:
				{
					_dataList.Clear();
					List<int> collection = ((CStreamerLetterTag)(((TbStreamerLetterTag)(((Tables)(CfgManager.tables)).TbStreamerLetterTag)).Get((cfg.ip_character.IPCharacterEnum)((int)_followIdolData.CharacterIP)))).LetterTagIDList;
					_dataList.AddRange(collection);
					((YIUISnapLoopScroll<int, MyIdolSlogan>)(_loopScroll)).SetDataRefresh((IList<int>)(_dataList), (0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((YIUILoopScroll<int, MyIdolSlogan>)(((YIUISnapLoopScroll<int, MyIdolSlogan>)(_loopScroll)).List)).RefillCells((ExprUtility.Multiply((-1691519837), (0))), (1913848805));
					((Item_Currency)(((MyIdolVotingPanelBase)(this)).u_UIItem_Currency)).SetInfo((1002000002), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (Action<int>)(null));
					_curItemCount = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemCountByItemID((1002000002));
					((Item_Currency)(((MyIdolVotingPanelBase)(this)).u_UIItem_Currency)).UpdateCount((_curItemCount));
					cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((1002000002));
					if (cItemConf != null)
					{
						goto __obf_state_504_0;
					}
					goto IL_018d;
				}
			__obf_state_504_1:
				{
					((MyIdolVotingPanel)(this)).RefeshVotingNumInfo();
					((MyIdolVotingPanel)(this)).RefreshVotingItem();
					((MyIdolVotingPanel)(this)).RefreshPlayerLevelAndExp();
					((ETTask)(((YIUILoopScroll<int, MyIdolSlogan>)(((YIUISnapLoopScroll<int, MyIdolSlogan>)(_loopScroll)).List)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).Coroutine();
					return;
				}
			IL_018d:
				goto __obf_state_504_1;


		}

		private void ItemRenderer(int index, int tagId, MyIdolSlogan item, bool select)
		{
			if (item != null)
			{
				switch (0)
				{
				}
				((MyIdolSlogan)(item)).SetData((tagId));
			}
		}

		private void OnSloganFocusChanged(int realIndex, int data, MyIdolSlogan item)
		{
						goto __obf_state_505_default;
			__obf_state_505_1:
				if (realIndex < _dataList.Count)
				{
					goto __obf_state_505_2;
				}
				return;
			__obf_state_505_default:
				if (realIndex >= 0)
				{
					goto __obf_state_505_1;
				}
				return;
			__obf_state_505_2:
				_curTagId = ((MyIdolSlogan)(item)).GetTagId();
				return;


		}

		private void RefreshVotingItem()
		{
			List<int> list = default;
			int num2 = default;
						goto __obf_state_506_default;
			__obf_state_506_default:
				list = ((TbMyIdolConst)(((Tables)(CfgManager.tables)).TbMyIdolConst)).OptLetterNum;
				num2 = 0;
				goto IL_0057;
			__obf_state_506_2:
				((MyIdolVotingItem)(((MyIdolVotingPanelBase)(this)).MyIdolVotingItemList[num2])).SetVotingInfo((list[num2]), (Action<int>)(new Action<int>(ClickConfirmVoting)));
				num2 += 1;
				goto IL_0057;
			__obf_state_506_0:
				{
					if (num2 < list.Count)
					{
						goto __obf_state_506_2;
					}
					return;
				}
			IL_0057:
				goto __obf_state_506_0;


		}

		private void RefreshPlayerLevelAndExp()
		{
			int num = ((PlayerComponent)(_playerComponent)).GetAccountLevel();
			var (num2, num3) = ((PlayerComponent)(_playerComponent)).GetAccountExp();
			((TMP_Text)(((MyIdolVotingPanelBase)(this)).u_ComTxt_LevelTextMeshProUGUI)).text = (string)(ZString.Format((string)("Lv.{0}"), (num)));
			((UnityEngine.UI.Slider)(((MyIdolVotingPanelBase)(this)).u_ComSliderSlider)).value = (ExprUtility.Divide((num2), (num3)));
			((TMP_Text)(((MyIdolVotingPanelBase)(this)).u_ComTxt_ExperienceTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (num2), (num3)));
		}

		private void RefeshVotingNumInfo()
		{
			_curItemCount = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemCountByItemID((1002000002));
			((Item_Currency)(((MyIdolVotingPanelBase)(this)).u_UIItem_Currency)).UpdateCount((_curItemCount));
		}

		private void UpdateRemainTicket(Evt_MyIdolSendLetter evt)
		{
			((MyIdolVotingPanel)(this)).RefeshVotingNumInfo();
			((MyIdolVotingPanel)(this)).RefreshPlayerLevelAndExp();
			((MyIdolVotingPanel)(this)).UpdateVotingItemStatus();
		}

		private void UpdateVotingItemStatus()
		{
			switch (0)
			{
			default:
			{
				List<MyIdolVotingItem>.Enumerator enumerator = ((MyIdolVotingPanelBase)(this)).MyIdolVotingItemList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((MyIdolVotingItem)(enumerator.Current)).SetVotingStatus((_curItemCount));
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
			}
			}
		}

		private void ClickConfirmVoting(int num)
		{
						goto __obf_state_507_default;
			__obf_state_507_1:
				{
					string text = ZString.Format((string)("{0}不足"), (string)(_itemName));
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((466464617));
					UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_507_default:
				if (_curItemCount > 0)
				{
					goto __obf_state_507_0;
				}
				goto IL_00b0;
			__obf_state_507_0:
				if (_curItemCount < num)
				{
					goto IL_00b0;
				}
				goto __obf_state_507_3;
			__obf_state_507_3:
				{
					((ETTask<bool>)(((MyIdolNetworkComponent)(((MyIdolComponent)(_myIdolComponent)).NetworkComp())).RequestMyIdolSendLetter((cfg.ip_character.IPCharacterEnum)((int)_followIdolData.CharacterIP), (_curTagId), (num)))).Coroutine();
					return;
				}
			IL_00b0:
				goto __obf_state_507_1;


		}
	}
}
