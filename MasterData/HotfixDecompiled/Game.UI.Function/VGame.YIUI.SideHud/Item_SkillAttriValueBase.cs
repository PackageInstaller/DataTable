namespace VGame.YIUI.SideHud
{
	public abstract class Item_SkillAttriValueBase : BaseComponent
	{
		public enum Etype
		{
			State0_策略,
			State1_会心,
			State2_闪避,
			State3_破招,
			State4_格挡,
			State5_一般
		}

		public enum EbufferColor
		{
			State0_增益,
			State1_减益
		}

		public enum ERefName
		{
			State0_Normal_策略,
			State1_Normal_会心,
			State2_Normal_闪避,
			State3_Normal_破招,
			State4_Normal_格挡,
			State5_Activate__策略,
			State6_Activate__会心,
			State7_Activate__闪避,
			State8_Activate__破招,
			State9_Activate__格挡
		}

		public const string PkgName = "SideHud";

		public const string ResName = "Item_SkillAttriValue";

		public const string ResLoadPath = "VGameUI/SideHud/Prefabs/Item_SkillAttriValue.prefab";

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public Image u_ComImg_Prg_BufferImage { get; private set; }

		public Image u_ComImg_Prg_ValueImage { get; private set; }

		public UIStateBinder u_ComTypeUIStateBinder { get; private set; }

		public UIStateBinder u_ComBuffColorUIStateBinder { get; private set; }

		public UIStateBinder u_ComRefName { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillAttriValueBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_SkillAttriValueBase)(this)).u_ComImg_Prg_BufferImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Prg_BufferImage")));
			((Item_SkillAttriValueBase)(this)).u_ComImg_Prg_ValueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Prg_ValueImage")));
			((Item_SkillAttriValueBase)(this)).u_ComTypeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTypeUIStateBinder")));
			((Item_SkillAttriValueBase)(this)).u_ComBuffColorUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBuffColorUIStateBinder")));
			((Item_SkillAttriValueBase)(this)).u_ComRefName = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRefName")));
			((Item_SkillAttriValueBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComTypeUIStateBinder)).ApplyState(((int)stateEnum));
		}

		protected virtual void ApplyStatebufferColor(EbufferColor stateEnum)
		{
			((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComBuffColorUIStateBinder)).ApplyState(((int)stateEnum));
		}

		protected virtual void ApplyStateRefName(ERefName stateEnum)
		{
			((UIStateBinder)(((Item_SkillAttriValueBase)(this)).u_ComRefName)).ApplyState(((int)stateEnum));
		}
	}
}
