namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_DailyActivity_TaskBase : BaseComponent
	{
		public enum EComplete
		{
			Completed,
			UnCompleted
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_DailyActivity_Task";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_DailyActivity_Task.prefab";

		public UIStateBinder u_ComComplete { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ProgressTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public Btn_Common_Small u_UIBtn_Common_Small { get; private set; }

		public Item_CommonItem_1 u_UIItem_CommonItem_1 { get; private set; }

		public Item_CommonItem_1 u_UIItem_CommonItem_2 { get; private set; }

		public List<Item_CommonItem_1> Item_CommonItem_1List { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_DailyActivity_TaskBase)(this)).u_ComComplete = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComComplete")));
			((Item_DailyActivity_TaskBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((Item_DailyActivity_TaskBase)(this)).u_ComTxt_ProgressTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ProgressTextMeshProUGUI")));
			((Item_DailyActivity_TaskBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((Item_DailyActivity_TaskBase)(this)).u_UIBtn_Common_Small = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_Common_Small")));
			((Item_DailyActivity_TaskBase)(this)).u_UIItem_CommonItem_1 = (Item_CommonItem_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1>((string)("Item_CommonItem_1")));
			((Item_DailyActivity_TaskBase)(this)).u_UIItem_CommonItem_2 = (Item_CommonItem_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_1>((string)("Item_CommonItem_2")));
			((Item_DailyActivity_TaskBase)(this)).Item_CommonItem_1List = (List<Item_CommonItem_1>)(new List<Item_CommonItem_1>(2)
			{
				((Item_DailyActivity_TaskBase)(this)).u_UIItem_CommonItem_1,
				((Item_DailyActivity_TaskBase)(this)).u_UIItem_CommonItem_2
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateComplete(EComplete stateEnum)
		{
			((UIStateBinder)(((Item_DailyActivity_TaskBase)(this)).u_ComComplete)).ApplyState(((int)stateEnum));
		}
	}
}
