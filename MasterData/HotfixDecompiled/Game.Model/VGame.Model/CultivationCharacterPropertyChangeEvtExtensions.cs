namespace VGame.Model
{
	public static class CultivationCharacterPropertyChangeEvtExtensions
	{
		public static bool IsCharacterChanged<T>(this ICultivationCharacterPropertyChangeEvt<T> self, cfg.ip_character.IPCharacterEnum characterIP) where T : ICultivationCharacterPropertyChangeInfo
		{
			List<T> list = self?.ChangeInfos;
			if (list == null)
			{
				return (byte)(0) != 0;
			}
			foreach (T item in list)
			{
				if (item.CharacterIP == characterIP)
				{
					return (byte)(1) != 0;
				}
			}
			return (byte)(0) != 0;
		}

		public unsafe static bool IsScheduleChanged(this Evt_CultivationCharacterScheduleChanged self, cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			int num = 0;
			List<CultivationCharacterScheduleChangeInfo> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = ((Evt_CultivationCharacterScheduleChanged*)((nint)(&self)))->ChangeInfos;
					num = ((list == null) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
				{
					List<CultivationCharacterScheduleChangeInfo>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ad:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									return (byte)(1) != 0;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0068;
								}
								if (enumerator.Current.ScheduleType == scheduleType)
								{
									num = 1;
									continue;
								}
								goto IL_00ad;
								continue;
								end_IL_0068:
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
