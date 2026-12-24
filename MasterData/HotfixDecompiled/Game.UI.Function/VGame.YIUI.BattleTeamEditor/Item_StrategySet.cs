namespace VGame.YIUI.BattleTeamEditor
{
	public sealed class Item_StrategySet : Item_StrategySetBase
	{
		public Action<bool> OnOpenStrategyDetails;

		private static readonly int ShowAnimHash = Animator.StringToHash((string)("Switch"));

		private static readonly int HideAnimHash = Animator.StringToHash((string)("Hide"));

		private bool _isMine;

		private EAgainstTag _lastTacticTag;

		private (EAgainstTag Mine, EAgainstTag Opponent)? _lastShownRestraint;

		private TMP_Text[] _lockedTexts;

		private Color[] _lockedTextColors;

		protected override void Initialize()
		{
			((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComImg_Arrow_GreenRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComImg_Arrow_RedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((Item_StrategySet)(this)).CacheLockedTextColors();
		}

		private void CacheLockedTextColors()
		{
			int num2 = default;
						goto __obf_state_961_default;
			__obf_state_961_default:
				if ((UnityEngine.Object)(((Item_StrategySetBase)(this)).u_ComBtn_ContainerRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_961_2;
			__obf_state_961_2:
				_lockedTexts = ((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComBtn_ContainerRectTransform)).GetComponentsInChildren<TMP_Text>((((byte)(1))) != 0);
				_lockedTextColors = new Color[_lockedTexts.Length];
				num2 = 0;
				goto IL_0098;
			__obf_state_961_0:
				if (num2 < _lockedTexts.Length)
				{
					goto __obf_state_961_1;
				}
				return;
			__obf_state_961_1:
				{
					_lockedTextColors[num2] = ((Graphic)(_lockedTexts[num2])).color;
					num2 += 1;
					goto IL_0098;
				}
			IL_0098:
				goto __obf_state_961_0;


		}

		public void SetLocked(bool locked)
		{
			Button button = default;
			int num2 = default;
						goto __obf_state_962_default;
			__obf_state_962_3:
				button = ((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComBtn_ContainerRectTransform)).GetComponentInChildren<Button>((((byte)(1))) != 0);
				goto IL_0122;
			__obf_state_962_6:
				((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComBtn_ContainerRectTransform)).gameObject)).SetGray(((locked ? ((byte)1) : ((byte)0))) != 0, (ETextStyle)(5));
				if (!locked)
				{
					goto __obf_state_962_9;
				}
				return;
			__obf_state_962_8:
				num2 = 0;
				goto IL_00da;
			__obf_state_962_11:
				if (num2 >= _lockedTexts.Length)
				{
					return;
				}
				goto __obf_state_962_5;
			__obf_state_962_9:
				if (_lockedTexts != null)
				{
					goto __obf_state_962_8;
				}
				return;
			__obf_state_962_1:
				((Selectable)(button)).interactable = ((((locked ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0140;
			__obf_state_962_10:
				if ((UnityEngine.Object)(button) != (UnityEngine.Object)(null))
				{
					goto __obf_state_962_1;
				}
				goto IL_0140;
			__obf_state_962_default:
				if (!(UnityEngine.Object)(((Item_StrategySetBase)(this)).u_ComBtn_ContainerRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_962_0;
				}
				return;
			__obf_state_962_0:
				button = ((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComBtn_ContainerRectTransform)).GetComponent<Button>();
				if ((UnityEngine.Object)(button) == (UnityEngine.Object)(null))
				{
					goto __obf_state_962_3;
				}
				goto IL_0122;
			__obf_state_962_2:
				num2 += 1;
				goto IL_00da;
			__obf_state_962_5:
				if ((UnityEngine.Object)(_lockedTexts[num2]) != (UnityEngine.Object)(null))
				{
					goto __obf_state_962_7;
				}
				goto IL_00b2;
			__obf_state_962_7:
				{
					((Graphic)(_lockedTexts[num2])).color = (_lockedTextColors[num2]);
					goto IL_00b2;
				}
			IL_00b2:
				goto __obf_state_962_2;
			IL_00da:
				goto __obf_state_962_11;
			IL_0140:
				goto __obf_state_962_6;
			IL_0122:
				goto __obf_state_962_10;


		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			_lastShownRestraint = null;
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventBtn_ContainerAction()
		{
			int num = 2;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(_isMine);
					return;
				}
				Action<bool> onOpenStrategyDetails = OnOpenStrategyDetails;
				if (onOpenStrategyDetails == null)
				{
					action = onOpenStrategyDetails;
					num = 0;
				}
				else
				{
					action = onOpenStrategyDetails;
					num = 1;
				}
			}
		}

		public bool SetData(BattleTeamEditorStrategyData data, BattleTeamEditorStrategyData opponent = null)
		{
			if (data == null)
			{
				data = new BattleTeamEditorStrategyData();
			}
			int num = 32;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			GameObject gameObject2 = default;
			bool flag5 = default;
			int num25 = default;
			bool flag4 = default;
			(EAgainstTag, EAgainstTag)? tuple2 = default;
			int num20 = default;
			Animator animator3 = default;
			int num19 = default;
			(EAgainstTag, EAgainstTag) valueOrDefault = default;
			(EAgainstTag, EAgainstTag) valueOrDefault2 = default;
			int num17 = default;
			Animator animator2 = default;
			int num9 = default;
			CTactic cTactic = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			(EAgainstTag, EAgainstTag)? tuple = default;
			(EAgainstTag, EAgainstTag)? lastShownRestraint = default;
			int num11 = default;
			int num27 = default;
			bool flag = default;
			bool flag3 = default;
			int num4 = default;
			int num22 = default;
			int num8 = default;
			GameObject gameObject3 = default;
			int num13 = default;
			bool flag2 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				int num14;
				int num5;
				int num7;
				int num6;
				int num21;
				GameObject gameObject4;
				int num23;
				int num16;
				Animator animator;
				int num18;
				int num10;
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				int num15;
				int num24;
				switch (num)
				{
				case 35:
					num14 = 0;
					goto IL_0771;
				case 15:
				{
					((TMP_Text)(textMeshProUGUI3)).SetText((string)(obj), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					GameObject gameObject = ((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComNotObtainedRectTransform)).gameObject;
					if (!data.IsMine)
					{
						gameObject2 = gameObject;
						num = 5;
					}
					else
					{
						gameObject2 = gameObject;
						num = 13;
					}
					break;
				}
				case 33:
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_06fd;
				case 36:
					flag5 = (byte)num25 != 0;
					((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComImg_Arrow_GreenRectTransform)).gameObject)).SetActive(((flag4 ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComImg_Arrow_RedRectTransform)).gameObject)).SetActive(((flag5 ? ((byte)1) : ((byte)0))) != 0);
					tuple2 = null;
					if (data.HasData)
					{
						num = 31;
						break;
					}
					goto IL_064b;
				case 20:
					num7 = num20;
					((Animator)(animator3)).Play((num19));
					goto IL_0805;
				case 12:
					num14 = (Item_StrategySet.IsAmplifiedAttrGreater((BattleTeamEditorStrategyData)(data), (BattleTeamEditorStrategyData)(opponent)) ? 1 : 0);
					goto IL_0771;
				case 38:
					num6 = ((((valueOrDefault.Item2 == valueOrDefault2.Item2) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_078d;
				case 30:
					num21 = (Item_StrategySet.IsAmplifiedAttrGreater((BattleTeamEditorStrategyData)(opponent), (BattleTeamEditorStrategyData)(data)) ? 1 : 0);
					goto IL_077f;
				case 5:
					gameObject4 = gameObject2;
					num23 = (((data.HasData ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0761;
				case 40:
					num16 = num17;
					animator = animator2;
					num18 = HideAnimHash;
					goto IL_07f3;
				case 2:
					num7 = num9;
					if (data.TacticType != _lastTacticTag)
					{
						num9 = num7;
						num = 6;
						break;
					}
					goto IL_0805;
				case 17:
					num10 = num9;
					((TMP_Text)(((Item_StrategySetBase)(this)).u_ComTxt_Strategy_NameTextMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)(1))) != 0);
					((ETTask)(((Image)(((Item_StrategySetBase)(this)).u_ComIcon_StrategyImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_0813;
				case 24:
					textMeshProUGUI4 = textMeshProUGUI2;
					text = "查看对方";
					goto IL_0735;
				case 21:
				{
					tuple = tuple2;
					lastShownRestraint = _lastShownRestraint;
					bool hasValue = tuple.HasValue;
					if (hasValue != lastShownRestraint.HasValue)
					{
						num = 18;
					}
					else
					{
						num = ((!hasValue) ? 29 : 37);
					}
					break;
				}
				case 6:
				{
					int num28 = num9;
					_lastTacticTag = data.TacticType;
					bool flag6 = flag4 | flag5;
					Animator animator4 = ((Item_StrategySetBase)(this)).u_ComItem_StrategySetAnimator;
					if (!flag6)
					{
						animator2 = animator4;
						num17 = num28;
						num = 40;
					}
					else
					{
						animator2 = animator4;
						num17 = num28;
						num = 4;
					}
					break;
				}
				case 13:
					gameObject4 = gameObject2;
					num23 = 0;
					goto IL_0761;
				case 23:
					num15 = num11;
					((Item_StrategySet)(this)).SetEmptyState(((data.IsMine ? ((byte)1) : ((byte)0))) != 0, ((data.IsInBattle ? ((byte)1) : ((byte)0))) != 0, ((data.CanOpenDetails ? ((byte)1) : ((byte)0))) != 0);
					goto IL_082f;
				case 9:
					num5 = (data.HasData ? 1 : 0);
					goto IL_06fd;
				case 18:
					num6 = 1;
					goto IL_078d;
				case 27:
					num24 = (data.CanOpenDetails ? 1 : 0);
					goto IL_070b;
				case 29:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_078d;
				default:
					_isMine = data.IsMine;
					num = (data.IsMine ? 33 : 9);
					break;
				case 25:
					tuple2 = (data.TacticType, opponent.TacticType);
					goto IL_064b;
				case 11:
				{
					int num26 = num27;
					_lastShownRestraint = tuple2;
					flag = (string.IsNullOrEmpty(data.CurAttrValueText) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					((TMP_Text)(((Item_StrategySetBase)(this)).u_ComTxt_CurAttrTextMeshProUGUI)).SetText((string)(data.CurAttrValueText), (((byte)(1))) != 0);
					if (data.HasData)
					{
						num11 = num26;
						num = 0;
					}
					else
					{
						num11 = num26;
						num = 23;
					}
					break;
				}
				case 19:
					flag3 = (byte)num4 != 0;
					num = (data.IsMine ? 34 : 27);
					break;
				case 31:
					if (flag4 | flag5)
					{
						num = 25;
						break;
					}
					goto IL_064b;
				case 34:
					num24 = 0;
					goto IL_070b;
				case 8:
					flag4 = (byte)num22 != 0;
					num = (data.IsCounterLose ? 30 : 26);
					break;
				case 28:
					textMeshProUGUI4 = textMeshProUGUI2;
					text = "设置策略";
					goto IL_0735;
				case 26:
					num21 = 0;
					goto IL_077f;
				case 4:
					num16 = num17;
					animator = animator2;
					num18 = ShowAnimHash;
					goto IL_07f3;
				case 16:
					num = ((!tuple2.HasValue) ? 22 : 21);
					break;
				case 3:
					num15 = num8;
					((Item_StrategySet)(this)).RefreshStrategyList((List<int>)(data.FeatureIds));
					goto IL_082f;
				case 14:
					((GameObject)(gameObject3)).SetActive((((byte)num13)) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComBtn_ContainerRectTransform)).gameObject)).SetActive((((flag3 | flag2) ? ((byte)1) : ((byte)0))) != 0);
					num = ((!data.IsCounterWin) ? 35 : 12);
					break;
				case 0:
				{
					num10 = num11;
					int num12 = Item_StrategySet.GetAttrStateIndex((EAgainstTag)((int)data.TacticType));
					((UIStateBinder)(((Item_StrategySetBase)(this)).u_ComItem_StrategySetUIStateBinder)).ApplyState((num12));
					cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)data.TacticType));
					if (cTactic != null)
					{
						num8 = num10;
						num = 7;
						break;
					}
					goto IL_0813;
				}
				case 39:
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_078d;
				case 7:
					num7 = num8;
					if (data.IsMine)
					{
						num9 = num7;
						num = 2;
						break;
					}
					goto IL_0805;
				case 22:
					num6 = 0;
					goto IL_078d;
				case 37:
					valueOrDefault = tuple.GetValueOrDefault();
					valueOrDefault2 = lastShownRestraint.GetValueOrDefault();
					num = ((valueOrDefault.Item1 != valueOrDefault2.Item1) ? 39 : 38);
					break;
				case 10:
				{
					flag2 = (byte)num3 != 0;
					((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComIcon_StrategyImage)).gameObject)).SetActive(((flag3 ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComTxt_Strategy_NameTextMeshProUGUI)).gameObject)).SetActive(((flag3 ? ((byte)1) : ((byte)0))) != 0);
					TextMeshProUGUI textMeshProUGUI = ((Item_StrategySetBase)(this)).u_ComTxt_BtnDesTextMeshProUGUI;
					if (!data.IsMine)
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 24;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 28;
					}
					break;
				}
				case 1:
					{
						int result = num2;
						((Item_StrategySet)(this)).ApplyAttrIntelligence((BattleTeamEditorStrategyData)(data), ((flag ? ((byte)1) : ((byte)0))) != 0);
						return (byte)result != 0;
					}
					IL_06fd:
					num4 = num5;
					num = 19;
					break;
					IL_0735:
					obj = text;
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 15;
					break;
					IL_0813:
					num8 = num10;
					num = 3;
					break;
					IL_07f3:
					num19 = num18;
					animator3 = animator;
					num20 = num16;
					num = 20;
					break;
					IL_0761:
					num13 = num23;
					gameObject3 = gameObject4;
					num = 14;
					break;
					IL_077f:
					num25 = num21;
					num = 36;
					break;
					IL_078d:
					num27 = num6;
					num = 11;
					break;
					IL_0805:
					num9 = num7;
					num = 17;
					break;
					IL_070b:
					num3 = num24;
					num = 10;
					break;
					IL_082f:
					num2 = num15;
					num = 1;
					break;
					IL_0771:
					num22 = num14;
					num = 8;
					break;
					IL_064b:
					num = 16;
					break;
				}
			}
		}

		private void ApplyAttrIntelligence(BattleTeamEditorStrategyData data, bool hasAttrValue)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComTxt_CurAttrTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 6:
					((Item_StrategySetBase)(this)).ApplyStateIntelligence((Item_StrategySetBase.EIntelligence)(0));
					return;
				case 2:
					((Item_StrategySetBase)(this)).ApplyStateIntelligence((Item_StrategySetBase.EIntelligence)(2));
					return;
				default:
					if (data.HasData)
					{
						num = ((!hasAttrValue) ? 5 : 4);
					}
					else
					{
						num = 1;
					}
					break;
				case 5:
					num = ((!data.IsMine) ? 2 : 0);
					break;
				case 1:
					if (!data.IsMine)
					{
						num = 6;
						break;
					}
					return;
				case 4:
					((Item_StrategySetBase)(this)).ApplyStateIntelligence((Item_StrategySetBase.EIntelligence)(1));
					return;
				}
			}
		}

		private void SetEmptyState(bool isMine, bool isInBattle, bool canOpenDetails = false)
		{
			_isMine = isMine;
			((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComIcon_StrategyImage)).gameObject)).SetActive(((isMine ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComTxt_Strategy_NameTextMeshProUGUI)).gameObject)).SetActive(((isMine ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComBtn_ContainerRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Or(((isMine | isInBattle) ? 1 : 0), (canOpenDetails ? 1 : 0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComNotObtainedRectTransform)).gameObject)).SetActive(((((isMine ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComImg_Arrow_GreenRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComImg_Arrow_RedRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((TMP_Text)(((Item_StrategySetBase)(this)).u_ComTxt_CurAttrTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StrategySetBase)(this)).u_ComTxt_CurAttrTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
			((UIStateBinder)(((Item_StrategySetBase)(this)).u_ComItem_StrategySetUIStateBinder)).ApplyState((0));
			((Item_StrategySet)(this)).HideFeatureItems();
		}

		private void HideFeatureItems()
		{
			switch (0)
			{
			default:
			{
				List<Item_CoreLogic_Small>.Enumerator enumerator = ((Item_StrategySetBase)(this)).Item_CoreLogic_SmallList.GetEnumerator();
				try
				{
					while (true)
					{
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
								return;
							}
							break;
						}
						((GameObject)(enumerator.Current.OwnerGameObject)).SetActive((((byte)(0))) != 0);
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

		private void RefreshStrategyList(List<int> featureIds)
		{
			int num = ((featureIds == null) ? 0 : 5);
			int num2 = default;
						goto __obf_state_963_default;
			__obf_state_963_default:
				((Item_StrategySet)(this)).HideFeatureItems();
				return;
			__obf_state_963_4:
				((Item_CoreLogic_Small)(((Item_StrategySetBase)(this)).Item_CoreLogic_SmallList[num2])).SetData((featureIds[num2]));
				goto IL_004c;
			__obf_state_963_1:
				if (num2 < ((Item_StrategySetBase)(this)).Item_CoreLogic_SmallList.Count)
				{
					goto __obf_state_963_2;
				}
				return;
			__obf_state_963_3:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0034;
			__obf_state_963_5:
				num2 = 0;
				goto IL_0034;
			__obf_state_963_2:
				{
					bool flag = num2 < featureIds.Count;
					((GameObject)(((Item_StrategySetBase)(this)).Item_CoreLogic_SmallList[num2].OwnerGameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						goto __obf_state_963_4;
					}
					goto IL_004c;
				}
			IL_004c:
				goto __obf_state_963_3;
			IL_0034:
				goto __obf_state_963_1;


		}

		private static bool IsAmplifiedAttrGreater(BattleTeamEditorStrategyData self, BattleTeamEditorStrategyData other)
		{
			int num = ((self == null || other == null) ? 1 : 2);
						goto __obf_state_964_0;
			__obf_state_964_default:
				return (byte)(0) != 0;
			__obf_state_964_3:
				return (byte)(0) != 0;
			__obf_state_964_4:
				if (string.IsNullOrEmpty(other.CurAttrValueText))
				{
					goto IL_0024;
				}
				goto __obf_state_964_0;
			__obf_state_964_2:
				if (!string.IsNullOrEmpty(self.CurAttrValueText))
				{
					goto __obf_state_964_4;
				}
				goto IL_0024;
			__obf_state_964_0:
				{
					return self.CurAttrValue > other.CurAttrValue;
				}
			IL_0024:
				goto __obf_state_964_3;


		}

		private static int GetAttrStateIndex(EAgainstTag tag)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 3:
					return 1;
				case 2:
					return 0;
				}
				switch (ExprUtility.Subtract(((int)tag), (1)))
				{
				default:
					num = 2;
					break;
				case 0:
					return 3;
				case 1:
					num = 3;
					break;
				case 3:
					return 2;
				case 2:
					num = 1;
					break;
				}
			}
		}
	}
}
