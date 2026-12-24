namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCard_5 : Item_ExpCard_5Base
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_ExpCard_5 <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_ExpCard_5 item_ExpCard_ = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((Item_ExpCard_5Base)(item_ExpCard_)).u_ComItem_ExpCard_5Animator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0059;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0059;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0059:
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

		private CultivationScriptChessPreviewData _previewData;

		public List<Image> TagsImage = new List<Image>();

		private Action<CultivationScriptChessPreviewData, RectTransform> tipscall;

		public ReflectionBagCardData ItemData { get; private set; }

		public ExpCardState CardState { get; private set; }

		protected override void Initialize()
		{
			TagsImage.Add(((Item_ExpCard_5Base)(this)).u_ComPic_state_1Image);
			TagsImage.Add(((Item_ExpCard_5Base)(this)).u_ComPic_state_2Image);
			TagsImage.Add(((Item_ExpCard_5Base)(this)).u_ComPic_state_3Image);
			((CEdgeDetect)(((Item_ExpCard_5Base)(this)).u_ComItem_ExpCard_5CEdgeDetect)).SetInteract((((byte)(0))) != 0);
		}

		protected override void OnEnable()
		{
			((ETTask)(((Item_ExpCard_5)(this)).OnOpenTween())).Coroutine();
		}

		protected override void OnDestroy()
		{
			_previewData = null;
			tipscall = null;
			((Item_ExpCard_5)(this)).ItemData = (ReflectionBagCardData)(null);
			TagsImage.Clear();
			((UIBase)(this)).OnDestroy();
		}

		public void SetYIUIDataValue(int id, int lv, int cardScore, string cardName)
		{
			int num = 1;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)(ZString.Format((string)("id{0}不存在tbChessConf"), (id))));
					return;
				case 0:
					((Item_ExpCard_5)(this)).SetChessConfigData((cfg.Board.CChess)(cChess));
					return;
				}
				((UIDataValueBase<int>)(((Item_ExpCard_5Base)(this)).u_DataLvText)).SetValue((lv), (((byte)(0))) != 0, (((byte)(1))) != 0);
				((UIDataValueBase<string>)(((Item_ExpCard_5Base)(this)).u_DataNameText)).SetValue((string)(cardName), (((byte)(0))) != 0, (((byte)(1))) != 0);
				cChess = ItemHelper.GetChessCfgByItemID((id));
				num = ((cChess != null) ? 0 : 2);
			}
		}

		public void SetDataIntelReport(CultivationScriptChessPreviewData previewData, int lv, Action<CultivationScriptChessPreviewData, RectTransform> callback)
		{
			int num = 11;
			Item_ExpCard_5 item_ExpCard_5 = default;
			Item_ExpCard_5 item_ExpCard_3 = default;
			Item_ExpCard_5 item_ExpCard_4 = default;
			object obj2 = default;
			UIStateBinder uIStateBinder2 = default;
			UIStateBinder uIStateBinder3 = default;
			int num3 = default;
			cfg.Board.CChess cChess = default;
			Item_ExpCard_5 item_ExpCard_ = default;
			int num2 = default;
			while (true)
			{
				Item_ExpCard_5 item_ExpCard_6;
				int num4;
				Item_ExpCard_5 item_ExpCard_2;
				object obj;
				UIStateBinder uIStateBinder4;
				int num5;
				switch (num)
				{
				case 10:
					item_ExpCard_6 = item_ExpCard_5;
					num4 = 8;
					goto IL_0233;
				case 5:
					item_ExpCard_2 = item_ExpCard_3;
					obj = callback;
					goto IL_020b;
				case 13:
					item_ExpCard_4.tipscall = (Action<CultivationScriptChessPreviewData, RectTransform>)obj2;
					if (previewData != null)
					{
						item_ExpCard_5 = this;
						num = 10;
					}
					else
					{
						item_ExpCard_5 = this;
						num = 12;
					}
					break;
				case 3:
				{
					((UIDataValueBase<int>)(((Item_ExpCard_5Base)(this)).u_DataLvText)).SetValue((lv), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					UIStateBinder uIStateBinder = ((Item_ExpCard_5Base)(this)).u_ComIsLock;
					if (!((CultivationScriptChessPreviewData)(previewData)).Unlocked)
					{
						uIStateBinder2 = uIStateBinder;
						num = 0;
					}
					else
					{
						uIStateBinder2 = uIStateBinder;
						num = 9;
					}
					break;
				}
				case 4:
					item_ExpCard_2 = item_ExpCard_3;
					obj = null;
					goto IL_020b;
				case 6:
					((UIStateBinder)(((Item_ExpCard_5Base)(this)).u_ComIsLock)).ApplyState((0));
					return;
				case 0:
					uIStateBinder4 = uIStateBinder2;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_025c;
				case 9:
					uIStateBinder4 = uIStateBinder2;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_025c;
				case 12:
					item_ExpCard_6 = item_ExpCard_5;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0233;
				case 7:
					Log.Error((string)(ZString.Format((string)("id{0}不存在tbChessConf"), (((CultivationScriptChessPreviewData)(previewData)).ChessID))));
					return;
				case 8:
					((UIStateBinder)(uIStateBinder3)).ApplyState((num3));
					cChess = ItemHelper.GetChessCfgByItemID((((CultivationScriptChessPreviewData)(previewData)).ChessID));
					num = ((cChess != null) ? 1 : 7);
					break;
				default:
					((Item_ExpCard_5)(this)).ItemData = (ReflectionBagCardData)(null);
					_previewData = previewData;
					if (previewData != null)
					{
						item_ExpCard_3 = this;
						num = 5;
					}
					else
					{
						item_ExpCard_3 = this;
						num = 4;
					}
					break;
				case 2:
					((Item_ExpCard_5)(item_ExpCard_)).SetNewState((ExpCardState)(num2));
					num = ((previewData == null) ? 6 : 3);
					break;
				case 1:
					{
						((Item_ExpCard_5)(this)).SetChessConfigData((cfg.Board.CChess)(cChess));
						return;
					}
					IL_020b:
					obj2 = obj;
					item_ExpCard_4 = item_ExpCard_2;
					num = 13;
					break;
					IL_0233:
					num2 = num4;
					item_ExpCard_ = item_ExpCard_6;
					num = 2;
					break;
					IL_025c:
					num3 = num5;
					uIStateBinder3 = uIStateBinder4;
					num = 8;
					break;
				}
			}
		}

		public void SetNewState(ExpCardState state)
		{
			((Item_ExpCard_5)(this)).CardState = (ExpCardState)((int)state);
			((Item_ExpCard_5)(this)).SetStateGoVisible((ExpCardState)((int)state));
		}

		private void SetStateGoVisible(ExpCardState state)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (state.HasFlag((ExpCardState)2))
					{
						state = (ExpCardState)2;
					}
					goto IL_00ad;
				default:
					num = ((!state.HasFlag((ExpCardState)(1))) ? 0 : 2);
					break;
				case 3:
					num2 = (int)state;
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_010f;
				case 4:
					if (ExprUtility.And((num2), (num2 - (1))) != 0)
					{
						goto IL_010f;
					}
					goto IL_0117;
				case 6:
					if (num2 <= 2048)
					{
						num = 4;
						break;
					}
					goto IL_010f;
				case 2:
					state = (ExpCardState)ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ad;
				case 5:
					{
						((UIStateBinder)(((Item_ExpCard_5Base)(this)).u_ComCardStates)).ApplyState(((int)Math.Log(num2, -733227358)));
						return;
					}
					IL_00ad:
					num = 3;
					break;
					IL_010f:
					num2 = 8;
					goto IL_0117;
					IL_0117:
					num = 5;
					break;
				}
			}
		}

		private void SetChessConfigData(cfg.Board.CChess chessConf)
		{
			cfg.Board.CChessTag cChessTag = default;
			cfg.Board.CChessTagConf cChessTagConf = default;
						goto __obf_state_1249_default;
			__obf_state_1249_default:
				((UIDataValueBase<string>)(((Item_ExpCard_5Base)(this)).u_DataNameText)).SetValue((string)(((cfg.Board.CChess)(chessConf)).Name), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
				cChessTag = ((cfg.Board.CChess)(chessConf)).Tags[0];
				cChessTagConf = ((cfg.Board.TbChessTagConf)(((Tables)(CfgManager.tables)).TbChessTagConf)).GetOrDefault((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag));
				if (cChessTagConf != null)
				{
					goto __obf_state_1249_2;
				}
				goto IL_00b8;
			__obf_state_1249_2:
				((ETTask)(((Image)(((Item_ExpCard_5Base)(this)).u_ComImg_IconImage_1)).SetImageSpriteByIconStr((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).BG), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
				((TMP_Text)(((Item_ExpCard_5Base)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_00b8;
			__obf_state_1249_0:
				{
					((Item_RefCardIcon_2)(((Item_ExpCard_5Base)(this)).u_UIItem_RefCardIcon_2)).SetTag((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag));
					((ETTask)(((Image)(((Item_ExpCard_5Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CChess)(chessConf)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					((UIStateBinder)(((Item_ExpCard_5Base)(this)).u_ComCardRarity)).ApplyState(((int)(((cfg.Board.CChess)(chessConf)).Rarity - (1))));
					return;
				}
			IL_00b8:
				goto __obf_state_1249_0;


		}

		public void SetData(ReflectionBagCardData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_ExpCard_5)(this)).SetNewState((ExpCardState)(data.State));
					if (data.ChessID > 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					((Item_ExpCard_5)(this)).SetYIUIDataValue((data.ChessID), (data.Level), (data.Score), (string)(data.Name));
					return;
				default:
					((Item_ExpCard_5)(this)).ItemData = (ReflectionBagCardData)(data);
					_previewData = null;
					tipscall = null;
					((UIStateBinder)(((Item_ExpCard_5Base)(this)).u_ComIsLock)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
					num = ((data != null) ? 1 : 3);
					break;
				case 3:
					((Item_ExpCard_5)(this)).SetNewState((ExpCardState)(ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				}
			}
		}

		protected override void OnEventShowTipsAction()
		{
			int num = 0;
			Action<CultivationScriptChessPreviewData, RectTransform> action2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_previewData != null)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					action2(_previewData, OwnerRectTransform);
					return;
				case 3:
				{
					Action<CultivationScriptChessPreviewData, RectTransform> action = tipscall;
					if (action == null)
					{
						action2 = action;
						num = 2;
					}
					else
					{
						action2 = action;
						num = 1;
					}
					break;
				}
				case 2:
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__21))]
		public unsafe ETTask OnOpenTween()
		{
			<OnOpenTween>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ETTask OnCloseTween()
		{
			return ((Animator)(((Item_ExpCard_5Base)(this)).u_ComItem_ExpCard_5Animator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0);
		}
	}
}
