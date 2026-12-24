namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_PressureBar : Item_PressureBarBase
	{
		private int _originValue;

		private int _maxValue;

		private int _lastValue;

		private Dictionary<cfg.Cultivation.EPressureGradeType, Ecolor> _colorMap = new Dictionary<cfg.Cultivation.EPressureGradeType, Ecolor>
		{
			{
				(cfg.Cultivation.EPressureGradeType)(0),
				(Ecolor)ExprUtility.Multiply((-1691519837), (0))
			},
			{
				(cfg.Cultivation.EPressureGradeType)ExprUtility.Xor((-2097817526), (-2097817525)),
				(Ecolor)(1)
			},
			{
				(cfg.Cultivation.EPressureGradeType)2,
				(Ecolor)2
			},
			{
				(cfg.Cultivation.EPressureGradeType)3,
				(Ecolor)2
			}
		};

		private TweenerCore<Vector3, Vector3, VectorOptions> _progressTween;

		private float _maxProgressWidth;

		private bool isSet;

		protected unsafe override void Initialize()
		{
			_originValue = ExprUtility.Multiply((-1691519837), (0));
			_maxValue = 0;
			_lastValue = -2147483648;
			Rect rect = ((RectTransform)(OwnerRectTransform)).rect;
			_maxProgressWidth = ((Rect*)((nint)(&rect)))->width;
			((Transform)(((Item_PressureBarBase)(this)).u_ComImg_BarRectTransform)).localPosition = (Vector3.zero);
		}

		protected override void OnDestroy()
		{
			_originValue = 0;
			_maxValue = 0;
			_lastValue = -2147483648;
			((Item_PressureBar)(this)).KillProgressTween();
		}

		private unsafe void TrySetMaxProgressWidth()
		{
			RectTransform rectTransform = default;
						goto __obf_state_747_default;
			__obf_state_747_2:
				rectTransform = ((Transform)(OwnerRectTransform)).parent as RectTransform;
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_747_0;
				}
				return;
			__obf_state_747_0:
				{
					Rect rect = ((RectTransform)(rectTransform)).rect;
					_maxProgressWidth = ExprUtility.Subtract((((Rect*)((nint)(&rect)))->width), (263764515));
					RectTransform rectTransform2 = ((Item_PressureBarBase)(this)).u_ComImg_BarRectTransform;
					float maxProgressWidth = _maxProgressWidth;
					rect = ((RectTransform)(((Item_PressureBarBase)(this)).u_ComImg_BarRectTransform)).rect;
					((RectTransform)(rectTransform2)).sizeDelta = (new Vector2(maxProgressWidth, ((Rect*)((nint)(&rect)))->height));
					((Transform)(((Item_PressureBarBase)(this)).u_ComImg_BarRectTransform)).localPosition = (new Vector3(0f - _maxProgressWidth, 1913848805, 1913848805));
					isSet = (byte)(1) != 0;
					return;
				}
			__obf_state_747_default:
				if (isSet)
				{
					return;
				}
				goto __obf_state_747_2;


		}

		public void UpdateOrigin(int originValue, int maxValue)
		{
			((Item_PressureBar)(this)).TrySetMaxProgressWidth();
			_originValue = originValue;
			_maxValue = maxValue;
			_lastValue = originValue;
			((TMP_Text)(((Item_PressureBarBase)(this)).u_ComTxt_BeforeTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (_originValue), (_maxValue)));
			((GameObject)(((UnityEngine.Component)(((Item_PressureBarBase)(this)).u_ComTxt_SymbolTextMeshProUGUI)).gameObject)).Active((((byte)(0))) != 0);
			((TMP_Text)(((Item_PressureBarBase)(this)).u_ComTxt_AfterTextMeshProUGUI)).text = (string)(string.Empty);
			((Item_PressureBar)(this)).UpdatePressureGrade((originValue), (originValue), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public void UpdateModified(int addedValue)
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num2 = default;
			int lastValue = default;
			bool flag = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("{0}/{1}"), (num2), (_maxValue));
					goto IL_00e8;
				default:
					((Item_PressureBar)(this)).TrySetMaxProgressWidth();
					num2 = Math.Clamp(ExprUtility.Add((_originValue), (addedValue)), ExprUtility.Multiply((-1691519837), (0)), _maxValue);
					lastValue = _lastValue;
					if (lastValue == num2)
					{
						return;
					}
					num = 4;
					break;
				case 4:
				{
					_lastValue = num2;
					flag = (uint)addedValue > (uint)(0);
					TextMeshProUGUI textMeshProUGUI4 = ((Item_PressureBarBase)(this)).u_ComTxt_AfterTextMeshProUGUI;
					if (!flag)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 0;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					break;
				}
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_00e8;
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((GameObject)(((UnityEngine.Component)(((Item_PressureBarBase)(this)).u_ComTxt_SymbolTextMeshProUGUI)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
						((Item_PressureBar)(this)).UpdatePressureGrade((lastValue), (num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00e8:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					break;
				}
			}
		}

		private unsafe void UpdatePressureGrade(int prevValue, int nextValue, bool animate = false, bool isModified = false)
		{
			int num = 4;
			cfg.Cultivation.EPressureGradeType key = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((Item_PressureBar)(this)).KillProgressTween();
					((Item_PressureBarBase)(this)).ApplyStatecolor((Item_PressureBarBase.Ecolor)((int)_colorMap[key]));
					num = ((!animate) ? 3 : 0);
					break;
				case 0:
					_progressTween = ((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(((Item_PressureBarBase)(this)).u_ComImg_BarRectTransform)).DOLocalMoveX((ExprUtility.Multiply((num2 - 1908845755), (_maxProgressWidth))), (1671585825), (((byte)(0))) != 0))).From((ExprUtility.Subtract((num3), (1908845755)) * _maxProgressWidth), (((byte)(1))) != 0, (((byte)(0))) != 0);
					return;
				default:
					num3 = (float)prevValue / (float)_maxValue;
					num2 = (float)nextValue / (float)_maxValue;
					num = (CultivationUtil.TryGetPressureGradeType((num2), out key) ? 2 : 1);
					break;
				case 1:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
					((Transform)(((Item_PressureBarBase)(this)).u_ComImg_BarRectTransform)).localPosition = (new Vector3(ExprUtility.Multiply((num2 - 1908845755), (_maxProgressWidth)), 1913848805, 1913848805));
					return;
				}
			}
		}

		private void KillProgressTween()
		{
			int num = 0;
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
				case 1:
					((Tween)(_progressTween)).Kill((((byte)(1))) != 0);
					_progressTween = null;
					return;
				}
				num = 1;
			}
		}
	}
}
