namespace VGame.YIUI.Common
{
	public sealed class Item_Attribute : Item_AttributeBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass34_1
		{
			public cfg.Cultivation.AttributeGrade currentGrade;

			public Item_Attribute <>4__this;

			internal void <StartGrowthTween>b__2()
			{
				((Item_Attribute)(<>4__this)).UpdateCurrentGrade((cfg.Cultivation.AttributeGrade)(currentGrade));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventAddGrowthAction>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Attribute <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Attribute item_Attribute = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 5);
					ETTask eTTask = default;
					Func<Item_Attribute, ETTask> func = default;
					ETTask eTTask2 = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							obj2 = func(item_Attribute);
							break;
						case 6:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ab;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						default:
						{
							Func<Item_Attribute, ETTask> upLevelAction = item_Attribute._upLevelAction;
							if (upLevelAction == null)
							{
								func = upLevelAction;
								num2 = 2;
							}
							else
							{
								func = upLevelAction;
								num2 = 4;
							}
							continue;
						}
						case 2:
							obj2 = null;
							break;
						case 3:
							eTTask2 = (ETTask)obj;
							if (eTTask2 != null)
							{
								num2 = 6;
								continue;
							}
							goto end_IL_0037;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0037;
							}
							IL_00ab:
							num2 = 0;
							continue;
						}
						obj = obj2;
						num2 = 3;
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

		private cfg.Cultivation.EAttributeType _type;

		private int _value;

		private cfg.Cultivation.AttributeGrade _grade;

		private cfg.Cultivation.AttributeGrade _nextGrade;

		private Func<Item_Attribute, ETTask> _upLevelAction;

		private TweenerCore<float, float, FloatOptions> _progressTween;

		private Action<RectTransform, string, string> _clickAction;

		private int _targetValue;

		private DG.Tweening.Sequence _growthSequence;

		private bool _isPreview;

		private float upgradeTarget;

		protected override void Initialize()
		{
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
		}

		[AsyncStateMachine(typeof(<OnEventAddGrowthAction>d__15))]
		protected unsafe override ETTask OnEventAddGrowthAction()
		{
			<OnEventAddGrowthAction>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_clickAction != null)
					{
						break;
					}
					return;
				case 0:
				{
					string arg = CultivationViewUtil.GetCharAttributeName((cfg.Cultivation.EAttributeType)((int)_type));
					string arg2 = CultivationViewUtil.GetCharAttributeDesc((cfg.Cultivation.EAttributeType)((int)_type));
					_clickAction(OwnerRectTransform, arg, arg2);
					return;
				}
				}
				num = 0;
			}
		}

		protected override void OnEventClickNameAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_clickAction != null)
					{
						break;
					}
					return;
				case 1:
				{
					string arg = CultivationViewUtil.GetCharAttributeName((cfg.Cultivation.EAttributeType)((int)_type));
					string arg2 = CultivationViewUtil.GetCharAttributeDesc((cfg.Cultivation.EAttributeType)((int)_type));
					_clickAction(((TMP_Text)(((Item_AttributeBase)(this)).u_ComText_AttributeNameTextMeshProUGUI)).transform as RectTransform, arg, arg2);
					return;
				}
				}
				num = 1;
			}
		}

		protected override void OnEventClickValueAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_clickAction != null)
					{
						break;
					}
					return;
				case 1:
				{
					string arg = CultivationViewUtil.GetCharAttributeName((cfg.Cultivation.EAttributeType)((int)_type));
					string arg2 = CultivationViewUtil.GetCharAttributeDesc((cfg.Cultivation.EAttributeType)((int)_type));
					_clickAction(((TMP_Text)(((Item_AttributeBase)(this)).u_ComText_AttributeValueTextMeshProUGUI)).transform as RectTransform, arg, arg2);
					return;
				}
				}
				num = 1;
			}
		}

		public void SetOnClick(Func<Item_Attribute, ETTask> onClick)
		{
			_upLevelAction = onClick;
		}

		public unsafe void Update(cfg.Cultivation.EAttributeType type, int value, Action<RectTransform, string, string> clickAction = null)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)type), (value), out _grade)) ? 1 : 2);
					break;
				case 1:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 2:
					_type = type;
					_value = value;
					_targetValue = value;
					_clickAction = clickAction;
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_Attribute)(this)).UpdateOriginAttribute();
					((Item_Attribute)(this)).UpdateCurrentGrade((cfg.Cultivation.AttributeGrade)(_grade));
					((Item_Attribute)(this)).SetGrowthActive((((byte)(0))) != 0);
					((Item_Attribute)(this)).StopGrowthAnimation();
					return;
				}
			}
		}

		public void UpdatePreviewGrowth(cfg.Cultivation.EAttributeType type, int targetValue, int growthValue)
		{
			int num = 0;
			Image image4 = default;
			float num4 = default;
			int num2 = default;
			Image image2 = default;
			while (true)
			{
				Image image3;
				float num3;
				switch (num)
				{
				case 2:
					((Image)(image4)).fillAmount = (num4);
					((Image)(((Item_AttributeBase)(this)).u_ComImg_AttributeModifiedImage)).fillAmount = (((Item_Attribute)(this)).GetProgress((targetValue), (cfg.Cultivation.AttributeGrade)(_grade)));
					((Item_Attribute)(this)).UpdateGrowthAttribute((growthValue));
					((Item_Attribute)(this)).ShowAddValue((((byte)(1))) != 0);
					return;
				case 5:
				{
					num2 = targetValue - growthValue;
					Image image = ((Item_AttributeBase)(this)).u_ComImg_AttributeOriginImage;
					if (num2 >= ((cfg.Cultivation.AttributeGrade)(_grade)).Limit)
					{
						image2 = image;
						num = 3;
					}
					else
					{
						image2 = image;
						num = 4;
					}
					break;
				}
				case 1:
					if (growthValue > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					return;
				case 4:
					image3 = image2;
					num3 = 1913848805;
					goto IL_012f;
				case 3:
					image3 = image2;
					num3 = ((Item_Attribute)(this)).GetProgress((num2), (cfg.Cultivation.AttributeGrade)(_grade));
					goto IL_012f;
				default:
					{
						((Item_Attribute)(this)).Update((cfg.Cultivation.EAttributeType)((int)type), (targetValue), (Action<RectTransform, string, string>)(null));
						if (_grade != null)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_012f:
					num4 = num3;
					image4 = image3;
					num = 2;
					break;
				}
			}
		}

		private void UpdateOriginAttribute()
		{
			((TMP_Text)(((Item_AttributeBase)(this)).u_ComText_AttributeNameTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetAttributeName((cfg.Cultivation.EAttributeType)((int)_type)));
			((TMP_Text)(((Item_AttributeBase)(this)).u_ComText_AttributeValueTextMeshProUGUI)).text = (string)(_value.ToString());
			((Image)(((Item_AttributeBase)(this)).u_ComImg_AttributeOriginImage)).fillAmount = (((Item_Attribute)(this)).GetProgress((_value), (cfg.Cultivation.AttributeGrade)(_grade)));
		}

		private void SetGrowthActive(bool active)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Item_Attribute)(this)).ShowAddValue(((active ? ((byte)1) : ((byte)0))) != 0);
					if (!active)
					{
						break;
					}
					return;
				case 0:
					((Image)(((Item_AttributeBase)(this)).u_ComImg_AttributeModifiedImage)).fillAmount = (((Image)(((Item_AttributeBase)(this)).u_ComImg_AttributeOriginImage)).fillAmount);
					return;
				}
				num = 0;
			}
		}

		public void ShowAddValue(bool active)
		{
			int num = 3;
			Transform transform3 = default;
			Transform transform = default;
			Vector3 vector = default;
			while (true)
			{
				Transform transform2;
				Vector3 vector2;
				switch (num)
				{
				case 0:
					transform2 = transform3;
					vector2 = Vector3.one;
					goto IL_006c;
				case 1:
					transform2 = transform3;
					vector2 = Vector3.zero;
					goto IL_006c;
				case 2:
					{
						((Transform)(transform)).localScale = (vector);
						return;
					}
					IL_006c:
					vector = vector2;
					transform = transform2;
					num = 2;
					continue;
				}
				Transform transform4 = ((TMP_Text)(((Item_AttributeBase)(this)).u_ComText_AttributeAddedValueTextMeshProUGUI)).transform;
				if (!active)
				{
					transform3 = transform4;
					num = 1;
				}
				else
				{
					transform3 = transform4;
					num = 0;
				}
			}
		}

		private unsafe float GetProgress(int value, cfg.Cultivation.AttributeGrade grade)
		{
			cfg.Cultivation.AttributeGrade attributeGrade = default;
			CultivationUtil.TryGetNextAttributeGrade((cfg.Cultivation.EAttributeType)((int)_type), (cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(grade)).GradeType), out attributeGrade);
			return ((Item_Attribute)(this)).GetProgress((value), (cfg.Cultivation.AttributeGrade)(grade), (cfg.Cultivation.AttributeGrade)(attributeGrade));
		}

		private float GetProgress(int value, cfg.Cultivation.AttributeGrade grade, cfg.Cultivation.AttributeGrade nextGrade)
		{
			if (grade != null)
			{
				if (nextGrade != null)
				{
					switch (0)
					{
					default:
					{
						int num = ExprUtility.Subtract((value), (((cfg.Cultivation.AttributeGrade)(grade)).Limit));
						int num2 = ExprUtility.Subtract((((cfg.Cultivation.AttributeGrade)(nextGrade)).Limit), (((cfg.Cultivation.AttributeGrade)(grade)).Limit));
						return (float)num / (float)num2;
					}
					}
				}
				return 1908845755;
			}
			return 1913848805;
		}

		private void UpdateCurrentGrade(cfg.Cultivation.AttributeGrade grade)
		{
			int num = 1;
			Image image3 = default;
			Image image = default;
			float num2 = default;
			while (true)
			{
				Image image2;
				float num3;
				switch (num)
				{
				case 2:
					image2 = image3;
					num3 = 1913848805;
					goto IL_00da;
				case 0:
					image2 = image3;
					num3 = ((Item_Attribute)(this)).GetProgress((_value), (cfg.Cultivation.AttributeGrade)(_grade));
					goto IL_00da;
				case 3:
					{
						((Image)(image)).fillAmount = (num2);
						return;
					}
					IL_00da:
					num2 = num3;
					image = image2;
					num = 3;
					continue;
				}
				((TMP_Text)(((Item_AttributeBase)(this)).u_ComText_GradeTextMeshProUGUI)).text = (string)(((cfg.Cultivation.AttributeGrade)(grade)).Name);
				((Graphic)(((Item_AttributeBase)(this)).u_ComText_GradeTextMeshProUGUI)).color = (CultivationViewUtil.GetAttributeGradeTextColor((cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(grade)).GradeType)));
				Image image4 = ((Item_AttributeBase)(this)).u_ComImg_AttributeOriginImage;
				if (((cfg.Cultivation.AttributeGrade)(grade)).GradeType != ((cfg.Cultivation.AttributeGrade)(_grade)).GradeType)
				{
					image3 = image4;
					num = 2;
				}
				else
				{
					image3 = image4;
					num = 0;
				}
			}
		}

		public void UpdateGrowth(int growthValue, bool isPreview = false)
		{
			int num = 4;
			int targetValue = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					targetValue = _targetValue;
					if (targetValue != num2)
					{
						num = 0;
						break;
					}
					return;
				case 5:
					if (_targetValue > _value + growthValue)
					{
						num = 8;
						break;
					}
					goto IL_0051;
				case 7:
					((Item_Attribute)(this)).SetGrowthActive((((byte)(0))) != 0);
					return;
				case 6:
					num2 = 0;
					goto IL_0118;
				case 8:
					((Item_Attribute)(this)).Update((cfg.Cultivation.EAttributeType)((int)_type), (_value), (Action<RectTransform, string, string>)(null));
					goto IL_0051;
				case 2:
					_isPreview = isPreview;
					((Selectable)(((Item_AttributeBase)(this)).u_ComBtn_AddUIButton)).interactable = (((byte)(0))) != 0;
					num = ((growthValue > ExprUtility.Multiply((-1691519837), (0))) ? 5 : 9);
					break;
				default:
					num = ((_grade == null) ? 7 : 2);
					break;
				case 9:
					((Item_Attribute)(this)).Update((cfg.Cultivation.EAttributeType)((int)_type), (_value), (Action<RectTransform, string, string>)(null));
					return;
				case 1:
					num2 = _value + growthValue;
					if (num2 < 0)
					{
						num = 6;
						break;
					}
					goto IL_0118;
				case 0:
					{
						_targetValue = num2;
						((Item_Attribute)(this)).SetGrowthActive((((byte)(1))) != 0);
						((Item_Attribute)(this)).UpdateGrowthAttribute((growthValue));
						((Item_Attribute)(this)).PlayGrowthAnimation((targetValue), (num2), (1908845755));
						return;
					}
					IL_0118:
					num = 3;
					break;
					IL_0051:
					num = 1;
					break;
				}
			}
		}

		private void UpdateGrowthAttribute(int growthValue)
		{
			((TMP_Text)(((Item_AttributeBase)(this)).u_ComText_AttributeAddedValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (growthValue)));
		}

		private void StopGrowthAnimation()
		{
			((Item_Attribute)(this)).KillGrowthTween();
			NumberAnimationManager.EndAnimationImmediately((TextMeshProUGUI)(((Item_AttributeBase)(this)).u_ComText_AttributeValueTextMeshProUGUI));
		}

		private void PlayGrowthAnimation(int prevValue, int nextValue, float duration)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					((Item_Attribute)(this)).StopGrowthAnimation();
					List<cfg.Cultivation.AttributeGrade> list = CultivationUtil.GetUpgradeAttributeGrades((cfg.Cultivation.EAttributeType)((int)_type), (prevValue), (nextValue));
					((Item_Attribute)(this)).StartGrowthTween((List<cfg.Cultivation.AttributeGrade>)(list), (prevValue), (nextValue), (duration));
					if ((UnityEngine.Object)(((Item_AttributeBase)(this)).u_ComText_AttributeValueTextMeshProUGUI) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				}
				case 0:
					NumberAnimationManager.StartNumberAnimationWithDuration((TextMeshProUGUI)(((Item_AttributeBase)(this)).u_ComText_AttributeValueTextMeshProUGUI), (prevValue), (nextValue), (duration), (string)("F0"));
					return;
				}
				num = 0;
			}
		}

		private void KillGrowthTween()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_growthSequence == null)
					{
						return;
					}
					break;
				case 1:
					((Tween)(_growthSequence)).Kill((((byte)(1))) != 0);
					_growthSequence = null;
					return;
				}
				num = 1;
			}
		}

		private void StartGrowthTween(List<cfg.Cultivation.AttributeGrade> upgradeGrades, int prevValue, int nextValue, float duration)
		{
			int num = 16;
			float num3 = default;
			int num13 = default;
			float num15 = default;
			bool flag = default;
			float num16 = default;
			float num11 = default;
			float num10 = default;
			float num2 = default;
			float num4 = default;
			float num12 = default;
			float num8 = default;
			float num19 = default;
			float num5 = default;
			float num14 = default;
			<>c__DisplayClass34_1 obj = default;
			float num6 = default;
			while (true)
			{
				float num7;
				float num9;
				switch (num)
				{
				case 19:
					num7 = 1908845755 - num3;
					goto IL_04e0;
				case 17:
					if (num13 != upgradeGrades.Count - (1))
					{
						num15 = ((!flag) ? 1908845755 : 1913848805);
						num = 8;
					}
					else
					{
						num16 = ((!flag) ? 1908845755 : 1913848805);
						num = 2;
					}
					break;
				case 12:
					if (num13 >= upgradeGrades.Count)
					{
						goto IL_046c;
					}
					num = 13;
					break;
				case 1:
					num11 = num10;
					goto IL_009d;
				case 11:
					num2 += ExprUtility.Add((1908845755 - num3), (num4));
					goto IL_0281;
				default:
					if (upgradeGrades.Count == 0)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					_growthSequence = DOTween.Sequence();
					flag = ((nextValue < prevValue) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					num = ((upgradeGrades.Count == (1)) ? 18 : 10);
					break;
				case 9:
					num9 = ExprUtility.Subtract((1908845755), (num4));
					goto IL_04fc;
				case 20:
					num11 = num12;
					goto IL_009d;
				case 8:
					num8 = num15;
					num19 = ((!flag) ? 1913848805 : 1908845755);
					num = 7;
					break;
				case 10:
					num3 = ((Item_Attribute)(this)).GetProgress((prevValue), (cfg.Cultivation.AttributeGrade)(upgradeGrades[ExprUtility.Multiply((-1691519837), (0))]));
					num4 = ((Item_Attribute)(this)).GetProgress((nextValue), (cfg.Cultivation.AttributeGrade)(upgradeGrades[upgradeGrades.Count - (1)]));
					num2 = ExprUtility.Subtract((upgradeGrades.Count), (-1492999995));
					num = (flag ? 11 : 21);
					break;
				case 7:
					num5 = num19;
					num11 = 1908845755;
					goto IL_009d;
				case 18:
				{
					cfg.Cultivation.AttributeGrade currentGrade = upgradeGrades[0];
					float num17 = ((Item_Attribute)(this)).GetProgress((prevValue), (cfg.Cultivation.AttributeGrade)(currentGrade));
					float num18 = ((Item_Attribute)(this)).GetProgress((nextValue), (cfg.Cultivation.AttributeGrade)(currentGrade));
					TweenerCore<float, float, FloatOptions> tweenerCore2 = ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(((Image)(((Item_AttributeBase)(this)).u_ComImg_AttributeModifiedImage)).DOFillAmount((num18), (duration)))).From((num17), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).OnStart((TweenCallback)((TweenCallback)(() =>
					{
						((Item_Attribute)(this)).UpdateCurrentGrade((cfg.Cultivation.AttributeGrade)(currentGrade));
					})));
					((DG.Tweening.Sequence)(_growthSequence)).Append((Tween)(tweenerCore2));
					goto IL_046c;
				}
				case 2:
					num8 = num16;
					num5 = num4;
					if (flag)
					{
						num9 = num4;
						goto IL_04fc;
					}
					num = 9;
					break;
				case 0:
					if (num2 <= 1913848805)
					{
						num2 = 1908845755;
					}
					num = 6;
					break;
				case 6:
					num14 = duration / num2;
					num13 = 0;
					goto IL_047f;
				case 15:
				{
					TweenerCore<float, float, FloatOptions> tweenerCore = ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(((Image)(((Item_AttributeBase)(this)).u_ComImg_AttributeModifiedImage)).DOFillAmount((num5), (num11 * num14)))).From((num8), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).OnStart((TweenCallback)(new TweenCallback(obj.<StartGrowthTween>b__2)));
					((DG.Tweening.Sequence)(_growthSequence)).Append((Tween)(tweenerCore));
					num13 = ExprUtility.Add((num13), (1));
					goto IL_047f;
				}
				case 13:
					obj = new <>c__DisplayClass34_1();
					obj.<>4__this = this;
					obj.currentGrade = upgradeGrades[num13];
					num = ((num13 != 0) ? 17 : 14);
					break;
				case 14:
					num8 = num3;
					num6 = ((!flag) ? 1913848805 : 1908845755);
					num = 5;
					break;
				case 5:
					num5 = num6;
					if (!flag)
					{
						num7 = num3;
						goto IL_04e0;
					}
					num = 19;
					break;
				case 21:
					num2 += num3 + 1908845755 - num4;
					goto IL_0281;
				case 4:
					{
						((DG.Tweening.Sequence)(_growthSequence)).OnComplete((TweenCallback)((TweenCallback)(() =>
						{
							int num20 = 0;
							while (true)
							{
								switch (num20)
								{
								default:
									((Selectable)(((Item_AttributeBase)(this)).u_ComBtn_AddUIButton)).interactable = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
									if (_isPreview)
									{
										return;
									}
									break;
								case 1:
									((Item_Attribute)(this)).Update((cfg.Cultivation.EAttributeType)((int)_type), (_targetValue), (Action<RectTransform, string, string>)(null));
									return;
								}
								num20 = 1;
							}
						})));
						TweenExtensions.Play((DG.Tweening.Sequence)(_growthSequence));
						return;
					}
					IL_046c:
					num = 4;
					break;
					IL_009d:
					num = 15;
					break;
					IL_04fc:
					num10 = num9;
					num = 1;
					break;
					IL_047f:
					num = 12;
					break;
					IL_04e0:
					num12 = num7;
					num = 20;
					break;
					IL_0281:
					num = 0;
					break;
				}
			}
		}

		public void SetAddBtnAlpha(float alpha)
		{
			((CanvasGroup)(((Item_AttributeBase)(this)).u_ComBtn_AddCanvasGroup)).alpha = (alpha);
		}
	}
}
