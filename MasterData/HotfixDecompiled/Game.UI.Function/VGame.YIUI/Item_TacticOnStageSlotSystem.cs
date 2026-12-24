namespace VGame.YIUI
{
	public static class Item_TacticOnStageSlotSystem
	{
		public class Item_TacticOnStageSlotAwakeSystem : AwakeSystem<Item_TacticOnStageSlot>
		{
			protected override void Awake(Item_TacticOnStageSlot self)
			{
			}
		}

		public class Item_TacticOnStageSlotDestroySystem : DestroySystem<Item_TacticOnStageSlot>
		{
			protected override void Destroy(Item_TacticOnStageSlot self)
			{
								goto __obf_state_89_default;
				__obf_state_89_default:
					if (self.item != null)
					{
						goto __obf_state_89_1;
					}
					goto IL_0077;
				__obf_state_89_2:
					if (((Item_TacticOnStageSlot)(self)).GetView() != null)
					{
						goto __obf_state_89_3;
					}
					return;
				__obf_state_89_1:
					{
						Item_TacticItem item = self.item;
						TraceRt.ViewEnter((301166604));
						((DisposeObject)(item)).Dispose();
						TraceRt.ViewExit();
						self.item = null;
						goto IL_0077;
					}
				__obf_state_89_3:
					{
						((RectTransform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_SizeRectTransform)).sizeDelta = (Vector2.zero);
						((Transform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_SizeRectTransform)).localScale = (Vector3.one);
						LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_RootRectTransform));
						((DragItemSlot)(self.slot)).ReleaseItem();
						GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((Item_TacticOnStageSlot)(self)).GetView().OwnerGameObject), (((byte)(1))) != 0);
						UIViewContainer<Item_TacticOnStageSlot, TacticOnStageSlotView>.Remove((Item_TacticOnStageSlot)(self));
						return;
					}
				IL_0077:
					goto __obf_state_89_2;


			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayUnLockAni>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_TacticOnStageSlot self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (self.bNeedUnlock)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_002c;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							((Behaviour)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComTacticOnStageSlotViewAnimator)).enabled = (((byte)(0))) != 0;
							goto end_IL_002c;
						case 3:
							((Behaviour)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComTacticOnStageSlotViewAnimator)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							eTTask = ((ETTask)(((Animator)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComTacticOnStageSlotViewAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_TacticOnStageSlotView_Convert"))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						}
						num2 = 0;
						continue;
						end_IL_002c:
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

		public static TacticOnStageSlotView GetView(this Item_TacticOnStageSlot self)
		{
			return UIViewContainer<Item_TacticOnStageSlot, TacticOnStageSlotView>.GetView((Item_TacticOnStageSlot)(self));
		}

		public static void OnTacticPointDown(this Item_TacticOnStageSlot self, DragItem item)
		{
			((CanvasGroup)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_ViewRootCanvasGroup)).alpha = (1671585825);
		}

		public static void OnTacticDragStart(this Item_TacticOnStageSlot self, DragItem item)
		{
			int num = 0;
			YIUI_TeamEditorComponent yIUI_TeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((YIUI_TeamEditorComponent)(yIUI_TeamEditorComponent)).SwitchRecycleSlot((((byte)(1))) != 0);
					return;
				}
				YIUI_TeamEditorComponent obj = ((Entity)(self)).Parent as YIUI_TeamEditorComponent;
				if (obj == null)
				{
					yIUI_TeamEditorComponent = obj;
					num = 1;
				}
				else
				{
					yIUI_TeamEditorComponent = obj;
					num = 2;
				}
			}
		}

		public static void OnItemReturnToSlot(this Item_TacticOnStageSlot self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_TacticOnStageSlot)(self)).FreshTactic();
					return;
				}
				if (((GameObject)(((UnityEngine.Component)(self.slot.curItem)).gameObject)).activeSelf)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void OnPointUp(this Item_TacticOnStageSlot self, DragItem item)
		{
			int num = 5;
			YIUI_TeamEditorComponent yIUI_TeamEditorComponent3 = default;
			YIUI_TeamEditorComponent yIUI_TeamEditorComponent2 = default;
			YIUI_TeamEditorComponent yIUI_TeamEditorComponent4 = default;
			YIUI_TeamEditorComponent yIUI_TeamEditorComponent = default;
			while (true)
			{
				YIUI_TeamEditorComponent yIUI_TeamEditorComponent5;
				switch (num)
				{
				case 6:
					yIUI_TeamEditorComponent5 = yIUI_TeamEditorComponent3;
					((YIUI_TeamEditorComponent)(yIUI_TeamEditorComponent2)).SwitchRecycleSlot((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00c9;
				case 2:
					((Item_TacticItem)(self.item)).HideDetail();
					goto IL_0083;
				case 0:
				{
					YIUI_TeamEditorComponent yIUI_TeamEditorComponent6 = yIUI_TeamEditorComponent4;
					if (yIUI_TeamEditorComponent6 == null)
					{
						yIUI_TeamEditorComponent = yIUI_TeamEditorComponent6;
						num = 3;
					}
					else
					{
						yIUI_TeamEditorComponent = yIUI_TeamEditorComponent6;
						num = 4;
					}
					break;
				}
				case 3:
					return;
				case 7:
					yIUI_TeamEditorComponent5 = yIUI_TeamEditorComponent3;
					goto IL_00c9;
				default:
					if (self.item == null)
					{
						num = 2;
						break;
					}
					goto IL_0083;
				case 1:
				{
					YIUI_TeamEditorComponent obj = ((Entity)(self)).Parent as YIUI_TeamEditorComponent;
					if (obj == null)
					{
						yIUI_TeamEditorComponent2 = obj;
						yIUI_TeamEditorComponent3 = obj;
						num = 7;
					}
					else
					{
						yIUI_TeamEditorComponent2 = obj;
						yIUI_TeamEditorComponent3 = obj;
						num = 6;
					}
					break;
				}
				case 4:
					{
						((YIUI_TeamEditorComponent)(yIUI_TeamEditorComponent)).OnPSkillPointUpAtRoundPause();
						return;
					}
					IL_00c9:
					yIUI_TeamEditorComponent4 = yIUI_TeamEditorComponent5;
					num = 0;
					break;
					IL_0083:
					num = 1;
					break;
				}
			}
		}

		public static void FreashCanRelease(this Item_TacticOnStageSlot self, bool value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_ErrorImage)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
				self.slot.bCanReleaseItem = (byte)ExprUtility.And((value ? 1 : 0), (self.bNotOver ? 1 : 0)) != 0;
				if (self.bNotOver && !value)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void ResetCanRelease(this Item_TacticOnStageSlot self)
		{
			self.slot.bCanReleaseItem = self.bNotOver;
			((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_ErrorImage)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayUnLockAni>d__9))]
		public unsafe static ETTask PlayUnLockAni(this Item_TacticOnStageSlot self)
		{
			<PlayUnLockAni>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void SetData(this Item_TacticOnStageSlot self, int roundNum, DragItemGroup group, RectTransform viewPort)
		{
			int num = 35;
			int num3 = default;
			int num12 = default;
			bool flag = default;
			PassiveSkill passiveSkill = default;
			int num14 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			Item_TacticOnStageSlot item_TacticOnStageSlot5 = default;
			int num4 = default;
			Item_TacticOnStageSlot item_TacticOnStageSlot2 = default;
			DungeonComponent dungeonComponent = default;
			int num6 = default;
			int num13 = default;
			Scene scene2 = default;
			DragItem dragItem = default;
			Item_TacticOnStageSlot item_TacticOnStageSlot3 = default;
			int bNotOver = default;
			int num5 = default;
			while (true)
			{
				int num10;
				Item_TacticOnStageSlot item_TacticOnStageSlot;
				int num2;
				int num9;
				Item_TacticOnStageSlot item_TacticOnStageSlot4;
				int num8;
				int num11;
				switch (num)
				{
				case 1:
					num3 = num12;
					if (!flag)
					{
						num10 = -1;
						goto IL_1702;
					}
					num = 4;
					break;
				case 2:
					if (roundNum != self.roundLimit)
					{
						num = 10;
						break;
					}
					goto IL_0591;
				case 23:
					((TMP_Text)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComTxt_SFSubTitleTextMeshProUGUI)).SetText((string)(((PassiveSkill)(passiveSkill)).Name), (((byte)(1))) != 0);
					((Image)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComImg_SFIconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0);
					if (flag)
					{
						num = 17;
						break;
					}
					goto IL_0e58;
				case 11:
				{
					bool flag2 = num14 == 0;
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_SuccImgImage)).gameObject)).SetActive(((flag2 ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_FailImgImage)).gameObject)).SetActive(((((flag2 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_UsingImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0276;
				}
				case 4:
					num10 = ((BattleWorldSnapshot)(battleWorldSnapshot)).WaitPauseTeamId;
					goto IL_1702;
				case 28:
					self.roundLimit -= 1;
					goto IL_11f3;
				case 14:
					((UnityEvent<DragItem>)(((DragItemSlot)(self.slot)).OnItemMoveInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnItemMoveInRange)));
					((UnityEvent<DragItem>)(((DragItemSlot)(self.slot)).OnItemLeaveRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnItemLeaveRange)));
					((UnityEvent<DragItem>)(((DragItemSlot)(self.slot)).OnItemReleaseInRange)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnItemReleaseInRange)));
					return;
				case 25:
				{
					Item_TacticOnStageSlot item_TacticOnStageSlot6 = item_TacticOnStageSlot5;
					if (num4 != -1)
					{
						item_TacticOnStageSlot2 = item_TacticOnStageSlot6;
						num = 22;
					}
					else
					{
						item_TacticOnStageSlot2 = item_TacticOnStageSlot6;
						num = 29;
					}
					break;
				}
				case 7:
					((Behaviour)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComImg_promptImage)).enabled = (((byte)(0))) != 0;
					((TMP_Text)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComTxt_SFSubTitleTextMeshProUGUI)).SetText((string)(""), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComSFSubTitleRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverSFDescTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_UsingImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_SuccImgImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_FailImgImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0276;
				case 16:
				{
					int num7 = 1;
					TraceRt.ViewEnter((ExprUtility.Xor((-748986338), (-1028401525))));
					Item_TacticItem item = ((Entity)(self)).AddChild<Item_TacticItem>((((byte)num7)) != 0);
					TraceRt.ViewExit();
					self.item = item;
					goto IL_06f4;
				}
				case 10:
					if (((DungeonComponent)(dungeonComponent)).IsRoundFeatureUnlock((roundNum + ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						goto IL_0591;
					}
					num = 7;
					break;
				case 29:
					item_TacticOnStageSlot = item_TacticOnStageSlot2;
					num2 = 0;
					goto IL_1756;
				case 24:
					((Behaviour)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComImg_promptImage)).enabled = (((byte)(0))) != 0;
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComSFSubTitleRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComTxt_SFSubTitleTextMeshProUGUI)).SetText((string)(((PassiveSkill)(passiveSkill)).Name), (((byte)(1))) != 0);
					((Image)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComImg_SFIconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverSFDescTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (flag)
					{
						num = 3;
						break;
					}
					num9 = -1;
					goto IL_1774;
				case 20:
					item_TacticOnStageSlot4 = self;
					if (num4 == -1)
					{
						item_TacticOnStageSlot5 = item_TacticOnStageSlot4;
						num = 0;
						break;
					}
					goto IL_171e;
				case 30:
					num8 = ((BattleWorldSnapshot)(battleWorldSnapshot)).SceneRoundFeature((roundNum));
					goto IL_1766;
				case 5:
					if (((DungeonComponent)(dungeonComponent)).IsRoundFeatureUnlock((roundNum + ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						goto IL_0585;
					}
					goto IL_0e58;
				case 9:
					((Behaviour)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComImg_promptImage)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComSFSubTitleRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverSFDescTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_UsingImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_SuccImgImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_FailImgImage)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0276;
				case 37:
					num6 = num13;
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverRoundNum_1RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverRoundNum_2RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverRoundNum_3RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_CurRoundNum_1RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_CurRoundNum_2RectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_CurRoundNum_3RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextRoundNum_1RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextRoundNum_2RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextRoundNum_3RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					switch (roundNum)
					{
					case 0:
						num = 6;
						goto end_IL_0009;
					case 2:
						num = 19;
						goto end_IL_0009;
					case 1:
						num = 21;
						goto end_IL_0009;
					}
					goto IL_1357;
				case 31:
				{
					self.bNeedUnlock = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_ErrorImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					self.slot = ((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComTacticOnStageSlotViewDragItemSlot;
					self.slot.Group = group;
					self.slot.ViewPort = viewPort;
					scene2 = ((Entity)(self)).CurrentScene();
					Scene scene3 = scene2;
					TraceRt.ViewEnter((ExprUtility.Xor((-656421599), (-992247441))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene3));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					dungeonComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<DungeonComponent>();
					flag = battleWorldSnapshot != null;
					if (!flag)
					{
						num11 = -1;
						goto IL_16f4;
					}
					num = 12;
					break;
				}
				case 19:
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverRoundNum_3RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_CurRoundNum_3RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextRoundNum_3RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_1357;
				case 26:
				{
					self.bNeedUnlock = (byte)(1) != 0;
					Scene scene = scene2;
					TraceRt.ViewEnter((471391279));
					BattleAPI.SetExtraUnlockShown((Scene)(scene), (roundNum));
					TraceRt.ViewExit();
					((Behaviour)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComImg_promptImage)).enabled = (((((roundNum == self.roundLimit) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComSFSubTitleRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverSFDescTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_UsingImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_SuccImgImage)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_FailImgImage)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0276;
				}
				case 36:
					item_TacticOnStageSlot = item_TacticOnStageSlot5;
					num2 = 1;
					goto IL_1756;
				case 38:
				{
					TacticItemView tacticItemView = YIUIFactory.GetOrCreateCommon<TacticItemView>((GameObject)(((UnityEngine.Component)(dragItem)).gameObject));
					UIViewContainer<Item_TacticItem, TacticItemView>.SetView((Item_TacticItem)(self.item), (TacticItemView)(tacticItemView));
					((Item_TacticOnStageSlot)(self)).FreshTactic();
					((RectTransform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_SizeRectTransform)).sizeDelta = (Vector2.zero);
					((Transform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_SizeRectTransform)).localScale = (Vector3.one);
					((TMP_Text)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverRoundNumTextMeshProUGUI)).SetText((string)(ExprUtility.Add((roundNum), (1)).ToString().PadLeft(2, (char)(2107430259 ^ 0x7D9CD543))), (((byte)(1))) != 0);
					((TMP_Text)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverRoundNumShadowTextMeshProUGUI)).SetText((string)((roundNum + (1)).ToString().PadLeft(2, (char)(2107430259 ^ 0x7D9CD543))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((!flag) ? 13 : 30);
					break;
				}
				case 21:
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverRoundNum_2RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_CurRoundNum_2RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextRoundNum_2RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_1357;
				case 8:
					((UnityEventBase)(((DragItem)(dragItem)).PointUpAtEmpty)).RemoveAllListeners();
					((UnityEvent<DragItem>)(((DragItem)(dragItem)).PointUpAtEmpty)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnPointUpAtEmpty)));
					((UnityEventBase)(((DragItem)(dragItem)).OnPointUp)).RemoveAllListeners();
					((UnityEvent<DragItem>)(((DragItem)(dragItem)).OnPointUp)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnPointUp)));
					((UnityEventBase)(((DragItem)(dragItem)).OnStartDrag)).RemoveAllListeners();
					((UnityEvent<DragItem>)(((DragItem)(dragItem)).OnStartDrag)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnTacticDragStart)));
					((UnityEventBase)(((DragItemSlot)(self.slot)).OnItemMoveInRange)).RemoveAllListeners();
					((UnityEventBase)(((DragItemSlot)(self.slot)).OnItemLeaveRange)).RemoveAllListeners();
					((UnityEventBase)(((DragItemSlot)(self.slot)).OnItemReleaseInRange)).RemoveAllListeners();
					((UnityEventBase)(((DragItemSlot)(self.slot)).OnItemReturnToSlot)).RemoveAllListeners();
					((UnityEngine.Events.UnityEvent)(((DragItemSlot)(self.slot)).OnItemReturnToSlot)).AddListener((UnityAction)(new UnityAction(self.OnItemReturnToSlot)));
					if (self.roundNum >= self.roundLimit)
					{
						num = 14;
						break;
					}
					return;
				case 12:
					num11 = ExprUtility.Subtract((((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound), (1));
					goto IL_16f4;
				case 15:
					if (!((BattleWorldSnapshot)(battleWorldSnapshot)).IsExtraUnlockShown((roundNum)))
					{
						num = 26;
						break;
					}
					goto IL_0e58;
				default:
					if (self.item == null)
					{
						num = 16;
						break;
					}
					goto IL_06f4;
				case 0:
					item_TacticOnStageSlot4 = item_TacticOnStageSlot5;
					if (self.roundNum <= num3)
					{
						goto IL_171e;
					}
					item_TacticOnStageSlot5 = item_TacticOnStageSlot4;
					num = 36;
					break;
				case 6:
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverRoundNum_1RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_CurRoundNum_1RectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextRoundNum_1RectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_1357;
				case 3:
					num9 = ((BattleWorldSnapshot)(battleWorldSnapshot)).SceneRoundFeatureResult((roundNum));
					goto IL_1774;
				case 17:
					if (num4 != -1)
					{
						num = 5;
						break;
					}
					goto IL_0585;
				case 13:
					num8 = 0;
					goto IL_1766;
				case 27:
					item_TacticOnStageSlot3.bNotOver = (byte)bNotOver != 0;
					self.slot.bCanReleaseItem = self.bNotOver;
					dragItem = self.slot.curItem;
					if ((UnityEngine.Object)(dragItem) == (UnityEngine.Object)(null))
					{
						num = 34;
						break;
					}
					goto IL_06ca;
				case 33:
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_SFRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((num6), (1));
					((TMP_Text)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverSFDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(((PassiveSkill)(passiveSkill)).Desc), (((byte)(1))) != 0);
					num = ((self.roundNum >= self.roundLimit) ? 2 : 24);
					break;
				case 32:
					num4 = num5;
					self.roundNum = roundNum;
					self.roundLimit = num3 + (1);
					if (num4 != -1)
					{
						num = 28;
						break;
					}
					goto IL_11f3;
				case 34:
					dragItem = ((UnityEngine.Component)(((DragItemSlot)(self.slot)).CreateItem())).GetComponent<DragItem>();
					goto IL_06ca;
				case 18:
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_SFRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((Behaviour)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComImg_promptImage)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((TMP_Text)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComTxt_SFSubTitleTextMeshProUGUI)).SetText((string)(""), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComSFSubTitleRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverSFDescTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_UsingImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_SuccImgImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_FailImgImage)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0276;
				case 22:
					{
						item_TacticOnStageSlot = item_TacticOnStageSlot2;
						num2 = ((((self.roundNum < num3) ? 1 : 0) == 0) ? 1 : 0);
						goto IL_1756;
					}
					IL_1756:
					bNotOver = num2;
					item_TacticOnStageSlot3 = item_TacticOnStageSlot;
					num = 27;
					break;
					IL_06ca:
					num = 38;
					break;
					IL_06f4:
					num = 31;
					break;
					IL_1702:
					num5 = num10;
					num = 32;
					break;
					IL_0591:
					num = 23;
					break;
					IL_11f3:
					num = 20;
					break;
					IL_16f4:
					num12 = num11;
					num = 1;
					break;
					IL_1357:
					num = ((num6 == 0) ? 18 : 33);
					break;
					IL_0276:
					num = 8;
					break;
					IL_0585:
					num = 15;
					break;
					IL_1766:
					num13 = num8;
					num = 37;
					break;
					IL_171e:
					item_TacticOnStageSlot5 = item_TacticOnStageSlot4;
					num = 25;
					break;
					IL_1774:
					num14 = num9;
					num = 11;
					break;
					IL_0e58:
					num = 9;
					break;
					end_IL_0009:
					break;
				}
			}
		}

		public static void OnPointUpAtEmpty(this Item_TacticOnStageSlot self, DragItem item)
		{
			((Item_TacticOnStageSlot)(self)).FreshTactic();
		}

		public static void OnItemMoveInRange(this Item_TacticOnStageSlot self, DragItem item)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.slot.bCanReleaseItem)
					{
						break;
					}
					return;
				case 1:
					((UIDOTweenEx)(((UnityEngine.Component)(((UnityEngine.Component)(self.slot)).transform)).GetComponent<UIDOTweenEx>())).PlayAnime((string)("InRange"), (943836882), (1913848805));
					return;
				}
				num = 1;
			}
		}

		public static void OnItemLeaveRange(this Item_TacticOnStageSlot self, DragItem item)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.slot.bCanReleaseItem)
					{
						break;
					}
					return;
				case 0:
					((UIDOTweenEx)(((UnityEngine.Component)(((UnityEngine.Component)(self.slot)).transform)).GetComponent<UIDOTweenEx>())).PlayAnime((string)("OutRange"), (943836882), (1913848805));
					return;
				}
				num = 0;
			}
		}

		public static void OnItemReleaseInRange(this Item_TacticOnStageSlot self, DragItem item)
		{
			((UIDOTweenEx)(((UnityEngine.Component)(((UnityEngine.Component)(self.slot)).transform)).GetComponent<UIDOTweenEx>())).PlayAnime((string)("OutRange"), (943836882), (1913848805));
		}

		public static void SetShowItem(this Item_TacticOnStageSlot self, EAgainstTag tactic)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComSkillRoot_OverRectTransform)).gameObject)).SetActive(((((self.bNotOver ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComSkillRoot_NotOverRectTransform)).gameObject)).SetActive(((self.bNotOver ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComEmptyRootRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComSkillRootRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 2:
					num = ((num2 >= self.OnStageTagsImage.Count) ? 5 : 1);
					break;
				case 4:
				{
					CTactic cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)tactic));
					self.OnStageTagsImage.Clear();
					self.OnStageTagsImage.Add(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComOnStageTag1Image);
					self.OnStageTagsImage.Add(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComOnStageTag2Image);
					self.OnStageTagsImage.Add(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComOnStageTag3Image);
					((TMP_Text)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OnStageTitleTextMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OnStageTitleOverTextMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Image)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OnStageIconOverImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					((Image)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OnStageIconImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0134;
				}
				default:
					((CanvasGroup)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_ViewRootCanvasGroup)).alpha = (1908845755);
					num = ((tactic == EAgainstTag.Nan) ? 0 : 4);
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(self.OnStageTagsImage[num2])).gameObject)).SetActive((((byte)(0))) != 0);
					num2 += 1;
					goto IL_0134;
				case 0:
					{
						((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComEmptyRootRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
						((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComSkillRootRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_0134:
					num = 2;
					break;
				}
			}
		}

		public static void FreshTactic(this Item_TacticOnStageSlot self)
		{
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			EAgainstTag eAgainstTag = default;
						goto __obf_state_90_default;
			__obf_state_90_0:
				if (((BattleWorldSnapshot)(battleWorldSnapshot2)).MyTeamId != 0)
				{
					goto __obf_state_90_1;
				}
				goto IL_0068;
			__obf_state_90_1:
				eAgainstTag = Item_TacticOnStageSlotSystem.TacticTag((BattleWorldSnapshot)(battleWorldSnapshot2), (((BattleWorldSnapshot)(battleWorldSnapshot2)).MyTeamId), (self.roundNum + (1)));
				goto IL_0068;
			__obf_state_90_default:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((324591380));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot2 = battleWorldSnapshot;
					eAgainstTag = (EAgainstTag)(0);
					if (battleWorldSnapshot2 != null)
					{
						goto __obf_state_90_0;
					}
					goto IL_0068;
				}
			__obf_state_90_3:
				{
					((GameObject)(((UnityEngine.Component)(self.slot.curItem)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_TacticItem)(self.item)).SetData((EAgainstTag)((int)eAgainstTag), (((byte)(1))) != 0);
					((UnityEvent<DragItem>)(((DragItem)(self.slot.curItem)).OnPointDown)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnTacticPointDown)));
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_CurBGImage)).gameObject)).SetActive((((((self.roundNum < self.roundLimit) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_NextBGImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComW_OverBGImage)).gameObject)).SetActive((((self.roundNum < self.roundLimit) ? ((byte)1) : ((byte)0))) != 0);
					self.slot.curItem.bCanDrag = self.bNotOver;
					((GameObject)(((UnityEngine.Component)(((TacticItemViewBase)(((Item_TacticItem)(self.item)).GetView())).u_ComRT_SimpleCardRootRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((TacticItemViewBase)(((Item_TacticItem)(self.item)).GetView())).u_ComRT_OnStageRootRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((Item_TacticOnStageSlot)(self)).SetShowItem((EAgainstTag)((int)eAgainstTag));
					return;
				}
			IL_0068:
				goto __obf_state_90_3;


		}

		private static EAgainstTag TacticTag(BattleWorldSnapshot snapshot, int teamId, int round)
		{
			int num;
			if (snapshot != null)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0067;
			IL_0067:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			BattleWorldTeam battleWorldTeam = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (EAgainstTag)(0);
				case 4:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					num = ((num2 < 0) ? 2 : 0);
					continue;
				case 5:
					return (EAgainstTag)(0);
				case 0:
					battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num2));
					num = ((round > battleWorldTeam.TacticCount) ? 5 : 1);
					continue;
				case 2:
					return (EAgainstTag)ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return ((BattleWorldSnapshot)(snapshot)).TacticInfoAt((ExprUtility.Add((battleWorldTeam.TacticStart), (round)) - ExprUtility.Xor((-2097817526), (-2097817525)))).type;
				}
				if (round > ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 4;
					continue;
				}
				break;
			}
			goto IL_0067;
		}

		public unsafe static bool ShowAnime(this Item_TacticOnStageSlot self, int cnt, int idx, UnityAction callBack, RectTransform leftlimit)
		{
						goto __obf_state_91_default;
			__obf_state_91_2:
				if ((UnityEngine.Object)(((Item_TacticOnStageSlot)(self)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_91_1;
				}
				goto IL_0050;
			__obf_state_91_1:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_RootRectTransform));
					float num2 = 1555229842 * (float)(cnt - ExprUtility.Xor((-2097817526), (-2097817525)) - idx);
					Vector3 vector = ((Transform)(leftlimit)).TransformPoint((Vector3.zero));
					((Transform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_RootRectTransform)).InverseTransformPoint((vector));
					RectTransform rectTransform = ((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_SizeRectTransform;
					Rect rect = ((RectTransform)(((Transform)(((GameObject)(((Item_TacticOnStageSlot)(self)).GetView().OwnerGameObject)).transform)).parent as RectTransform)).rect;
					float num3 = ((Rect*)((nint)(&rect)))->width * -1492999995;
					rect = ((RectTransform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_RootRectTransform)).rect;
					((RectTransform)(rectTransform)).sizeDelta = (new Vector2(num3 + ((Rect*)((nint)(&rect)))->width, -649406715));
					UIDOTweenEx uIDOTweenEx = ((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComTacticOnStageSlotViewUIDOTweenEx;
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("OnShow"), (UnityAction)(callBack), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)("OnShow"), (943836882), (num2));
					return (byte)(1) != 0;
				}
			__obf_state_91_default:
				if (((Item_TacticOnStageSlot)(self)).GetView() != null)
				{
					goto __obf_state_91_2;
				}
				goto IL_0050;
			__obf_state_91_0:
				{
					return (byte)(0) != 0;
				}
			IL_0050:
				goto __obf_state_91_0;


		}

		public unsafe static bool ExitAnime(this Item_TacticOnStageSlot self, int idx, UnityAction callBack, RectTransform rightlimit)
		{
						goto __obf_state_92_default;
			__obf_state_92_1:
				if ((UnityEngine.Object)(((Item_TacticOnStageSlot)(self)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_92_0;
				}
				goto IL_01bb;
			__obf_state_92_0:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_RootRectTransform));
					float num2 = ExprUtility.Multiply((1555229842), (idx));
					Vector3 vector = ((Transform)(rightlimit)).TransformPoint((Vector3.zero));
					((Transform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_RootRectTransform)).InverseTransformPoint((vector));
					RectTransform rectTransform = ((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_SizeRectTransform;
					Rect rect = ((RectTransform)(((Transform)(((GameObject)(((Item_TacticOnStageSlot)(self)).GetView().OwnerGameObject)).transform)).parent as RectTransform)).rect;
					float num3 = ((Rect*)((nint)(&rect)))->width * -1492999995;
					rect = ((RectTransform)(((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComRT_RootRectTransform)).rect;
					((RectTransform)(rectTransform)).sizeDelta = (new Vector2(num3 + ((Rect*)((nint)(&rect)))->width, -649406715));
					UIDOTweenEx uIDOTweenEx = ((TacticOnStageSlotViewBase)(((Item_TacticOnStageSlot)(self)).GetView())).u_ComTacticOnStageSlotViewUIDOTweenEx;
					((UIDOTweenEx)(uIDOTweenEx)).RegisterCompleteEvent((string)("OnExit"), (UnityAction)(callBack), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDOTweenEx)(uIDOTweenEx)).PlayAnime((string)("OnExit"), (943836882), (num2));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			__obf_state_92_default:
				if (((Item_TacticOnStageSlot)(self)).GetView() != null)
				{
					goto __obf_state_92_1;
				}
				goto IL_01bb;
			__obf_state_92_2:
				{
					return (byte)(0) != 0;
				}
			IL_01bb:
				goto __obf_state_92_2;


		}
	}
}
