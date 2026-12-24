namespace VGame.YIUI.ReceiveRewardTips
{
	public abstract class RewardTipsImgBase : BaseComponent
	{
		public const string PkgName = "ReceiveRewardTips";

		public const string ResName = "RewardTipsImg";

		public const string ResLoadPath = "VGameUI/ReceiveRewardTips/Prefabs/RewardTipsImg.prefab";

		public TextMeshProUGUI u_ComRewardTipsNameTxtTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComRewardTipsDesTxtTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((RewardTipsImgBase)(this)).u_ComRewardTipsNameTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRewardTipsNameTxtTextMeshProUGUI")));
			((RewardTipsImgBase)(this)).u_ComRewardTipsDesTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRewardTipsDesTxtTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
