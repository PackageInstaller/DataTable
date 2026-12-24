namespace VGame.YIUI.CalendarInterface
{
	public sealed class Item_CalendarICondition : Item_CalendarIConditionBase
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

		public void SetData(CultivationMatchConditionData dataCondition, cfg.Cultivation.EScriptType scriptCfgType)
		{
			int num = ((dataCondition != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					((UIStateBinder)(((Item_CalendarIConditionBase)(this)).u_ComItem_CalendarIConditionUIStateBinder)).ApplyState((0));
					return;
				case 1:
					((TMP_Text)(((Item_CalendarIConditionBase)(this)).u_ComText_ConditionTextMeshProUGUI)).text = (string)(dataCondition.Detail);
					num = ((!dataCondition.IsAchieved) ? 2 : 3);
					break;
				default:
					Log.LogError((string)("[Item_CalendarICondition] CultivationMatchConditionData为空"));
					return;
				case 3:
					((UIStateBinder)(((Item_CalendarIConditionBase)(this)).u_ComItem_CalendarIConditionUIStateBinder)).ApplyState(((int)(scriptCfgType + ExprUtility.Xor((-2097817526), (-2097817525)))));
					return;
				}
			}
		}
	}
}
