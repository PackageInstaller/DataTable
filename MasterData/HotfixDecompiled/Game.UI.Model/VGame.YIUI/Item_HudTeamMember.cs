namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_HudTeamMember : Entity, IAwake, IDestroy
	{
		public int teamID = -1;

		public int idx;

		public bool bEmpty;

		public float ppProgress;

		public int curGuard;

		public int curHp;

		public Sprite sprite;

		public List<BuffViewSourceConf> bvSrcList = new List<BuffViewSourceConf>();

		public List<Item_BuffView> buffItemList = new List<Item_BuffView>();

		public int ShowBuffMax = ExprUtility.Xor((-2121671537), (-2121671549));

		public int curLogicId;

		public bool bReverse;

		public TweenerCore<float, float, FloatOptions> progressTween;

		public TweenerCore<float, float, FloatOptions> manaProgressTween;

		public bool PPAnimStart;

		public Material Team1ImageMat;

		public Material Team2ImageMat;

		public Transform UsingAP;

		public Image UsingAPImage;

		public const string ApPrefab = "UI/HUD/Item_ActivePoint.prefab";

		public const string ApImagePath = "Root/pic_AP";
	}
}
