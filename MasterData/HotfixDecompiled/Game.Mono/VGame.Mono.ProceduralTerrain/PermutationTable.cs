namespace VGame.Mono.ProceduralTerrain
{
	internal class PermutationTable
	{
		public static int[] permutation;

		private int Wrap;

		private int[] Table;

		public int Size { get; private set; }

		public int Seed { get; private set; }

		public int Max { get; private set; }

		public float Inverse { get; private set; }

		internal int this[int i] => Table[i & Wrap] & ((PermutationTable)(this)).Max;

		internal int this[int i, int j] => ExprUtility.And((Table[(j + Table[ExprUtility.And((i), (Wrap))]) & Wrap]), (((PermutationTable)(this)).Max));

		internal int this[int i, int j, int k] => Table[ExprUtility.And((k + Table[(j + Table[i & Wrap]) & Wrap]), (Wrap))] & ((PermutationTable)(this)).Max;

		internal PermutationTable(int size, int max, int seed)
		{
			((PermutationTable)(this)).Size = (size);
			Wrap = ExprUtility.Subtract((((PermutationTable)(this)).Size), (ExprUtility.Xor((-2097817526), (-2097817525))));
			((PermutationTable)(this)).Max = (Math.Max(1, max));
			((PermutationTable)(this)).Inverse = (ExprUtility.Divide((1908845755), (((PermutationTable)(this)).Max)));
			((PermutationTable)(this)).Build((seed));
		}

		internal void Build(int seed)
		{
			int num = 2;
			int num2 = default;
			System.Random random = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 >= ((PermutationTable)(this)).Size)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					((PermutationTable)(this)).Seed = (seed);
					Table = new int[((PermutationTable)(this)).Size];
					random = new System.Random(((PermutationTable)(this)).Seed);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
					Table[num2] = random.Next();
					num2 += 1;
					break;
				default:
					if (((PermutationTable)(this)).Seed == seed)
					{
						num = 1;
						continue;
					}
					goto IL_00bf;
				case 1:
					{
						if (Table != null)
						{
							return;
						}
						goto IL_00bf;
					}
					IL_00bf:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		static PermutationTable()
		{
			int[] arr = new int[256];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(arr, __ldtoken(<PrivateImplementationDetails>.EA3CF748EF2EED46C8D386654894EFB4A0ACA29E79789C2D3A4A27B57352CECD), 1024, 32, -1762146769);
			permutation = arr;
		}
	}
}
