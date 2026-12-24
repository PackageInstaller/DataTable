namespace VGame.YIUI.DungeonPrep
{
	public sealed class Item_PrgTab : Item_PrgTabBase, IUIBasePoolable
	{
		private System.Action _clickAction;

		private const string PressedState = "UI_Item_PrgTab_Pressed";

		private const string SelectedState = "UI_Item_PrgTab_Selected";

		private const float SubInfoAlphaSelected = 1f;

		private const float SubInfoAlphaNormal = 0.65f;

		private CanvasGroup _subInfoGroup;

		private bool? _lastSelected;

		private bool _animDirty = (byte)(1) != 0;

		private bool _animReplay;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_PrgTabBase)(this)).u_ComNodeYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			_animDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_PrgTabBase)(this)).u_ComNodeYIUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClick)));
			_clickAction = null;
			_lastSelected = null;
		}

		void IUIBasePoolable.OnRelease()
		{
			_clickAction = null;
			_lastSelected = null;
			_animDirty = (byte)(1) != 0;
			_animReplay = (byte)(0) != 0;
		}

		public void SetData(PrgTabData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 6;
			TextMeshProUGUI textMeshProUGUI2 = default;
			object obj = default;
			bool flag = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			int num3 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text;
				TextMeshProUGUI textMeshProUGUI3;
				string text2;
				int num2;
				switch (num)
				{
				case 12:
					((TMP_Text)(textMeshProUGUI2)).text = (string)(obj);
					goto IL_0207;
				case 9:
					((GameObject)(((UnityEngine.Component)(((Item_PrgTabBase)(this)).u_ComSubInfoRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01f1;
				case 11:
					if ((UnityEngine.Object)(((Item_PrgTabBase)(this)).u_ComTxt_LevelTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0207;
				case 13:
					textMeshProUGUI = textMeshProUGUI2;
					text = string.Empty;
					goto IL_0246;
				case 10:
					textMeshProUGUI3 = ((Item_PrgTabBase)(this)).u_ComTxt_ValueTextMeshProUGUI;
					text2 = data.RatingText;
					if (text2 == null)
					{
						obj2 = text2;
						textMeshProUGUI4 = textMeshProUGUI3;
						num = 4;
						break;
					}
					goto IL_022a;
				default:
					((Item_PrgTabBase)(this)).ApplyStateTabSeq((Item_PrgTabBase.ETabSeq)((int)data.Seq));
					((Item_PrgTabBase)(this)).ApplyStateTabStates((Item_PrgTabBase.ETabStates)((int)data.State));
					((Item_PrgTab)(this)).ApplySelectAnimation(((data.Selected ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(((Item_PrgTabBase)(this)).u_ComTxt_ValueTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_01cc;
				case 0:
					num = ((!string.IsNullOrEmpty(data.RatingText)) ? 7 : 3);
					break;
				case 1:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj2);
					goto IL_01cc;
				case 7:
					num2 = 1;
					goto IL_0255;
				case 4:
					textMeshProUGUI3 = textMeshProUGUI4;
					text2 = string.Empty;
					goto IL_022a;
				case 8:
					flag = (byte)num3 != 0;
					if ((UnityEngine.Object)(((Item_PrgTabBase)(this)).u_ComSubInfoRectTransform) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_01f1;
				case 2:
					textMeshProUGUI = ((Item_PrgTabBase)(this)).u_ComTxt_LevelTextMeshProUGUI;
					text = data.RaidLevelText;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI2 = textMeshProUGUI;
						num = 13;
						break;
					}
					goto IL_0246;
				case 3:
					num2 = (((string.IsNullOrEmpty(data.RaidLevelText) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0255;
				case 5:
					{
						((Item_PrgTab)(this)).ApplySubInfoAlpha(((data.Selected ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0246:
					obj = text;
					textMeshProUGUI2 = textMeshProUGUI;
					num = 12;
					break;
					IL_0255:
					num3 = num2;
					num = 8;
					break;
					IL_0207:
					num = 0;
					break;
					IL_01f1:
					num = 5;
					break;
					IL_01cc:
					num = 11;
					break;
					IL_022a:
					obj2 = text2;
					textMeshProUGUI4 = textMeshProUGUI3;
					num = 1;
					break;
				}
			}
		}

		public void SetClickAction(System.Action action)
		{
			_clickAction = action;
		}

		private void ApplySelectAnimation(bool selected)
		{
			int num = 14;
			bool flag = default;
			int num7 = default;
			object obj2 = default;
			bool flag2 = default;
			int num6 = default;
			Animator animator3 = default;
			object obj3 = default;
			int num5 = default;
			Animator animator = default;
			object obj = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				int num8;
				int num11;
				Animator animator4;
				object obj4;
				int num9;
				float num10;
				switch (num)
				{
				case 5:
					flag = (byte)num7 != 0;
					_lastSelected = selected;
					_animDirty = (byte)(0) != 0;
					_animReplay = (byte)(0) != 0;
					obj2 = ((!selected) ? "UI_Item_PrgTab_Selected" : "UI_Item_PrgTab_Pressed");
					num = 6;
					break;
				default:
					if ((UnityEngine.Object)(((Item_PrgTabBase)(this)).u_ComNodeAnimator) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 10;
					break;
				case 9:
					num8 = 1;
					goto IL_0211;
				case 3:
					flag2 = (byte)num6 != 0;
					if (!flag2)
					{
						num = 2;
						break;
					}
					goto IL_00d8;
				case 1:
					num11 = 0;
					goto IL_0204;
				case 13:
					num = ((!_lastSelected.HasValue) ? 1 : 0);
					break;
				case 0:
					num11 = ((((_lastSelected.Value == selected) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0204;
				case 10:
					if (((Behaviour)(((Item_PrgTabBase)(this)).u_ComNodeAnimator)).isActiveAndEnabled)
					{
						num = 13;
						break;
					}
					return;
				case 7:
					if (!_animReplay)
					{
						return;
					}
					goto IL_00d8;
				case 11:
					num8 = (_animReplay ? 1 : 0);
					goto IL_0211;
				case 4:
					animator4 = animator3;
					obj4 = obj3;
					num9 = num5;
					num10 = 1908845755;
					goto IL_024d;
				case 2:
					if (!_animDirty)
					{
						num = 7;
						break;
					}
					goto IL_00d8;
				case 12:
					animator4 = animator3;
					obj4 = obj3;
					num9 = num5;
					num10 = 1913848805;
					goto IL_024d;
				case 6:
				{
					string text = (string)obj2;
					Animator animator2 = ((Item_PrgTabBase)(this)).u_ComNodeAnimator;
					int num4 = 0;
					if (!flag)
					{
						num5 = num4;
						obj3 = text;
						animator3 = animator2;
						num = 4;
					}
					else
					{
						num5 = num4;
						obj3 = text;
						animator3 = animator2;
						num = 12;
					}
					break;
				}
				case 8:
					{
						((Animator)(animator)).Play((string)(obj), (num2), (num3));
						return;
					}
					IL_0211:
					num7 = num8;
					num = 5;
					break;
					IL_00d8:
					num = (flag2 ? 9 : 11);
					break;
					IL_024d:
					num3 = num10;
					num2 = num9;
					obj = obj4;
					animator = animator4;
					num = 8;
					break;
					IL_0204:
					num6 = num11;
					num = 3;
					break;
				}
			}
		}

		private void ApplySubInfoAlpha(bool selected)
		{
			int num = 5;
			CanvasGroup canvasGroup2 = default;
			CanvasGroup canvasGroup3 = default;
			float num3 = default;
			while (true)
			{
				CanvasGroup canvasGroup;
				float num2;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((Item_PrgTabBase)(this)).u_ComSubInfoRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 7:
				{
					CanvasGroup subInfoGroup = _subInfoGroup;
					if (!selected)
					{
						canvasGroup2 = subInfoGroup;
						num = 1;
					}
					else
					{
						canvasGroup2 = subInfoGroup;
						num = 6;
					}
					break;
				}
				case 1:
					canvasGroup = canvasGroup2;
					num2 = -1321623472;
					goto IL_0111;
				case 0:
					_subInfoGroup = ((UnityEngine.Component)(((Item_PrgTabBase)(this)).u_ComSubInfoRectTransform)).GetComponent<CanvasGroup>();
					goto IL_0048;
				case 3:
					((CanvasGroup)(canvasGroup3)).alpha = (num3);
					return;
				case 4:
					if ((UnityEngine.Object)(_subInfoGroup) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0048;
				case 2:
					if ((UnityEngine.Object)(_subInfoGroup) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 6:
					{
						canvasGroup = canvasGroup2;
						num2 = 1908845755;
						goto IL_0111;
					}
					IL_0048:
					num = 2;
					break;
					IL_0111:
					num3 = num2;
					canvasGroup3 = canvasGroup;
					num = 3;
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
					((Item_PrgTab)(this)).ApplySelectAnimation(((_lastSelected.Value ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void OnClick()
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action();
					return;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30014), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				System.Action clickAction = _clickAction;
				if (clickAction == null)
				{
					action = clickAction;
					num = 2;
				}
				else
				{
					action = clickAction;
					num = 0;
				}
			}
		}
	}
}
