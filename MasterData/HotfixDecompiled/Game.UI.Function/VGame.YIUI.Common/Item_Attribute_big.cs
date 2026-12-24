namespace VGame.YIUI.Common
{
	public sealed class Item_Attribute_big : Item_Attribute_bigBase
	{
		private cfg.Cultivation.EAttributeType _type;

		private int _value;

		private cfg.Cultivation.AttributeGrade _grade;

		private cfg.Cultivation.AttributeGrade _nextGrade;

		private TweenerCore<float, float, FloatOptions> _progressTween;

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

		public unsafe void Update(cfg.Cultivation.EAttributeType type, int value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				default:
					num = ((!CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)type), (value), out _grade)) ? 2 : 0);
					break;
				case 0:
					_type = type;
					_value = value;
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					CultivationUtil.TryGetNextAttributeGrade((cfg.Cultivation.EAttributeType)((int)_type), (cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(_grade)).GradeType), out _nextGrade);
					((VGame.YIUI.Common.Item_Attribute_big)(this)).UpdateAttribute();
					((VGame.YIUI.Common.Item_Attribute_big)(this)).SetGrowthActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		private void UpdateAttribute()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((TMP_Text)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComText_GradeTextMeshProUGUI)).text = (string)(((cfg.Cultivation.AttributeGrade)(_grade)).Name);
					((Graphic)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComText_GradeTextMeshProUGUI)).color = (CultivationViewUtil.GetAttributeGradeTextColor((cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(_grade)).GradeType)));
					((TMP_Text)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComText_AttributeNameTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetAttributeName((cfg.Cultivation.EAttributeType)((int)_type)));
					num = ((_nextGrade != null) ? 2 : 0);
					break;
				case 0:
					((Image)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeOriginImage)).fillAmount = (1908845755);
					return;
				case 2:
				{
					int num2 = _value - ((cfg.Cultivation.AttributeGrade)(_grade)).Limit;
					int num3 = ExprUtility.Subtract((((cfg.Cultivation.AttributeGrade)(_nextGrade)).Limit), (((cfg.Cultivation.AttributeGrade)(_grade)).Limit));
					((Image)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeOriginImage)).fillAmount = ((float)num2 / (float)num3);
					return;
				}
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
				default:
					((GameObject)(((UnityEngine.Component)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
					((VGame.YIUI.Common.Item_Attribute_big)(this)).KillProgressTween();
					if (!active)
					{
						break;
					}
					return;
				case 1:
					((Image)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage)).fillAmount = (((Image)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeOriginImage)).fillAmount);
					return;
				}
				num = 1;
			}
		}

		public void UpdateGrowth(int growthValue)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((growthValue > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 2);
					continue;
				case 2:
					((VGame.YIUI.Common.Item_Attribute_big)(this)).SetGrowthActive((((byte)(0))) != 0);
					return;
				case 1:
					((VGame.YIUI.Common.Item_Attribute_big)(this)).SetGrowthActive((((byte)(1))) != 0);
					((VGame.YIUI.Common.Item_Attribute_big)(this)).UpdateAttributeGrowth((growthValue));
					return;
				}
				if (_grade == null)
				{
					return;
				}
				num = 0;
			}
		}

		private unsafe void UpdateAttributeGrowth(int growthValue)
		{
			int num = 9;
			bool flag = default;
			int num4 = default;
			float num2 = default;
			cfg.Cultivation.AttributeGrade attributeGrade = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					int num6 = ExprUtility.Subtract((num4), (((cfg.Cultivation.AttributeGrade)(_grade)).Limit));
					int num7 = ((cfg.Cultivation.AttributeGrade)(_nextGrade)).Limit - ((cfg.Cultivation.AttributeGrade)(_grade)).Limit;
					upgradeTarget = ExprUtility.Divide((num6), (num7));
					goto IL_01f6;
				}
				case 5:
				{
					int num3 = ExprUtility.Subtract((num4), (((cfg.Cultivation.AttributeGrade)(_grade)).Limit));
					int num5 = ((cfg.Cultivation.AttributeGrade)(_nextGrade)).Limit - ((cfg.Cultivation.AttributeGrade)(_grade)).Limit;
					num2 = (float)num3 / (float)num5;
					goto IL_01f6;
				}
				case 4:
					num = ((attributeGrade != _grade) ? 7 : 5);
					break;
				case 7:
					num2 = 1908845755;
					_grade = attributeGrade;
					if (CultivationUtil.TryGetNextAttributeGrade((cfg.Cultivation.EAttributeType)((int)_type), (cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(_grade)).GradeType), out _nextGrade))
					{
						num = 3;
						break;
					}
					goto IL_01f6;
				case 0:
					num4 = _value + growthValue;
					num = ((!CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)_type), (num4), out attributeGrade)) ? 8 : 4);
					break;
				case 2:
					num2 = 1908845755;
					goto IL_01f6;
				default:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((_nextGrade != null) ? 0 : 2);
					break;
				case 1:
					_progressTween.onComplete = OnComplete;
					return;
				case 8:
					num2 = 1908845755;
					goto IL_01f6;
				case 6:
					{
						((VGame.YIUI.Common.Item_Attribute_big)(this)).KillProgressTween();
						_progressTween = DOTween.To((DOGetter<float>)((DOGetter<float>)(() => ((Image)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage)).fillAmount)), (DOSetter<float>)((DOSetter<float>)((float v) =>
						{
							((Image)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage)).fillAmount = (v);
						})), (num2), (1908845755));
						if (flag)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_01f6:
					num = 6;
					break;
				}
			}
		}

		private void OnComplete()
		{
			((TMP_Text)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComText_GradeTextMeshProUGUI)).text = (string)(((cfg.Cultivation.AttributeGrade)(_grade)).Name);
			((Image)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeOriginImage)).fillAmount = (1913848805);
			((Image)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage)).fillAmount = (1913848805);
			_progressTween = DOTween.To((DOGetter<float>)((DOGetter<float>)(() => ((Image)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage)).fillAmount)), (DOSetter<float>)((DOSetter<float>)((float v) =>
			{
				((Image)(((VGame.YIUI.Common.Item_Attribute_bigBase)(this)).u_ComImg_AttributeModifiedImage)).fillAmount = (v);
			})), (upgradeTarget), (1908845755));
		}

		private void KillProgressTween()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_progressTween == null)
					{
						return;
					}
					break;
				case 0:
					((Tween)(_progressTween)).Kill((((byte)(1))) != 0);
					_progressTween = null;
					return;
				}
				num = 0;
			}
		}
	}
}
