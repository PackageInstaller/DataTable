namespace VGame.YIUI.Common
{
	public sealed class Item_StyleCardSmall_2 : Item_StyleCardSmall_2Base, IUIElement<Item_StyleData>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass19_0
		{
			public Item_StyleCardSmall_2 <>4__this;

			public Action<bool, int, int, bool> onToggleChanged;

			public int characterId;

			public bool isLocked;

			internal void <SetupToggle>b__0(bool value)
			{
				int num;
				if (value)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0086;
				IL_0086:
				num = 2;
				goto IL_0008;
				IL_0008:
				Action<bool, int, int, bool> action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
					{
						((Item_StyleCardSmall_2)(<>4__this)).SetSelectState(((value ? ((byte)1) : ((byte)0))) != 0);
						Action<bool, int, int, bool> action2 = onToggleChanged;
						if (action2 == null)
						{
							action = action2;
							num = 3;
						}
						else
						{
							action = action2;
							num = 0;
						}
						continue;
					}
					case 3:
						return;
					case 0:
						action(value, characterId, <>4__this.StyleID, isLocked);
						return;
					}
					break;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30060), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
				goto IL_0086;
			}
		}

		private CCharacterStyle _styleCfg;

		public int StyleID;

		private bool bShowDetail;

		private bool isLock;

		private bool isSelect;

		private Action<bool, int, int, bool> onShowDetail;

		private Action<RectTransform, string, string> _onTips;

		private int index;

		protected override void Initialize()
		{
			((UnityEventBase)(((Button)(((Item_StyleCardSmall_2Base)(this)).u_ComTipButtonButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_StyleCardSmall_2Base)(this)).u_ComTipButtonButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickLockTips)));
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEventBase)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle.onValueChanged)).RemoveAllListeners();
					return;
				}
				if ((UnityEngine.Object)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void RefreshData(int characterId, int styleId, int curStyle, bool isUnlock, bool bShowDetail, ToggleGroup group, Action<bool, int, int, bool> onToggleChanged = null, bool isRoundedCorner = false, int? previewStyle = null, bool useBoardBaseplate = false, bool showStyleLink = false)
		{
			int num = 1;
			Item_StyleCardSmall_2 item_StyleCardSmall_16 = default;
			int num20 = default;
			bool hasValue = default;
			int num21 = default;
			Action<bool, int, int, bool> action2 = default;
			int num22 = default;
			ToggleGroup toggleGroup2 = default;
			int num23 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_17 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_9 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_10 = default;
			int num15 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_14 = default;
			GameObject gameObject5 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_5 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_7 = default;
			int? num12 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_12 = default;
			CCharacterStyle cCharacterStyle3 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_11 = default;
			int num18 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_20 = default;
			GameObject gameObject3 = default;
			GameObject gameObject7 = default;
			int num26 = default;
			EBaseplate eBaseplate = default;
			int num17 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_ = default;
			CCharacterStyle cCharacterStyle = default;
			int num4 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_8 = default;
			int num14 = default;
			Item_StyleCardSmall_2 item_StyleCardSmall_3 = default;
			int num7 = default;
			ToggleGroup toggleGroup = default;
			int num8 = default;
			Action<bool, int, int, bool> action = default;
			int num9 = default;
			int num10 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				Item_StyleCardSmall_2 item_StyleCardSmall_18;
				int num24;
				Item_StyleCardSmall_2 item_StyleCardSmall_21;
				int num27;
				ToggleGroup toggleGroup3;
				int num28;
				Action<bool, int, int, bool> action3;
				int num29;
				int num30;
				GameObject gameObject4;
				int num6;
				Item_StyleCardSmall_2 item_StyleCardSmall_4;
				int num11;
				Item_StyleCardSmall_2 item_StyleCardSmall_6;
				int num13;
				Item_StyleCardSmall_2 item_StyleCardSmall_2;
				CCharacterStyle cCharacterStyle2;
				int num5;
				GameObject gameObject2;
				int num3;
				Item_StyleCardSmall_2 item_StyleCardSmall_19;
				int num25;
				int num16;
				switch (num)
				{
				case 17:
				{
					Item_StyleCardSmall_2 item_StyleCardSmall_15 = item_StyleCardSmall_16;
					int num19 = num20;
					bool flag = isSelect;
					if (hasValue)
					{
						num21 = (flag ? 1 : 0);
						action2 = onToggleChanged;
						num22 = characterId;
						toggleGroup2 = group;
						num23 = num19;
						item_StyleCardSmall_17 = item_StyleCardSmall_15;
						num = 11;
					}
					else
					{
						num21 = (flag ? 1 : 0);
						action2 = onToggleChanged;
						num22 = characterId;
						toggleGroup2 = group;
						num23 = num19;
						item_StyleCardSmall_17 = item_StyleCardSmall_15;
						num = 12;
					}
					break;
				}
				case 4:
					item_StyleCardSmall_18 = item_StyleCardSmall_9;
					num24 = 1;
					goto IL_055e;
				case 7:
					((Item_StyleCardSmall_2Base)(item_StyleCardSmall_10)).ApplyStateIsBattle((Item_StyleCardSmall_2Base.EIsBattle)(num15));
					num = ((isRoundedCorner | useBoardBaseplate) ? 20 : 30);
					break;
				case 12:
					item_StyleCardSmall_21 = item_StyleCardSmall_17;
					num27 = num23;
					toggleGroup3 = toggleGroup2;
					num28 = num22;
					action3 = action2;
					num29 = num21;
					num30 = 0;
					goto IL_059e;
				case 31:
					item_StyleCardSmall_18 = item_StyleCardSmall_14;
					num24 = 0;
					goto IL_055e;
				case 23:
					gameObject4 = gameObject5;
					num6 = 0;
					goto IL_05d4;
				case 22:
				{
					Item_StyleCardSmall_2 item_StyleCardSmall_13 = item_StyleCardSmall_9;
					if (hasValue)
					{
						item_StyleCardSmall_14 = item_StyleCardSmall_13;
						num = 18;
					}
					else
					{
						item_StyleCardSmall_14 = item_StyleCardSmall_13;
						num = 31;
					}
					break;
				}
				case 25:
					item_StyleCardSmall_4 = item_StyleCardSmall_5;
					num11 = curStyle;
					goto IL_04ea;
				case 24:
					item_StyleCardSmall_6 = item_StyleCardSmall_7;
					num13 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_047e;
				case 5:
					item_StyleCardSmall_4 = item_StyleCardSmall_5;
					num11 = num12.GetValueOrDefault();
					goto IL_04ea;
				case 14:
					item_StyleCardSmall_2 = item_StyleCardSmall_12;
					cCharacterStyle2 = cCharacterStyle3;
					num5 = 3;
					goto IL_04bc;
				case 16:
					item_StyleCardSmall_11.isSelect = num18 == styleId;
					if (!isUnlock)
					{
						item_StyleCardSmall_20 = this;
						num = 8;
					}
					else
					{
						item_StyleCardSmall_20 = this;
						num = 32;
					}
					break;
				case 2:
					gameObject2 = gameObject3;
					num3 = (isSelect ? 1 : 0);
					goto IL_0600;
				case 13:
				{
					((GameObject)(gameObject7)).SetActive((((byte)num26)) != 0);
					GameObject gameObject8 = ((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComStyleLinkRectTransform)).gameObject;
					if (ExprUtility.Or((hasValue ? 1 : 0), (showStyleLink ? 1 : 0)) != 0)
					{
						gameObject3 = gameObject8;
						num = 2;
					}
					else
					{
						gameObject3 = gameObject8;
						num = 21;
					}
					break;
				}
				case 3:
					item_StyleCardSmall_6 = item_StyleCardSmall_7;
					num13 = 1;
					goto IL_047e;
				case 11:
					item_StyleCardSmall_21 = item_StyleCardSmall_17;
					num27 = num23;
					toggleGroup3 = toggleGroup2;
					num28 = num22;
					action3 = action2;
					num29 = num21;
					num30 = (((isUnlock ? 1 : 0) == 0) ? 1 : 0);
					goto IL_059e;
				case 32:
					item_StyleCardSmall_19 = item_StyleCardSmall_20;
					num25 = 0;
					goto IL_0516;
				case 27:
				{
					CCharacterStyle styleCfg = _styleCfg;
					if (eBaseplate != (EBaseplate)(1))
					{
						cCharacterStyle3 = styleCfg;
						item_StyleCardSmall_12 = this;
						num = 14;
					}
					else
					{
						cCharacterStyle3 = styleCfg;
						item_StyleCardSmall_12 = this;
						num = 26;
					}
					break;
				}
				case 18:
					item_StyleCardSmall_18 = item_StyleCardSmall_14;
					num24 = (isSelect ? 1 : 0);
					goto IL_055e;
				case 8:
					item_StyleCardSmall_19 = item_StyleCardSmall_20;
					num25 = 1;
					goto IL_0516;
				default:
					StyleID = styleId;
					this.bShowDetail = bShowDetail;
					_styleCfg = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((characterId), (styleId));
					onShowDetail = onToggleChanged;
					isSelect = (byte)(0) != 0;
					if (!isRoundedCorner)
					{
						item_StyleCardSmall_7 = this;
						num = 24;
					}
					else
					{
						item_StyleCardSmall_7 = this;
						num = 3;
					}
					break;
				case 29:
					((Item_StyleCardSmall_2)(this)).UpdateNormal((CCharacterStyle)(_styleCfg));
					hasValue = previewStyle.HasValue;
					num12 = previewStyle;
					if (!num12.HasValue)
					{
						item_StyleCardSmall_5 = this;
						num = 25;
					}
					else
					{
						item_StyleCardSmall_5 = this;
						num = 5;
					}
					break;
				case 20:
					num16 = 0;
					goto IL_048e;
				case 26:
					item_StyleCardSmall_2 = item_StyleCardSmall_12;
					cCharacterStyle2 = cCharacterStyle3;
					num5 = 4;
					goto IL_04bc;
				case 28:
					eBaseplate = (EBaseplate)num17;
					((Item_StyleCardSmall_2Base)(this)).ApplyStateBaseplate((Item_StyleCardSmall_2Base.EBaseplate)((int)eBaseplate));
					if (_styleCfg != null)
					{
						num = 6;
						break;
					}
					goto IL_016a;
				case 30:
					num16 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_048e;
				case 10:
					((Item_StyleCardSmall_2)(item_StyleCardSmall_)).UpdateUnknown((CCharacterStyle)(cCharacterStyle), (Item_StyleCardSmall_2Base.EColor)(num4));
					((Item_StyleCardSmall_2)(this)).SetupToggle((((byte)(0))) != 0, (ToggleGroup)(null), (characterId), (Action<bool, int, int, bool>)(null), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 9:
					((Item_StyleCardSmall_2)(item_StyleCardSmall_8)).SetLockState((num14), (null));
					((Item_StyleCardSmall_2)(this)).SetSelectState(((isSelect ? ((byte)1) : ((byte)0))) != 0);
					if (!(bShowDetail | isUnlock))
					{
						item_StyleCardSmall_9 = this;
						num = 22;
					}
					else
					{
						item_StyleCardSmall_9 = this;
						num = 4;
					}
					break;
				case 0:
				{
					((Item_StyleCardSmall_2)(item_StyleCardSmall_3)).SetupToggle((((byte)num7)) != 0, (ToggleGroup)(toggleGroup), (num8), (Action<bool, int, int, bool>)(action), (((byte)num9)) != 0, (((byte)num10)) != 0);
					GameObject gameObject6 = ((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComActiveCheckRectTransform)).gameObject;
					if (hasValue)
					{
						gameObject5 = gameObject6;
						num = 19;
					}
					else
					{
						gameObject5 = gameObject6;
						num = 23;
					}
					break;
				}
				case 19:
					gameObject4 = gameObject5;
					num6 = ((curStyle == styleId) ? 1 : 0);
					goto IL_05d4;
				case 6:
					if (styleId > 0)
					{
						num = 29;
						break;
					}
					goto IL_016a;
				case 21:
					gameObject2 = gameObject3;
					num3 = 0;
					goto IL_0600;
				case 15:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_04bc:
					num4 = num5;
					cCharacterStyle = cCharacterStyle2;
					item_StyleCardSmall_ = item_StyleCardSmall_2;
					num = 10;
					break;
					IL_047e:
					num15 = num13;
					item_StyleCardSmall_10 = item_StyleCardSmall_6;
					num = 7;
					break;
					IL_04ea:
					num18 = num11;
					item_StyleCardSmall_11 = item_StyleCardSmall_4;
					num = 16;
					break;
					IL_016a:
					num = 27;
					break;
					IL_048e:
					num17 = num16;
					num = 28;
					break;
					IL_05d4:
					num26 = num6;
					gameObject7 = gameObject4;
					num = 13;
					break;
					IL_0516:
					num14 = num25;
					item_StyleCardSmall_8 = item_StyleCardSmall_19;
					num = 9;
					break;
					IL_059e:
					num10 = num30;
					num9 = num29;
					action = action3;
					num8 = num28;
					toggleGroup = toggleGroup3;
					num7 = num27;
					item_StyleCardSmall_3 = item_StyleCardSmall_21;
					num = 0;
					break;
					IL_0600:
					num2 = num3;
					gameObject = gameObject2;
					num = 15;
					break;
					IL_055e:
					num20 = num24;
					item_StyleCardSmall_16 = item_StyleCardSmall_18;
					num = 17;
					break;
				}
			}
		}

		public void SetIndex(int idx)
		{
			index = idx;
		}

		public void SetSelectState(bool selected)
		{
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComSelectRectTransform)).gameObject)).Active(((selected ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetLockState(int state, EIsLock? visualState = null)
		{
			int num = 12;
			GameObject gameObject4 = default;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject5;
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 2:
					gameObject5 = gameObject4;
					if (state != (1))
					{
						goto IL_0199;
					}
					goto IL_01d5;
				case 1:
					((Item_StyleCardSmall_2Base)(this)).ApplyStateIsLock((Item_StyleCardSmall_2Base.EIsLock)((int)visualState.Value));
					goto IL_016a;
				case 5:
					gameObject5 = gameObject4;
					if (state != 0)
					{
						goto IL_01b1;
					}
					goto IL_01d5;
				case 9:
				{
					GameObject gameObject6 = gameObject4;
					if (_onTips != null)
					{
						gameObject3 = gameObject6;
						num = 7;
					}
					else
					{
						gameObject3 = gameObject6;
						num = 0;
					}
					break;
				}
				case 0:
					gameObject2 = gameObject3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e1;
				case 13:
					gameObject5 = gameObject4;
					if (isSelect)
					{
						goto IL_018d;
					}
					goto IL_0199;
				case 10:
					((Item_StyleCardSmall_2Base)(this)).ApplyStateIsLock((Item_StyleCardSmall_2Base.EIsLock)(state));
					goto IL_016a;
				default:
					isLock = (uint)state > (uint)(0);
					num = (visualState.HasValue ? 1 : 10);
					break;
				case 11:
					gameObject5 = gameObject4;
					if (bShowDetail)
					{
						gameObject4 = gameObject5;
						num = 13;
						break;
					}
					goto IL_018d;
				case 4:
					gameObject5 = ((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComTipButtonButton)).gameObject;
					if (state != 2)
					{
						gameObject4 = gameObject5;
						num = 11;
						break;
					}
					goto IL_01d5;
				case 6:
					gameObject5 = gameObject4;
					if (isSelect)
					{
						gameObject4 = gameObject5;
						num = 5;
						break;
					}
					goto IL_01b1;
				case 8:
					gameObject2 = gameObject4;
					num3 = 1;
					goto IL_01e1;
				case 7:
					gameObject2 = gameObject3;
					num3 = ((state == 0) ? 1 : 0);
					goto IL_01e1;
				case 3:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_01b1:
					gameObject4 = gameObject5;
					num = 9;
					break;
					IL_016a:
					num = 4;
					break;
					IL_018d:
					gameObject4 = gameObject5;
					num = 2;
					break;
					IL_01e1:
					num2 = num3;
					gameObject = gameObject2;
					num = 3;
					break;
					IL_0199:
					gameObject4 = gameObject5;
					num = 6;
					break;
					IL_01d5:
					gameObject4 = gameObject5;
					num = 8;
					break;
				}
			}
		}

		public void SetColorState(EStyleTag tag)
		{
			int num = ((tag == EStyleTag.Tank) ? 1 : 4);
			EColor eColor = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((tag == (EStyleTag)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 0);
					break;
				case 1:
					eColor = (EColor)ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0048;
				case 3:
					eColor = (EColor)2;
					goto IL_0048;
				case 0:
					eColor = (EColor)(0);
					goto IL_0048;
				case 2:
					{
						((Item_StyleCardSmall_2Base)(this)).ApplyStateColor((Item_StyleCardSmall_2Base.EColor)((int)eColor));
						return;
					}
					IL_0048:
					num = 2;
					break;
				}
			}
		}

		public void SetData(Item_StyleData data, int idx)
		{
			index = idx;
			((Item_StyleCardSmall_2)(this)).RefreshData((data.characterId), (data.styleId), (data.styleId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (ToggleGroup)(null), (Action<bool, int, int, bool>)(null), (((byte)(0))) != 0, (null), (((byte)(0))) != 0, (((byte)(0))) != 0);
		}

		private void SetupToggle(bool interactable, ToggleGroup group, int characterId, Action<bool, int, int, bool> onToggleChanged, bool isOn = false, bool isLocked = false)
		{
			int num = 3;
			<>c__DisplayClass19_0 obj = default;
			Toggle toggle2 = default;
			Toggle toggle3 = default;
			object obj2 = default;
			while (true)
			{
				Toggle toggle4;
				object obj3;
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass19_0();
					obj.<>4__this = this;
					obj.onToggleChanged = onToggleChanged;
					obj.characterId = characterId;
					obj.isLocked = isLocked;
					if ((UnityEngine.Object)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 5:
					toggle4 = toggle2;
					obj3 = null;
					goto IL_01f1;
				case 1:
					if ((UnityEngine.Object)(group) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_0073;
				case 7:
					toggle4 = toggle2;
					obj3 = group;
					goto IL_01f1;
				case 6:
					if (obj.onToggleChanged == null)
					{
						num = 0;
						break;
					}
					goto IL_0073;
				case 2:
					((Toggle)(toggle3)).group = (ToggleGroup)(obj2);
					((UnityEventBase)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle.onValueChanged)).RemoveAllListeners();
					((Selectable)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle)).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
					((Toggle)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle)).SetIsOnWithoutNotify((((byte)ExprUtility.And((interactable ? 1 : 0), (isOn ? 1 : 0)))) != 0);
					((Item_StyleCardSmall_2)(this)).SetSelectState((((interactable & isOn) ? ((byte)1) : ((byte)0))) != 0);
					if (interactable)
					{
						num = 4;
						break;
					}
					return;
				case 0:
					((UnityEventBase)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle.onValueChanged)).RemoveAllListeners();
					((Toggle)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle)).group = (ToggleGroup)(null);
					((Selectable)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle)).interactable = (((byte)(0))) != 0;
					((Toggle)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle)).SetIsOnWithoutNotify((((byte)(0))) != 0);
					return;
				case 8:
				{
					Toggle toggle = ((Item_StyleCardSmall_2Base)(this)).u_ComToggle;
					if (!interactable)
					{
						toggle2 = toggle;
						num = 5;
					}
					else
					{
						toggle2 = toggle;
						num = 7;
					}
					break;
				}
				case 4:
					{
						((UnityEvent<bool>)(((Item_StyleCardSmall_2Base)(this)).u_ComToggle.onValueChanged)).AddListener((UnityAction<bool>)(new UnityAction<bool>(obj.<SetupToggle>b__0)));
						return;
					}
					IL_0073:
					num = 8;
					break;
					IL_01f1:
					obj2 = obj3;
					toggle3 = toggle4;
					num = 2;
					break;
				}
			}
		}

		private void UpdateNormal(CCharacterStyle cfg)
		{
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComImg_IconShadowImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((ETTask)(((Image)(((Item_StyleCardSmall_2Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(cfg)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
			((ETTask)(((Image)(((Item_StyleCardSmall_2Base)(this)).u_ComImg_IconShadowImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(cfg)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
			((TMP_Text)(((Item_StyleCardSmall_2Base)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CCharacterStyle)(cfg)).Name);
			((Item_StyleCardSmall_2)(this)).SetColorState((EStyleTag)((int)((CCharacterStyle)(cfg)).Tag));
			((Item_StyleCardSmall_2)(this)).RefreshProfessionIcons((CCharacterStyle)(cfg));
		}

		private void UpdateUnknown(CCharacterStyle cfg, EColor color)
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI6 = default;
			object obj4 = default;
			object obj = default;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				object obj2;
				TextMeshProUGUI textMeshProUGUI5;
				object obj3;
				switch (num)
				{
				case 3:
					textMeshProUGUI4 = textMeshProUGUI3;
					obj2 = ((CCharacterStyle)(cfg)).Name;
					goto IL_0076;
				case 0:
					textMeshProUGUI4 = textMeshProUGUI3;
					obj2 = null;
					goto IL_0076;
				case 1:
					textMeshProUGUI5 = textMeshProUGUI6;
					obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						textMeshProUGUI = textMeshProUGUI5;
						num = 5;
						break;
					}
					goto IL_0090;
				case 5:
					textMeshProUGUI5 = textMeshProUGUI;
					obj3 = string.Empty;
					goto IL_0090;
				default:
				{
					TextMeshProUGUI textMeshProUGUI2 = ((Item_StyleCardSmall_2Base)(this)).u_ComTxt_NameTextMeshProUGUI;
					if (cfg == null)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 0;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 3;
					}
					break;
				}
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComImg_IconShadowImage)).gameObject)).SetActive((((byte)(0))) != 0);
						((Item_StyleCardSmall_2Base)(this)).ApplyStateColor((Item_StyleCardSmall_2Base.EColor)((int)color));
						((Item_StyleCardSmall_2)(this)).RefreshProfessionIcons((CCharacterStyle)(null));
						((Item_StyleCardSmall_2)(this)).SetLockState((2), (null));
						((Item_StyleCardSmall_2)(this)).SetSelectState((((byte)(0))) != 0);
						return;
					}
					IL_0076:
					obj4 = obj2;
					textMeshProUGUI6 = textMeshProUGUI4;
					num = 1;
					break;
					IL_0090:
					obj = obj3;
					textMeshProUGUI = textMeshProUGUI5;
					num = 2;
					break;
				}
			}
		}

		private void RefreshProfessionIcons(CCharacterStyle cfg)
		{
			int num = 1;
			EStyleTag[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					EStyleTag eStyleTag = array[num2];
					((Item_StyleCardSmall_2)(this)).ShowProfessionIcon((EStyleTag)((int)eStyleTag));
					num2 += 1;
					goto IL_0160;
				}
				case 4:
					((Item_StyleCardSmall_2)(this)).ShowProfessionIcon((EStyleTag)((int)((CCharacterStyle)(cfg)).Tag));
					if (((CCharacterStyle)(cfg)).ExtraProfessionTags != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					array = ((CCharacterStyle)(cfg)).ExtraProfessionTags;
					num2 = 0;
					goto IL_0160;
				case 0:
					{
						if (num2 < array.Length)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_0160:
					num = 0;
					continue;
				}
				((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComIcon_1Image)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComIcon_2Image)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_2Base)(this)).u_ComIcon_3Image)).gameObject)).SetActive((((byte)(0))) != 0);
				if (cfg == null)
				{
					return;
				}
				num = 4;
			}
		}

		private void ShowProfessionIcon(EStyleTag tag)
		{
			Image image = default;
			int num;
			Image image2 = default;
			switch (tag)
			{
			default:
				image = null;
				goto IL_002b;
			case EStyleTag.Healer:
				num = 0;
				goto IL_000b;
			case EStyleTag.DPS:
				num = 2;
				goto IL_000b;
			case EStyleTag.Tank:
				{
					num = 1;
					goto IL_000b;
				}
				IL_002b:
				num = 5;
				goto IL_000b;
				IL_000b:
				while (true)
				{
					switch (num)
					{
					case 1:
						image = ((Item_StyleCardSmall_2Base)(this)).u_ComIcon_3Image;
						break;
					case 4:
						if (((GameObject)(((UnityEngine.Component)(image2)).gameObject)).activeSelf)
						{
							return;
						}
						num = 3;
						continue;
					default:
						image = ((Item_StyleCardSmall_2Base)(this)).u_ComIcon_1Image;
						break;
					case 0:
						image = ((Item_StyleCardSmall_2Base)(this)).u_ComIcon_2Image;
						break;
					case 5:
						image2 = image;
						if (!(UnityEngine.Object)(image2) == (UnityEngine.Object)(null))
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						((Transform)(((Graphic)(image2)).rectTransform)).SetAsLastSibling();
						((GameObject)(((UnityEngine.Component)(image2)).gameObject)).SetActive((((byte)(1))) != 0);
						return;
					}
					break;
				}
				goto IL_002b;
			}
		}

		public void SetTipsCallback(Action<RectTransform, string, string> onTips)
		{
			_onTips = onTips;
		}

		public void OnClickLockTips()
		{
			int num = 13;
			Action<bool, int, int, bool> action3 = default;
			Action<bool, int, int, bool> action2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					return;
				case 3:
				{
					string text2 = Lang.GetText((300062), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					int num7 = 0;
					TraceRt.ViewEnter((719331476 ^ 0x2979FE8F));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num6), (num7));
					TraceRt.ViewExit();
					return;
				}
				case 16:
					num = 2;
					break;
				case 15:
					num = ((!isLock) ? 14 : 11);
					break;
				default:
					if (_styleCfg != null)
					{
						num = 12;
						break;
					}
					goto IL_01a8;
				case 1:
				{
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((356344554));
					UIHelper.ShowTips((string)("暂未开放，敬请期待"), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 9:
					if (!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened((string)("PVPSelectCharacterPanel"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))
					{
						num = 4;
						break;
					}
					return;
				case 6:
					_onTips(OwnerRectTransform, ((CCharacterStyle)(_styleCfg)).Name, CharacterStyleDescription.GetText((CCharacterStyle)(_styleCfg)));
					return;
				case 4:
				{
					string text = Lang.GetText((300839), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((0x782E7833 ^ 1862375107));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					action3((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, ((CCharacterStyle)(_styleCfg)).ConfigID, StyleID, (byte)(0) != 0);
					return;
				case 14:
					num = ((_onTips != null) ? 6 : 10);
					break;
				case 10:
				{
					Action<bool, int, int, bool> action4 = onShowDetail;
					if (action4 == null)
					{
						action3 = action4;
						num = 8;
					}
					else
					{
						action3 = action4;
						num = 5;
					}
					break;
				}
				case 0:
					if (index == (1))
					{
						num = 3;
						break;
					}
					return;
				case 12:
					if (StyleID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 15;
						break;
					}
					goto IL_01a8;
				case 2:
					num = ((index == 0) ? 9 : 0);
					break;
				case 7:
					action2((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, ((CCharacterStyle)(_styleCfg)).ConfigID, StyleID, (byte)(1) != 0);
					goto case 16;
				case 11:
					{
						Action<bool, int, int, bool> action = onShowDetail;
						if (action == null)
						{
							action2 = action;
							num = 16;
						}
						else
						{
							action2 = action;
							num = 7;
						}
						break;
					}
					IL_01a8:
					num = 1;
					break;
				}
			}
		}
	}
}
