namespace VGame.YIUI.Common
{
	public sealed class Item_CheckBox_1 : Item_CheckBox_1Base
	{
		private Action<bool> _onValueChanged;

		protected override void Initialize()
		{
			((UnityEvent<bool>)(((Item_CheckBox_1Base)(this)).u_ComNodeToggle.onValueChanged)).AddListener((UnityAction<bool>)(new UnityAction<bool>(OnToggleValueChanged)));
		}

		protected override void OnDestroy()
		{
			((UnityEvent<bool>)(((Item_CheckBox_1Base)(this)).u_ComNodeToggle.onValueChanged)).RemoveListener((UnityAction<bool>)(new UnityAction<bool>(OnToggleValueChanged)));
		}

		private void OnToggleValueChanged(bool value)
		{
			int num = 1;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(value);
					return;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				Action<bool> onValueChanged = _onValueChanged;
				if (onValueChanged == null)
				{
					action = onValueChanged;
					num = 0;
				}
				else
				{
					action = onValueChanged;
					num = 2;
				}
			}
		}

		public void SetData(bool isOn, Action<bool> onValueChanged = null)
		{
			int num = 1;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(isOn);
					return;
				}
				_onValueChanged = onValueChanged;
				((Toggle)(((Item_CheckBox_1Base)(this)).u_ComNodeToggle)).SetIsOnWithoutNotify(((isOn ? ((byte)1) : ((byte)0))) != 0);
				Action<bool> onValueChanged2 = _onValueChanged;
				if (onValueChanged2 == null)
				{
					action = onValueChanged2;
					num = 0;
				}
				else
				{
					action = onValueChanged2;
					num = 2;
				}
			}
		}

		public void SetInteractable(bool interactable)
		{
			((Selectable)(((Item_CheckBox_1Base)(this)).u_ComNodeToggle)).interactable = ((interactable ? ((byte)1) : ((byte)0))) != 0;
		}
	}
}
