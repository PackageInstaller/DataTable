namespace VGame.YIUI.Common
{
	public sealed class Item_CultiveRating_Cell : Item_CultiveRating_CellBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass30_1
		{
			public cfg.Cultivation.AttributeGrade currentGrade;

			public Item_CultiveRating_Cell <>4__this;

			internal void <StartGrowthTween>b__2()
			{
				((Item_CultiveRating_Cell)(<>4__this)).UpdateCurrentGrade((cfg.Cultivation.AttributeGrade)(currentGrade));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventAddGrowthAction>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009c;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_009c;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_009c:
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

		private static readonly int ShowHash = Animator.StringToHash((string)("Show"));

		private static readonly int HintHash = Animator.StringToHash((string)("Hint"));

		private static readonly int NodeHash = Animator.StringToHash((string)("Node"));

		private TextMeshProUGUI u_ComText_AttributeNameTextMeshProUGUI;

		private TextMeshProUGUI u_ComText_AttributeValueTextMeshProUGUI;

		private TextMeshProUGUI u_ComText_AttributeAddedValueTextMeshProUGUI;

		private cfg.Cultivation.EAttributeType _type;

		private int _value;

		private cfg.Cultivation.AttributeGrade _grade;

		private int _targetValue;

		private bool _isPreview;

		private DG.Tweening.Sequence _growthSequence;

		protected override void Initialize()
		{
			_targetValue = -2147483648;
			_isPreview = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected override void OnDestroy()
		{
			_targetValue = -2147483648;
			_isPreview = (byte)(0) != 0;
			((Item_CultiveRating_Cell)(this)).KillGrowthTween();
		}

		protected override void OnEventClickAction()
		{
			string title = CultivationViewUtil.GetCharAttributeName((cfg.Cultivation.EAttributeType)((int)_type));
			string desc = CultivationViewUtil.GetCharAttributeDesc((cfg.Cultivation.EAttributeType)((int)_type));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = ((Item_CultiveRating_CellBase)(this)).u_ComClickRectTransform,
				title = title,
				desc = desc
			}), (EWindowOpenOption)(0)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnEventAddGrowthAction>d__15))]
		protected unsafe override ETTask OnEventAddGrowthAction()
		{
			<OnEventAddGrowthAction>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void GroupInit(TextMeshProUGUI name, TextMeshProUGUI value, TextMeshProUGUI added)
		{
			u_ComText_AttributeNameTextMeshProUGUI = name;
			u_ComText_AttributeValueTextMeshProUGUI = value;
			u_ComText_AttributeAddedValueTextMeshProUGUI = added;
		}

		public unsafe void Update(cfg.Cultivation.EAttributeType type, int value)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					num = (CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)type), (value), out _grade) ? 2 : 1);
					break;
				case 2:
					_type = type;
					_value = value;
					_targetValue = value;
					_isPreview = (byte)(0) != 0;
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_CultiveRating_Cell)(this)).StopGrowthAnimation();
					((Item_CultiveRating_Cell)(this)).UpdateOriginAttribute();
					((Item_CultiveRating_Cell)(this)).UpdateCurrentGrade((cfg.Cultivation.AttributeGrade)(_grade));
					((Item_CultiveRating_Cell)(this)).SetGrowthActive((((byte)(0))) != 0);
					return;
				}
			}
		}

		private void UpdateOriginAttribute()
		{
						goto __obf_state_1243_default;
			__obf_state_1243_0:
				if ((UnityEngine.Object)(u_ComText_AttributeValueTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1243_4;
				}
				goto IL_0069;
			__obf_state_1243_3:
				((TMP_Text)(u_ComText_AttributeNameTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetAttributeName((cfg.Cultivation.EAttributeType)((int)_type)));
				goto IL_0071;
			__obf_state_1243_4:
				((TMP_Text)(u_ComText_AttributeValueTextMeshProUGUI)).text = (string)(_value.ToString());
				goto IL_0069;
			__obf_state_1243_default:
				if ((UnityEngine.Object)(u_ComText_AttributeNameTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1243_3;
				}
				goto IL_0071;
			__obf_state_1243_2:
				{
					((Image)(((Item_CultiveRating_CellBase)(this)).u_ComImg_AttributeOriginProceduralImage)).fillAmount = (((Item_CultiveRating_Cell)(this)).GetProgress((_value), (cfg.Cultivation.AttributeGrade)(_grade)));
					return;
				}
			IL_0069:
				goto __obf_state_1243_2;
			IL_0071:
				goto __obf_state_1243_0;


		}

		private unsafe float GetProgress(int value, cfg.Cultivation.AttributeGrade grade)
		{
			cfg.Cultivation.AttributeGrade attributeGrade = default;
			CultivationUtil.TryGetNextAttributeGrade((cfg.Cultivation.EAttributeType)((int)_type), (cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(grade)).GradeType), out attributeGrade);
			return ((Item_CultiveRating_Cell)(this)).GetProgress((value), (cfg.Cultivation.AttributeGrade)(grade), (cfg.Cultivation.AttributeGrade)(attributeGrade));
		}

		private float GetProgress(int value, cfg.Cultivation.AttributeGrade grade, cfg.Cultivation.AttributeGrade nextGrade)
		{
			if (grade != null)
			{
				if (nextGrade == null)
				{
					return 1908845755;
				}
				switch (0)
				{
				default:
				{
					int num = value - ((cfg.Cultivation.AttributeGrade)(grade)).Limit;
					int num2 = ((cfg.Cultivation.AttributeGrade)(nextGrade)).Limit - ((cfg.Cultivation.AttributeGrade)(grade)).Limit;
					return (float)num / (float)num2;
				}
				}
			}
			return 1913848805;
		}

		private void UpdateCurrentGrade(cfg.Cultivation.AttributeGrade grade)
		{
			int num = 1;
			ProceduralImage proceduralImage3 = default;
			ProceduralImage proceduralImage = default;
			float num2 = default;
			while (true)
			{
				ProceduralImage proceduralImage2;
				float num3;
				switch (num)
				{
				case 2:
					proceduralImage2 = proceduralImage3;
					num3 = 1913848805;
					goto IL_00a0;
				case 0:
					proceduralImage2 = proceduralImage3;
					num3 = ((Item_CultiveRating_Cell)(this)).GetProgress((_value), (cfg.Cultivation.AttributeGrade)(_grade));
					goto IL_00a0;
				case 3:
					{
						((Image)(proceduralImage)).fillAmount = (num2);
						return;
					}
					IL_00a0:
					num2 = num3;
					proceduralImage = proceduralImage2;
					num = 3;
					continue;
				}
				((Item_CultiveRating_Cell)(this)).UpdateGradeStyle((cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(grade)).GradeType));
				ProceduralImage proceduralImage4 = ((Item_CultiveRating_CellBase)(this)).u_ComImg_AttributeOriginProceduralImage;
				if (((cfg.Cultivation.AttributeGrade)(grade)).GradeType != ((cfg.Cultivation.AttributeGrade)(_grade)).GradeType)
				{
					proceduralImage3 = proceduralImage4;
					num = 2;
				}
				else
				{
					proceduralImage3 = proceduralImage4;
					num = 0;
				}
			}
		}

		private unsafe void UpdateGradeStyle(cfg.Cultivation.EAttributeGradeType gradeType)
		{
			int num = 3;
			CAttributeGradeStyle cAttributeGradeStyle = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				default:
					cAttributeGradeStyle = ((TbAttributeGradeStyle)(((Tables)(CfgManager.tables)).TbAttributeGradeStyle)).GetOrDefault((cfg.Cultivation.EAttributeGradeType)((int)gradeType));
					num = ((cAttributeGradeStyle == null) ? 0 : 2);
					break;
				case 1:
					((Graphic)(((Item_CultiveRating_CellBase)(this)).u_ComText_GradeTextMeshProUGUI)).color = (color);
					return;
				case 2:
					((TMP_Text)(((Item_CultiveRating_CellBase)(this)).u_ComText_GradeTextMeshProUGUI)).text = (string)(Lang.GetText((((CAttributeGradeStyle)(cAttributeGradeStyle)).GradeName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					if (UIViewHelper.TryParseColor((string)(((CAttributeGradeStyle)(cAttributeGradeStyle)).TextColor2), out color))
					{
						num = 1;
						break;
					}
					return;
				case 0:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][CultiveRatingCell] 缺少属性评级样式配置 GradeType={0}"), (cfg.Cultivation.EAttributeGradeType)((int)gradeType))));
					return;
				}
			}
		}

		private void SetGrowthActive(bool active)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((Image)(((Item_CultiveRating_CellBase)(this)).u_ComImg_AttributeModifiedProceduralImage)).fillAmount = (((Image)(((Item_CultiveRating_CellBase)(this)).u_ComImg_AttributeOriginProceduralImage)).fillAmount);
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_CultiveRating_CellBase)(this)).u_ComImg_AttributeModifiedProceduralImage)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
					if (!active)
					{
						num = 2;
						continue;
					}
					return;
				default:
					if ((UnityEngine.Object)(u_ComText_AttributeAddedValueTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((GameObject)(((UnityEngine.Component)(u_ComText_AttributeAddedValueTextMeshProUGUI)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
					break;
				}
				num = 1;
			}
		}

		public void UpdateGrowth(int growthValue, bool isPreview)
		{
			int num = 3;
			int num2 = default;
			int targetValue = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 = 0;
					goto IL_015e;
				case 6:
					if (_targetValue > _value + growthValue)
					{
						num = 7;
						break;
					}
					goto IL_0169;
				case 1:
					targetValue = _targetValue;
					if (targetValue != num2)
					{
						num = 4;
						break;
					}
					return;
				case 7:
					((Item_CultiveRating_Cell)(this)).Update((cfg.Cultivation.EAttributeType)((int)_type), (_value));
					goto IL_0169;
				case 5:
					num2 = ExprUtility.Add((_value), (growthValue));
					if (num2 < 0)
					{
						num = 9;
						break;
					}
					goto IL_015e;
				case 8:
					((Item_CultiveRating_Cell)(this)).SetGrowthActive((((byte)(0))) != 0);
					return;
				case 2:
					((Item_CultiveRating_Cell)(this)).Update((cfg.Cultivation.EAttributeType)((int)_type), (_value));
					return;
				default:
					num = ((_grade == null) ? 8 : 0);
					break;
				case 0:
					num = ((growthValue > ExprUtility.Multiply((-1691519837), (0))) ? 6 : 2);
					break;
				case 4:
					{
						_targetValue = num2;
						_isPreview = isPreview;
						((Item_CultiveRating_Cell)(this)).SetGrowthActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((Item_CultiveRating_Cell)(this)).UpdateGrowthAttribute((growthValue));
						((Item_CultiveRating_Cell)(this)).PlayGrowthAnimation((targetValue), (num2), (1908845755));
						return;
					}
					IL_015e:
					num = 1;
					break;
					IL_0169:
					num = 5;
					break;
				}
			}
		}

		private void UpdateGrowthAttribute(int growthValue)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(u_ComText_AttributeAddedValueTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(u_ComText_AttributeAddedValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (growthValue)));
					return;
				}
				num = 0;
			}
		}

		private void StopGrowthAnimation()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					NumberAnimationManager.EndAnimationImmediately((TextMeshProUGUI)(u_ComText_AttributeValueTextMeshProUGUI));
					return;
				}
				((Item_CultiveRating_Cell)(this)).PlayAttributeAnimation((NodeHash));
				((Item_CultiveRating_Cell)(this)).KillGrowthTween();
				if ((UnityEngine.Object)(u_ComText_AttributeValueTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void PlayGrowthAnimation(int prevValue, int nextValue, float duration)
		{
			List<cfg.Cultivation.AttributeGrade> list = default;
						goto __obf_state_1244_default;
			__obf_state_1244_1:
				if (list.Count > (1))
				{
					goto __obf_state_1244_0;
				}
				goto IL_00a1;
			__obf_state_1244_0:
				((Item_CultiveRating_Cell)(this)).PlayAttributeAnimation((ShowHash));
				goto IL_0096;
			__obf_state_1244_2:
				((Item_CultiveRating_Cell)(this)).StartGrowthTween((List<cfg.Cultivation.AttributeGrade>)(list), (prevValue), (nextValue), (duration));
				if ((UnityEngine.Object)(u_ComText_AttributeValueTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1244_4;
				}
				return;
			__obf_state_1244_4:
				NumberAnimationManager.StartNumberAnimationWithDuration((TextMeshProUGUI)(u_ComText_AttributeValueTextMeshProUGUI), (prevValue), (nextValue), (duration), (string)("F0"));
				return;
			__obf_state_1244_3:
				((Item_CultiveRating_Cell)(this)).PlayAttributeAnimation((HintHash));
				goto IL_0096;
			__obf_state_1244_default:
				{
					((Item_CultiveRating_Cell)(this)).StopGrowthAnimation();
					list = CultivationUtil.GetUpgradeAttributeGrades((cfg.Cultivation.EAttributeType)((int)_type), (prevValue), (nextValue));
					if (!_isPreview)
					{
						goto __obf_state_1244_1;
					}
					goto IL_00a1;
				}
			IL_00a1:
				goto __obf_state_1244_3;
			IL_0096:
				goto __obf_state_1244_2;


		}

		private void PlayAttributeAnimation(int hash)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_CultiveRating_CellBase)(this)).u_ComItem_CultiveRating_CellAnimator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((Animator)(((Item_CultiveRating_CellBase)(this)).u_ComItem_CultiveRating_CellAnimator)).Play((hash), (0), (1913848805));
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
			int num = 11;
			float num18 = default;
			float num9 = default;
			float num13 = default;
			bool flag = default;
			int num2 = default;
			float num7 = default;
			float num3 = default;
			float num16 = default;
			float num8 = default;
			float num19 = default;
			float num11 = default;
			float num5 = default;
			float num4 = default;
			float num12 = default;
			float num17 = default;
			<>c__DisplayClass30_1 obj = default;
			while (true)
			{
				float num6;
				float num10;
				switch (num)
				{
				case 5:
					num18 = ((Item_CultiveRating_Cell)(this)).GetProgress((prevValue), (cfg.Cultivation.AttributeGrade)(upgradeGrades[0]));
					num9 = ((Item_CultiveRating_Cell)(this)).GetProgress((nextValue), (cfg.Cultivation.AttributeGrade)(upgradeGrades[upgradeGrades.Count - (1)]));
					num13 = (float)upgradeGrades.Count - -1492999995;
					num = (flag ? 12 : 0);
					break;
				case 2:
					num6 = 1908845755 - num18;
					goto IL_04bf;
				case 12:
					num13 = ExprUtility.Add((num13), (1908845755 - num18 + num9));
					goto IL_0278;
				case 15:
					if (num2 < upgradeGrades.Count)
					{
						num = 9;
						break;
					}
					goto IL_026c;
				case 4:
					num7 = num3;
					num16 = ((!flag) ? 1913848805 : 1908845755);
					num = 10;
					break;
				case 18:
					num8 = num19;
					if (flag)
					{
						num = 2;
						break;
					}
					num6 = num18;
					goto IL_04bf;
				case 7:
					if (num13 <= 1913848805)
					{
						num13 = 1908845755;
					}
					num = 19;
					break;
				case 13:
					num11 = num5;
					goto IL_032b;
				case 3:
					num7 = num4;
					num8 = num9;
					if (!flag)
					{
						num = 16;
						break;
					}
					num10 = num9;
					goto IL_04db;
				case 14:
					num11 = num12;
					goto IL_032b;
				case 19:
					num17 = ExprUtility.Divide((duration), (num13));
					num2 = 0;
					goto IL_018f;
				case 9:
					obj = new <>c__DisplayClass30_1();
					obj.<>4__this = this;
					obj.currentGrade = upgradeGrades[num2];
					num = ((num2 != 0) ? 1 : 17);
					break;
				case 17:
					num7 = num18;
					num19 = ((!flag) ? 1913848805 : 1908845755);
					num = 18;
					break;
				case 0:
					num13 += num18 + 1908845755 - num9;
					goto IL_0278;
				case 20:
				{
					TweenerCore<float, float, FloatOptions> tweenerCore2 = ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(((Image)(((Item_CultiveRating_CellBase)(this)).u_ComImg_AttributeModifiedProceduralImage)).DOFillAmount((num8), (num11 * num17)))).From((num7), (((byte)(1))) != 0, (((byte)(0))) != 0))).OnStart((TweenCallback)(new TweenCallback(obj.<StartGrowthTween>b__2)));
					((DG.Tweening.Sequence)(_growthSequence)).Append((Tween)(tweenerCore2));
					num2 += 1;
					goto IL_018f;
				}
				case 16:
					num10 = 1908845755 - num9;
					goto IL_04db;
				case 10:
					num8 = num16;
					num11 = 1908845755;
					goto IL_032b;
				default:
					if (upgradeGrades.Count == 0)
					{
						return;
					}
					num = 21;
					break;
				case 8:
				{
					cfg.Cultivation.AttributeGrade currentGrade = upgradeGrades[ExprUtility.Multiply((-1691519837), (0))];
					float num14 = ((Item_CultiveRating_Cell)(this)).GetProgress((prevValue), (cfg.Cultivation.AttributeGrade)(currentGrade));
					float num15 = ((Item_CultiveRating_Cell)(this)).GetProgress((nextValue), (cfg.Cultivation.AttributeGrade)(currentGrade));
					TweenerCore<float, float, FloatOptions> tweenerCore = ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(((Image)(((Item_CultiveRating_CellBase)(this)).u_ComImg_AttributeModifiedProceduralImage)).DOFillAmount((num15), (duration)))).From((num14), (((byte)(1))) != 0, (((byte)(0))) != 0))).OnStart((TweenCallback)((TweenCallback)(() =>
					{
						((Item_CultiveRating_Cell)(this)).UpdateCurrentGrade((cfg.Cultivation.AttributeGrade)(currentGrade));
					})));
					((DG.Tweening.Sequence)(_growthSequence)).Append((Tween)(tweenerCore));
					goto IL_026c;
				}
				case 21:
					_growthSequence = DOTween.Sequence();
					flag = ((nextValue < prevValue) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					num = ((upgradeGrades.Count != (1)) ? 5 : 8);
					break;
				case 1:
					if (num2 != upgradeGrades.Count - (1))
					{
						num3 = ((!flag) ? 1908845755 : 1913848805);
						num = 4;
					}
					else
					{
						num4 = ((!flag) ? 1908845755 : 1913848805);
						num = 3;
					}
					break;
				case 6:
					{
						((DG.Tweening.Sequence)(_growthSequence)).OnComplete((TweenCallback)((TweenCallback)(() =>
						{
							((Item_CultiveRating_Cell)(this)).PlayAttributeAnimation((NodeHash));
						})));
						TweenExtensions.Play((DG.Tweening.Sequence)(_growthSequence));
						return;
					}
					IL_018f:
					num = 15;
					break;
					IL_04bf:
					num5 = num6;
					num = 13;
					break;
					IL_0278:
					num = 7;
					break;
					IL_032b:
					num = 20;
					break;
					IL_04db:
					num12 = num10;
					num = 14;
					break;
					IL_026c:
					num = 6;
					break;
				}
			}
		}
	}
}
