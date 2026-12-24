namespace VGame.YIUI.SelectInstance
{
	public sealed class Item_InstanceCompetition : Item_InstanceCompetitionBase
	{
		private cfg.Cultivation.CCultivationChapter _chapter;

		private const string PressedState = "Pressed";

		private const string SelectedState = "Selected";

		private readonly Vector2 RedPointOffset = new Vector2(1567249053, 1674237483);

		private bool? _lastSelected;

		private bool _animDirty = (byte)(1) != 0;

		private bool _animReplay;

		protected override void Initialize()
		{
			((Item_InstanceCompetitionBase)(this)).u_ComBtnUIButton.btnAudioId = 30043;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 3;
			Scene scene = default;
			RedPointComponent redPointComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				case 0:
				{
					RedPointComponent redPointComponent3 = ((Entity)(scene)).RedPointComp();
					if (redPointComponent3 == null)
					{
						redPointComponent2 = redPointComponent3;
						num = 4;
					}
					else
					{
						redPointComponent2 = redPointComponent3;
						num = 1;
					}
					continue;
				}
				case 2:
					return;
				case 1:
				{
					RedPointComponent redPointComponent = redPointComponent2;
					System.Action action = OnRedPointChanged;
					int[] array = new int[2];
					array[ExprUtility.Multiply((-1691519837), (0))] = 37;
					array[1] = 38;
					((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
					return;
				}
				}
				_animDirty = (byte)(1) != 0;
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 0;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 2;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((RedPointComponent)(redPointComponent)).UnSubscribeRedPointChange((System.Action)(new System.Action(OnRedPointChanged)));
					return;
				}
				RedPointComponent redPointComponent2 = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
				if (redPointComponent2 == null)
				{
					redPointComponent = redPointComponent2;
					num = 0;
				}
				else
				{
					redPointComponent = redPointComponent2;
					num = 1;
				}
			}
		}

		protected override void OnDestroy()
		{
			_chapter = null;
			_lastSelected = null;
		}

		public void SetData(cfg.Cultivation.CCultivationChapter chapter, int index, bool selected, bool locked, bool showRedPoint, bool replayAnim = false)
		{
			int num;
			if (chapter != null)
			{
				if (replayAnim)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
			}
			return;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				_chapter = chapter;
				string text = Lang.GetText((((cfg.Cultivation.CCultivationChapter)(chapter)).NameTextID), (((byte)(0))) != 0);
				((TMP_Text)(((Item_InstanceCompetitionBase)(this)).u_ComTxt_LabelTextMeshProUGUI)).text = (string)(text);
				((TMP_Text)(((Item_InstanceCompetitionBase)(this)).u_ComTxt_LabelTextMeshProUGUI_1)).text = (string)(text);
				((Item_InstanceCompetition)(this)).UpdateRedPointPosition();
				string text2 = (index + (1)).ToString();
				((TMP_Text)(((Item_InstanceCompetitionBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(text2);
				((TMP_Text)(((Item_InstanceCompetitionBase)(this)).u_ComTxt_NumTextMeshProUGUI_1)).text = (string)(text2);
				((GameObject)(((UnityEngine.Component)(((Item_InstanceCompetitionBase)(this)).u_ComLockRectTransform)).gameObject)).SetActive(((locked ? ((byte)1) : ((byte)0))) != 0);
				((Item_InstanceCompetition)(this)).ApplySelectAnimation(((selected ? ((byte)1) : ((byte)0))) != 0);
				((Item_InstanceCompetition)(this)).SetRedPointActive(((showRedPoint ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			}
			_animReplay = (byte)(1) != 0;
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
		}

		private void ApplySelectAnimation(bool selected)
		{
			int num = 8;
			object obj4 = default;
			bool flag2 = default;
			int num9 = default;
			object obj3 = default;
			Animator animator3 = default;
			int num7 = default;
			bool flag = default;
			int num6 = default;
			Animator animator = default;
			object obj = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				int num4;
				int num5;
				Animator animator2;
				object obj2;
				int num8;
				float num10;
				switch (num)
				{
				case 13:
					num4 = (_animReplay ? 1 : 0);
					goto IL_0205;
				case 9:
					num5 = ((((_lastSelected.Value == selected) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01f8;
				case 2:
				{
					string text = (string)obj4;
					Animator animator4 = ((Item_InstanceCompetitionBase)(this)).u_ComBtnAnimator;
					int num11 = 0;
					if (!flag2)
					{
						num9 = num11;
						obj3 = text;
						animator3 = animator4;
						num = 14;
					}
					else
					{
						num9 = num11;
						obj3 = text;
						animator3 = animator4;
						num = 1;
					}
					break;
				}
				case 4:
					num = (_lastSelected.HasValue ? 9 : 6);
					break;
				case 3:
					num4 = 1;
					goto IL_0205;
				case 11:
					if (!_animDirty)
					{
						num = 10;
						break;
					}
					goto IL_0193;
				case 0:
					flag2 = (byte)num7 != 0;
					_lastSelected = selected;
					_animDirty = (byte)(0) != 0;
					_animReplay = (byte)(0) != 0;
					obj4 = ((!selected) ? "Selected" : "Pressed");
					num = 2;
					break;
				case 5:
					if (((Behaviour)(((Item_InstanceCompetitionBase)(this)).u_ComBtnAnimator)).isActiveAndEnabled)
					{
						num = 4;
						break;
					}
					return;
				case 1:
					animator2 = animator3;
					obj2 = obj3;
					num8 = num9;
					num10 = 1913848805;
					goto IL_0241;
				case 14:
					animator2 = animator3;
					obj2 = obj3;
					num8 = num9;
					num10 = 1908845755;
					goto IL_0241;
				case 12:
					flag = (byte)num6 != 0;
					if (!flag)
					{
						num = 11;
						break;
					}
					goto IL_0193;
				case 6:
					num5 = 0;
					goto IL_01f8;
				default:
					if ((UnityEngine.Object)(((Item_InstanceCompetitionBase)(this)).u_ComBtnAnimator) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 10:
					if (!_animReplay)
					{
						return;
					}
					goto IL_0193;
				case 7:
					{
						((Animator)(animator)).Play((string)(obj), (num2), (num3));
						return;
					}
					IL_0205:
					num7 = num4;
					num = 0;
					break;
					IL_0241:
					num3 = num10;
					num2 = num8;
					obj = obj2;
					animator = animator2;
					num = 7;
					break;
					IL_01f8:
					num6 = num5;
					num = 12;
					break;
					IL_0193:
					num = ((!flag) ? 13 : 3);
					break;
				}
			}
		}

		public void ReplaySelectAnimation()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_lastSelected.HasValue)
					{
						return;
					}
					break;
				case 0:
					_animReplay = (byte)(1) != 0;
					((Item_InstanceCompetition)(this)).ApplySelectAnimation(((_lastSelected.Value ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void OnRedPointChanged()
		{
			int num = 8;
			Item_InstanceCompetition item_InstanceCompetition5 = default;
			Item_InstanceCompetition item_InstanceCompetition3 = default;
			ScenarioComponent scenarioComponent = default;
			object obj2 = default;
			Scene scene = default;
			Item_InstanceCompetition item_InstanceCompetition = default;
			int num2 = default;
			while (true)
			{
				Item_InstanceCompetition item_InstanceCompetition2;
				int num3;
				object obj;
				switch (num)
				{
				case 3:
					item_InstanceCompetition2 = item_InstanceCompetition5;
					num3 = 0;
					goto IL_010f;
				case 4:
					obj = null;
					goto IL_00cf;
				case 6:
					item_InstanceCompetition2 = item_InstanceCompetition3;
					num3 = 1;
					goto IL_010f;
				case 5:
					scenarioComponent = (ScenarioComponent)obj2;
					if (scenarioComponent != null)
					{
						item_InstanceCompetition5 = this;
						num = 0;
					}
					else
					{
						item_InstanceCompetition5 = this;
						num = 3;
					}
					break;
				case 1:
					item_InstanceCompetition2 = item_InstanceCompetition3;
					num3 = (((ScenarioComponent)(scenarioComponent)).HasSurveyRewardCanReceive((cfg.Cultivation.CCultivationChapter)(_chapter)) ? 1 : 0);
					goto IL_010f;
				case 7:
					obj = ((Entity)(scene)).ScenarioComp();
					goto IL_00cf;
				case 0:
				{
					Item_InstanceCompetition item_InstanceCompetition4 = item_InstanceCompetition5;
					if (!((ScenarioComponent)(scenarioComponent)).HasNewScriptRedPoint((cfg.Cultivation.CCultivationChapter)(_chapter)))
					{
						item_InstanceCompetition3 = item_InstanceCompetition4;
						num = 1;
					}
					else
					{
						item_InstanceCompetition3 = item_InstanceCompetition4;
						num = 6;
					}
					break;
				}
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 4;
					}
					else
					{
						scene = clientScene;
						num = 7;
					}
					break;
				}
				case 2:
					{
						((Item_InstanceCompetition)(item_InstanceCompetition)).SetRedPointActive((((byte)num2)) != 0);
						return;
					}
					IL_010f:
					num2 = num3;
					item_InstanceCompetition = item_InstanceCompetition2;
					num = 2;
					break;
					IL_00cf:
					obj2 = obj;
					num = 5;
					break;
				}
			}
		}

		private void SetRedPointActive(bool active)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_InstanceCompetitionBase)(this)).u_ComItem_RedPointRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_InstanceCompetitionBase)(this)).u_ComItem_RedPointRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private unsafe void UpdateRedPointPosition()
		{
			TextMeshProUGUI textMeshProUGUI = default;
			RectTransform rectTransform6 = default;
			RectTransform rectTransform5 = default;
			RectTransform rectTransform = default;
			RectTransform rectTransform3 = default;
						goto __obf_state_250_default;
			__obf_state_250_default:
				textMeshProUGUI = ((Item_InstanceCompetitionBase)(this)).u_ComTxt_LabelTextMeshProUGUI;
				rectTransform6 = ((Item_InstanceCompetitionBase)(this)).u_ComItem_RedPointRectTransform;
				if (!(UnityEngine.Object)(textMeshProUGUI) == (UnityEngine.Object)(null))
				{
					goto __obf_state_250_2;
				}
				return;
			__obf_state_250_3:
				rectTransform5 = ((TMP_Text)(textMeshProUGUI)).rectTransform;
				rectTransform = ((Transform)(rectTransform5)).parent as RectTransform;
				rectTransform3 = ((Transform)(rectTransform6)).parent as RectTransform;
				if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_250_1;
				}
				return;
			__obf_state_250_1:
				if (!(UnityEngine.Object)(rectTransform3) == (UnityEngine.Object)(null))
				{
					goto __obf_state_250_0;
				}
				return;
			__obf_state_250_2:
				if (!(UnityEngine.Object)(rectTransform6) == (UnityEngine.Object)(null))
				{
					goto __obf_state_250_3;
				}
				return;
			__obf_state_250_0:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					RectTransform rectTransform2 = rectTransform3;
					RectTransform rectTransform4 = rectTransform5;
					Rect rect = ((RectTransform)(rectTransform5)).rect;
					Vector2 vector = (Vector2)(((Transform)(rectTransform2)).InverseTransformPoint((((Transform)(rectTransform4)).TransformPoint(((Vector3)(((Rect*)((nint)(&rect)))->max))))));
					rect = ((RectTransform)(rectTransform3)).rect;
					Vector2 vector2 = ((Rect*)((nint)(&rect)))->min;
					Vector2 vector3 = ((RectTransform)(rectTransform6)).anchorMin;
					rect = ((RectTransform)(rectTransform3)).rect;
					Vector2 vector4 = (vector2) + (Vector2.Scale((vector3), (((Rect*)((nint)(&rect)))->size)));
					((RectTransform)(rectTransform6)).anchoredPosition = (((vector) + (RedPointOffset)) - (vector4));
					return;
				}


		}

		protected override void OnEventClickAction()
		{
		}
	}
}
