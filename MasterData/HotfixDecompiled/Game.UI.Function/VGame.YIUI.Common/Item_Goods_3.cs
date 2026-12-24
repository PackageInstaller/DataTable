namespace VGame.YIUI.Common
{
	public sealed class Item_Goods_3 : Item_Goods_3Base, IUIBasePoolable
	{
		private CItemConf _data;

		private bool _isSelected;

		private Action<CItemConf, Item_Goods_3> _onSelectedCallback;

		private Action<CItemConf, Item_Goods_3> _onLongPressCallback;

		public void SetSelectedCallback(Action<CItemConf, Item_Goods_3> callback)
		{
			_onSelectedCallback = callback;
		}

		public void SetLongPressCallback(Action<CItemConf, Item_Goods_3> callback)
		{
			_onLongPressCallback = callback;
		}

		public void UpdateBagData(CItemConf itemConf)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((Image)(((Item_Goods_3Base)(this)).u_ComIconImage)).SetImageSpriteByIconStr((string)(((CItemConf)(_data)).ItemIconName), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				case 2:
					if (!string.IsNullOrEmpty(((CItemConf)(_data)).ItemIconName))
					{
						num = 0;
						continue;
					}
					return;
				}
				_data = itemConf;
				if (_data != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		public void SetDisplayCount(int count)
		{
			((TMP_Text)(((Item_Goods_3Base)(this)).u_ComTxt_NumRectTransform)).text = (string)(ZString.Format((string)("{0}"), (count)));
		}

		public void SetSelected(bool selected)
		{
						goto __obf_state_1259_default;
			__obf_state_1259_2:
				if (!(UnityEngine.Object)(((UnityEngine.Component)(OwnerRectTransform)).gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1259_1;
				}
				return;
			__obf_state_1259_default:
				if (!(UnityEngine.Object)(OwnerRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1259_2;
				}
				return;
			__obf_state_1259_1:
				_isSelected = selected;
				((GameObject)(((UnityEngine.Component)(((Item_Goods_3Base)(this)).u_ComImgSlectedImage)).gameObject)).SetActive(((_isSelected ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		public void SwitchSelectState(bool canSelect)
		{
			int num = 3;
			Transform transform3 = default;
			Transform transform = default;
			Vector3 vector = default;
			while (true)
			{
				Transform transform2;
				Vector3 vector2;
				switch (num)
				{
				case 0:
					transform2 = transform3;
					vector2 = Vector3.one;
					goto IL_006c;
				case 1:
					transform2 = transform3;
					vector2 = Vector3.zero;
					goto IL_006c;
				case 2:
					{
						((Transform)(transform)).localScale = (vector);
						return;
					}
					IL_006c:
					vector = vector2;
					transform = transform2;
					num = 2;
					continue;
				}
				Transform transform4 = ((UnityEngine.Component)(((Item_Goods_3Base)(this)).u_ComImgSlectedImage)).transform;
				if (!canSelect)
				{
					transform3 = transform4;
					num = 1;
				}
				else
				{
					transform3 = transform4;
					num = 0;
				}
			}
		}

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
			_onSelectedCallback = null;
			_onLongPressCallback = null;
		}

		public void OnRelease()
		{
		}

		protected override void OnEventClickableAction()
		{
			int num = 1;
			Action<CItemConf, Item_Goods_3> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(_data, this);
					return;
				}
				Action<CItemConf, Item_Goods_3> onSelectedCallback = _onSelectedCallback;
				if (onSelectedCallback == null)
				{
					action = onSelectedCallback;
					num = 2;
				}
				else
				{
					action = onSelectedCallback;
					num = 0;
				}
			}
		}

		protected override void OnEventLongPressAction()
		{
			_onLongPressCallback(_data, this);
		}
	}
}
