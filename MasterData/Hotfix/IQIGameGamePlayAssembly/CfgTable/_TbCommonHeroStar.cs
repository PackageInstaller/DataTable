using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonHeroStar
{
	internal IReadOnlyList<IReadOnlyList<int>> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<float>> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field5 { get; private set; }

	internal _TbCommonHeroStar(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		int[][] array = (int[][])(_field0 = new int[num][]);
		for (int i = 0; i < num; i++)
		{
			int num2 = _buf.ReadSize();
			int[] array2 = new int[num2];
			int[] array3 = array2;
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array2[j] = num3;
			}
			array[i] = array3;
		}
		int num4 = _buf.ReadSize();
		int[][] array4 = (int[][])(_field1 = new int[num4][]);
		for (int k = 0; k < num4; k++)
		{
			int num5 = _buf.ReadSize();
			int[] array5 = new int[num5];
			int[] array6 = array5;
			for (int l = 0; l < num5; l++)
			{
				int num6 = _buf.ReadInt();
				array5[l] = num6;
			}
			array4[k] = array6;
		}
		int num7 = _buf.ReadSize();
		int[][] array7 = (int[][])(_field2 = new int[num7][]);
		for (int m = 0; m < num7; m++)
		{
			int num8 = _buf.ReadSize();
			int[] array8 = new int[num8];
			int[] array9 = array8;
			for (int n = 0; n < num8; n++)
			{
				int num9 = _buf.ReadInt();
				array8[n] = num9;
			}
			array7[m] = array9;
		}
		int num10 = _buf.ReadSize();
		int[][] array10 = (int[][])(_field3 = new int[num10][]);
		for (int num11 = 0; num11 < num10; num11++)
		{
			int num12 = _buf.ReadSize();
			int[] array11 = new int[num12];
			int[] array12 = array11;
			for (int num13 = 0; num13 < num12; num13++)
			{
				int num14 = _buf.ReadInt();
				array11[num13] = num14;
			}
			array10[num11] = array12;
		}
		int num15 = _buf.ReadSize();
		float[][] array13 = (float[][])(_field4 = new float[num15][]);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int num17 = _buf.ReadSize();
			float[] array14 = new float[num17];
			float[] array15 = array14;
			for (int num18 = 0; num18 < num17; num18++)
			{
				float num19 = _buf.ReadFloat();
				array14[num18] = num19;
			}
			array13[num16] = array15;
		}
		int num20 = _buf.ReadSize();
		int[][] array16 = (int[][])(_field5 = new int[num20][]);
		for (int num21 = 0; num21 < num20; num21++)
		{
			int num22 = _buf.ReadSize();
			int[] array17 = new int[num22];
			int[] array18 = array17;
			for (int num23 = 0; num23 < num22; num23++)
			{
				int num24 = _buf.ReadInt();
				array17[num23] = num24;
			}
			array16[num21] = array18;
		}
	}
}
