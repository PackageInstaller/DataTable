namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Item_SkillStatistics_SkillBase : BaseComponent
	{
		public enum ESkillType
		{
			ActiveSkill,
			PassiveSkill
		}

		public enum EIsUltimateSkill
		{
			Yes,
			Not
		}

		public enum EIsActivate
		{
			Yes,
			Not
		}

		public enum EIsNull
		{
			Normal,
			Null
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Item_SkillStatistics_Skill";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_SkillStatistics_Skill.prefab";

		public UIStateBinder u_ComSkillType { get; private set; }

		public UIStateBinder u_ComIsUltimateSkill { get; private set; }

		public UIStateBinder u_ComIsActivate { get; private set; }

		public UIStateBinder u_ComIsNull { get; private set; }

		public Image u_ComImg_SkillImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillStatistics_SkillBase)(this)).u_ComSkillType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSkillType")));
			((Item_SkillStatistics_SkillBase)(this)).u_ComIsUltimateSkill = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsUltimateSkill")));
			((Item_SkillStatistics_SkillBase)(this)).u_ComIsActivate = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsActivate")));
			((Item_SkillStatistics_SkillBase)(this)).u_ComIsNull = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsNull")));
			((Item_SkillStatistics_SkillBase)(this)).u_ComImg_SkillImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_SkillImage")));
			((Item_SkillStatistics_SkillBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_SkillStatistics_SkillBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_SkillStatistics_SkillBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_SkillStatistics_SkillBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_SkillStatistics_SkillBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_SkillStatistics_SkillBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateSkillType(ESkillType stateEnum)
		{
			((UIStateBinder)(((Item_SkillStatistics_SkillBase)(this)).u_ComSkillType)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsUltimateSkill(EIsUltimateSkill stateEnum)
		{
			((UIStateBinder)(((Item_SkillStatistics_SkillBase)(this)).u_ComIsUltimateSkill)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsActivate(EIsActivate stateEnum)
		{
			((UIStateBinder)(((Item_SkillStatistics_SkillBase)(this)).u_ComIsActivate)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsNull(EIsNull stateEnum)
		{
			((UIStateBinder)(((Item_SkillStatistics_SkillBase)(this)).u_ComIsNull)).ApplyState(((int)stateEnum));
		}
	}
}
