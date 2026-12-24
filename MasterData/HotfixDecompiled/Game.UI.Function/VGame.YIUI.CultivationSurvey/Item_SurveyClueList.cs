namespace VGame.YIUI.CultivationSurvey
{
	public sealed class Item_SurveyClueList : Item_SurveyClueListBase
	{
		private List<TargetTaskItem> _targetTasks;

		protected override void Initialize()
		{
			switch (0)
			{
			default:
			{
				_targetTasks = new List<TargetTaskItem>
				{
					((Item_SurveyClueListBase)(this)).u_UITargetTaskItem,
					((Item_SurveyClueListBase)(this)).u_UITargetTaskItem_1,
					((Item_SurveyClueListBase)(this)).u_UITargetTaskItem_2,
					((Item_SurveyClueListBase)(this)).u_UITargetTaskItem_3
				};
				List<TargetTaskItem>.Enumerator enumerator = _targetTasks.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						((UIBase)(enumerator.Current)).SetActive((((byte)(0))) != 0);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void UpdateData(List<TargetTaskItemData> data, Action<TargetTaskItem> call, bool isLast)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 >= data.Count) ? 0 : 1);
					break;
				case 1:
					((UIBase)(_targetTasks[num2])).SetActive((((byte)(1))) != 0);
					((TargetTaskItem)(_targetTasks[num2])).UpdateData((TargetTaskItemData)(data[num2]));
					call(_targetTasks[num2]);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_003c;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003c;
				case 0:
					{
						((GameObject)(((UnityEngine.Component)(((Item_SurveyClueListBase)(this)).u_ComImg_LineRectTransform)).gameObject)).SetActive(((((isLast ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_003c:
					num = 2;
					break;
				}
			}
		}
	}
}
