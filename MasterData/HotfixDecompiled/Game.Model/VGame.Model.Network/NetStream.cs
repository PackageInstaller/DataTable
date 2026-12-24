namespace VGame.Model.Network
{
	public class NetStream : MemoryStream
	{
		public int BytesAvailable => (int)(Length - Position);

		public NetStream()
		{
		}

		public NetStream(int capacity)
			: base(capacity)
		{
		}

		public NetStream(byte[] buffer)
			: base(buffer)
		{
		}

		public void Reset()
		{
			Position = 0;
			SetLength(0);
		}

		public void PositionToZero(int PosMaxOffset = 0)
		{
			int num = 2;
			int num2 = default;
			long position = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Position = 0;
					SetLength(ExprUtility.Multiply((-1691519837), (0)));
					return;
				case 3:
					num2 = (int)(Length - position);
					num = ((num2 == 0) ? 1 : 0);
					continue;
				case 0:
					if (position < PosMaxOffset)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
				{
					byte[] buffer = GetBuffer();
					Buffer.BlockCopy(buffer, (int)position, buffer, 0, num2);
					Position = 0;
					SetLength(num2);
					return;
				}
				}
				position = Position;
				if (position == 0L)
				{
					return;
				}
				num = 3;
			}
		}
	}
}
