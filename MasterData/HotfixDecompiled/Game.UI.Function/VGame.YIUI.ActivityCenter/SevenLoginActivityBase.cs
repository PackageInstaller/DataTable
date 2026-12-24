namespace VGame.YIUI.ActivityCenter
{
	public abstract class SevenLoginActivityBase : BaseComponent
	{
		public const string PkgName = "ActivityCenter";

		public const string ResName = "SevenLoginActivity";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/SevenLoginActivity.prefab";

		public UIAnimationAdapter u_ComSevenLoginViewUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComPanel_TopInfoUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_CountdownTextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComPanel_RewardUIAnimationAdapter { get; private set; }

		public Item_SevenLogin_1 u_UIItem_SevenLogin_1 { get; private set; }

		public Item_SevenLogin_1 u_UIItem_SevenLogin_2 { get; private set; }

		public Item_SevenLogin_1 u_UIItem_SevenLogin_3 { get; private set; }

		public Item_SevenLogin_1 u_UIItem_SevenLogin_4 { get; private set; }

		public Item_SevenLogin_1 u_UIItem_SevenLogin_5 { get; private set; }

		public Item_SevenLogin_1 u_UIItem_SevenLogin_6 { get; private set; }

		public Item_SevenLogin_2 u_UIItem_SevenLogin_7 { get; private set; }

		public List<Item_SevenLogin_1> Item_SevenLogin_1List { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((SevenLoginActivityBase)(this)).u_ComSevenLoginViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComSevenLoginViewUIAnimationAdapter")));
			((SevenLoginActivityBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((SevenLoginActivityBase)(this)).u_ComPanel_TopInfoUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPanel_TopInfoUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((SevenLoginActivityBase)(this)).u_ComPanel_TopInfoUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((SevenLoginActivityBase)(this)).u_ComTxt_CountdownTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CountdownTextMeshProUGUI")));
			((SevenLoginActivityBase)(this)).u_ComPanel_RewardUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPanel_RewardUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[ExprUtility.Multiply((-1691519837), (0))] = ((SevenLoginActivityBase)(this)).u_ComPanel_RewardUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((SevenLoginActivityBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((SevenLoginActivityBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((SevenLoginActivityBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
			((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_1 = (Item_SevenLogin_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SevenLogin_1>((string)("Item_SevenLogin_1")));
			((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_2 = (Item_SevenLogin_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SevenLogin_1>((string)("Item_SevenLogin_2")));
			((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_3 = (Item_SevenLogin_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SevenLogin_1>((string)("Item_SevenLogin_3")));
			((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_4 = (Item_SevenLogin_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SevenLogin_1>((string)("Item_SevenLogin_4")));
			((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_5 = (Item_SevenLogin_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SevenLogin_1>((string)("Item_SevenLogin_5")));
			((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_6 = (Item_SevenLogin_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SevenLogin_1>((string)("Item_SevenLogin_6")));
			((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_7 = (Item_SevenLogin_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_SevenLogin_2>((string)("Item_SevenLogin_7")));
			((SevenLoginActivityBase)(this)).Item_SevenLogin_1List = (List<Item_SevenLogin_1>)(new List<Item_SevenLogin_1>(6)
			{
				((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_1,
				((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_2,
				((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_3,
				((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_4,
				((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_5,
				((SevenLoginActivityBase)(this)).u_UIItem_SevenLogin_6
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SevenLoginActivityBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((SevenLoginActivityBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
