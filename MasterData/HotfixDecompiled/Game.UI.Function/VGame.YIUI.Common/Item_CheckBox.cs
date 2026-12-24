namespace VGame.YIUI.Common
{
	public sealed class Item_CheckBox : Item_CheckBoxBase
	{
		private Action<bool> _onValueChanged;

		protected override void Initialize()
		{
			((UnityEvent<bool>)(((Item_CheckBoxBase)(this)).u_ComBackgroundToggle.onValueChanged)).AddListener((UnityAction<bool>)(new UnityAction<bool>(OnToggleValueChanged)));
		}

		protected override void OnDestroy()
		{
			((UnityEvent<bool>)(((Item_CheckBoxBase)(this)).u_ComBackgroundToggle.onValueChanged)).RemoveListener((UnityAction<bool>)(new UnityAction<bool>(OnToggleValueChanged)));
		}

		private void OnToggleValueChanged(bool value)
		{
			int num = 1;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(value);
					return;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				Action<bool> onValueChanged = _onValueChanged;
				if (onValueChanged == null)
				{
					action = onValueChanged;
					num = 2;
				}
				else
				{
					action = onValueChanged;
					num = 0;
				}
			}
		}

		public void SetData(string content, Action<bool> onValueChanged)
		{
			int num = 2;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					action(((Toggle)(((Item_CheckBoxBase)(this)).u_ComBackgroundToggle)).isOn);
					goto case 0;
				case 0:
					num = 1;
					continue;
				case 1:
					((TMP_Text)(((Item_CheckBoxBase)(this)).u_ComTextTMPTextMeshProUGUI)).text = (string)(content);
					return;
				}
				_onValueChanged = onValueChanged;
				Action<bool> onValueChanged2 = _onValueChanged;
				if (onValueChanged2 == null)
				{
					action = onValueChanged2;
					num = 0;
				}
				else
				{
					action = onValueChanged2;
					num = 3;
				}
			}
		}
	}
}
