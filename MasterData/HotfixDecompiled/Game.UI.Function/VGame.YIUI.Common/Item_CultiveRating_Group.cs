namespace VGame.YIUI.Common
{
	public sealed class Item_CultiveRating_Group : Item_CultiveRating_GroupBase
	{
		private cfg.Cultivation.EAttributeType _type;

		protected override void Initialize()
		{
			((Item_CultiveRating_Cell)(((Item_CultiveRating_GroupBase)(this)).u_UIItem_CultiveRating_Cell)).GroupInit((TextMeshProUGUI)(((Item_CultiveRating_GroupBase)(this)).u_ComText_AttributeNameTextMeshProUGUI), (TextMeshProUGUI)(((Item_CultiveRating_GroupBase)(this)).u_ComText_AttributeValueTextMeshProUGUI), (TextMeshProUGUI)(((Item_CultiveRating_GroupBase)(this)).u_ComText_AttributeAddedValueTextMeshProUGUI));
		}

		public void Update(cfg.Cultivation.EAttributeType type, int value)
		{
			_type = type;
			((Item_CultiveRating_Cell)(((Item_CultiveRating_GroupBase)(this)).u_UIItem_CultiveRating_Cell)).Update((cfg.Cultivation.EAttributeType)((int)type), (value));
		}

		public void UpdateGrowth(int growthValue, bool isPreview)
		{
			((Item_CultiveRating_Cell)(((Item_CultiveRating_GroupBase)(this)).u_UIItem_CultiveRating_Cell)).UpdateGrowth((growthValue), ((isPreview ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnEventClickNameAction()
		{
			string title = CultivationViewUtil.GetCharAttributeName((cfg.Cultivation.EAttributeType)((int)_type));
			string desc = CultivationViewUtil.GetCharAttributeDesc((cfg.Cultivation.EAttributeType)((int)_type));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = ((UnityEngine.Component)(((Item_CultiveRating_GroupBase)(this)).u_ComText_AttributeNameTextMeshProUGUI)).GetComponent<RectTransform>(),
				title = title,
				desc = desc
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		protected override void OnEventClickValueAction()
		{
			string title = CultivationViewUtil.GetCharAttributeName((cfg.Cultivation.EAttributeType)((int)_type));
			string desc = CultivationViewUtil.GetCharAttributeDesc((cfg.Cultivation.EAttributeType)((int)_type));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = ((UnityEngine.Component)(((Item_CultiveRating_GroupBase)(this)).u_ComText_AttributeValueTextMeshProUGUI)).GetComponent<RectTransform>(),
				title = title,
				desc = desc
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}
	}
}
