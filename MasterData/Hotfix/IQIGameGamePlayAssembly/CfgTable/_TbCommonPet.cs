using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonPet
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<float>> _field5 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<float>> _field6 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> _field7 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field8 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field9 { get; private set; }

	internal _TbCommonPet(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		string[] array = (string[])(_field0 = new string[num]);
		for (int i = 0; i < num; i++)
		{
			string text = _buf.ReadString();
			array[i] = text;
		}
		int num2 = _buf.ReadSize();
		string[] array2 = (string[])(_field1 = new string[num2]);
		for (int j = 0; j < num2; j++)
		{
			string text2 = _buf.ReadString();
			array2[j] = text2;
		}
		int num3 = _buf.ReadSize();
		string[] array3 = (string[])(_field2 = new string[num3]);
		for (int k = 0; k < num3; k++)
		{
			string text3 = _buf.ReadString();
			array3[k] = text3;
		}
		int num4 = _buf.ReadSize();
		string[] array4 = (string[])(_field3 = new string[num4]);
		for (int l = 0; l < num4; l++)
		{
			string text4 = _buf.ReadString();
			array4[l] = text4;
		}
		int num5 = _buf.ReadSize();
		string[] array5 = (string[])(_field4 = new string[num5]);
		for (int m = 0; m < num5; m++)
		{
			string text5 = _buf.ReadString();
			array5[m] = text5;
		}
		int num6 = _buf.ReadSize();
		float[][] array6 = (float[][])(_field5 = new float[num6][]);
		for (int n = 0; n < num6; n++)
		{
			int num7 = _buf.ReadSize();
			float[] array7 = new float[num7];
			float[] array8 = array7;
			for (int num8 = 0; num8 < num7; num8++)
			{
				float num9 = _buf.ReadFloat();
				array7[num8] = num9;
			}
			array6[n] = array8;
		}
		int num10 = _buf.ReadSize();
		float[][] array9 = (float[][])(_field6 = new float[num10][]);
		for (int num11 = 0; num11 < num10; num11++)
		{
			int num12 = _buf.ReadSize();
			float[] array10 = new float[num12];
			float[] array11 = array10;
			for (int num13 = 0; num13 < num12; num13++)
			{
				float num14 = _buf.ReadFloat();
				array10[num13] = num14;
			}
			array9[num11] = array11;
		}
		int num15 = _buf.ReadSize();
		int[][][] array12 = (int[][][])(_field7 = new int[num15][][]);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int num17 = _buf.ReadSize();
			int[][] array13 = new int[num17][];
			int[][] array14 = array13;
			for (int num18 = 0; num18 < num17; num18++)
			{
				int num19 = _buf.ReadSize();
				int[] array15 = new int[num19];
				int[] array16 = array15;
				for (int num20 = 0; num20 < num19; num20++)
				{
					int num21 = _buf.ReadInt();
					array15[num20] = num21;
				}
				array13[num18] = array16;
			}
			array12[num16] = array14;
		}
		int num22 = _buf.ReadSize();
		int[][] array17 = (int[][])(_field8 = new int[num22][]);
		for (int num23 = 0; num23 < num22; num23++)
		{
			int num24 = _buf.ReadSize();
			int[] array18 = new int[num24];
			int[] array19 = array18;
			for (int num25 = 0; num25 < num24; num25++)
			{
				int num26 = _buf.ReadInt();
				array18[num25] = num26;
			}
			array17[num23] = array19;
		}
		int num27 = _buf.ReadSize();
		int[][] array20 = (int[][])(_field9 = new int[num27][]);
		for (int num28 = 0; num28 < num27; num28++)
		{
			int num29 = _buf.ReadSize();
			int[] array21 = new int[num29];
			int[] array22 = array21;
			for (int num30 = 0; num30 < num29; num30++)
			{
				int num31 = _buf.ReadInt();
				array21[num30] = num31;
			}
			array20[num28] = array22;
		}
	}
}
