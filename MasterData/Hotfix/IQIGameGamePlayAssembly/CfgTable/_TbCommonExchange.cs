using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonExchange
{
	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<float>> _field3 { get; private set; }

	internal _TbCommonExchange(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		int[][][] array = (int[][][])(_field0 = new int[num][][]);
		for (int i = 0; i < num; i++)
		{
			int num2 = _buf.ReadSize();
			int[][] array2 = new int[num2][];
			int[][] array3 = array2;
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadSize();
				int[] array4 = new int[num3];
				int[] array5 = array4;
				for (int k = 0; k < num3; k++)
				{
					int num4 = _buf.ReadInt();
					array4[k] = num4;
				}
				array2[j] = array5;
			}
			array[i] = array3;
		}
		int num5 = _buf.ReadSize();
		int[][][] array6 = (int[][][])(_field1 = new int[num5][][]);
		for (int l = 0; l < num5; l++)
		{
			int num6 = _buf.ReadSize();
			int[][] array7 = new int[num6][];
			int[][] array8 = array7;
			for (int m = 0; m < num6; m++)
			{
				int num7 = _buf.ReadSize();
				int[] array9 = new int[num7];
				int[] array10 = array9;
				for (int n = 0; n < num7; n++)
				{
					int num8 = _buf.ReadInt();
					array9[n] = num8;
				}
				array7[m] = array10;
			}
			array6[l] = array8;
		}
		int num9 = _buf.ReadSize();
		int[][] array11 = (int[][])(_field2 = new int[num9][]);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int num11 = _buf.ReadSize();
			int[] array12 = new int[num11];
			int[] array13 = array12;
			for (int num12 = 0; num12 < num11; num12++)
			{
				int num13 = _buf.ReadInt();
				array12[num12] = num13;
			}
			array11[num10] = array13;
		}
		int num14 = _buf.ReadSize();
		float[][] array14 = (float[][])(_field3 = new float[num14][]);
		for (int num15 = 0; num15 < num14; num15++)
		{
			int num16 = _buf.ReadSize();
			float[] array15 = new float[num16];
			float[] array16 = array15;
			for (int num17 = 0; num17 < num16; num17++)
			{
				float num18 = _buf.ReadFloat();
				array15[num17] = num18;
			}
			array14[num15] = array16;
		}
	}
}
