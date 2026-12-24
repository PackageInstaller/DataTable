namespace VGame.YIUI
{
	public static class Item_TeamMemberSystem
	{
		public class Item_TeamMemberAwakeSystem : AwakeSystem<Item_TeamMember>
		{
			protected override void Awake(Item_TeamMember self)
			{
			}
		}

		public class Item_TeamMemberDestroySystem : DestroySystem<Item_TeamMember>
		{
			protected override void Destroy(Item_TeamMember self)
			{
				UIViewContainer<Item_TeamMember, TeamMemberItem>.Remove((Item_TeamMember)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TryStartBubble>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CBattleBubbleDialogue bbd;

			public Item_TeamMember self;

			public TeamEditorPanel parent;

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
						4 => 3, 
						3 => 17, 
						2 => 10, 
						1 => 22, 
						0 => 11, 
						_ => 2, 
					};
					ETTask eTTask = default;
					while (true)
					{
						bool flag;
						switch (num2)
						{
						case 20:
							((ETTask)(eTTask)).GetResult();
							if (((Item_TeamMember)(self)).GetView() == null)
							{
								goto end_IL_0030;
							}
							num2 = 16;
							break;
						case 14:
							eTTask = ((ETTask)(((Animator)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTeamMemberItemAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Chat_Show"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								break;
							}
							goto IL_09bf;
						case 6:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Dispatch((new Evt_BattleBubbleFinish
							{
								BubbleId = ((CBattleBubbleDialogue)(bbd)).ID
							}));
							goto end_IL_0030;
						case 23:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							flag = ((Item_TeamMember)(self)).GetConfigId() == ((CBattleBubbleDialogue)(bbd)).TargetValue;
							goto IL_0571;
						case 26:
							((ETTask)(eTTask)).GetResult();
							if (((CBattleBubbleDialogue)(bbd)).DelayTime > 0)
							{
								num2 = 15;
								break;
							}
							goto IL_0702;
						case 8:
							((ETTask)(eTTask)).GetResult();
							((Behaviour)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTeamMemberItemAnimator)).enabled = (((byte)(0))) != 0;
							if (parent.gameSndInstance != 0L)
							{
								num2 = 25;
								break;
							}
							goto IL_093e;
						case 12:
							parent.bInStroy |= ((CBattleBubbleDialogue)(bbd)).NotInterrupted;
							((TMP_Text)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTxt_ChatTextMeshProUGUI)).SetText((string)(Lang.GetText((((CBattleBubbleDialogue)(bbd)).Text), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							if (((Item_TeamMember)(self)).GetView() == null)
							{
								goto end_IL_0030;
							}
							num2 = 27;
							break;
						case 5:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 22:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_09bf;
						case 25:
							((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((parent.gameSndInstance), (((byte)(1))) != 0);
							parent.gameSndInstance = (ulong)(0);
							goto IL_093e;
						case 30:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							flag = self.oldIdx == ((CBattleBubbleDialogue)(bbd)).TargetValue;
							goto IL_0571;
						case 21:
							((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((parent.gameSndInstance), (((byte)(1))) != 0);
							parent.gameSndInstance = (ulong)ExprUtility.Multiply((-1691519837), (0));
							goto IL_07fb;
						case 19:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 29:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 24:
							if (parent.gameSndInstance != 0L)
							{
								num2 = 21;
								break;
							}
							goto IL_07fb;
						case 15:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply((((CBattleBubbleDialogue)(bbd)).DelayTime), (ExprUtility.Multiply((654786763), (-1431824712))))), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								break;
							}
							goto IL_01c8;
						case 9:
							parent.gameSndInstance = ((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoice((string)(((CBattleBubbleDialogue)(bbd)).WwiseID), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null));
							goto IL_0693;
						case 1:
							flag = ((Item_TeamMember)(self)).GetIpId() == ((CBattleBubbleDialogue)(bbd)).TargetValue;
							goto IL_0571;
						case 4:
							if (!string.IsNullOrWhiteSpace(((CBattleBubbleDialogue)(bbd)).WwiseID))
							{
								num2 = 9;
								break;
							}
							goto IL_0693;
						case 27:
							((Behaviour)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTeamMemberItemAnimator)).enabled = (((byte)(1))) != 0;
							eTTask = ((ETTask)(((Animator)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTeamMemberItemAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Button_CaiCaiZiSpecial_Show"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 29;
								break;
							}
							goto IL_0626;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e9;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c8;
						case 28:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((Mathf.CeilToInt((((CBattleBubbleDialogue)(bbd)).Time * (1000)))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_0220;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0220;
						case 16:
							eTTask = ((ETTask)(((Animator)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTeamMemberItemAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_Chat_Hide"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 30;
								break;
							}
							goto IL_00e9;
						case 13:
							((ETTask)(eTTask)).GetResult();
							if (((Item_TeamMember)(self)).GetView() != null)
							{
								num2 = 14;
								break;
							}
							goto end_IL_0030;
						case 18:
							((ETTask)(eTTask)).GetResult();
							goto IL_0702;
						default:
						{
							flag = (byte)(0) != 0;
							battleTarget battleTarget2 = ((CBattleBubbleDialogue)(bbd)).Target;
							switch (battleTarget2 - (1))
							{
							case battleTarget.FixedIpid:
								num2 = 7;
								goto end_IL_0032;
							case battleTarget.FixedVtype:
								num2 = 1;
								goto end_IL_0032;
							case (battleTarget)0:
								num2 = 0;
								goto end_IL_0032;
							}
							goto IL_0571;
						}
						case 11:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0626;
							}
							IL_0702:
							num2 = 24;
							break;
							IL_0220:
							num2 = 20;
							break;
							IL_00e9:
							num2 = 8;
							break;
							IL_0626:
							num2 = 13;
							break;
							IL_0571:
							if (flag)
							{
								num2 = 12;
								break;
							}
							goto end_IL_0030;
							IL_0693:
							num2 = 28;
							break;
							IL_09bf:
							num2 = 26;
							break;
							IL_01c8:
							num2 = 18;
							break;
							IL_07fb:
							num2 = 4;
							break;
							IL_093e:
							num2 = 6;
							break;
							end_IL_0032:
							break;
						}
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

		public static TeamMemberItem GetView(this Item_TeamMember self)
		{
			return UIViewContainer<Item_TeamMember, TeamMemberItem>.GetView((Item_TeamMember)(self));
		}

		public unsafe static void SetData(this Item_TeamMember self, int teamId, int logicId, RectTransform viewPort, Item_TeamMemberSlot parent)
		{
			BattleWorldUnit battleWorldUnit = default;
						goto __obf_state_95_default;
			__obf_state_95_default:
				self.parent = parent;
				self.teamId = teamId;
				self.logicId = logicId;
				self.oldIdx = -1;
				if (Item_TeamMemberSystem.TryUnit((Item_TeamMember)(self), out battleWorldUnit))
				{
					goto __obf_state_95_0;
				}
				goto IL_0026;
			__obf_state_95_0:
				self.oldIdx = battleWorldUnit.MemberIndex;
				goto IL_0026;
			__obf_state_95_1:
				((UnityEvent<DragItem>)(((DragItemSlot)(self.item.curSlot)).OnItemMoveInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnItemMoveInRange)));
				((UnityEvent<DragItem>)(((DragItemSlot)(self.item.curSlot)).OnItemReleaseInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnItemReleaseInRange)));
				((UnityEvent<DragItem>)(((DragItemSlot)(self.item.curSlot)).OnItemLeaveRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnItemLeaveRange)));
				return;
			__obf_state_95_3:
				{
					self.item = ((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTeamMemberItemDragItem;
					((Item_TeamMember)(self)).FreshAllData();
					self.item.DrageArea = viewPort;
					self.item.extraObj = self;
					((UnityEventBase)(((DragItemSlot)(self.item.curSlot)).OnSlotFresh)).RemoveAllListeners();
					((UnityEventBase)(((DragItemSlot)(self.item.curSlot)).OnItemMoveInRange)).RemoveAllListeners();
					((UnityEventBase)(((DragItemSlot)(self.item.curSlot)).OnItemLeaveRange)).RemoveAllListeners();
					((UnityEventBase)(((DragItemSlot)(self.item.curSlot)).OnItemReleaseInRange)).RemoveAllListeners();
					((UnityEngine.Events.UnityEvent)(((DragItemSlot)(self.item.curSlot)).OnSlotFresh)).AddListener((UnityAction)(new UnityAction(self.UpdateOnStage)));
					((UnityEventBase)(((DragItem)(self.item)).OnPointDown)).RemoveAllListeners();
					((UnityEvent<DragItem>)(((DragItem)(self.item)).OnPointDown)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnPointDown)));
					((Behaviour)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTeamMemberItemAnimator)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					if (self.item.bCanDrag)
					{
						goto __obf_state_95_1;
					}
					return;
				}
			IL_0026:
				goto __obf_state_95_3;


		}

		public static void OnItemReleaseInRange(this Item_TeamMember self, DragItem item)
		{
			Item_TeamMember item_TeamMember = default;
			int num3 = default;
			int num2 = default;
						goto __obf_state_96_default;
			__obf_state_96_0:
				if (Item_TeamMemberSystem.CanChangeIdx((Item_TeamMember)(item_TeamMember)))
				{
					goto IL_0039;
				}
				goto IL_0041;
			__obf_state_96_2:
				((Transform)(((UnityEngine.Component)(item.curSlot)).transform)).SetSiblingIndex((num3));
				((Transform)(((UnityEngine.Component)(self.item.curSlot)).transform)).SetSiblingIndex((num2));
				((Item_TeamMember)(self)).UpdateOnStage();
				((Item_TeamMember)(item_TeamMember)).UpdateOnStage();
				goto IL_0041;
			__obf_state_96_default:
				num2 = ((Transform)(((UnityEngine.Component)(item.curSlot)).transform)).GetSiblingIndex();
				num3 = ((Transform)(((UnityEngine.Component)(self.item.curSlot)).transform)).GetSiblingIndex();
				item_TeamMember = item.extraObj as Item_TeamMember;
				if (item_TeamMember == null)
				{
					goto IL_0041;
				}
				if (num2 == 0)
				{
					goto __obf_state_96_1;
				}
				goto IL_0118;
			__obf_state_96_1:
				if (!Item_TeamMemberSystem.CanChangeIdx((Item_TeamMember)(self)))
				{
					goto IL_0041;
				}
				goto IL_0118;
			__obf_state_96_4:
				{
					((GameObject)(((UnityEngine.Component)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComW_InactiveCoverImage)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
			IL_0039:
				goto __obf_state_96_2;
			IL_0118:
				if (num3 == 0)
				{
					goto __obf_state_96_0;
				}
				goto IL_0039;
			IL_0041:
				goto __obf_state_96_4;


		}

		public static void OnItemMoveInRange(this Item_TeamMember self, DragItem item)
		{
			int num3 = default;
			int num2 = default;
			Item_TeamMember item_TeamMember = default;
						goto __obf_state_97_default;
			__obf_state_97_4:
				((Transform)(((UnityEngine.Component)(item.curSlot)).transform)).SetSiblingIndex((num3));
				((Transform)(((UnityEngine.Component)(self.item.curSlot)).transform)).SetSiblingIndex((num2));
				((Item_TeamMember)(self)).UpdateOnStage();
				((Item_TeamMember)(item_TeamMember)).UpdateOnStage();
				return;
			__obf_state_97_0:
				if (!Item_TeamMemberSystem.CanChangeIdx((Item_TeamMember)(item_TeamMember)))
				{
					goto IL_0107;
				}
				goto IL_011d;
			__obf_state_97_1:
				if (Item_TeamMemberSystem.CanChangeIdx((Item_TeamMember)(self)))
				{
					goto IL_0091;
				}
				goto IL_0107;
			__obf_state_97_default:
				num2 = ((Transform)(((UnityEngine.Component)(item.curSlot)).transform)).GetSiblingIndex();
				num3 = ((Transform)(((UnityEngine.Component)(self.item.curSlot)).transform)).GetSiblingIndex();
				item_TeamMember = item.extraObj as Item_TeamMember;
				if (item_TeamMember != null)
				{
					if (num2 == 0)
					{
						goto __obf_state_97_1;
					}
					goto IL_0091;
				}
				goto IL_0107;
			__obf_state_97_2:
				{
					((GameObject)(((UnityEngine.Component)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComW_InactiveCoverImage)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
			IL_011d:
				goto __obf_state_97_4;
			IL_0107:
				goto __obf_state_97_2;
			IL_0091:
				if (num3 == 0)
				{
					goto __obf_state_97_0;
				}
				goto IL_011d;


		}

		public static void OnItemLeaveRange(this Item_TeamMember self, DragItem item)
		{
			((GameObject)(((UnityEngine.Component)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComW_InactiveCoverImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public static void OnPointDown(this Item_TeamMember self, DragItem item)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30078), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			UIDOTweenEx uIDOTweenEx = ((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTeamMemberItemUIDOTweenEx;
			((GameObject)(((UnityEngine.Component)(((TeamMemberSlotItemBase)(((Item_TeamMemberSlot)(self.parent)).GetView())).u_ComRT_BackUpRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)("OnPress"), (943836882), (1913848805));
		}

		public unsafe static void UpdateOnStage(this Item_TeamMember self)
		{
			int num = 6;
			int num5 = default;
			float num4 = default;
			BattleWorldUnit battleWorldUnit = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num = ((num5 == 0) ? 8 : 1);
					break;
				case 0:
					num4 = ((FP*)((nint)(&battleWorldUnit.ManaPercent)))->AsFloat();
					goto IL_014f;
				case 1:
					((Transform)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComIdxScaleRectTransform)).SetLocalScale((1852678144), (1852678144), (1908845755));
					((GameObject)(((UnityEngine.Component)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComPnl_ManaRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((Image)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComPic_ManaValueImage)).fillAmount = (num4);
					goto IL_00e1;
				case 5:
				{
					int num6 = ((Transform)(((UnityEngine.Component)(self.item.curSlot)).transform)).GetSiblingIndex();
					((GameObject)(((UnityEngine.Component)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComPnl_CountValueRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					if (num4 >= 1908845755)
					{
						num3 = num6;
						num = 3;
					}
					else
					{
						num3 = num6;
						num = 4;
					}
					break;
				}
				case 3:
					num2 = num3;
					((TMP_Text)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTxt_ValueTextMeshProUGUI)).SetText((string)("1"), (((byte)(1))) != 0);
					goto IL_030e;
				case 8:
					((Transform)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComIdxScaleRectTransform)).SetLocalScale((1908845755), (1908845755), (1908845755));
					((GameObject)(((UnityEngine.Component)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComPnl_ManaRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_00e1;
				default:
				{
					self.item.bCanDrag = (byte)(1) != 0;
					bool flag = Item_TeamMemberSystem.IsMain((Item_TeamMember)(self));
					((GameObject)(((UnityEngine.Component)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComW_BGImage)).gameObject)).SetActive(((((flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComW_OnStageBGImage)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num4 = 1913848805;
					if (Item_TeamMemberSystem.TryUnit((Item_TeamMember)(self), out battleWorldUnit))
					{
						num = 0;
						break;
					}
					goto IL_014f;
				}
				case 4:
					num2 = num3;
					((TMP_Text)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTxt_ValueTextMeshProUGUI)).SetText((string)("0"), (((byte)(1))) != 0);
					goto IL_030e;
				case 7:
					{
						((Item_TeamMemberSlot)(self.parent)).UpdateScale((((Transform)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComIdxScaleRectTransform)).localScale));
						return;
					}
					IL_030e:
					num5 = num2;
					num = 2;
					break;
					IL_014f:
					num = 5;
					break;
					IL_00e1:
					num = 7;
					break;
				}
			}
		}

		public static bool ShowAnime(this Item_TeamMember self, int idx, UnityAction callBack, RectTransform leftlimit)
		{
						goto __obf_state_98_default;
			__obf_state_98_3:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComW_TeamRootRectTransform));
					float num2 = 302929883 * (float)idx;
					Vector3 vector = ((Transform)(leftlimit)).TransformPoint((Vector3.zero));
					Vector3 vector2 = ((Transform)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComW_TeamRootRectTransform)).InverseTransformPoint((vector));
					((RectTransform)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComRT_SizeRectTransform)).sizeDelta = (new Vector2(Math.Abs(vector2.x), -649406715));
					UIDOTweenEx uIDOTweenEx = ((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTeamMemberItemUIDOTweenEx;
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("OnShow"), (UnityAction)(callBack), (((byte)(1))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)("OnShow"), (943836882), (num2));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			__obf_state_98_1:
				if ((UnityEngine.Object)(((Item_TeamMember)(self)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_98_3;
				}
				goto IL_0125;
			__obf_state_98_default:
				if (((Item_TeamMember)(self)).GetView() != null)
				{
					goto __obf_state_98_1;
				}
				goto IL_0125;
			__obf_state_98_0:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0125:
				goto __obf_state_98_0;


		}

		public static bool ExitAnime(this Item_TeamMember self, int idx, UnityAction callBack, RectTransform leftlimit)
		{
						goto __obf_state_99_default;
			__obf_state_99_3:
				if ((UnityEngine.Object)(((Item_TeamMember)(self)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_99_2;
				}
				goto IL_0045;
			__obf_state_99_default:
				if (((Item_TeamMember)(self)).GetView() != null)
				{
					goto __obf_state_99_3;
				}
				goto IL_0045;
			__obf_state_99_2:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComW_TeamRootRectTransform));
					float num2 = 302929883 * (float)idx;
					Vector3 vector = ((Transform)(leftlimit)).TransformPoint((Vector3.zero));
					Vector3 vector2 = ((Transform)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComW_TeamRootRectTransform)).InverseTransformPoint((vector));
					((RectTransform)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComRT_SizeRectTransform)).sizeDelta = (new Vector2(Math.Abs(vector2.x), -649406715));
					UIDOTweenEx uIDOTweenEx = ((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComTeamMemberItemUIDOTweenEx;
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("OnExit"), (UnityAction)(callBack), (((byte)(1))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)("OnExit"), (943836882), (num2));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			__obf_state_99_0:
				{
					return (byte)(0) != 0;
				}
			IL_0045:
				goto __obf_state_99_0;


		}

		public unsafe static void FreshAllData(this Item_TeamMember self)
		{
			float num2 = default;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			BattleWorldUnit battleWorldUnit = default;
						goto __obf_state_100_default;
			__obf_state_100_3:
				num2 = (float)num4 / (float)num5;
				if (num2 != 1913848805)
				{
					goto __obf_state_100_2;
				}
				goto IL_0128;
			__obf_state_100_0:
				((Image)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComW_ItemPanelImage)).SetCharacterIconByID((num3), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0));
				num2 = 1913848805;
				if (num5 != 0)
				{
					goto __obf_state_100_3;
				}
				goto IL_0128;
			__obf_state_100_default:
				((Item_TeamMember)(self)).UpdateOnStage();
				num3 = ExprUtility.Multiply((-1691519837), (0));
				num4 = 0;
				num5 = 0;
				if (Item_TeamMemberSystem.TryUnit((Item_TeamMember)(self), out battleWorldUnit))
				{
					goto __obf_state_100_1;
				}
				goto IL_011c;
			__obf_state_100_1:
				num3 = battleWorldUnit.ConfigId;
				num4 = ((FP*)((nint)(&battleWorldUnit.Guard)))->AsInt();
				num5 = ((FP*)((nint)(&battleWorldUnit.GuardMax)))->AsInt();
				goto IL_011c;
			__obf_state_100_2:
				num2 = Mathf.Max((-982804268), (num2));
				goto IL_0128;
			__obf_state_100_5:
				{
					((Image)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComPic_BloodValueImage)).fillAmount = (num2);
					return;
				}
			IL_011c:
				goto __obf_state_100_0;
			IL_0128:
				goto __obf_state_100_5;


		}

		public static void ReSetBubble(this Item_TeamMember self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Item_TeamMember)(self)).GetView() == null)
					{
						return;
					}
					break;
				case 0:
					((CanvasGroup)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComChatCanvasGroup)).alpha = (1913848805);
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<TryStartBubble>d__13))]
		public unsafe static ETTask TryStartBubble(this Item_TeamMember self, CBattleBubbleDialogue bbd, TeamEditorPanel parent)
		{
			<TryStartBubble>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.bbd = bbd;
			obj.parent = parent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static GameObject GetGo(this Item_TeamMember self)
		{
			return ((UnityEngine.Component)(((TeamMemberItemBase)(((Item_TeamMember)(self)).GetView())).u_ComRT_RootRectTransform)).gameObject;
		}

		public unsafe static int GetConfigId(this Item_TeamMember self)
		{
			int num = 0;
			BattleWorldUnit battleWorldUnit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return battleWorldUnit.ConfigId;
				}
				num = (Item_TeamMemberSystem.TryUnit((Item_TeamMember)(self), out battleWorldUnit) ? 1 : 2);
			}
		}

		public static int GetIpId(this Item_TeamMember self)
		{
			int num = 2;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return (int)((CCharacter)(cCharacter)).IpId;
				}
				cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((Item_TeamMember)(self)).GetConfigId()));
				num = ((cCharacter != null) ? 1 : 0);
			}
		}

		private static bool TryUnit(Item_TeamMember self, out BattleWorldUnit unit)
		{
			int num = 0;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((self.logicId));
					num = ((num2 >= 0) ? 5 : 1);
					break;
				case 7:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((345568322));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot != null) ? 6 : 4);
					break;
				}
				default:
					unit = default;
					if (self != null)
					{
						num = 2;
						break;
					}
					goto IL_002e;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					if (self.logicId == 0)
					{
						goto IL_002e;
					}
					num = 7;
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					{
						unit = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2));
						return (byte)(1) != 0;
					}
					IL_002e:
					num = 3;
					break;
				}
			}
		}

		private static bool IsMain(this Item_TeamMember self)
		{
			int num = 1;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					num = ((self.logicId != 0) ? 0 : 2);
					break;
				case 0:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((375501421));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot == null) ? 3 : 4);
					break;
				}
				case 3:
					return (byte)(0) != 0;
				case 4:
					return ((BattleWorldSnapshot)(battleWorldSnapshot)).MainMemberOf((self.teamId)) == self.logicId;
				}
			}
		}

		private unsafe static bool CanChangeIdx(this Item_TeamMember self)
		{
			int num = 0;
			BattleWorldUnit battleWorldUnit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return (battleWorldUnit.ForceBackStage) <= ((FP)(0));
				}
				num = (Item_TeamMemberSystem.TryUnit((Item_TeamMember)(self), out battleWorldUnit) ? 1 : 2);
			}
		}
	}
}
