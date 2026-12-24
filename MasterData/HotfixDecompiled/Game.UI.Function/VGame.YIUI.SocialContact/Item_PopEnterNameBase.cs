namespace VGame.YIUI.SocialContact
{
	public abstract class Item_PopEnterNameBase : BaseComponent
	{
		public const string PkgName = "SocialContact";

		public const string ResName = "Item_PopEnterName";

		public const string ResLoadPath = "VGameUI/SocialContact/Prefabs/DependentRes/Item/Item_PopEnterName.prefab";

		public TMP_InputField u_ComU_enterFriendName { get; private set; }

		public TextMeshProUGUI u_ComU_confirmBtnName { get; private set; }

		public UIButton u_ComU_confirmBtn { get; private set; }

		public UIEventP0 u_EventU_confirmclick { get; private set; }

		protected UIEventHandleP0 u_EventU_confirmclickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PopEnterNameBase)(this)).u_ComU_enterFriendName = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComU_enterFriendName")));
			((Item_PopEnterNameBase)(this)).u_ComU_confirmBtnName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_confirmBtnName")));
			((Item_PopEnterNameBase)(this)).u_ComU_confirmBtn = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComU_confirmBtn")));
			((Item_PopEnterNameBase)(this)).u_EventU_confirmclick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_confirmclick")));
			((Item_PopEnterNameBase)(this)).u_EventU_confirmclickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_PopEnterNameBase)(this)).u_EventU_confirmclick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_confirmclickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_PopEnterNameBase)(this)).u_EventU_confirmclick)).Remove((UIEventHandleP0)(((Item_PopEnterNameBase)(this)).u_EventU_confirmclickHandle));
		}

		protected virtual void OnEventU_confirmclickAction()
		{
		}
	}
}
