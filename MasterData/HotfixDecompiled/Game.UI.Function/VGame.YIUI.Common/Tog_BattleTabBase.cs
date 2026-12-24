namespace VGame.YIUI.Common
{
	public abstract class Tog_BattleTabBase : BaseComponent
	{
		public enum EFeature
		{
			Selected,
			Unselected
		}

		public enum ECharater
		{
			Selected,
			Unselected
		}

		public const string PkgName = "Common";

		public const string ResName = "Tog_BattleTab";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Tog_BattleTab.prefab";

		public VGameToggleGroup u_ComSwitchToggleGruopVGameToggleGroup { get; private set; }

		public VGameToggle u_ComTog_FeatureVGameToggle { get; private set; }

		public UIStateBinder u_ComFeature { get; private set; }

		public VGameToggle u_ComTog_CharaterVGameToggle { get; private set; }

		public UIStateBinder u_ComCharater { get; private set; }

		protected sealed override void UIBind()
		{
			((Tog_BattleTabBase)(this)).u_ComSwitchToggleGruopVGameToggleGroup = (VGameToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggleGroup>((string)("u_ComSwitchToggleGruopVGameToggleGroup")));
			((Tog_BattleTabBase)(this)).u_ComTog_FeatureVGameToggle = (VGameToggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggle>((string)("u_ComTog_FeatureVGameToggle")));
			((Tog_BattleTabBase)(this)).u_ComFeature = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComFeature")));
			((Tog_BattleTabBase)(this)).u_ComTog_CharaterVGameToggle = (VGameToggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggle>((string)("u_ComTog_CharaterVGameToggle")));
			((Tog_BattleTabBase)(this)).u_ComCharater = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCharater")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateFeature(EFeature stateEnum)
		{
			((UIStateBinder)(((Tog_BattleTabBase)(this)).u_ComFeature)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateCharater(ECharater stateEnum)
		{
			((UIStateBinder)(((Tog_BattleTabBase)(this)).u_ComCharater)).ApplyState(((int)stateEnum));
		}
	}
}
