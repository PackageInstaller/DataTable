namespace VGame.YIUI.Dorm
{
	public abstract class UnlockPopUpPanelBase : BasePanel
	{
		public const string PkgName = "Dorm";

		public const string ResName = "UnlockPopUpPanel";

		public const string ResLoadPath = "VGameUI/Dorm/Prefabs/UnlockPopUpPanel.prefab";

		public static string btnItem = "VGameUI/Dorm/Prefabs/DependentRes/btnItem.prefab";

		public static string Item_UnlockReward = "VGameUI/Dorm/Prefabs/DependentRes/Item_UnlockReward.prefab";

		public static string commonCircleDecoBgPath = "VGameUI/Common/Prefabs/commonCircleDecoBg.prefab";

		public static string Btn_Common_MidPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Mid.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public YIUIPrefabSlot u_ComSlot_BlurYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BgYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitleTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_AwardListYIUIMatchUIElementSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BtnOkYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_BtnDetailYIUIPrefabSlot { get; private set; }

		public commonCircleDecoBg u_UICommonCircleDecoBg { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_1 { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid_2 { get; private set; }

		public List<Btn_Common_Mid> Btn_Common_MidList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(btnItem);
			lstRes.Add(Item_UnlockReward);
			lstRes.Add(commonCircleDecoBgPath);
			lstRes.Add(Btn_Common_MidPath);
		}

		protected sealed override void UIBind()
		{
			((UnlockPopUpPanelBase)(this)).u_ComSlot_BlurYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BlurYIUIPrefabSlot")));
			((UnlockPopUpPanelBase)(this)).u_ComSlot_BgYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BgYIUIPrefabSlot")));
			((UnlockPopUpPanelBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitleTextMeshProUGUI")));
			((UnlockPopUpPanelBase)(this)).u_ComSlot_AwardListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_AwardListYIUIMatchUIElementSlot")));
			((UnlockPopUpPanelBase)(this)).u_ComSlot_BtnOkYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BtnOkYIUIPrefabSlot")));
			((UnlockPopUpPanelBase)(this)).u_ComSlot_BtnDetailYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_BtnDetailYIUIPrefabSlot")));
			((UnlockPopUpPanelBase)(this)).u_UICommonCircleDecoBg = (commonCircleDecoBg)(YIUIFactory.InstantiateResetToFullScreen<commonCircleDecoBg>((RectTransform)(((UnlockPopUpPanelBase)(this)).u_ComSlot_BgYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UICommonCircleDecoBg"), (UIBase)(((UnlockPopUpPanelBase)(this)).u_UICommonCircleDecoBg));
			((UnlockPopUpPanelBase)(this)).u_ComSlot_BgYIUIPrefabSlot.rumTimeChildUIBase = ((UnlockPopUpPanelBase)(this)).u_UICommonCircleDecoBg;
			((UIBase)(((UnlockPopUpPanelBase)(this)).u_UICommonCircleDecoBg)).SetState((StateBindTreeNode)(((UnlockPopUpPanelBase)(this)).u_ComSlot_BgYIUIPrefabSlot.StateBindTreeNode));
			((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_1 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((UnlockPopUpPanelBase)(this)).u_ComSlot_BtnOkYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_1"), (UIBase)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_1));
			((UnlockPopUpPanelBase)(this)).u_ComSlot_BtnOkYIUIPrefabSlot.rumTimeChildUIBase = ((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_1;
			((UIBase)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_1)).SetState((StateBindTreeNode)(((UnlockPopUpPanelBase)(this)).u_ComSlot_BtnOkYIUIPrefabSlot.StateBindTreeNode));
			((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_2 = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((UnlockPopUpPanelBase)(this)).u_ComSlot_BtnDetailYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid_2"), (UIBase)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_2));
			((UnlockPopUpPanelBase)(this)).u_ComSlot_BtnDetailYIUIPrefabSlot.rumTimeChildUIBase = ((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_2;
			((UIBase)(((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_2)).SetState((StateBindTreeNode)(((UnlockPopUpPanelBase)(this)).u_ComSlot_BtnDetailYIUIPrefabSlot.StateBindTreeNode));
			((UnlockPopUpPanelBase)(this)).Btn_Common_MidList = (List<Btn_Common_Mid>)(new List<Btn_Common_Mid>(2)
			{
				((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_1,
				((UnlockPopUpPanelBase)(this)).u_UIBtn_Common_Mid_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
