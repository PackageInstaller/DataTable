namespace VGame.YIUI.CultivationMain
{
	public abstract class CultivationAvatarIconBase : BaseComponent
	{
		public enum ETeam
		{
			TeamMember,
			Captain
		}

		public const string PkgName = "CultivationMain";

		public const string ResName = "CultivationAvatarIcon";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/Items/CultivationAvatarIcon.prefab";

		public UIStateBinder u_ComCaptainTeam { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public Image u_ComCaptainImage { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationAvatarIconBase)(this)).u_ComCaptainTeam = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCaptainTeam")));
			((CultivationAvatarIconBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((CultivationAvatarIconBase)(this)).u_ComCaptainImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCaptainImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTeam(ETeam stateEnum)
		{
			((UIStateBinder)(((CultivationAvatarIconBase)(this)).u_ComCaptainTeam)).ApplyState(((int)stateEnum));
		}
	}
}
