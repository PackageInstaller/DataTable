namespace VGame.YIUI.Common
{
	public sealed class Item_StyleCardSmall_1 : Item_StyleCardSmall_1Base, IUIBasePoolable
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<int, int, string, string, string> <>9__9_0;

			internal void <OnUpdate>b__9_0(int _, int _, string _, string _, string _)
			{
				int num = 0;
				int num2 = ExprUtility.Multiply((-1691519837), (0));
				TraceRt.ViewEnter((239153922));
				UIHelper.ShowTips((string)("暂未开放，敬请期待"), (TipsMode)(num), (num2));
				TraceRt.ViewExit();
			}
		}

		private int _characterId;

		private int _styleId;

		private bool _isUnlock;

		private Action<int, int, string, string, string> _action;

		private Action<string, string, string> _actionTips;

		protected override void Initialize()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CharacterDetailsStyleSelect>)(new Action<Evt_UI_CharacterDetailsStyleSelect>(OnSelectByStyleId)), (((byte)(0))) != 0);
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CharacterDetailsStyleSelect>)(new Action<Evt_UI_CharacterDetailsStyleSelect>(OnSelectByStyleId)));
		}

		protected override void OnEventClickAction()
		{
			int num = 0;
			CCharacterStyle cCharacterStyle = default;
			Action<int, int, string, string, string> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30060), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((_characterId), (_styleId));
					if (cCharacterStyle == null)
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					Action<int, int, string, string, string> action2 = _action;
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
					break;
				}
				case 2:
					return;
				case 1:
					action(_characterId, _styleId, ((CCharacterStyle)(cCharacterStyle)).Name, ((CCharacterStyle)(cCharacterStyle)).Desc, ((CCharacterStyle)(cCharacterStyle)).VideoPath);
					return;
				}
			}
		}

		public void OnUpdate(int characterId, int styleId, bool isUnlock, Action<int, int, string, string, string> action)
		{
			int num = 4;
			Action<int, int, string, string, string> action3 = default;
			Item_StyleCardSmall_1 item_StyleCardSmall_2 = default;
			CCharacterStyle cCharacterStyle = default;
			while (true)
			{
				Item_StyleCardSmall_1 item_StyleCardSmall_;
				Action<int, int, string, string, string> action2;
				switch (num)
				{
				case 5:
					item_StyleCardSmall_ = this;
					action2 = <>c.<>9__9_0;
					if (action2 == null)
					{
						action3 = action2;
						item_StyleCardSmall_2 = item_StyleCardSmall_;
						num = 0;
						continue;
					}
					goto IL_00f4;
				case 3:
					num = ((styleId < ExprUtility.Multiply((-1691519837), (0))) ? 5 : 1);
					continue;
				case 2:
					item_StyleCardSmall_2._action = action3;
					_actionTips = null;
					((Item_StyleCardSmall_1)(this)).UpdateUnknown((CCharacterStyle)(cCharacterStyle));
					return;
				case 0:
					item_StyleCardSmall_ = item_StyleCardSmall_2;
					action2 = (<>c.<>9__9_0 = (int _, int _, string _, string _, string _) =>
					{
						int num2 = 0;
						int num3 = ExprUtility.Multiply((-1691519837), (0));
						TraceRt.ViewEnter((239153922));
						UIHelper.ShowTips((string)("暂未开放，敬请期待"), (TipsMode)(num2), (num3));
						TraceRt.ViewExit();
					});
					goto IL_00f4;
				case 1:
					{
						((Item_StyleCardSmall_1)(this)).UpdateNormal((CCharacterStyle)(cCharacterStyle));
						return;
					}
					IL_00f4:
					action3 = action2;
					item_StyleCardSmall_2 = item_StyleCardSmall_;
					num = 2;
					continue;
				}
				_characterId = characterId;
				_styleId = styleId;
				_isUnlock = isUnlock;
				_action = action;
				cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((characterId), (styleId));
				if (cCharacterStyle == null)
				{
					return;
				}
				num = 3;
			}
		}

		public void UpdateNormal(CCharacterStyle cfg)
		{
			((TMP_Text)(((Item_StyleCardSmall_1Base)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CCharacterStyle)(cfg)).Name);
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComImg_IconImage)).gameObject)).Active((((byte)(1))) != 0);
			((ETTask)(((Image)(((Item_StyleCardSmall_1Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(cfg)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComImg_IconShadowImage)).gameObject)).Active((((byte)(1))) != 0);
			((ETTask)(((Image)(((Item_StyleCardSmall_1Base)(this)).u_ComImg_IconShadowImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(cfg)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComSelectRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComLockedRectTransform)).gameObject)).SetActive(((((_isUnlock ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComTxt_lockTextMeshProUGUI)).gameObject)).Active((((byte)(0))) != 0);
		}

		public void UpdateUnknown(CCharacterStyle cfg)
		{
			((TMP_Text)(((Item_StyleCardSmall_1Base)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((CCharacterStyle)(cfg)).Name);
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComImg_IconImage)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComImg_IconShadowImage)).gameObject)).Active((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComSelectRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComLockedRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComTxt_lockTextMeshProUGUI)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void OnSelectByStyleId(Evt_UI_CharacterDetailsStyleSelect evt)
		{
			int num = 3;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 0:
					gameObject2 = gameObject3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0085;
				case 1:
					gameObject2 = gameObject3;
					num3 = ((evt.StyleId == _styleId) ? 1 : 0);
					goto IL_0085;
				case 2:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_0085:
					num2 = num3;
					gameObject = gameObject2;
					num = 2;
					continue;
				}
				GameObject gameObject4 = ((UnityEngine.Component)(((Item_StyleCardSmall_1Base)(this)).u_ComSelectRectTransform)).gameObject;
				if (evt.CharacterId == _characterId)
				{
					gameObject3 = gameObject4;
					num = 1;
				}
				else
				{
					gameObject3 = gameObject4;
					num = 0;
				}
			}
		}

		public void OnRelease()
		{
			_action = null;
		}
	}
}
