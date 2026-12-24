namespace VGame.YIUI.ShortVideo
{
	public abstract class ShortVideoPanelBase : BasePanel
	{
		public const string PkgName = "ShortVideo";

		public const string ResName = "ShortVideoPanel";

		public const string ResLoadPath = "VGameUI/ShortVideo/Prefabs/ShortVideoPanel.prefab";

		public static string HeadFrame = "VGameUI/ShortVideo/Prefabs/DependentRes/Item/HeadFrame.prefab";

		public static string ItemBtnIcon = "VGameUI/ShortVideo/Prefabs/DependentRes/Item/ItemBtnIcon.prefab";

		public static string ItemBtnIcon_0 = "VGameUI/ShortVideo/Prefabs/DependentRes/Item/ItemBtnIcon_0.prefab";

		public static string ItemBtnIcon_1 = "VGameUI/ShortVideo/Prefabs/DependentRes/Item/ItemBtnIcon_1.prefab";

		public static string ItemBtnIcon_2 = "VGameUI/ShortVideo/Prefabs/DependentRes/Item/ItemBtnIcon_2.prefab";

		public static string ShortVideoItem = "VGameUI/ShortVideo/Prefabs/DependentRes/Item/ShortVideoItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public RectTransform u_ComPanelRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(HeadFrame);
			lstRes.Add(ItemBtnIcon);
			lstRes.Add(ItemBtnIcon_0);
			lstRes.Add(ItemBtnIcon_1);
			lstRes.Add(ItemBtnIcon_2);
			lstRes.Add(ShortVideoItem);
		}

		protected sealed override void UIBind()
		{
			((ShortVideoPanelBase)(this)).u_ComPanelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanelRectTransform")));
			((ShortVideoPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
