namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_SubLiveOptionRewardBase : BaseComponent
	{
		public enum Ecolor
		{
			State0_绿,
			State1_蓝,
			State2_紫,
			State3_黄
		}

		public enum EisActive
		{
			State0_激活,
			State1_未激活
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_SubLiveOptionReward";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_SubLiveOptionReward.prefab";

		public RectTransform u_ComIconRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public UIStateBinder u_ComIsActive { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SubLiveOptionRewardBase)(this)).u_ComIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIconRectTransform")));
			((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_SubLiveOptionRewardBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_SubLiveOptionRewardBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_SubLiveOptionRewardBase)(this)).u_ComIsActive = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsActive")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStatecolor(Ecolor stateEnum)
		{
			((UIStateBinder)(((Item_SubLiveOptionRewardBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}

		protected virtual void ApplyStateisActive(EisActive stateEnum)
		{
			((UIStateBinder)(((Item_SubLiveOptionRewardBase)(this)).u_ComIsActive)).ApplyState(((int)stateEnum));
		}
	}
}
