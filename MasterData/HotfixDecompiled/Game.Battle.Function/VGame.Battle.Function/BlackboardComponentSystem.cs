namespace VGame.Battle.Function
{
	[FriendOf(typeof(BlackboardComponent))]
	public static class BlackboardComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_BlackboardComponent_ResetSystem : ResetSystem<BlackboardComponent>
		{
			protected override void Reset(BlackboardComponent self)
			{
				BlackboardComponentSystem.Reset((BlackboardComponent)(self));
			}
		}

		[EntitySystem]
		private static void Reset(this BlackboardComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_00a8;
			IL_00a8:
			num = 1;
			goto IL_000b;
			IL_000b:
			Dictionary<string, TSVector> dictionary4 = default;
			Dictionary<string, FP> dictionary2 = default;
			Dictionary<string, object> dictionary6 = default;
			Dictionary<string, List<FP>> dictionary = default;
			while (true)
			{
				Dictionary<string, TSVector> dictionary3;
				Dictionary<string, FP> dictionary7;
				Dictionary<string, object> dictionary5;
				Dictionary<string, List<FP>> dictionary8;
				switch (num)
				{
				case 6:
					dictionary3 = dictionary4;
					TraceRt.WS((93517634));
					goto IL_014e;
				case 1:
					dictionary7 = self.FPValues;
					if (TraceRt.On)
					{
						dictionary2 = dictionary7;
						num = 3;
						continue;
					}
					goto IL_0136;
				case 4:
					dictionary4.Clear();
					dictionary5 = self.ObjectValues;
					if (TraceRt.On)
					{
						dictionary6 = dictionary5;
						num = 2;
						continue;
					}
					goto IL_0166;
				case 5:
					dictionary8 = dictionary;
					TraceRt.WS((1438024975 ^ 0x46A14E83));
					goto IL_017f;
				case 8:
					dictionary6.Clear();
					dictionary8 = self.ListFPValues;
					if (TraceRt.On)
					{
						dictionary = dictionary8;
						num = 5;
						continue;
					}
					goto IL_017f;
				case 3:
					dictionary7 = dictionary2;
					TraceRt.WS((508855891));
					goto IL_0136;
				case 2:
					dictionary5 = dictionary6;
					TraceRt.WS((225190349));
					goto IL_0166;
				case 7:
					dictionary2.Clear();
					dictionary3 = self.VectorValues;
					if (TraceRt.On)
					{
						dictionary4 = dictionary3;
						num = 6;
						continue;
					}
					goto IL_014e;
				case 0:
					{
						dictionary.Clear();
						return;
					}
					IL_014e:
					dictionary4 = dictionary3;
					num = 4;
					continue;
					IL_0136:
					dictionary2 = dictionary7;
					num = 7;
					continue;
					IL_017f:
					dictionary = dictionary8;
					num = 0;
					continue;
					IL_0166:
					dictionary6 = dictionary5;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((305696640));
			goto IL_00a8;
		}

		public static void SetInt(this BlackboardComponent self, string key, int value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 0;
			goto IL_0008;
			IL_0008:
			FP fP = default;
			object obj = default;
			Dictionary<string, FP> dictionary = default;
			while (true)
			{
				Dictionary<string, FP> dictionary2;
				object obj2;
				FP fP2;
				switch (num)
				{
				case 0:
					dictionary2 = self.FPValues;
					obj2 = key;
					fP2 = (value);
					if (TraceRt.On)
					{
						fP = fP2;
						obj = obj2;
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_0086;
				case 3:
					dictionary2 = dictionary;
					obj2 = obj;
					fP2 = fP;
					TraceRt.WS((466505451));
					goto IL_0086;
				case 2:
					{
						dictionary[(string)obj] = fP;
						return;
					}
					IL_0086:
					fP = fP2;
					obj = obj2;
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((447401179), (value));
			goto IL_003b;
		}

		public unsafe static int GetInt(this BlackboardComponent self, string key)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)(ZString.Format((string)("key不存在: {0}"), (string)(key))));
					return -1;
				default:
					num = (self.FPValues.ContainsKey(key) ? 0 : 2);
					break;
				case 0:
				{
					FP fP = self.FPValues[key];
					return ((FP*)((nint)(&fP)))->AsInt();
				}
				}
			}
		}

		public static bool HasInt(this BlackboardComponent self, string key)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = (self.FPValues.ContainsKey(key) ? 0 : 2);
			}
		}

		public static void SetFP(this BlackboardComponent self, string key, FP value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_008c;
			IL_008c:
			num = 2;
			goto IL_0008;
			IL_0008:
			FP fP = default;
			object obj = default;
			Dictionary<string, FP> dictionary = default;
			while (true)
			{
				Dictionary<string, FP> dictionary2;
				object obj2;
				FP fP2;
				switch (num)
				{
				case 2:
					dictionary2 = self.FPValues;
					obj2 = key;
					fP2 = value;
					if (TraceRt.On)
					{
						fP = fP2;
						obj = obj2;
						dictionary = dictionary2;
						num = 3;
						continue;
					}
					goto IL_00a5;
				case 3:
					dictionary2 = dictionary;
					obj2 = obj;
					fP2 = fP;
					TraceRt.WS((58525909));
					goto IL_00a5;
				case 0:
					{
						dictionary[(string)obj] = fP;
						return;
					}
					IL_00a5:
					fP = fP2;
					obj = obj2;
					dictionary = dictionary2;
					num = 0;
					continue;
				}
				break;
			}
			int num2 = 134727294;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_008c;
		}

		public static FP GetFP(this BlackboardComponent self, string key)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)(ZString.Format((string)("key不存在: {0}"), (string)(key))));
					return (-1);
				default:
					num = ((!self.FPValues.ContainsKey(key)) ? 2 : 1);
					break;
				case 1:
					return self.FPValues[key];
				}
			}
		}

		public static bool HasFP(this BlackboardComponent self, string key)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				}
				num = ((!self.FPValues.ContainsKey(key)) ? 1 : 0);
			}
		}

		public static void SetVector(this BlackboardComponent self, string key, TSVector value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			Dictionary<string, TSVector> dictionary = default;
			object obj = default;
			TSVector tSVector = default;
			while (true)
			{
				Dictionary<string, TSVector> dictionary2;
				object obj2;
				TSVector tSVector2;
				switch (num)
				{
				case 2:
					dictionary2 = dictionary;
					obj2 = obj;
					tSVector2 = tSVector;
					TraceRt.WS((82465136));
					goto IL_0081;
				case 1:
					dictionary2 = self.VectorValues;
					obj2 = key;
					tSVector2 = value;
					if (TraceRt.On)
					{
						tSVector = tSVector2;
						obj = obj2;
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_0081;
				case 3:
					{
						dictionary[(string)obj] = tSVector;
						return;
					}
					IL_0081:
					tSVector = tSVector2;
					obj = obj2;
					dictionary = dictionary2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((120440295));
			goto IL_0020;
		}

		public static TSVector GetVector(this BlackboardComponent self, string key)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (self.VectorValues.ContainsKey(key) ? 0 : 2);
					break;
				case 2:
					Log.Error((string)(ZString.Format((string)("key不存在: {0}"), (string)(key))));
					return TSVector.zero;
				case 0:
					return self.VectorValues[key];
				}
			}
		}

		public static bool HasVector(this BlackboardComponent self, string key)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((!self.VectorValues.ContainsKey(key)) ? 0 : 2);
			}
		}

		public static void SetObject(this BlackboardComponent self, string key, object value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			Dictionary<string, object> dictionary = default;
			object obj = default;
			object obj2 = default;
			while (true)
			{
				Dictionary<string, object> dictionary2;
				object obj3;
				object obj4;
				switch (num)
				{
				case 1:
					dictionary2 = dictionary;
					obj3 = obj;
					obj4 = obj2;
					TraceRt.WS((ExprUtility.Xor((1359178431), (1154176291))));
					goto IL_008d;
				case 3:
					dictionary2 = self.ObjectValues;
					obj3 = key;
					obj4 = value;
					if (TraceRt.On)
					{
						obj2 = obj4;
						obj = obj3;
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_008d;
				case 2:
					{
						dictionary[(string)obj] = obj2;
						return;
					}
					IL_008d:
					obj2 = obj4;
					obj = obj3;
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((503818194));
			goto IL_0020;
		}

		public static object GetObject(this BlackboardComponent self, string key)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!self.ObjectValues.ContainsKey(key)) ? 2 : 1);
					break;
				case 2:
					Log.Error((string)(ZString.Format((string)("key不存在: {0}"), (string)(key))));
					return -1;
				case 1:
					return self.ObjectValues[key];
				}
			}
		}

		public static void Init(this BlackboardComponent self, IEnumerable<BParam> bParams)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				using IEnumerator<BParam> enumerator = bParams.GetEnumerator();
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
							return;
						}
						break;
					}
					string.IsNullOrEmpty(((BParam)(enumerator.Current)).Name);
				}
			}
			}
			TraceRt.E0((177866590));
			goto IL_0038;
		}

		public static void Clear(this BlackboardComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_003e;
			IL_003e:
			num = 5;
			goto IL_000b;
			IL_000b:
			Dictionary<string, object> dictionary3 = default;
			Dictionary<string, TSVector> dictionary = default;
			while (true)
			{
				Dictionary<string, object> dictionary2;
				Dictionary<string, TSVector> dictionary4;
				switch (num)
				{
				case 5:
					dictionary2 = self.ObjectValues;
					if (TraceRt.On)
					{
						dictionary3 = dictionary2;
						num = 4;
						continue;
					}
					goto IL_00bf;
				case 3:
					dictionary3.Clear();
					dictionary4 = self.VectorValues;
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						num = 0;
						continue;
					}
					goto IL_00d7;
				case 0:
					dictionary4 = dictionary;
					TraceRt.WS((162727401));
					goto IL_00d7;
				case 4:
					dictionary2 = dictionary3;
					TraceRt.WS((362192472));
					goto IL_00bf;
				case 2:
					{
						dictionary.Clear();
						return;
					}
					IL_00bf:
					dictionary3 = dictionary2;
					num = 3;
					continue;
					IL_00d7:
					dictionary = dictionary4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((109977314));
			goto IL_003e;
		}
	}
}
