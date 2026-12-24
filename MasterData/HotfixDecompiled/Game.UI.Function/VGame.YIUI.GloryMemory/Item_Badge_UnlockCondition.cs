namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_Badge_UnlockCondition : Item_Badge_UnlockConditionBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(bool isSatisfied, string desc, bool showCheckBox = true)
		{
			((UIBase)(((Item_Badge_UnlockConditionBase)(this)).u_UIItem_CheckBox_1)).SetActive(((showCheckBox ? ((byte)1) : ((byte)0))) != 0);
			((Item_CheckBox_1)(((Item_Badge_UnlockConditionBase)(this)).u_UIItem_CheckBox_1)).SetData(((isSatisfied ? ((byte)1) : ((byte)0))) != 0, (Action<bool>)(null));
			((Item_CheckBox_1)(((Item_Badge_UnlockConditionBase)(this)).u_UIItem_CheckBox_1)).SetInteractable((((byte)(0))) != 0);
			((TMP_Text)(((Item_Badge_UnlockConditionBase)(this)).u_ComTxt_UnlockTipsTextMeshProUGUI)).text = (string)(desc);
		}
	}
}
