namespace VGame.YIUI.GalgameDialogue
{
	public abstract class GalgameDialoguePanelBase : BasePanel
	{
		public enum ETaffyOrPlayer
		{
			Taffy,
			Player
		}

		public const string PkgName = "GalgameDialogue";

		public const string ResName = "GalgameDialoguePanel";

		public const string ResLoadPath = "VGameUI/GalgameDialogue/Prefabs/GalgameDialoguePanel.prefab";

		public static string Item_GalgameDialogue = "VGameUI/GalgameDialogue/Prefabs/DependentRes/Item_GalgameDialogue.prefab";

		public static string Item_GalgameProgress = "VGameUI/GalgameDialogue/Prefabs/DependentRes/Item_GalgameProgress.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)(4);

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComDesignLayerUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComDesignLayerUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_PlayerNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TaffyTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public YIUIMatchUIElementSlot u_ComGroupYIUIMatchUIElementSlot { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_GalgameDialogue);
			lstRes.Add(Item_GalgameProgress);
		}

		protected sealed override void UIBind()
		{
			((GalgameDialoguePanelBase)(this)).u_ComDesignLayerUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComDesignLayerUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((GalgameDialoguePanelBase)(this)).u_ComDesignLayerUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((GalgameDialoguePanelBase)(this)).u_ComDesignLayerUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDesignLayerUIStateBinder")));
			((GalgameDialoguePanelBase)(this)).u_ComTxt_PlayerNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PlayerNameTextMeshProUGUI")));
			((GalgameDialoguePanelBase)(this)).u_ComTxt_TaffyTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TaffyTextMeshProUGUI")));
			((GalgameDialoguePanelBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((GalgameDialoguePanelBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((GalgameDialoguePanelBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((GalgameDialoguePanelBase)(this)).u_ComGroupYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComGroupYIUIMatchUIElementSlot")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTaffyOrPlayer(ETaffyOrPlayer stateEnum)
		{
			((UIStateBinder)(((GalgameDialoguePanelBase)(this)).u_ComDesignLayerUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
