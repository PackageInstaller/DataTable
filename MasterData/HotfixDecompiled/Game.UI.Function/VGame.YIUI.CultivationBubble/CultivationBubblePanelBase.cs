namespace VGame.YIUI.CultivationBubble
{
	public abstract class CultivationBubblePanelBase : BasePanel
	{
		public const string PkgName = "CultivationBubble";

		public const string ResName = "CultivationBubblePanel";

		public const string ResLoadPath = "VGameUI/CultivationBubble/Prefabs/CultivationBubblePanel.prefab";

		public static string CultivationDialogDetailItem = "VGameUI/CultivationBubble/Prefabs/DependentRes/Items/CultivationDialogDetailItem.prefab";

		public static string CultivationStoryBubbleItem = "VGameUI/CultivationBubble/Prefabs/DependentRes/Items/CultivationStoryBubbleItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)(4);

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public RectTransform u_ComItemRoot_0RectTransform { get; private set; }

		public RectTransform u_ComItemRoot_1RectTransform { get; private set; }

		public RectTransform u_ComItemRoot_2RectTransform { get; private set; }

		public RectTransform u_ComItemRoot_3RectTransform { get; private set; }

		public RectTransform u_ComItemCacheRootRectTransform { get; private set; }

		public RectTransform u_ComEntryRootRectTransform { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(CultivationDialogDetailItem);
			lstRes.Add(CultivationStoryBubbleItem);
		}

		protected sealed override void UIBind()
		{
			((CultivationBubblePanelBase)(this)).u_ComItemRoot_0RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemRoot_0RectTransform")));
			((CultivationBubblePanelBase)(this)).u_ComItemRoot_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemRoot_1RectTransform")));
			((CultivationBubblePanelBase)(this)).u_ComItemRoot_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemRoot_2RectTransform")));
			((CultivationBubblePanelBase)(this)).u_ComItemRoot_3RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemRoot_3RectTransform")));
			((CultivationBubblePanelBase)(this)).u_ComItemCacheRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItemCacheRootRectTransform")));
			((CultivationBubblePanelBase)(this)).u_ComEntryRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEntryRootRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
