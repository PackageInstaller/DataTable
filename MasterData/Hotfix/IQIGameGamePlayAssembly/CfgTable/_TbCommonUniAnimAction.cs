using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonUniAnimAction
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<string>>> _field5 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<string>>> _field6 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field7 { get; private set; }

	internal _TbCommonUniAnimAction(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		string[] array = (string[])(_field0 = new string[num]);
		for (int i = 0; i < num; i++)
		{
			string text = _buf.ReadString();
			array[i] = text;
		}
		int num2 = _buf.ReadSize();
		string[][] array2 = (string[][])(_field1 = new string[num2][]);
		for (int j = 0; j < num2; j++)
		{
			int num3 = _buf.ReadSize();
			string[] array3 = new string[num3];
			string[] array4 = array3;
			for (int k = 0; k < num3; k++)
			{
				string text2 = _buf.ReadString();
				array3[k] = text2;
			}
			array2[j] = array4;
		}
		int num4 = _buf.ReadSize();
		string[][] array5 = (string[][])(_field2 = new string[num4][]);
		for (int l = 0; l < num4; l++)
		{
			int num5 = _buf.ReadSize();
			string[] array6 = new string[num5];
			string[] array7 = array6;
			for (int m = 0; m < num5; m++)
			{
				string text3 = _buf.ReadString();
				array6[m] = text3;
			}
			array5[l] = array7;
		}
		int num6 = _buf.ReadSize();
		int[][] array8 = (int[][])(_field3 = new int[num6][]);
		for (int n = 0; n < num6; n++)
		{
			int num7 = _buf.ReadSize();
			int[] array9 = new int[num7];
			int[] array10 = array9;
			for (int num8 = 0; num8 < num7; num8++)
			{
				int num9 = _buf.ReadInt();
				array9[num8] = num9;
			}
			array8[n] = array10;
		}
		int num10 = _buf.ReadSize();
		int[][] array11 = (int[][])(_field4 = new int[num10][]);
		for (int num11 = 0; num11 < num10; num11++)
		{
			int num12 = _buf.ReadSize();
			int[] array12 = new int[num12];
			int[] array13 = array12;
			for (int num13 = 0; num13 < num12; num13++)
			{
				int num14 = _buf.ReadInt();
				array12[num13] = num14;
			}
			array11[num11] = array13;
		}
		int num15 = _buf.ReadSize();
		string[][][] array14 = (string[][][])(_field5 = new string[num15][][]);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int num17 = _buf.ReadSize();
			string[][] array15 = new string[num17][];
			string[][] array16 = array15;
			for (int num18 = 0; num18 < num17; num18++)
			{
				int num19 = _buf.ReadSize();
				string[] array17 = new string[num19];
				string[] array18 = array17;
				for (int num20 = 0; num20 < num19; num20++)
				{
					string text4 = _buf.ReadString();
					array17[num20] = text4;
				}
				array15[num18] = array18;
			}
			array14[num16] = array16;
		}
		int num21 = _buf.ReadSize();
		string[][][] array19 = (string[][][])(_field6 = new string[num21][][]);
		for (int num22 = 0; num22 < num21; num22++)
		{
			int num23 = _buf.ReadSize();
			string[][] array20 = new string[num23][];
			string[][] array21 = array20;
			for (int num24 = 0; num24 < num23; num24++)
			{
				int num25 = _buf.ReadSize();
				string[] array22 = new string[num25];
				string[] array23 = array22;
				for (int num26 = 0; num26 < num25; num26++)
				{
					string text5 = _buf.ReadString();
					array22[num26] = text5;
				}
				array20[num24] = array23;
			}
			array19[num22] = array21;
		}
		int num27 = _buf.ReadSize();
		int[][] array24 = (int[][])(_field7 = new int[num27][]);
		for (int num28 = 0; num28 < num27; num28++)
		{
			int num29 = _buf.ReadSize();
			int[] array25 = new int[num29];
			int[] array26 = array25;
			for (int num30 = 0; num30 < num29; num30++)
			{
				int num31 = _buf.ReadInt();
				array25[num30] = num31;
			}
			array24[num28] = array26;
		}
	}
}
