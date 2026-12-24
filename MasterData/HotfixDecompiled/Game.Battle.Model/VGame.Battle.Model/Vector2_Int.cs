namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public struct Vector2_Int(int x, int y) : IMemoryPackable<Vector2_Int>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class Vector2_IntFormatter : MemoryPackFormatter<Vector2_Int>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Vector2_Int value)
			{
				Vector2_Int.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Vector2_Int value)
			{
				Vector2_Int.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("x")]
		[MemoryPackOrder(1)]
		public int x = x;

		[fsSerializeAs("y")]
		[MemoryPackOrder(2)]
		public int y = y;

		public static readonly Vector2_Int zero;

		public static readonly Vector2_Int one;

		public static bool operator ==(Vector2_Int lhs, Vector2_Int rhs)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return lhs.y == rhs.y;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((lhs.x != rhs.x) ? 1 : 0);
			}
		}

		public static Vector2_Int operator +(Vector2_Int lhs, Vector2_Int rhs)
		{
			return new Vector2_Int(lhs.x + rhs.x, lhs.y + rhs.y);
		}

		public static bool operator !=(Vector2_Int lhs, Vector2_Int rhs)
		{
			return ((lhs) == (rhs) ? 1 : 0) == 0;
		}

		public override string ToString()
		{
			return ZString.Format((string)("({0}, {1})"), (x), (y));
		}

		static Vector2_Int()
		{
			zero = new Vector2_Int(ExprUtility.Multiply((-1691519837), (0)), 0);
			one = new Vector2_Int(1, 1);
			Vector2_Int.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2490_default;
			__obf_state_2490_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Vector2_Int>())
				{
					goto __obf_state_2490_0;
				}
				goto IL_002c;
			__obf_state_2490_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Vector2_Int[]>())
				{
					goto __obf_state_2490_1;
				}
				return;
			__obf_state_2490_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Vector2_Int[]>)(new ArrayFormatter<Vector2_Int>()));
				return;
			__obf_state_2490_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Vector2_Int>)(new Vector2_IntFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_2490_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Vector2_Int value) where TBufferWriter : class, IBufferWriter<byte>
		{
			writer.WriteUnmanaged(in value);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Vector2_Int value)
		{
			((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out value);
		}
	}
}
