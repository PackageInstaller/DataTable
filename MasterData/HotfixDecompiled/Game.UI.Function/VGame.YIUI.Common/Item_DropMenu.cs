namespace VGame.YIUI.Common
{
	public sealed class Item_DropMenu : Item_DropMenuBase, IUIBasePoolable
	{
		private GameObject _line;

		private FilterOptions _filterOptions;

		private Action<FilterOptions> _selectChangeAction;

		protected override void Initialize()
		{
			int num = 0;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					transform = ((Transform)(OwnerRectTransform)).Find((string)("Img_Line"));
					if ((UnityEngine.Object)(transform))
					{
						break;
					}
					return;
				case 1:
					_line = ((UnityEngine.Component)(transform)).gameObject;
					return;
				}
				num = 1;
			}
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
			((Item_DropMenu)(this)).UnbindData();
		}

		public void SetData(FilterOptions filterOptions)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Item_DropMenu)(this)).UnbindData();
					_filterOptions = filterOptions;
					if (filterOptions == null)
					{
						return;
					}
					break;
				case 1:
					((BindableProperty<bool>)(filterOptions.isSelect)).RegisterWithInitValue((Action<bool>)(new Action<bool>(OnSelectChange)));
					((TMP_Text)(((Item_DropMenuBase)(this)).u_ComTxt_ItemTextMeshProUGUI)).text = (string)(filterOptions.name);
					return;
				}
				num = 1;
			}
		}

		private void UnbindData()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_filterOptions == null)
					{
						return;
					}
					break;
				case 1:
					((BindableProperty<bool>)(_filterOptions.isSelect)).UnRegister((Action<bool>)(new Action<bool>(OnSelectChange)));
					_filterOptions = null;
					return;
				}
				num = 1;
			}
		}

		public void OnRelease()
		{
			((Item_DropMenu)(this)).UnbindData();
			_selectChangeAction = null;
		}

		private void OnSelectChange(bool isSelect)
		{
			((UIStateBinder)(((Item_DropMenuBase)(this)).u_ComIsChoose)).ApplyState(((isSelect ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetSelectAction(Action<FilterOptions> selectChangeAction)
		{
			_selectChangeAction = selectChangeAction;
		}

		public void SetLineVisible(bool visible)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(_line)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(_line))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnEventSelectAction()
		{
			int num = 1;
			Action<FilterOptions> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(_filterOptions);
					return;
				}
				Action<FilterOptions> selectChangeAction = _selectChangeAction;
				if (selectChangeAction == null)
				{
					action = selectChangeAction;
					num = 0;
				}
				else
				{
					action = selectChangeAction;
					num = 2;
				}
			}
		}
	}
}
