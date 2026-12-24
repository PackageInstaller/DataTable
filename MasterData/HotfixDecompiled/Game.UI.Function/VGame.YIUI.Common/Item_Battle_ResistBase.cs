namespace VGame.YIUI.Common
{
	public abstract class Item_Battle_ResistBase : BaseComponent
	{
		public enum EIcon
		{
			Block,
			Breaking,
			Understanding,
			Dodge
		}

		public enum ETxtColor
		{
			White,
			PurpleBlock,
			YellowBreaking,
			RedUnderstanding,
			BlueDodge
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_Battle_Resist";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Item_Battle_Resist.prefab";

		public UIStateBinder u_ComItem_Battle_ResistUIStateBinder { get; private set; }

		public UIStateBinder u_ComItem_Battle_ResistUIStateBinder_1 { get; private set; }

		public UIAnimationAdapter u_ComItem_Battle_ResistUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Battle_ResistBase)(this)).u_ComItem_Battle_ResistUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Battle_ResistUIStateBinder")));
			((Item_Battle_ResistBase)(this)).u_ComItem_Battle_ResistUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Battle_ResistUIStateBinder_1")));
			((Item_Battle_ResistBase)(this)).u_ComItem_Battle_ResistUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Battle_ResistUIAnimationAdapter")));
			((Item_Battle_ResistBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((Item_Battle_ResistBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIcon(EIcon stateEnum)
		{
			((UIStateBinder)(((Item_Battle_ResistBase)(this)).u_ComItem_Battle_ResistUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTxtColor(ETxtColor stateEnum)
		{
			((UIStateBinder)(((Item_Battle_ResistBase)(this)).u_ComItem_Battle_ResistUIStateBinder_1)).ApplyState(((int)stateEnum));
		}
	}
}
