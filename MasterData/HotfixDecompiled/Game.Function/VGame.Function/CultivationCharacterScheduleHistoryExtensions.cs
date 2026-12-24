namespace VGame.Function
{
	public static class CultivationCharacterScheduleHistoryExtensions
	{
		internal static bool IsScheduled(this CultivationCharacterScheduleHistoryData self, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType = -1)
		{
			int num = 1;
			List<CultivationCharacterArrangeHistoryData> arrangeHistories = default;
			CultivationCharacterArrangeHistoryData current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					arrangeHistories = self.ArrangeHistories;
					num = ((arrangeHistories != null) ? 0 : 2);
					break;
				case 0:
				{
					List<CultivationCharacterArrangeHistoryData>.Enumerator enumerator = arrangeHistories.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c2:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 4:
									if (scheduleSubType != -1)
									{
										num = 0;
										continue;
									}
									goto IL_00b7;
								case 0:
									if (scheduleSubType != current.ScheduleSubType)
									{
										break;
									}
									goto IL_00b7;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_005f;
									}
									num = 1;
									continue;
								default:
									current = enumerator.Current;
									if (scheduleType == current.ScheduleType)
									{
										num = 4;
										continue;
									}
									break;
								case 2:
									{
										return (byte)(1) != 0;
									}
									IL_00b7:
									num = 2;
									continue;
								}
								goto IL_00c2;
								continue;
								end_IL_005f:
								break;
							}
							break;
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
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}
	}
}
