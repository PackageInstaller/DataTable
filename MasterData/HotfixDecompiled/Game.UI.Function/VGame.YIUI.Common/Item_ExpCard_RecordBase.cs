namespace VGame.YIUI.Common
{
	public abstract class Item_ExpCard_RecordBase : BaseComponent
	{
		public enum ETypeColor
		{
			White,
			Green,
			Blue,
			Purple,
			Yellow
		}

		public enum ETagType
		{
			UpArrow,
			Replace,
			New,
			UpGrade,
			NoTag
		}

		public enum EIconStyle
		{
			格挡,
			闪避,
			会心,
			破招
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ExpCard_Record";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ExpCard_Record.prefab";

		public UIStateBinder u_ComTypeColor { get; private set; }

		public UIStateBinder u_ComTagType { get; private set; }

		public Image u_ComPic_IconImage { get; private set; }

		public UIStateBinder u_ComIconStyle { get; private set; }

		public TextMeshProUGUI u_ComTxt_CardLevelTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CardNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCEdgeDetectRectTransform { get; private set; }

		public CEdgeDetect u_ComCEdgeDetectCEdgeDetect { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ExpCard_RecordBase)(this)).u_ComTypeColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTypeColor")));
			((Item_ExpCard_RecordBase)(this)).u_ComTagType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTagType")));
			((Item_ExpCard_RecordBase)(this)).u_ComPic_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_IconImage")));
			((Item_ExpCard_RecordBase)(this)).u_ComIconStyle = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIconStyle")));
			((Item_ExpCard_RecordBase)(this)).u_ComTxt_CardLevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CardLevelTextMeshProUGUI")));
			((Item_ExpCard_RecordBase)(this)).u_ComTxt_CardNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CardNameTextMeshProUGUI")));
			((Item_ExpCard_RecordBase)(this)).u_ComCEdgeDetectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCEdgeDetectRectTransform")));
			((Item_ExpCard_RecordBase)(this)).u_ComCEdgeDetectCEdgeDetect = (CEdgeDetect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CEdgeDetect>((string)("u_ComCEdgeDetectCEdgeDetect")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTypeColor(ETypeColor stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_RecordBase)(this)).u_ComTypeColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTagType(ETagType stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_RecordBase)(this)).u_ComTagType)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIconStyle(EIconStyle stateEnum)
		{
			((UIStateBinder)(((Item_ExpCard_RecordBase)(this)).u_ComIconStyle)).ApplyState(((int)stateEnum));
		}
	}
}
