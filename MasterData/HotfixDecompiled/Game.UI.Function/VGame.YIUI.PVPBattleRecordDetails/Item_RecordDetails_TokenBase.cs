namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Item_RecordDetails_TokenBase : BaseComponent
	{
		public enum EType
		{
			PoZhao,
			GeDang,
			HuiXin,
			ShanBi
		}

		public enum EWithFrame
		{
			Frame,
			NoFrame
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Item_RecordDetails_Token";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_RecordDetails_Token.prefab";

		public UIStateBinder u_ComType { get; private set; }

		public UIStateBinder u_ComWithFrame { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_RecordDetails_TokenBase)(this)).u_ComType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComType")));
			((Item_RecordDetails_TokenBase)(this)).u_ComWithFrame = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComWithFrame")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateType(EType stateEnum)
		{
			((UIStateBinder)(((Item_RecordDetails_TokenBase)(this)).u_ComType)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateWithFrame(EWithFrame stateEnum)
		{
			((UIStateBinder)(((Item_RecordDetails_TokenBase)(this)).u_ComWithFrame)).ApplyState(((int)stateEnum));
		}
	}
}
