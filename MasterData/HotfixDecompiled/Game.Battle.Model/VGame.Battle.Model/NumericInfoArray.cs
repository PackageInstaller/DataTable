namespace VGame.Battle.Model
{
	public readonly struct NumericInfoArray(NumericInfo[] array)
	{
		public struct Enumerator(NumericInfo[] arr)
		{
			private readonly NumericInfo[] array = arr;

			private int index = -1;

			public NumericInfo Current => array[index];

			public bool MoveNext()
			{
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							num = (((index += 1) < array.Length) ? 2 : 1);
							continue;
						case 3:
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						case 1:
							return (byte)(0) != 0;
						}
						if (array[index] == null)
						{
							break;
						}
						num = 3;
					}
				}
			}
		}

		private readonly NumericInfo[] arr = array;

		public NumericInfo this[int index] => arr[index];

		public int Length => arr.Length;

		public Enumerator GetEnumerator()
		{
			return new Enumerator(arr);
		}

		public void Set(int index, NumericInfo value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				arr[index] = value;
				return;
			}
			TraceRt.E1((415596429), (index));
			goto IL_0018;
		}

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					arr[num2] = null;
					num2 += 1;
					goto IL_0030;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0030;
				case 2:
					{
						if (num2 < arr.Length)
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_0030:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((62682923));
			goto IL_0038;
		}
	}
}
