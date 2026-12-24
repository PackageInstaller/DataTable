namespace VGame.YIUI.NormalChallenge
{
	public abstract class Design_NormalChallenge_MartialBase : BaseComponent
	{
		public const string PkgName = "NormalChallenge";

		public const string ResName = "Design_NormalChallenge_Martial";

		public const string ResLoadPath = "VGameUI/NormalChallenge/Design/Design_NormalChallenge_Martial.prefab";

		public RawImage u_ComImg_CharRawImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Design_NormalChallenge_MartialBase)(this)).u_ComImg_CharRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImg_CharRawImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
