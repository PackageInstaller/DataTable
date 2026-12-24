namespace VGame.Battle.Model
{
	public sealed class BattleResSink
	{
		public readonly List<int> ProcessIds = new List<int>();

		public readonly List<int> RealCharacterIdList = new List<int>();

		public readonly List<int> SkillOwners = new List<int>();

		public readonly List<List<int>> SkillGroups = new List<List<int>>();

		public readonly List<int> SkillList = new List<int>();

		public readonly Dictionary<string, int> SkillCopies = new Dictionary<string, int>();

		public readonly List<FSMLoadingData> FsmList = new List<FSMLoadingData>();

		public readonly Dictionary<string, FSMLoadingData> FsmByPath = new Dictionary<string, FSMLoadingData>();

		public readonly List<string> RmPaths = new List<string>();

		public readonly Dictionary<string, RMDependency> RmByPath = new Dictionary<string, RMDependency>();

		public readonly List<string> AnimBlends = new List<string>();

		public readonly List<string> AnimMetas = new List<string>();

		public readonly List<string> EffectJsons = new List<string>();

		public readonly HashSet<string> ConfigPaths = new HashSet<string>();

		public readonly HashSet<string> ListRes = new HashSet<string>();

		public readonly HashSet<string> ListDependencyRes = new HashSet<string>();

		public readonly HashSet<string> Cutscenes = new HashSet<string>();

		public readonly List<RMDependency> Dependencies = new List<RMDependency>();

		public readonly List<string> HurtEffects = new List<string>();

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000b;
			}
			goto IL_02b5;
			IL_02b5:
			num = 6;
			goto IL_000b;
			IL_000b:
			List<int> list13 = default;
			List<int> list7 = default;
			List<string> list21 = default;
			List<string> list16 = default;
			List<string> list18 = default;
			Dictionary<string, RMDependency> dictionary4 = default;
			List<string> list = default;
			HashSet<string> hashSet = default;
			List<FSMLoadingData> list11 = default;
			List<int> list9 = default;
			Dictionary<string, int> dictionary = default;
			List<RMDependency> list19 = default;
			Dictionary<string, FSMLoadingData> dictionary6 = default;
			List<string> list14 = default;
			HashSet<string> hashSet8 = default;
			HashSet<string> hashSet5 = default;
			List<int> list5 = default;
			HashSet<string> hashSet3 = default;
			List<List<int>> list3 = default;
			while (true)
			{
				List<int> list6;
				List<string> list22;
				List<string> list17;
				List<string> list20;
				List<string> list15;
				HashSet<string> hashSet6;
				List<FSMLoadingData> list10;
				Dictionary<string, int> dictionary2;
				List<RMDependency> list24;
				List<string> list23;
				HashSet<string> hashSet7;
				List<int> list12;
				List<int> list8;
				Dictionary<string, RMDependency> dictionary3;
				Dictionary<string, FSMLoadingData> dictionary5;
				HashSet<string> hashSet4;
				List<int> list4;
				HashSet<string> hashSet2;
				List<List<int>> list2;
				switch (num)
				{
				case 12:
					list13.Clear();
					list6 = RealCharacterIdList;
					if (TraceRt.On)
					{
						list7 = list6;
						num = 8;
						continue;
					}
					goto IL_0534;
				case 7:
					list21.Clear();
					list22 = AnimMetas;
					if (TraceRt.On)
					{
						list16 = list22;
						num = 3;
						continue;
					}
					goto IL_0635;
				case 21:
					list17 = list18;
					TraceRt.WS((100595729));
					goto IL_064f;
				case 14:
					dictionary4.Clear();
					list20 = AnimBlends;
					if (TraceRt.On)
					{
						list21 = list20;
						num = 29;
						continue;
					}
					goto IL_061b;
				case 38:
					list15 = list;
					TraceRt.WS((149486170));
					goto IL_06eb;
				case 33:
					hashSet6 = hashSet;
					TraceRt.WS((ExprUtility.Add((659084759), (-519665379))));
					goto IL_0669;
				case 37:
					list10 = list11;
					TraceRt.WS((125969772));
					goto IL_05b3;
				case 8:
					list6 = list7;
					TraceRt.WS((350298865));
					goto IL_0534;
				case 28:
					list9.Clear();
					dictionary2 = SkillCopies;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 16;
						continue;
					}
					goto IL_0599;
				case 2:
					list24 = list19;
					TraceRt.WS((363275467));
					goto IL_06d1;
				case 31:
					dictionary6.Clear();
					list23 = RmPaths;
					if (TraceRt.On)
					{
						list14 = list23;
						num = 32;
						continue;
					}
					goto IL_05e7;
				case 19:
					list18.Clear();
					hashSet6 = ConfigPaths;
					if (TraceRt.On)
					{
						hashSet = hashSet6;
						num = 33;
						continue;
					}
					goto IL_0669;
				case 29:
					list20 = list21;
					TraceRt.WS((ExprUtility.Multiply((-1130555627), (103995375))));
					goto IL_061b;
				case 10:
					((HashSet<string>)(hashSet8)).Clear();
					list24 = Dependencies;
					if (TraceRt.On)
					{
						list19 = list24;
						num = 2;
						continue;
					}
					goto IL_06d1;
				case 27:
					dictionary.Clear();
					list10 = FsmList;
					if (TraceRt.On)
					{
						list11 = list10;
						num = 37;
						continue;
					}
					goto IL_05b3;
				case 32:
					list23 = list14;
					TraceRt.WS((177280301));
					goto IL_05e7;
				case 36:
					((HashSet<string>)(hashSet5)).Clear();
					hashSet7 = Cutscenes;
					if (TraceRt.On)
					{
						hashSet8 = hashSet7;
						num = 22;
						continue;
					}
					goto IL_06b7;
				case 25:
					list12 = list13;
					TraceRt.WS((392830218));
					goto IL_051c;
				case 39:
					list8 = list9;
					TraceRt.WS((182373166));
					goto IL_057f;
				case 3:
					list22 = list16;
					TraceRt.WS((424760504));
					goto IL_0635;
				case 15:
					dictionary3 = dictionary4;
					TraceRt.WS((495730663));
					goto IL_0601;
				case 24:
					dictionary5 = dictionary6;
					TraceRt.WS((57180257));
					goto IL_05cd;
				case 22:
					hashSet7 = hashSet8;
					TraceRt.WS((63376605));
					goto IL_06b7;
				case 20:
					list11.Clear();
					dictionary5 = FsmByPath;
					if (TraceRt.On)
					{
						dictionary6 = dictionary5;
						num = 24;
						continue;
					}
					goto IL_05cd;
				case 0:
					list19.Clear();
					list15 = HurtEffects;
					if (TraceRt.On)
					{
						list = list15;
						num = 38;
						continue;
					}
					goto IL_06eb;
				case 1:
					list16.Clear();
					list17 = EffectJsons;
					if (TraceRt.On)
					{
						list18 = list17;
						num = 21;
						continue;
					}
					goto IL_064f;
				case 34:
					hashSet4 = hashSet5;
					TraceRt.WS((110085018));
					goto IL_069d;
				case 5:
					list7.Clear();
					list4 = SkillOwners;
					if (TraceRt.On)
					{
						list5 = list4;
						num = 13;
						continue;
					}
					goto IL_054c;
				case 35:
					list14.Clear();
					dictionary3 = RmByPath;
					if (TraceRt.On)
					{
						dictionary4 = dictionary3;
						num = 15;
						continue;
					}
					goto IL_0601;
				case 4:
					((HashSet<string>)(hashSet3)).Clear();
					hashSet4 = ListDependencyRes;
					if (TraceRt.On)
					{
						hashSet5 = hashSet4;
						num = 34;
						continue;
					}
					goto IL_069d;
				case 16:
					dictionary2 = dictionary;
					TraceRt.WS((417472024));
					goto IL_0599;
				case 6:
					list12 = ProcessIds;
					if (TraceRt.On)
					{
						list13 = list12;
						num = 25;
						continue;
					}
					goto IL_051c;
				case 11:
					hashSet2 = hashSet3;
					TraceRt.WS((36074343));
					goto IL_0683;
				case 30:
					list3.Clear();
					list8 = SkillList;
					if (TraceRt.On)
					{
						list9 = list8;
						num = 39;
						continue;
					}
					goto IL_057f;
				case 18:
					list5.Clear();
					list2 = SkillGroups;
					if (TraceRt.On)
					{
						list3 = list2;
						num = 23;
						continue;
					}
					goto IL_0565;
				case 13:
					list4 = list5;
					TraceRt.WS((532000408));
					goto IL_054c;
				case 26:
					((HashSet<string>)(hashSet)).Clear();
					hashSet2 = ListRes;
					if (TraceRt.On)
					{
						hashSet3 = hashSet2;
						num = 11;
						continue;
					}
					goto IL_0683;
				case 23:
					list2 = list3;
					TraceRt.WS((ExprUtility.Xor((2031567256), (1665745639))));
					goto IL_0565;
				case 9:
					{
						list.Clear();
						return;
					}
					IL_0599:
					dictionary = dictionary2;
					num = 27;
					continue;
					IL_0565:
					list3 = list2;
					num = 30;
					continue;
					IL_0683:
					hashSet3 = hashSet2;
					num = 4;
					continue;
					IL_05b3:
					list11 = list10;
					num = 20;
					continue;
					IL_0669:
					hashSet = hashSet6;
					num = 26;
					continue;
					IL_054c:
					list5 = list4;
					num = 18;
					continue;
					IL_069d:
					hashSet5 = hashSet4;
					num = 36;
					continue;
					IL_06eb:
					list = list15;
					num = 9;
					continue;
					IL_05cd:
					dictionary6 = dictionary5;
					num = 31;
					continue;
					IL_0601:
					dictionary4 = dictionary3;
					num = 14;
					continue;
					IL_057f:
					list9 = list8;
					num = 28;
					continue;
					IL_051c:
					list13 = list12;
					num = 12;
					continue;
					IL_061b:
					list21 = list20;
					num = 7;
					continue;
					IL_06b7:
					hashSet8 = hashSet7;
					num = 10;
					continue;
					IL_064f:
					list18 = list17;
					num = 19;
					continue;
					IL_0534:
					list7 = list6;
					num = 5;
					continue;
					IL_05e7:
					list14 = list23;
					num = 35;
					continue;
					IL_06d1:
					list19 = list24;
					num = 0;
					continue;
					IL_0635:
					list16 = list22;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1330084687), (-1126116227))));
			goto IL_02b5;
		}
	}
}
