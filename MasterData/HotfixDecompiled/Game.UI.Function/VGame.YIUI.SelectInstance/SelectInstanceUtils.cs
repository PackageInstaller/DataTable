namespace VGame.YIUI.SelectInstance
{
	public static class SelectInstanceUtils
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CScriptRewardPreview, int> <>9__0_1;

			public static Func<CScriptRewardPreview, int> <>9__0_3;

			internal int <GetRewardPreviews>b__0_1(CScriptRewardPreview r)
			{
				return ((CScriptRewardPreview)(r)).Order;
			}

			internal int <GetRewardPreviews>b__0_3(CScriptRewardPreview r)
			{
				return ((CScriptRewardPreview)(r)).Order;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public int scriptID;

			public cfg.Cultivation.EScriptType scriptType;

			internal bool <GetRewardPreviews>b__0(CScriptRewardPreview r)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return scriptID > 0;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((((CScriptRewardPreview)(r)).ScriptID != scriptID) ? 0 : 2);
				}
			}

			internal bool <GetRewardPreviews>b__2(CScriptRewardPreview r)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((CScriptRewardPreview)(r)).ScriptType == scriptType;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((((CScriptRewardPreview)(r)).ScriptID == 0) ? 2 : 0);
				}
			}
		}

		public static List<CScriptRewardPreview> GetRewardPreviews(int scriptID, cfg.Cultivation.EScriptType scriptType)
		{
			int num = 5;
			IEnumerable<CScriptRewardPreview> enumerable = default;
			<>c__DisplayClass0_0 obj = default;
			List<CScriptRewardPreview> list = default;
			Func<CScriptRewardPreview, int> func = default;
			IEnumerable<CScriptRewardPreview> enumerable4 = default;
			Func<CScriptRewardPreview, int> func4 = default;
			while (true)
			{
				IEnumerable<CScriptRewardPreview> enumerable2;
				Func<CScriptRewardPreview, int> func2;
				IEnumerable<CScriptRewardPreview> enumerable3;
				Func<CScriptRewardPreview, int> func3;
				switch (num)
				{
				case 2:
					enumerable2 = enumerable;
					func2 = (<>c.<>9__0_3 = (CScriptRewardPreview r) => ((CScriptRewardPreview)(r)).Order);
					goto IL_0184;
				default:
					obj = new <>c__DisplayClass0_0();
					obj.scriptID = scriptID;
					obj.scriptType = scriptType;
					list = ((TbScriptRewardPreview)(((Tables)(CfgManager.tables)).TbScriptRewardPreview)).DataList;
					if (list != null)
					{
						num = 1;
						break;
					}
					goto IL_00e6;
				case 0:
					enumerable2 = ((IEnumerable<CScriptRewardPreview>)(list)).Where((Func<CScriptRewardPreview, bool>)(new Func<CScriptRewardPreview, bool>(obj.<GetRewardPreviews>b__2)));
					func2 = <>c.<>9__0_3;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						num = 2;
						break;
					}
					goto IL_0184;
				case 4:
				{
					List<CScriptRewardPreview> list2 = ((IEnumerable<CScriptRewardPreview>)(((IEnumerable<CScriptRewardPreview>)(enumerable4)).OrderBy((Func<CScriptRewardPreview, int>)(func4)))).ToList();
					if (list2.Count <= 0)
					{
						num = 0;
						break;
					}
					return list2;
				}
				case 6:
					enumerable3 = enumerable4;
					func3 = (<>c.<>9__0_1 = (CScriptRewardPreview r) => ((CScriptRewardPreview)(r)).Order);
					goto IL_0166;
				case 7:
					enumerable3 = ((IEnumerable<CScriptRewardPreview>)(list)).Where((Func<CScriptRewardPreview, bool>)(new Func<CScriptRewardPreview, bool>(obj.<GetRewardPreviews>b__0)));
					func3 = <>c.<>9__0_1;
					if (func3 == null)
					{
						func4 = func3;
						enumerable4 = enumerable3;
						num = 6;
						break;
					}
					goto IL_0166;
				case 1:
					if (list.Count != 0)
					{
						num = 7;
						break;
					}
					goto IL_00e6;
				case 3:
					{
						return ((IEnumerable<CScriptRewardPreview>)(((IEnumerable<CScriptRewardPreview>)(enumerable)).OrderBy((Func<CScriptRewardPreview, int>)(func)))).ToList();
					}
					IL_0166:
					func4 = func3;
					enumerable4 = enumerable3;
					num = 4;
					break;
					IL_0184:
					func = func2;
					enumerable = enumerable2;
					num = 3;
					break;
					IL_00e6:
					return new List<CScriptRewardPreview>();
				}
			}
		}

		public static string GetUnlockConditionText(ICultivationScriptDetailData data)
		{
			if (data != null)
			{
				int num = 2;
				cfg.TaskConf.CTaskData cTaskData = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (((cfg.TaskConf.CTaskData)(cTaskData)).TextDescriptionID > 0)
						{
							num = 0;
							continue;
						}
						goto IL_0088;
					case 1:
						cTaskData = ((cfg.TaskConf.TbTaskData)(((Tables)(CfgManager.tables)).TbTaskData)).GetOrDefault((((ICultivationScriptDetailData)(data)).UnlockTaskId));
						if (cTaskData != null)
						{
							num = 3;
							continue;
						}
						goto IL_0088;
					case 0:
						{
							return Lang.GetText((((cfg.TaskConf.CTaskData)(cTaskData)).TextDescriptionID), (((byte)(0))) != 0);
						}
						IL_0088:
						return string.Empty;
					}
					if (((ICultivationScriptDetailData)(data)).UnlockTaskId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					break;
				}
			}
			return string.Empty;
		}
	}
}
