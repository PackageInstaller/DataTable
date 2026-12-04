using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

internal class _TbCommonPuzzleAdvTalk
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<float>> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<bool>> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> _field5 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field6 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field7 { get; private set; }

	internal _TbCommonPuzzleAdvTalk(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		string[] array = (string[])(_field0 = new string[num]);
		for (int i = 0; i < num; i++)
		{
			string text = _buf.ReadString();
			array[i] = text;
		}
		int num2 = _buf.ReadSize();
		float[][] array2 = (float[][])(_field1 = new float[num2][]);
		for (int j = 0; j < num2; j++)
		{
			int num3 = _buf.ReadSize();
			float[] array3 = new float[num3];
			float[] array4 = array3;
			for (int k = 0; k < num3; k++)
			{
				float num4 = _buf.ReadFloat();
				array3[k] = num4;
			}
			array2[j] = array4;
		}
		int num5 = _buf.ReadSize();
		int[][] array5 = (int[][])(_field2 = new int[num5][]);
		for (int l = 0; l < num5; l++)
		{
			int num6 = _buf.ReadSize();
			int[] array6 = new int[num6];
			int[] array7 = array6;
			for (int m = 0; m < num6; m++)
			{
				int num7 = _buf.ReadInt();
				array6[m] = num7;
			}
			array5[l] = array7;
		}
		int num8 = _buf.ReadSize();
		int[][] array8 = (int[][])(_field3 = new int[num8][]);
		for (int n = 0; n < num8; n++)
		{
			int num9 = _buf.ReadSize();
			int[] array9 = new int[num9];
			int[] array10 = array9;
			for (int num10 = 0; num10 < num9; num10++)
			{
				int num11 = _buf.ReadInt();
				array9[num10] = num11;
			}
			array8[n] = array10;
		}
		int num12 = _buf.ReadSize();
		bool[][] array11 = (bool[][])(_field4 = new bool[num12][]);
		for (int num13 = 0; num13 < num12; num13++)
		{
			int num14 = _buf.ReadSize();
			bool[] array12 = new bool[num14];
			bool[] array13 = array12;
			for (int num15 = 0; num15 < num14; num15++)
			{
				bool flag = _buf.ReadBool();
				array12[num15] = flag;
			}
			array11[num13] = array13;
		}
		int num16 = _buf.ReadSize();
		int[][][] array14 = (int[][][])(_field5 = new int[num16][][]);
		for (int num17 = 0; num17 < num16; num17++)
		{
			int num18 = _buf.ReadSize();
			int[][] array15 = new int[num18][];
			int[][] array16 = array15;
			for (int num19 = 0; num19 < num18; num19++)
			{
				int num20 = _buf.ReadSize();
				int[] array17 = new int[num20];
				int[] array18 = array17;
				for (int num21 = 0; num21 < num20; num21++)
				{
					int num22 = _buf.ReadInt();
					array17[num21] = num22;
				}
				array15[num19] = array18;
			}
			array14[num17] = array16;
		}
		int num23 = _buf.ReadSize();
		string[][] array19 = (string[][])(_field6 = new string[num23][]);
		for (int num24 = 0; num24 < num23; num24++)
		{
			int num25 = _buf.ReadSize();
			string[] array20 = new string[num25];
			string[] array21 = array20;
			for (int num26 = 0; num26 < num25; num26++)
			{
				string i18NText = TableCenter.GetI18NText(_buf.ReadInt());
				array20[num26] = i18NText;
			}
			array19[num24] = array21;
		}
		int num27 = _buf.ReadSize();
		int[][] array22 = (int[][])(_field7 = new int[num27][]);
		for (int num28 = 0; num28 < num27; num28++)
		{
			int num29 = _buf.ReadSize();
			int[] array23 = new int[num29];
			int[] array24 = array23;
			for (int num30 = 0; num30 < num29; num30++)
			{
				int num31 = _buf.ReadInt();
				array23[num30] = num31;
			}
			array22[num28] = array24;
		}
	}
}
