namespace VGame.YIUI.ActivityCenter
{
	public abstract class VtuberChallengeActivityBase : BaseComponent
	{
		public const string PkgName = "ActivityCenter";

		public const string ResName = "VtuberChallengeActivity";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/VtuberChallengeActivity.prefab";

		public UIAnimationAdapter u_ComVtuberChallengeActivityUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Item_VtuberChallenge_Title u_UITitle { get; private set; }

		public Item_VtuberChallenge_Privilege u_UIBtn_Privilege { get; private set; }

		public Item_VtuberChallenge_Reward u_UIBtn_Reward { get; private set; }

		public Item_VtuberChallenge_Btn_1 u_UIItem_VtuberChallenge_Btn_1_1 { get; private set; }

		public Item_VtuberChallenge_Btn_1 u_UIItem_VtuberChallenge_Btn_1_2 { get; private set; }

		public Item_VtuberChallenge_Btn_1 u_UIItem_VtuberChallenge_Btn_1_3 { get; private set; }

		public Item_VtuberChallenge_Btn_2 u_UIItem_VtuberChallenge_Btn_2_1 { get; private set; }

		public Item_VtuberChallenge_Btn_2 u_UIItem_VtuberChallenge_Btn_2_2 { get; private set; }

		public List<Item_VtuberChallenge_Btn_1> Item_VtuberChallenge_Btn_1List { get; private set; }

		public List<Item_VtuberChallenge_Btn_2> Item_VtuberChallenge_Btn_2List { get; private set; }

		protected sealed override void UIBind()
		{
			((VtuberChallengeActivityBase)(this)).u_ComVtuberChallengeActivityUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComVtuberChallengeActivityUIAnimationAdapter")));
			((VtuberChallengeActivityBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((VtuberChallengeActivityBase)(this)).u_UITitle = (Item_VtuberChallenge_Title)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_VtuberChallenge_Title>((string)("Title")));
			((VtuberChallengeActivityBase)(this)).u_UIBtn_Privilege = (Item_VtuberChallenge_Privilege)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_VtuberChallenge_Privilege>((string)("Btn_Privilege")));
			((VtuberChallengeActivityBase)(this)).u_UIBtn_Reward = (Item_VtuberChallenge_Reward)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_VtuberChallenge_Reward>((string)("Btn_Reward")));
			((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_1_1 = (Item_VtuberChallenge_Btn_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_VtuberChallenge_Btn_1>((string)("Item_VtuberChallenge_Btn_1_1")));
			((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_1_2 = (Item_VtuberChallenge_Btn_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_VtuberChallenge_Btn_1>((string)("Item_VtuberChallenge_Btn_1_2")));
			((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_1_3 = (Item_VtuberChallenge_Btn_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_VtuberChallenge_Btn_1>((string)("Item_VtuberChallenge_Btn_1_3")));
			((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_1 = (Item_VtuberChallenge_Btn_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_VtuberChallenge_Btn_2>((string)("Item_VtuberChallenge_Btn_2_1")));
			((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_2 = (Item_VtuberChallenge_Btn_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_VtuberChallenge_Btn_2>((string)("Item_VtuberChallenge_Btn_2_2")));
			((VtuberChallengeActivityBase)(this)).Item_VtuberChallenge_Btn_1List = (List<Item_VtuberChallenge_Btn_1>)(new List<Item_VtuberChallenge_Btn_1>(3)
			{
				((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_1_1,
				((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_1_2,
				((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_1_3
			});
			((VtuberChallengeActivityBase)(this)).Item_VtuberChallenge_Btn_2List = (List<Item_VtuberChallenge_Btn_2>)(new List<Item_VtuberChallenge_Btn_2>(2)
			{
				((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_1,
				((VtuberChallengeActivityBase)(this)).u_UIItem_VtuberChallenge_Btn_2_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
