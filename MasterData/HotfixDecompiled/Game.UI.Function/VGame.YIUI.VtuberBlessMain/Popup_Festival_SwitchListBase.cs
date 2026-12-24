namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class Popup_Festival_SwitchListBase : BaseComponent
	{
		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "Popup_Festival_SwitchList";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Popup_Festival_SwitchList.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComScroll_RoleListLoopVerticalScrollRect { get; private set; }

		public Btn_Common_Small u_UIBtn_Cancel { get; private set; }

		public Btn_Common_Small u_UIBtn_Confirm { get; private set; }

		public List<Btn_Common_Small> Btn_Common_SmallList { get; private set; }

		protected sealed override void UIBind()
		{
			((Popup_Festival_SwitchListBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Popup_Festival_SwitchListBase)(this)).u_ComScroll_RoleListLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComScroll_RoleListLoopVerticalScrollRect")));
			((Popup_Festival_SwitchListBase)(this)).u_UIBtn_Cancel = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_Cancel")));
			((Popup_Festival_SwitchListBase)(this)).u_UIBtn_Confirm = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_Confirm")));
			((Popup_Festival_SwitchListBase)(this)).Btn_Common_SmallList = (List<Btn_Common_Small>)(new List<Btn_Common_Small>(2)
			{
				((Popup_Festival_SwitchListBase)(this)).u_UIBtn_Cancel,
				((Popup_Festival_SwitchListBase)(this)).u_UIBtn_Confirm
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
