namespace VGame.Battle.Model
{
	public class CharacterTotalData
	{
		public FP maxTurnDamage;

		public FP resetGuild;

		public FP totalDamage;

		public FP sufferre;

		public int breakTime;

		public FP heal;

		public Dictionary<int, int> skillUseTime = new Dictionary<int, int>();

		public List<Vector2_Int> skillAchievementList = new List<Vector2_Int>();

		public CharacterTotalData Clone()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_004e;
			IL_004e:
			num = 5;
			goto IL_000b;
			IL_000b:
			CharacterTotalData characterTotalData4 = default;
			CharacterTotalData characterTotalData6 = default;
			Dictionary<int, int> dictionary2 = default;
			List<Vector2_Int> list = default;
			CharacterTotalData characterTotalData2 = default;
			CharacterTotalData characterTotalData = default;
			while (true)
			{
				CharacterTotalData characterTotalData7;
				CharacterTotalData characterTotalData8;
				List<Vector2_Int> list2;
				CharacterTotalData characterTotalData3;
				CharacterTotalData characterTotalData5;
				Dictionary<int, int> dictionary;
				switch (num)
				{
				case 4:
					characterTotalData7 = characterTotalData4;
					characterTotalData6.skillUseTime = dictionary2;
					characterTotalData8 = characterTotalData7;
					list2 = new List<Vector2_Int>(skillAchievementList);
					if (TraceRt.On)
					{
						list = list2;
						characterTotalData2 = characterTotalData8;
						characterTotalData = characterTotalData7;
						num = 3;
						continue;
					}
					goto IL_0108;
				case 5:
					characterTotalData3 = (CharacterTotalData)MemberwiseClone();
					characterTotalData5 = characterTotalData3;
					dictionary = new Dictionary<int, int>(skillUseTime);
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						characterTotalData6 = characterTotalData5;
						characterTotalData4 = characterTotalData3;
						num = 1;
						continue;
					}
					goto IL_00e9;
				case 3:
					characterTotalData7 = characterTotalData;
					characterTotalData8 = characterTotalData2;
					list2 = list;
					TraceRt.WO((list2), (444398813));
					goto IL_0108;
				case 1:
					characterTotalData3 = characterTotalData4;
					characterTotalData5 = characterTotalData6;
					dictionary = dictionary2;
					TraceRt.WO((dictionary), (86965989));
					goto IL_00e9;
				case 0:
					{
						CharacterTotalData result = characterTotalData;
						characterTotalData2.skillAchievementList = list;
						return result;
					}
					IL_0108:
					list = list2;
					characterTotalData2 = characterTotalData8;
					characterTotalData = characterTotalData7;
					num = 0;
					continue;
					IL_00e9:
					dictionary2 = dictionary;
					characterTotalData6 = characterTotalData5;
					characterTotalData4 = characterTotalData3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1627485360), (1838880807))));
			goto IL_004e;
		}
	}
}
