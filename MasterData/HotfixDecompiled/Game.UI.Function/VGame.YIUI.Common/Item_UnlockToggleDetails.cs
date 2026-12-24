namespace VGame.YIUI.Common
{
	public sealed class Item_UnlockToggleDetails : Item_UnlockToggleDetailsBase, IUIElement<Item_UnlockToggleDetailsData>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public int taskId;

			internal bool <GetTaskDesc>b__0(cfg.Cultivation.ScriptUnlockTask t)
			{
				return ((cfg.Cultivation.ScriptUnlockTask)(t)).TaskID == taskId;
			}
		}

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

		public void SetData(Item_UnlockToggleDetailsData data, int idx)
		{
			((UIStateBinder)(((Item_SectionBase)(((Item_UnlockToggleDetailsBase)(this)).u_UIItem_Section)).u_ComIsSelect)).ApplyState(((data.IsUnlock ? ((byte)1) : ((byte)0))) != 0);
			((TMP_Text)(((Item_UnlockToggleDetailsBase)(this)).u_ComDetails_textTextMeshProUGUI)).SetText((string)(Item_UnlockToggleDetails.GetTaskDesc((data.ScriptID), (data.taskId))), (((byte)(1))) != 0);
			((TMP_Text)(((Item_UnlockToggleDetailsBase)(this)).u_ComTxt_PrgTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}/{1}"), (data.Progress), (data.OverallProgress))), (((byte)(1))) != 0);
		}

		private static string GetTaskDesc(int scriptID, int taskId)
		{
			int num = 0;
			cfg.Cultivation.ScriptUnlockTask scriptUnlockTask = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			<>c__DisplayClass6_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					scriptUnlockTask = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptUnlockTaskList.Find(obj.<GetTaskDesc>b__0);
					if (scriptUnlockTask != null)
					{
						num = 2;
						continue;
					}
					return string.Empty;
				case 2:
					return Lang.GetText((((cfg.Cultivation.ScriptUnlockTask)(scriptUnlockTask)).TextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				}
				obj = new <>c__DisplayClass6_0();
				obj.taskId = taskId;
				cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
				if (cCultivationScript == null)
				{
					return string.Empty;
				}
				num = 1;
			}
		}
	}
}
