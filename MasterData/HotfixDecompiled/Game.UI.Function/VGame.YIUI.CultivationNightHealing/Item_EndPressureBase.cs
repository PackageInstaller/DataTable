namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class Item_EndPressureBase : BaseComponent
	{
		public enum Ecolor
		{
			State0_绿,
			State1_黄,
			State2_红
		}

		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "Item_EndPressure";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/Item/Item_EndPressure.prefab";

		public TextMeshProUGUI u_ComTxt_BeforeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_AfterTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComItem_EndPressureUIStateBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_EndPressureBase)(this)).u_ComTxt_BeforeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BeforeTextMeshProUGUI")));
			((Item_EndPressureBase)(this)).u_ComTxt_AfterTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_AfterTextMeshProUGUI")));
			((Item_EndPressureBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_EndPressureBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_EndPressureBase)(this)).u_ComItem_EndPressureUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_EndPressureUIStateBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStatecolor(Ecolor stateEnum)
		{
			((UIStateBinder)(((Item_EndPressureBase)(this)).u_ComItem_EndPressureUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
