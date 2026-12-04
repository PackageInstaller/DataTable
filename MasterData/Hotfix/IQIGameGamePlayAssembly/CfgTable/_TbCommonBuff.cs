using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonBuff
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field5 { get; private set; }

	internal _TbCommonBuff(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		string[] array = (string[])(_field0 = new string[num]);
		for (int i = 0; i < num; i++)
		{
			string text = _buf.ReadString();
			array[i] = text;
		}
		int num2 = _buf.ReadSize();
		int[][] array2 = (int[][])(_field1 = new int[num2][]);
		for (int j = 0; j < num2; j++)
		{
			int num3 = _buf.ReadSize();
			int[] array3 = new int[num3];
			int[] array4 = array3;
			for (int k = 0; k < num3; k++)
			{
				int num4 = _buf.ReadInt();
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
		string[][] array11 = (string[][])(_field4 = new string[num12][]);
		for (int num13 = 0; num13 < num12; num13++)
		{
			int num14 = _buf.ReadSize();
			string[] array12 = new string[num14];
			string[] array13 = array12;
			for (int num15 = 0; num15 < num14; num15++)
			{
				string text2 = _buf.ReadString();
				array12[num15] = text2;
			}
			array11[num13] = array13;
		}
		int num16 = _buf.ReadSize();
		string[][] array14 = (string[][])(_field5 = new string[num16][]);
		for (int num17 = 0; num17 < num16; num17++)
		{
			int num18 = _buf.ReadSize();
			string[] array15 = new string[num18];
			string[] array16 = array15;
			for (int num19 = 0; num19 < num18; num19++)
			{
				string text3 = _buf.ReadString();
				array15[num19] = text3;
			}
			array14[num17] = array16;
		}
	}
}
