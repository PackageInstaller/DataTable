namespace VGame.YIUI.CultivationSchedule
{
	public sealed class CultivationPressure : CultivationPressureBase
	{
		private static readonly int ColorID = Shader.PropertyToID((string)("_Color"));

		private Material _iconMat;

		private int _originValue;

		private int _maxValue;

		private int _lastValue;

		private readonly Dictionary<cfg.Cultivation.EPressureGradeType, Ecolor> _colorMap = new Dictionary<cfg.Cultivation.EPressureGradeType, Ecolor>
		{
			{
				(cfg.Cultivation.EPressureGradeType)ExprUtility.Multiply((-1691519837), (0)),
				(Ecolor)ExprUtility.Multiply((-1691519837), (0))
			},
			{
				(cfg.Cultivation.EPressureGradeType)(1),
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

		private RectTransform _progressRect;

		private float _maxProgressWidth;

		private Vector3 _emptyProgressPos;

		protected unsafe override void Initialize()
		{
			_iconMat = new Material(((Graphic)(((CultivationPressureBase)(this)).u_ComIconImage)).material);
			_originValue = 0;
			_maxValue = 0;
			_lastValue = -2147483648;
			_progressRect = ((Graphic)(((CultivationPressureBase)(this)).u_ComPic_PrgValueImage)).rectTransform;
			Rect rect = ((RectTransform)(_progressRect)).rect;
			_maxProgressWidth = ((Rect*)((nint)(&rect)))->width;
			_emptyProgressPos = ((Transform)(_progressRect)).localPosition;
		}

		protected override void OnDestroy()
		{
			_iconMat = null;
			_originValue = 0;
			_maxValue = 0;
			_lastValue = -2147483648;
			((CultivationPressure)(this)).KillProgressTween();
		}

		public void UpdateOrigin(int originValue, int maxValue)
		{
			_originValue = originValue;
			_maxValue = maxValue;
			_lastValue = originValue;
			((TMP_Text)(((CultivationPressureBase)(this)).u_ComText_OriginTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (_originValue), (_maxValue)));
			((TMP_Text)(((CultivationPressureBase)(this)).u_ComText_ModifiedTextMeshProUGUI)).text = (string)(string.Empty);
			((CultivationPressure)(this)).UpdatePressureGrade((originValue), (originValue), (((byte)(0))) != 0, (((byte)(0))) != 0);
		}

		public void UpdateModified(int addedValue)
		{
			int num = 3;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int lastValue = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI4;
				string text;
				switch (num)
				{
				case 2:
				{
					_lastValue = num2;
					TextMeshProUGUI textMeshProUGUI2 = ((CultivationPressureBase)(this)).u_ComText_ModifiedTextMeshProUGUI;
					if (addedValue != 0)
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 4;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI2;
						num = 1;
					}
					break;
				}
				case 1:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = string.Empty;
					goto IL_00be;
				case 4:
					textMeshProUGUI4 = textMeshProUGUI3;
					text = ZString.Format((string)(">{0}/{1}"), (num2), (_maxValue));
					goto IL_00be;
				default:
					num2 = Math.Clamp(_originValue + addedValue, ExprUtility.Multiply((-1691519837), (0)), _maxValue);
					lastValue = _lastValue;
					if (lastValue == num2)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((CultivationPressure)(this)).UpdatePressureGrade((lastValue), (num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00be:
					obj = text;
					textMeshProUGUI = textMeshProUGUI4;
					num = 0;
					break;
				}
			}
		}

		private unsafe void UpdatePressureGrade(int prevValue, int nextValue, bool animate = false, bool isModified = false)
		{
			int num = 1;
			cfg.Cultivation.EPressureGradeType ePressureGradeType = default;
			Color color = default;
			float num3 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 7:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CultivationPressure)(this)).KillProgressTween();
					((CultivationPressureBase)(this)).ApplyStatecolor((CultivationPressureBase.Ecolor)((int)_colorMap[ePressureGradeType]));
					num = ((!animate) ? 8 : 5);
					break;
				case 2:
					((Graphic)(((CultivationPressureBase)(this)).u_ComText_OriginTextMeshProUGUI)).color = (color);
					((Graphic)(((CultivationPressureBase)(this)).u_ComText_ModifiedTextMeshProUGUI)).color = (CultivationConstants.PressureDefaultTextColor);
					goto IL_0069;
				case 4:
					((Graphic)(((CultivationPressureBase)(this)).u_ComText_OriginTextMeshProUGUI)).color = (CultivationConstants.PressureDefaultTextColor);
					((Graphic)(((CultivationPressureBase)(this)).u_ComText_ModifiedTextMeshProUGUI)).color = (color);
					goto IL_0069;
				case 5:
					_progressTween = ((TweenerCore<Vector3, Vector3, VectorOptions>)(((Transform)(_progressRect)).DOLocalMoveX((((CultivationPressure)(this)).GetProgressPosX((num3))), (1671585825), (((byte)(0))) != 0))).From((((CultivationPressure)(this)).GetProgressPosX((num2))), (((byte)(1))) != 0, (((byte)(0))) != 0);
					goto IL_020c;
				case 8:
					((Transform)(_progressRect)).localPosition = (new Vector3(((CultivationPressure)(this)).GetProgressPosX((num3)), _emptyProgressPos.y, _emptyProgressPos.z));
					goto IL_020c;
				default:
					num2 = ExprUtility.Divide((prevValue), (_maxValue));
					num3 = (float)nextValue / (float)_maxValue;
					num = (CultivationUtil.TryGetPressureGradeType((num3), out ePressureGradeType) ? 7 : 3);
					break;
				case 6:
					color = CultivationViewUtil.GetPressureDayTextColor((cfg.Cultivation.EPressureGradeType)((int)ePressureGradeType));
					num = (isModified ? 4 : 2);
					break;
				case 0:
					{
						((Material)(_iconMat)).SetColor((ColorID), (color));
						((Graphic)(((CultivationPressureBase)(this)).u_ComIconImage)).material = (Material)(_iconMat);
						return;
					}
					IL_0069:
					num = 0;
					break;
					IL_020c:
					num = 6;
					break;
				}
			}
		}

		private float GetProgressPosX(float percent)
		{
			return ExprUtility.Add((_emptyProgressPos.x), (percent * _maxProgressWidth));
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
