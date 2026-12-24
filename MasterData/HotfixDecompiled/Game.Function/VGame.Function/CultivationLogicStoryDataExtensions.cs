namespace VGame.Function
{
	public static class CultivationLogicStoryDataExtensions
	{
		public static bool IsPlayable(this ICultivationLogicStoryData self)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((ICultivationLogicStoryData)(self)).Completed)
					{
						num = 4;
						break;
					}
					goto IL_005c;
				default:
					if (((ICultivationLogicStoryData)(self)).Expanded)
					{
						num = 0;
						break;
					}
					goto IL_005c;
				case 4:
					num = ((((ICultivationLogicStoryData)(self)).Stories != null) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					{
						List<CultivationUnitStoryData>.Enumerator enumerator = ((ICultivationLogicStoryData)(self)).Stories.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f3:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00ba;
									case 1:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
									if (!enumerator.Current.Completed)
									{
										num = 1;
										continue;
									}
									goto IL_00f3;
									continue;
									end_IL_00ba:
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
					IL_005c:
					num = 3;
					break;
				}
			}
		}

		public static List<CultivationUnitStoryData> GetPlayableUnitStories(this ICultivationLogicStoryData self)
		{
			int num = 2;
			CultivationUnitStoryData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ICultivationLogicStoryData)(self)).Expanded)
					{
						num = 0;
						break;
					}
					goto IL_001e;
				case 0:
					if (!((ICultivationLogicStoryData)(self)).Completed)
					{
						num = 1;
						break;
					}
					goto IL_001e;
				case 1:
					if (((ICultivationLogicStoryData)(self)).Stories != null)
					{
						num = 3;
						break;
					}
					return null;
				case 3:
					{
						List<CultivationUnitStoryData> list = new List<CultivationUnitStoryData>();
						List<CultivationUnitStoryData>.Enumerator enumerator = ((ICultivationLogicStoryData)(self)).Stories.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return list;
									case 2:
										list.Add(current);
										break;
									default:
										current = enumerator.Current;
										if (!current.Completed)
										{
											num = 2;
											continue;
										}
										break;
									}
									break;
								}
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
					IL_001e:
					return null;
				}
			}
		}

		public static bool TryGetUnitStoryByID(this ICultivationLogicStoryData self, int storyID, out CultivationUnitStoryData unitStory)
		{
			int num = 1;
			CultivationUnitStoryData current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					unitStory = null;
					num = ((((ICultivationLogicStoryData)(self)).Stories != null) ? 2 : 0);
					break;
				case 2:
				{
					List<CultivationUnitStoryData>.Enumerator enumerator = ((ICultivationLogicStoryData)(self)).Stories.GetEnumerator();
					try
					{
						while (true)
						{
							IL_007d:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0069;
									}
									num = 1;
									continue;
								case 0:
									unitStory = current;
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								current = enumerator.Current;
								if (current.StoryID == storyID)
								{
									num = 0;
									continue;
								}
								goto IL_007d;
								continue;
								end_IL_0069:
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
