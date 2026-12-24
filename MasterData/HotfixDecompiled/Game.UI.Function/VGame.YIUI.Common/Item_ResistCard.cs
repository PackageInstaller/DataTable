namespace VGame.YIUI.Common
{
	public sealed class Item_ResistCard : Item_ResistCardBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass21_0
		{
			public Action<RectTransform, string, string> clickAction;

			public Item_ResistCard <>4__this;

			internal void <SetClickAction>b__0()
			{
				clickAction(<>4__this.OwnerRectTransform, <>4__this._name, ((Item_ResistCard)(<>4__this)).getDescription());
			}
		}

		private Action<RectTransform, string, string> _clickAction;

		private string _name;

		private AgainstAttrType _attrType;

		private const int FocusTextID = 300548;

		private const int DodgeTextID = 300549;

		private const int CrushTextID = 300550;

		private const int BlockTextID = 300551;

		private Button.ButtonClickedEvent m_ClickCallbackHandle;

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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_ClickCallbackHandle != null)
					{
						break;
					}
					return;
				case 0:
					((UnityEventBase)(m_ClickCallbackHandle)).RemoveAllListeners();
					return;
				}
				num = 0;
			}
		}

		public void SetData(CCharacterAttrShowConf conf, string valueStr, Action<RectTransform, string, string> clickAction)
		{
			if (conf != null)
			{
				switch (0)
				{
				}
				((Item_ResistCard)(this)).SetImgAtt((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(conf)).Numeric));
				((Item_ResistCard)(this)).SetValue((string)(valueStr));
				((Item_ResistCard)(this)).SetColor((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(conf)).Numeric));
				((Item_ResistCard)(this)).SetClickAction((Action<RectTransform, string, string>)(clickAction));
				((Item_ResistCard)(this)).SetName((string)(((CCharacterAttrShowConf)(conf)).Name));
			}
		}

		private void SetName(string name)
		{
			if (name == null)
			{
				name = string.Empty;
			}
			switch (0)
			{
			}
			_name = name;
			((TMP_Text)(((Item_ResistCardBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(name);
			((TMP_Text)(((Item_ResistCardBase)(this)).u_ComTxt_Name_BigTextMeshProUGUI)).text = (string)(name);
		}

		private void SetImgAtt(cfg.numeric.ENumericId numericId)
		{
			((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComImageAtt)).ApplyState(((int)((Item_ResistCard)(this)).GetAgainstAttrType((cfg.numeric.ENumericId)((int)numericId))));
			_attrType = ((Item_ResistCard)(this)).GetAgainstAttrType((cfg.numeric.ENumericId)((int)numericId));
		}

		private AgainstAttrType GetAgainstAttrType(cfg.numeric.ENumericId numericId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (AgainstAttrType)ExprUtility.Multiply((-1691519837), (0));
				case 3:
					return (AgainstAttrType)(1);
				case 0:
					return (AgainstAttrType)(0);
				}
				switch (numericId - 110)
				{
				case (cfg.numeric.ENumericId)6:
					return (AgainstAttrType)3;
				default:
					num = 0;
					break;
				case (cfg.numeric.ENumericId)4:
					return (AgainstAttrType)2;
				case cfg.numeric.ENumericId.RealGuard:
					num = 1;
					break;
				case cfg.numeric.ENumericId.None:
					num = 3;
					break;
				}
			}
		}

		private void SetValue(string value)
		{
			((TMP_Text)(((Item_ResistCardBase)(this)).u_ComTxt_ValueTextMeshProUGUI)).SetText((string)(value), (((byte)(1))) != 0);
		}

		private void SetColor(cfg.numeric.ENumericId numericId)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
					((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComColor)).ApplyState((1));
					return;
				case 0:
					num = ((numericId != (cfg.numeric.ENumericId)110) ? 6 : 5);
					break;
				case 6:
					num = ((numericId != (cfg.numeric.ENumericId)(114)) ? 1 : 2);
					break;
				default:
					num = ((numericId == (cfg.numeric.ENumericId)(112)) ? 3 : 0);
					break;
				case 3:
					((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComColor)).ApplyState((0));
					return;
				case 2:
					((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComColor)).ApplyState((2));
					return;
				case 1:
					((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComColor)).ApplyState((3));
					return;
				}
			}
		}

		public void SetIsRight(int isRight)
		{
			((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComIsRight)).ApplyState((isRight));
		}

		public void SetExtra(int isExtra)
		{
			((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComIsExtra)).ApplyState((isExtra));
		}

		private void SetClickAction(Action<RectTransform, string, string> clickAction = null)
		{
			<>c__DisplayClass21_0 obj = default;
						goto __obf_state_1281_default;
			__obf_state_1281_default:
				obj = new <>c__DisplayClass21_0();
				obj.clickAction = clickAction;
				obj.<>4__this = this;
				if (m_ClickCallbackHandle != null)
				{
					goto __obf_state_1281_2;
				}
				goto IL_007d;
			__obf_state_1281_0:
				m_ClickCallbackHandle = ((Button)(((Item_ResistCardBase)(this)).u_ComItem_ResistCardYIUIButton)).onClick;
				((UnityEngine.Events.UnityEvent)(m_ClickCallbackHandle)).AddListener((UnityAction)(new UnityAction(obj.<SetClickAction>b__0)));
				return;
			__obf_state_1281_2:
				((UnityEventBase)(m_ClickCallbackHandle)).RemoveAllListeners();
				goto IL_007d;
			__obf_state_1281_3:
				{
					_clickAction = obj.clickAction;
					if (obj.clickAction != null)
					{
						goto __obf_state_1281_0;
					}
					return;
				}
			IL_007d:
				goto __obf_state_1281_3;


		}

		private string getDescription()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					return Lang.GetText((300550), (((byte)(0))) != 0);
				case 4:
					return Lang.GetText((300548), (((byte)(0))) != 0);
				case 1:
					return Lang.GetText((300551), (((byte)(0))) != 0);
				case 2:
					return Lang.GetText((300549), (((byte)(0))) != 0);
				}
				switch (_attrType)
				{
				case AgainstAttrType.Crush:
					num = 3;
					break;
				case AgainstAttrType.Dodge:
					num = 2;
					break;
				case AgainstAttrType.Focus:
					num = 4;
					break;
				case AgainstAttrType.Block:
					num = 1;
					break;
				default:
					return "未找到文本";
				}
			}
		}
	}
}
