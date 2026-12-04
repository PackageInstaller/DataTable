using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

internal class _TbCommonPuzzleAdvParts
{
	internal IReadOnlyList<IReadOnlyList<int>> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field5 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field6 { get; private set; }

	internal _TbCommonPuzzleAdvParts(ByteBuf _buf)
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
		string[] array4 = (string[])(_field1 = new string[num4]);
		for (int k = 0; k < num4; k++)
		{
			string text = _buf.ReadString();
			array4[k] = text;
		}
		int num5 = _buf.ReadSize();
		string[][] array5 = (string[][])(_field2 = new string[num5][]);
		for (int l = 0; l < num5; l++)
		{
			int num6 = _buf.ReadSize();
			string[] array6 = new string[num6];
			string[] array7 = array6;
			for (int m = 0; m < num6; m++)
			{
				string i18NText = TableCenter.GetI18NText(_buf.ReadInt());
				array6[m] = i18NText;
			}
			array5[l] = array7;
		}
		int num7 = _buf.ReadSize();
		int[][] array8 = (int[][])(_field3 = new int[num7][]);
		for (int n = 0; n < num7; n++)
		{
			int num8 = _buf.ReadSize();
			int[] array9 = new int[num8];
			int[] array10 = array9;
			for (int num9 = 0; num9 < num8; num9++)
			{
				int num10 = _buf.ReadInt();
				array9[num9] = num10;
			}
			array8[n] = array10;
		}
		int num11 = _buf.ReadSize();
		int[][] array11 = (int[][])(_field4 = new int[num11][]);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int num13 = _buf.ReadSize();
			int[] array12 = new int[num13];
			int[] array13 = array12;
			for (int num14 = 0; num14 < num13; num14++)
			{
				int num15 = _buf.ReadInt();
				array12[num14] = num15;
			}
			array11[num12] = array13;
		}
		int num16 = _buf.ReadSize();
		int[][] array14 = (int[][])(_field5 = new int[num16][]);
		for (int num17 = 0; num17 < num16; num17++)
		{
			int num18 = _buf.ReadSize();
			int[] array15 = new int[num18];
			int[] array16 = array15;
			for (int num19 = 0; num19 < num18; num19++)
			{
				int num20 = _buf.ReadInt();
				array15[num19] = num20;
			}
			array14[num17] = array16;
		}
		int num21 = _buf.ReadSize();
		int[][] array17 = (int[][])(_field6 = new int[num21][]);
		for (int num22 = 0; num22 < num21; num22++)
		{
			int num23 = _buf.ReadSize();
			int[] array18 = new int[num23];
			int[] array19 = array18;
			for (int num24 = 0; num24 < num23; num24++)
			{
				int num25 = _buf.ReadInt();
				array18[num24] = num25;
			}
			array17[num22] = array19;
		}
	}
}
