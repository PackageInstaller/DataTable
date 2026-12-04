using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonRegionInstance
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field5 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field6 { get; private set; }

	internal IReadOnlyList<string> _field7 { get; private set; }

	internal _TbCommonRegionInstance(ByteBuf _buf)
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
		string[][] array5 = (string[][])(_field4 = new string[num5][]);
		for (int m = 0; m < num5; m++)
		{
			int num6 = _buf.ReadSize();
			string[] array6 = new string[num6];
			string[] array7 = array6;
			for (int n = 0; n < num6; n++)
			{
				string text5 = _buf.ReadString();
				array6[n] = text5;
			}
			array5[m] = array7;
		}
		int num7 = _buf.ReadSize();
		int[][] array8 = (int[][])(_field5 = new int[num7][]);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int num9 = _buf.ReadSize();
			int[] array9 = new int[num9];
			int[] array10 = array9;
			for (int num10 = 0; num10 < num9; num10++)
			{
				int num11 = _buf.ReadInt();
				array9[num10] = num11;
			}
			array8[num8] = array10;
		}
		int num12 = _buf.ReadSize();
		int[][] array11 = (int[][])(_field6 = new int[num12][]);
		for (int num13 = 0; num13 < num12; num13++)
		{
			int num14 = _buf.ReadSize();
			int[] array12 = new int[num14];
			int[] array13 = array12;
			for (int num15 = 0; num15 < num14; num15++)
			{
				int num16 = _buf.ReadInt();
				array12[num15] = num16;
			}
			array11[num13] = array13;
		}
		int num17 = _buf.ReadSize();
		string[] array14 = (string[])(_field7 = new string[num17]);
		for (int num18 = 0; num18 < num17; num18++)
		{
			string text6 = _buf.ReadString();
			array14[num18] = text6;
		}
	}
}
