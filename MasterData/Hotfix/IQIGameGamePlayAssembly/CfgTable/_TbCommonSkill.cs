using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonSkill
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<string> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> _field5 { get; private set; }

	internal IReadOnlyList<string> _field6 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field7 { get; private set; }

	internal _TbCommonSkill(ByteBuf _buf)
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
		string[] array5 = (string[])(_field2 = new string[num5]);
		for (int l = 0; l < num5; l++)
		{
			string text2 = _buf.ReadString();
			array5[l] = text2;
		}
		int num6 = _buf.ReadSize();
		string[] array6 = (string[])(_field3 = new string[num6]);
		for (int m = 0; m < num6; m++)
		{
			string text3 = _buf.ReadString();
			array6[m] = text3;
		}
		int num7 = _buf.ReadSize();
		string[] array7 = (string[])(_field4 = new string[num7]);
		for (int n = 0; n < num7; n++)
		{
			string text4 = _buf.ReadString();
			array7[n] = text4;
		}
		int num8 = _buf.ReadSize();
		int[][][] array8 = (int[][][])(_field5 = new int[num8][][]);
		for (int num9 = 0; num9 < num8; num9++)
		{
			int num10 = _buf.ReadSize();
			int[][] array9 = new int[num10][];
			int[][] array10 = array9;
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
				array9[num11] = array12;
			}
			array8[num9] = array10;
		}
		int num15 = _buf.ReadSize();
		string[] array13 = (string[])(_field6 = new string[num15]);
		for (int num16 = 0; num16 < num15; num16++)
		{
			string text5 = _buf.ReadString();
			array13[num16] = text5;
		}
		int num17 = _buf.ReadSize();
		int[][] array14 = (int[][])(_field7 = new int[num17][]);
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
			array14[num18] = array16;
		}
	}
}
