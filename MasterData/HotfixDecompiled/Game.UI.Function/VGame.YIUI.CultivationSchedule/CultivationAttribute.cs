namespace VGame.YIUI.CultivationSchedule
{
	public sealed class CultivationAttribute : CultivationAttributeBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass26_1
		{
			public cfg.Cultivation.AttributeGrade currentGrade;

			public CultivationAttribute <>4__this;

			internal void <StartGrowthTween>b__2()
			{
				((CultivationAttribute)(<>4__this)).UpdateCurrentGrade((cfg.Cultivation.AttributeGrade)(currentGrade));
			}
		}

		private static readonly int ShowHash = Animator.StringToHash((string)("Show"));

		private static readonly int HintHash = Animator.StringToHash((string)("Hint"));

		private static readonly int NodeHash = Animator.StringToHash((string)("Node"));

		private cfg.Cultivation.EAttributeType _type;

		private int _value;

		private cfg.Cultivation.AttributeGrade _grade;

		private int _targetValue;

		private bool _isPreview;

		private Animator _animator;

		private DG.Tweening.Sequence _growthSequence;

		protected override void Initialize()
		{
			_animator = ((GameObject)(((UnityEngine.Component)(((CultivationAttributeBase)(this)).u_ComCultivationAttributeRectTransform)).gameObject)).GetComponent<Animator>();
			_targetValue = -2147483648;
			_isPreview = (byte)(0) != 0;
		}

		protected override void OnDestroy()
		{
			_targetValue = -2147483648;
			_isPreview = (byte)(0) != 0;
			((CultivationAttribute)(this)).KillGrowthTween();
		}

		protected override void OnEventClickAction()
		{
			string text = CultivationViewUtil.GetCharAttributeName((cfg.Cultivation.EAttributeType)((int)_type));
			string text2 = CultivationViewUtil.GetCharAttributeDesc((cfg.Cultivation.EAttributeType)((int)_type));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(((CultivationAttributeBase)(this)).u_ComClickRectTransform), (string)(text2), (string)(text), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		public unsafe void Update(cfg.Cultivation.EAttributeType type, int value)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogWarning((string)("[CultivationAttribute] u_ComCultivationAttributeRectTransform 未绑定，请检查 Prefab 配置"));
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				default:
					num = ((!(UnityEngine.Object)(((CultivationAttributeBase)(this)).u_ComCultivationAttributeRectTransform) == (UnityEngine.Object)(null)) ? 4 : 0);
					break;
				case 3:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 4:
					num = (CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)type), (value), out _grade) ? 1 : 3);
					break;
				case 1:
					_type = type;
					_value = value;
					_targetValue = value;
					_isPreview = (byte)(0) != 0;
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CultivationAttribute)(this)).UpdateOriginAttribute();
					((CultivationAttribute)(this)).UpdateCurrentGrade((cfg.Cultivation.AttributeGrade)(_grade));
					((CultivationAttribute)(this)).SetGrowthActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((CultivationAttribute)(this)).StopGrowthAnimation();
					return;
				}
			}
		}

		private void UpdateOriginAttribute()
		{
			((TMP_Text)(((CultivationAttributeBase)(this)).u_ComText_AttributeNameTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetAttributeName((cfg.Cultivation.EAttributeType)((int)_type)));
			((TMP_Text)(((CultivationAttributeBase)(this)).u_ComText_AttributeValueTextMeshProUGUI)).text = (string)(_value.ToString());
			((Image)(((CultivationAttributeBase)(this)).u_ComImg_AttributeOriginImage)).fillAmount = (((CultivationAttribute)(this)).GetProgress((_value), (cfg.Cultivation.AttributeGrade)(_grade)));
		}

		private unsafe float GetProgress(int value, cfg.Cultivation.AttributeGrade grade)
		{
			cfg.Cultivation.AttributeGrade attributeGrade = default;
			CultivationUtil.TryGetNextAttributeGrade((cfg.Cultivation.EAttributeType)((int)_type), (cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(grade)).GradeType), out attributeGrade);
			return ((CultivationAttribute)(this)).GetProgress((value), (cfg.Cultivation.AttributeGrade)(grade), (cfg.Cultivation.AttributeGrade)(attributeGrade));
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
					int num = ExprUtility.Subtract((value), (((cfg.Cultivation.AttributeGrade)(grade)).Limit));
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
					goto IL_00a0;
				case 0:
					image2 = image3;
					num3 = ((CultivationAttribute)(this)).GetProgress((_value), (cfg.Cultivation.AttributeGrade)(_grade));
					goto IL_00a0;
				case 3:
					{
						((Image)(image)).fillAmount = (num2);
						return;
					}
					IL_00a0:
					num2 = num3;
					image = image2;
					num = 3;
					continue;
				}
				((CultivationAttribute)(this)).UpdateGradeStyle((cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(grade)).GradeType));
				Image image4 = ((CultivationAttributeBase)(this)).u_ComImg_AttributeOriginImage;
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
					num = ((cAttributeGradeStyle == null) ? 0 : 1);
					break;
				case 2:
					((Graphic)(((CultivationAttributeBase)(this)).u_ComText_GradeTextMeshProUGUI)).color = (color);
					return;
				case 1:
					((TMP_Text)(((CultivationAttributeBase)(this)).u_ComText_GradeTextMeshProUGUI)).text = (string)(Lang.GetText((((CAttributeGradeStyle)(cAttributeGradeStyle)).GradeName), (((byte)(0))) != 0));
					if (UIViewHelper.TryParseColor((string)(((CAttributeGradeStyle)(cAttributeGradeStyle)).TextColor2), out color))
					{
						num = 2;
						break;
					}
					return;
				case 0:
					Log.Error((string)(ZString.Format((string)("[CultivationInherit][CultivationAttribute] 缺少属性评级样式配置 GradeType={0}"), (cfg.Cultivation.EAttributeGradeType)((int)gradeType))));
					return;
				}
			}
		}

		private void SetGrowthActive(bool active)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Image)(((CultivationAttributeBase)(this)).u_ComImg_AttributeModifiedImage)).fillAmount = (((Image)(((CultivationAttributeBase)(this)).u_ComImg_AttributeOriginImage)).fillAmount);
					return;
				}
				((GameObject)(((UnityEngine.Component)(((CultivationAttributeBase)(this)).u_ComText_AttributeAddedValueTextMeshProUGUI)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((CultivationAttributeBase)(this)).u_ComImg_AttributeModifiedImage)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
				((UIBase)(((CultivationAttributeBase)(this)).u_UICultivationAttributeGrowthItem)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				if (!active)
				{
					num = 0;
					continue;
				}
				return;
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
					((CultivationAttribute)(this)).SetGrowthActive((((byte)(0))) != 0);
					return;
				case 7:
					((CultivationAttribute)(this)).Update((cfg.Cultivation.EAttributeType)((int)_type), (_value));
					goto IL_014b;
				default:
					num = ((_grade == null) ? 9 : 5);
					break;
				case 6:
					num2 = 0;
					goto IL_0135;
				case 8:
					((CultivationAttribute)(this)).Update((cfg.Cultivation.EAttributeType)((int)_type), (_value));
					return;
				case 5:
					num = ((growthValue > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 8);
					break;
				case 2:
					num2 = _value + growthValue;
					if (num2 < 0)
					{
						num = 6;
						break;
					}
					goto IL_0135;
				case 4:
					if (_targetValue > _value + growthValue)
					{
						num = 7;
						break;
					}
					goto IL_014b;
				case 0:
					targetValue = _targetValue;
					if (targetValue != num2)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					{
						_targetValue = num2;
						_isPreview = isPreview;
						((CultivationAttribute)(this)).SetGrowthActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((CultivationAttribute)(this)).UpdateGrowthAttribute((growthValue));
						((CultivationAttribute)(this)).PlayGrowthAnimation((targetValue), (num2), (1908845755));
						return;
					}
					IL_0135:
					num = 0;
					break;
					IL_014b:
					num = 2;
					break;
				}
			}
		}

		private unsafe void UpdateGrowthAttribute(int growthValue)
		{
			((TMP_Text)(((CultivationAttributeBase)(this)).u_ComText_AttributeAddedValueTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (growthValue)));
			cfg.Cultivation.EAttributeGrowthLevelType eAttributeGrowthLevelType = default;
			((CultivationAttributeGrowthItem)(((CultivationAttributeBase)(this)).u_UICultivationAttributeGrowthItem)).Update(((CultivationUtil.TryGetAttributeGrowthLevelType((cfg.Cultivation.EAttributeType)((int)_type), (cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(_grade)).GradeType), (growthValue), out eAttributeGrowthLevelType) ? ((byte)1) : ((byte)0))) != 0, (cfg.Cultivation.EAttributeGrowthLevelType)((int)eAttributeGrowthLevelType));
		}

		private void StopGrowthAnimation()
		{
			((CultivationAttribute)(this)).PlayAttributeAnimation((NodeHash));
			((CultivationAttribute)(this)).KillGrowthTween();
			NumberAnimationManager.EndAnimationImmediately((TextMeshProUGUI)(((CultivationAttributeBase)(this)).u_ComText_AttributeValueTextMeshProUGUI));
		}

		private void PlayGrowthAnimation(int prevValue, int nextValue, float duration)
		{
			List<cfg.Cultivation.AttributeGrade> list = default;
						goto __obf_state_728_default;
			__obf_state_728_5:
				((CultivationAttribute)(this)).PlayAttributeAnimation((ShowHash));
				goto IL_00d2;
			__obf_state_728_3:
				((CultivationAttribute)(this)).PlayAttributeAnimation((HintHash));
				goto IL_00d2;
			__obf_state_728_2:
				if (list.Count > (1))
				{
					goto __obf_state_728_5;
				}
				goto IL_0058;
			__obf_state_728_0:
				((CultivationAttribute)(this)).StartGrowthTween((List<cfg.Cultivation.AttributeGrade>)(list), (prevValue), (nextValue), (duration));
				if (!(UnityEngine.Object)(((CultivationAttributeBase)(this)).u_ComText_AttributeValueTextMeshProUGUI) == (UnityEngine.Object)(null))
				{
					goto __obf_state_728_1;
				}
				return;
			__obf_state_728_default:
				((CultivationAttribute)(this)).StopGrowthAnimation();
				list = CultivationUtil.GetUpgradeAttributeGrades((cfg.Cultivation.EAttributeType)((int)_type), (prevValue), (nextValue));
				if (!_isPreview)
				{
					goto __obf_state_728_2;
				}
				goto IL_0058;
			__obf_state_728_1:
				{
					NumberAnimationManager.StartNumberAnimationWithDuration((TextMeshProUGUI)(((CultivationAttributeBase)(this)).u_ComText_AttributeValueTextMeshProUGUI), (prevValue), (nextValue), (duration), (string)("F0"));
					return;
				}
			IL_00d2:
				goto __obf_state_728_0;
			IL_0058:
				goto __obf_state_728_3;


		}

		private void PlayAttributeAnimation(int hash)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((Animator)(_animator)).Play((hash), (0), (1913848805));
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
			int num = 1;
			float num4 = default;
			float num2 = default;
			float num3 = default;
			bool flag = default;
			int num7 = default;
			float num16 = default;
			float num8 = default;
			float num14 = default;
			float num10 = default;
			<>c__DisplayClass26_1 obj = default;
			float num12 = default;
			float num17 = default;
			float num13 = default;
			float num11 = default;
			float num5 = default;
			float num9 = default;
			while (true)
			{
				float num6;
				float num15;
				switch (num)
				{
				case 11:
					num4 = ExprUtility.Add((num4), (ExprUtility.Subtract((1908845755), (num2)) + num3));
					goto IL_03c7;
				case 3:
					_growthSequence = DOTween.Sequence();
					flag = ((nextValue < prevValue) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					num = ((upgradeGrades.Count != (1)) ? 17 : 2);
					break;
				case 2:
				{
					cfg.Cultivation.AttributeGrade currentGrade = upgradeGrades[0];
					float num18 = ((CultivationAttribute)(this)).GetProgress((prevValue), (cfg.Cultivation.AttributeGrade)(currentGrade));
					float num19 = ((CultivationAttribute)(this)).GetProgress((nextValue), (cfg.Cultivation.AttributeGrade)(currentGrade));
					TweenerCore<float, float, FloatOptions> tweenerCore2 = ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(((Image)(((CultivationAttributeBase)(this)).u_ComImg_AttributeModifiedImage)).DOFillAmount((num19), (duration)))).From((num18), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).OnStart((TweenCallback)((TweenCallback)(() =>
					{
						((CultivationAttribute)(this)).UpdateCurrentGrade((cfg.Cultivation.AttributeGrade)(currentGrade));
					})));
					((DG.Tweening.Sequence)(_growthSequence)).Append((Tween)(tweenerCore2));
					goto IL_0359;
				}
				case 9:
					if (num7 >= upgradeGrades.Count)
					{
						goto IL_0359;
					}
					num = 12;
					break;
				case 19:
				{
					TweenerCore<float, float, FloatOptions> tweenerCore = ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(((Image)(((CultivationAttributeBase)(this)).u_ComImg_AttributeModifiedImage)).DOFillAmount((num16), (num8 * num14)))).From((num10), (((byte)(1))) != 0, (((byte)(0))) != 0))).OnStart((TweenCallback)(new TweenCallback(obj.<StartGrowthTween>b__2)));
					((DG.Tweening.Sequence)(_growthSequence)).Append((Tween)(tweenerCore));
					num7 = ExprUtility.Add((num7), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_04e7;
				}
				case 7:
					if (num7 != ExprUtility.Subtract((upgradeGrades.Count), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						num12 = (flag ? 1913848805 : 1908845755);
						num = 4;
					}
					else
					{
						num17 = (flag ? 1913848805 : 1908845755);
						num = 8;
					}
					break;
				case 4:
					num10 = num12;
					num13 = (flag ? 1908845755 : 1913848805);
					num = 13;
					break;
				case 12:
					obj = new <>c__DisplayClass26_1();
					obj.<>4__this = this;
					obj.currentGrade = upgradeGrades[num7];
					num = ((num7 != 0) ? 7 : 16);
					break;
				case 15:
					num6 = 1908845755 - num3;
					goto IL_051d;
				case 8:
					num10 = num17;
					num16 = num3;
					if (flag)
					{
						num6 = num3;
						goto IL_051d;
					}
					num = 15;
					break;
				case 6:
					num16 = num11;
					if (!flag)
					{
						num15 = num2;
						goto IL_0501;
					}
					num = 20;
					break;
				case 13:
					num16 = num13;
					num8 = 1908845755;
					goto IL_032d;
				default:
					if (upgradeGrades.Count == 0)
					{
						return;
					}
					num = 3;
					break;
				case 20:
					num15 = 1908845755 - num2;
					goto IL_0501;
				case 0:
					num8 = num5;
					goto IL_032d;
				case 14:
					if (num4 <= 1913848805)
					{
						num4 = 1908845755;
					}
					num = 21;
					break;
				case 5:
					num4 += ExprUtility.Add((num2), (1908845755)) - num3;
					goto IL_03c7;
				case 21:
					num14 = duration / num4;
					num7 = 0;
					goto IL_04e7;
				case 16:
					num10 = num2;
					num11 = ((!flag) ? 1913848805 : 1908845755);
					num = 6;
					break;
				case 18:
					num8 = num9;
					goto IL_032d;
				case 17:
					num2 = ((CultivationAttribute)(this)).GetProgress((prevValue), (cfg.Cultivation.AttributeGrade)(upgradeGrades[0]));
					num3 = ((CultivationAttribute)(this)).GetProgress((nextValue), (cfg.Cultivation.AttributeGrade)(upgradeGrades[ExprUtility.Subtract((upgradeGrades.Count), (1))]));
					num4 = (float)upgradeGrades.Count - -1492999995;
					num = ((!flag) ? 5 : 11);
					break;
				case 10:
					{
						((DG.Tweening.Sequence)(_growthSequence)).OnComplete((TweenCallback)((TweenCallback)(() =>
						{
							((CultivationAttribute)(this)).PlayAttributeAnimation((NodeHash));
						})));
						TweenExtensions.Play((DG.Tweening.Sequence)(_growthSequence));
						return;
					}
					IL_051d:
					num5 = num6;
					num = 0;
					break;
					IL_04e7:
					num = 9;
					break;
					IL_0359:
					num = 10;
					break;
					IL_032d:
					num = 19;
					break;
					IL_0501:
					num9 = num15;
					num = 18;
					break;
					IL_03c7:
					num = 14;
					break;
				}
			}
		}
	}
}
