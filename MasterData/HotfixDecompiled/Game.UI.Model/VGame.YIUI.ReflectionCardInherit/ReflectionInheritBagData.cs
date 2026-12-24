namespace VGame.YIUI.ReflectionCardInherit
{
	public sealed class ReflectionInheritBagData
	{
		public int BagID;

		public string Name;

		public bool Unlocked;

		public bool IsPrivilegeBag;

		public List<ReflectionInheritEntryData> Slots = new List<ReflectionInheritEntryData>();

		public List<ReflectionInheritEntryData> Discard = new List<ReflectionInheritEntryData>();

		public ReflectionInheritBagData Clone()
		{
			switch (0)
			{
			default:
			{
				ReflectionInheritBagData reflectionInheritBagData = new ReflectionInheritBagData
				{
					BagID = BagID,
					Name = Name,
					Unlocked = Unlocked,
					IsPrivilegeBag = IsPrivilegeBag
				};
				List<ReflectionInheritEntryData>.Enumerator enumerator = Slots.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0099:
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
								goto end_IL_0068;
							}
							ReflectionInheritEntryData current = enumerator.Current;
							reflectionInheritBagData.Slots.Add(((ReflectionInheritEntryData)(current)).Clone());
							goto IL_0099;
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
				switch (0)
				{
				default:
					enumerator = Discard.GetEnumerator();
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
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return reflectionInheritBagData;
								}
								break;
							}
							ReflectionInheritEntryData current2 = enumerator.Current;
							reflectionInheritBagData.Discard.Add(((ReflectionInheritEntryData)(current2)).Clone());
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
		}
	}
}
