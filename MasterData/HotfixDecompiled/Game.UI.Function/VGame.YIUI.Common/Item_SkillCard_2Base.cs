namespace VGame.YIUI.Common
{
	public abstract class Item_SkillCard_2Base : BaseComponent
	{
		public enum EState
		{
			Normal,
			Locked
		}

		public enum EValue
		{
			NoValue,
			HaveValue
		}

		public enum EFrame
		{
			noFrame,
			frame
		}

		public enum EIsBattle
		{
			RightAngle,
			RoundedCorner
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_SkillCard_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_SkillCard_2.prefab";

		public UIStateBinder u_ComState { get; private set; }

		public UIStateBinder u_ComValue { get; private set; }

		public UIStateBinder u_ComFrame { get; private set; }

		public UIStateBinder u_ComItem_SkillCard_2UIStateBinder { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComImg_SelectFrameImage { get; private set; }

		public ProceduralImage u_ComRightAngleFrameProceduralImage { get; private set; }

		public ProceduralImage u_ComRoundedFrameProceduralImage { get; private set; }

		public RectTransform u_ComPlus_IconRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public UIButton u_ComPressBtnUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillCard_2Base)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((Item_SkillCard_2Base)(this)).u_ComValue = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComValue")));
			((Item_SkillCard_2Base)(this)).u_ComFrame = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComFrame")));
			((Item_SkillCard_2Base)(this)).u_ComItem_SkillCard_2UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_SkillCard_2UIStateBinder")));
			((Item_SkillCard_2Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_SkillCard_2Base)(this)).u_ComImg_SelectFrameImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SelectFrameImage")));
			((Item_SkillCard_2Base)(this)).u_ComRightAngleFrameProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComRightAngleFrameProceduralImage")));
			((Item_SkillCard_2Base)(this)).u_ComRoundedFrameProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComRoundedFrameProceduralImage")));
			((Item_SkillCard_2Base)(this)).u_ComPlus_IconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPlus_IconRectTransform")));
			((Item_SkillCard_2Base)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_SkillCard_2Base)(this)).u_ComPressBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComPressBtnUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateState(EState stateEnum)
		{
			((UIStateBinder)(((Item_SkillCard_2Base)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateValue(EValue stateEnum)
		{
			((UIStateBinder)(((Item_SkillCard_2Base)(this)).u_ComValue)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateFrame(EFrame stateEnum)
		{
			((UIStateBinder)(((Item_SkillCard_2Base)(this)).u_ComFrame)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsBattle(EIsBattle stateEnum)
		{
			((UIStateBinder)(((Item_SkillCard_2Base)(this)).u_ComItem_SkillCard_2UIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
