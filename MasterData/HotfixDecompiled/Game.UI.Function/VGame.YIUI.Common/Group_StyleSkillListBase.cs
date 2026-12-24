namespace VGame.YIUI.Common
{
	public abstract class Group_StyleSkillListBase : BaseComponent
	{
		public enum Ecolors
		{
			blue,
			purple,
			green,
			cultivate
		}

		public enum EIsBattle
		{
			RightAngle,
			RoundedCorner
		}

		public const string PkgName = "Common";

		public const string ResName = "Group_StyleSkillList";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Group_StyleSkillList.prefab";

		public UIStateBinder u_ComColors { get; private set; }

		public UIStateBinder u_ComGroup_StyleSkillListUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComGroup_StyleSkillListUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBg_PointRectTransform { get; private set; }

		public RectTransform u_ComTxt_Num_1RectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public Group_StyleSkillList_Cell u_UIGroup_StyleSkillList_Cell { get; private set; }

		public Group_StyleSkillList_Cell u_UIGroup_StyleSkillList_Cell_1 { get; private set; }

		public Group_StyleSkillList_Cell u_UIGroup_StyleSkillList_Cell_2 { get; private set; }

		public Group_StyleSkillList_Cell u_UIGroup_StyleSkillList_Cell_3 { get; private set; }

		public List<Group_StyleSkillList_Cell> Group_StyleSkillList_CellList { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_StyleSkillListBase)(this)).u_ComColors = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColors")));
			((Group_StyleSkillListBase)(this)).u_ComGroup_StyleSkillListUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComGroup_StyleSkillListUIStateBinder")));
			((Group_StyleSkillListBase)(this)).u_ComGroup_StyleSkillListUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComGroup_StyleSkillListUIAnimationAdapter")));
			((Group_StyleSkillListBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Group_StyleSkillListBase)(this)).u_ComBg_PointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_PointRectTransform")));
			((Group_StyleSkillListBase)(this)).u_ComTxt_Num_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_Num_1RectTransform")));
			((Group_StyleSkillListBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Group_StyleSkillListBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Group_StyleSkillListBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((Group_StyleSkillListBase)(this)).u_UIGroup_StyleSkillList_Cell = (Group_StyleSkillList_Cell)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Group_StyleSkillList_Cell>((string)("Group_StyleSkillList_Cell")));
			((Group_StyleSkillListBase)(this)).u_UIGroup_StyleSkillList_Cell_1 = (Group_StyleSkillList_Cell)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Group_StyleSkillList_Cell>((string)("Group_StyleSkillList_Cell_1")));
			((Group_StyleSkillListBase)(this)).u_UIGroup_StyleSkillList_Cell_2 = (Group_StyleSkillList_Cell)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Group_StyleSkillList_Cell>((string)("Group_StyleSkillList_Cell_2")));
			((Group_StyleSkillListBase)(this)).u_UIGroup_StyleSkillList_Cell_3 = (Group_StyleSkillList_Cell)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Group_StyleSkillList_Cell>((string)("Group_StyleSkillList_Cell_3")));
			((Group_StyleSkillListBase)(this)).Group_StyleSkillList_CellList = (List<Group_StyleSkillList_Cell>)(new List<Group_StyleSkillList_Cell>(4)
			{
				((Group_StyleSkillListBase)(this)).u_UIGroup_StyleSkillList_Cell,
				((Group_StyleSkillListBase)(this)).u_UIGroup_StyleSkillList_Cell_1,
				((Group_StyleSkillListBase)(this)).u_UIGroup_StyleSkillList_Cell_2,
				((Group_StyleSkillListBase)(this)).u_UIGroup_StyleSkillList_Cell_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatecolors(Ecolors stateEnum)
		{
			((UIStateBinder)(((Group_StyleSkillListBase)(this)).u_ComColors)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsBattle(EIsBattle stateEnum)
		{
			((UIStateBinder)(((Group_StyleSkillListBase)(this)).u_ComGroup_StyleSkillListUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
