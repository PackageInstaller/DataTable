namespace VGame.YIUI.ReflectionCardInherit
{
	public sealed class ReflectionInheritSessionData
	{
		public const int SlotsPerBag = 5;

		public int MaxCards;

		public int MaxScore;

		public int ScriptID;

		public int RatingLevel;

		public int RatingNameTextID;

		public int CommissionScriptID;

		public List<ReflectionInheritEntryData> Sources = new List<ReflectionInheritEntryData>();

		public List<ReflectionInheritBagData> Bags = new List<ReflectionInheritBagData>();

		public ReflectionInheritSessionData Clone()
		{
			switch (0)
			{
			default:
			{
				ReflectionInheritSessionData reflectionInheritSessionData = new ReflectionInheritSessionData
				{
					MaxCards = MaxCards,
					MaxScore = MaxScore,
					ScriptID = ScriptID,
					RatingLevel = RatingLevel,
					RatingNameTextID = RatingNameTextID,
					CommissionScriptID = CommissionScriptID
				};
				List<ReflectionInheritEntryData>.Enumerator enumerator = Sources.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00c7:
						int num = 1;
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
								goto end_IL_0080;
							}
							ReflectionInheritEntryData current = enumerator.Current;
							reflectionInheritSessionData.Sources.Add(((ReflectionInheritEntryData)(current)).Clone());
							goto IL_00c7;
							continue;
							end_IL_0080:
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
				switch (0)
				{
				default:
				{
					List<ReflectionInheritBagData>.Enumerator enumerator2 = Bags.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator2.MoveNext())
									{
										num = 0;
										continue;
									}
									return reflectionInheritSessionData;
								}
								break;
							}
							ReflectionInheritBagData current2 = enumerator2.Current;
							reflectionInheritSessionData.Bags.Add(((ReflectionInheritBagData)(current2)).Clone());
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}
	}
}
