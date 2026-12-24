namespace VGame.YIUI.Common
{
	public class TMP_Dropdown_WithBorder : TMP_Dropdown
	{
		[CompilerGenerated]
		private sealed class <ActiveItems>d__27 : IEnumerable<RectTransform>, IEnumerable, IEnumerator<RectTransform>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private RectTransform <>2__current;

			private int <>l__initialThreadId;

			public TMP_Dropdown_WithBorder <>4__this;

			private RectTransform <content>5__2;

			private int <i>5__3;

			RectTransform IEnumerator<RectTransform>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <ActiveItems>d__27(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				RectTransform rectTransform = default;
				int num3 = default;
				TMP_Dropdown_WithBorder tMP_Dropdown_WithBorder = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						<>1__state = -1;
						goto IL_0066;
					case 6:
						num = ((<i>5__3 >= ((Transform)(<content>5__2)).childCount) ? 5 : 7);
						break;
					case 7:
						rectTransform = ((Transform)(<content>5__2)).GetChild((<i>5__3)) as RectTransform;
						if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
						{
							num = 12;
							break;
						}
						goto IL_0066;
					case 8:
					{
						int num2 = <i>5__3;
						<i>5__3 = num2 + (1);
						goto IL_005d;
					}
					default:
						num3 = <>1__state;
						tMP_Dropdown_WithBorder = <>4__this;
						num = ((num3 != 0) ? 2 : 11);
						break;
					case 10:
						<i>5__3 = 0;
						goto IL_005d;
					case 2:
						num = ((num3 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 0);
						break;
					case 4:
						<>2__current = rectTransform;
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 9:
						return (byte)(0) != 0;
					case 11:
						<>1__state = -1;
						<content>5__2 = TMP_Dropdown_WithBorder.FindChild((RectTransform)(tMP_Dropdown_WithBorder._dropdownRect), (string)("Viewport/Content"));
						num = ((!(UnityEngine.Object)(<content>5__2) == (UnityEngine.Object)(null)) ? 10 : 9);
						break;
					case 3:
						return (byte)(0) != 0;
					case 12:
						if (((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeSelf)
						{
							num = 4;
							break;
						}
						goto IL_0066;
					case 5:
						{
							return (byte)(0) != 0;
						}
						IL_005d:
						num = 6;
						break;
						IL_0066:
						num = 8;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<RectTransform> IEnumerable<RectTransform>.GetEnumerator()
			{
				int num = 3;
				<ActiveItems>d__27 result;
				while (true)
				{
					switch (num)
					{
					case 2:
						<>1__state = ExprUtility.Multiply((-1691519837), (0));
						result = this;
						break;
					default:
						if (<>1__state == -2)
						{
							num = 0;
							continue;
						}
						goto IL_0069;
					case 1:
						result = new <ActiveItems>d__27(ExprUtility.Multiply((-1691519837), (0)))
						{
							<>4__this = <>4__this
						};
						break;
					case 0:
						{
							if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
							{
								num = 2;
								continue;
							}
							goto IL_0069;
						}
						IL_0069:
						num = 1;
						continue;
					}
					break;
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<RectTransform>)(this)).GetEnumerator();
			}
		}

		private const float MenuCoverOnFlip = 7f;

		public System.Action onDropdownExpanded;

		public System.Action onDropdownCollapsed;

		private RectTransform _dropdownRect;

		private Vector2 _menuBasePos;

		private Vector3 _menuBaseScale;

		private bool _menuBgFlipped;

		private InputActionMap _inputMap;

		private InputAction _pressAction;

		private const float MaskRadius = 30f;

		private static Sprite _maskOpenDown;

		private static Sprite _maskOpenUp;

		protected override void Start()
		{
			((TMP_Dropdown)(this)).Start();
		}

		protected override void OnDisable()
		{
			int num = 1;
			InputActionMap inputActionMap = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((InputActionMap)(inputActionMap)).Disable();
					return;
				}
				((TMP_Dropdown)(this)).OnDisable();
				InputActionMap inputMap = _inputMap;
				if (inputMap == null)
				{
					inputActionMap = inputMap;
					num = 2;
				}
				else
				{
					inputActionMap = inputMap;
					num = 0;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 5;
			InputActionMap inputActionMap = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((InputActionMap)(inputActionMap)).Dispose();
					goto case 4;
				default:
					if (_pressAction != null)
					{
						num = 2;
						break;
					}
					goto IL_0082;
				case 2:
					((InputAction)(_pressAction)).performed -= (Action<InputAction.CallbackContext>)(new Action<InputAction.CallbackContext>(OnPointerPressed));
					goto IL_0082;
				case 1:
				{
					InputActionMap inputMap = _inputMap;
					if (inputMap == null)
					{
						inputActionMap = inputMap;
						num = 4;
					}
					else
					{
						inputActionMap = inputMap;
						num = 3;
					}
					break;
				}
				case 4:
					num = 0;
					break;
				case 0:
					{
						_inputMap = null;
						((UIBehaviour)(this)).OnDestroy();
						return;
					}
					IL_0082:
					num = 1;
					break;
				}
			}
		}

		protected override GameObject CreateDropdownList(GameObject template)
		{
			GameObject gameObject = default;
			RectTransform rectTransform = default;
						goto __obf_state_1203_default;
			__obf_state_1203_default:
				gameObject = ((TMP_Dropdown)(this)).CreateDropdownList((GameObject)(template));
				_dropdownRect = ((GameObject)(gameObject)).transform as RectTransform;
				_menuBgFlipped = (byte)(0) != 0;
				rectTransform = TMP_Dropdown_WithBorder.FindChild((RectTransform)(_dropdownRect), (string)("bg_Menu"));
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1203_0;
				}
				goto IL_007c;
			__obf_state_1203_0:
				_menuBasePos = ((RectTransform)(rectTransform)).anchoredPosition;
				_menuBaseScale = ((Transform)(rectTransform)).localScale;
				goto IL_007c;
			__obf_state_1203_1:
				{
					((TMP_Dropdown_WithBorder)(this)).EnableOutsideClickWatch();
					return gameObject;
				}
			IL_007c:
				goto __obf_state_1203_1;


		}

		protected override void DestroyDropdownList(GameObject dropdownList)
		{
			int num = 3;
			System.Action action = default;
			InputActionMap inputActionMap = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					System.Action action2 = onDropdownCollapsed;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 1;
					}
					continue;
				}
				case 0:
					((InputActionMap)(inputActionMap)).Disable();
					goto case 6;
				case 1:
					action();
					goto case 2;
				case 6:
					num = 4;
					continue;
				case 2:
					num = 5;
					continue;
				case 5:
					((TMP_Dropdown)(this)).DestroyDropdownList((GameObject)(dropdownList));
					return;
				}
				_dropdownRect = null;
				InputActionMap inputMap = _inputMap;
				if (inputMap == null)
				{
					inputActionMap = inputMap;
					num = 6;
				}
				else
				{
					inputActionMap = inputMap;
					num = 0;
				}
			}
		}

		protected override GameObject CreateBlocker(Canvas rootCanvas)
		{
			return null;
		}

		public override void OnPointerClick(PointerEventData eventData)
		{
			int num = 5;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((TMP_Dropdown_WithBorder)(this)).Close();
					return;
				case 2:
					((TMP_Dropdown)(this)).OnPointerClick((PointerEventData)(eventData));
					if (!((TMP_Dropdown)(this)).IsExpanded)
					{
						return;
					}
					num = 1;
					break;
				case 1:
				{
					System.Action action2 = onDropdownExpanded;
					if (action2 == null)
					{
						action = action2;
						num = 6;
					}
					else
					{
						action = action2;
						num = 4;
					}
					break;
				}
				default:
					num = (((TMP_Dropdown)(this)).IsExpanded ? 0 : 2);
					break;
				case 4:
					action();
					goto case 6;
				case 6:
					num = 3;
					break;
				case 3:
					((TMP_Dropdown_WithBorder)(this)).FitToVisibleArea();
					return;
				}
			}
		}

		private void Close()
		{
			int num = 3;
			InputActionMap inputActionMap = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 1;
					continue;
				case 0:
					((InputActionMap)(inputActionMap)).Disable();
					goto case 2;
				case 1:
					((TMP_Dropdown)(this)).Hide();
					return;
				}
				InputActionMap inputMap = _inputMap;
				if (inputMap == null)
				{
					inputActionMap = inputMap;
					num = 2;
				}
				else
				{
					inputActionMap = inputMap;
					num = 0;
				}
			}
		}

		private void EnableOutsideClickWatch()
		{
						goto __obf_state_1204_default;
			__obf_state_1204_default:
				if (_inputMap == null)
				{
					goto __obf_state_1204_1;
				}
				goto IL_008c;
			__obf_state_1204_1:
				_inputMap = new InputActionMap("DropdownOutsideClick");
				_pressAction = ((InputActionMap)(_inputMap)).AddAction((string)("press"), (InputActionType)(0), (string)("<Pointer>/press"), (string)(null), (string)(null), (string)(null), (string)(null));
				((InputAction)(_pressAction)).performed += (Action<InputAction.CallbackContext>)(new Action<InputAction.CallbackContext>(OnPointerPressed));
				goto IL_008c;
			__obf_state_1204_0:
				{
					((InputActionMap)(_inputMap)).Enable();
					return;
				}
			IL_008c:
				goto __obf_state_1204_0;


		}

		private unsafe void OnPointerPressed(InputAction.CallbackContext context)
		{
			int num = 3;
			List<RaycastResult> list = default;
			UnityEngine.EventSystems.EventSystem eventSystem2 = default;
			UnityEngine.InputSystem.Pointer pointer = default;
			UnityEngine.InputSystem.Pointer pointer2 = default;
			Transform transform = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 5:
				{
					list = new List<RaycastResult>();
					UnityEngine.EventSystems.EventSystem eventSystem = eventSystem2;
					PointerEventData pointerEventData = new PointerEventData(eventSystem2);
					((PointerEventData)(pointerEventData)).position = (((InputControl<Vector2>)(((UnityEngine.InputSystem.Pointer)(pointer)).position)).ReadValue());
					((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(pointerEventData), (List<RaycastResult>)(list));
					if (list.Count <= 0)
					{
						obj = null;
						goto IL_021d;
					}
					num = 7;
					break;
				}
				case 9:
					obj3 = UnityEngine.InputSystem.Pointer.current;
					goto IL_020f;
				case 4:
					if (!((GameObject)(((UnityEngine.Component)(_dropdownRect)).gameObject)).activeSelf)
					{
						return;
					}
					num = 10;
					break;
				case 8:
					if ((UnityEngine.Object)(eventSystem2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 10:
					obj3 = ((InputControl)(((InputAction.CallbackContext*)((nint)(&context)))->control)).device as UnityEngine.InputSystem.Pointer;
					if (obj3 == null)
					{
						pointer2 = (UnityEngine.InputSystem.Pointer)obj3;
						num = 9;
						break;
					}
					goto IL_020f;
				case 2:
					((TMP_Dropdown_WithBorder)(this)).Close();
					return;
				case 7:
				{
					RaycastResult raycastResult = list[0];
					obj = ((GameObject)(((RaycastResult*)((nint)(&raycastResult)))->gameObject)).transform;
					goto IL_021d;
				}
				case 0:
					pointer = pointer2;
					eventSystem2 = UnityEngine.EventSystems.EventSystem.current;
					if (pointer == null)
					{
						return;
					}
					num = 8;
					break;
				default:
					if (!(UnityEngine.Object)(_dropdownRect) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 6:
					transform = (Transform)obj2;
					if (!TMP_Dropdown_WithBorder.IsUnder((Transform)(transform), (Transform)(_dropdownRect)))
					{
						num = 1;
						break;
					}
					return;
				case 1:
					{
						if (!TMP_Dropdown_WithBorder.IsUnder((Transform)(transform), (Transform)(((UnityEngine.Component)(this)).transform)))
						{
							num = 2;
							break;
						}
						return;
					}
					IL_021d:
					obj2 = obj;
					num = 6;
					break;
					IL_020f:
					pointer2 = (UnityEngine.InputSystem.Pointer)obj3;
					num = 0;
					break;
				}
			}
		}

		private static bool IsUnder(Transform node, Transform target)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!(UnityEngine.Object)(node) == (UnityEngine.Object)(target)) ? 5 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
				case 3:
					if ((UnityEngine.Object)(target) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0036;
				case 5:
					return ((Transform)(node)).IsChildOf((Transform)(target));
				default:
					if ((UnityEngine.Object)(node) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0036;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_0036:
					num = 2;
					break;
				}
			}
		}

		private unsafe void FitToVisibleArea()
		{
			int num = 2;
			Rect rect = default;
			Rect rect2 = default;
			RectTransform rectTransform = default;
			float num2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 4:
					num3 = ExprUtility.Subtract((((Rect*)((nint)(&rect)))->yMin), (((Rect*)((nint)(&rect2)))->yMax));
					goto IL_014f;
				default:
					rectTransform = ((UnityEngine.Component)(this)).transform as RectTransform;
					if ((UnityEngine.Object)(_dropdownRect) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					rect = TMP_Dropdown_WithBorder.WorldRect((RectTransform)(rectTransform));
					((TMP_Dropdown_WithBorder)(this)).DetachToCanvasRoot((rect), (TMP_Dropdown_WithBorder.WorldRect((RectTransform)(_dropdownRect))));
					((TMP_Dropdown_WithBorder)(this)).RebuildLayout();
					rect2 = ((TMP_Dropdown_WithBorder)(this)).ItemsRect();
					bool flag = ((TMP_Dropdown_WithBorder)(this)).ShouldOpenAbove((rect), (((Rect*)((nint)(&rect2)))->height));
					((TMP_Dropdown_WithBorder)(this)).ApplyDirection(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = (flag ? 3 : 4);
					break;
				}
				case 3:
					num3 = ExprUtility.Subtract((((Rect*)((nint)(&rect)))->yMax), (((Rect*)((nint)(&rect2)))->yMin));
					goto IL_014f;
				case 5:
					{
						float y = num2;
						RectTransform dropdownRect = _dropdownRect;
						((Transform)(dropdownRect)).position = ((((Transform)(dropdownRect)).position) + (new Vector3(1913848805, y, 1913848805)));
						((TMP_Dropdown_WithBorder)(this)).RefreshSelectedState();
						return;
					}
					IL_014f:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}

		private unsafe void DetachToCanvasRoot(Rect button, Rect listWorld)
		{
			RectTransform rectTransform3 = default;
			RectTransform rectTransform2 = default;
						goto __obf_state_1205_default;
			__obf_state_1205_default:
				rectTransform3 = TMP_Dropdown_WithBorder.CanvasRoot((RectTransform)(_dropdownRect));
				if ((UnityEngine.Object)(rectTransform3) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1205_2;
			__obf_state_1205_1:
				{
					((Transform)(_dropdownRect)).SetParent((Transform)(rectTransform3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					RectTransform dropdownRect = _dropdownRect;
					RectTransform dropdownRect2 = _dropdownRect;
					Vector2 vector = new Vector2(1671585825, 1908845755);
					((RectTransform)(dropdownRect2)).anchorMax = (vector);
					((RectTransform)(dropdownRect)).anchorMin = (vector);
					((RectTransform)(_dropdownRect)).pivot = (new Vector2(1671585825, 1908845755));
					Vector3 vector2 = ((Transform)(_dropdownRect)).lossyScale;
					((RectTransform)(_dropdownRect)).sizeDelta = (new Vector2(((Rect*)((nint)(&listWorld)))->width / Mathf.Max((240918158), (Mathf.Abs((vector2.x)))), ((Rect*)((nint)(&listWorld)))->height / Mathf.Max((240918158), (Mathf.Abs((vector2.y))))));
					rectTransform2 = TMP_Dropdown_WithBorder.FindChild((RectTransform)(_dropdownRect), (string)("Viewport"));
					if ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1205_3;
					}
					goto IL_01a7;
				}
			__obf_state_1205_2:
				if ((UnityEngine.Object)(((Transform)(_dropdownRect)).parent) == (UnityEngine.Object)(rectTransform3))
				{
					return;
				}
				goto __obf_state_1205_1;
			__obf_state_1205_3:
				{
					RectTransform rectTransform = rectTransform2;
					Rect rect = ((RectTransform)(_dropdownRect)).rect;
					((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(ExprUtility.Multiply((((Rect*)((nint)(&rect)))->width), (1671585825)), ((RectTransform)(rectTransform2)).anchoredPosition.y));
					goto IL_01a7;
				}
			__obf_state_1205_4:
				{
					((Transform)(_dropdownRect)).position = (new Vector3(((Rect*)((nint)(&button)))->center.x, ((Rect*)((nint)(&listWorld)))->center.y, ((Transform)(_dropdownRect)).position.z));
					return;
				}
			IL_01a7:
				goto __obf_state_1205_4;


		}

		private void RebuildLayout()
		{
			int num = 1;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					return;
				}
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(_dropdownRect));
				rectTransform = TMP_Dropdown_WithBorder.FindChild((RectTransform)(_dropdownRect), (string)("Viewport/Content"));
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private unsafe bool ShouldOpenAbove(Rect button, float listHeight)
		{
			int num = 6;
			float num3 = default;
			Rect rect = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					num3 = ExprUtility.Subtract((((Rect*)((nint)(&button)))->yMin), (((Rect*)((nint)(&rect)))->yMin));
					num2 = ((Rect*)((nint)(&rect)))->yMax - ((Rect*)((nint)(&button)))->yMax;
					num = ((!(ExprUtility.Add((num3), (1671585825)) < listHeight)) ? 4 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return num2 > num3;
				case 5:
					rect = TMP_Dropdown_WithBorder.WorldRect((RectTransform)(TMP_Dropdown_WithBorder.CanvasRoot((RectTransform)(_dropdownRect))));
					num = ((!(((Rect*)((nint)(&rect)))->height <= 1913848805)) ? 0 : 2);
					break;
				default:
					num = ((listHeight <= 1913848805) ? 1 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private void ApplyDirection(bool above)
		{
			((TMP_Dropdown_WithBorder)(this)).FlipMenuBackground(((above ? ((byte)1) : ((byte)0))) != 0);
			((TMP_Dropdown_WithBorder)(this)).FlipMask(((above ? ((byte)1) : ((byte)0))) != 0);
		}

		private void FlipMenuBackground(bool above)
		{
			int num = 1;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_menuBgFlipped == above)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					((RectTransform)(rectTransform)).anchoredPosition = (_menuBasePos);
					((Transform)(rectTransform)).localScale = (_menuBaseScale);
					goto IL_0052;
				case 0:
					rectTransform = TMP_Dropdown_WithBorder.FindChild((RectTransform)(_dropdownRect), (string)("bg_Menu"));
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = ((!above) ? 2 : 3);
					break;
				case 3:
					((RectTransform)(rectTransform)).anchoredPosition = (new Vector2(_menuBasePos.x, 0f - _menuBasePos.y - 1871682132));
					((Transform)(rectTransform)).localScale = (new Vector3(_menuBaseScale.x, 0f - _menuBaseScale.y, _menuBaseScale.z));
					goto IL_0052;
				case 4:
					{
						_menuBgFlipped = above;
						return;
					}
					IL_0052:
					num = 4;
					break;
				}
			}
		}

		private Rect ItemsRect()
		{
			switch (0)
			{
			default:
			{
				bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				Rect rect = default;
				using (IEnumerator<RectTransform> enumerator = ((TMP_Dropdown_WithBorder)(this)).ActiveItems().GetEnumerator())
				{
					RectTransform current = default;
					Rect rect3 = default;
					while (true)
					{
						IL_00bb:
						int num = 1;
						while (true)
						{
							Rect rect2;
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0054;
								}
								num = 4;
								continue;
							case 3:
								rect2 = TMP_Dropdown_WithBorder.Union((rect), (TMP_Dropdown_WithBorder.WorldRect((RectTransform)(current))));
								break;
							case 0:
								goto IL_0093;
							default:
								current = enumerator.Current;
								num = (flag ? 3 : 2);
								continue;
							case 2:
								rect2 = TMP_Dropdown_WithBorder.WorldRect((RectTransform)(current));
								break;
							}
							rect3 = rect2;
							num = 0;
							continue;
							IL_0093:
							rect = rect3;
							flag = (byte)(1) != 0;
							goto IL_00bb;
							continue;
							end_IL_0054:
							break;
						}
						break;
					}
				}
				if (!flag)
				{
					return 0 switch
					{
						_ => TMP_Dropdown_WithBorder.WorldRect((RectTransform)(_dropdownRect)), 
					};
				}
				return rect;
			}
			}
		}

		[IteratorStateMachine(typeof(<ActiveItems>d__27))]
		private IEnumerable<RectTransform> ActiveItems()
		{
			return new <ActiveItems>d__27(-2)
			{
				<>4__this = this
			};
		}

		private void FlipMask(bool above)
		{
			int num = 6;
			Image image = default;
			object obj2 = default;
			Sprite sprite3 = default;
			RectTransform rectTransform = default;
			Sprite sprite2 = default;
			while (true)
			{
				object obj;
				Sprite sprite;
				switch (num)
				{
				case 9:
					image = (Image)obj2;
					if ((UnityEngine.Object)(image) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					break;
				case 7:
					((Image)(image)).sprite = (Sprite)(sprite3);
					return;
				case 2:
					obj = ((UnityEngine.Component)(rectTransform)).GetComponent<Image>();
					goto IL_019d;
				case 5:
					sprite3 = sprite2;
					if ((UnityEngine.Object)(((Image)(image)).sprite) != (UnityEngine.Object)(sprite3))
					{
						num = 7;
						break;
					}
					return;
				case 8:
					if ((UnityEngine.Object)(_maskOpenDown) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0084;
				default:
					rectTransform = TMP_Dropdown_WithBorder.FindChild((RectTransform)(_dropdownRect), (string)("Viewport"));
					if (!(UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						obj = null;
						goto IL_019d;
					}
					num = 2;
					break;
				case 0:
					if ((UnityEngine.Object)(_maskOpenUp) != (UnityEngine.Object)(null))
					{
						sprite = _maskOpenUp;
						goto IL_01aa;
					}
					goto IL_0181;
				case 4:
					_maskOpenUp = TMP_Dropdown_WithBorder.MirrorMaskVertically((Sprite)(_maskOpenDown));
					goto IL_017c;
				case 3:
					if ((UnityEngine.Object)(_maskOpenUp) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_017c;
				case 1:
					{
						_maskOpenDown = ((Image)(image)).sprite;
						goto IL_0084;
					}
					IL_0181:
					sprite = _maskOpenDown;
					goto IL_01aa;
					IL_01aa:
					sprite2 = sprite;
					num = 5;
					break;
					IL_0084:
					if (above)
					{
						num = 3;
						break;
					}
					goto IL_017c;
					IL_019d:
					obj2 = obj;
					num = 9;
					break;
					IL_017c:
					if (above)
					{
						num = 0;
						break;
					}
					goto IL_0181;
				}
			}
		}

		private unsafe static Sprite MirrorMaskVertically(Sprite source)
		{
			int num = 3;
			Color32[] array3 = default;
			int num17 = default;
			int num15 = default;
			int num13 = default;
			int num11 = default;
			int num4 = default;
			int num2 = default;
			float num8 = default;
			Color32[] array = default;
			int num6 = default;
			int num3 = default;
			Color32[] array2 = default;
			int num9 = default;
			int r = default;
			int g = default;
			int b = default;
			int num10 = default;
			while (true)
			{
				Color32[] array4;
				int num18;
				int num16;
				int num14;
				int num12;
				Color32[] array5;
				int num19;
				int num20;
				int num21;
				int num22;
				int num23;
				switch (num)
				{
				case 13:
					array4 = array3;
					num18 = num17;
					num16 = num15;
					num14 = num13;
					num12 = num11;
					if (!((float)num4 <= ExprUtility.Subtract((num2 - ExprUtility.Xor((-2097817526), (-2097817525))), (num8))))
					{
						goto IL_0318;
					}
					num11 = num12;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					array3 = array4;
					num = 14;
					break;
				case 5:
					array4 = array;
					num18 = ExprUtility.Multiply((num6), (num2)) + num4;
					num16 = 255;
					num14 = ExprUtility.Xor((-1274468328), (-1274468121));
					num12 = 255;
					if ((float)num4 >= num8)
					{
						num11 = num12;
						num13 = num14;
						num15 = num16;
						num17 = num18;
						array3 = array4;
						num = 13;
						break;
					}
					goto IL_0318;
				case 8:
					array5 = array3;
					num19 = num17;
					num20 = num15;
					num21 = num13;
					num22 = num11;
					num23 = 0;
					goto IL_0344;
				case 7:
					num = ((num4 >= num2) ? 12 : 5);
					break;
				case 6:
					if (num3 >= 64)
					{
						num = 10;
						break;
					}
					goto IL_0185;
				case 14:
					array5 = array3;
					num19 = num17;
					num20 = num15;
					num21 = num13;
					num22 = num11;
					num23 = 255;
					goto IL_0344;
				default:
					if (!(UnityEngine.Object)(source) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_02aa;
				case 12:
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ae;
				case 4:
					if (!(UnityEngine.Object)(((Sprite)(source)).texture) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_02aa;
				case 11:
					num = ((num6 >= num3) ? 1 : 2);
					break;
				case 0:
					array2[num9] = new Color32((byte)r, (byte)g, (byte)b, (byte)num10);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_029e;
				case 10:
					array = new Color32[num2 * num3];
					num6 = 0;
					goto IL_01ae;
				case 2:
				{
					float num5 = ExprUtility.Subtract((num3 - (1)), (num6));
					float num7 = Mathf.Max((1913848805), (ExprUtility.Subtract((479382049), (num5))));
					num8 = 479382049 - Mathf.Sqrt((-471787818 - ExprUtility.Multiply((num7), (num7))));
					num4 = 0;
					goto IL_029e;
				}
				case 9:
				{
					Rect rect = ((Sprite)(source)).textureRect;
					num2 = Mathf.RoundToInt((((Rect*)((nint)(&rect)))->width));
					num3 = Mathf.RoundToInt((((Rect*)((nint)(&rect)))->height));
					if (num2 >= 64)
					{
						num = 6;
						break;
					}
					goto IL_0185;
				}
				case 1:
					{
						Texture2D texture2D = new Texture2D(num2, num3, (TextureFormat)ExprUtility.Add((2018297415), (-2018297411)), (byte)(0) != 0);
						((Texture2D)(texture2D)).SetPixels32((array));
						((Texture2D)(texture2D)).Apply((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((UnityEngine.Object)(texture2D)).name = (string)(((UnityEngine.Object)(source)).name + "_Up");
						Sprite sprite = Sprite.Create((Texture2D)(texture2D), (new Rect(1913848805, 1913848805, num2, num3)), (new Vector2(1671585825, 1671585825)), (((Sprite)(source)).pixelsPerUnit), ((uint)(0)), (SpriteMeshType)(ExprUtility.Xor((-2097817526), (-2097817525))), (new Vector4(((Sprite)(source)).border.x, ((Sprite)(source)).border.w, ((Sprite)(source)).border.z, ((Sprite)(source)).border.y)));
						((UnityEngine.Object)(sprite)).name = (string)(((UnityEngine.Object)(texture2D)).name);
						return sprite;
					}
					IL_029e:
					num = 7;
					break;
					IL_0318:
					num11 = num12;
					num13 = num14;
					num15 = num16;
					num17 = num18;
					array3 = array4;
					num = 8;
					break;
					IL_01ae:
					num = 11;
					break;
					IL_0344:
					num10 = num23;
					b = num22;
					g = num21;
					r = num20;
					num9 = num19;
					array2 = array5;
					num = 0;
					break;
					IL_02aa:
					return null;
					IL_0185:
					return null;
				}
			}
		}

		private void RefreshSelectedState()
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				using IEnumerator<RectTransform> enumerator = ((TMP_Dropdown_WithBorder)(this)).ActiveItems().GetEnumerator();
				RectTransform rectTransform9 = default;
				CanvasRenderer canvasRenderer3 = default;
				float num3 = default;
				UIStateBinder uIStateBinder5 = default;
				int num6 = default;
				RectTransform rectTransform8 = default;
				CanvasRenderer canvasRenderer2 = default;
				UIStateBinder uIStateBinder3 = default;
				UIStateBinder uIStateBinder2 = default;
				bool flag = default;
				RectTransform rectTransform4 = default;
				Transform transform = default;
				Toggle toggle = default;
				RectTransform rectTransform3 = default;
				RectTransform rectTransform2 = default;
				while (true)
				{
					int num2 = 11;
					while (true)
					{
						RectTransform rectTransform6;
						RectTransform rectTransform10;
						CanvasRenderer canvasRenderer4;
						float num5;
						UIStateBinder uIStateBinder4;
						int num4;
						RectTransform rectTransform5;
						RectTransform rectTransform;
						switch (num2)
						{
						case 3:
							rectTransform6 = rectTransform9;
							((CanvasRenderer)(canvasRenderer3)).SetAlpha((num3));
							goto IL_034a;
						case 13:
							((UIStateBinder)(uIStateBinder5)).ApplyState((num6));
							goto IL_00f5;
						case 0:
							rectTransform10 = rectTransform8;
							canvasRenderer4 = canvasRenderer2;
							num5 = 1913848805;
							goto IL_0338;
						case 1:
							uIStateBinder4 = uIStateBinder3;
							num4 = 1;
							break;
						case 4:
						{
							UIStateBinder uIStateBinder = uIStateBinder2;
							if (!flag)
							{
								uIStateBinder3 = uIStateBinder;
								num2 = 1;
							}
							else
							{
								uIStateBinder3 = uIStateBinder;
								num2 = 16;
							}
							continue;
						}
						case 5:
							rectTransform5 = rectTransform4;
							((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_02d2;
						case 16:
							uIStateBinder4 = uIStateBinder3;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							break;
						case 17:
							goto end_IL_0046;
						default:
							rectTransform5 = enumerator.Current;
							transform = ((Transform)(rectTransform5)).Find((string)("Item Checkmark"));
							if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
							{
								rectTransform4 = rectTransform5;
								num2 = 6;
								continue;
							}
							goto IL_02d2;
						case 6:
							rectTransform5 = rectTransform4;
							if (!((GameObject)(((UnityEngine.Component)(transform)).gameObject)).activeSelf)
							{
								rectTransform4 = rectTransform5;
								num2 = 5;
								continue;
							}
							goto IL_02d2;
						case 2:
							rectTransform6 = rectTransform4;
							flag = num == ((TMP_Dropdown)(this)).value;
							toggle = ((UnityEngine.Component)(rectTransform6)).GetComponent<Toggle>();
							if ((UnityEngine.Object)(toggle) != (UnityEngine.Object)(null))
							{
								rectTransform3 = rectTransform6;
								num2 = 15;
								continue;
							}
							goto IL_034a;
						case 12:
							rectTransform10 = rectTransform8;
							canvasRenderer4 = canvasRenderer2;
							num5 = 1908845755;
							goto IL_0338;
						case 10:
							uIStateBinder2 = ((UnityEngine.Component)(rectTransform3)).GetComponent<UIStateBinder>();
							if ((UnityEngine.Object)(uIStateBinder2) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							goto IL_00f5;
						case 11:
							if (enumerator.MoveNext())
							{
								num2 = 7;
								continue;
							}
							return;
						case 14:
						{
							RectTransform rectTransform7 = rectTransform3;
							CanvasRenderer canvasRenderer = ((Graphic)(toggle.graphic)).canvasRenderer;
							if (!flag)
							{
								canvasRenderer2 = canvasRenderer;
								rectTransform8 = rectTransform7;
								num2 = 0;
							}
							else
							{
								canvasRenderer2 = canvasRenderer;
								rectTransform8 = rectTransform7;
								num2 = 12;
							}
							continue;
						}
						case 8:
							rectTransform6 = rectTransform2;
							if ((UnityEngine.Object)(toggle.graphic) != (UnityEngine.Object)(null))
							{
								rectTransform3 = rectTransform6;
								num2 = 14;
								continue;
							}
							goto IL_034a;
						case 15:
							rectTransform = rectTransform3;
							((Selectable)(toggle)).transition = (Selectable.Transition)(0);
							if (((Toggle)(toggle)).isOn != flag)
							{
								rectTransform2 = rectTransform;
								num2 = 9;
								continue;
							}
							goto IL_02fc;
						case 9:
							{
								rectTransform = rectTransform2;
								((Toggle)(toggle)).SetIsOnWithoutNotify(((flag ? ((byte)1) : ((byte)0))) != 0);
								goto IL_02fc;
							}
							IL_02d2:
							rectTransform4 = rectTransform5;
							num2 = 2;
							continue;
							IL_02fc:
							rectTransform2 = rectTransform;
							num2 = 8;
							continue;
							IL_034a:
							rectTransform3 = rectTransform6;
							num2 = 10;
							continue;
							IL_0338:
							num3 = num5;
							canvasRenderer3 = canvasRenderer4;
							rectTransform9 = rectTransform10;
							num2 = 3;
							continue;
							IL_00f5:
							num2 = 17;
							continue;
						}
						num6 = num4;
						uIStateBinder5 = uIStateBinder4;
						num2 = 13;
						continue;
						end_IL_0046:
						break;
					}
					num += 1;
				}
			}
			}
		}

		private static Rect WorldRect(RectTransform rect)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return default;
				default:
					num = ((!(UnityEngine.Object)(rect) == (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				case 0:
				{
					Vector3[] array = new Vector3[4];
					((RectTransform)(rect)).GetWorldCorners((array));
					return Rect.MinMaxRect((Mathf.Min((Mathf.Min((array[ExprUtility.Multiply((-1691519837), (0))].x), (array[1].x))), (Mathf.Min((array[2].x), (array[3].x))))), (Mathf.Min((Mathf.Min((array[ExprUtility.Multiply((-1691519837), (0))].y), (array[1].y))), (Mathf.Min((array[2].y), (array[3].y))))), (Mathf.Max((Mathf.Max((array[0].x), (array[1].x))), (Mathf.Max((array[2].x), (array[3].x))))), (Mathf.Max((Mathf.Max((array[0].y), (array[1].y))), (Mathf.Max((array[2].y), (array[3].y))))));
				}
				}
			}
		}

		private unsafe static Rect Union(Rect a, Rect b)
		{
			return Rect.MinMaxRect((Mathf.Min((((Rect*)((nint)(&a)))->xMin), (((Rect*)((nint)(&b)))->xMin))), (Mathf.Min((((Rect*)((nint)(&a)))->yMin), (((Rect*)((nint)(&b)))->yMin))), (Mathf.Max((((Rect*)((nint)(&a)))->xMax), (((Rect*)((nint)(&b)))->xMax))), (Mathf.Max((((Rect*)((nint)(&a)))->yMax), (((Rect*)((nint)(&b)))->yMax))));
		}

		private static RectTransform CanvasRoot(RectTransform node)
		{
			int num = 3;
			Canvas canvas = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 1:
					canvas = (Canvas)obj4;
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return null;
				case 4:
					obj2 = ((Canvas)(canvas)).rootCanvas;
					goto IL_00ab;
				case 0:
					obj3 = ((UnityEngine.Component)(node)).GetComponentInParent<Canvas>();
					goto IL_009f;
				default:
					if (!(UnityEngine.Object)(node) != (UnityEngine.Object)(null))
					{
						obj3 = null;
						goto IL_009f;
					}
					num = 0;
					break;
				case 2:
					canvas = (Canvas)obj;
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					obj2 = null;
					goto IL_00ab;
				case 5:
					{
						return ((UnityEngine.Component)(canvas)).transform as RectTransform;
					}
					IL_009f:
					obj = obj3;
					num = 2;
					break;
					IL_00ab:
					obj4 = obj2;
					num = 1;
					break;
				}
			}
		}

		private static RectTransform FindChild(RectTransform root, string path)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(root) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return ((Transform)(root)).Find((string)(path)) as RectTransform;
				}
				num = 0;
			}
		}
	}
}
