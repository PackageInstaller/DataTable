namespace VGame.Battle.Model
{
	public class VKeyArgPool
	{
		public static VKeyArgPool Instance = new VKeyArgPool();

		private List<int[]> m_args1Pool = new List<int[]>();

		private List<int[]> m_args2Pool = new List<int[]>();

		private List<int[]> m_args3Pool = new List<int[]>();

		private List<int[]> m_args4Pool = new List<int[]>();

		private List<int[]> m_args5Pool = new List<int[]>();

		private List<int[]> m_args6Pool = new List<int[]>();

		private object[] m_arrCount2Pool = new object[6];

		public VKeyArgPool()
		{
			m_arrCount2Pool[ExprUtility.Multiply((-1691519837), (0))] = m_args1Pool;
			m_arrCount2Pool[1] = m_args2Pool;
			m_arrCount2Pool[2] = m_args3Pool;
			m_arrCount2Pool[3] = m_args4Pool;
			m_arrCount2Pool[4] = m_args5Pool;
			m_arrCount2Pool[5] = m_args6Pool;
		}

		public int[] GetArgsClone(int[] args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_00c8;
			IL_00c8:
			num = 0;
			goto IL_000b;
			IL_000b:
			int[] array = default;
			IList<int[]> list = default;
			int num3 = default;
			IList<int[]> list3 = default;
			while (true)
			{
				IList<int[]> list2;
				int num2;
				switch (num)
				{
				case 8:
					array = list[0];
					list2 = list;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						list3 = list2;
						num = 2;
						continue;
					}
					goto IL_01c1;
				case 5:
					args.CopyTo(array, 0);
					goto IL_01cf;
				case 2:
					list2 = list3;
					num2 = num3;
					TraceRt.WS((36313248));
					goto IL_01c1;
				case 1:
					if (args.Length >= (1))
					{
						num = 7;
						continue;
					}
					goto IL_01cf;
				case 0:
					array = null;
					if (args != null)
					{
						num = 1;
						continue;
					}
					goto IL_01cf;
				case 6:
					list3.RemoveAt(num3);
					goto IL_01a8;
				case 7:
					if (args.Length <= m_arrCount2Pool.Length)
					{
						num = 4;
						continue;
					}
					goto IL_01cf;
				case 4:
					list = m_arrCount2Pool[ExprUtility.Subtract((args.Length), (ExprUtility.Xor((-2097817526), (-2097817525))))] as IList<int[]>;
					num = ((list.Count > 0) ? 8 : 3);
					continue;
				case 3:
					{
						array = new int[args.Length];
						goto IL_01a8;
					}
					IL_01cf:
					return array;
					IL_01a8:
					num = 5;
					continue;
					IL_01c1:
					num3 = num2;
					list3 = list2;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1022524651), (146117754))));
			goto IL_00c8;
		}

		public int[] GetArgs(int len)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_010c;
			IL_010c:
			num = 0;
			goto IL_000b;
			IL_000b:
			IList<int[]> list2 = default;
			int num2 = default;
			int[] result = default;
			IList<int[]> list = default;
			while (true)
			{
				IList<int[]> list3;
				int num3;
				switch (num)
				{
				case 4:
					list3 = list2;
					num3 = num2;
					TraceRt.WS((ExprUtility.Xor((-788350944), (-802842425))));
					goto IL_0168;
				case 0:
					result = null;
					if (len >= (1))
					{
						num = 2;
						continue;
					}
					goto IL_0176;
				case 1:
					result = list[ExprUtility.Multiply((-1691519837), (0))];
					list3 = list;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						list2 = list3;
						num = 4;
						continue;
					}
					goto IL_0168;
				case 7:
					list2.RemoveAt(num2);
					goto IL_0176;
				case 3:
					list = m_arrCount2Pool[len - (1)] as IList<int[]>;
					num = ((list.Count > 0) ? 1 : 6);
					continue;
				case 2:
					if (len <= m_arrCount2Pool.Length)
					{
						num = 3;
						continue;
					}
					goto IL_0176;
				case 6:
					{
						result = new int[len];
						goto IL_0176;
					}
					IL_0168:
					num2 = num3;
					list2 = list3;
					num = 7;
					continue;
					IL_0176:
					return result;
				}
				break;
			}
			TraceRt.E1((129906665), (len));
			goto IL_010c;
		}

		public void ReturnArgs(int[] args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0071;
			IL_0071:
			num = 4;
			goto IL_000b;
			IL_000b:
			int[] array2 = default;
			IList<int[]> list = default;
			int num2 = default;
			while (true)
			{
				object obj;
				int[] array;
				switch (num)
				{
				case 2:
					obj = m_arrCount2Pool[args.Length - (1)] as IList<int[]>;
					array = args;
					if (TraceRt.On)
					{
						array2 = array;
						list = (IList<int[]>)obj;
						num = 9;
						continue;
					}
					goto IL_017a;
				case 4:
					if (args != null)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					if (args.Length >= (1))
					{
						num = 7;
						continue;
					}
					return;
				case 9:
					obj = list;
					array = array2;
					TraceRt.WS((316542803));
					goto IL_017a;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fc;
				case 3:
					list.Add(array2);
					return;
				case 1:
					args[num2] = 0;
					num2 += 1;
					goto IL_00fc;
				case 8:
					num = ((num2 < args.Length) ? 1 : 2);
					continue;
				case 7:
					{
						if (args.Length <= m_arrCount2Pool.Length)
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_017a:
					array2 = array;
					list = (IList<int[]>)obj;
					num = 3;
					continue;
					IL_00fc:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((356420497));
			goto IL_0071;
		}
	}
}
