using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

internal class _TbCommonEquipSkin
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<string> _field2 { get; private set; }

	internal IReadOnlyList<string> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field5 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field6 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field7 { get; private set; }

	internal _TbCommonEquipSkin(ByteBuf _buf)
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
		int[][] array5 = (int[][])(_field4 = new int[num5][]);
		for (int m = 0; m < num5; m++)
		{
			int num6 = _buf.ReadSize();
			int[] array6 = new int[num6];
			int[] array7 = array6;
			for (int n = 0; n < num6; n++)
			{
				int num7 = _buf.ReadInt();
				array6[n] = num7;
			}
			array5[m] = array7;
		}
		int num8 = _buf.ReadSize();
		int[][] array8 = (int[][])(_field5 = new int[num8][]);
		for (int num9 = 0; num9 < num8; num9++)
		{
			int num10 = _buf.ReadSize();
			int[] array9 = new int[num10];
			int[] array10 = array9;
			for (int num11 = 0; num11 < num10; num11++)
			{
				int num12 = _buf.ReadInt();
				array9[num11] = num12;
			}
			array8[num9] = array10;
		}
		int num13 = _buf.ReadSize();
		int[][] array11 = (int[][])(_field6 = new int[num13][]);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int num15 = _buf.ReadSize();
			int[] array12 = new int[num15];
			int[] array13 = array12;
			for (int num16 = 0; num16 < num15; num16++)
			{
				int num17 = _buf.ReadInt();
				array12[num16] = num17;
			}
			array11[num14] = array13;
		}
		int num18 = _buf.ReadSize();
		string[][] array14 = (string[][])(_field7 = new string[num18][]);
		for (int num19 = 0; num19 < num18; num19++)
		{
			int num20 = _buf.ReadSize();
			string[] array15 = new string[num20];
			string[] array16 = array15;
			for (int num21 = 0; num21 < num20; num21++)
			{
				string text5 = _buf.ReadString();
				array15[num21] = text5;
			}
			array14[num19] = array16;
		}
	}
}
