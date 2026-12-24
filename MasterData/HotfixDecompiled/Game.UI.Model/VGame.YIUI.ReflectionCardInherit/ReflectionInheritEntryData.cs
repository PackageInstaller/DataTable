namespace VGame.YIUI.ReflectionCardInherit
{
	public sealed class ReflectionInheritEntryData
	{
		public string EntryID;

		public ReflectionInheritArea Area;

		public int BagID = -1;

		public int SlotIndex = -1;

		public bool Locked;

		public ReflectionInheritCardData Card;

		public ReflectionInheritEntryData Clone()
		{
			int num = 0;
			ReflectionInheritEntryData reflectionInheritEntryData4 = default;
			ReflectionInheritEntryData reflectionInheritEntryData6 = default;
			ReflectionInheritCardData reflectionInheritCardData = default;
			ReflectionInheritEntryData reflectionInheritEntryData = default;
			ReflectionInheritEntryData reflectionInheritEntryData2 = default;
			object card = default;
			while (true)
			{
				ReflectionInheritEntryData reflectionInheritEntryData3;
				ReflectionInheritEntryData reflectionInheritEntryData5;
				object obj;
				switch (num)
				{
				case 2:
					reflectionInheritEntryData3 = reflectionInheritEntryData4;
					reflectionInheritEntryData5 = reflectionInheritEntryData6;
					obj = null;
					goto IL_0069;
				case 3:
					reflectionInheritEntryData3 = reflectionInheritEntryData4;
					reflectionInheritEntryData5 = reflectionInheritEntryData6;
					obj = ((ReflectionInheritCardData)(reflectionInheritCardData)).Clone();
					goto IL_0069;
				case 1:
					{
						ReflectionInheritEntryData result = reflectionInheritEntryData;
						reflectionInheritEntryData2.Card = (ReflectionInheritCardData)card;
						return result;
					}
					IL_0069:
					card = obj;
					reflectionInheritEntryData2 = reflectionInheritEntryData5;
					reflectionInheritEntryData = reflectionInheritEntryData3;
					num = 1;
					continue;
				}
				ReflectionInheritEntryData reflectionInheritEntryData7 = (ReflectionInheritEntryData)MemberwiseClone();
				ReflectionInheritCardData card2 = Card;
				if (card2 == null)
				{
					reflectionInheritCardData = card2;
					reflectionInheritEntryData6 = reflectionInheritEntryData7;
					reflectionInheritEntryData4 = reflectionInheritEntryData7;
					num = 2;
				}
				else
				{
					reflectionInheritCardData = card2;
					reflectionInheritEntryData6 = reflectionInheritEntryData7;
					reflectionInheritEntryData4 = reflectionInheritEntryData7;
					num = 3;
				}
			}
		}
	}
}
