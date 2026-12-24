namespace VGame.YIUI.CharacterCreatTeam
{
	public sealed class TeamerItem : TeamerItemBase, IUIBasePoolable
	{
		private int _teamIndex = -1;

		private Action<int> _onRemoveCallback;

		private bool _isDragging;

		private Vector2 _iconOriginPos;

		private bool _iconOriginPosInited;

		private readonly int AnimPressedHash = Animator.StringToHash((string)("Pressed"));

		public int teamIndex => _teamIndex;

		public void OnRelease()
		{
			int num = 2;
			DragCallback dragCallback = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = ((UnityEngine.Component)(((TeamerItemBase)(this)).u_ComIconRectTransform)).GetComponent<DragCallback>();
					goto IL_0108;
				case 5:
					((TeamerItem)(this)).SnapIconToFrame();
					_teamIndex = -1;
					_onRemoveCallback = null;
					if (!(UnityEngine.Object)(((TeamerItemBase)(this)).u_ComIconRectTransform) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_0108;
					}
					num = 1;
					break;
				default:
					if (_isDragging)
					{
						num = 4;
						break;
					}
					goto IL_0046;
				case 4:
					((TeamerItem)(this)).SetDragging((((byte)(0))) != 0);
					goto IL_0046;
				case 3:
					dragCallback = (DragCallback)obj;
					if ((UnityEngine.Object)(dragCallback) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					{
						((DragCallback)(dragCallback)).SetOnBeginDrag((Action<PointerEventData>)(null));
						((DragCallback)(dragCallback)).SetOnDrag((Action<PointerEventData>)(null));
						((DragCallback)(dragCallback)).SetOnEndDrag((Action<PointerEventData>)(null));
						return;
					}
					IL_0108:
					obj = obj2;
					num = 3;
					break;
					IL_0046:
					num = 5;
					break;
				}
			}
		}

		protected override void Initialize()
		{
			((TeamerItemBase)(this)).u_ComMaskUIButton.btnAudioId = ExprUtility.Xor((-440005752), (-439997305));
			((TeamerItem)(this)).CacheIconOriginPos();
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
			_onRemoveCallback = null;
		}

		public void PlayHideAnimation()
		{
			((Animator)(((TeamerItemBase)(this)).u_ComTeamerItemAnimator)).Play((string)(UIAnimNameDefine.Hide));
		}

		public void PlayShowAnimation()
		{
			((Animator)(((TeamerItemBase)(this)).u_ComTeamerItemAnimator)).Play((string)(UIAnimNameDefine.Show));
		}

		public void SetEmpty()
		{
			_teamIndex = -1;
			_onRemoveCallback = null;
			((TeamerItemBase)(this)).ApplyStateSelectStatus((TeamerItemBase.ESelectStatus)(0));
			((TeamerItemBase)(this)).ApplyStateTeamer((TeamerItemBase.ETeamer)(1));
		}

		public void SetCharacter(cfg.ip_character.IPCharacterEnum ip, int index, Action<int> onRemoveCallback)
		{
			int num = 1;
			TeamerItem teamerItem2 = default;
			TeamerItem teamerItem3 = default;
			int num3 = default;
			while (true)
			{
				TeamerItem teamerItem;
				int num2;
				switch (num)
				{
				case 4:
					teamerItem = teamerItem2;
					num2 = 0;
					goto IL_011a;
				case 0:
					teamerItem = teamerItem2;
					num2 = 1;
					goto IL_011a;
				case 2:
					((TeamerItemBase)(teamerItem3)).ApplyStateTeamer((TeamerItemBase.ETeamer)(num3));
					if ((UnityEngine.Object)(((TeamerItemBase)(this)).u_ComIconImage) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					{
						((ETTask)(((Image)(((TeamerItemBase)(this)).u_ComIconImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)ip), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(0)))).Coroutine();
						return;
					}
					IL_011a:
					num3 = num2;
					teamerItem3 = teamerItem;
					num = 2;
					continue;
				}
				_teamIndex = index;
				_onRemoveCallback = onRemoveCallback;
				((TeamerItemBase)(this)).ApplyStateSelectStatus((TeamerItemBase.ESelectStatus)(1));
				if (index != 0)
				{
					teamerItem2 = this;
					num = 0;
				}
				else
				{
					teamerItem2 = this;
					num = 4;
				}
			}
		}

		public void SetDragging(bool dragging)
		{
			int num = 4;
			Canvas canvas = default;
			GraphicRaycaster graphicRaycaster = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					canvas = ((GameObject)(((UnityEngine.Component)(((TeamerItemBase)(this)).u_ComIconRectTransform)).gameObject)).GetComponent<Canvas>();
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				default:
					_isDragging = dragging;
					num = ((!dragging) ? 3 : 5);
					break;
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(canvas));
					return;
				case 5:
				{
					((TeamerItem)(this)).CacheIconOriginPos();
					Canvas canvas2 = ((GameObject)(((UnityEngine.Component)(((TeamerItemBase)(this)).u_ComIconRectTransform)).gameObject)).AddComponent<Canvas>();
					((Canvas)(canvas2)).overrideSorting = (((byte)(1))) != 0;
					((Canvas)(canvas2)).sortingOrder = (10000);
					GraphicRaycaster graphicRaycaster2 = ((GameObject)(((UnityEngine.Component)(((TeamerItemBase)(this)).u_ComIconRectTransform)).gameObject)).AddComponent<GraphicRaycaster>();
					string[] array = new string[1];
					array[ExprUtility.Multiply((-1691519837), (0))] = "UI";
					((GraphicRaycaster)(graphicRaycaster2)).blockingMask = ((LayerMask)(LayerMask.GetMask((array))));
					((Canvas)(canvas2)).additionalShaderChannels = (AdditionalCanvasShaderChannels)((int)((Canvas)(canvas2)).additionalShaderChannels | 7);
					return;
				}
				case 3:
					graphicRaycaster = ((GameObject)(((UnityEngine.Component)(((TeamerItemBase)(this)).u_ComIconRectTransform)).gameObject)).GetComponent<GraphicRaycaster>();
					if ((UnityEngine.Object)(graphicRaycaster) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0026;
				case 1:
					{
						UnityEngine.Object.Destroy((UnityEngine.Object)(graphicRaycaster));
						goto IL_0026;
					}
					IL_0026:
					num = 2;
					break;
				}
			}
		}

		public void SnapIconToFrame()
		{
						goto __obf_state_876_default;
			__obf_state_876_2:
				if (_iconOriginPosInited)
				{
					goto __obf_state_876_0;
				}
				return;
			__obf_state_876_default:
				if (!(UnityEngine.Object)(((TeamerItemBase)(this)).u_ComIconRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_876_2;
				}
				return;
			__obf_state_876_0:
				((RectTransform)(((TeamerItemBase)(this)).u_ComIconRectTransform)).anchoredPosition = (_iconOriginPos);
				return;


		}

		private void CacheIconOriginPos()
		{
						goto __obf_state_877_default;
			__obf_state_877_default:
				if (!_iconOriginPosInited)
				{
					goto __obf_state_877_0;
				}
				return;
			__obf_state_877_0:
				if (!(UnityEngine.Object)(((TeamerItemBase)(this)).u_ComIconRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_877_1;
				}
				return;
			__obf_state_877_1:
				_iconOriginPos = ((RectTransform)(((TeamerItemBase)(this)).u_ComIconRectTransform)).anchoredPosition;
				_iconOriginPosInited = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;


		}

		protected override void OnEventRemoveCharacterAction()
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_isDragging)
					{
						return;
					}
					num = 2;
					break;
				case 4:
				{
					((ETTask)(((Animator)(((TeamerItemBase)(this)).u_ComMaskAnimator)).PlayAndWaitAnimation((AnimPressedHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					Action<int> onRemoveCallback = _onRemoveCallback;
					if (onRemoveCallback == null)
					{
						action = onRemoveCallback;
						num = 3;
					}
					else
					{
						action = onRemoveCallback;
						num = 0;
					}
					break;
				}
				case 3:
					return;
				case 2:
					if (_teamIndex < 0)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					action(_teamIndex);
					return;
				}
			}
		}
	}
}
