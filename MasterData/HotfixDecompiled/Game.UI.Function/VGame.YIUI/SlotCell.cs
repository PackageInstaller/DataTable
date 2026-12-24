namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public class SlotCell : Image
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayUnlockAnime>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Transform UnlockCover;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0041;
						default:
							((GameObject)(((UnityEngine.Component)(UnlockCover)).gameObject)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((UIAnimationAdapter)(((GameObject)(((UnityEngine.Component)(UnlockCover)).gameObject)).GetComponent<UIAnimationAdapter>())).Play((string)("UI_Item_Unlockable_Unlock"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0041;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((GameObject)(((UnityEngine.Component)(UnlockCover)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_0041:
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

		[SerializeField]
		[HideInInspector]
		public Vector2_Int Index = Vector2_Int.zero;

		[SerializeField]
		public int Group;

		[SerializeField]
		public cfg.Board.ECellBuff BuffState;

		[SerializeField]
		public bool bHasLock;

		[SerializeField]
		public int unlockCost;

		public bool bReleaseLock;

		[SerializeField]
		private Image buffIcon;

		private UIStateBinder buffIconState;

		private bool useOriginalBuffIconColor;

		private bool showingRegionSprite;

		private Button clickBtn;

		[SerializeField]
		private cfg.Board.ESlotType _type;

		[SerializeField]
		[HideInInspector]
		public SkillBoard board;

		public bool bBuff => (uint)BuffState > (uint)(0);

		public cfg.Board.ESlotType SlotType
		{
			get
			{
				return _type;
			}
			set
			{
				_type = value;
				((Graphic)(this)).color = (Color.white);
				((SlotCell)(this)).FreshImg((((byte)(0))) != 0);
			}
		}

		private void InitializeGroupLabel()
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(textMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
					textMeshProUGUI = (TextMeshProUGUI)obj2;
					if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					obj = ((UnityEngine.Component)(this)).GetComponentInChildren<TextMeshProUGUI>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					break;
				default:
					if (((Transform)(((UnityEngine.Component)(this)).transform)).childCount <= ExprUtility.Multiply((-1691519837), (0)))
					{
						obj = null;
						break;
					}
					num = 0;
					continue;
				}
				obj2 = obj;
				num = 3;
			}
		}

		protected override void Awake()
		{
			int num = 4;
			Button button3 = default;
			int num5 = default;
			SlotCell slotCell3 = default;
			Button button2 = default;
			SlotCell slotCell = default;
			int num2 = default;
			while (true)
			{
				SlotCell slotCell2;
				int num4;
				Button button;
				int num3;
				switch (num)
				{
				case 2:
					((Behaviour)(button3)).enabled = (((byte)num5)) != 0;
					if (bHasLock)
					{
						slotCell3 = this;
						num = 5;
					}
					else
					{
						slotCell3 = this;
						num = 6;
					}
					continue;
				case 6:
					slotCell2 = slotCell3;
					num4 = 0;
					goto IL_0167;
				case 0:
					button = button2;
					num3 = 0;
					goto IL_0140;
				case 5:
					slotCell2 = slotCell3;
					num4 = (((bReleaseLock ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0167;
				case 1:
					button = button2;
					num3 = (((bReleaseLock ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0140;
				case 3:
					{
						((Graphic)(slotCell)).raycastTarget = (((byte)num2)) != 0;
						((UnityEngine.Events.UnityEvent)(((Button)(clickBtn)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickCell)));
						return;
					}
					IL_0140:
					num5 = num3;
					button3 = button;
					num = 2;
					continue;
					IL_0167:
					num2 = num4;
					slotCell = slotCell2;
					num = 3;
					continue;
				}
				((UIBehaviour)(this)).Awake();
				((Graphic)(this)).raycastTarget = (((byte)(0))) != 0;
				((SlotCell)(this)).InitializeGroupLabel();
				clickBtn = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetOrAddComponent<Button>();
				((UnityEventBase)(((Button)(clickBtn)).onClick)).RemoveAllListeners();
				((Selectable)(clickBtn)).transition = (Selectable.Transition)(0);
				Button button4 = clickBtn;
				if (bHasLock)
				{
					button2 = button4;
					num = 1;
				}
				else
				{
					button2 = button4;
					num = 0;
				}
			}
		}

		public void OnClickCell()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEvent<Vector2_Int>)(board.onClickLockCell)).Invoke((Index));
					return;
				}
				if (((SkillBoard)(board)).bCanEdite)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetData(CellData data, cfg.Board.ECellBuff buff, bool _bReleaseLock, bool useOriginalColor = false)
		{
			Group = data.group;
			BuffState = buff;
			useOriginalBuffIconColor = useOriginalColor;
			bHasLock = data.bHasLock;
			((SlotCell)(this)).SlotType = (cfg.Board.ESlotType)(data.type);
			bReleaseLock = _bReleaseLock;
		}

		public void SetLockState(bool bRelease)
		{
			bReleaseLock = bRelease;
		}

		public void SetSize(float w, float h)
		{
						goto __obf_state_71_default;
			__obf_state_71_1:
				if (((RectTransform)(((Graphic)(this)).rectTransform)).sizeDelta.y != h)
				{
					goto IL_0039;
				}
				return;
			__obf_state_71_0:
				((RectTransform)(((Graphic)(this)).rectTransform)).sizeDelta = (new Vector2(w, h));
				((Graphic)(this)).SetAllDirty();
				return;
			__obf_state_71_default:
				{
					if (((RectTransform)(((Graphic)(this)).rectTransform)).sizeDelta.x == w)
					{
						goto __obf_state_71_1;
					}
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_71_0;


		}

		public void SetPos(int x, int y, float w, float h, float space)
		{
			Index.x = x;
			Index.y = y;
			((RectTransform)(((Graphic)(this)).rectTransform)).anchorMin = (new Vector2(1913848805, 1908845755));
			((RectTransform)(((Graphic)(this)).rectTransform)).anchorMax = (new Vector2(1913848805, 1908845755));
			((RectTransform)(((Graphic)(this)).rectTransform)).pivot = (new Vector2(1913848805, 1908845755));
			((RectTransform)(((Graphic)(this)).rectTransform)).anchoredPosition = (new Vector2((float)y * w + space, ExprUtility.Subtract((ExprUtility.Multiply((ExprUtility.Multiply((-1), (x))), (h))), (space))));
		}

		public unsafe void FreshImg(bool bUnlock = false)
		{
			int num = 26;
			bool flag = default;
			int num3 = default;
			Transform transform = default;
			CSlotCell cSlotCell = default;
			Image image = default;
			Sprite sprite = default;
			string text = default;
			cfg.Board.CBoard cBoard = default;
			object obj2 = default;
			cfg.Board.ECellBuff buffState = default;
			object obj3 = default;
			(string, Color, int) tuple = default;
			int num6 = default;
			GameObject gameObject = default;
			while (true)
			{
				object obj;
				int num4;
				string text2;
				int num2;
				switch (num)
				{
				case 43:
					flag = (byte)num3 != 0;
					if (!showingRegionSprite)
					{
						goto IL_0310;
					}
					if (flag)
					{
						num = 41;
						break;
					}
					goto IL_05ec;
				case 36:
					((ETTask)(((SlotCell)(this)).PlayUnlockAnime((Transform)(transform)))).Coroutine();
					goto IL_0270;
				case 31:
					((UIStateBinder)(buffIconState)).ApplyState(((useOriginalBuffIconColor ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0294;
				case 7:
					buffIcon = ((SlotCell)(this)).CreateBuffIcon();
					goto IL_042a;
				default:
					cSlotCell = ((TbSlotCell)(((Tables)(CfgManager.tables)).TbSlotCell)).GetOrDefault((cfg.Board.ESlotType)((int)((SlotCell)(this)).SlotType));
					if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("LockIcon"))) == (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_0304;
				case 40:
					((Image)(this)).SetImageSpriteByIconStr((string)(((CSlotCell)(cSlotCell)).BG), (((byte)(0))) != 0, (((byte)(0))) != 0);
					if (!((GameObject)(((UnityEngine.Component)(transform)).gameObject)).activeSelf)
					{
						num = 12;
						break;
					}
					goto IL_0775;
				case 16:
					image = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("LockIcon")))).GetOrAddComponent<Image>();
					((Graphic)(image)).raycastTarget = (((byte)(0))) != 0;
					((Transform)(((UnityEngine.Component)(image)).transform)).SetSiblingIndex((1));
					if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("UnlockCover"))) == (UnityEngine.Object)(null))
					{
						num = 37;
						break;
					}
					goto IL_050d;
				case 21:
					if (((SkillBoard)(board)).UseMutedBuffIcon)
					{
						num = 31;
						break;
					}
					goto IL_0294;
				case 8:
					sprite = BoardRegionIconHelper.LoadIcon((string)(text));
					goto IL_0842;
				case 0:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((Behaviour)(clickBtn)).enabled = (((byte)(1))) != 0;
					num = ((!(UnityEngine.Object)(board.UnlockCoverGo) != (UnityEngine.Object)(null)) ? 32 : 40);
					break;
				case 33:
					((GameObject)(((UnityEngine.Component)(buffIcon)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("UnlockCover"));
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (board.boardData != null)
					{
						num = 46;
						break;
					}
					obj = null;
					goto IL_0d3a;
				case 44:
					cBoard = (cfg.Board.CBoard)obj2;
					buffState = BuffState;
					num = ((!bHasLock) ? 19 : 45);
					break;
				case 11:
					((Image)(buffIcon)).sprite = (Sprite)(sprite);
					((GameObject)(((UnityEngine.Component)(buffIcon)).gameObject)).SetActive((((UnityEngine.Object)(sprite) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 19:
					num4 = 0;
					goto IL_0d48;
				case 6:
					if (((SlotCell)(this)).bBuff)
					{
						num = 24;
						break;
					}
					goto IL_0781;
				case 23:
					text2 = ((cfg.Board.CCellBuff)(((cfg.Board.TbCellBuff)(((Tables)(CfgManager.tables)).TbCellBuff)).GetOrDefault((cfg.Board.ECellBuff)((int)buffState)))).Icon;
					goto IL_0d56;
				case 24:
					if (!(text == "") || flag)
					{
						num = 13;
						break;
					}
					goto IL_0781;
				case 35:
					if ((UnityEngine.Object)(board.UnlockCoverGo) != (UnityEngine.Object)(null))
					{
						num = 36;
						break;
					}
					goto IL_0270;
				case 29:
					text = (string)obj3;
					if (((SkillBoard)(board)).TryGetRegionIcon((Index), out *((string IconName, Color Color, int FeatureId)*)((UIntPtr)(&tuple))))
					{
						num = 27;
						break;
					}
					goto IL_07d3;
				case 41:
					if (((SlotCell)(this)).bBuff)
					{
						goto IL_0310;
					}
					goto IL_05ec;
				case 5:
					((Image)(buffIcon)).sprite = (Sprite)(null);
					showingRegionSprite = (byte)(0) != 0;
					goto IL_0310;
				case 18:
				{
					GameObject gameObject2 = new GameObject();
					((Transform)(((GameObject)(gameObject2)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					((Transform)(((GameObject)(gameObject2)).transform)).localScale = (Vector3.one);
					((Transform)(((GameObject)(gameObject2)).transform)).localPosition = (Vector3.zero);
					((UnityEngine.Object)(((GameObject)(gameObject2)).transform)).name = (string)("LockIcon");
					RectTransform rectTransform2 = ((GameObject)(gameObject2)).AddComponent<RectTransform>();
					((RectTransform)(rectTransform2)).anchorMin = (new Vector2(1913848805, 1913848805));
					((RectTransform)(rectTransform2)).anchorMax = (new Vector2(1908845755, 1908845755));
					((RectTransform)(rectTransform2)).pivot = (new Vector2(1913848805, 1913848805));
					((RectTransform)(rectTransform2)).offsetMax = (Vector2.zero);
					((RectTransform)(rectTransform2)).offsetMin = (Vector2.zero);
					goto IL_0304;
				}
				case 10:
				{
					int num5 = num6;
					((Image)(image)).SetImageSpriteByIconStr((string)(((CSlotCell)(cSlotCell)).LockIcon), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (num5 == 0)
					{
						if (bUnlock)
						{
							num = 35;
							break;
						}
						goto IL_0270;
					}
					num = 38;
					break;
				}
				case 42:
					gameObject = new GameObject();
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
					goto IL_0589;
				case 14:
					gameObject = ((SkillBoard)(board)).CreateUnlockCoverGo((Transform)(((UnityEngine.Component)(this)).transform));
					goto IL_0589;
				case 45:
					num4 = (((bReleaseLock ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0d48;
				case 28:
					if ((UnityEngine.Object)(buffIcon) != (UnityEngine.Object)(null))
					{
						num = 33;
						break;
					}
					return;
				case 39:
					num2 = (useOriginalBuffIconColor ? 1 : 0);
					goto IL_0d64;
				case 25:
					text2 = ((cfg.Board.CBoard)(cBoard)).BoardIcon;
					goto IL_0d56;
				case 2:
					sprite = BoardRegionIconHelper.LoadIcon((string)(tuple.Item1));
					showingRegionSprite = (UnityEngine.Object)(sprite) != (UnityEngine.Object)(null);
					num = ((!(UnityEngine.Object)(sprite)) ? 8 : 9);
					break;
				case 37:
					num = ((!(UnityEngine.Object)(board.UnlockCoverGo) != (UnityEngine.Object)(null)) ? 42 : 14);
					break;
				case 12:
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((UIAnimationAdapter)(((UnityEngine.Component)(transform)).GetComponent<UIAnimationAdapter>())).Play((string)("UI_Item_Unlockable_Loop"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					goto IL_0775;
				case 22:
					((Image)(buffIcon)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(buffIcon)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 17:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Behaviour)(clickBtn)).enabled = (((byte)(0))) != 0;
					((Image)(this)).SetImageSpriteByIconStr((string)(((CSlotCell)(cSlotCell)).LockBG), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					goto IL_0775;
				case 13:
					if ((UnityEngine.Object)(buffIcon) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_042a;
				case 9:
					((Graphic)(buffIcon)).color = (tuple.Item2);
					goto IL_0842;
				case 27:
					if (((SkillBoard)(board)).UseMutedBuffIcon)
					{
						num = 39;
						break;
					}
					goto IL_07d3;
				case 32:
					((Image)(this)).SetImageSpriteByIconStr((string)(((CSlotCell)(cSlotCell)).CanUnlock), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					goto IL_0775;
				case 46:
					obj = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((board.boardData.BoardID));
					goto IL_0d3a;
				case 38:
					if (((SkillBoard)(board)).bCanEdite)
					{
						num = 34;
						break;
					}
					goto IL_07c7;
				case 15:
					((Graphic)(this)).raycastTarget = ((((Behaviour)(clickBtn)).enabled ? ((byte)1) : ((byte)0))) != 0;
					num = ((buffState != (cfg.Board.ECellBuff)(1) || cBoard == null) ? 23 : 25);
					break;
				case 4:
					num2 = 0;
					goto IL_0d64;
				case 34:
					if (((SkillBoard)(board)).HasAvailableCellUnlock)
					{
						num = 20;
						break;
					}
					goto IL_07c7;
				case 20:
					if (((SkillBoard)(board)).IsLinkToReleaseCell((Index)))
					{
						num = 0;
						break;
					}
					goto IL_07c7;
				case 30:
					((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)(0))) != 0);
					((Behaviour)(clickBtn)).enabled = (((byte)(0))) != 0;
					((Image)(this)).SetImageSpriteByIconStr((string)(((CSlotCell)(cSlotCell)).BG), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0775;
				case 1:
					{
						((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
						((Transform)(((GameObject)(gameObject)).transform)).localPosition = (Vector3.zero);
						((UnityEngine.Object)(((GameObject)(gameObject)).transform)).name = (string)("UnlockCover");
						RectTransform rectTransform = YIUIFramework.GameObjectExtensions.GetOrAddComponent<RectTransform>((GameObject)(gameObject));
						((RectTransform)(rectTransform)).anchorMin = (new Vector2(1913848805, 1913848805));
						((RectTransform)(rectTransform)).anchorMax = (new Vector2(1908845755, 1908845755));
						((RectTransform)(rectTransform)).pivot = (new Vector2(1913848805, 1913848805));
						((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
						((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
						goto IL_050d;
					}
					IL_0d3a:
					obj2 = obj;
					num = 44;
					break;
					IL_042a:
					num = 21;
					break;
					IL_07c7:
					num = 17;
					break;
					IL_0294:
					num = (flag ? 2 : 22);
					break;
					IL_05ec:
					num = 5;
					break;
					IL_0842:
					num = 11;
					break;
					IL_0d64:
					num3 = num2;
					num = 43;
					break;
					IL_0310:
					num = 6;
					break;
					IL_0589:
					num = 1;
					break;
					IL_050d:
					num = 3;
					break;
					IL_07d3:
					num = 4;
					break;
					IL_0270:
					num = 30;
					break;
					IL_0775:
					num = 15;
					break;
					IL_0d56:
					obj3 = text2;
					num = 29;
					break;
					IL_0781:
					num = 28;
					break;
					IL_0d48:
					num6 = num4;
					num = 10;
					break;
					IL_0304:
					num = 16;
					break;
				}
			}
		}

		private Image CreateBuffIcon()
		{
			int num = 2;
			Item_SlotBuffIcon item_SlotBuffIcon = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					item_SlotBuffIcon = YIUIFactory.InstantiateResetToFullScreen<Item_SlotBuffIcon>((RectTransform)(((Graphic)(this)).rectTransform));
					if (item_SlotBuffIcon != null)
					{
						num = 4;
						break;
					}
					obj = null;
					goto IL_00f5;
				case 5:
					throw new InvalidOperationException("Item_SlotBuffIcon is missing its bound Image.");
				case 0:
					num = ((!(UnityEngine.Object)(obj2) == (UnityEngine.Object)(null)) ? 3 : 5);
					break;
				case 3:
					((Transform)(item_SlotBuffIcon.OwnerRectTransform)).SetSiblingIndex((0));
					buffIconState = ((Item_SlotBuffIconBase)(item_SlotBuffIcon)).u_ComBuffIconState;
					return ((Item_SlotBuffIconBase)(item_SlotBuffIcon)).u_ComBuffIconImage;
				default:
					num = (((SkillBoard)(board)).UseMutedBuffIcon ? 6 : 1);
					break;
				case 4:
					obj = ((Item_SlotBuffIconBase)(item_SlotBuffIcon)).u_ComBuffIconImage;
					goto IL_00f5;
				case 1:
					{
						System.Type[] array = new System.Type[1];
						array[0] = typeof(RectTransform);
						Image image = ((GameObject)(new GameObject("BuffIcon", array))).AddComponent<Image>();
						((Transform)(((Graphic)(image)).rectTransform)).SetParent((Transform)(((Graphic)(this)).rectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((RectTransform)(((Graphic)(image)).rectTransform)).pivot = (Vector2.zero);
						((RectTransform)(((Graphic)(image)).rectTransform)).ResetToFullScreen();
						((Transform)(((Graphic)(image)).rectTransform)).SetSiblingIndex((ExprUtility.Multiply((-1691519837), (0))));
						((Graphic)(image)).raycastTarget = (((byte)(0))) != 0;
						return image;
					}
					IL_00f5:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayUnlockAnime>d__27))]
		public unsafe ETTask PlayUnlockAnime(Transform UnlockCover)
		{
			<PlayUnlockAnime>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.UnlockCover = UnlockCover;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Fresh()
		{
			int num = 1;
			CellData cellData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cellData = new CellData();
					cellData.type = (int)_type;
					cellData.group = Group;
					cellData.buffState = BuffState;
					cellData.bHasLock = bHasLock;
					if ((UnityEngine.Object)(board) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((SkillBoard)(board)).ChangeData((Index), (CellData)(cellData));
					return;
				}
				num = 0;
			}
		}

		public unsafe void Fill(UnityEngine.Vector2Int size)
		{
			int num = 9;
			int num3 = default;
			int num2 = default;
			CellData cellData = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((num3 >= ((UnityEngine.Vector2Int*)((nint)(&size)))->y) ? 8 : 6);
					continue;
				case 3:
					num3 += 1;
					goto IL_003a;
				case 0:
					if (num2 >= ((UnityEngine.Vector2Int*)((nint)(&size)))->x)
					{
						return;
					}
					num = 7;
					continue;
				case 7:
					num3 = 0;
					goto IL_003a;
				case 1:
					if (((UnityEngine.Vector2Int*)((nint)(&size)))->x > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 8:
					num2 += 1;
					goto IL_01ce;
				case 6:
					if (num2 + num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 10;
						continue;
					}
					goto IL_0095;
				case 10:
					((SkillBoard)(board)).ChangeData((new Vector2_Int(Index.x + num2, Index.y + num3)), (CellData)(cellData));
					goto IL_0095;
				case 4:
					num2 = 0;
					goto IL_01ce;
				case 2:
					{
						if (((UnityEngine.Vector2Int*)((nint)(&size)))->y > 0)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0095:
					num = 3;
					continue;
					IL_01ce:
					num = 0;
					continue;
					IL_003a:
					num = 5;
					continue;
				}
				cellData = new CellData();
				cellData.type = (int)_type;
				cellData.group = Group;
				cellData.buffState = BuffState;
				cellData.bHasLock = bHasLock;
				if ((UnityEngine.Object)(board) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
