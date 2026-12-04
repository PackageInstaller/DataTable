using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonMallItem
{
	internal IReadOnlyList<IReadOnlyList<string>> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field4 { get; private set; }

	internal IReadOnlyList<string> _field5 { get; private set; }

	internal IReadOnlyList<string> _field6 { get; private set; }

	internal IReadOnlyList<string> _field7 { get; private set; }

	internal IReadOnlyList<string> _field8 { get; private set; }

	internal _TbCommonMallItem(ByteBuf _buf)
	{
		int num = _buf.ReadSize();
		string[][] array = (string[][])(_field0 = new string[num][]);
		for (int i = 0; i < num; i++)
		{
			int num2 = _buf.ReadSize();
			string[] array2 = new string[num2];
			string[] array3 = array2;
			for (int j = 0; j < num2; j++)
			{
				string text = _buf.ReadString();
				array2[j] = text;
			}
			array[i] = array3;
		}
		int num3 = _buf.ReadSize();
		string[][] array4 = (string[][])(_field1 = new string[num3][]);
		for (int k = 0; k < num3; k++)
		{
			int num4 = _buf.ReadSize();
			string[] array5 = new string[num4];
			string[] array6 = array5;
			for (int l = 0; l < num4; l++)
			{
				string text2 = _buf.ReadString();
				array5[l] = text2;
			}
			array4[k] = array6;
		}
		int num5 = _buf.ReadSize();
		int[][] array7 = (int[][])(_field2 = new int[num5][]);
		for (int m = 0; m < num5; m++)
		{
			int num6 = _buf.ReadSize();
			int[] array8 = new int[num6];
			int[] array9 = array8;
			for (int n = 0; n < num6; n++)
			{
				int num7 = _buf.ReadInt();
				array8[n] = num7;
			}
			array7[m] = array9;
		}
		int num8 = _buf.ReadSize();
		int[][] array10 = (int[][])(_field3 = new int[num8][]);
		for (int num9 = 0; num9 < num8; num9++)
		{
			int num10 = _buf.ReadSize();
			int[] array11 = new int[num10];
			int[] array12 = array11;
			for (int num11 = 0; num11 < num10; num11++)
			{
				int num12 = _buf.ReadInt();
				array11[num11] = num12;
			}
			array10[num9] = array12;
		}
		int num13 = _buf.ReadSize();
		int[][] array13 = (int[][])(_field4 = new int[num13][]);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int num15 = _buf.ReadSize();
			int[] array14 = new int[num15];
			int[] array15 = array14;
			for (int num16 = 0; num16 < num15; num16++)
			{
				int num17 = _buf.ReadInt();
				array14[num16] = num17;
			}
			array13[num14] = array15;
		}
		int num18 = _buf.ReadSize();
		string[] array16 = (string[])(_field5 = new string[num18]);
		for (int num19 = 0; num19 < num18; num19++)
		{
			string text3 = _buf.ReadString();
			array16[num19] = text3;
		}
		int num20 = _buf.ReadSize();
		string[] array17 = (string[])(_field6 = new string[num20]);
		for (int num21 = 0; num21 < num20; num21++)
		{
			string text4 = _buf.ReadString();
			array17[num21] = text4;
		}
		int num22 = _buf.ReadSize();
		string[] array18 = (string[])(_field7 = new string[num22]);
		for (int num23 = 0; num23 < num22; num23++)
		{
			string text5 = _buf.ReadString();
			array18[num23] = text5;
		}
		int num24 = _buf.ReadSize();
		string[] array19 = (string[])(_field8 = new string[num24]);
		for (int num25 = 0; num25 < num24; num25++)
		{
			string text6 = _buf.ReadString();
			array19[num25] = text6;
		}
	}
}
