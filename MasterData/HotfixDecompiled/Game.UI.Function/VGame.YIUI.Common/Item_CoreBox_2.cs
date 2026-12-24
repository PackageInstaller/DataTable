namespace VGame.YIUI.Common
{
	public sealed class Item_CoreBox_2 : Item_CoreBox_2Base, IRecycleUI
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SyncSetSelect>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CoreBox_2 <>4__this;

			public bool isOn;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CoreBox_2 item_CoreBox_ = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 7);
					ETTask eTTask = default;
					object obj = default;
					Item_CoreBox_2 item_CoreBox_4 = default;
					Animator animator = default;
					Item_CoreBox_2 item_CoreBox_2 = default;
					int num3 = default;
					while (true)
					{
						Item_CoreBox_2 item_CoreBox_3;
						int num4;
						switch (num2)
						{
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							((GameObject)(((UnityEngine.Component)(((Item_CoreBox_2Base)(item_CoreBox_)).u_ComImg_SelectFrameUIAlphaController)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							obj = ((!isOn) ? "UI_Item_CoreBox_2_Selected_Switch" : "UI_Item_CoreBox_2_Normal_Switch");
							num2 = 3;
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0234;
						default:
							if (!isOn)
							{
								item_CoreBox_4 = item_CoreBox_;
								num2 = 1;
							}
							else
							{
								item_CoreBox_4 = item_CoreBox_;
								num2 = 6;
							}
							continue;
						case 3:
						{
							string text = (string)obj;
							eTTask = ((ETTask)(((Animator)(animator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)(text))), (1913848805), (1908845755), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0234;
						}
						case 6:
							item_CoreBox_3 = item_CoreBox_4;
							num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							break;
						case 1:
							item_CoreBox_3 = item_CoreBox_4;
							num4 = 0;
							break;
						case 2:
							{
								((Item_CoreBox_2Base)(item_CoreBox_2)).ApplyStateSelected((Item_CoreBox_2Base.ESelected)(num3));
								animator = ((GameObject)(item_CoreBox_.OwnerGameObject)).GetComponent<Animator>();
								((Behaviour)(animator)).enabled = ((((GameObject)(item_CoreBox_.OwnerGameObject)).activeInHierarchy ? ((byte)1) : ((byte)0))) != 0;
								if (((Behaviour)(animator)).enabled)
								{
									num2 = 8;
									continue;
								}
								goto end_IL_0037;
							}
							IL_0234:
							num2 = 4;
							continue;
						}
						num3 = num4;
						item_CoreBox_2 = item_CoreBox_3;
						num2 = 2;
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

		protected int characterCnt;

		protected int BoardID;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		protected override void OnDestroy()
		{
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int result = default;
						goto __obf_state_1242_default;
			__obf_state_1242_0:
				if (evt.Type == (EGuideSpecialTargetType)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_1242_2;
				}
				return;
			__obf_state_1242_1:
				if (BoardID != result)
				{
					return;
				}
				goto __obf_state_1242_4;
			__obf_state_1242_2:
				if (!int.TryParse(evt.Param, out result))
				{
					return;
				}
				goto __obf_state_1242_1;
			__obf_state_1242_default:
				if (!(UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1242_0;
				}
				return;
			__obf_state_1242_4:
				evt.Result = OwnerRectTransform;
				return;


		}

		public void FreshCharacter(int? currentCount = null)
		{
			int num = 1;
			int num2 = default;
			cfg.Board.CBoard cBoard = default;
			Image image = default;
			Color color2 = default;
			Image image3 = default;
			Color color4 = default;
			float num4 = default;
			Image[] array = default;
			while (true)
			{
				Image image2;
				Color color3;
				float num3;
				switch (num)
				{
				case 0:
					num = ((num2 >= ((cfg.Board.CBoard)(cBoard)).MaxMember) ? 4 : 8);
					continue;
				case 7:
					image2 = image;
					color3 = color2;
					num3 = 1908845755;
					break;
				default:
					if (currentCount.HasValue)
					{
						num = 10;
						continue;
					}
					goto IL_0064;
				case 5:
					image2 = image;
					color3 = color2;
					num3 = -1116974225;
					break;
				case 10:
					characterCnt = currentCount.Value;
					goto IL_0064;
				case 2:
					((Graphic)(image3)).color = ((color4).SetAlpha((num4)));
					goto IL_0224;
				case 6:
					if (num2 < array.Length)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
				{
					Image obj = array[num2];
					Color color = ((Graphic)(array[num2])).color;
					if (num2 >= characterCnt)
					{
						color2 = color;
						image = obj;
						num = 5;
					}
					else
					{
						color2 = color;
						image = obj;
						num = 7;
					}
					continue;
				}
				case 9:
					num2 += 1;
					goto IL_0046;
				case 8:
					((GameObject)(((UnityEngine.Component)(array[num2])).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (currentCount.HasValue)
					{
						num = 3;
						continue;
					}
					goto IL_0224;
				case 11:
				{
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((BoardID));
					Image[] array2 = new Image[3];
					array2[0] = ((Item_CoreBox_2Base)(this)).u_ComImg_Member_1Image;
					array2[1] = ((Item_CoreBox_2Base)(this)).u_ComImg_Member_2Image;
					array2[2] = ((Item_CoreBox_2Base)(this)).u_ComImg_Member_3Image;
					array = array2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0046;
				}
				case 4:
					{
						((GameObject)(((UnityEngine.Component)(array[num2])).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						goto IL_0224;
					}
					IL_0046:
					num = 6;
					continue;
					IL_0064:
					num = 11;
					continue;
					IL_0224:
					num = 9;
					continue;
				}
				num4 = num3;
				color4 = color3;
				image3 = image2;
				num = 2;
			}
		}

		public unsafe void UpdateData(int _boardID, int _characterCnt, bool colorIconBackground = false)
		{
			int num = 3;
			cfg.Board.CBoard cBoard = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(((Item_CoreBox_2Base)(this)).u_ComTxt_BoardNameTextMeshProUGUI)).SetText((string)(((cfg.Board.CBoard)(cBoard)).BoardDisplayName), (((byte)(1))) != 0);
					((ETTask)(((Image)(((Item_CoreBox_2Base)(this)).u_ComImg_CoreIconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CBoard)(cBoard)).BoardIcon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					num = (colorIconBackground ? 4 : 5);
					break;
				default:
					BoardID = _boardID;
					cBoard = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((BoardID));
					num = ((cBoard == null) ? 0 : 1);
					break;
				case 4:
					((UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")))).ApplyState(((int)((cfg.Board.CBoard)(cBoard)).Rarity));
					((Graphic)(((Item_CoreBox_2Base)(this)).u_ComImg_CoreRankImage)).color = (Color.white);
					goto IL_00f0;
				case 0:
					Log.LogError((string)("[PVP] 配置错误 CellBoxInfo.boardID: {0}"), (BoardID));
					return;
				case 5:
				{
					CBoardRarityConf cBoardRarityConf = ((TbBoardRarityConf)(((Tables)(CfgManager.tables)).TbBoardRarityConf)).GetOrDefault((cfg.Board.EBoardRarityType)((int)((cfg.Board.CBoard)(cBoard)).Rarity));
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CBoardRarityConf)(cBoardRarityConf)).Color), out color);
					((Graphic)(((Item_CoreBox_2Base)(this)).u_ComImg_CoreRankImage)).color = (color);
					((ETTask)(((Image)(((Item_CoreBox_2Base)(this)).u_ComImg_CoreRankImage)).SetImageSpriteByIconStr((string)(((CBoardRarityConf)(cBoardRarityConf)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_00f0;
				}
				case 2:
					{
						characterCnt = _characterCnt;
						((Item_CoreBox_2)(this)).FreshCharacter((null));
						return;
					}
					IL_00f0:
					num = 2;
					break;
				}
			}
		}

		public void Recycle()
		{
		}

		public void SetOnlyShow()
		{
			((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((Item_CoreBox_2Base)(this)).u_ComImg_CheckMarkImage)).transform)).parent)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		public void SetSelect(bool isOn)
		{
			((ETTask)(((Item_CoreBox_2)(this)).SyncSetSelect(((isOn ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
			((Item_CoreBox_2)(this)).FreshCharacter((characterCnt));
		}

		[AsyncStateMachine(typeof(<SyncSetSelect>d__13))]
		public unsafe ETTask SyncSetSelect(bool isOn)
		{
			<SyncSetSelect>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.isOn = isOn;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
