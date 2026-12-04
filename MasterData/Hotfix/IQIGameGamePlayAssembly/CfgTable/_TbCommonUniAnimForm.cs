using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

internal class _TbCommonUniAnimForm
{
	internal IReadOnlyList<string> _field0 { get; private set; }

	internal IReadOnlyList<string> _field1 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field2 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<string>> _field3 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field4 { get; private set; }

	internal IReadOnlyList<IReadOnlyList<int>> _field5 { get; private set; }

	internal _TbCommonUniAnimForm(ByteBuf _buf)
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
		int[][] array3 = (int[][])(_field2 = new int[num3][]);
		for (int k = 0; k < num3; k++)
		{
			int num4 = _buf.ReadSize();
			int[] array4 = new int[num4];
			int[] array5 = array4;
			for (int l = 0; l < num4; l++)
			{
				int num5 = _buf.ReadInt();
				array4[l] = num5;
			}
			array3[k] = array5;
		}
		int num6 = _buf.ReadSize();
		string[][] array6 = (string[][])(_field3 = new string[num6][]);
		for (int m = 0; m < num6; m++)
		{
			int num7 = _buf.ReadSize();
			string[] array7 = new string[num7];
			string[] array8 = array7;
			for (int n = 0; n < num7; n++)
			{
				string i18NText = TableCenter.GetI18NText(_buf.ReadInt());
				array7[n] = i18NText;
			}
			array6[m] = array8;
		}
		int num8 = _buf.ReadSize();
		int[][] array9 = (int[][])(_field4 = new int[num8][]);
		for (int num9 = 0; num9 < num8; num9++)
		{
			int num10 = _buf.ReadSize();
			int[] array10 = new int[num10];
			int[] array11 = array10;
			for (int num11 = 0; num11 < num10; num11++)
			{
				int num12 = _buf.ReadInt();
				array10[num11] = num12;
			}
			array9[num9] = array11;
		}
		int num13 = _buf.ReadSize();
		int[][] array12 = (int[][])(_field5 = new int[num13][]);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int num15 = _buf.ReadSize();
			int[] array13 = new int[num15];
			int[] array14 = array13;
			for (int num16 = 0; num16 < num15; num16++)
			{
				int num17 = _buf.ReadInt();
				array13[num16] = num17;
			}
			array12[num14] = array14;
		}
	}
}
