namespace VGame.YIUI.GloryMemory
{
	public abstract class Group_TeamStoryChapterBase : BaseComponent
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "Group_TeamStoryChapter";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Group_TeamStoryChapter.prefab";

		public TextMeshProUGUI u_ComTxt_MainTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public Image u_ComImg_Pic_1Image { get; private set; }

		public Image u_ComImg_Pic_2Image { get; private set; }

		public Image u_ComImg_Pic_3Image { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_TeamStoryChapterBase)(this)).u_ComTxt_MainTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MainTextMeshProUGUI")));
			((Group_TeamStoryChapterBase)(this)).u_ComTxt_SubTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTextMeshProUGUI")));
			((Group_TeamStoryChapterBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Group_TeamStoryChapterBase)(this)).u_ComImg_Pic_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Pic_1Image")));
			((Group_TeamStoryChapterBase)(this)).u_ComImg_Pic_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Pic_2Image")));
			((Group_TeamStoryChapterBase)(this)).u_ComImg_Pic_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Pic_3Image")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
