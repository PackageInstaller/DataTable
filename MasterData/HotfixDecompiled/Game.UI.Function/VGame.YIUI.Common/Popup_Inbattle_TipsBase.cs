namespace VGame.YIUI.Common
{
	public abstract class Popup_Inbattle_TipsBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Popup_Inbattle_Tips";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Popup_Inbattle_Tips.prefab";

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Battle_CommonBig { get; private set; }

		protected sealed override void UIBind()
		{
			((Popup_Inbattle_TipsBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((Popup_Inbattle_TipsBase)(this)).u_UIBtn_Battle_CommonBig = (Btn_Battle_CommonBig)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonBig>((string)("Btn_Battle_CommonBig")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
