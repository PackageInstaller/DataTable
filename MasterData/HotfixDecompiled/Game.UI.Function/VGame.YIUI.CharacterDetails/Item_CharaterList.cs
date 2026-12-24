namespace VGame.YIUI.CharacterDetails
{
	public sealed class Item_CharaterList : Item_CharaterListBase, IUIBasePoolable
	{
		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private bool _isUnlock;

		private Action<cfg.ip_character.IPCharacterEnum> _action;

		private const int Play_ui_system_common_char_square = 30021;

		protected override void Initialize()
		{
			((Item_CharaterListBase)(this)).u_ComButtonUIButton.btnAudioId = 30021;
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CharacterDetailsUpdateSelect>)(new Action<Evt_UI_CharacterDetailsUpdateSelect>(OnUpdateSelect)), (((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CharacterDetailsUpdateSelect>)(new Action<Evt_UI_CharacterDetailsUpdateSelect>(OnUpdateSelect)));
		}

		protected override void OnEventSelectAction()
		{
			int num = 2;
			Action<cfg.ip_character.IPCharacterEnum> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(_ipCharacterEnum);
					return;
				}
				Action<cfg.ip_character.IPCharacterEnum> action2 = _action;
				if (action2 == null)
				{
					action = action2;
					num = 0;
				}
				else
				{
					action = action2;
					num = 1;
				}
			}
		}

		public void OnUpdate(cfg.ip_character.IPCharacterEnum ipCharacterEnum, bool isUnlock, Action<cfg.ip_character.IPCharacterEnum> action)
		{
			int num = 0;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				default:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
					if (cIPCharacter == null)
					{
						return;
					}
					break;
				case 1:
					_ipCharacterEnum = ipCharacterEnum;
					_isUnlock = isUnlock;
					_action = action;
					((ETTask)(((Image)(((Item_CharaterListBase)(this)).u_ComImg_CharacterImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(1)))).Coroutine();
					((TMP_Text)(((Item_CharaterListBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name);
					((GameObject)(((UnityEngine.Component)(((Item_CharaterListBase)(this)).u_ComBg_NameNomalRectTransform)).gameObject)).SetActive(((isUnlock ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_CharaterListBase)(this)).u_ComBg_NameSelectedRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_CharaterListBase)(this)).u_ComMaskRectTransform)).gameObject)).SetActive(((((isUnlock ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_CharaterListBase)(this)).u_ComImg_LockRectTransform)).gameObject)).SetActive(((((isUnlock ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void OnUpdateSelect(Evt_UI_CharacterDetailsUpdateSelect evt)
		{
			int num = 2;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			bool flag = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 3:
					gameObject2 = gameObject3;
					num3 = 0;
					goto IL_0078;
				case 1:
					gameObject2 = gameObject3;
					num3 = (_isUnlock ? 1 : 0);
					goto IL_0078;
				case 0:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						((GameObject)(((UnityEngine.Component)(((Item_CharaterListBase)(this)).u_ComBg_NameSelectedRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0078:
					num2 = num3;
					gameObject = gameObject2;
					num = 0;
					continue;
				}
				flag = evt.IPCharacterEnum == _ipCharacterEnum;
				GameObject gameObject4 = ((UnityEngine.Component)(((Item_CharaterListBase)(this)).u_ComBg_NameNomalRectTransform)).gameObject;
				if (!flag)
				{
					gameObject3 = gameObject4;
					num = 1;
				}
				else
				{
					gameObject3 = gameObject4;
					num = 3;
				}
			}
		}

		public void OnRelease()
		{
		}
	}
}
