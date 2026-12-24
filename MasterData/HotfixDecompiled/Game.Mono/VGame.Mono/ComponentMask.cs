namespace VGame.Mono
{
	[Serializable]
	public struct ComponentMask
	{
		[SerializeField]
		private ulong _mask0;

		[SerializeField]
		private ulong _mask1;

		public bool IsVaild()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return _mask1 > (ulong)(0);
				case 0:
					return (byte)(1) != 0;
				}
				num = ((_mask0 == 0L) ? 1 : 0);
			}
		}

		public ulong GetMask(int offset)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return _mask0;
				case 0:
					return _mask1;
				}
				num = ((offset >= 64) ? 0 : 2);
			}
		}

		public void OrOperation(int offset)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((offset < 64) ? 2 : 0);
					break;
				case 2:
					_mask0 |= (ulong)((long)ExprUtility.Xor((-2097817526), (-2097817525)) << (offset & (63)));
					return;
				case 0:
					_mask1 |= (ulong)((long)(1) << ExprUtility.And((offset - 64), (ExprUtility.Add((575908696), (-575908633)))));
					return;
				}
			}
		}

		public override bool Equals(object obj)
		{
			return (this) == ((ComponentMask)obj);
		}

		public static bool operator ==(ComponentMask x, ComponentMask y)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return x._mask1 == y._mask1;
				case 2:
					return (byte)(0) != 0;
				}
				num = ((x._mask0 == y._mask0) ? 1 : 2);
			}
		}

		public static bool operator !=(ComponentMask x, ComponentMask y)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((x._mask1 == y._mask1) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return (byte)(1) != 0;
				}
				num = ((x._mask0 != y._mask0) ? 1 : 0);
			}
		}

		public override int GetHashCode()
		{
			int num = (int)(_mask0 | (_mask0 >> 32));
			int num2 = (int)(_mask1 | (_mask1 >> 32));
			return num | num2;
		}

		public void Serialize(BinaryWriter writer)
		{
			writer.Write(_mask0);
			writer.Write(_mask1);
		}

		public void Deserialize(FastBinaryReader reader)
		{
			_mask0 = (ulong)((FastBinaryReader)(reader)).ReadLong();
			_mask1 = (ulong)((FastBinaryReader)(reader)).ReadLong();
		}
	}
}
