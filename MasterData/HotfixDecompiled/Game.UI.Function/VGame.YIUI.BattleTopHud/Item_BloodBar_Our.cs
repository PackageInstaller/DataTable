namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_BloodBar_Our : Item_BloodBar_OurBase
	{
		private float maxIndexWidth;

		private bool isReversed;

		private static readonly int HintHash = Animator.StringToHash((string)("Hint"));

		private static readonly int Hint02Hash = Animator.StringToHash((string)("Hint_02"));

		private static readonly int NormalHash = Animator.StringToHash((string)("Normal"));

		private static readonly int HintNormalHash = Animator.StringToHash((string)("Hint_Normal"));

		private static readonly int Hint02NormalHash = Animator.StringToHash((string)("Hint_02_Normal"));

		private static readonly int BloodReduceHash = Animator.StringToHash((string)("Blood_reduce"));

		private static readonly int ShieldReduceHash = Animator.StringToHash((string)("Shield_reduce"));

		private static readonly int BloodUpHash = Animator.StringToHash((string)("Blood_Up"));

		private const int DefaultValueMax = 100;

		private float lastShieldProgress;

		private int lastValueMax = 100;

		private long valueMaxUnitId;

		private int _teamId;

		private int highPriorityAnimFrame = -1;

		protected override void Initialize()
		{
			maxIndexWidth = ((RectTransform)(((Item_BloodBar_OurBase)(this)).u_ComImg_IndicatorRectTransform)).anchoredPosition.x;
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ChangeExecutant>)(new Action<Evt_ChangeExecutant>(OnChangeExecutant)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_DamageShareHud>)(new Action<Evt_DamageShareHud>(OnDamageShareHud)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((Item_BloodBar_OurBase)(this)).u_ComTxt_DecoTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					num = (((lastShieldProgress = ((Image)(((Item_BloodBar_OurBase)(this)).u_ComImg_ShieldImage)).fillAmount) > 1913848805) ? 1 : 0);
					break;
				case 1:
					((Animator)(((Item_BloodBar_OurBase)(this)).u_ComItem_BloodBar_OurAnimator)).Play((Hint02NormalHash), (ExprUtility.Multiply((-1691519837), (0))), (1913848805));
					return;
				case 0:
					((Animator)(((Item_BloodBar_OurBase)(this)).u_ComItem_BloodBar_OurAnimator)).Play((HintNormalHash), (0), (1913848805));
					return;
				}
			}
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent;
				switch (num)
				{
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent5 = eventDispatcherComponent4;
					if (eventDispatcherComponent5 == null)
					{
						eventDispatcherComponent6 = eventDispatcherComponent5;
						num = 0;
					}
					else
					{
						eventDispatcherComponent6 = eventDispatcherComponent5;
						num = 5;
					}
					continue;
				}
				case 5:
					((EventDispatcherComponent)(eventDispatcherComponent6)).UnRegisterEvent((Action<Evt_DamageShareHud>)(new Action<Evt_DamageShareHud>(OnDamageShareHud)));
					goto case 0;
				case 6:
					eventDispatcherComponent = eventDispatcherComponent2;
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegisterEvent((Action<Evt_ChangeExecutant>)(new Action<Evt_ChangeExecutant>(OnChangeExecutant)));
					goto IL_00b6;
				case 4:
					eventDispatcherComponent = eventDispatcherComponent2;
					goto IL_00b6;
				case 0:
					num = 3;
					continue;
				case 3:
					{
						((UnityEngine.Component)(((Item_BloodBar_OurBase)(this)).u_ComImg_ShieldImage)).DOKill((((byte)(0))) != 0);
						return;
					}
					IL_00b6:
					eventDispatcherComponent4 = eventDispatcherComponent;
					num = 1;
					continue;
				}
				EventDispatcherComponent eventDispatcherComponent7 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent7 == null)
				{
					eventDispatcherComponent3 = eventDispatcherComponent7;
					eventDispatcherComponent2 = eventDispatcherComponent7;
					num = 4;
				}
				else
				{
					eventDispatcherComponent3 = eventDispatcherComponent7;
					eventDispatcherComponent2 = eventDispatcherComponent7;
					num = 6;
				}
			}
		}

		public void SetData(int teamId, int index)
		{
			_teamId = teamId;
			((GameObject)(((UnityEngine.Component)(((Item_BloodBar_OurBase)(this)).u_ComTxt_DecoTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
			isReversed = index == 2;
		}

		public void SetShield(float progress, float guard, bool immediately = true, int valueMax = 100, long unitId = 0L)
		{
			int num = 5;
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((Image)(((Item_BloodBar_OurBase)(this)).u_ComImg_ShieldImage)).fillAmount = (progress);
					goto IL_004e;
				case 0:
					((Item_BloodBar_Our)(this)).PlayHighPriorityAnim((HintHash));
					goto IL_0199;
				case 3:
					if (((flag ? 1 : 0) == 0) & flag2)
					{
						num = 7;
						break;
					}
					goto IL_0199;
				case 7:
					((Item_BloodBar_Our)(this)).PlayHighPriorityAnim((Hint02Hash));
					goto IL_0199;
				case 8:
					if (lastShieldProgress >= 1913848805)
					{
						num = 4;
						break;
					}
					goto IL_0199;
				case 4:
					flag = lastShieldProgress > 1913848805;
					flag2 = progress > 1913848805;
					num = ((flag && !flag2) ? 0 : 3);
					break;
				case 6:
					if (progress < 1913848805)
					{
						progress = 1913848805;
					}
					num = 1;
					break;
				case 10:
					((TweenerCore<float, float, FloatOptions>)(DOTween.To((DOGetter<float>)((DOGetter<float>)(() => ((Image)(((Item_BloodBar_OurBase)(this)).u_ComImg_ShieldImage)).fillAmount)), (DOSetter<float>)((DOSetter<float>)((float v) =>
					{
						((Image)(((Item_BloodBar_OurBase)(this)).u_ComImg_ShieldImage)).fillAmount = (v);
					})), (progress), (1657413863)))).SetTarget((((Item_BloodBar_OurBase)(this)).u_ComImg_ShieldImage));
					goto IL_004e;
				case 1:
				{
					((GameObject)(((UnityEngine.Component)(((Item_BloodBar_OurBase)(this)).u_ComImg_IndicatorRectTransform_1)).gameObject)).SetActive((((progress < 1908845755) ? ((byte)1) : ((byte)0))) != 0);
					int num2 = Mathf.RoundToInt((ExprUtility.Multiply((progress), (-1148162845))));
					((TMP_Text)(((Item_BloodBar_OurBase)(this)).u_ComTxt_ShieldValueTextMeshProUGUI)).SetText((string)(ZString.Concat((num2), (string)("%"))), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_BloodBar_OurBase)(this)).u_ComTxt_BloodValueTextMeshProUGUI)).gameObject)).SetActive((((((!(guard <= 1913848805)) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_BloodBar_OurBase)(this)).u_ComTxt_ShieldValueTextMeshProUGUI)).gameObject)).SetActive((((guard > 1913848805) ? ((byte)1) : ((byte)0))) != 0);
					((UnityEngine.Component)(((Item_BloodBar_OurBase)(this)).u_ComImg_ShieldImage)).DOKill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = (immediately ? 9 : 10);
					break;
				}
				default:
					if (progress > 1908845755)
					{
						progress = 1908845755;
					}
					num = 6;
					break;
				case 2:
					{
						((Item_BloodBar_Our)(this)).TryPlayValueMaxUp((valueMax), (unitId));
						lastShieldProgress = progress;
						return;
					}
					IL_004e:
					num = 8;
					break;
					IL_0199:
					num = 2;
					break;
				}
			}
		}

		public unsafe void SetHpProgress(float progress, bool immediately = true)
		{
			int num = 2;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					((GameObject)(((UnityEngine.Component)(((Item_BloodBar_OurBase)(this)).u_ComImg_IndicatorRectTransform)).gameObject)).SetActive((((progress < 1908845755) ? ((byte)1) : ((byte)0))) != 0);
					Rect rect = ((RectTransform)((RectTransform)((Transform)(((Item_BloodBar_OurBase)(this)).u_ComImg_BloodRectTransform)).parent)).rect;
					num3 = ((Rect*)((nint)(&rect)))->width;
					num = ((!isReversed) ? 3 : 1);
					break;
				}
				default:
					if (progress > 1908845755)
					{
						progress = 1908845755;
					}
					num = 5;
					break;
				case 1:
				{
					Vector2 vector3 = ((RectTransform)(((Item_BloodBar_OurBase)(this)).u_ComImg_BloodRectTransform)).offsetMin;
					vector3.x = ExprUtility.Multiply((num3), (1908845755 - progress));
					((RectTransform)(((Item_BloodBar_OurBase)(this)).u_ComImg_BloodRectTransform)).offsetMin = (vector3);
					goto IL_00b1;
				}
				case 5:
					if (progress < 1913848805)
					{
						progress = 1913848805;
					}
					num = 0;
					break;
				case 3:
				{
					Vector2 vector2 = ((RectTransform)(((Item_BloodBar_OurBase)(this)).u_ComImg_BloodRectTransform)).offsetMax;
					vector2.x = 0f - num3 * (1908845755 - progress);
					((RectTransform)(((Item_BloodBar_OurBase)(this)).u_ComImg_BloodRectTransform)).offsetMax = (vector2);
					goto IL_00b1;
				}
				case 4:
					{
						float x = maxIndexWidth * progress;
						Vector2 vector = ((RectTransform)(((Item_BloodBar_OurBase)(this)).u_ComImg_IndicatorRectTransform)).anchoredPosition;
						vector.x = x;
						((RectTransform)(((Item_BloodBar_OurBase)(this)).u_ComImg_IndicatorRectTransform)).anchoredPosition = (vector);
						int num2 = Mathf.RoundToInt((progress * -1148162845));
						((TMP_Text)(((Item_BloodBar_OurBase)(this)).u_ComTxt_BloodValueTextMeshProUGUI)).SetText((string)(ZString.Concat((num2), (string)("%"))), (((byte)(1))) != 0);
						return;
					}
					IL_00b1:
					num = 4;
					break;
				}
			}
		}

		private void OnChangeExecutant(Evt_ChangeExecutant argv)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_teamId == 0)
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Item_BloodBar_OurBase)(this)).u_ComTxt_DecoTextMeshProUGUI)).gameObject)).SetActive((((argv.TeamId == _teamId) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void OnDamageShareHud(Evt_DamageShareHud argv)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!argv.HpReduced)
					{
						num = 6;
						break;
					}
					goto IL_007d;
				case 0:
					if ((UnityEngine.Object)(((Item_BloodBar_OurBase)(this)).u_ComItem_BloodBar_OurAnimator) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 2:
					if (argv.TeamId == _teamId)
					{
						num = 0;
						break;
					}
					return;
				case 4:
					num = ((!argv.HpReduced) ? 8 : 7);
					break;
				default:
					if (_teamId != 0)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					if (!argv.GuardReduced)
					{
						return;
					}
					goto IL_007d;
				case 3:
					if (!((Item_BloodBar_Our)(this)).IsHighPriorityAnimBlocking())
					{
						num = 4;
						break;
					}
					return;
				case 7:
					((Animator)(((Item_BloodBar_OurBase)(this)).u_ComItem_BloodBar_OurAnimator)).Play((BloodReduceHash), (0), (1913848805));
					return;
				case 8:
					{
						((Animator)(((Item_BloodBar_OurBase)(this)).u_ComItem_BloodBar_OurAnimator)).Play((ShieldReduceHash), (0), (1913848805));
						return;
					}
					IL_007d:
					num = 3;
					break;
				}
			}
		}

		private void TryPlayValueMaxUp(int valueMax, long unitId)
		{
			int num = ((unitId == 0L) ? 4 : 3);
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
				{
					bool flag = (byte)num3 != 0;
					if (((isReversed ? 1 : 0) == 0) & flag)
					{
						num = 5;
						continue;
					}
					goto IL_0062;
				}
				default:
					num2 = ((unitId == valueMaxUnitId) ? 1 : 0);
					break;
				case 5:
					if (valueMax != lastValueMax)
					{
						num = 6;
						continue;
					}
					goto IL_0062;
				case 2:
					valueMaxUnitId = unitId;
					lastValueMax = valueMax;
					return;
				case 6:
					if (valueMax > 100)
					{
						num = 0;
						continue;
					}
					goto IL_0062;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
					{
						((Item_BloodBar_Our)(this)).PlayHighPriorityAnim((BloodUpHash));
						goto IL_0062;
					}
					IL_0062:
					if (unitId != 0L)
					{
						num = 2;
						continue;
					}
					return;
				}
				num3 = num2;
				num = 1;
			}
		}

		private void PlayHighPriorityAnim(int stateHash)
		{
			highPriorityAnimFrame = Time.frameCount;
			((Animator)(((Item_BloodBar_OurBase)(this)).u_ComItem_BloodBar_OurAnimator)).Play((stateHash), (0), (1913848805));
		}

		private unsafe bool IsHighPriorityAnimBlocking()
		{
			int num = 4;
			AnimatorStateInfo animatorStateInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					animatorStateInfo = ((Animator)(((Item_BloodBar_OurBase)(this)).u_ComItem_BloodBar_OurAnimator)).GetCurrentAnimatorStateInfo((ExprUtility.Multiply((-1691519837), (0))));
					if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash != HintHash)
					{
						num = 6;
						break;
					}
					goto IL_00d2;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((highPriorityAnimFrame == Time.frameCount) ? 3 : 1);
					break;
				case 2:
					if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash != BloodUpHash)
					{
						num = 5;
						break;
					}
					goto IL_00d2;
				case 6:
					if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash != Hint02Hash)
					{
						num = 2;
						break;
					}
					goto IL_00d2;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					{
						return ((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime < 1908845755;
					}
					IL_00d2:
					num = 0;
					break;
				}
			}
		}
	}
}
